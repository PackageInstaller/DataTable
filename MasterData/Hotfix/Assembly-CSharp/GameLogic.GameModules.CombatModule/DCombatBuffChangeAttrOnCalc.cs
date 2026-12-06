using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeAttrOnCalc : DCombatBuff
{
	public CharacterAttribKey key = CharacterAttribKey.None;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		if (_buffData.stringParam[1].IsNullOrEmpty())
		{
			key = (CharacterAttribKey)_buffData.intParam[1];
		}
	}

	public int GetCalcValue()
	{
		int num = (int)_buffData.floatParam[0];
		int num2 = (int)_buffData.floatParam[1];
		int num3 = (int)_buffData.floatParam[2];
		float num4 = _buffData.floatParam[3].ToFloat10000();
		int num5 = _buffData.intParam[2];
		int num6 = 0;
		if (num4 > 0f)
		{
			int x = _core.Self.BaseAttributes.Get(key);
			num3 += x.Multi(num4);
		}
		if (_buffData.stringParam[0].IsNullOrEmpty())
		{
			CharacterAttribKey characterAttribKey = (CharacterAttribKey)_buffData.intParam[0];
			if (characterAttribKey == key)
			{
				return 0;
			}
			num6 = _core.Self.GetAttributeValue(characterAttribKey);
		}
		else
		{
			num6 = _core.Self.GetSpecialValue(_buffData.stringParam[0]);
		}
		int num7 = 0;
		if (num >= 0)
		{
			if (num6 > num)
			{
				num7 = (num6 - num) / num2 * num3;
			}
		}
		else
		{
			num = -num;
			if (num6 < num)
			{
				num7 = (num - num6) / num2 * num3;
			}
		}
		if (num5 > 0)
		{
			num7 = Math.Min(num5, num7);
		}
		return num7;
	}
}
