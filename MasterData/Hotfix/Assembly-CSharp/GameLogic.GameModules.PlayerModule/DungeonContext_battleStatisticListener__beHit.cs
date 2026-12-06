using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__beHit : DungeonContext_battleStatisticListener
{
	private int _counter;

	private int _owner = -1;

	public DungeonContext_battleStatisticListener__beHit()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(callback_CombatHarmConfirm);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_owner = in_addedParam;
	}

	public override int GetValue()
	{
		return _counter;
	}

	private void callback_CombatHarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (in_foot != null && in_ass != null && in_ass.Team != null && LC != null && !LC.IsRecordStopped && (bulletData == null || !DCombatBulletSkill.InTrait(bulletData.result, DCombatDefine.BulletResult.Heal)) && in_ass.Team.ID == _owner)
		{
			_counter++;
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__beHit>()?.Invoke(_owner, _counter);
		}
	}
}
