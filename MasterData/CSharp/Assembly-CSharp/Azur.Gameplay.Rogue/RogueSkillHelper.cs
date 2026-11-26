using System;
using UnityEngine;

namespace Azur.Gameplay.Rogue;

public static class RogueSkillHelper
{
	public const int CURVED_GAP = 400;

	public const int MAX_SLOT_COUNT = 25;

	public static Vector2 GetSkillLocalPos(Vector2 centerLocal, int ringIndex, int slotIndex, int ringSpacing = 400, int maxSlotCount = 25)
	{
		if (maxSlotCount <= 1)
		{
			return centerLocal + Vector2.down * ringIndex * ringSpacing;
		}
		float num = ringIndex * ringSpacing;
		float num2 = MathF.PI / (float)(maxSlotCount - 1);
		float f = MathF.PI - (float)(slotIndex - 1) * num2;
		float x = centerLocal.x + Mathf.Cos(f) * num;
		float y = centerLocal.y - Mathf.Sin(f) * num;
		return new Vector2(x, y);
	}

	public static Vector3 GetSkillRotation(int slotIndex, int maxSlotCount = 25)
	{
		if (maxSlotCount <= 1)
		{
			return Vector3.zero;
		}
		float num = 180f / (float)(maxSlotCount - 1);
		float z = (float)(slotIndex - 1) * num - 90f;
		return new Vector3(0f, 0f, z);
	}
}
