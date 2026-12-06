using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffShieldPointShell : DCombatBuff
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
		DCombatDefine.CombatContext combatContext = _core.Self.SnapshotCombatContext();
		bool flag = _buffData.intParam[0] == 1;
		CharacterAttribKey key = (CharacterAttribKey)_buffData.intParam[1];
		float num = _buffData.floatParam[0].ToFloat10000();
		long x = (long)((float)(flag ? combatContext.attributes.Get(key) : _instigator.attributes.Get(key)) * num);
		x = x.Multi(GetCountBonus);
		_core.AddSheildPointShell(this, x);
	}

	public override void Cancel()
	{
		_core.RemoveShieldPointShell(this);
	}
}
