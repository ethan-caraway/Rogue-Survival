using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectController : MonoBehaviour
{
	// The name of the first level scene
	private const string URBAN_SCENE = "Urban";

	// The UI elements display each character's stats
	[SerializeField]
	private CharacterSelectStats [ ] statDisplays;

	// The scriptable objects containing the data for each character
	[SerializeField]
	private CharacterScriptableObject [ ] stats;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	private void Start ( )
	{
		// Display each character's stats
		for ( int i = 0; i < statDisplays.Length; i++ )
		{
			statDisplays [ i ].SetStats ( stats [ i ] );
		}
	}

	// SelectCharacter is called when a character is selected for a run
	public void SelectCharacter ( int index )
	{
		// Set the character
		GameMediator.CharacterData = stats [ index ];

		// Begin run
		SceneManager.LoadScene ( URBAN_SCENE );
	}
}
