using UnityEngine;

public class EnemyObject : CellObject
{
	// The name of the IsMoving animation parameter
	private const string MOVE_ANIM_PARAMETER = "IsMoving";

	// The name of the Attack animation parameter
	private const string ATTACK_ANIM_PARAMETER = "Attack";

	// The name of hte Damage animation parameter
	private const string DAMAGE_ANIM_PARAMETER = "Damage";

	// The name of the Death animation parameter
	private const string DEATH_ANIM_PARAMETER = "Death";

	// The Animator component
	[SerializeField]
	private Animator animator;

	// The SpriteRenderer component
	[SerializeField]
	private SpriteRenderer spriteRenderer;

	// The AudioSource component
	[SerializeField]
	private AudioSource audioSource;

	// The component for ordering sprite in the layer based on the position on the board
	[SerializeField]
	private CellSpriteOrderInLayer cellSprite;

	// The audio clip for walking
	[SerializeField]
	private AudioClip walkAudio;

	// The audio clip for attacking
	[SerializeField]
	private AudioClip attackAudio;

	// The audio clip for taking damage
	[SerializeField]
	private AudioClip damageAudio;

	// The amount of health the enemey should have
	[SerializeField]
	private int maxHealth;

	// The amount of damage the enemy does on attack
	[SerializeField]
	private int attack;

	// The speed at which the enemy moves
	[SerializeField]
	private float moveSpeed;

	// The mediator for the game
	private GameMediator mediator;

	// The amount of health the enemy currently has
	private int currentHealth;

	// The current animation state the enemy is in
	private AnimState state = AnimState.IDLE;

	// Whether or not it is currently this enemy's turn
	private bool isCurrentTurn = false;

	// EnemyObject.Init is called when an enemy is initialized on the board
	public override void Init ( BoardController boardController, Vector2Int cell )
	{
		// Set the enemy's health
		currentHealth = maxHealth;

		// Update the order in layer
		cellSprite.OrderInLayer ( cell );

		// Initialize the cell object
		base.Init ( boardController, cell );
	}

	// EnemyObject.CanPlayerEnter is called before a player enters a cell with an enemy in it to see if the player is allowed to
	// If the player is not allowed to enter the cell, the player will attack the enemy
	public override bool CanPlayerEnter ( )
	{
		// Check if currently dying
		if ( state == AnimState.DEATH )
		{
			// Return that the player is allowed to enter the cell
			return true;
		}

		// Decrease the enemy's health by the player's attack stat
		currentHealth -= PlayerController.Stats.Attack;

		// Mark the enemy as taking damage
		state = AnimState.DAMAGE;

		// Play damage audio
		PlayAudio ( damageAudio, false );

		// Play the damage animation
		animator.SetTrigger ( DAMAGE_ANIM_PARAMETER );

		// Return that player is not allowed to enter the cell
		return false;
	}

	// Update is called once per frame
	private void Update ( )
	{
		// Check if the enemy is currently moving
		if ( state == AnimState.MOVE )
		{
			// Animate the enemy moving toward the cell
			AnimateMove ( );
		}
	}

	// RegisterEnemy is called to add the enemy to the turn manager's list of enemies
	public void RegisterEnemy ( GameMediator gameMediator )
	{
		// Store the mediator
		mediator = gameMediator;

		// Add enemy to the list of enemies on the board
		mediator.Turn.Enemies.Add ( this );
	}

	// TakeTurn is called to have the enemy take its turn
	public void TakeTurn ( )
	{
		// Mark the start of the turn
		isCurrentTurn = true;

		// Check if the enemy is currently dying
		if ( state == AnimState.DEATH )
		{
			// Take no turn and wait for the death animation to complete
			return;
		}

		// Check for player
		if ( PlayerController.Stats.CurrentHealth <= 0 )
		{
			// End the turn with no action
			EndTurn ( );
			return;
		}

		// Get the offset from the player
		Vector2Int offset = mediator.Player.Cell - coordinates;

		// Get the absolute distance from the player
		Vector2Int absOffset = new Vector2Int ( Mathf.Abs ( offset.x ), Mathf.Abs ( offset.y ) );

		// Check if the player is in range of an attack
		if ( ( offset.x == 0 && absOffset.y == 1 ) || ( offset.y == 0 && absOffset.x == 1 ) )
		{
			// Attack the player
			Attack ( offset.x );
		}
		else
		{
			// Check if the player is further away on the X axis
			if ( absOffset.x > absOffset.y )
			{
				// Attempt to move on the X axis
				if ( !TryMoveX ( offset.x ) )
				{
					// Attempt to move on the Y axis instead
					TryMoveY ( offset.y );
				}
			}
			else
			{
				// Attempt to move on the Y axis
				if ( !TryMoveY ( offset.y ) )
				{
					// Attempt to move on the X axis instead
					TryMoveX ( offset.x );
				}
			}
		}

		// Check if no action was taken
		if ( state == AnimState.IDLE )
		{
			// End the turn with no action
			EndTurn ( );
		}
	}

