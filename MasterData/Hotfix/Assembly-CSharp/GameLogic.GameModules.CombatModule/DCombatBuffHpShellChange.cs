using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHpShellChange : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		if (_buffData.stringParam[0].IsNullOrEmpty())
		{
			return;
		}
		DCombatBuff oneBuffOfAlias = _core.Self.GetOneBuffOfAlias(_buffData.stringParam[0]);
		if (oneBuffOfAlias != null)
		{
			DCombater dCombater = ((_buffData.intParam[0] > 0) ? _core.Self : _instigator?.combater);
			if (dCombater != null)
			{
				CharacterAttribKey key = (CharacterAttribKey)_buffData.intParam[1];
				float mul = _buffData.floatParam[0].ToFloat10000();
				int num = dCombater.GetAttributeValue(key).Multi(mul);
				num += _buffData.intParam[2];
				num = num.Multi(GetCountBonus);
				_core.ChangeHpShell(oneBuffOfAlias, num, _instigator?.combater);
			}
		}
	}
}
