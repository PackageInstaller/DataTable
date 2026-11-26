using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.TeamMatch.Material;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMainCityTeam : UIModule
{
	private EMultiTeamType m_PlayerState = EMultiTeamType.MultiBattle;

	private List<int> m_Teams = new List<int> { 0, 1, 2 };

	private ulong m_playerId;

	private ITeamMatchBattleAdapter m_adapter;

	private List<ModuleMultiPlayerHead> m_MultiPlayerHeadList = new List<ModuleMultiPlayerHead>();

	private GameObject m_Root;

	private List<string> m_ModuleNameList = new List<string> { "ModuleMultiPlayerHead_01", "ModuleMultiPlayerHead_02", "ModuleMultiPlayerHead_03" };

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		InitStaticModule();
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateHead);
		EventAdapter<TeamMatchEvents>.instance?.Listen(TeamMatchEvents.AttributeChangeView, OnAttributeChangeView);
		EventAdapter<TeamMatchEvents>.instance?.Listen(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ECampaignPingSync, OnCampaignPingSync);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		m_adapter = AzurWorld.MultipleDungeonMgr.CurBattleAdapter;
		m_playerId = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		int teamCount = m_MultiTeamStore.GetTeamCount();
		SetActive(teamCount != 0);
	}

	public override void OnOpen()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			RefreshHeadList();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateHead);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		EventAdapter<TeamMatchEvents>.instance?.Cancel(TeamMatchEvents.AttributeChangeView, OnAttributeChangeView);
		EventAdapter<TeamMatchEvents>.instance?.Cancel(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ECampaignPingSync, OnCampaignPingSync);
		ClearStaticModule();
		base.Destroy();
	}

	public void SetTeamState(EMultiTeamType state)
	{
		if (m_PlayerState != state)
		{
			m_PlayerState = state;
		}
	}

	private void InitHeadList()
	{
		int num = 0;
		foreach (ModuleMultiPlayerHead multiPlayerHead in m_MultiPlayerHeadList)
		{
			multiPlayerHead.SetEmpty(value: true);
		}
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			m_adapter.GetDataList(value);
			foreach (MultTeamNumData item in value)
			{
				if (item.PlayerId != (int)m_playerId)
				{
					TryGetHead(item.TeamPos, out var head);
					if (item.TryGetHeroById(item.MainHeroPos, out var data))
					{
						MultiPlayerHeadData data2 = new MultiPlayerHeadData
						{
							PlyaerId = (ulong)item.PlayerId,
							HeroId = data.HeroId,
							ClothingId = data.ClothingId,
							Name = item.PlayerName,
							Hp = data.HeroHp,
							MaxHp = data.HeroMaxHp,
							Sp = data.HeroEnergy,
							MaxSp = data.HeroMaxEnergy,
							Pos = item.TeamPos,
							NetState = item.NetState,
							IsReady = item.IsReady,
							AliveState = data.HeroAliveState
						};
						head?.SetEmpty(value: false);
						head?.Init(data2);
					}
					else
					{
						head?.SetEmpty(value: true);
					}
					num++;
				}
			}
		}
	}

	private void RefreshHeadList()
	{
		for (int i = 0; i < m_MultiPlayerHeadList.Count; i++)
		{
			MultTeamNumData teamData = m_adapter.GetTeamData(i);
			if (teamData != null)
			{
				if (teamData.PlayerId == (int)m_playerId)
				{
					m_MultiPlayerHeadList.get_Item(i)?.SetActive(isActive: false);
					continue;
				}
				m_MultiPlayerHeadList.get_Item(i)?.SetActive(isActive: true);
				if (teamData.TryGetHeroById(teamData.MainHeroPos, out var data))
				{
					MultiPlayerHeadData data2 = new MultiPlayerHeadData
					{
						HeroId = data.HeroId,
						ClothingId = data.ClothingId,
						PlyaerId = (ulong)teamData.PlayerId,
						Name = teamData.PlayerName,
						Hp = data.HeroHp,
						MaxHp = data.HeroMaxHp,
						Sp = data.HeroEnergy,
						MaxSp = data.HeroMaxEnergy,
						Pos = teamData.TeamPos,
						NetState = teamData.NetState,
						IsReady = teamData.IsReady,
						AliveState = data.HeroAliveState
					};
					m_MultiPlayerHeadList.get_Item(i).SetEmpty(value: false);
					m_MultiPlayerHeadList.get_Item(i).Init(data2);
				}
			}
			else
			{
				m_MultiPlayerHeadList.get_Item(i)?.SetActive(isActive: false);
				m_MultiPlayerHeadList.get_Item(i).SetEmpty(value: true);
			}
		}
	}

	private bool TryGetHead(int pos, out ModuleMultiPlayerHead head)
	{
		head = null;
		if (m_MultiPlayerHeadList == null || m_MultiPlayerHeadList.Count <= pos)
		{
			return false;
		}
		head = m_MultiPlayerHeadList.get_Item(pos);
		return true;
	}

	private void UpdateMatching(EMultiTeamEvents id, VarList varList)
	{
		bool active = varList.GetBool(0);
		SetActive(active);
		InitHeadList();
	}

	private void UpdateHead(EMultiTeamEvents id, VarList varList)
	{
		InitHeadList();
	}

	private void UpdateHpAndMp(EMultiTeamEvents id, VarList varList)
	{
		foreach (int team in m_Teams)
		{
			if (TryGetHead(team, out var head))
			{
				MultTeamNumData teamData = m_adapter.GetTeamData(head.GetPos());
				if (teamData != null && teamData.TryGetHeroById(head.GetHeroId(), out var data))
				{
					head.ChangeHp(data.HeroHp, data.HeroMaxHp);
					head.ChangeSp(data.HeroEnergy, data.HeroMaxEnergy);
				}
			}
		}
	}

	private void OnAttributeChangeView(TeamMatchEvents id, VarList varList)
	{
		if (m_adapter.GetMatchType() == MatchType.TeamMatch && varList.GetLong(0) != (long)m_playerId)
		{
			UpdateView(varList);
		}
	}

	private void OnSwitchTeamMatchAdapter(TeamMatchEvents id, VarList varList)
	{
		m_adapter = AzurWorld.MultipleDungeonMgr.CurBattleAdapter;
		RefreshHeadList();
	}

	private void OnCampaignPingSync(EPlayerEvent id, VarList varList)
	{
		if (m_adapter == null)
		{
			return;
		}
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			m_adapter.GetDataList(value);
			foreach (MultTeamNumData item in value)
			{
				if (item != null && AzurWorld.playerMgr.TryGetCampaignPing((uint)item.PlayerId, out var ping))
				{
					item.ChangeNetState((int)ping);
				}
			}
			RefreshHeadList();
		}
	}

	private void UpdateView(VarList varList)
	{
		long id = varList.GetLong(0);
		float hp = varList.GetFloat(1);
		float sp = varList.GetFloat(2);
		float maxHp = varList.GetFloat(4);
		float maxSp = varList.GetFloat(5);
		int aliveState = varList.GetInt(7);
		UpdateSingle(id, hp, sp, maxHp, maxSp, aliveState);
	}

	private void UpdateSingle(long id, float hp, float sp, float maxHp, float maxSp, int aliveState)
	{
		MultTeamNumData teamDataInPlayerId = m_adapter.GetTeamDataInPlayerId((int)id);
		if (teamDataInPlayerId != null && TryGetHead(teamDataInPlayerId.TeamPos, out var head))
		{
			head.ChangeHp(hp, maxHp);
			head.ChangeSp(sp, maxSp);
			head.RefreshIsReady(aliveState == 2);
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			RefreshHeadList();
		}
	}

	private void SetActive(bool isMatching)
	{
		m_Root?.SetActive(isMatching);
		foreach (int team in m_Teams)
		{
			if (TryGetHead(team, out var head))
			{
				head.gameObject.SetActive(isMatching);
			}
		}
	}

	public void InitStaticModule()
	{
		m_Root = bind.GetComponent<RectTransform>("go")?.gameObject;
		if (m_Root == null)
		{
			MJLog.LogError("UI，初始化 ModuleMainCityTeam UI bind失败，UI总节点名字 go");
		}
		m_MultiPlayerHeadList.Clear();
		foreach (string moduleName in m_ModuleNameList)
		{
			ModuleMultiPlayerHead moduleMultiPlayerHead = UIEntityRegistry.CreateAndAddEntity<ModuleMultiPlayerHead, GameObject>(bind.GetComponent<RectTransform>(moduleName)?.gameObject, this);
			if (moduleMultiPlayerHead != null)
			{
				m_MultiPlayerHeadList.Add(moduleMultiPlayerHead);
			}
			else
			{
				MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", moduleName, gameObject?.name);
			}
		}
	}

	public void ClearStaticModule()
	{
		if (m_MultiPlayerHeadList == null)
		{
			return;
		}
		foreach (ModuleMultiPlayerHead multiPlayerHead in m_MultiPlayerHeadList)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(multiPlayerHead);
			multiPlayerHead?.Destroy();
		}
		m_MultiPlayerHeadList.Clear();
	}
}
