using UnityEngine;

public static class NHMPIALLAMI
{
	public static Vector2 NNCHHAECEPL(GGGMOLEHPAO MOMKFFADDKH)
	{
		return MOMKFFADDKH switch
		{
			GGGMOLEHPAO.TopLeft => new Vector2(0f, 1f), 
			GGGMOLEHPAO.Left => new Vector2(0f, 0.5f), 
			GGGMOLEHPAO.BottomLeft => new Vector2(0f, 0f), 
			GGGMOLEHPAO.Top => new Vector2(0.5f, 1f), 
			GGGMOLEHPAO.Center => new Vector2(0.5f, 0.5f), 
			GGGMOLEHPAO.Bottom => new Vector2(0.5f, 0f), 
			GGGMOLEHPAO.TopRight => new Vector2(1f, 1f), 
			GGGMOLEHPAO.Right => new Vector2(1f, 0.5f), 
			GGGMOLEHPAO.BottomRight => new Vector2(1f, 0f), 
			_ => new Vector2(0.5f, 0.5f), 
		};
	}
}
