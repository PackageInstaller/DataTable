using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHpChange : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		long maxHp = _core.Self.MaxHp;
		long hp = _core.Self.Hp;
		int x = _buffData.intParam[0] + (int)maxHp.Multi(_buffData.floatParam[0].ToFloat10000()) + (int)hp.Multi(_buffData.floatParam[1].ToFloat10000());
		bool ignoreShell = _buffData.stringParam[1].ToBool();
		x = x.Multi(GetCountBonus);
		bool in_showDamageText = _buffData.intParam[1] == 0;
		int num = _buffData.intParam[2];
		float num2 = _buffData.floatParam[2].ToFloat10000();
		if (num == 0 && num2 > 0f)
		{
			num = (int)maxHp.Multi(num2);
		}
		int num3 = _buffData.intParam[0];
		if (num3 > 0 && x > num3)
		{
			x = num3;
		}
		else if (num3 < 0 && x < num3)
		{
			x = num3;
		}
		long num4 = Misc.Clamp(_core.Hp + x, num, maxHp);
		x = (int)(num4 - _core.Hp);
		if (num4 == _core.Hp)
		{
			return;
		}
		_core.Self.ConfirmSpecialHarm(-x, this, fromBuff: true, continueBuff: false, in_showDamageText, ignoreShell);
		if (_buffData.stringParam[0].IsNullOrEmpty())
		{
			return;
		}
		CommonModel activeModel = _core.BindChar.ActiveModel;
		string[] array = _buffData.stringParam[0].Split(';');
		if (array.Length >= 2)
		{
			string bindPoint = array[1];
			bool followPos = true;
			bool followRot = false;
			if (array.Length > 2)
			{
				followPos = array[2] == "true";
			}
			if (array.Length > 3)
			{
				followRot = array[3] == "true";
			}
			Transform bindPoint2 = activeModel[bindPoint];
			_core.Self.CreateBuffEffect(array[0], _buffData.effectAlias, bindPoint2, followPos, followRot, DCombatDefine.EffectSource.Buff);
		}
	}
}
