using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public class EnemyGroupBattleComponent : AzurUnitComponentBase
{
	public EnemyGroupUnit enemyGroup => m_Target as EnemyGroupUnit;

	public bool hasEnterBattle { get; private set; }

	public int enemyGroupLastDeadMonsterId { get; private set; }

	public event Action<EnemyGroupBattleComponent> OnEnemyGroupEnterBattle;

	public event Action<EnemyGroupBattleComponent> OnEnemyGroupLeaveBattle;

	internal override void OnInit()
	{
		if (TryGetUnitWithType<EnemyGroupUnit>(out var unit) && belongObject?.belongUnit?.node != null)
		{
			enemyGroupLastDeadMonsterId = 0;
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldEnemyGroupStateChange, OnWorldEnemyGroupStateChange);
			unit.EventOnAllEnemyCreated.Add(AutoEnterBattleAfterEntityCreated);
			if (!belongObject.belongUnit.node.autoEnterBattleAfterAllEnemyCreated)
			{
				unit.TryEnterBattleWithAround();
			}
		}
	}

	protected override void OnDispose()
	{
		if (enemyGroup != null)
		{
			enemyGroup.EventOnAllEnemyCreated.Remove(AutoEnterBattleAfterEntityCreated);
		}
		hasEnterBattle = false;
		enemyGroupLastDeadMonsterId = 0;
		OnEnemyGroupEnterBattle = null;
		OnEnemyGroupLeaveBattle = null;
		base.OnDispose();
	}

	private void AutoEnterBattleAfterEntityCreated(EnemyGroupUnit enemyGroup)
	{
		PlayableUnit playableUnit = belongObject?.belongUnit;
		if (playableUnit?.node != null && enemyGroup != null && playableUnit.node.EnemyGroupNeedAutoEnterBattle())
		{
			enemyGroup.TryEnterBattleWithAround();
		}
	}

	private void OnWorldEnemyGroupStateChange(EWorldObjectEvent evt, VarList args)
	{
		if (enemyGroup == null)
		{
			return;
		}
		PlayableUnitNode playableUnitNode = belongObject?.belongUnit?.node;
		if (playableUnitNode == null)
		{
			return;
		}
		int objId = args.GetInt(0);
		EWorldEnemyState eWorldEnemyState = (EWorldEnemyState)args.GetInt(1);
		int num = args.GetInt(2);
		if (WorldHelper.GetEnemyGroup((FightObjType)args.GetInt(3), objId) != enemyGroup)
		{
			return;
		}
		switch (eWorldEnemyState)
		{
		case EWorldEnemyState.EnteringBattle:
			hasEnterBattle = true;
			OnEnemyGroupEnterBattle?.Invoke(this);
			playableUnitNode.SetLastEnterBattleIndex(belongObject.id);
			playableUnitNode.TrySetBattleWaveMode(waveMode: true);
			break;
		case EWorldEnemyState.LeavingBattle:
			hasEnterBattle = false;
			enemyGroupLastDeadMonsterId = num;
			OnEnemyGroupLeaveBattle?.Invoke(this);
			if (num == 0)
			{
				playableUnitNode.TrySetBattleWaveMode(waveMode: false);
			}
			break;
		}
	}
}
