using System.Collections.Generic;
using UnityEngine;

public class TurnController
{
	// The index of the player's turn
	private const int PLAYER_INDEX = -1;

	// The amount of time to wait between enemy turns
	private const float TURN_PAUSE = 0.25f;

	// A delegate that takes an integer for the current turn as a parameter
	public delegate void TickHandler ( int turn );

	// Event for when a tick occurs
	public event TickHandler OnTick;

	// Whether or not the level is complete
	public bool IsLevelComplete = false;

	// Event for when the player completes the level
	public event System.Action OnLevelComplete;

	// Whether or not the game is over
	public bool IsGameOver = false;

	// Event for when the player loses
	public event System.Action OnGameOver;

	// The list of enemies currently on the board
	public List<EnemyObject> Enemies = new List<EnemyObject> ( );

	// Whether or not it is currently the player's turn
	public bool IsPlayerTurn
	{
		get
		{
			return turnIndex == PLAYER_INDEX;
		}
	}

	// The current turn of the game
	private int currentTurn = 1;

	// The index of the player or enemy whose turn it is
	// An index of -1 indicates it is the player's turn
	private int turnIndex = PLAYER_INDEX;

	// Tick is called to increment the current turn
	public System.Collections.IEnumerator Tick ( )
	{
		// Increase the index
		turnIndex++;
		
		// Check if any enemies still need to move
		if ( turnIndex > PLAYER_INDEX && Enemies.Count > 0 )
		{
			// Check each remaining enemy
			while ( turnIndex < Enemies.Count )
			{
				// Check if the enemy still exists
				if ( Enemies [ turnIndex ] != null )
				{
					break;
				}

				// Increment to the next enemy
				turnIndex++;
			}
		}

		// Check if all enemies have moved
		if ( turnIndex >= Enemies.Count )
		{
			// Reset the turn index to start with the player
			turnIndex = PLAYER_INDEX;

			// Increment turn
			currentTurn++;
		}

		// Check for functions subscribed to the event
		if ( OnTick != null )
		{
			// Trigger the event
			OnTick ( currentTurn );
		}

		// Check if the game is over
		if ( IsGameOver )
		{
			// Check for functions subscribed to the game over event
			if ( OnGameOver != null )
			{
				// Trigger the game over event
				OnGameOver ( );
			}
		}
		// Check if the level has been completed by the player
		else if ( IsLevelComplete )
		{
			// Reset the level
			IsLevelComplete = false;

			// Reset the turn
			currentTurn = 1;

			// Reset the index
			turnIndex = PLAYER_INDEX;

			// Remove all enemies
			Enemies.Clear ( );

			// Check for functions subscribed to the completion event
			if ( OnLevelComplete != null )
			{
				// Trigger the completion event
				OnLevelComplete ( );
			}
		}
		// Check if it is the enemies' turn
		else if ( turnIndex > PLAYER_INDEX && turnIndex < Enemies.Count && Enemies [ turnIndex ] != null )
		{
			// Wait a brief pause
			yield return new WaitForSeconds ( TURN_PAUSE );

			// Begin the next enemy's turn
			if ( Enemies [ turnIndex ] != null )
			{
				Enemies [ turnIndex ].TakeTurn ( );
			}
		}
	}
}
