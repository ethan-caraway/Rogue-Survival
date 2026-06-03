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

	// The amount of health the enemey should have
	[SerializeField]
	private int maxHealth;

	// The amount of damage the enemy does on attack
	[SerializeField]
	private int attack;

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

		// Play the damage animation
		animator.SetTrigger ( DAMAGE_ANIM_PARAMETER );

		// Return that player is not allowed to enter the cell
		return false;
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
		}

		// Get the distance from the player
		Vector2Int distance = mediator.Player.Cell - coordinates;

		// Get the absolute distance from the player
		Vector2Int absDistance = new Vector2Int ( Mathf.Abs ( distance.x ), Mathf.Abs ( distance.y ) );

		// Check if the player is in range of an attack
		if ( ( distance.x == 0 && absDistance.y == 1 ) || ( distance.y == 0 && absDistance.x == 1 ) )
		{
			// Attack the player
			Attack ( distance.x );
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

	// EndTurn is called to end this enemy's turn
	private void EndTurn ( )
	{
		// Mark the end of the turn
		isCurrentTurn = false;

		// Tick the turn forward
		mediator.Turn.Tick ( );
	}
}
