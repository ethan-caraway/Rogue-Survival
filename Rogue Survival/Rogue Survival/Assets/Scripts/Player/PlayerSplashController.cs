using DG.Tweening;
using System.Collections;
using UnityEngine;

public class PlayerSplashController : MonoBehaviour
{
	// The target Y position the splash animation should move toward
	private const float TARGET_POSITION_Y = 50f;

	// The duration of the splash animation
	private const float SPLASH_DURATION = 0.5f;

	// The template for splash elements
	[SerializeField]
	private PlayerSplash splashPrefab;

	// CreateHealthSplash is called to create a splash animation for the health stat
	public void CreateHealthSplash ( int value, float delay )
	{
		// Create a new splash element
		PlayerSplash splash = Instantiate ( splashPrefab, transform );

		// Populate the splash
		splash.SetHealth ( value );

		// Animate the splash
		StartCoroutine ( AnimateSplash ( splash.GetComponent<RectTransform> ( ), delay ) );
	}

	// CreateDefenseSplash is called to create a splash animation for the defense stat
	public void CreateDefenseSplash ( int value, float delay )
	{
		// Create a new splash element
		PlayerSplash splash = Instantiate ( splashPrefab, transform );

		// Populate the splash
		splash.SetDefense ( value );

		// Animate the splash
		StartCoroutine ( AnimateSplash ( splash.GetComponent<RectTransform> ( ), delay ) );
	}

	// AnimateSplash is called to create a splash animation
	private IEnumerator AnimateSplash ( RectTransform rect, float delay )
	{
		// Wait for delay
		yield return new WaitForSeconds ( delay );

		// Display the splash element
		rect.gameObject.SetActive ( true );

		// Animate the splash upward then delete it
		rect.DOAnchorPosY ( TARGET_POSITION_Y, SPLASH_DURATION )
			.SetEase ( Ease.OutQuad )
			.OnComplete ( DeleteCallback );

		// The callback for deleting the element
		void DeleteCallback ( )
		{
			Destroy ( rect.gameObject );
		}
	}
}
