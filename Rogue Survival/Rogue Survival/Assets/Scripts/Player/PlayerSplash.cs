using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerSplash : MonoBehaviour
{
	// The Image element for the splash
	[SerializeField]
	private Image icon;

	// The text element for the splash
	[SerializeField]
	private TMP_Text statText;

	// The sprite for the health icon
	[SerializeField]
	private Sprite healthSprite;

	// The color for the health icon
	[SerializeField]
	private Color32 healthColor;

	// The sprite for the defense icon
	[SerializeField]
	private Sprite defenseSprite;

	// The color for the defense icon
	[SerializeField]
	private Color32 defenseColor;

	// SetHealth is called to display a health splash
	public void SetHealth ( int value )
	{
		// Set the health icon sprite
		icon.sprite = healthSprite;

		// Set the health icon color
		icon.color = healthColor;

		// Set the stat value
		statText.text = value.ToString ( );

		// Check for negative value
		if ( value < 0 )
		{
			// Set the color to red
			statText.color = Color.red;
		}
		else
		{
			// Set the color to white
			statText.color = Color.white;
		}
	}

	// SetDefense is called to display a health splash
	public void SetDefense ( int value )
	{
		// Set the defense icon sprite
		icon.sprite = defenseSprite;

		// Set the defense icon color
		icon.color = defenseColor;

		// Set the stat value
		statText.text = value.ToString ( );

		// Set the color to white
		statText.color = Color.white;
	}
}
