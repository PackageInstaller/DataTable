using System.Collections.Generic;

namespace BlackJack.ProjectU.Scene;

public class ActorMorphLayer
{
	public struct OverrideValue
	{
		public int blendShapeIndex;

		public float value;

		public float rate;

		public bool isActive;
	}

	public int index;

	public string curClipName;

	public bool isFading;

	public float fadeTime;

	public List<OverrideValue> overrideList = new List<OverrideValue>();

	public void SetOverride(int p1, float p2, float p3)
	{
		int num = GetOverride(p1);
		OverrideValue value = new OverrideValue
		{
			value = p2,
			rate = p3,
			isActive = true,
			blendShapeIndex = p1
		};
		overrideList.set_Item(num, value);
	}

	public void ResetOverride(int p1)
	{
		int num = GetOverride(p1);
		OverrideValue value = new OverrideValue
		{
			isActive = false,
			blendShapeIndex = p1
		};
		overrideList.set_Item(num, value);
	}

	private int GetOverride(int p1)
	{
		for (int i = 0; i < overrideList.Count; i++)
		{
			if (overrideList.get_Item(i).isActive && overrideList.get_Item(i).blendShapeIndex == p1)
			{
				return i;
			}
		}
		for (int j = 0; j < overrideList.Count; j++)
		{
			if (!overrideList.get_Item(j).isActive)
			{
				return j;
			}
		}
		overrideList.Add(default);
		return overrideList.Count - 1;
	}
}
