using UnityEngine;

public static class BOOLIPPKAID
{
	public static Vector2 NNCHHAECEPL(NOANIJLEAEA MOMKFFADDKH)
	{
		return MOMKFFADDKH switch
		{
			NOANIJLEAEA.TopLeft => new Vector2(0f, 1f), 
			NOANIJLEAEA.Left => new Vector2(0f, 0.5f), 
			NOANIJLEAEA.BottomLeft => new Vector2(0f, 0f), 
			NOANIJLEAEA.Top => new Vector2(0.5f, 1f), 
			NOANIJLEAEA.Center => new Vector2(0.5f, 0.5f), 
			NOANIJLEAEA.Bottom => new Vector2(0.5f, 0f), 
			NOANIJLEAEA.TopRight => new Vector2(1f, 1f), 
			NOANIJLEAEA.Right => new Vector2(1f, 0.5f), 
			NOANIJLEAEA.BottomRight => new Vector2(1f, 0f), 
			_ => new Vector2(0.5f, 0.5f), 
		};
	}
}
