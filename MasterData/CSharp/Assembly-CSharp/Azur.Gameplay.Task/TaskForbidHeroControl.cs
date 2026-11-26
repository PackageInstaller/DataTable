using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskForbidHeroControl : TaskBaseCommonControl
{
	private TaskForbidHeroController m_ControllerData => TryGetControllerData<TaskForbidHeroController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTraceChanged);
		TryCorrectMainControl();
	}

	public override void UpdateObject()
	{
	}

	public override void ResetObject()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTraceChanged);
		ClearDisableFlags();
		base.ResetObject();
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override bool CheckStateIsAlive()
	{
		if (!base.CheckStateIsAlive())
		{
			return false;
		}
		if (!CheckNowTransTask())
		{
			return false;
		}
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		TryCorrectMainControl();
	}

	private void OnTraceChanged(ETaskEvent id, VarList args)
	{
		TryCorrectMainControl();
	}

	private void TryCorrectMainControl()
	{
		if (!CheckStateIsAlive())
		{
			ClearDisableFlags();
		}
		else
		{
			if (m_ControllerData == null || m_ControllerData.forbidHeroIds == null || m_ControllerData.forbidHeroIds.Count == 0)
			{
				return;
			}
			RefreshDisableFlags();
			int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
			if (IsHeroForbidden(formationMainControlIndex))
			{
				int num = FindFirstLegalHeroIndex();
				if (num >= 0 && num != formationMainControlIndex)
				{
					AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(num, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Task);
				}
			}
		}
	}

	private bool IsHeroForbidden(int formationIndex)
	{
		FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.GetFormationHero(formationIndex);
		if (formationHero == null || formationHero.createData == null)
		{
			return false;
		}
		return m_ControllerData.forbidHeroIds.Contains(formationHero.createData.heroConfigId);
	}

	private int FindFirstLegalHeroIndex()
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value != null && formationHero.Value.createData != null && formationHero.Value.createData.heroConfigId != 0 && !m_ControllerData.forbidHeroIds.Contains(formationHero.Value.createData.heroConfigId))
			{
				return formationHero.Key;
			}
		}
		return -1;
	}

	private void RefreshDisableFlags()
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value != null && formationHero.Value.createData != null)
			{
				formationHero.Value.disable = m_ControllerData.forbidHeroIds.Contains(formationHero.Value.createData.heroConfigId);
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshHeroForbidInfo);
	}

	private void ClearDisableFlags()
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value != null && formationHero.Value.createData != null)
			{
				formationHero.Value.disable = false;
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshHeroForbidInfo);
	}
}
