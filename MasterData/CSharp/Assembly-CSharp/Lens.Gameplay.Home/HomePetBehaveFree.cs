namespace Lens.Gameplay.Home;

public class HomePetBehaveFree : HomePetBehaveBase
{
	private bool m_Started;

	protected override void OnReset()
	{
		m_Started = false;
		m_AITreeStoped = false;
	}

	protected override void OnStart()
	{
		if (petEntity != null)
		{
			CheckStartParam();
		}
	}

	private void CheckStartParam()
	{
		if (!m_Started && !m_AITreeStoped)
		{
			m_Started = true;
			petEntity.SetTreeBlackboard("isWorkPause", m_Pet.storeData.workPause || m_Pet.storeData.canteenId != 0);
			petEntity.SetTreeBlackboard("subBehaviourTree", 0);
		}
	}

	protected override void OnStop()
	{
	}

	protected override void OnStatusChange()
	{
	}

	protected override void OnUpdate()
	{
		if (Pause || m_Pet.storeData == null || petEntity == null)
		{
			return;
		}
		_CheckBehaveTreeStatus();
		if (!m_AITreeStoped)
		{
			CheckStartParam();
			if (m_WorkStatus == WorkInnerStatus.Eating)
			{
				_CheckEatComplete();
			}
			else if (m_Pet.IsWork())
			{
				Stop();
			}
			else
			{
				_CheckEat();
			}
		}
	}
}
