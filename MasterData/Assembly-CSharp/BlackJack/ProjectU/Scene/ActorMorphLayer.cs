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

	public void SetOverride(int _1, float _1, float _1)
	{
		int num = GetOverride(_1);
		OverrideValue value = new OverrideValue
		{
			value = _1,
			rate = _1,
			isActive = true,
			blendShapeIndex = _1
		};
		overrideList.set_Item(num, value);
	}

	public void ResetOverride(int _1)
	{
		int num = GetOverride(_1);
		OverrideValue value = new OverrideValue
		{
			isActive = false,
			blendShapeIndex = _1
		};
		overrideList.set_Item(num, value);
	}

	private int GetOverride(int _1)
	{
		for (int i = 0; i < overrideList.Count; i++)
		{
			if (overrideList.get_Item(i).isActive && overrideList.get_Item(i).blendShapeIndex == _1)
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
