using UnityEngine;

public class FoodObject : CellObject
{
	// The audio clip for the sound effect of consuming this food
	[SerializeField]
	private AudioClip sfx;

	[SerializeField]
	private int healthGain;

	[SerializeField]
	private int energyGain;

	// FoodObject.PlayerEntered is called when the player enters a cell with food in it
	public override void PlayerEntered ( )
	{
		// Gain health for the player
		PlayerController.Stats.CurrentHealth += healthGain;

		// Gain energy for the player
		PlayerController.Stats.CurrentEnergy += energyGain;

		// Increment stats
		PlayerController.Stats.FoodCount++;

		// Play the sound effect
		AudioController.Instance.PlaySFX ( sfx );

		// Destroy the food
		Destroy ( gameObject );
	}
}
