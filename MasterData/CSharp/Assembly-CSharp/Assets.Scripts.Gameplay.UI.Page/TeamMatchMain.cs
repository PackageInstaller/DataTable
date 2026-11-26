using System;
using System.Collections.Generic;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch.Material;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page;

public class TeamMatchMain<ItemType, ItemSetType> where ItemType : UIModule where ItemSetType : TeamMatchItemBaseSet, new()
{
	private LList m_list;

	private TableComponent<ItemType> m_make;

	private Action<TeamMatchItemBaseSet> m_itemSetCall;

	private Action<TeamMatchItemBaseSet> m_itemClickCall;

	private TeamMatchStore m_store;

	private RenderTextureList m_rdComp;

	private Dictionary<int, TeamMatchItemBaseSet> baseSetDic = new Dictionary<int, TeamMatchItemBaseSet>();

	private TeamMatchCreateTeamBeh m_createTeamBeh;

	private TeamMatchReadyBeh m_readyBeh;

	private Dictionary<ModuleBehType, ITeamMatchModuleBeh> m_stepBehList = new Dictionary<ModuleBehType, ITeamMatchModuleBeh>();

	private ITeamMatchModuleBeh CurBeh;

	private UIModule m_main;

	private const string TimeKey = "TeamMatchMainTimeKey";

	private NestTeamSceneProxy m_teamLoadProcy;

	public RectTransform gb_createTeamSucessTip;

	public RectTransform gb_startTip;

	public RectTransform gb_exitTeamTip;

	public LTextMeshProUGUIBinderWrap<string> m_txtMsgTip;

	private MultiFlyMsgLimit m_MultiFlyMsgLimit;

	private const float TipDelayHideTime = 1.5f;

	private double preSeTime;

	private Action m_closePageAction;

	private ModuleBehType m_curBehType;

	public ModuleBehType CurBehType => m_curBehType;

	public TeamMatchMain(UIModule main, LList list, Action<TeamMatchItemBaseSet> itemSetCall = null, Action<TeamMatchItemBaseSet> itemClickCall = null)
	{
		m_main = main;
		m_store = StoreManager.GetStore<TeamMatchStore>();
		m_list = list;
		m_list.onAddHandler = CellOnUseDelegate;
		m_make = main.AddComponent<TableComponent<ItemType>>();
		m_itemSetCall = itemSetCall;
		m_itemClickCall = itemClickCall;
		m_MultiFlyMsgLimit = new MultiFlyMsgLimit();
		UIUtils.Print("TeamMatchMain create");
	}

