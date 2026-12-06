using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffBurning : DCombatBuff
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
		DCombatDefine.CombatContext in_defender = _core.Self.SnapshotCombatContext();
		int num = 1;
		int in_fire = new DCombatCalculator(in_defender, _instigator).CalcSameReactionBuffDamage(num, GetCountBonus);
		HarmValue harmValue = new HarmValue(num, 0, 0, in_fire, 0, 0, 0, in_physicCritical: false, in_fireCritical: false, in_thunderCritical: false, in_iceCritical: false, in_windCritical: false, 0, 0, 2);
		_core.Self.ConfirmSpecialHarm2(harmValue, this, fromBuff: true, Cycle > 0f);
	}

	protected override void LifeExtend()
	{
		base.LifeExtend();
		_life *= 1f - _core.Self.GetAttributeValue(CharacterAttribKey.BurningResist).ToFloat10000();
	}
}
