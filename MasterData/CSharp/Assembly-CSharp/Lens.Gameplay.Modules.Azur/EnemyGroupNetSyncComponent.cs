using Azur.Gameplay.Units;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupNetSyncComponent : AzurUnitComponent
{
	public EnemyGroupUnit BelongGroup => (EnemyGroupUnit)m_Target;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public virtual void SendEnterBattle(int monsterEntityId = 0, EWorldEnemyStartFightType startFightType = EWorldEnemyStartFightType.BeHit)
	{
	}

	public virtual void SendLeaveBattle()
	{
	}

	public virtual void SendReset()
	{
	}
}
