using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
	// The scene name for character selection
	private const string CHARACTER_SELECT_SCENE = "CharacterSelect";

	// NewRun is called to begin a new game
	public void NewRun ( )
	{
		// Load the character select scene
		SceneManager.LoadScene ( CHARACTER_SELECT_SCENE );
	}

	// Quit is called to exit the game
	public void Quit ( )
	{
		// Exit the game
		Application.Quit ( );
	}
}
