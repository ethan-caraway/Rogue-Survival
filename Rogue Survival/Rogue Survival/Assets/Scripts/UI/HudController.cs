using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HudController : MonoBehaviour
{
	// The name of the first level scene
	private const string URBAN_SCENE = "Urban";

	// The name of the main menu scene
	private const string MAIN_MENU_SCENE = "MainMenu";

	// The name of the character select scene
	private const string CHARACTER_SELECT_SCENE = "CharacterSelect";

	// The mediator for the game
	[SerializeField]
	private GameMediator mediator;

	// The UI element containing the HUD elements
	[SerializeField]
	private GameObject hudContainer;

	// The text element for displaying the level
	[SerializeField]
	private TMP_Text levelText;

	// The text element for displaying the turn
	[SerializeField]
	private TMP_Text turnText;

	// The text element for displaying the player's health stat
	[SerializeField]
	private TMP_Text healthText;

	// The text element for displaying the player's energy stat
	[SerializeField]
	private TMP_Text energyText;

	// The text element for displaying the player's attack stat
	[SerializeField]
	private TMP_Text attackText;

	// The text element for displaying the player's defense stat
	[SerializeField]
	private TMP_Text defenseText;

	// The UI element containing the game over menu
	[SerializeField]
	private GameObject gameOverContainer;

	// The text element for the title of the game over menu
	[SerializeField]
	private TMP_Text titleText;

	// The button element for the retry button in the game over menu 
	[SerializeField]
	private GameObject retryButton;

	// The text element for displaying the game summary in the game over menu
	[SerializeField]
	private TMP_Text summaryText;

	// The text element for displaying the distance traveled stat
	[SerializeField]
	private TMP_Text distanceStatText;

	// The text element for displaying the food consumed stat
	[SerializeField]
	private TMP_Text foodStatText;

	// The text element for displaying the enemies killed stat
	[SerializeField]
	private TMP_Text killStatText;

	// The text element for displaying the obstacles destroyed stat
	[SerializeField]
	private TMP_Text obstacleStatText;

	// The color associated with the energy stat
	[SerializeField]
	private Color32 energyColor;

	// Init is called to initialize the HUD
	public void Init ( )
	{
		// Subscribe to the OnTick event
		mediator.Turn.OnTick += UpdateHUD;

		// Subscribe to the OnGameOver event
		mediator.Turn.OnGameOver += DisplayGameOver;
	}

	// UpdateHUD is called to update the turn display in the HUD
	public void UpdateHUD ( int turn )
	{
		// Display the current level
		levelText.text = $"Day {GameMediator.CurrentLevel}";

		// Display the current turn
		turnText.text = $"Turn {turn}";

		// Display the player's current stats
		UpdateStats ( );
	}

	// DisplayGameOver is called to display the game over menu for a win or loss
	public void DisplayGameOver ( bool isWin )
	{
		// Hide the HUD
		hudContainer.SetActive ( false );

		// Display the game over menu
		gameOverContainer.SetActive ( true );

		// Check for win
		if ( isWin )
		{
			// Display a win
			titleText.text = "Congratulations";
		}
		else
		{
			// Display a loss
			titleText.text = "Game Over";
		}

		// Check total number of days survived
		if ( GameMediator.CurrentLevel > 1 )
		{
			// Display the summary
			summaryText.text = $"You survived {GameMediator.CurrentLevel} days";
		}
		else
		{
			// Display the summary
			summaryText.text = $"You survived {GameMediator.CurrentLevel} day";
		}

		// Display the player stats for the run
		distanceStatText.text = $"{PlayerController.Stats.DistanceTraveled}m";
		foodStatText.text = PlayerController.Stats.FoodCount.ToString ( );
		killStatText.text = PlayerController.Stats.KillCount.ToString ( );
		obstacleStatText.text = PlayerController.Stats.ObstaclesDestroyed.ToString ( );
	}

	// Retry is called to restart a run of the game
	public void Retry ( )
	{
		// Reset the level
		mediator.ResetRun ( );

		// Reload the first level
		SceneManager.LoadScene ( URBAN_SCENE );
	}

	// ChangeCharacter is called to load the character select menu of the game
	public void ChangeCharacter ( )
	{
		// Clear the player data
		PlayerController.Stats = null;

		// Load the main menu
		SceneManager.LoadScene ( CHARACTER_SELECT_SCENE );
	}

	// MainMenu is called to load the main menu of the game
	public void MainMenu ( )
	{
		// Clear the player data
		PlayerController.Stats = null;

		// Load the main menu
		SceneManager.LoadScene ( MAIN_MENU_SCENE );
	}

	// UpdateStats is called to update the stats displayed in the HUD
	private void UpdateStats ( )
	{
		// Display the player's current health
		healthText.text = $"{PlayerController.Stats.CurrentHealth}/{PlayerController.Stats.MaxHealth}";

		// Get the current energy color
		string currentSpeedColor = "white";

		// Check for increased current energy
		if ( PlayerController.Stats.CurrentEnergy > PlayerController.Stats.MaxEnergy )
		{
			// Make current energy green
			currentSpeedColor = $"#{ColorUtility.ToHtmlStringRGB ( energyColor )}";
		}

		// Get the max energy color
		string maxSpeedColor = "white";

		// Check for lowered energy
		if ( PlayerController.Stats.MaxEnergy < PlayerController.Stats.InitialMaxEnergy )
		{
			// Make max energy red
			maxSpeedColor = "red";
		}

		// Display the player's current energy
		energyText.text = $"<color={currentSpeedColor}>{PlayerController.Stats.CurrentEnergy}</color>/<color={maxSpeedColor}>{PlayerController.Stats.MaxEnergy}</color>";

		// Check for lowered attack
		if ( PlayerController.Stats.Attack < PlayerController.Stats.InitialAttack )
		{
			// Make attack stat red
			attackText.color = Color.red;
		}
		else
		{
			// Make attack stat white
			attackText.color = Color.white;
		}

		// Display the player's current attack
		attackText.text = PlayerController.Stats.Attack.ToString ( );

		// Display the player's current defense
		defenseText.text = PlayerController.Stats.Defense.ToString ( );
	}

	// DisplayGameOver is called to display the game over menu
	private void DisplayGameOver ( )
	{
		// Display a loss
		DisplayGameOver ( false );
	}
}
