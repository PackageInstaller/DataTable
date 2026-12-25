using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeUITask(string p1) : UITask(typeof(InnerUpgradeUITask).Name)
{
	private int m_charId;

	private InnerUpgradeUIControllerNew m_UpgradeUICtrl;

	private UISceneLayer m_charChooseLayer;

	private CharacterChooseUIController m_charChooseUICtrl;

	private const string InnerInfo = "InnerInfo";

	private string oneKeyStartUnitInfo = "oneKeyStartUnitInfo";

	private string DSkillInfo = "DSkillInfo";

	private string AwakenSkillInfo = "AwakenSkillInfo";

	private string RectInfo = "RectInfo";

	private string ShowTipType = "ShowTipType";

	private string ShowTipInfo = "ShowTipInfo";

	private const string CharacterId = "CharacterId";

	private const string FakeStaticActor = "FakeStaticActor";

	private const string CharacterBranch = "CharacterBranch";

	private string CharacterBranchMove = "CharacterBranchMove";

	private string ShowingActiveAnimation = "ShowingActiveAnimation";

	private const string ReinforceInfo = "ReinforceInfo";

	private readonly LayerDesc[] m_LayerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CharacterInnerUpgradeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiHeroUIPrefabNew.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "Inner_CharacterChooseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab",
			m_isUILayer = true,
			m_isReserve = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterInnerUpgradeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InnerUpgradeUIControllerNew"),
			m_ctrlName = "InnerUpgradeUIControllerNew"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "Inner_CharacterChooseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterChooseUIController"),
			m_ctrlName = "CharacterChooseUIController"
		}
	};

	private List<InnerPowerSkillInfo> m_extraActivedSkill = new List<InnerPowerSkillInfo>(2);

	private CharacterInnerUpgradeUITipsController m_UITipCtrl;

	private IInnerUpgradeUnitInfoUIController m_curUnitInfoCtrl;

	private InnerUpgradeUnitInfoInfoUIController m_unitCtrl;

	private InnerUpgradeUnitInfoOneKeyUIController m_unitInfoOneKeyCtrl;

	private InnerAwakenUnitUIController m_unitAwakenCtrl;

	private InnerReinforceUnitUICtrl m_unitReinforceCtrl;

	private ENInnerPipeLineMaskType m_lastUnitViewType;

	private string m_innerUnitInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiInnerUnitPrefab.prefab";

	private string m_innerAllUnitInfoResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiInnerUnitPrefabNew.prefab";

	private string m_innerAwakenUnitResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/WuNeiUltimatePanelUIPrefab.prefab";

	private string m_innerReinforceUnitResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/WuNeiHouYuanUltimatePanelUIPrefab.prefab";

	protected override LayerDesc[] LayerDescArray => m_LayerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private CharacterInnerUpgradeUITipsController uiTipCtrl
	{
		get
		{
			if (null == m_UITipCtrl)
			{
				m_UITipCtrl = GameObjectUtility.AddControllerToGameObject<CharacterInnerUpgradeUITipsController>(MainLayer.LayerPrefabRoot);
			}
			return m_UITipCtrl;
		}
	}

	private InnerUpgradeUnitInfoInfoUIController UnitCtrl
	{
		get
		{
			if (null == m_unitCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_innerUnitInfoResPath), m_UpgradeUICtrl.m_unitDummy.transform);
				m_unitCtrl = gameObject.AddComponent<InnerUpgradeUnitInfoInfoUIController>();
				m_unitCtrl.EventOnConfirmBtnClick += EventUnitConfirmButtonCb;
				m_unitCtrl.EventOnNeedMaterialClick += EventClickNeedMaterialCb;
				return m_unitCtrl;
			}
			return m_unitCtrl;
		}
	}

	private InnerUpgradeUnitInfoOneKeyUIController UnitInfoOneKeyCtrl
	{
		get
		{
			if (null == m_unitInfoOneKeyCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_innerAllUnitInfoResPath), m_UpgradeUICtrl.m_unitDummy.transform);
				m_unitInfoOneKeyCtrl = gameObject.AddComponent<InnerUpgradeUnitInfoOneKeyUIController>();
				m_unitInfoOneKeyCtrl.EventOnConfirmBtnClick += EventUnitOnekeyConfirmButtonCb;
				m_unitInfoOneKeyCtrl.EventOnNeedMaterialClick += EventClickNeedMaterialCb;
				return m_unitInfoOneKeyCtrl;
			}
			return m_unitInfoOneKeyCtrl;
		}
	}

	private InnerAwakenUnitUIController UnitAwakenCtrl
	{
		get
		{
			if (null == m_unitAwakenCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_innerAwakenUnitResPath), m_UpgradeUICtrl.m_unitDummy.transform);
				m_unitAwakenCtrl = gameObject.AddComponent<InnerAwakenUnitUIController>();
				m_unitAwakenCtrl.EventOnConfirmBtnClick += EventUnitAwakenConfirmButtonCb;
				m_unitAwakenCtrl.EventOnNeedMaterialClick += EventClickNeedMaterialCb;
				m_unitAwakenCtrl.EventOnConfirmSkillBtnClick += EventUnitAwakenConfirmSkillButtonCb;
				return m_unitAwakenCtrl;
			}
			return m_unitAwakenCtrl;
		}
	}

	private InnerReinforceUnitUICtrl UnitReinforceCtrl
	{
		get
		{
			if (m_unitReinforceCtrl == null)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(m_innerReinforceUnitResPath), m_UpgradeUICtrl.m_unitDummy.transform);
				m_unitReinforceCtrl = gameObject.AddComponent<InnerReinforceUnitUICtrl>();
				m_unitReinforceCtrl.EventOnLearnClick += EventOnLearnReinforceClick;
				m_unitReinforceCtrl.EventOnNeedMaterialClick += EventClickNeedMaterialCb;
			}
			return m_unitReinforceCtrl;
		}
	}

	public static void StartTask(int p1, UIIntent p2 = null, InnerPowerBranch p3 = InnerPowerBranch.InnerPowerBranch_Unknow, ConfigDataInnerPowerUnitInfo p4 = null, Action p5 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(InnerUpgradeUITask).Name);
			uIIntentReturnable.SetParam("CharacterId", p1);
			uIIntentReturnable.SetParam("CharacterBranch", p3);
			uIIntentReturnable.SetParam("InnerInfo", p4);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, () =>
			{
				if (p5 != null)
				{
					p5();
				}
				UIUtility.FindUITaskWithType(typeof(InnerUpgradeUITask)).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	public static void StartTask(IStaticActor p1, UIIntent p2 = null, InnerPowerBranch p3 = InnerPowerBranch.InnerPowerBranch_Unknow, Action p4 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(InnerUpgradeUITask).Name);
			uIIntentReturnable.SetParam("FakeStaticActor", p1);
			uIIntentReturnable.SetParam("CharacterBranch", p3);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, () =>
			{
				if (p4 != null)
				{
					p4();
				}
				UIUtility.FindUITaskWithType(typeof(InnerUpgradeUITask)).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipleLineFromIntent(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipleLineFromIntent(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		HashSet<string> hashSet = new HashSet<string>();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
		foreach (ConfigDataInnerPowerUnitInfo innerPowerUnitInfo in CharacterInnerUIUtil.GetInnerPowerUnitInfos(m_charId))
		{
			Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> charId2Infos = ConfigDataInnerPowerLearnNeedItemInfo.CharId2Infos;
			if (!charId2Infos.ContainsKey(configDataInnerPowerInfo.ID) || !charId2Infos.get_Item(configDataInnerPowerInfo.ID).ContainsKey(innerPowerUnitInfo.NeedCharLevel))
			{
				continue;
			}
			ConfigDataInnerPowerLearnNeedItemInfo configDataInnerPowerLearnNeedItemInfo = charId2Infos.get_Item(configDataInnerPowerInfo.ID).get_Item(innerPowerUnitInfo.NeedCharLevel);
			foreach (ItemInfo mainNeedItem in configDataInnerPowerLearnNeedItemInfo.MainNeedItems)
			{
				hashSet.Add(UIUtility.GetItemIcon(mainNeedItem.ItemId, mainNeedItem.ItemType));
			}
			foreach (ItemInfo support1NeedItem in configDataInnerPowerLearnNeedItemInfo.Support1NeedItems)
			{
				hashSet.Add(UIUtility.GetItemIcon(support1NeedItem.ItemId, support1NeedItem.ItemType));
			}
			foreach (ItemInfo support2NeedItem in configDataInnerPowerLearnNeedItemInfo.Support2NeedItems)
			{
				hashSet.Add(UIUtility.GetItemIcon(support2NeedItem.ItemId, support2NeedItem.ItemType));
			}
		}
		if (configDataInnerPowerInfo != null)
		{
			foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
			{
				hashSet.Add(SkillUIInfo._0024HTb(skill.Id, skill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill));
			}
		}
		hashSet.Remove(string.Empty);
		hashSet.Remove(null);
		return new List<string>(hashSet);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_UpgradeUICtrl = m_uiCtrlArray[0] as InnerUpgradeUIControllerNew;
		m_UpgradeUICtrl.SetButtonClickListener("m_returnBtn", EventCloseBtnClickCb);
		m_UpgradeUICtrl.SetButtonClickListener("m_explainButton", EventClickExplainCb);
		m_UpgradeUICtrl.SetButtonClickListener("m_recommendBtn", EventClickRecommondBtnCb);
		m_UpgradeUICtrl.SetButtonClickListener("m_charSwitchButton", EventOnClickChooseChar);
		m_UpgradeUICtrl.EventOnItemClick += EventClickItemCb;
		m_UpgradeUICtrl.EventOnBranchClick += EventClickBranchCb;
		m_UpgradeUICtrl.EventOnClickScrollBackground += EventOnClickScrollBackgroundCb;
		m_UpgradeUICtrl.EventOnNeedMaterialClick += EventClickNeedMaterialCb;
		m_UpgradeUICtrl.EventOnBeginDrag += EventOnBeginDragCb;
		m_UpgradeUICtrl.ActionOnOneClickUpgradeBtnClick = OnOneClickUpgradeBtnClick;
		m_charChooseLayer = m_layerArray[1] as UISceneLayer;
		m_charChooseUICtrl = m_uiCtrlArray[1] as CharacterChooseUIController;
		m_charChooseUICtrl.SetButtonClickListener("m_closeButton", EventOnClickCloseChooseChar);
		m_charChooseUICtrl.EventOnUpdateViewInListAndDetail += OnCharChange;
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.QuickChgChar, OnCharChange);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		if (null != m_UITipCtrl)
		{
			m_UITipCtrl.Clear();
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnPause();
	}

	private void OnCharChange(int p1)
	{
		if (State == TaskState.Running)
		{
			m_charId = p1;
			(m_currIntent as UIIntentCustom).SetParam("CharacterId", m_charId);
			m_currPipeLineCtx.SetUpdateMask(15);
			StartUpdatePipeLine();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_UpgradeUICtrl != null)
		{
			m_UpgradeUICtrl.EventOnItemClick -= EventClickItemCb;
			m_UpgradeUICtrl.EventOnBranchClick -= EventClickBranchCbMove;
		}
		Singleton<EventManager>.Instance._0024zob<int>(EventID.QuickChgChar, OnCharChange);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_UpgradeUICtrl.ShowState();
		}
		UIIntentCustom customIntent = m_currIntent as UIIntentCustom;
		ENInnerPipeLineMaskType structParam = customIntent.GetStructParam<ENInnerPipeLineMaskType>(ShowTipType);
		object classParam = customIntent.GetClassParam<object>(ShowTipInfo);
		ConfigDataInnerPowerUnitInfo classParam2 = customIntent.GetClassParam<ConfigDataInnerPowerUnitInfo>("InnerInfo");
		InnerPowerSkillInfo classParam3 = customIntent.GetClassParam<InnerPowerSkillInfo>(DSkillInfo);
		InnerPowerBranch structParam2 = customIntent.GetStructParam<InnerPowerBranch>("CharacterBranch");
		InnerMoveType structParam3 = customIntent.GetStructParam<InnerMoveType>(CharacterBranchMove);
		structParam3 = ((!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume) ? structParam3 : InnerMoveType.Init);
		m_UpgradeUICtrl.CloseOneClickUpgradeBtn();
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			uiTipCtrl.ShowResult(structParam, classParam, m_charId, EventCloseTipPanelCb);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			ConfigDataInnerPowerUnitInfo classParam4 = customIntent.GetClassParam<ConfigDataInnerPowerUnitInfo>(oneKeyStartUnitInfo);
			uiTipCtrl.ShowOneKeyResult(m_charId, classParam4, classParam2, EventCloseTipPanelCb);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(4))
		{
			ConfigDataInnerPowerUnitInfo classParam5 = customIntent.GetClassParam<ConfigDataInnerPowerUnitInfo>(oneKeyStartUnitInfo);
			uiTipCtrl.ShowSuccessPanel(m_charId, classParam5, classParam2, EventCloseSuccessPanelCb);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(5))
		{
			ShowSucessAnimation(classParam2);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(6))
		{
			customIntent.SetParam(ShowingActiveAnimation, true);
			m_UpgradeUICtrl.ShowActiveStateAwaken(() =>
			{
				if (customIntent != null)
				{
					customIntent.SetParam(ShowingActiveAnimation, false);
				}
				if (State == TaskState.Running)
				{
					Pause();
					InnerUpgradeForceUITask.StartTask(m_charId, p2: true, m_currIntent);
				}
			});
		}
		if (m_currPipeLineCtx.IsNeedUpdate(7))
		{
			int awakenSkillId = customIntent.GetStructParam<int>(AwakenSkillInfo);
			customIntent.SetParam(ShowingActiveAnimation, true);
			m_UpgradeUICtrl.ShowActiveStateAwakenSkill(awakenSkillId, () =>
			{
				if (customIntent != null)
				{
					customIntent.SetParam(ShowingActiveAnimation, false);
				}
				if (State == TaskState.Running)
				{
					m_currPipeLineCtx.SetUpdateMask(15);
					m_currPipeLineCtx.AddUpdateMask(13);
					StartUpdatePipeLine();
					ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, awakenSkillId);
					CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024Cnd();
					if (configDataInnerForceArcaneSkillInfo != null && characterInnerForceInfo != null)
					{
						int p = configDataInnerForceArcaneSkillInfo.Skill1;
						SkillTypeEnum p2 = (configDataInnerForceArcaneSkillInfo.IsActive1 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
						if (characterInnerForceInfo.ActiveArcaneSkillIds.Contains(configDataInnerForceArcaneSkillInfo.Skill2) || characterInnerForceInfo.PassiveArcaneSkillIds.Contains(configDataInnerForceArcaneSkillInfo.Skill2))
						{
							p = configDataInnerForceArcaneSkillInfo.Skill2;
							p2 = (configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
						}
						uiTipCtrl.ShowAwakenSkillSuccessPanel(m_charId, awakenSkillId, p, p2);
					}
				}
			});
		}
		if (m_currPipeLineCtx.IsNeedUpdate(15))
		{
			m_UpgradeUICtrl.UpdateView(m_charId, structParam2, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(8))
		{
			UpdateUnitView(m_charId, classParam2);
			m_UpgradeUICtrl.OpenUnitInfo(classParam2);
			m_UpgradeUICtrl.MoveToInnerItem(classParam2, m_charId, structParam3, ScrollRect.MovementType.Unrestricted);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(10))
		{
			UpdateUnitView(m_charId, classParam3);
			m_UpgradeUICtrl.OpenUnitInfo(classParam3);
			m_UpgradeUICtrl.MoveToInnerItem(classParam3, m_charId, structParam3);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(9))
		{
			int structParam4 = customIntent.GetStructParam<int>(AwakenSkillInfo);
			ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
			m_UpgradeUICtrl.OpenUnitInfo(configDataInnerPowerInfo.AwakenUnit, structParam4);
			m_UpgradeUICtrl.MoveToInnerItem(configDataInnerPowerInfo.AwakenUnit, m_charId, structParam3, ScrollRect.MovementType.Unrestricted);
			UpdateUnitView(m_charId, structParam4);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(16))
		{
			int structParam5 = customIntent.GetStructParam<int>("ReinforceInfo");
			m_UpgradeUICtrl.OpenReinforceUnitInfo();
			m_UpgradeUICtrl.MoveToInnerItem(null, m_charId, structParam3, ScrollRect.MovementType.Unrestricted);
			UpdateReinforceUnitView(m_charId, structParam5);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(14))
		{
			m_UpgradeUICtrl.MoveToInnerItem(classParam2, m_charId, structParam3, ScrollRect.MovementType.Clamped);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(11))
		{
			m_UpgradeUICtrl.MoveToInnerItem(structParam2, m_charId, structParam3);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(13))
		{
			UpdateUnitView();
		}
		if (m_currPipeLineCtx.IsNeedUpdate(12))
		{
			EventOnClickScrollBackgroundCb();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (State == TaskState.Running)
		{
			if (m_currIntent is UIIntentCustom uIIntentCustom && uIIntentCustom.GetStructParam<bool>(ShowingActiveAnimation))
			{
				EnableUIInput(p1: false, p2: false);
			}
			else
			{
				EnableUIInput(p1: true, p2: true);
			}
		}
	}

	private void InitPipleLineFromIntent(UIIntent p1)
	{
		if (!(p1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		IStaticActor classParam = uIIntentCustom.GetClassParam<IStaticActor>("FakeStaticActor");
		InnerFakeStaticActorHelper.SetActor(classParam);
		m_charId = classParam?._0024IJC() ?? uIIntentCustom.GetStructParam<int>("CharacterId");
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>("InnerInfo");
		InnerPowerBranch structParam = uIIntentCustom.GetStructParam<InnerPowerBranch>("CharacterBranch");
		int structParam2 = uIIntentCustom.GetStructParam<int>(AwakenSkillInfo);
		int structParam3 = uIIntentCustom.GetStructParam<int>("ReinforceInfo");
		m_currPipeLineCtx.SetUpdateMask(15);
		if (configDataInnerPowerUnitInfo == null)
		{
			ConfigDataInnerPowerUnitInfo firstUnactivedUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(m_charId, InnerPowerBranch.InnerPowerBranch_Main);
			ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
			if (firstUnactivedUnit != null)
			{
				configDataInnerPowerUnitInfo = firstUnactivedUnit;
			}
			else
			{
				configDataInnerPowerUnitInfo = ((configDataInnerPowerInfo != null) ? configDataInnerPowerInfo.AwakenUnit : configDataInnerPowerUnitInfo);
			}
			uIIntentCustom.SetParam("InnerInfo", configDataInnerPowerUnitInfo);
		}
		if (structParam3 > 0)
		{
			m_currPipeLineCtx.AddUpdateMask(16);
		}
		else if (structParam2 > 0)
		{
			m_currPipeLineCtx.AddUpdateMask(9);
		}
		else if (configDataInnerPowerUnitInfo != null && CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, configDataInnerPowerUnitInfo) == structParam)
		{
			m_currPipeLineCtx.AddUpdateMask(8);
		}
		else if (configDataInnerPowerUnitInfo != null)
		{
			m_currPipeLineCtx.AddUpdateMask(14);
		}
	}

	private void EventClickBranchCbWithNoMove(InnerPowerBranch p1)
	{
		EventClickBranchImp(p1, InnerMoveType.NotMove);
	}

	private void EventClickBranchCbMove(InnerPowerBranch p1)
	{
		EventClickBranchImp(p1);
	}

	private void EventClickBranchCb(InnerPowerBranch p1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
		if (configDataInnerPowerInfo != null && configDataInnerPowerInfo.Branch2Units.ContainsKey(p1))
		{
			CharacterInnerUIUtil.GetCurInnerLevel(m_charId, p1);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = staticActor?._0024yMd(p1);
			configDataInnerPowerUnitInfo = ((configDataInnerPowerUnitInfo != null) ? configDataInnerPowerUnitInfo : configDataInnerPowerInfo.Branch2Units.get_Item(p1).get_Item(configDataInnerPowerInfo.Branch2Units.get_Item(p1).Count - 1));
			if (configDataInnerPowerUnitInfo != null)
			{
				EventClickItemCb(ENInnerPipeLineMaskType.ClickInnerUnit, configDataInnerPowerUnitInfo);
			}
		}
	}

	private void EventClickBranchImp(InnerPowerBranch p1, InnerMoveType p2 = InnerMoveType.Move)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterBranch", p1);
			uIIntentCustom.SetParam(CharacterBranchMove, p2);
		}
		m_currPipeLineCtx.AddUpdateMask(11);
		StartUpdatePipeLine();
	}

	private void EventClickExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_InnerPower);
	}

	private void EventClickRecommondBtnCb(UIControllerBase p1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		string item = ((staticActor != null) ? staticActor._0024Qmd().GetCharacterShowInfo().NamePingYing : string.Empty);
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		windowJumpIntent.PushParam("userInfo");
		windowJumpIntent.PushParam(new List<string> { "hero", "subpage" });
		windowJumpIntent.PushParam(new List<string> { item, "wuneituijian" });
		WindowJump.JumpTo(WindowJump.JumpType.WebActionCustom, windowJumpIntent);
	}

	private void EventOnClickScrollBackgroundCb()
	{
		ResetCustomIntent();
		CloseUnit();
		m_UpgradeUICtrl.CloseUnitInfo();
	}

	private void EventOnBeginDragCb()
	{
		ResetCustomIntent();
		CloseUnit();
		m_UpgradeUICtrl.BeginDrag();
	}

	private void EventOnClickChooseChar(UIControllerBase p1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		EventOnClickScrollBackgroundCb();
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Normal);
		m_charChooseUICtrl.UpdateView(m_charId);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase p1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_charChooseLayer);
		});
	}

	private void ResetCustomIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("InnerInfo", null);
			uIIntentCustom.SetParam("CharacterBranch", InnerPowerBranch.InnerPowerBranch_Unknow);
			uIIntentCustom.SetParam(AwakenSkillInfo, 0);
			uIIntentCustom.SetParam(DSkillInfo, null);
			uIIntentCustom.SetParam("ReinforceInfo", 0);
		}
	}

	private void OnOneClickUpgradeBtnClick()
	{
		if (!GameStaticVar.gamePlayer._0024JoD(m_charId, 1, out var p) && p != 3002)
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
			return;
		}
		InnerUpgradeOneStepUITask.StartUITask(CurrentIntent, m_charId, () =>
		{
			if (CurrentIntent is UIIntentCustom uIIntentCustom)
			{
				UpdateUnitView(m_charId, uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>("InnerInfo"));
			}
			m_UpgradeUICtrl.ShowActiveStateAwaken(() =>
			{
				m_currPipeLineCtx.SetUpdateMask(15);
				StartUpdatePipeLine(CurrentIntent);
				m_UpgradeUICtrl.OpenOneClickUpgradeBtn();
			});
		});
	}

	private void EventCloseBtnClickCb(UIControllerBase p1)
	{
		EventOnClickScrollBackgroundCb();
		Pause();
		CharacterUIUtility.SetCharIdToPrevIntent(m_currIntent, m_charId);
		ReturnPrevUITask();
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			UpdateUnitView();
		}
	}

	private void EventOnLearnReinforceClick(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p1);
		if (!GameStaticVar.gamePlayer._0024UiD(configDataCharacterReInforceInfo.UnlockNeedItems))
		{
			foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
			{
				if (!gamePlayer._0024viD(unlockNeedItem))
				{
					EventClickNeedMaterialCb(unlockNeedItem);
					return;
				}
			}
		}
		new ReinforceUnlockNetTask(m_charId, p1).Send((ReinforceUnlockNetTask reinforceUnlockNetTask) =>
		{
			if (reinforceUnlockNetTask.Result == 0)
			{
				uiTipCtrl.ShowReinforceSkillSuccPanel(m_charId, p1);
				if (State == TaskState.Running)
				{
					m_currPipeLineCtx.SetUpdateMask(15);
					m_currPipeLineCtx.AddUpdateMask(13);
					StartUpdatePipeLine();
				}
			}
		});
	}

	private void ShowSucessAnimation(ConfigDataInnerPowerUnitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		UIIntentCustom customIntent = m_currIntent as UIIntentCustom;
		if (customIntent != null)
		{
			customIntent.SetParam(ShowingActiveAnimation, true);
		}
		m_UpgradeUICtrl.ShowActiveState(p1, () =>
		{
			if (customIntent != null)
			{
				customIntent.SetParam(ShowingActiveAnimation, false);
			}
			if (State == TaskState.Running)
			{
				m_currPipeLineCtx.SetUpdateMask(15);
				m_currPipeLineCtx.AddUpdateMask(13);
				m_currPipeLineCtx.AddUpdateMask(4);
				StartUpdatePipeLine();
			}
		});
	}

	private void EventCloseSuccessPanelCb(ConfigDataInnerPowerUnitInfo p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			ConfigDataInnerPowerUnitInfo classParam = uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>(oneKeyStartUnitInfo);
			uIIntentCustom.SetParam("InnerInfo", p1);
			m_extraActivedSkill.Clear();
			if (classParam == null)
			{
				uIIntentCustom.SetParam(ShowTipType, ENInnerPipeLineMaskType.ShowTipInnerInfo);
				uIIntentCustom.SetParam(ShowTipInfo, p1);
				CharacterInnerUIUtil.GetInnerDSkill(m_charId, p1, m_extraActivedSkill);
				m_currPipeLineCtx.SetUpdateMask(2);
			}
			else
			{
				m_currPipeLineCtx.SetUpdateMask(3);
			}
			StartUpdatePipeLine();
		}
	}

	private void EventCloseTipPanelCb()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>("InnerInfo");
		bool flag = false;
		if (m_extraActivedSkill.Count > 0)
		{
			InnerPowerSkillInfo p = m_extraActivedSkill.get_Item(0);
			m_extraActivedSkill.RemoveAt(0);
			CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, p, out var p2, out var _);
			flag = p2;
			if (flag)
			{
				uIIntentCustom.SetParam(ShowTipType, ENInnerPipeLineMaskType.ShowTipDSkill);
				uIIntentCustom.SetParam(ShowTipInfo, p);
				m_currPipeLineCtx.SetUpdateMask(2);
				StartUpdatePipeLine();
			}
		}
		if (!flag)
		{
			m_currPipeLineCtx.SetUpdateMask(12);
			StartUpdatePipeLine();
		}
	}

	public void UpdateUnitView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo != null)
		{
			IInnerUpgradeUnitInfoUIController innerUpgradeUnitInfoUIController = null;
			if (p4 > 0)
			{
				innerUpgradeUnitInfoUIController = UnitReinforceCtrl;
			}
			else if (p2 != configDataInnerPowerInfo.AwakenUnit)
			{
				innerUpgradeUnitInfoUIController = ((!CharacterInnerUIUtil.CanOneKeyUpgradePowerUnit(p1, p2)) ? ((IInnerUpgradeUnitInfoUIController)UnitCtrl) : ((IInnerUpgradeUnitInfoUIController)UnitInfoOneKeyCtrl));
			}
			else
			{
				innerUpgradeUnitInfoUIController = UnitAwakenCtrl;
				m_UpgradeUICtrl.TryShowOneClickUpgradeBtn();
			}
			ChangeCurUnitCtrl(innerUpgradeUnitInfoUIController);
			if (m_curUnitInfoCtrl != null)
			{
				m_curUnitInfoCtrl.UpdateView(p1, p2, p3, p4);
			}
			m_lastUnitViewType = ENInnerPipeLineMaskType.ClickInnerUnit;
		}
	}

	public void UpdateUnitView(int p1, InnerPowerSkillInfo p2)
	{
		ChangeCurUnitCtrl(UnitCtrl);
		UnitCtrl.UpdateView(p1, p2);
		m_lastUnitViewType = ENInnerPipeLineMaskType.ClickDSkill;
	}

	public void UpdateUnitView(int p1, int p2)
	{
		ChangeCurUnitCtrl(UnitAwakenCtrl);
		UnitAwakenCtrl.UpdateView(p1, p2);
		m_lastUnitViewType = ENInnerPipeLineMaskType.ClickAwakenSkill;
	}

	private void UpdateReinforceUnitView(int p1, int p2)
	{
		ChangeCurUnitCtrl(UnitReinforceCtrl);
		UnitReinforceCtrl.UpdateView(p1, null, p3: true, p2);
		m_lastUnitViewType = ENInnerPipeLineMaskType.ClickReinforce;
	}

	public void UpdateUnitView()
	{
		if (m_curUnitInfoCtrl != null)
		{
			UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
			if (m_lastUnitViewType == ENInnerPipeLineMaskType.ClickInnerUnit)
			{
				ConfigDataInnerPowerUnitInfo classParam = uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>("InnerInfo");
				UpdateUnitView(m_charId, classParam, p3: false);
			}
			else if (m_lastUnitViewType == ENInnerPipeLineMaskType.ClickDSkill)
			{
				InnerPowerSkillInfo classParam2 = uIIntentCustom.GetClassParam<InnerPowerSkillInfo>(DSkillInfo);
				UpdateUnitView(m_charId, classParam2);
			}
			else if (m_lastUnitViewType == ENInnerPipeLineMaskType.ClickAwakenSkill)
			{
				int structParam = uIIntentCustom.GetStructParam<int>(AwakenSkillInfo);
				UpdateUnitView(m_charId, structParam);
			}
			else if (m_lastUnitViewType == ENInnerPipeLineMaskType.ClickReinforce)
			{
				int structParam2 = uIIntentCustom.GetStructParam<int>("ReinforceInfo");
				UpdateReinforceUnitView(m_charId, structParam2);
			}
		}
	}

	public void CloseUnit()
	{
		if (m_curUnitInfoCtrl != null)
		{
			m_curUnitInfoCtrl.Close();
		}
	}

	private void ChangeCurUnitCtrl(IInnerUpgradeUnitInfoUIController p1)
	{
		if (m_curUnitInfoCtrl != null && m_curUnitInfoCtrl != p1)
		{
			m_curUnitInfoCtrl.Close();
		}
		m_curUnitInfoCtrl = p1;
	}

	private void EventUnitConfirmButtonCb(ConfigDataInnerPowerUnitInfo p1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, p1);
		int p2 = 0;
		bool p3 = obj.GamePlayer._0024WnD(m_charId, innerPowerBranch, out p2);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		IEnumerable<ItemInfo> enumerable;
		if (staticActor == null)
		{
			IEnumerable<ItemInfo> emptyItemInfos = EnumerableEmptyRefs.EmptyItemInfos;
			enumerable = emptyItemInfos;
		}
		else
		{
			enumerable = staticActor._0024ZMd(innerPowerBranch);
		}
		IEnumerable<ItemInfo> p4 = enumerable;
		Debug.Log("InnerUpgrade EventUnitConfirmButtonCb errCode=" + p2 + " canLearn=" + p3 + " branch=" + innerPowerBranch.ToString() + " charId=" + m_charId);
		EventClickConfirmButtonCb(p1, p3, p2, p4, p1.CostPointCount, SendInnerUpgradeMsg);
	}

	private void EventUnitOnekeyConfirmButtonCb(ConfigDataInnerPowerUnitInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, p1);
		int p2 = 0;
		int p3 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		InnerUpgradeUnitInfoOneKeyUIController.GetNeedItemInfos(m_charId, p1, list, out p2);
		bool p4 = p1 != null && projectUPlayerContext.GamePlayer._0024xnD(m_charId, p1.ID, innerPowerBranch, out p3);
		Debug.Log("InnerUpgrade EventUnitOnekeyConfirmButtonCb errCode=" + p3 + " canLearn=" + p4 + " ID=" + p1.ID + " branch=" + innerPowerBranch.ToString() + " charId=" + m_charId);
		EventClickConfirmButtonCb(p1, p4, p3, list, p2, SendInnerUpgradeAllMsg);
	}

	private void EventUnitAwakenConfirmButtonCb(ConfigDataInnerPowerUnitInfo p1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = staticActor._0024Jnd();
		int p2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024HoD(m_charId, out p2);
		Debug.Log("InnerUpgrade EventUnitAwakenConfirmButtonCb errCode=" + p2 + " canRefine=" + flag + " charId=" + m_charId);
		switch (p2)
		{
		case 11100:
			Pause();
			InnerUpgradeForceUITask.StartTask(m_charId, p2: false, m_currIntent);
			return;
		case 3002:
		{
			foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
			{
				if (!projectUPlayerContext.GamePlayer._0024viD(material))
				{
					EventClickNeedMaterialCb(material);
					break;
				}
			}
			return;
		}
		}
		if (flag)
		{
			if (SpecificMaterialUtility.NeedExclusiveInnerForceMaterial(m_charId) && SpecificMaterialUtility.HaveExclusiveInnerForceMaterial(m_charId, out var p3, out var p4) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveInnerForceMaterialUse))
			{
				string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(p4);
				MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), p3, exclusiveMaterialNames), SendRefineNetTask, null, (bool flag2) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveInnerForceMaterialUse, !flag2);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				SendRefineNetTask();
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void SendRefineNetTask()
	{
		CharacterInnerForceRefinedStartNetTask characterInnerForceRefinedStartNetTask = new CharacterInnerForceRefinedStartNetTask(m_charId);
		characterInnerForceRefinedStartNetTask.EventOnStop += (Task p1) =>
		{
			CharacterInnerForceRefinedStartNetTask characterInnerForceRefinedStartNetTask2 = p1 as CharacterInnerForceRefinedStartNetTask;
			if (characterInnerForceRefinedStartNetTask2.Result == 0)
			{
				AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
				obj.SetParam("InnerInfo", configDataInnerPowerInfo.AwakenUnit);
				m_currPipeLineCtx.SetUpdateMask(6);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterInnerForceRefinedStartNetTask2.Result);
			}
		};
		characterInnerForceRefinedStartNetTask.Start();
	}

	private void EventUnitAwakenConfirmSkillButtonCb(int p1, int p2)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, p1);
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataInnerForceArcaneSkillInfo == null)
		{
			return;
		}
		int p3 = 0;
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == p2) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		bool flag = projectUPlayerContext.GamePlayer._0024koD(m_charId, p2, out p3);
		Debug.Log("InnerUpgrade EventUnitAwakenConfirmSkillButtonCb errCode=" + p3 + " canLearn=" + flag + " skillId=" + p2 + " charId=" + m_charId);
		if (flag)
		{
			if (SpecificMaterialUtility.NeedExclusiveArcaneSkillMaterial(m_charId, p2) && SpecificMaterialUtility.HaveExclusiveArcaneSkillMaterial(m_charId, out var p4, out var p5) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveArcaneSkillMaterialUse))
			{
				string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(p5);
				MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), p4, exclusiveMaterialNames), () =>
				{
					SendLearnNetTask(p1, p2);
				}, null, (bool flag2) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveArcaneSkillMaterialUse, !flag2);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				SendLearnNetTask(p1, p2);
			}
			return;
		}
		if (p3 == 3002)
		{
			foreach (ItemInfo item in repeatedField)
			{
				if (!projectUPlayerContext.GamePlayer._0024viD(item))
				{
					EventClickNeedMaterialCb(item);
					break;
				}
			}
			return;
		}
		CommonUtility.ShowErrorCodeStringInfo(p3);
	}

	private void SendLearnNetTask(int p1, int p2)
	{
		CharacterLearnInnerForceArcaneSkillNetTask characterLearnInnerForceArcaneSkillNetTask = new CharacterLearnInnerForceArcaneSkillNetTask(m_charId, p2);
		characterLearnInnerForceArcaneSkillNetTask.EventOnStop += (Task task) =>
		{
			CharacterLearnInnerForceArcaneSkillNetTask characterLearnInnerForceArcaneSkillNetTask2 = task as CharacterLearnInnerForceArcaneSkillNetTask;
			if (characterLearnInnerForceArcaneSkillNetTask2.Result == 0)
			{
				AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
				obj.SetParam("InnerInfo", configDataInnerPowerInfo.AwakenUnit);
				obj.SetParam(AwakenSkillInfo, p1);
				m_currPipeLineCtx.SetUpdateMask(7);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterLearnInnerForceArcaneSkillNetTask2.Result);
			}
		};
		characterLearnInnerForceArcaneSkillNetTask.Start();
	}

	private void EventClickConfirmButtonCb(ConfigDataInnerPowerUnitInfo p1, bool p2, int p3, IEnumerable<ItemInfo> p4, int p5, Action<ConfigDataInnerPowerUnitInfo> p6)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (uIIntentCustom == null || p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (p2)
		{
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ConsumeCommonInner) && staticActor._0024And() < p5)
			{
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerUseCommonInnerPoint);
				List<ItemInfo> list = new List<ItemInfo>(p4);
				ConfigDataItemInfo innerPowerMaterialItemConfig = SpecificMaterialUtility.InnerPowerMaterialItemConfig;
				if (innerPowerMaterialItemConfig != null)
				{
					list.Add(new ItemInfo
					{
						ItemId = innerPowerMaterialItemConfig.ID,
						ItemType = ItemType.ItemType_Item,
						Count = p5 - staticActor._0024And()
					});
				}
				if (SpecificMaterialUtility.NeedExclusiveInnerPowerMaterial(list) && SpecificMaterialUtility.HaveExclusiveInnerPowerMaterial(m_charId, out var p7, out var p8))
				{
					string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(p8);
					text = text + "\n" + string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), p7, exclusiveMaterialNames);
				}
				MessageBox.Show(text, () =>
				{
					p6(p1);
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ConsumeCommonInner, !flag);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				p6(p1);
			}
		}
		else if (!p2 && (p3 == 3002 || p3 == 3224))
		{
			foreach (ItemInfo item in p4)
			{
				if (!projectUPlayerContext.GamePlayer._0024viD(item))
				{
					EventClickNeedMaterialCb(item);
					return;
				}
			}
			ConfigDataItemInfo innerPowerMaterialItemConfig2 = SpecificMaterialUtility.InnerPowerMaterialItemConfig;
			if (innerPowerMaterialItemConfig2 != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_ItemCountNotEnough.GetString(), innerPowerMaterialItemConfig2.ItemName));
			}
			EventClickNeedMaterialCb(CharacterInnerUIUtil.GetCommonInnerPointItemInfo());
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(p3));
		}
	}

	private void SendInnerUpgradeMsg(ConfigDataInnerPowerUnitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		CharacterLearnInnerPowerNetTask characterLearnInnerPowerNetTask = new CharacterLearnInnerPowerNetTask(m_charId, CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, p1));
		characterLearnInnerPowerNetTask.EventOnStop += (Task task) =>
		{
			CharacterLearnInnerPowerNetTask characterLearnInnerPowerNetTask2 = task as CharacterLearnInnerPowerNetTask;
			if (characterLearnInnerPowerNetTask2.Result == 0)
			{
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				obj.SetParam("InnerInfo", p1);
				obj.SetParam(oneKeyStartUnitInfo, null);
				AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
				m_currPipeLineCtx.SetUpdateMask(5);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterLearnInnerPowerNetTask2.Result);
			}
		};
		characterLearnInnerPowerNetTask.Start();
	}

	private void SendInnerUpgradeAllMsg(ConfigDataInnerPowerUnitInfo p1)
	{
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, p1);
		ConfigDataInnerPowerUnitInfo firstUnactiveUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(m_charId, innerPowerBranch);
		if (p1 == null || firstUnactiveUnit == null)
		{
			return;
		}
		CharacterOneClickLearnInnerPowerNetTask characterOneClickLearnInnerPowerNetTask = new CharacterOneClickLearnInnerPowerNetTask(m_charId, innerPowerBranch, p1.ID);
		characterOneClickLearnInnerPowerNetTask.EventOnStop += (Task task) =>
		{
			CharacterOneClickLearnInnerPowerNetTask characterOneClickLearnInnerPowerNetTask2 = task as CharacterOneClickLearnInnerPowerNetTask;
			if (characterOneClickLearnInnerPowerNetTask2.Result == 0)
			{
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				obj.SetParam("InnerInfo", p1);
				obj.SetParam(oneKeyStartUnitInfo, firstUnactiveUnit);
				AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
				m_currPipeLineCtx.SetUpdateMask(5);
				StartUpdatePipeLine();
			}
			else
			{
				m_currPipeLineCtx.SetUpdateMask(15);
				m_currPipeLineCtx.AddUpdateMask(12);
				StartUpdatePipeLine();
				CommonUtility.ShowErrorCodeStringInfo(characterOneClickLearnInnerPowerNetTask2.Result);
			}
		};
		characterOneClickLearnInnerPowerNetTask.Start();
	}

	private void EventClickNeedMaterialCb(ItemInfo p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		if (configDataItemInfo != null)
		{
			SpecificMaterialType p2 = SpecificMaterialType.UnKnow;
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_InnerPowerPoint || SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(p1.ItemId, out p2))
			{
				SpecificMaterialListUITask.StartUITask(m_charId, p2, CurrentIntent);
			}
			else
			{
				ItemGetApproachUITask.StartUITask(p1.ItemType, p1.ItemId, m_currIntent, p1.Count);
			}
		}
	}

	private void EventClickItemCb(ENInnerPipeLineMaskType p1, object p2)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		ResetCustomIntent();
		if (uIIntentCustom != null)
		{
			uIIntentCustom.SetParam(CharacterBranchMove, InnerMoveType.Move);
			switch (p1)
			{
			case ENInnerPipeLineMaskType.ClickInnerUnit:
				uIIntentCustom.SetParam("InnerInfo", p2);
				uIIntentCustom.SetParam("CharacterBranch", CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, p2 as ConfigDataInnerPowerUnitInfo));
				break;
			case ENInnerPipeLineMaskType.ClickDSkill:
				uIIntentCustom.SetParam(DSkillInfo, p2);
				break;
			case ENInnerPipeLineMaskType.ClickAwakenSkill:
				uIIntentCustom.SetParam(AwakenSkillInfo, p2);
				break;
			case ENInnerPipeLineMaskType.ClickReinforce:
				uIIntentCustom.SetParam("ReinforceInfo", p2);
				break;
			}
		}
		m_currPipeLineCtx.SetUpdateMask((int)p1);
		StartUpdatePipeLine();
	}
}
