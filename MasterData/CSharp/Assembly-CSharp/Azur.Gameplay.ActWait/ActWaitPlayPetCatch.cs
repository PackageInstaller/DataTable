using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.ActWait;

public class ActWaitPlayPetCatch : ActWaitBase
{
	private bool m_IsComplate;

	private float m_WaitTime = 3f;

	private bool m_IsDelay;

	private bool m_IsRealTimePetCatch;

	public override void OnCreate()
	{
		m_IsRealTimePetCatch = PetCatchManager.UseRealTimePetCatch;
		if (m_IsRealTimePetCatch)
		{
			bool flag = AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive;
			m_IsComplate = !flag;
			return;
		}
		bool flag2 = AzurWorld.PetCatchManagerMgr.IsPlayerInPetCatchState();
		m_IsDelay = !flag2;
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchEnter, OnPetCatchShow);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchStart, OnPetCatchShow);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchShowStart, OnPetCatchShow);
		AzurWorld.actWaitMgr.RegisterEvent(EActWait.OnPetCatchEnd, OnPetCatchOver);
	}

	private void OnPetCatchShow(EActWait id, VarList args)
	{
		m_IsDelay = false;
		m_IsComplate = false;
	}

	private void OnPetCatchOver(EActWait id, VarList args)
	{
		if (args.GetBool(0))
		{
			m_IsComplate = true;
		}
	}

	public override void OnClear()
	{
	}

	public override void OnDestroy()
	{
		m_IsComplate = false;
		m_WaitTime = 3f;
		m_IsDelay = false;
		m_IsRealTimePetCatch = false;
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchStart, OnPetCatchShow);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchShowStart, OnPetCatchShow);
		AzurWorld.actWaitMgr.UnregisterEvent(EActWait.OnPetCatchEnd, OnPetCatchOver);
	}

	public override void OnInit(ActWaitGroupData initData = null)
	{
		base.OnInit(initData);
	}

	public override void OnRefresh(ActWaitGroupData refData = null)
	{
		base.OnRefresh(refData);
	}

	public override void OnUpdate(float deltaTime)
	{
		if (m_IsRealTimePetCatch)
		{
			if (!m_IsComplate && (AzurWorld.PetCatchManagerMgr == null || !AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive))
			{
				m_IsComplate = true;
			}
		}
		else if (!m_IsDelay)
		{
			if (!(EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity))
			{
				m_IsComplate = true;
				return;
			}
			HeroCatchState heroCatchState = heroEntity.data.catchProperty.heroCatchState;
			m_IsComplate = heroCatchState == HeroCatchState.CatchStop;
		}
		else if (m_WaitTime > 0f)
		{
			m_WaitTime -= deltaTime;
		}
		else
		{
			m_IsComplate = true;
		}
	}

	public override bool IsComplete()
	{
		return m_IsComplate;
	}
}
