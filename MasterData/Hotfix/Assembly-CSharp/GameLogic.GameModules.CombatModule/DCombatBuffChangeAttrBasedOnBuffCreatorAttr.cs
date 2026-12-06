using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeAttrBasedOnBuffCreatorAttr : DCombatBuff
{
	private long _changeValue;

	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (Instigator != null && Instigator.attributes != null)
		{
			int in_attr = _buffData.intParam[0];
			int num = _buffData.intParam[1];
			float num2 = _buffData.floatParam[0].ToFloat10000();
			int num3 = _buffData.intParam[2];
			string text = _buffData.stringParam[0];
			bool ignoreShell = _buffData.stringParam[1].ToBool();
			_changeValue = 0L;
			CharacterAttribKey key = (CharacterAttribKey)num;
			_changeValue = Instigator.attributes.Get(key);
			_changeValue = _changeValue.Multi(GetCountBonus * num2);
			if (num3 != 0)
			{
				_changeValue = ((Mathf.Abs(_changeValue) < (float)Mathf.Abs(num3)) ? _changeValue : num3);
			}
			if (text.IsNullOrEmpty())
			{
				changeAttr(in_attr, _changeValue);
			}
			else if (text == "HPChange")
			{
				_changeValue += _buffData.intParam[3].Multi(GetCountBonus);
				_core.Self.ConfirmSpecialHarm(-_changeValue, this, fromBuff: true, continueBuff: true, in_showDamageText: true, ignoreShell);
			}
		}
	}

	public override void Cancel()
	{
		if (_buffData.stringParam[0].IsNullOrEmpty())
		{
			int in_attr = _buffData.intParam[0];
			changeAttr(in_attr, -1 * _changeValue);
		}
	}

	private void changeAttr(int in_attr, long in_changeValue)
	{
		if (Instigator != null)
		{
			float hpRatio = _core.Self.HpRatio;
			int num = _core.attributes.Get((CharacterAttribKey)in_attr);
			_core.attributes.Set((CharacterAttribKey)in_attr, (int)(num + in_changeValue));
			_core.Self.CheckSkillAux(43, null, _core.Self, new long[1] { in_attr });
			if (in_attr == 0)
			{
				_core.ResetHp(hpRatio);
			}
		}
	}
}
