using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class LevelMathUtil
{
	public const float RectTriggerHeight = 2f;

	public static Vector3 MoveInDirection(Vector3 position, Quaternion rotation, float distance)
	{
		Vector3 vector = rotation * Vector3.forward;
		vector *= distance;
		return position + vector;
	}

	public static Vector3 Rect2OBBSize(IQIGame.Onigao.Game.RectInt rect)
	{
		return GameMathUtil.Rect2OBBSize(rect, 2f);
	}
}
