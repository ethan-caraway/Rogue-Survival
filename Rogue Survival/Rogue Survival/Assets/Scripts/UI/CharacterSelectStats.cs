using TMPro;
using UnityEngine;

public class CharacterSelectStats : MonoBehaviour
{
	// The text element displaying the health stat
	[SerializeField]
	private TMP_Text healthText;

	// The text element displaying the energy stat
	[SerializeField]
	private TMP_Text energyText;

	// The text element displaying the attack stat
	[SerializeField]
	private TMP_Text attackText;

	// The text element displaying the defense stat
	[SerializeField]
	private TMP_Text defenseText;

	// SetStats is called to display the stats for a character
	public void SetStats ( CharacterScriptableObject stats )
	{
		// Display the character stats
		healthText.text = stats.Health.ToString ( );
		energyText.text = stats.Energy.ToString ( );
		attackText.text = stats.Attack.ToString ( );
		defenseText.text = stats.Defense.ToString ( );
	}
}
