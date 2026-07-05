using UnityEngine;
using UnityEngine.InputSystem;

// The list of animation states for the player
public enum AnimState
{
	IDLE,
	MOVE,
	ATTACK,
	DAMAGE,
	DEATH
}

public class PlayerController : MonoBehaviour
{
	// The name of the move action
	private const string MOVE_ACTION = "Move";

	// The name of the IsMoving animation parameter
	private const string MOVE_ANIM_PARAMETER = "IsMoving";

	// The name of the Attack animation parameter
	private const string ATTACK_ANIM_PARAMETER = "Attack";

	// The name of hte Damage animation parameter
	private const string DAMAGE_ANIM_PARAMETER = "Damage";

	// The name of the Death animation parameter
	private const string DEATH_ANIM_PARAMETER = "Death";

	// The mediator for the game
	[SerializeField]
	private GameMediator mediator;

	// The SpriteRenderer for the player
	[SerializeField]
	private SpriteRenderer spriteRenderer;

	// The PlayerInput component
	[SerializeField]
	private PlayerInput playerInput;

	// The Animator component
	[SerializeField]
	private Animator animator;

	// The AudioSource component
	[SerializeField]
	private AudioSource audioSource;

	// The component for ordering sprite in the layer based on the position on the board
	[SerializeField]
	private CellSpriteOrderInLayer cellSprite;

	// The component for creating UI splashes
	[SerializeField]
	private PlayerSplashController splashController;

	// The audio clip for walking
	[SerializeField]
	private AudioClip walkAudio;

	// The audio clip for attacking
	[SerializeField]
	private AudioClip attackAudio;

	// The audio clip for taking damage
	[SerializeField]
	private AudioClip damageAudio;

	// The speed at which the player moves
	[SerializeField]
	private float moveSpeed;

	// The stats for the player
	public static PlayerData Stats;

	// The current cell coordinates
	public Vector2Int Cell
	{
		get
		{
			return cellPosition;
		}
	}

	// The controller for the board
	private BoardController board;

	// The current cell coordinates
	private Vector2Int cellPosition;

	// The move action
	private InputAction moveAction;

	// The animation state the player is currently in
	private AnimState state = AnimState.IDLE;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start ( )
	{
		// Store move action
		moveAction = playerInput.actions [ MOVE_ACTION ];
	}

	// Update is called once per frame
	void Update ( )
	{
		// Check the current state
		switch ( state )
		{
			case AnimState.IDLE:
				// Check for on key down
				if ( mediator.IsGameRunning && mediator.Turn.IsPlayerTurn && moveAction.WasPressedThisFrame ( ) )
				{
					// Move the player
					Move ( moveAction.ReadValue<Vector2> ( ) );
				}
				break;

			case AnimState.MOVE:
				// Move the player toward the cell
				AnimateMove ( );
				break;
		}
	}

	// Spawn is called to position the player initially on the board
	public void Spawn ( BoardController boardController, Vector2Int cell )
	{
		// Display the selected character
		animator.runtimeAnimatorController = GameMediator.CharacterData.CharacterAnimator;

		// Store the reference to the board
		board = boardController;

		// Move the player to the starting coordinates
		MoveToCell ( cell, true );
	}

	// TakeDamage is called when the player is attacked by an enemy
	public void TakeDamage ( int damage )
	{
		// Display defense splash
		splashController.CreateDefenseSplash ( Stats.Defense, 0f );

		// Check if damage is greater than defense
		if ( damage > Stats.Defense )
		{
			// Subtract damage
			Stats.CurrentHealth -= damage - Stats.Defense;

			// Display damage splash
			splashController.CreateHealthSplash ( ( damage - Stats.Defense ) * -1, 0.25f );
		}

		// Mark the player is taking damage
		state = AnimState.DAMAGE;

		// Play damage audio
		PlayAudio ( damageAudio, false );

		// Play the damage animation
		animator.SetTrigger ( DAMAGE_ANIM_PARAMETER );
	}

	// OnAttackComplete is called when the attack animation completes
	public void OnAttackComplete ( )
	{
		// Reset the player state
		state = AnimState.IDLE;

		// End the player's current turn
		EndTurn ( );
	}

	// OnDamageComplete is called when the damage animation completes
	public void OnDamageComplete ( )
	{
		// Check remaining health
		CheckHealth ( );

		// Check if still alive
		if ( state != AnimState.DEATH )
		{
			// Reset the player state
			state = AnimState.IDLE;
		}
	}

	// OnDeathComplete is called when the death animation completes
	public void OnDeathComplete ( )
	{
		// Mark the game as over
		mediator.Turn.IsGameOver = true;

		// End the turn
		StartCoroutine ( mediator.Turn.Tick ( ) );

		// Delete the player
		Destroy ( gameObject );
	}

