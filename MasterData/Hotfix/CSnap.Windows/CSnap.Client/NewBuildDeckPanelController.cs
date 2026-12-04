#define LOG_PUBLISH
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CSnap.Client.Backpack;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class NewBuildDeckPanelController : APanelController
{
	private enum eTipsConfigID : ulong
	{
		SwichErrorTip = 2300uL
	}

	private const int CommonBDSlotNum = 8;

	private const string Ani_BDChoose_FirstIn = "Ani_NewBuildDeckPanelController_BdChoose_FirstIn";

	private const string Ani_BDChoose_In = "Ani_NewBuildDeckPanelController_BdChoose_In";

	private const string Ani_BDChooseItem = "Ani_BDCardDetailItem_Choose";

	private MonoNewBuildDeckPanelController monoData;

	private Animation ani_bdChoose;

	private World m_world;

	private uint m_playerEntityId;

	private PlayerOldBDDataRepComponent m_bdDataComponent;

	private PlayerBDDataComponent commonBDComp;

	private BuildDeckRoot m_buildDeckRoot;

	private BDCardDetailPopup m_detailPopup;

	private List<MonoBDCardDetailItem> m_chooseBdList;

	private Animation Ani_ChooseBDItem_1;

	private Animation Ani_ChooseBDItem_2;

	private uint m_chooseTimerToken;

	private List<uint> m_roleBaseIds;

	private bool isChooseStat;

	protected override void OnOpen()
	{
		m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(m_world);
		if (entity != null)
		{
			m_playerEntityId = entity.ID;
			m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
			commonBDComp = entity.GetComponent<PlayerBDDataComponent, Game>();
			Signals.Get<ReconnectBattleSignal>().AddListener(onConnectionSuccess);
			AddCompListener();
			InitBDRoot();
			InitBDChooseRoot();
		}
	}

	private void onConnectionSuccess(bool isSuccess)
	{
		if (isSuccess)
		{
			RemoveCompListener();
			m_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalPlayerEntity(m_world);
			if (entity != null)
			{
				m_playerEntityId = entity.ID;
				m_bdDataComponent = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
				AddCompListener();
				isChooseStat = m_bdDataComponent.BDList.Count > 0;
				ShowBDPanel(isShow: true);
			}
		}
	}

	protected override void OnClose()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(onConnectionSuccess);
		RemoveCompListener();
	}

	protected override void OnShow()
	{
		PlayerOldBDDataRepComponent bdDataComponent = m_bdDataComponent;
		isChooseStat = bdDataComponent != null && bdDataComponent.BDList.Count > 0;
		ShowBDPanel(isShow: true);
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void AddCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.AddOnRepListener(onBDListRefresh);
		}
	}

	private void RemoveCompListener()
	{
		if (m_bdDataComponent != null)
		{
			m_bdDataComponent.OnRep_BDList.RemoveOnRepListener(onBDListRefresh);
		}
	}

	private void ShowBDPanel(bool isShow = false)
	{
		if (m_chooseTimerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_chooseTimerToken);
			m_chooseTimerToken = 0u;
		}
		if (m_bdDataComponent == null)
		{
			StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
			Log.Error($"[BD] ShowBDPanel error, EntityId:{m_playerEntityId} : m_bdDataComponent is null");
			Log.Error(stackTrace.ToString());
			return;
		}
		bool flag = m_bdDataComponent.BDList.Count > 0;
		if (!flag)
		{
			isChooseStat = false;
		}
		RefreshBtnChoose(flag);
		UIUtils.SetActive(monoData.contentMain.gameObject, !isChooseStat);
		UIUtils.SetActive(monoData.contentBdChoose.gameObject, isChooseStat);
		if (isChooseStat)
		{
			RefreshChooseBD(isShow);
		}
	}

	private void RefreshBtnChoose(bool canChooseBD)
	{
		UIUtils.SetActive(monoData.goChangeActive, canChooseBD);
		UIUtils.SetActive(monoData.goChangeInactive, !canChooseBD);
	}

	private void InitBDRoot()
	{
	}

	private void InitBDChooseRoot()
	{
		if (m_chooseBdList == null)
		{
			m_chooseBdList = CollectionPool<List<MonoBDCardDetailItem>, MonoBDCardDetailItem>.Get();
			m_chooseBdList.Add(monoData.SkillCardDetailItem1.GetComponent<MonoBDCardDetailItem>());
			m_chooseBdList.Add(monoData.SkillCardDetailItem2.GetComponent<MonoBDCardDetailItem>());
		}
	}

	private void RefreshChooseBD(bool isNew)
	{
		string text = null;
		text = ((!isNew) ? "Ani_NewBuildDeckPanelController_BdChoose_In" : "Ani_NewBuildDeckPanelController_BdChoose_FirstIn");
		AnimationState animationState = ani_bdChoose.get_Item(text);
		if (animationState != null)
		{
			animationState.time = 0f;
			ani_bdChoose.Play(text);
		}
		monoData.txtNum.SetText(commonBDComp.UnlockNum.ToString());
		VersionList<int> bDList = m_bdDataComponent.BDList;
		for (int i = 0; i < m_chooseBdList.Count; i++)
		{
			if (bDList.Count > i)
			{
				if (Ani_ChooseBDItem_1 != null)
				{
					Ani_ChooseBDItem_1.get_Item("Ani_BDCardDetailItem_Choose").time = 0f;
					Ani_ChooseBDItem_1.Sample();
				}
				RefreshChooseBDItem(m_chooseBdList.get_Item(i), bDList.get_Item(i));
			}
			else
			{
				if (Ani_ChooseBDItem_2 != null)
				{
					Ani_ChooseBDItem_2.get_Item("Ani_BDCardDetailItem_Choose").time = 0f;
					Ani_ChooseBDItem_2.Sample();
				}
				RefreshChooseBDItem(m_chooseBdList.get_Item(i), 0);
			}
		}
	}

	private void RefreshChooseBDItem(MonoBDCardDetailItem mono, int bdId)
	{
		if (bdId == 0)
		{
			return;
		}
		PassiveSkillGroup passiveSkillGroup = null;
		if (bdId != 0)
		{
			passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		}
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)passiveSkillGroup.GradeLevel, isBg: true);
		qualityColor.a = 67;
		mono.imgQuality.color = qualityColor;
		mono.goBDCardIconItem.GetComponent<NewBDCardIconItem>().ShowItemView(passiveSkillGroup);
		uint playerRoleId = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld()).GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
		string value;
		if (passiveSkillGroup.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item((int)playerRoleId), out value);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item(0), out value);
		}
		string value2;
		if (passiveSkillGroup.SkillGroupDetailedDescribe.Keys.Contains((int)playerRoleId))
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item((int)playerRoleId), out value2);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0), out value2);
		}
		mono.txtSkilName.SetText(value);
		mono.txtDesc.SetText(value2);
		mono.listTag.IdleAll();
		for (int i = 0; i < passiveSkillGroup.ShowTag.Count; i++)
		{
			int num = passiveSkillGroup.ShowTag.get_Item(0);
			SkillPassiveTag skillPassiveTag = null;
			if (num != 0)
			{
				skillPassiveTag = PbConfigManager.GetTables().TbSkillPassiveTag.Get(num);
			}
			if (skillPassiveTag != null)
			{
				mono.listTag.AddListItem().GetComponentInChildren<UIText>().SetText((ulong)skillPassiveTag.Name);
			}
		}
	}

	public void AddPassiveSkill(int index)
	{
		Entity entity = PawnUtil.LocalRoleEntity(m_world);
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SelectBDReliableMsg>.Index) is SelectBDReliableMsg selectBDReliableMsg)
		{
			selectBDReliableMsg.RequestFrame = m_world.CommandFrame;
			selectBDReliableMsg.BdIndex = index;
			selectBDReliableMsg.SkillID = m_bdDataComponent.BDList.get_Item(index);
			selectBDReliableMsg.playerEntityId = m_playerEntityId;
			selectBDReliableMsg.roleEntityId = entity.ID;
			ReliableEventUtil.ClientSendReliableEvent(m_world, selectBDReliableMsg);
		}
	}

	private void onBDListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (isChooseStat)
		{
			if (m_chooseTimerToken != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(m_chooseTimerToken);
				m_chooseTimerToken = 0u;
			}
			if (Ani_ChooseBDItem_1 != null && Ani_ChooseBDItem_1.isPlaying)
			{
				m_chooseTimerToken = MonoSingleton<TimerManager>.Instance.AddTimer(DelayShowBDPanel, 0f, -1);
				return;
			}
			if (Ani_ChooseBDItem_2 != null && Ani_ChooseBDItem_2.isPlaying)
			{
				m_chooseTimerToken = MonoSingleton<TimerManager>.Instance.AddTimer(DelayShowBDPanel, 0f, -1);
				return;
			}
		}
		ShowBDPanel();
	}

	private void DelayShowBDPanel()
	{
		if (!Ani_ChooseBDItem_1.isPlaying && !Ani_ChooseBDItem_2.isPlaying)
		{
			ShowBDPanel();
			if (m_chooseTimerToken != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(m_chooseTimerToken);
				m_chooseTimerToken = 0u;
			}
		}
	}

	private void OnBtnChangeClick()
	{
		if (m_bdDataComponent.BDList.Count > 0)
		{
			isChooseStat = !isChooseStat;
			ShowBDPanel();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(2300);
		}
	}

	private void OnBtnBdClick()
	{
	}

	private void OnBtnBagClick()
	{
	}

	private void OnBtnClosePopupClick()
	{
		if (m_buildDeckRoot != null)
		{
			m_buildDeckRoot.ChangeSelect(isRole: false, -1);
		}
		UIUtils.SetActive(monoData.contentPopup.gameObject, flag: false);
	}

	private void OnChooseBD(int index)
	{
		AddPassiveSkill(index);
		Signals.Get<GetBDFinsihSingal>().Dispatch();
		if (index == 0)
		{
			Ani_ChooseBDItem_1?.Play();
		}
		else
		{
			Ani_ChooseBDItem_2?.Play();
		}
	}

	private void OnClickBDSlot(bool isRole, int index, int bdId)
	{
		UIUtils.SetActive(monoData.contentPopup.gameObject, flag: true);
		m_detailPopup.ShowItemView(bdId);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNewBuildDeckPanelController>();
			ani_bdChoose = monoData.contentBdChoose.gameObject.GetComponent<Animation>();
			m_buildDeckRoot = monoData.goBDRoot.GetComponent<BuildDeckRoot>();
			m_detailPopup = monoData.goBdCardDetailPopup.GetComponent<BDCardDetailPopup>();
			Ani_ChooseBDItem_1 = monoData.SkillCardDetailItem1.GetComponent<Animation>();
			Ani_ChooseBDItem_2 = monoData.SkillCardDetailItem2.GetComponent<Animation>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnChange.onClick.AddListener(OnBtnChangeClick);
		monoData.btnBd.onClick.AddListener(OnBtnBdClick);
		monoData.btnBag.onClick.AddListener(OnBtnBagClick);
		monoData.btnClosePopup.onClick.AddListener(OnBtnClosePopupClick);
		if (monoData.SkillCardDetailItem1.TryGetComponent<UIButton>(out var component))
		{
			component.onClick.AddListener(() =>
			{
				OnChooseBD(0);
			});
		}
		if (monoData.SkillCardDetailItem2.TryGetComponent<UIButton>(out var component2))
		{
			component2.onClick.AddListener(() =>
			{
				OnChooseBD(1);
			});
		}
		if (m_buildDeckRoot != null)
		{
			m_buildDeckRoot.ClickBDSlotCallback = OnClickBDSlot;
		}
	}

	protected override void RemoveListeners()
	{
		monoData.btnChange.onClick.RemoveListener(OnBtnChangeClick);
		monoData.btnBd.onClick.RemoveListener(OnBtnBdClick);
		monoData.btnBag.onClick.RemoveListener(OnBtnBagClick);
		monoData.btnClosePopup.onClick.RemoveListener(OnBtnClosePopupClick);
		if (monoData.SkillCardDetailItem1.TryGetComponent<UIButton>(out var component))
		{
			component.onClick.RemoveAllListeners();
		}
		if (monoData.SkillCardDetailItem2.TryGetComponent<UIButton>(out var component2))
		{
			component2.onClick.RemoveAllListeners();
		}
		if (m_buildDeckRoot != null)
		{
			m_buildDeckRoot.ClickBDSlotCallback = null;
		}
	}
}
