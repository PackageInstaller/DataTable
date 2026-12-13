using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphAnimClipInfo
{
	public string name;

	public List<int> blendShapeIndexList = new List<int>();

	public List<float> blendShapeStartValueList = new List<float>();

	public bool TryGetStartValue(int _1, out float _1)
	{
		int num = blendShapeIndexList.IndexOf(_1);
		if (num >= 0)
		{
			_1 = blendShapeStartValueList.get_Item(num);
			return true;
		}
		_1 = 0f;
		return false;
	}
}
