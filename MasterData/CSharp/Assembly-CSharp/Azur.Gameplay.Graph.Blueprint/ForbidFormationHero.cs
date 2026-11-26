using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("禁止切换至编队中的某些角色", 0)]
[Category("世界/通用")]
[Description("禁止切换至编队中的某些角色,此功能不自带临时编队功能,如果角色不在编队中则不生效")]
public class ForbidFormationHero : WorldFlowNode
{
	[Name("禁止切换角色ID列表", 0)]
	public List<BBParameter<int>> forbidHeroIds;

	private HashSet<int> m_ForbidHeroIdSet = new HashSet<int>();

	private bool m_HasForbid;

	protected override void RegisterPorts()
	{
		AddFlowInput("禁用", OnForbidInput);
		AddFlowInput("解除禁用", OnStopForbidInput);
	}

	protected override void OnStart()
	{
		if (forbidHeroIds == null)
		{
			return;
		}
		foreach (BBParameter<int> forbidHeroId in forbidHeroIds)
		{
			if (forbidHeroId != null && forbidHeroId.value > 0)
			{
				m_ForbidHeroIdSet.Add(forbidHeroId.value);
			}
		}
	}

	protected override void OnStop()
	{
		if (m_HasForbid)
		{
			StopForbid();
		}
		m_ForbidHeroIdSet.Clear();
	}

	private void OnForbidInput(Flow f)
	{
		StartForbid();
	}

	private void OnStopForbidInput(Flow f)
	{
		StopForbid();
	}

	private void StartForbid()
	{
		if (m_ForbidHeroIdSet.Count != 0)
		{
			TryCorrectMainControl();
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			m_HasForbid = true;
		}
	}

	private void StopForbid()
	{
		if (m_ForbidHeroIdSet.Count != 0)
		{
			m_HasForbid = false;
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			ClearDisableFlags();
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		TryCorrectMainControl();
	}

	private void TryCorrectMainControl()
	{
		if (m_ForbidHeroIdSet.Count == 0)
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
				AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(num, isForce: true, freezeEnterSkill: false, freezeExitSkill: false, ESwitchSource.Playable);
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
		return formationHero.disable;
	}

	private int FindFirstLegalHeroIndex()
	{
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			if (formationHero.Value != null && formationHero.Value.createData != null && formationHero.Value.createData.heroConfigId != 0 && !formationHero.Value.disable)
			{
				return formationHero.Key;
			}
		}
		return -1;
	}

	private void RefreshDisableFlags()
	{
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, FormationHero> item in dictionary)
		{
			if (item.Value != null && item.Value.createData != null && m_ForbidHeroIdSet.Contains(item.Value.createData.heroConfigId))
			{
				item.Value.disable = true;
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshHeroForbidInfo);
	}

	private void ClearDisableFlags()
	{
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, FormationHero> item in dictionary)
		{
			if (item.Value != null && item.Value.createData != null && m_ForbidHeroIdSet.Contains(item.Value.createData.heroConfigId))
			{
				item.Value.disable = false;
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshHeroForbidInfo);
	}
}
