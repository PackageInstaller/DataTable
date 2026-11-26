using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskHudVisibleControl : TaskKeepCommonControl
{
	private ETaskHudHideMask m_appliedMask;

	private string m_hideReason;

	private TaskHudVisibleController taskData => TryGetControllerData<TaskHudVisibleController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_appliedMask = ETaskHudHideMask.None;
		m_hideReason = $"TaskHudVisible:{taskId}:{controller?.nodeId}:{objIndex}";
	}

	protected override void DoControlStart()
	{
		if (m_applied || taskData == null)
		{
			return;
		}
		ETaskHudHideMask hideMask = (ETaskHudHideMask)taskData.hideMask;
		if (hideMask != ETaskHudHideMask.None)
		{
			m_applied = true;
			m_appliedMask = hideMask;
			EMainCityTaskHudGroup mainCityHudGroup = GetMainCityHudGroup(hideMask);
			if (mainCityHudGroup != EMainCityTaskHudGroup.None)
			{
				MainCityTaskHudVisibility.AcquireHide(mainCityHudGroup, m_hideReason);
			}
			if (HasApplied(ETaskHudHideMask.EntityHud))
			{
				AzurWorld.HUDMgr?.SetAllVisible(visible: false, m_hideReason);
			}
			if (HasApplied(ETaskHudHideMask.ScreenHud))
			{
				AzurWorld.screenHudMgr?.SetHudBlock(m_hideReason, isBlock: true);
			}
			if (HasApplied(ETaskHudHideMask.WorldInteract))
			{
				AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: false, m_hideReason);
			}
		}
	}

	protected override void DoControlEnd()
	{
		if (m_applied)
		{
			if (HasApplied(ETaskHudHideMask.WorldInteract))
			{
				AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(visible: true, m_hideReason);
			}
			if (HasApplied(ETaskHudHideMask.ScreenHud))
			{
				AzurWorld.screenHudMgr?.SetHudBlock(m_hideReason, isBlock: false);
			}
			if (HasApplied(ETaskHudHideMask.EntityHud))
			{
				AzurWorld.HUDMgr?.SetAllVisible(visible: true, m_hideReason);
			}
			EMainCityTaskHudGroup mainCityHudGroup = GetMainCityHudGroup(m_appliedMask);
			if (mainCityHudGroup != EMainCityTaskHudGroup.None)
			{
				MainCityTaskHudVisibility.ReleaseHide(mainCityHudGroup, m_hideReason);
			}
			m_appliedMask = ETaskHudHideMask.None;
			m_applied = false;
		}
	}

	private bool HasApplied(ETaskHudHideMask hideMask)
	{
		return (m_appliedMask & hideMask) != 0;
	}

	private static EMainCityTaskHudGroup GetMainCityHudGroup(ETaskHudHideMask hideMask)
	{
		return (EMainCityTaskHudGroup)(hideMask & (ETaskHudHideMask.MiniMap | ETaskHudHideMask.SkillAndOperation | ETaskHudHideMask.TaskTracking | ETaskHudHideMask.OtherMainUI));
	}
}