	public void AddScene(RenderTextureList rdComp)
	{
		m_rdComp = rdComp;
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			m_teamLoadProcy = new NestTeamSceneProxy(m_main);
		}
	}

	public void Start()
	{
		m_MultiFlyMsgLimit.Init();
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.StateUpdate, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RoleAdd, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RoleDelete, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.PlayMsgTip, OnPlayMsgTip);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.PlayCreateTeam, OnPlayCreateTeam);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.PlayExitTeamTip, OnPlayExitTeamTip);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.PlayStartTip, OnPlayStartTip);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ShowUrgeBubble, OnShowUrgeBubble);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.UpdateItemStateType, OnUpdateItemStateType);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RequestExitTeam, OnRequestExitTeam);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ExitTeamed, OnExitTeamed);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RequestChangeDungeonLevel, OnRequestChangeDungeonLevel);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ChangeDungeonLevelResult, OnChangeDungeonLevelResult);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.RandomStateUpdate, OnRandomStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ExecuteViewCmd, OnExecuteViewCmd);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.PageCloseed, OnPageCloseed);
		NetManager.AddListener(CSProtoIDType.CSProtoEnterGame, OnEnterGame);
		foreach (ITeamMatchModuleBeh value in m_stepBehList.Values)
		{
			value.ShowNode(isShow: false);
		}
		DoNextBeh(m_store.Beh.CurBehType);
		m_main.NewOrResetTimer("TeamMatchMainTimeKey", OnTimeUpdate, 0.1f, -1);
		OnTimeUpdate(0f);
		if (m_teamLoadProcy == null)
		{
			Show();
		}
		else
		{
			LoadRoles();
			m_teamLoadProcy.Start(InitedComplete);
		}
		OnExecuteViewCmd(TeamMatchEvents.ExecuteViewCmd, null);
	}

	private void OnEnterGame(int msgid, object protodata)
	{
		if (protodata is SCEnterGame { reconnect: not false, data: not null })
		{
			m_store.Beh.SetReconnect(value: true);
		}
	}

	private void OnSwitchTeamStep(TeamMatchEvents eventEnum, VarList args)
	{
		if (!IsLockViewing() || m_store.Beh.CurBehType != ModuleBehType.None)
		{
			DoNextBeh(m_store.Beh.CurBehType);
		}
	}

	private void OnUpdateItemStateType(TeamMatchEvents eventEnum, VarList args)
	{
	}

	private void UpdateItemInSlot(int slot, TeamMatchDataBeh.SlotUpdateState stateType)
	{
		GetSetInSlot(slot)?.TryUpdateState(stateType);
		TeamMatchDataBeh.SlotInfo data = m_store.Beh.SlotList.Find((TeamMatchDataBeh.SlotInfo a) => a.Slot == slot);
		LoadOrDeleteSlotRole(data, stateType == TeamMatchDataBeh.SlotUpdateState.Change);
	}

	private void OnShowUrgeBubble(TeamMatchEvents eventEnum, VarList args)
	{
		FlymsgMultiTeamUrge.TeamUrgeParam teamUrgeParam = args.GetObject(0) as FlymsgMultiTeamUrge.TeamUrgeParam;
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.CloseAllBubble);
		teamUrgeParam.openOrCloseCall = OnBubbleOpen;
		AzurWorld.FlymsgManager.Enqueue("multiTeamUrge_flyMsg", teamUrgeParam);
	}

	private void OnBubbleOpen(bool isOpen)
	{
		m_store.Beh.BubbleIsOpening = isOpen;
	}

	private void OnSCProtoToastNotify(TeamMatchEvents id, VarList pram)
	{
		ToastNotify toastNotify = pram.GetObject(0) as ToastNotify;
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue(toastNotify.key));
	}

	private void LoadOrDeleteSlotRole(TeamMatchDataBeh.SlotInfo data, bool forceReload = false)
	{
		if (m_teamLoadProcy != null)
		{
			if (data.PlayerId != 0)
			{
				m_teamLoadProcy.Load(data.Slot, (int)data.PlayerId, (int)data.ControlHero, (int)data.ClothingId, forceReload);
			}
			else
			{
				m_teamLoadProcy.DestroyCharcractor(data.Slot);
			}
		}
	}

	private void LoadRoles()
	{
		foreach (TeamMatchDataBeh.SlotInfo slot in m_store.Beh.SlotList)
		{
			LoadOrDeleteSlotRole(slot);
		}
	}

	private void InitedComplete()
	{
		Show();
	}

	private void OnTimeUpdate(float detal)
	{
		if (CurBeh != null)
		{
			int time = CurBeh.GetTime();
			if (!(math.abs((double)time - preSeTime) < 1.0))
			{
				preSeTime = time;
				CurBeh.SecoUpdate(time);
			}
		}
	}

	public void Destroy()
	{
		OnPageCloseed(TeamMatchEvents.PageCloseed, null);
		m_main.StopTimer("TeamMatchMainTimeKey");
		m_MultiFlyMsgLimit.Destroy();
		m_MultiFlyMsgLimit = null;
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RoleAdd, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.StateUpdate, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RoleDelete, OnRoleChange);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.PlayMsgTip, OnPlayMsgTip);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.PlayExitTeamTip, OnPlayExitTeamTip);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.PlayStartTip, OnPlayStartTip);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ShowUrgeBubble, OnShowUrgeBubble);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.SwitchTeamStep, OnSwitchTeamStep);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.UpdateItemStateType, OnUpdateItemStateType);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RequestExitTeam, OnRequestExitTeam);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ExitTeamed, OnExitTeamed);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RequestChangeDungeonLevel, OnRequestChangeDungeonLevel);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ChangeDungeonLevelResult, OnChangeDungeonLevelResult);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.PlayCreateTeam, OnPlayCreateTeam);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.RandomStateUpdate, OnRandomStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ExecuteViewCmd, OnExecuteViewCmd);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.PageCloseed, OnPageCloseed);
		NetManager.RemoveListener(CSProtoIDType.CSProtoEnterGame, OnEnterGame);
		UIUtils.Print("TeamMatchMain destroy");
		if (CurBeh != null)
		{
			CurBeh.Exit();
		}
		foreach (ITeamMatchModuleBeh value in m_stepBehList.Values)
		{
			value.Destroy();
		}
		m_teamLoadProcy?.Destroy();
		m_store.Beh.ClearSlot();
		m_store.Beh.BubbleIsOpening = false;
	}

	private void OnRequestChangeDungeonLevel(TeamMatchEvents id, VarList pram)
	{
		int dungeonLevel = pram.GetInt(0);
		string text = TDWordsTable.Get("ui_comfirm_multiple_team_change_target");
		switch (m_store.Beh.CampType)
		{
		case CampaignType.CtDungeonMaterial:
		{
			TDDungeonMaterial data3 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonLevel);
			text = string.Format(text, TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(data3.diff).name, data3.name.value);
			break;
		}
		case CampaignType.CtDungeonWeekly:
		{
			TDDungeonWeekly data2 = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(dungeonLevel);
			text = string.Format(text, TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(data2.difficulty).name, data2.name.value);
			break;
		}
		case CampaignType.CtScene:
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(dungeonLevel);
			text = string.Format(text, TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(data.difficulty).name, data.name.value);
			break;
		}
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = text;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (m_store.Beh.CurBehType == ModuleBehType.CreateTeam)
			{
				m_store.Beh.CSProtoTeamV2StartChangeTarget(dungeonLevel);
			}
			else if (m_store.Beh.CurBehType == ModuleBehType.None)
			{
				OnChangeDungeonLevelResult(TeamMatchEvents.ChangeDungeonLevelResult, VarList.Get().AddInt(1).AddInt(dungeonLevel));
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnChangeDungeonLevelResult(TeamMatchEvents id, VarList pram)
	{
		int num = pram.GetInt(0);
		int num2 = pram.GetInt(1);
		switch (num)
		{
		case 2:
		{
			if (!(pram.GetObject(2) is List<PlayerCheck> { Count: >0 } list))
			{
				break;
			}
			List<string> list2 = new List<string>();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).code != 10005)
				{
					string text = m_store.Beh.GetRoleInfo(list.get_Item(i).playerId)?.data?.name;
					if (!string.IsNullOrEmpty(text))
					{
						list2.Add(text);
					}
				}
			}
			string arg = string.Join(",", list2);
			string data2 = string.Format(TDWordsTable.GetValue("ui_notice_multiple_team_player_unlock"), arg);
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data2);
			break;
		}
		case 1:
			m_store.Beh.ChangeDungeon(num2);
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ChangeDungeonLevelSucess, VarList.Get().AddInt(num2));
			break;
		case 3:
		{
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.CloseAllBubble);
			uint playerId = pram.GetUint(1);
			TeamV2Member roleInfo = m_store.Beh.GetRoleInfo(playerId);
			if (roleInfo != null)
			{
				string data = string.Format(TDWordsTable.GetValue("teamup_changetarget_notice_refuse2"), roleInfo.data.name);
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data);
			}
			break;
		}
		case 4:
		{
			string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(10065);
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", nameByErrCode);
			break;
		}
		}
	}

	private void OnExitTeamed(TeamMatchEvents eventEnum, VarList args)
	{
		if (!IsLockViewing())
		{
			if (m_closePageAction == null)
			{
				m_store.Beh.GotoCTeam();
			}
			else
			{
				m_closePageAction?.Invoke();
			}
			m_closePageAction = null;
		}
	}

	private void OnRequestExitTeam(TeamMatchEvents eventEnum, VarList args)
	{
		if (m_store.Beh.BubbleIsOpening)
		{
			return;
		}
		m_closePageAction = null;
		if (args != null)
		{
			m_closePageAction = args.GetObject(0) as Action;
			args.GetBool(1);
		}
		if (!m_store.Beh.IsCreateSTeamed())
		{
			m_closePageAction?.Invoke();
		}
		else if (!m_store.Beh.IsLocking())
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_comfirm_multiple_team_leave");
			pageCommonTipParams.confirmCallback = () =>
			{
				m_store.Beh.Exit();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
	}

	private void OnRoleChange(TeamMatchEvents eventEnum, VarList args)
	{
		if (!IsLockViewing())
		{
			int slot = args.GetInt(0);
			TeamMatchDataBeh.SlotUpdateState stateType = (TeamMatchDataBeh.SlotUpdateState)args.GetInt(1);
			UpdateItemInSlot(slot, stateType);
		}
	}

	private void OnPlayStartTip(TeamMatchEvents eventEnum, VarList args)
	{
		Transform transform = gb_startTip.transform.Find("moduleRogueCompleted");
		if (transform != null)
		{
			transform.GetComponent<Animation>().enabled = false;
			transform.GetComponent<LAnimation>().enabled = false;
		}
		TimeDelay orAddComponent = gb_startTip.GetOrAddComponent<TimeDelay>();
		orAddComponent.DelayAnimTime = 1.5f;
		if (orAddComponent.AnimCall == null)
		{
			orAddComponent.AnimCall = () =>
			{
				gb_startTip.GetComponent<Animation>().Stop();
				gb_startTip.GetComponent<Animation>().Play("anim_multi_start_out");
			};
		}
		gb_startTip.gameObject.SetActive(value: false);
		gb_startTip.gameObject.SetActive(value: true);
		gb_startTip.GetComponent<Animation>().Stop();
		gb_startTip.GetComponent<Animation>().Play("anim_multi_start_in");
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Start");
	}

	private void OnPlayExitTeamTip(TeamMatchEvents eventEnum, VarList args)
	{
		TimeDelay orAddComponent = gb_exitTeamTip.GetOrAddComponent<TimeDelay>();
		orAddComponent.DelayAnimTime = 1.5f;
		if (orAddComponent.AnimCall == null)
		{
			orAddComponent.AnimCall = () =>
			{
				gb_exitTeamTip.GetComponent<Animation>().Stop();
				gb_exitTeamTip.GetComponent<Animation>().Play("anim_multi_terminated_out");
			};
		}
		gb_exitTeamTip.gameObject.SetActive(value: false);
		gb_exitTeamTip.gameObject.SetActive(value: true);
		gb_exitTeamTip.GetComponent<Animation>().Stop();
		gb_exitTeamTip.GetComponent<Animation>().Play("anim_multi_terminated_in");
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Cancel");
	}

	private void OnPlayCreateTeam(TeamMatchEvents eventEnum, VarList args)
	{
		TimeDelay orAddComponent = gb_createTeamSucessTip.GetOrAddComponent<TimeDelay>();
		orAddComponent.DelayAnimTime = 1.5f;
		if (orAddComponent.AnimCall == null)
		{
			orAddComponent.AnimCall = () =>
			{
				gb_createTeamSucessTip.GetComponent<Animation>().Stop();
				gb_createTeamSucessTip.GetComponent<Animation>().Play("anim_multi_creation_out");
			};
		}
		gb_createTeamSucessTip.gameObject.SetActive(value: false);
		gb_createTeamSucessTip.gameObject.SetActive(value: true);
		gb_createTeamSucessTip.GetComponent<Animation>().Stop();
		gb_createTeamSucessTip.GetComponent<Animation>().Play("anim_multi_creation_in");
	}

	private void OnPlayMsgTip(TeamMatchEvents eventEnum, VarList args)
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get(args.GetString(0)));
	}

	private void OnRandomStateUpdate(TeamMatchEvents eventEnum, VarList param)
	{
		foreach (TeamMatchItemBaseSet value in baseSetDic.Values)
		{
			bool flag = !param.GetBool(0) || m_store.Beh.IsCreateSTeamed();
			value.m_btnInvite.transform.localScale = (flag ? Vector3.one : Vector3.zero);
		}
	}

	private TeamMatchItemBaseSet GetSet(ulong playerId)
	{
		foreach (TeamMatchItemBaseSet value in baseSetDic.Values)
		{
			if (value.Info.PlayerId == playerId && value.IsActiveing())
			{
				return value;
			}
		}
		return null;
	}

	private TeamMatchItemBaseSet GetSetInSlot(int slot)
	{
		foreach (TeamMatchItemBaseSet value in baseSetDic.Values)
		{
			if (value.Info.Slot == slot && value.IsActiveing())
			{
				return value;
			}
		}
		return null;
	}

	private bool IsLockViewing()
	{
		if (m_curBehType == ModuleBehType.Enter || m_curBehType == ModuleBehType.Load)
		{
			return true;
		}
		return false;
	}

	public void DoNextBeh(ModuleBehType behType)
	{
		if (CurBeh != null)
		{
			if (CurBeh.BehType == behType)
			{
				return;
			}
			CurBeh.Exit();
		}
		m_curBehType = behType;
		preSeTime = 2147483647.0;
		ITeamMatchModuleBeh value = null;
		m_stepBehList.TryGetValue(behType, out value);
		CurBeh = value;
		if (CurBeh != null)
		{
			CurBeh.Enter();
		}
		foreach (TeamMatchItemBaseSet value2 in baseSetDic.Values)
		{
			value2.UpdateStep();
		}
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.TeamPageUpdate);
	}

	public void AddBeh(ITeamMatchModuleBeh beh)
	{
		m_stepBehList.Add(beh.BehType, beh);
	}

	private void Show()
	{
		m_list.totalCount = m_store.Beh.SlotList.Count;
		m_list.ReloadData(isReload: true);
	}

	public void UpdateList()
	{
		foreach (TeamMatchItemBaseSet value in baseSetDic.Values)
		{
			if (value.IsActiveing())
			{
				value.TryUpdateState(TeamMatchDataBeh.SlotUpdateState.Equal);
			}
		}
	}

	private void CellOnUseDelegate(GameObject cell, int index, bool isReload)
	{
		if (cell != null)
		{
			GameObject gameObject = cell.gameObject;
			UIModule uIModule = m_make.Spawn(gameObject, index);
			baseSetDic.TryGetValue(gameObject.GetInstanceID(), out var value);
			if (value == null)
			{
				value = new ItemSetType();
				(uIModule as ITeamMatchItem).InitUI(value);
				value.Init(uIModule);
				baseSetDic.Add(gameObject.GetInstanceID(), value);
			}
			Texture texture = null;
			if (m_rdComp != null)
			{
				texture = m_rdComp.list.get_Item(index);
			}
			TeamMatchDataBeh.SlotInfo info = m_store.Beh.SlotList.get_Item(index);
			value.SetData(info, OnSlotClick, index, texture);
			m_itemSetCall?.Invoke(value);
		}
	}

	private void OnSlotClick(TeamMatchItemBaseSet item)
	{
		m_itemClickCall?.Invoke(item);
	}

	private void OnExecuteViewCmd(TeamMatchEvents eventEnum, VarList param)
	{
		m_store.Beh.CmdComp.TryExecuteCmds();
	}

	private void OnPageCloseed(TeamMatchEvents eventEnum, VarList param)
	{
		if (!m_store.Beh.IsLocking())
		{
			m_store.Beh.Exit();
		}
	}
}
