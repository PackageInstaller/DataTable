using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIUniAnim
{
	public const float MaxScale = 5f;

	public const float MinScale = 0.5f;

	public static Vector2 MaxDragDelta = new Vector2(500f, 500f);

	public static Vector2 MinDragDelta = new Vector2(-500f, -500f);

	public const int Morning = 6;

	public const int AfterNoon = 12;

	public const int Night = 18;

	public const string Live2DDefaultExpression = "Live2D_face_idle";
}
