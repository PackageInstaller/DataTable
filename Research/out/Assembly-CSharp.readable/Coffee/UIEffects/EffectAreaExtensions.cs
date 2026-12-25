using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

public static class EffectAreaExtensions
{
	private static readonly Rect rectForCharacter = new Rect(0f, 0f, 1f, 1f);

	private static readonly Vector2[] splitedCharacterPosition = new Vector2[4]
	{
		Vector2.up,
		Vector2.one,
		Vector2.right,
		Vector2.zero
	};

	public static Rect GetEffectArea(this EffectArea p1, VertexHelper p2, Rect p3, float p4 = -1f)
	{
		Rect result = default;
		switch (p1)
		{
		case EffectArea.RectTransform:
			result = p3;
			break;
		case EffectArea.Character:
			result = rectForCharacter;
			break;
		case EffectArea.Fit:
		{
			UIVertex vertex = default;
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			for (int i = 0; i < p2.currentVertCount; i++)
			{
				p2.PopulateUIVertex(ref vertex, i);
				float x = vertex.position.x;
				float y = vertex.position.y;
				num = Mathf.Min(num, x);
				num2 = Mathf.Min(num2, y);
				num3 = Mathf.Max(num3, x);
				num4 = Mathf.Max(num4, y);
			}
			result.Set(num, num2, num3 - num, num4 - num2);
			break;
		}
		default:
			result = p3;
			break;
		}
		if (0f < p4)
		{
			if (result.width < result.height)
			{
				result.width = result.height * p4;
			}
			else
			{
				result.height = result.width / p4;
			}
		}
		return result;
	}

	public static void GetPositionFactor(this EffectArea p1, int p2, Rect p3, Vector2 p4, bool p5, bool p6, out float p7, out float p8)
	{
		if (p5 && p1 == EffectArea.Character)
		{
			p2 = (p6 ? ((p2 + 3) % 4) : (p2 % 4));
			p7 = splitedCharacterPosition[p2].x;
			p8 = splitedCharacterPosition[p2].y;
		}
		else if (p1 == EffectArea.Fit)
		{
			p7 = Mathf.Clamp01((p4.x - p3.xMin) / p3.width);
			p8 = Mathf.Clamp01((p4.y - p3.yMin) / p3.height);
		}
		else
		{
			p7 = Mathf.Clamp01(p4.x / p3.width + 0.5f);
			p8 = Mathf.Clamp01(p4.y / p3.height + 0.5f);
		}
	}

	public static void GetNormalizedFactor(this EffectArea p1, int p2, Matrix2x3 p3, Vector2 p4, bool p5, out Vector2 p6)
	{
		if (p5 && p1 == EffectArea.Character)
		{
			p6 = p3 * splitedCharacterPosition[(p2 + 3) % 4];
		}
		else
		{
			p6 = p3 * p4;
		}
	}
}
