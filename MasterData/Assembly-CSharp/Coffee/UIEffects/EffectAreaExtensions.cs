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

	public static Rect GetEffectArea(this EffectArea _1, VertexHelper _1, Rect _1, float _1 = -1f)
	{
		Rect result = default;
		switch (_1)
		{
		case EffectArea.RectTransform:
			result = _1;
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
			for (int i = 0; i < _1.currentVertCount; i++)
			{
				_1.PopulateUIVertex(ref vertex, i);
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
			result = _1;
			break;
		}
		if (0f < _1)
		{
			if (result.width < result.height)
			{
				result.width = result.height * _1;
			}
			else
			{
				result.height = result.width / _1;
			}
		}
		return result;
	}

	public static void GetPositionFactor(this EffectArea _1, int _1, Rect _1, Vector2 _1, bool _1, bool _1, out float _1, out float _1)
	{
		if (_1 && _1 == EffectArea.Character)
		{
			_1 = (_1 ? ((_1 + 3) % 4) : (_1 % 4));
			_1 = splitedCharacterPosition[_1].x;
			_1 = splitedCharacterPosition[_1].y;
		}
		else if (_1 == EffectArea.Fit)
		{
			_1 = Mathf.Clamp01((_1.x - _1.xMin) / _1.width);
			_1 = Mathf.Clamp01((_1.y - _1.yMin) / _1.height);
		}
		else
		{
			_1 = Mathf.Clamp01(_1.x / _1.width + 0.5f);
			_1 = Mathf.Clamp01(_1.y / _1.height + 0.5f);
		}
	}

	public static void GetNormalizedFactor(this EffectArea _1, int _1, Matrix2x3 _1, Vector2 _1, bool _1, out Vector2 _1)
	{
		if (_1 && _1 == EffectArea.Character)
		{
			_1 *= splitedCharacterPosition[(_1 + 3) % 4];
		}
		else
		{
			_1 *= _1;
		}
	}
}
