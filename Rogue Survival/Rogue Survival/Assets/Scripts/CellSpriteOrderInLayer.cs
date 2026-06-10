using UnityEngine;

public class CellSpriteOrderInLayer : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer spriteRender;

	// OrderInLayer is called to update a sprite's order in layer based on its position within the grid
	public void OrderInLayer ( Vector2Int cell )
	{
		spriteRender.sortingOrder = 100 - ( cell.y * 10 );
	}
}
