using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleNestPetList : UIModule
{
	private TableComponent<CellNestPetIcon> m_KiboTable;

	private NestTeamData m_data;

	private List<TeamKiboData> kiBoDatas = new List<TeamKiboData>();

	private UnityAction<NestTeamData> m_CheckDetailListener;

	private UnityAction<int> m_FormationListener;

	private int m_SelfPlayerId;

	private bool m_isPlayerSelf;

	private int m_formationIndex;

	public const int NEST_GUIDE_LEVEL = 901;

	private bool bIsLoading;

	private LList m_PetList;

	private LButton m_BtnCheckDetail;

	private LButton m_ChangePet;

	private LToggle m_Toggle;

	private List<GameObject> m_SignList = new List<GameObject>();

	public override void Created()
	{
		InitStaticUI();
		m_KiboTable = AddComponent<TableComponent<CellNestPetIcon>>();
		m_BtnCheckDetail?.onClick.AddListener(OnCheckDetailCallBack);
		m_ChangePet?.onClick.AddListener(OnClickFormationCallback);
	}

	public override void Destroy()
	{
		ClearStaticUI();
	}

	public void RefreshList(NestTeamData data)
	{
		m_data = data;
		AddCheckDetailCallback(CheckMemberFormationCallback);
		AddFormationCallback(ChangeKiboFormationCallBack);
		m_isPlayerSelf = LuaShitManager.L_PlayerStore.DoFunc<int>("getPlayerId") == data.PlayerId;
		SetBtnToggle(m_isPlayerSelf);
		kiBoDatas.Clear();
		StoreManager.GetStore<MultiTeamStore>().GetCurrentLevelId();
		foreach (KeyValuePair<int, TeamKiboData> kibo in data.Kibos)
		{
			kiBoDatas.Add(kibo.Value);
		}
		m_PetList.onAddHandler = OnPetIconAddCell;
		m_PetList.totalCount = 3;
		m_PetList.ReloadData();
	}

	public void ClearData()
	{
		m_data = null;
	}

	public void SetIsLoading(bool value)
	{
		bIsLoading = value;
	}

	private void CheckMemberFormationCallback(NestTeamData _data)
	{
		if (!bIsLoading && _data != null)
		{
			UIManager.OpenCutin(6);
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("isPlayerSelf", value: false);
			luaOptions.table.Set("isNestFormation", value: true);
			luaOptions.table.Set("pos", _data.TeamPos);
			luaOptions.table.Set("lv", _data.Level);
			luaOptions.table.Set("name", _data.PlayerName);
			luaOptions.table.Set("heroId", _data.MainHeroPos);
			luaOptions.table.Set("kibos", _data.Kibos);
			luaOptions.table.Set("skills", _data.kiboDuelSkill);
			luaOptions.table.Set("playerId", _data.PlayerId);
			UIManager.Open("pagePetDuelMain", luaOptions);
		}
	}

	private void OpenPagePetDuelMain()
	{
		UIManager.OpenCutin(6);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("isPlayerSelf", value: true);
		luaOptions.table.Set("isNestFormation", value: true);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}

	private void ChangeKiboFormationCallBack(int formation)
	{
		if (bIsLoading)
		{
			return;
		}
		if (!m_data.IsLeader && m_data.IsReady)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			string value = TDWordsTable.GetValue("residual_code_pagenestteam_09");
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				OnClickUnready();
				OpenPagePetDuelMain();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			OpenPagePetDuelMain();
		}
	}

	private void OnClickUnready()
	{
		if (StoreManager.GetStore<MultiTeamStore>().TryGetTeamDatByPlayerId(m_data.PlayerId, out var data) && data.IsReady && !data.IsLeader)
		{
			StoreManager.GetStore<MultiTeamStore>().ReqChangeReady(m_data.PlayerId, ready: false);
		}
	}

	public void AddCheckDetailCallback(UnityAction<NestTeamData> listener)
	{
		AddCheckDetailListener(listener);
	}

	public void AddFormationCallback(UnityAction<int> listener)
	{
		AddFormationListener(listener);
	}

	private void OnCheckDetailCallBack()
	{
		m_CheckDetailListener?.Invoke(m_data);
	}

	private void OnClickFormationCallback()
	{
		m_FormationListener?.Invoke(m_formationIndex);
	}

	private void OnPetIconAddCell(GameObject go, int index, bool isAnim)
	{
		if (index <= kiBoDatas.Count - 1)
		{
			CellNestPetIcon cellNestPetIcon = m_KiboTable.Spawn(go, index);
			int kiboId = kiBoDatas.get_Item(index).KiboId;
			int kiboLevel = kiBoDatas.get_Item(index).KiboLevel;
			cellNestPetIcon.RefreshNew(kiboId, kiboLevel, m_data.TeamPos, kiBoDatas.get_Item(index).IsSpecial);
		}
	}

	private void InitStaticUI()
	{
		m_PetList = bind.GetComponent<LList>("list_pets");
		m_BtnCheckDetail = bind.GetComponent<LButton>("btn_checkDetail");
		m_ChangePet = bind.GetComponent<LButton>("btn_change");
		m_Toggle = bind.GetComponent<LToggle>("toggle_btn");
		if (m_PetList == null)
		{
			LogError("m_PetList");
		}
		if (m_BtnCheckDetail == null)
		{
			LogError("m_BtnCheckDetail");
		}
		if (m_ChangePet == null)
		{
			LogError("m_ChangePet");
		}
		if (m_Toggle == null)
		{
			LogError("m_Toggle");
		}
	}

	private void ClearStaticUI()
	{
		m_PetList = null;
		m_BtnCheckDetail = null;
		m_ChangePet = null;
		m_Toggle = null;
	}

	private void SetBtnCheclDetailListener(UnityAction action)
	{
		m_BtnCheckDetail?.onClick.AddListener(action);
	}

	private void SetBtnChangePetListener(UnityAction action)
	{
		m_ChangePet?.onClick.AddListener(action);
	}

	private void SetBtnToggle(bool isOwner)
	{
		m_Toggle.isOn = !isOwner;
	}

	private void AddCheckDetailListener(UnityAction<NestTeamData> callback)
	{
		m_CheckDetailListener = callback;
	}

	private void RemoveInviteAllListener()
	{
		m_BtnCheckDetail?.onClick.RemoveAllListeners();
	}

	private void AddFormationListener(UnityAction<int> callback)
	{
		m_FormationListener = callback;
	}

	private void RemoveClickListenerAllListener()
	{
		m_ChangePet?.onClick.RemoveAllListeners();
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}
}
