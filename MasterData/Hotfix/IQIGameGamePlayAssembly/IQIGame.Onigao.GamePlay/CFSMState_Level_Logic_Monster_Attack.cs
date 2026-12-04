using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMState_Level_Logic_Monster_Attack : CFSMState<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	private float attackDelayTimer;

	private LevelPlayer lockingEntityPlayer;

	public override void OnInit()
	{
	}

	public override void OnEnter(int prevStateId)
	{
		lockingEntityPlayer = data.lockingEntity.player;
		if (data.alertValue != 0f)
		{
			data.alertValue = 0f;
		}
		data.lockingEntityBeforeAttack = data.lockingEntity;
		data.lockingEntity = null;
		lockingEntityPlayer.region.NotifyMonsterAttack(lockingEntityPlayer, entity);
	}

	public override void OnUpdate(float deltaTime)
	{
		attackDelayTimer += deltaTime;
		if (attackDelayTimer > 0.6f)
		{
			entity.Attack(lockingEntityPlayer);
		}
	}

	public override void OnExit()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
		attackDelayTimer = 0f;
		lockingEntityPlayer = null;
	}
}
