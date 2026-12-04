using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace IQIGame.Onigao.Logic;

public static class LgMathConst
{
	private static Dictionary<int, float> _CosValueMap;

	public static ReadOnlyDictionary<int, float> CosValueMap { get; }

	static LgMathConst()
	{
		_CosValueMap = new Dictionary<int, float>
		{
			{ 0, 1f },
			{ 15, 0.9659258f },
			{ 30, 0.8660254f },
			{ 45, 0.7071068f },
			{ 60, 0.5f },
			{ 75, 0.258819f },
			{ 90, 0f },
			{ 105, -0.258819f },
			{ 120, -0.5f },
			{ 135, -0.7071068f },
			{ 150, -0.8660254f },
			{ 165, -0.9659258f },
			{ 180, -1f }
		};
		CosValueMap = new ReadOnlyDictionary<int, float>(_CosValueMap);
	}
}
