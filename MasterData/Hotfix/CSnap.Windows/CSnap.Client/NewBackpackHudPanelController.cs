#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class NewBackpackHudPanelController : LobbyBasePanelController
{
	private enum eLanguageID : ulong
	{
		RoleBDTrigger = 12050uL,
		RoleBD
	}

	private const string Ani_UP = "Ani_BackpackHudPanelController_UP";

	private MonoNewBackpackHudPanelController monoData;

	private Animation ani_getBD;

	private const int BDMaxCount = 8;

	private World m_world;

	private IMessageSystem m_messageService;

	private GameStateComponent m_gameStateComponent;

	private PlayerOldBDDataRepComponent m_bdDataComponent;

	private PlayerBDDataComponent commonBDComp;

	private uint m_groupId;

	private List<int> m_bdScoreList = new List<int>();

	private int m_bdNextScoreIndex;

	private int m_curScore;

	private UISoftMask m_roleSkillMask;

	private List<Transform> m_GroovyBdItemList;

	[Obsolete]
	private List<int> BDGrooveList;

	private List<int> RoleBDGrooveList;

	private int cur_triggerSeqIndex;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI | HudState.TimelineHideUI;

	protected override void OnOpen()
	{
		Debug.Log("[BD][UI][HUD] BackpackHudPanelController.Open");
		base.OnOpen();
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_world != null)
		{
			m_messageService = m_world.GetService<IMessageSystem>("MessageService");
			m_gameStateComponent = m_world.GetSingletonComponent<GameStateComponent>();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
				m_groupId = TeamUtils.GetTeamGroupId(m_world, entity);
			}
		}
		BDGrooveList = CollectionPool<List<int>, int>.Get();
		RoleBDGrooveList = CollectionPool<List<int>, int>.Get();
		m_bdNextScoreIndex = 0;
		AddListener();
		ani_getBD = monoData.Root.GetComponent<Animation>();
		if (m_roleSkillMask == null)
		{
			m_roleSkillMask = monoData.goSkillMask.GetComponent<UISoftMask>();
		}
		if (m_GroovyBdItemList == null)
		{
			m_GroovyBdItemList = CollectionPool<List<Transform>, Transform>.Get();
		}
		if (m_GroovyBdItemList.Count < 8)
		{
			m_GroovyBdItemList.Clear();
			monoData.listBdProgress.IdleAll();
			for (int i = 0; i < 8; i++)
			{
				GameObject gameObject = monoData.listBdProgress.AddListItem();
				m_GroovyBdItemList.Add(gameObject.transform);
			}
		}
		if (m_bdDataComponent != null)
		{
			onBossBDListRefresh(m_bdDataComponent.CurBossBdSelectableList);
		}
		if (BDGrooveList.Count < 8)
		{
			for (int j = BDGrooveList.Count; j < 8; j++)
			{
				BDGrooveList.Add(-1);
			}
		}
		InitBDSlider();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Debug.Log("[BD][UI][HUD] BackpackHudPanelController.Close");
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveListener();
		BDGrooveList.Clear();
		CollectionPool<List<int>, int>.Release(BDGrooveList);
		base.OnClose();
	}

	private void AddListener()
	{
		Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
		Signals.Get<GetBDSingal>().AddListener(onBDRefresh);
		Signals.Get<GetSpBDTriggerSingal>().AddListener(onSpBDTimesChange);
		if (m_gameStateComponent != null)
		{
			m_gameStateComponent.OnRep_TeamPointsList.AddOnRepListener(OnSliderChange);
		}
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.AddOnRepListener(onBDListRefresh);
		}
		if (m_messageService != null)
		{
			m_messageService.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			m_messageService.AddListenerCB(40010u, SafeAreaStateRefresh);
			m_messageService.AddListenerCB<int, uint, int>(40041u, ShowTips);
		}
	}

	private void RemoveListener()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		Signals.Get<GetBDSingal>().RemoveListener(onBDRefresh);
		Signals.Get<GetSpBDTriggerSingal>().RemoveListener(onSpBDTimesChange);
		if (m_gameStateComponent != null)
		{
			m_gameStateComponent.OnRep_TeamPointsList.RemoveOnRepListener(OnSliderChange);
		}
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.RemoveOnRepListener(onBDListRefresh);
		}
		if (m_messageService != null)
		{
			m_messageService.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
			m_messageService.RemoveListenerCB(40010u, SafeAreaStateRefresh);
			m_messageService.RemoveListenerCB<int, uint, int>(40041u, ShowTips);
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		if (m_world != null && m_bdDataComponent == null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
				m_groupId = TeamUtils.GetTeamGroupId(m_world, entity);
			}
		}
		int num = (int)(m_groupId - 1);
		m_curScore = 0;
		if (num >= 0 && m_gameStateComponent.TeamPointsList.Count > num)
		{
			m_curScore = m_gameStateComponent.TeamPointsList.get_Item(num);
		}
		DrawBDSlider(m_curScore);
		DrawBDListTip();
		DrawBDGroovePanel();
		int times = 0;
		if (m_bdDataComponent != null)
		{
			times = m_bdDataComponent.SpBD_Times;
		}
		DrawRoleBDTrigger(times);
		DrawRoleBDPanel();
		UIUtils.SetActive(monoData.goBdCdTip, flag: false);
		ani_getBD.get_Item("Ani_BackpackHudPanelController_UP").time = 0f;
		ani_getBD.Sample();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void InitBDSlider()
	{
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(LevelUtils.GetModeId(m_world));
		if (modeSceneConfig == null)
		{
			Log.Error($"[BD]TeamScoreDispatchComponent Error!!! Not Get ModeSceneConfig Xls!!! ModeId : {LevelUtils.GetModeId(m_world)}】");
			return;
		}
		foreach (int item in modeSceneConfig.BDDispatchType)
		{
			SceneModeBDConfig sceneModeBDConfig = PbConfigManager.GetTables().TbSceneModeBDConfig.Get(item);
			if (sceneModeBDConfig == null)
			{
				Log.Error($"[BD]TeamScoreDispatchComponent Error!!! Not Get SceneModeBDConfig Xls!!! ModeId : 【{LevelUtils.GetModeId(m_world)}】 SceneModeBDConfigId : 【{item}】");
			}
			else
			{
				if (sceneModeBDConfig.AllocateValueType == 1 || sceneModeBDConfig.AllocateValueType != 2)
				{
					continue;
				}
				foreach (int item2 in sceneModeBDConfig.BDAllocateValue)
				{
					m_bdScoreList.Add(item2);
				}
				m_bdScoreList.Sort();
			}
		}
	}

	private void DrawBDSlider(int curScore)
	{
		if (m_bdScoreList.Count == 0)
		{
			monoData.sliderExp.value = 0f;
			return;
		}
		if (m_bdNextScoreIndex >= m_bdScoreList.Count)
		{
			monoData.sliderExp.value = 1f;
			return;
		}
		int count = m_bdScoreList.Count;
		int num = m_bdScoreList.get_Item(m_bdNextScoreIndex);
		while (m_bdNextScoreIndex < count && num < curScore)
		{
			m_bdNextScoreIndex++;
			if (m_bdNextScoreIndex >= m_bdScoreList.Count)
			{
				monoData.sliderExp.value = 1f;
				return;
			}
			num = m_bdScoreList.get_Item(m_bdNextScoreIndex);
		}
		int num2 = 0;
		if (m_bdNextScoreIndex > 0)
		{
			num2 = m_bdScoreList.get_Item(m_bdNextScoreIndex - 1);
		}
		float num3 = 0f;
		if (m_bdNextScoreIndex == count)
		{
			num3 = 1f;
		}
		else if (curScore != num)
		{
			num3 = (float)(curScore - num2) / (float)num;
		}
		else
		{
			num3 = ((m_bdDataComponent.BDList.Count > 0) ? 1f : 0f);
		}
		monoData.sliderExp.value = num3;
	}

	private void DrawBDListTip()
	{
		monoData.txtNum.SetText("");
		if (m_bdDataComponent == null || m_bdDataComponent.BDList.Count <= 0)
		{
			return;
		}
		if (m_bdDataComponent.BDTriggerSequence != cur_triggerSeqIndex)
		{
			cur_triggerSeqIndex = m_bdDataComponent.BDTriggerSequence;
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(390);
		}
		int num = 0;
		foreach (eBDTriggerStat bDTriggerSeqDatum in m_bdDataComponent.BDTriggerSeqData)
		{
			if (bDTriggerSeqDatum == eBDTriggerStat.Trigger || bDTriggerSeqDatum == eBDTriggerStat.Waiting)
			{
				num++;
			}
		}
		monoData.txtNum.SetText(num.ToString());
		if (ani_getBD != null)
		{
			ani_getBD.Play();
		}
	}

	private void DrawBDGroovePanel()
	{
		for (int i = 0; i < 8; i++)
		{
			Transform transform = m_GroovyBdItemList.get_Item(i).Find("#go_inactive");
			Transform transform2 = m_GroovyBdItemList.get_Item(i).Find("#go_active");
			if (i < BDGrooveList.Count)
			{
				if (BDGrooveList.get_Item(i) == -1)
				{
					UIUtils.SetActive(transform.gameObject, flag: true);
					UIUtils.SetActive(transform2.gameObject, flag: false);
				}
				else if (BDGrooveList.get_Item(i) == 0)
				{
					UIUtils.SetActive(transform.gameObject, flag: true);
					UIUtils.SetActive(transform2.gameObject, flag: false);
				}
				else
				{
					UIUtils.SetActive(transform.gameObject, flag: false);
					UIUtils.SetActive(transform2.gameObject, flag: true);
				}
			}
			else
			{
				UIUtils.SetActive(transform.gameObject, flag: true);
				UIUtils.SetActive(transform2.gameObject, flag: false);
			}
		}
	}

	private void DrawRoleBDTrigger(int times)
	{
		UIUtils.SetActive(monoData.btnSpTrigger.gameObject, times > 0);
		monoData.txtSpNum.SetText(12051uL);
	}

	private void DrawRoleBDPanel()
	{
		int num = -1;
		uint localRoleEntityId = m_world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		PlayerRoleComponent playerRoleComponent = entity?.GetComponent<PlayerRoleComponent, Game>();
		if (playerRoleComponent == null)
		{
			Log.Error($"[BD][UI][HUD] Can't find PlayerEntity or PlayerRoleComponent  {m_world == null}---{m_world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId}---{entity == null}!");
			return;
		}
		for (int i = 0; i < playerRoleComponent.RoleEntityIds.Count; i++)
		{
			if (playerRoleComponent.RoleEntityIds.get_Item(i) == localRoleEntityId)
			{
				num = i;
				break;
			}
		}
		if (num < 0 || RoleBDGrooveList.Count <= num)
		{
			Log.Error("[BD][UI][HUD] 未找到出战角色");
			SetRoleBDEmpty(isEmpty: true);
			return;
		}
		int num2 = RoleBDGrooveList.get_Item(num);
		if (num2 == 0)
		{
			SetRoleBDEmpty(isEmpty: true);
			return;
		}
		SetRoleBDEmpty(isEmpty: false);
		UIUtils.SetImageAsync(PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num2).SkillGroupIconID, monoData.imgSkillIcon);
	}

	private void SetRoleBDEmpty(bool isEmpty)
	{
		UIUtils.SetActive(monoData.contentEmpty.gameObject, isEmpty);
		UIUtils.SetActive(monoData.imgSkillIcon.gameObject, !isEmpty);
		if (!isEmpty)
		{
			m_roleSkillMask.UpdateChildMaskable(monoData.imgSkillIcon.transform);
		}
	}

	private void onBDRefresh()
	{
		if (m_bdDataComponent == null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
			}
		}
		if (m_bdDataComponent != null)
		{
			BDGrooveList.Clear();
		}
		if (BDGrooveList.Count < 8)
		{
			for (int i = BDGrooveList.Count; i < 8; i++)
			{
				BDGrooveList.Add(-1);
			}
		}
		DrawBDGroovePanel();
		DrawBDListTip();
	}

	private void onBDTriggerSeqDataRefresh(VersionList<eBDTriggerStat> oldvalue, VersionList<eBDTriggerStat> newvalue)
	{
		DrawBDListTip();
	}

	private void onBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (newValue.Count > 0)
		{
			DrawBDListTip();
			return;
		}
		int num = (int)(m_groupId - 1);
		m_curScore = 0;
		if (num >= 0 && m_gameStateComponent.TeamPointsList.Count > num)
		{
			m_curScore = m_gameStateComponent.TeamPointsList.get_Item(num);
		}
		DrawBDSlider(m_curScore);
	}

	private void onBDGrooveListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (m_bdDataComponent != null)
		{
			BDGrooveList.Clear();
			BDGrooveList.AddRange(newValue);
		}
		if (BDGrooveList.Count < 8)
		{
			for (int i = BDGrooveList.Count; i < 8; i++)
			{
				BDGrooveList.Add(-1);
			}
		}
		DrawBDGroovePanel();
	}

	private void onRoleBDGrooveListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (m_bdDataComponent != null)
		{
			RoleBDGrooveList.Clear();
			RoleBDGrooveList.AddRange(newValue);
		}
		DrawRoleBDPanel();
	}

	private void onBossBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		onBossBDListRefresh(newValue);
	}

	private void onBossBDListRefresh(VersionList<int> newValue)
	{
		if (m_bdDataComponent.CurBossIDMS == LevelUtils.GetSceneAndModeId(m_world) && newValue.Count > 0)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(newValue);
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BossBDSelPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("BossBDSelPanelController", new UIBossBDSelectViewData(list), null, isImmediate: true);
			}
		}
	}

	private void OnSliderChange(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (m_groupId != 0 && newValue.Count >= m_groupId)
		{
			int num = newValue.get_Item((int)(m_groupId - 1));
			if (m_curScore != num)
			{
				m_curScore = num;
				DrawBDSlider(m_curScore);
			}
		}
	}

	private void onSpBDTimesChange(int times)
	{
		DrawRoleBDTrigger(times);
	}

	private void OnCharacterChangeNotify(uint oldEntityID, uint newEntityID)
	{
		DrawRoleBDPanel();
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			if (m_bdDataComponent != null)
			{
				m_bdDataComponent.OnRep_BDList.RemoveOnRepListener(onBDListRefresh);
			}
			m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
				commonBDComp = entity.GetComponent<PlayerBDDataComponent>();
			}
			if (m_bdDataComponent != null)
			{
				m_bdDataComponent.OnRep_BDList.AddOnRepListener(onBDListRefresh);
			}
			onBDRefresh();
		}
	}

	private void SafeAreaStateRefresh()
	{
		Entity entity = PawnUtil.LocalRoleEntity(m_world);
		if (entity != null && entity.HasTag(39))
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(200);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.CloseBroadCast(200);
		}
	}

	private void ShowTips(int BroadCastId, uint roleId, int itemId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = world.GetEntity(roleId);
		string playerName = world.GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId).GetComponent<PlayerPropertyAvartarComponent>().PlayerName;
		string value = "";
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap.ContainsKey(itemId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase.DataMap.get_Item(itemId).Name, out value);
		}
		MonoSingleton<UIViewManager>.Instance.ShowBroadCast(BroadCastId, playerName, value);
	}

	private void OnBtnBackpackClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("NewBuildDeckPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("NewBuildDeckPanelController");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowScreen("NewBuildDeckPanelController");
		}
	}

	private void OnBtnSpTriggerClick()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			if (ReliableMsgManager.Alloc(ReliableEventIndex<SpBDConfirmC2SReliableMsg>.Index) is SpBDConfirmC2SReliableMsg spBDConfirmC2SReliableMsg)
			{
				spBDConfirmC2SReliableMsg.playerEntityId = entity.ID;
				ReliableEventUtil.ClientSendReliableEvent(MonoSingleton<UIViewManager>.Instance.GetWorld(), spBDConfirmC2SReliableMsg);
			}
			UIUtils.SetActive(monoData.btnSpTrigger.gameObject, flag: false);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNewBackpackHudPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBackpack.onClick.AddListener(OnBtnBackpackClick);
		monoData.btnSpTrigger.onClick.AddListener(OnBtnSpTriggerClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBackpack.onClick.RemoveListener(OnBtnBackpackClick);
		monoData.btnSpTrigger.onClick.RemoveListener(OnBtnSpTriggerClick);
	}
}
