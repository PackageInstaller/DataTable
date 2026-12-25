using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class MajorBattleFieldMapLayout
{
	private const float ArrowSideGap = 3f;

	private const float TwoArrowMinLength = 240f;

	public static Vector2 GetCellSize(RectTransform p1)
	{
		Vector2 size = p1.rect.size;
		if (size.x <= 0f || size.y <= 0f)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 地格底板模板尺寸非法 Width:" + size.x + " Height:" + size.y, LogType.Error);
		}
		return size;
	}

	public static Vector2 GetCellCenter(int p1, int p2, Vector2 p3)
	{
		if (p1 < 0 || p2 < 0)
		{
			MajorBattleFieldLogUtil.LogRelease("大战场地格坐标非法：x=" + p1 + " y=" + p2, LogType.Error);
			return new Vector2(0f, 0f);
		}
		return new Vector2(((float)p1 + 0.5f) * p3.x, ((float)p2 + 0.5f) * p3.y);
	}

	public static Vector2 GetContentSize(int p1, int p2, Vector2 p3)
	{
		if (p1 <= 0 || p2 <= 0)
		{
			MajorBattleFieldLogUtil.LogRelease("大战场地图尺寸非法：columnCount=" + p1 + " rowCount=" + p2, LogType.Error);
			return new Vector2(0f, 0f);
		}
		return new Vector2((float)p1 * p3.x, (float)p2 * p3.y);
	}

	public static Vector2 GetRoadCenter(Vector2 p1, Vector2 p2)
	{
		return (p1 + p2) * 0.5f;
	}

	public static float GetRoadLength(Vector2 p1)
	{
		return p1.magnitude;
	}

	public static float GetRoadAngle(Vector2 p1, bool p2 = false)
	{
		return Mathf.Atan2(p1.y, p1.x) * 57.29578f + (p2 ? 180f : 0f);
	}

	public static int GetArrowCount(Vector2 p1, bool p2)
	{
		if (p2)
		{
			if (!(GetRoadLength(p1) >= 240f))
			{
				return 1;
			}
			return 2;
		}
		return 0;
	}

	public static Vector2 GetArrowPosition(Vector2 p1, int p2, int p3)
	{
		if (p2 >= 2)
		{
			return p1 * ((p3 == 0) ? (-1f) : 1f) / 6f;
		}
		return Vector2.zero;
	}

	public static Vector2 GetArrowSideOffset(Vector2 p1, bool p2, float p3, float p4)
	{
		Vector2 normalized = (p2 ? (-p1) : p1).normalized;
		Vector2 vector = new Vector2(0f - normalized.y, normalized.x);
		if (Mathf.Abs(normalized.x) >= Mathf.Abs(normalized.y) && vector.y < 0f)
		{
			vector = -vector;
		}
		return vector * (p3 * 0.5f + p4 * 0.5f + 3f);
	}
}
