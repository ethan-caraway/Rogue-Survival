using UnityEngine;

[CreateAssetMenu ( fileName = "Character", menuName = "Scriptable Objects/Character" )]
public class CharacterScriptableObject : ScriptableObject
{
	// The animator controller for the character
	[SerializeField]
	private RuntimeAnimatorController characterAnimator;
	
	// The character's health stat
	[SerializeField]
	private int health;

	// The character's energy stat
	[SerializeField]
	private int energy;

	// The character's attack stat
	[SerializeField]
	private int attack;

	// The character's defense stat
	[SerializeField]
	private int defense;

	// The animator controller for the character
	public RuntimeAnimatorController CharacterAnimator
	{
		get
		{
			return characterAnimator;
		}
	}

	// The character's health stat
	public int Health
	{
		get
		{
			return health;
		}
	}

	// The character's energy stat
	public int Energy
	{
		get
		{
			return energy;
		}
	}

	// The character's attack stat
	public int Attack
	{
		get
		{
			return attack;
		}
	}

	// The character's defense stat
	public int Defense
	{
		get
		{
			return defense;
		}
	}
}
