using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__beHitByTrap : DungeonContext_battleStatisticListener
{
	private int _counter;

	public DungeonContext_battleStatisticListener__beHitByTrap()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(callBack_Signal_Combat__HarmConfirm);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(callBack_Signal_Combat__HarmConfirm);
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callBack_Signal_Combat__HarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if ((bulletData == null || !DCombatBulletSkill.InTrait(bulletData.result, DCombatDefine.BulletResult.Heal)) && in_ass != null && in_ass.InManual && in_foot != null && in_foot.BindChar != null && in_foot.BindChar.Trait != null && in_foot.BindChar.Trait.Check(TagEnum.Object))
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__beHitByTrap>()?.Invoke(_counter);
		}
	}
}
