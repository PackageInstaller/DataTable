#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BackpackHudPanelController : LobbyBasePanelController
{
	private MonoBackpackHudPanelController monoData;

	private World m_world;

	private IMessageSystem m_messageService;

	private PlayerBDDataComponent commonBDComp;

	private PlayerOldBDDataRepComponent m_bdDataComponent;

	private uint m_groupId;

	private Animation m_hudAnimation;

	private const string BDHudInAni = "Ani_BackpackPanelController_Btn_In";

	private const string BDHudOutAni = "Ani_BackpackPanelController_Btn_Out";

	private Animation m_cardGroupItemLAnim;

	private Animation m_cardGroupItemRAnim;

	private const string BDCardItemAni_In = "Ani_CardGroupItem_In";

	private const string BDCardItemAni_Select = "Ani_CardGroupItem_Select";

	private const string BDCardItemAni_OutPVP = "Ani_CardGroupItem_Out_PVP";

	private const string BDCardItemAni_OutPVE = "Ani_CardGroupItem_Out_PVE";

	private const string BDItemQualityAni_ = "Ani_BuildDeckCardIconItem_";

	private List<Image> m_GroovyBdItemList;

	private List<int> BDList;

	private List<int> BDGrooveList;

	private const int BDMaxCount = 8;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI | HudState.TimelineHideUI;

	private int BDGrooveNumber;

	private List<int> BDTransmissionList;

	private bool randomOnce;

	private List<uint> BDTargetProcessNum;

	private int BDTargetProcessIndex = -1;

	private uint LastBDTargetProcessNum;

	private bool isFirstFlag;

	protected override void OnOpen()
	{
		Debug.Log("[BD Sys] BackpackHudPanelController.Open");
		base.OnOpen();
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null)
		{
			m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
			commonBDComp = entity.GetComponent<PlayerBDDataComponent>();
		}
		m_groupId = TeamUtils.GetTeamGroupId(m_world, PawnUtil.LocalPlayerEntity(m_world));
		AddListener();
		if (m_GroovyBdItemList == null)
		{
			m_GroovyBdItemList = CollectionPool<List<Image>, Image>.Get();
		}
		if (m_GroovyBdItemList.Count < 8)
		{
			m_GroovyBdItemList.Clear();
			monoData.listModule.IdleAll();
			for (int i = 0; i < 4; i++)
			{
				Transform transform = monoData.listModule.AddListItem().transform.Find("#img_module");
				if (transform != null)
				{
					Image component = transform.GetComponent<Image>();
					if (component != null)
					{
						m_GroovyBdItemList.Add(component);
					}
				}
			}
			monoData.listModuleR.IdleAll();
			for (int j = 0; j < 4; j++)
			{
				monoData.listModuleR.AddListItem();
			}
			for (int num = 3; num >= 0; num--)
			{
				Transform transform2 = monoData.listModuleR.GetItemByIndex(num).transform.Find("#img_module");
				if (transform2 != null)
				{
					Image component2 = transform2.GetComponent<Image>();
					if (component2 != null)
					{
						m_GroovyBdItemList.Add(component2);
					}
				}
			}
		}
		BDGrooveList = CollectionPool<List<int>, int>.Get();
		BDTransmissionList = CollectionPool<List<int>, int>.Get();
		BDList = CollectionPool<List<int>, int>.Get();
		BDTargetProcessNum = CollectionPool<List<uint>, uint>.Get();
		if (m_bdDataComponent != null)
		{
			BDGrooveNumber = commonBDComp.BDGrooveList.Count;
			BDGrooveList.Clear();
			BDGrooveList.AddRange(commonBDComp.BDGrooveList);
			onSpBDTimesChange(m_bdDataComponent.SpBD_Times);
		}
		if (BDGrooveList.Count < 8)
		{
			for (int k = BDGrooveList.Count; k < 8; k++)
			{
				BDGrooveList.Add(-1);
			}
		}
		m_world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		DrawBDGroovePanel();
		InitBDSliderData();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Debug.Log("[BD Sys] BackpackHudPanelController.Close");
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveListener();
		BDGrooveList.Clear();
		BDGrooveNumber = 0;
		BDTransmissionList.Clear();
		CollectionPool<List<int>, int>.Release(BDGrooveList);
		CollectionPool<List<int>, int>.Release(BDTransmissionList);
		CollectionPool<List<int>, int>.Release(BDList);
		CollectionPool<List<uint>, uint>.Release(BDTargetProcessNum);
		base.OnClose();
	}

	private void AddListener()
	{
		Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
		Signals.Get<GetBDSingal>().AddListener(onBDChange);
		Signals.Get<GetSpBDTriggerSingal>().AddListener(onSpBDTimesChange);
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.AddOnRepListener(onBDListRefresh);
			commonBDComp.OnRep_BDGrooveList.AddOnRepListener(onBDGrooveListRefresh);
		}
		if (m_world != null)
		{
			m_messageService = m_world.GetService<IMessageSystem>("MessageService");
			if (m_messageService != null)
			{
				m_messageService.AddListenerCB(40010u, SafeAreaStateRefresh);
				m_messageService.AddListenerCB<int, uint, int>(40041u, ShowTips);
				m_messageService.AddListenerCB<uint, int>(6201u, OnSliderChanged);
			}
		}
	}

	private void RemoveListener()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		Signals.Get<GetBDSingal>().RemoveListener(onBDChange);
		Signals.Get<GetSpBDTriggerSingal>().RemoveListener(onSpBDTimesChange);
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.RemoveOnRepListener(onBDListRefresh);
			commonBDComp.OnRep_BDGrooveList.RemoveOnRepListener(onBDGrooveListRefresh);
		}
		if (m_messageService != null)
		{
			m_messageService.RemoveListenerCB(40010u, SafeAreaStateRefresh);
			m_messageService.RemoveListenerCB<int, uint, int>(40041u, ShowTips);
			m_messageService.RemoveListenerCB<uint, int>(6201u, OnSliderChanged);
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		m_hudAnimation.Play("Ani_BackpackPanelController_Btn_In");
	}

	protected override void OnHide()
	{
		base.OnHide();
		m_hudAnimation.Play("Ani_BackpackPanelController_Btn_Out");
	}

	private void DrawBDGroovePanel()
	{
		for (int i = 0; i < 8; i++)
		{
			if (i < BDGrooveList.Count)
			{
				if (BDGrooveList.get_Item(i) == -1)
				{
					UIUtils.SetImageAsync(1800, m_GroovyBdItemList.get_Item(i));
				}
				else if (BDGrooveList.get_Item(i) == 0)
				{
					UIUtils.SetImageAsync(1801, m_GroovyBdItemList.get_Item(i));
				}
				else
				{
					UIUtils.SetImageAsync(1802, m_GroovyBdItemList.get_Item(i));
				}
			}
			else
			{
				UIUtils.SetImageAsync(1800, m_GroovyBdItemList.get_Item(i));
			}
		}
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
				commonBDComp = entity.GetComponent<PlayerBDDataComponent>();
			}
			if (m_bdDataComponent != null)
			{
				m_bdDataComponent.OnRep_BDList.RemoveOnRepListener(onBDListRefresh);
				m_bdDataComponent.OnRep_BDList.AddOnRepListener(onBDListRefresh);
				commonBDComp.OnRep_BDGrooveList.RemoveOnRepListener(onBDGrooveListRefresh);
				commonBDComp.OnRep_BDGrooveList.AddOnRepListener(onBDGrooveListRefresh);
			}
			InitBDSliderData();
			onBDChange();
		}
	}

	private void onBDChange()
	{
		if (m_bdDataComponent == null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent>();
				commonBDComp = entity.GetComponent<PlayerBDDataComponent>();
			}
		}
		if (m_bdDataComponent != null)
		{
			BDList.Clear();
			BDList.AddRange(m_bdDataComponent.BDList);
			BDGrooveNumber = commonBDComp.BDGrooveList.Count;
			BDGrooveList.Clear();
			BDGrooveList.AddRange(commonBDComp.BDGrooveList);
		}
		if (BDGrooveList.Count < 8)
		{
			for (int i = BDGrooveList.Count; i < 8; i++)
			{
				BDGrooveList.Add(-1);
			}
		}
		DrawBDGroovePanel();
		DrawPanel();
	}

	private void onBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		BDList.Clear();
		BDList.AddRange(newValue);
		_ = m_bdDataComponent;
		DrawPanel();
	}

	private void onBDGrooveListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (m_bdDataComponent != null)
		{
			BDGrooveNumber = commonBDComp.BDGrooveList.Count;
			BDGrooveList.Clear();
			BDGrooveList.AddRange(commonBDComp.BDGrooveList);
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

	private void onSpBDTimesChange(int times)
	{
		UIUtils.SetActive(monoData.btnSpTrigger.gameObject, times > 0);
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

	public void OpenBackpackPanelControllerScreen()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("NewBuildDeckPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("NewBuildDeckPanelController");
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowScreen("NewBuildDeckPanelController");
		}
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null)
		{
			PlayerOldBDDataRepComponent component = entity.GetComponent<PlayerOldBDDataRepComponent>();
			PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent>();
			if (component.BDList.Count > 0)
			{
				List<int> list = CollectionPool<List<int>, int>.Get();
				List<int> list2 = CollectionPool<List<int>, int>.Get();
				list.AddRange(component2.BDGrooveList);
				list2.AddRange(component.BDWarehouseList);
				list2.AddRange(component.BDList);
				CollectionPool<List<int>, int>.Release(list);
				CollectionPool<List<int>, int>.Release(list2);
			}
		}
	}

	private void ShowDBPanel(int sliderValue)
	{
		if (GetComponent<CanvasGroup>().alpha == 0f)
		{
			BDTransmissionList.Add(sliderValue);
		}
		else
		{
			PawnUtil.LocalRoleEntity(m_world);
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

	private void InitBDSliderData()
	{
	}

	private void CreateBDIcon(uint value, bool isUse)
	{
		if (!BDTargetProcessNum.Contains(value))
		{
			BDTargetProcessNum.Add(value);
			BDTargetProcessNum.Sort();
		}
		if (isUse)
		{
			if (LastBDTargetProcessNum <= value)
			{
				LastBDTargetProcessNum = value;
			}
			BDTargetProcessIndex = BDTargetProcessNum.IndexOf(LastBDTargetProcessNum);
		}
	}

	private void OnSliderChanged(uint groupId, int score)
	{
		if (m_groupId != groupId)
		{
			return;
		}
		uint num = 40u;
		int count = BDTargetProcessNum.Count;
		if (count > 0)
		{
			int num2 = math.min(BDTargetProcessIndex + 1, count - 1);
			num = ((num2 != 0) ? (BDTargetProcessNum.get_Item(num2) - BDTargetProcessNum.get_Item(num2 - 1)) : BDTargetProcessNum.get_Item(num2));
		}
		float num3 = ((num == 0) ? 1f : ((float)(score - LastBDTargetProcessNum) / (float)num));
		if (num3 >= 1f)
		{
			Transform transform = monoData?.btnBackpack?.transform?.GetChild(0);
			if (transform != null)
			{
				transform.GetComponent<Animation>()?.Play();
			}
		}
		else
		{
			Transform panelRotaitionBD = monoData.panelRotaitionBD;
			panelRotaitionBD.GetComponent<RectTransform>().localRotation = Quaternion.Euler(0f, 0f, -360f * num3);
			panelRotaitionBD.GetComponent<Animation>()?.Play();
		}
		if (monoData != null)
		{
			monoData.imgSliderBD.fillAmount = num3 % 1f;
		}
	}

	private void DrawPanel()
	{
		if (BDList.Count < 2)
		{
			return;
		}
		int key = BDList.get_Item(0);
		int key2 = BDList.get_Item(1);
		monoData.contentLayout.gameObject.SetActive(value: true);
		if (!randomOnce)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(390);
		}
		else
		{
			randomOnce = false;
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(key);
		if ((object)monoData.BuildDeckCardIconItemL != null)
		{
			Animation component = monoData.BuildDeckCardIconItemL.GetComponent<Animation>();
			int gradeLevel = passiveSkillGroup.GradeLevel;
			component.clip = component.GetClip("Ani_BuildDeckCardIconItem_" + gradeLevel);
			component.Play();
		}
		m_cardGroupItemLAnim.clip = m_cardGroupItemLAnim.GetClip("Ani_CardGroupItem_In");
		m_cardGroupItemLAnim.Play();
		UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgIconL);
		uint playerRoleId = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld()).GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		string value;
		if (passiveSkillGroup.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item((int)playerRoleId), out value);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0), out value);
		}
		monoData.txtBDNameL.SetText(value);
		monoData.btnMainL.interactable = true;
		monoData.btnMainL.onClick.RemoveAllListeners();
		monoData.btnMainL.onClick.AddListener(() =>
		{
			monoData.btnMainL.interactable = false;
			monoData.btnMainR.interactable = false;
			m_cardGroupItemLAnim.Play("Ani_CardGroupItem_Select");
			float length = m_cardGroupItemLAnim.clip.length;
			if (GameModeUtils.IsPVEMode(m_world))
			{
				m_cardGroupItemRAnim.Play("Ani_CardGroupItem_Out_PVE");
			}
			else
			{
				m_cardGroupItemRAnim.Play("Ani_CardGroupItem_Out_PVP");
			}
			float length2 = m_cardGroupItemRAnim.clip.length;
			AddPassiveSkill(0, Mathf.Max(length2, length));
		});
		PassiveSkillGroup passiveSkillGroup2 = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(key2);
		if ((object)monoData.BuildDeckCardIconItemR != null)
		{
			Animation component2 = monoData.BuildDeckCardIconItemR.GetComponent<Animation>();
			int gradeLevel = passiveSkillGroup2.GradeLevel;
			component2.clip = component2.GetClip("Ani_BuildDeckCardIconItem_" + gradeLevel);
			component2.Play();
		}
		m_cardGroupItemRAnim.Play("Ani_CardGroupItem_In");
		UIUtils.SetImageAsync(passiveSkillGroup2.SkillGroupIconID, monoData.imgIconR);
		if (passiveSkillGroup2.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupDescribe.get_Item((int)playerRoleId), out value);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupDescribe.get_Item(0), out value);
		}
		monoData.txtBDNameR.SetText(value);
		monoData.btnMainR.interactable = true;
		monoData.btnMainR.onClick.RemoveAllListeners();
		monoData.btnMainR.onClick.AddListener(() =>
		{
			monoData.btnMainL.interactable = false;
			monoData.btnMainR.interactable = false;
			m_cardGroupItemRAnim.Play("Ani_CardGroupItem_Select");
			float length = m_cardGroupItemRAnim.clip.length;
			if (GameModeUtils.IsPVEMode(m_world))
			{
				m_cardGroupItemLAnim.Play("Ani_CardGroupItem_Out_PVE");
			}
			else
			{
				m_cardGroupItemLAnim.Play("Ani_CardGroupItem_Out_PVP");
			}
			float length2 = m_cardGroupItemLAnim.clip.length;
			AddPassiveSkill(1, Mathf.Max(length, length2));
		});
	}

	public void AddPassiveSkill(int index, float aniTime)
	{
		if (index < 0 || index >= BDList.Count)
		{
			Log.Error($"[BD]: 无效的索引: {index}. BDList.Count: {BDList.Count}");
			return;
		}
		Signals.Get<GetBDFinsihSingal>().Dispatch();
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		Entity entity2 = PawnUtil.LocalRoleEntity(m_world);
		if (entity2 != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<SelectBDReliableMsg>.Index) is SelectBDReliableMsg selectBDReliableMsg)
			{
				selectBDReliableMsg.RequestFrame = world.CommandFrame;
				selectBDReliableMsg.BdIndex = index;
				selectBDReliableMsg.SkillID = BDList.get_Item(index);
				selectBDReliableMsg.playerEntityId = entity.ID;
				selectBDReliableMsg.roleEntityId = entity2.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, selectBDReliableMsg);
			}
			if (monoData.imgSliderBD.fillAmount == 1f)
			{
				monoData.imgSliderBD.fillAmount = 0f;
			}
			Invoke("CloseSelectPanel", aniTime);
		}
	}

	public static void SetDB(List<int> BDGrooveList, List<int> BDWarehouseList, int currentDragItemId)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		Entity entity2 = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null && entity2 != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<SetBDReliableMsg>.Index) is SetBDReliableMsg setBDReliableMsg)
			{
				setBDReliableMsg.RequestFrame = world.CommandFrame;
				setBDReliableMsg.playerEntityId = entity.ID;
				setBDReliableMsg.roleEntityId = entity2.ID;
				setBDReliableMsg.currentDragItemId = currentDragItemId;
				setBDReliableMsg.BDGrooveList = BDGrooveList;
				setBDReliableMsg.BDWarehouseList = BDWarehouseList;
				ReliableEventUtil.ClientSendReliableEvent(world, setBDReliableMsg);
			}
		}
	}

	public void CloseSelectPanel()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null && entity.GetComponent<PlayerBDDataComponent>().UnlockNum == 0)
		{
			if (BDList != null)
			{
				BDList.Clear();
				Debug.Log("[BD] BDList.Clear()");
			}
			monoData.contentLayout.gameObject.SetActive(value: false);
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
			return;
		}
		Show();
		if (BDTransmissionList.Count <= 0)
		{
			return;
		}
		foreach (int bDTransmission in BDTransmissionList)
		{
			ShowDBPanel(bDTransmission);
		}
		BDTransmissionList.Clear();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoBackpackHudPanelController>();
			m_hudAnimation = monoData.btnBackpack.GetComponent<Animation>();
			m_cardGroupItemLAnim = monoData.aniCardGroupItemL.GetComponent<Animation>();
			m_cardGroupItemRAnim = monoData.aniCardGroupItemR.GetComponent<Animation>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBackpack.onClick.AddListener(OpenBackpackPanelControllerScreen);
		monoData.btnSpTrigger.onClick.AddListener(OnBtnSpTriggerClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBackpack.onClick.RemoveListener(OpenBackpackPanelControllerScreen);
		monoData.btnSpTrigger.onClick.RemoveListener(OnBtnSpTriggerClick);
	}
}
