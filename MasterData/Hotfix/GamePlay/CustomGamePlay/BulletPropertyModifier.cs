using System;
using cfg.common;

namespace CustomGamePlay;

[Serializable]
public struct BulletPropertyModifier
{
	public int bulletTags;

	public EModifyType modifyType;

	public float modifyNum;

	public EPropertyEnum property;

	public float ApplyPropertyModifier(int bulletTag, float value, int stack)
	{
		float result = value;
		if (bulletTags != bulletTag)
		{
			return result;
		}
		if (modifyType == EModifyType.Add)
		{
			result = value + modifyNum * (float)stack;
		}
		else if (modifyType == EModifyType.Multiplication)
		{
			result = value * modifyNum * (float)stack;
		}
		return result;
	}
}