	// MoveToCell is called to position the player to a given cell
	private void MoveToCell ( Vector2Int cell, bool isImmediate )
	{
		// Store the cell coordinates
		cellPosition = cell;

		// Update the order in layer
		cellSprite.OrderInLayer ( cell );

		// Check for moving to the cell immediately
		if ( isImmediate )
		{
			// Position player to the cell
			transform.position = board.GetCellPosition ( cellPosition );
		}
		else
		{
			// Set the player's state to moving
			state = AnimState.MOVE;

			// Play walking audio
			PlayAudio ( walkAudio, true );

			// Trigger the walk animation
			animator.SetBool ( MOVE_ANIM_PARAMETER, true );
		}
	}

	// Move is call when the Move action is triggered on key press
	private void Move ( Vector2 input )
	{
		// Get input values and convert them to an integer vector
		Vector2Int moveInput = Vector2Int.RoundToInt ( input );

		// Get the data for the target cell to move to
		CellData cellData = board.GetCellData ( cellPosition + moveInput );

		// Check if the cell can be moved to
		if ( cellData != null && cellData.IsPassable )
		{
			// Check for moving to the right
			if ( moveInput.x > 0 )
			{
				// Face the sprite to the right
				spriteRenderer.flipX = false;
			}
			// Check for moving to the left
			else if ( moveInput.x < 0 )
			{
				// Face the sprite to the left
				spriteRenderer.flipX = true;
			}

			// Check for an object in the cell
			if ( cellData.ContainedObject == null )
			{
				// Move the player to the new cell
				MoveToCell ( cellPosition + moveInput, false );
			}
			// Check if the player is allowed to move to the cell with an object
			else if ( cellData.ContainedObject.CanPlayerEnter ( ) )
			{
				// Move the player to the new cell
				MoveToCell ( cellPosition + moveInput, false );
			}
			else
			{
				// Mark that the player is attacking the cell object
				state = AnimState.ATTACK;

				// Play attack audio
				PlayAudio ( attackAudio, false );

				// Play the attack animation
				animator.SetTrigger ( ATTACK_ANIM_PARAMETER );
			}
		}
	}

	// AnimateMove is called to animate the player walking toward a cell
	private void AnimateMove ( )
	{
		// Get the target position
		Vector3 targetPosition = board.GetCellPosition ( cellPosition );

		// Move the player toward the cell
		transform.position = Vector3.MoveTowards ( transform.position, targetPosition, moveSpeed * Time.deltaTime );

		// Check if the player has reached the cell
		if ( transform.position == targetPosition )
		{
			// Increment stat
			Stats.DistanceTraveled++;

			// Mark that the player is no longer moving
			state = AnimState.IDLE;

			// End audio
			audioSource.Stop ( );

			// End the walk animation
			animator.SetBool ( MOVE_ANIM_PARAMETER, false );

			// Get the data for the target cell to move to
			CellData cellData = board.GetCellData ( cellPosition );

			// Check for an object in the cell
			if ( cellData.ContainedObject != null )
			{
				// Trigger the player entering the cell of the object
				cellData.ContainedObject.PlayerEntered ( );
			}

			// End the turn after the animation has completed
			EndTurn ( );
		}
	}

	// ConsumeEnergy is called each move to consume some of the player's current energy
	private void ConsumeEnergy ( )
	{
		// Decrement the player's current energy
		Stats.CurrentEnergy--;

		// Check if all of the player's current energy as been consumed
		if ( Stats.CurrentEnergy <= 0 )
		{
			// Reset the player's current energy
			Stats.CurrentEnergy = Stats.MaxEnergy;

			// Decrement the player's current health
			Stats.CurrentHealth--;

			// Display damage splash
			splashController.CreateHealthSplash ( -1, 0f );
		}

		// Ensure the player's current health is within the correct range
		Stats.CurrentHealth = Mathf.Clamp ( Stats.CurrentHealth, 0, Stats.MaxHealth );

		// Check for remaining health
		CheckHealth ( );
	}

	// CheckHealth is called each turn to check if the player still has health
	private void CheckHealth ( )
	{
		// Check for no remaining health
		if ( Stats.CurrentHealth <= 0 )
		{
			// Mark that the player is dying
			state = AnimState.DEATH;

			// Play death audio
			PlayAudio ( damageAudio, true );

			// Play the death animation
			animator.SetTrigger ( DEATH_ANIM_PARAMETER );
		}
	}

	// EndTurn is called to end the player's current turn
	private void EndTurn ( )
	{
		// Use up some energy for the move
		ConsumeEnergy ( );

		// Check if dying
		if ( state != AnimState.DEATH )
		{
			// Increment the turn
			StartCoroutine ( mediator.Turn.Tick ( ) );
		}
	}

	// PlayAudio is called to play a sound effect
	private void PlayAudio ( AudioClip clip, bool isLooping )
	{
		// Set the audio clip
		audioSource.clip = clip;

		// Set whether or not the clip should loop
		audioSource.loop = isLooping;

		// Play the clip
		audioSource.Play ( );
	}
}
