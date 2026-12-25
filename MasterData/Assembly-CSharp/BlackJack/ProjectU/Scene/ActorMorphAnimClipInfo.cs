using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class ActorMorphAnimClipInfo
{
	public string name;

	public List<int> blendShapeIndexList = new List<int>();

	public List<float> blendShapeStartValueList = new List<float>();

	public bool TryGetStartValue(int p1, out float p2)
	{
		int num = blendShapeIndexList.IndexOf(p1);
		if (num >= 0)
		{
			p2 = blendShapeStartValueList.get_Item(num);
			return true;
		}
		p2 = 0f;
		return false;
	}
}
