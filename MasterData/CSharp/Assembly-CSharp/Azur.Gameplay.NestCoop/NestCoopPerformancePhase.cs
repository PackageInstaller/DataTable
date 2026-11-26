using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.NestCoop;

public class NestCoopPerformancePhase : BaseNestCoopPhase
{
	private bool m_PerformanceComplete;

	private bool m_IsWaitingForPages;

	private const string PAGE_NEST_TEAM = "pageNestTeam";

	private const string PAGE_COMMON_CUT_IN = "pageCommonCutIn";

	public override ENestCoopPhaseType PhaseType => ENestCoopPhaseType.Performance;

	public NestCoopPerformancePhase(IPhaseTransition transition, IPhaseDataAccess dataAccess)
		: base(transition, dataAccess)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		m_PerformanceComplete = false;
		m_IsWaitingForPages = false;
		CheckPagesAndPerform();
	}

	public override void OnExit()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		m_IsWaitingForPages = false;
		base.OnExit();
	}

	private void CheckPagesAndPerform()
	{
		Page page = UIManager.GetPage("pageNestTeam");
		if (page != null && page.isShowed)
		{
			m_IsWaitingForPages = true;
			RegisterPageCloseListener();
			return;
		}
		Page page2 = UIManager.GetPage("pageCommonCutIn");
		if (page2 != null && page2.isShowed)
		{
			m_IsWaitingForPages = true;
			RegisterPageCloseListener();
		}
		else
		{
			PerformPerformance();
		}
	}

	private void RegisterPageCloseListener()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
	}

	private void OnPageClose(EUIStatus status, VarList args)
	{
		if (m_IsWaitingForPages)
		{
			string text = args.GetString(0);
			if ((!(text != "pageNestTeam") || !(text != "pageCommonCutIn")) && AreAllPagesClosed())
			{
				m_IsWaitingForPages = false;
				UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
				PerformPerformance();
			}
		}
	}

	private bool AreAllPagesClosed()
	{
		Page page = UIManager.GetPage("pageNestTeam");
		Page page2 = UIManager.GetPage("pageCommonCutIn");
		bool num = page == null || !page.isShowed;
		bool flag = page2 == null || !page2.isShowed;
		return num & flag;
	}

	private void PerformPerformance()
	{
		ShowCamera();
	}

	private void ShowCamera()
	{
		EntityHandle bossEntity = GetBossEntity();
		if (bossEntity != null)
		{
			AzurWorld.NestCoopKiboDuelMgr.StartEnterTimeline(bossEntity, CameraCallback);
		}
	}

	private EntityHandle GetBossEntity()
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			if (allAliveEntity.get_Item(i).GetEntity<KiBoBossEntity>() != null)
			{
				return allAliveEntity.get_Item(i);
			}
		}
		return null;
	}

	private void CameraCallback()
	{
		AzurWorld.NestCoopMgr.Dispatch(ENestCoopEvent.StartTimelinePlayEnd);
	}

	public void SetPerformanceComplete()
	{
		m_PerformanceComplete = true;
	}

	public override bool CanTransition()
	{
		if (m_PerformanceComplete)
		{
			SetStatusSuccess();
			return true;
		}
		return false;
	}
}