	// OnAttackComplete is called when the attack animation is completed
	public void OnAttackComplete ( )
	{
		// Return to idle
		state = AnimState.IDLE;

		// End the enemy's turn
		EndTurn ( );
	}

	// OnDamageComplete is called when the damage animation is completed
	public void OnDamageComplete ( )
	{
		// Check if the enemy is destroyed
		if ( currentHealth <= 0 )
		{
			// Mark the enemy as dead
			state = AnimState.DEATH;

			// Play death audio
			PlayAudio ( damageAudio, true );

			// Play the death animation
			animator.SetTrigger ( DEATH_ANIM_PARAMETER );
		}
		else
		{
			// Return to idle
			state = AnimState.IDLE;
		}
	}

	// OnDeathComplete is called when the death animation is completed
	public void OnDeathComplete ( )
	{
		// Remove the enemy from the board
		mediator.Turn.Enemies.Remove ( this );

		// Increment stat
		PlayerController.Stats.KillCount++;

		// Check for current turn
		if ( isCurrentTurn )
		{
			EndTurn ( );
		}

		// Destroy the enemey
		Destroy ( gameObject );
	}

	// Attack is called when the enemy attacks the player
	private void Attack ( int directionX )
	{
		// Mark the enemy is attacking
		state = AnimState.ATTACK;

		// Play attack audio
		PlayAudio ( attackAudio, false );

		// Check for attack to the left
		if ( directionX < 0 )
		{
			spriteRenderer.flipX = false;
		}
		// Check for attack to the right
		else if ( directionX > 0 )
		{
			spriteRenderer.flipX = true;
		}

		// Apply damage to the player
		mediator.Player.TakeDamage ( attack );

		// Play the attack animation
		animator.SetTrigger ( ATTACK_ANIM_PARAMETER );
	}

	// TryMoveX is called to attempt to move the enemy on the X axis
	private bool TryMoveX ( int xOffset )
	{
		// Check for movement to the right
		if ( xOffset > 0 )
		{
			// Attempt to move the enemey to the right
			return TryMove ( coordinates + Vector2Int.right, true );
		}
		else
		{
			// Attempt to move the enemey to the left
			return TryMove ( coordinates + Vector2Int.left, false );
		}
	}

	// TryMoveY is called to attempt to move the enemy on the Y axis
	private bool TryMoveY ( int yOffset )
	{
		// Check for movement to the up
		if ( yOffset > 0 )
		{
			// Attempt to move the enemey to the up
			return TryMove ( coordinates + Vector2Int.up, spriteRenderer.flipX );
		}
		else
		{
			// Attempt to move the enemey to the down
			return TryMove ( coordinates + Vector2Int.down, spriteRenderer.flipX );
		}
	}

	// TryMove is called to attempt to move the enemy to a target cell
	private bool TryMove ( Vector2Int cell, bool isFacingRight )
	{
		// Get the data for the target cell to move to
		CellData targetCellData = board.GetCellData ( cell );

		// Check for an object in the cell
		if ( targetCellData == null || !targetCellData.IsPassable || targetCellData.ContainedObject != null )
		{
			// Return that the enemy is not able to move to the target cell
			return false;
		}

		// Mark that the enemy is moving
		state = AnimState.MOVE;

		// Check for walking audio
		if ( walkAudio != null )
		{
			// Play walking audio
			PlayAudio ( walkAudio, true );
		}

		// Set the enemy to face the direction of movement
		spriteRenderer.flipX = isFacingRight;
		
		// Update the order in layer
		cellSprite.OrderInLayer ( cell );

		// Get the data for the enemy's current cell
		CellData currentCellData = board.GetCellData ( coordinates );

		// Remove the enemy from its current cell
		currentCellData.ContainedObject = null;

		// Assign the enemy to the target cell
		targetCellData.ContainedObject = this;

		// Store the coordinates for the target cell
		coordinates = cell;

		// Play the walk animation
		animator.SetBool ( MOVE_ANIM_PARAMETER, true );

		// Return that the enemy is able to move to the target cell
		return true;
	}

	// AnimateMove is called to animate the enemy walking toward a cell
	private void AnimateMove ( )
	{
		// Get the target position
		Vector3 targetPosition = board.GetCellPosition ( coordinates );

		// Move the enemy toward the cell
		transform.position = Vector3.MoveTowards ( transform.position, targetPosition, moveSpeed * Time.deltaTime );

		// Check if the enemy has reached the cell
		if ( transform.position == targetPosition )
		{
			// Mark that the enemy is no longer moving
			state = AnimState.IDLE;

			// End audio
			audioSource.Stop ( );

			// End the walk animation
			animator.SetBool ( MOVE_ANIM_PARAMETER, false );

			// End the turn after the animation has completed
			EndTurn ( );
		}
	}

	// EndTurn is called to end this enemy's turn
	private void EndTurn ( )
	{
		// Mark the end of the turn
		isCurrentTurn = false;

		// Tick the turn forward
	 	StartCoroutine ( mediator.Turn.Tick ( ) );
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
