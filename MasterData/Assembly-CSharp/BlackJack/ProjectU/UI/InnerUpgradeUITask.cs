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

public class InnerUpgradeUITask(string _1) : UITask(typeof(InnerUpgradeUITask).Name)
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

	public static void StartTask(int _1, UIIntent _1 = null, InnerPowerBranch _1 = InnerPowerBranch.InnerPowerBranch_Unknow, ConfigDataInnerPowerUnitInfo _1 = null, Action _1 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(InnerUpgradeUITask).Name);
			uIIntentReturnable.SetParam("CharacterId", _1);
			uIIntentReturnable.SetParam("CharacterBranch", _1);
			uIIntentReturnable.SetParam("InnerInfo", _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, () =>
			{
				if (_1 != null)
				{
					_1();
				}
				UIUtility.FindUITaskWithType(typeof(InnerUpgradeUITask)).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	public static void StartTask(IStaticActor _1, UIIntent _1 = null, InnerPowerBranch _1 = InnerPowerBranch.InnerPowerBranch_Unknow, Action _1 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(InnerUpgradeUITask).Name);
			uIIntentReturnable.SetParam("FakeStaticActor", _1);
			uIIntentReturnable.SetParam("CharacterBranch", _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, () =>
			{
				if (_1 != null)
				{
					_1();
				}
				UIUtility.FindUITaskWithType(typeof(InnerUpgradeUITask)).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipleLineFromIntent(_1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipleLineFromIntent(_1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (!InnerFakeStaticActorHelper.HaveFakeActor)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		}
		return base.OnNewIntent(_1, _1);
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
				hashSet.Add(SkillUIInfo._0024atb(skill.Id, skill.IsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill));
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
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.QuickChgChar, OnCharChange);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		if (null != m_UITipCtrl)
		{
			m_UITipCtrl.Clear();
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnPause();
	}

	private void OnCharChange(int _1)
	{
		if (State == TaskState.Running)
		{
			m_charId = _1;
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
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.QuickChgChar, OnCharChange);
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
					InnerUpgradeForceUITask.StartTask(m_charId, _1: true, m_currIntent);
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
					CharacterInnerForceInfo characterInnerForceInfo = InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024Amd();
					if (configDataInnerForceArcaneSkillInfo != null && characterInnerForceInfo != null)
					{
						int num = configDataInnerForceArcaneSkillInfo.Skill1;
						SkillTypeEnum skillTypeEnum = (configDataInnerForceArcaneSkillInfo.IsActive1 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
						if (characterInnerForceInfo.ActiveArcaneSkillIds.Contains(configDataInnerForceArcaneSkillInfo.Skill2) || characterInnerForceInfo.PassiveArcaneSkillIds.Contains(configDataInnerForceArcaneSkillInfo.Skill2))
						{
							num = configDataInnerForceArcaneSkillInfo.Skill2;
							skillTypeEnum = (configDataInnerForceArcaneSkillInfo.IsActive2 ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
						}
						uiTipCtrl.ShowAwakenSkillSuccessPanel(m_charId, awakenSkillId, num, skillTypeEnum);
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
				EnableUIInput(false, false);
			}
			else
			{
				EnableUIInput(true, true);
			}
		}
	}

	private void InitPipleLineFromIntent(UIIntent _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		IStaticActor classParam = uIIntentCustom.GetClassParam<IStaticActor>("FakeStaticActor");
		InnerFakeStaticActorHelper.SetActor(classParam);
		m_charId = classParam?._0024MIC() ?? uIIntentCustom.GetStructParam<int>("CharacterId");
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

	private void EventClickBranchCbWithNoMove(InnerPowerBranch _1)
	{
		EventClickBranchImp(_1, InnerMoveType.NotMove);
	}

	private void EventClickBranchCbMove(InnerPowerBranch _1)
	{
		EventClickBranchImp(_1);
	}

	private void EventClickBranchCb(InnerPowerBranch _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
		if (configDataInnerPowerInfo != null && configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			CharacterInnerUIUtil.GetCurInnerLevel(m_charId, _1);
			ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = staticActor?._0024wLd(_1);
			configDataInnerPowerUnitInfo = ((configDataInnerPowerUnitInfo != null) ? configDataInnerPowerUnitInfo : configDataInnerPowerInfo.Branch2Units.get_Item(_1).get_Item(configDataInnerPowerInfo.Branch2Units.get_Item(_1).Count - 1));
			if (configDataInnerPowerUnitInfo != null)
			{
				EventClickItemCb(ENInnerPipeLineMaskType.ClickInnerUnit, configDataInnerPowerUnitInfo);
			}
		}
	}

	private void EventClickBranchImp(InnerPowerBranch _1, InnerMoveType _1 = InnerMoveType.Move)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterBranch", _1);
			uIIntentCustom.SetParam(CharacterBranchMove, _1);
		}
		m_currPipeLineCtx.AddUpdateMask(11);
		StartUpdatePipeLine();
	}

	private void EventClickExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_InnerPower);
	}

	private void EventClickRecommondBtnCb(UIControllerBase _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		string item = ((staticActor != null) ? staticActor._0024Old().GetCharacterShowInfo().NamePingYing : string.Empty);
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

	private void EventOnClickChooseChar(UIControllerBase _1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		EventOnClickScrollBackgroundCb();
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Normal);
		m_charChooseUICtrl.UpdateView(m_charId);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase _1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: false), _1: true, delegate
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
		if (!GameStaticVar.gamePlayer._0024HnD(m_charId, 1, out var ) &&  != 3002)
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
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

	private void EventCloseBtnClickCb(UIControllerBase _1)
	{
		EventOnClickScrollBackgroundCb();
		Pause();
		CharacterUIUtility.SetCharIdToPrevIntent(m_currIntent, m_charId);
		ReturnPrevUITask();
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (_1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			UpdateUnitView();
		}
	}

	private void EventOnLearnReinforceClick(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		if (!GameStaticVar.gamePlayer._0024ShD(configDataCharacterReInforceInfo.UnlockNeedItems))
		{
			foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
			{
				if (!gamePlayer._0024thD(unlockNeedItem))
				{
					EventClickNeedMaterialCb(unlockNeedItem);
					return;
				}
			}
		}
		new ReinforceUnlockNetTask(m_charId, _1).Send((ReinforceUnlockNetTask reinforceUnlockNetTask) =>
		{
			if (reinforceUnlockNetTask.Result == 0)
			{
				uiTipCtrl.ShowReinforceSkillSuccPanel(m_charId, _1);
				if (State == TaskState.Running)
				{
					m_currPipeLineCtx.SetUpdateMask(15);
					m_currPipeLineCtx.AddUpdateMask(13);
					StartUpdatePipeLine();
				}
			}
		});
	}

	private void ShowSucessAnimation(ConfigDataInnerPowerUnitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		UIIntentCustom customIntent = m_currIntent as UIIntentCustom;
		if (customIntent != null)
		{
			customIntent.SetParam(ShowingActiveAnimation, true);
		}
		m_UpgradeUICtrl.ShowActiveState(_1, () =>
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

	private void EventCloseSuccessPanelCb(ConfigDataInnerPowerUnitInfo _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			ConfigDataInnerPowerUnitInfo classParam = uIIntentCustom.GetClassParam<ConfigDataInnerPowerUnitInfo>(oneKeyStartUnitInfo);
			uIIntentCustom.SetParam("InnerInfo", _1);
			m_extraActivedSkill.Clear();
			if (classParam == null)
			{
				uIIntentCustom.SetParam(ShowTipType, ENInnerPipeLineMaskType.ShowTipInnerInfo);
				uIIntentCustom.SetParam(ShowTipInfo, _1);
				CharacterInnerUIUtil.GetInnerDSkill(m_charId, _1, m_extraActivedSkill);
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
			InnerPowerSkillInfo innerPowerSkillInfo = m_extraActivedSkill.get_Item(0);
			m_extraActivedSkill.RemoveAt(0);
			CharacterInnerUIUtil.GetInnerDSkillServerInfo(m_charId, innerPowerSkillInfo, out var , out var _);
			flag = ;
			if (flag)
			{
				uIIntentCustom.SetParam(ShowTipType, ENInnerPipeLineMaskType.ShowTipDSkill);
				uIIntentCustom.SetParam(ShowTipInfo, innerPowerSkillInfo);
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

	public void UpdateUnitView(int _1, ConfigDataInnerPowerUnitInfo _1, bool _1 = true, int _1 = 0)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo != null)
		{
			IInnerUpgradeUnitInfoUIController innerUpgradeUnitInfoUIController = null;
			if (_1 > 0)
			{
				innerUpgradeUnitInfoUIController = UnitReinforceCtrl;
			}
			else if (_1 != configDataInnerPowerInfo.AwakenUnit)
			{
				innerUpgradeUnitInfoUIController = ((!CharacterInnerUIUtil.CanOneKeyUpgradePowerUnit(_1, _1)) ? ((IInnerUpgradeUnitInfoUIController)UnitCtrl) : ((IInnerUpgradeUnitInfoUIController)UnitInfoOneKeyCtrl));
			}
			else
			{
				innerUpgradeUnitInfoUIController = UnitAwakenCtrl;
				m_UpgradeUICtrl.TryShowOneClickUpgradeBtn();
			}
			ChangeCurUnitCtrl(innerUpgradeUnitInfoUIController);
			if (m_curUnitInfoCtrl != null)
			{
				m_curUnitInfoCtrl.UpdateView(_1, _1, _1, _1);
			}
			m_lastUnitViewType = ENInnerPipeLineMaskType.ClickInnerUnit;
		}
	}

	public void UpdateUnitView(int _1, InnerPowerSkillInfo _1)
	{
		ChangeCurUnitCtrl(UnitCtrl);
		UnitCtrl.UpdateView(_1, _1);
		m_lastUnitViewType = ENInnerPipeLineMaskType.ClickDSkill;
	}

	public void UpdateUnitView(int _1, int _1)
	{
		ChangeCurUnitCtrl(UnitAwakenCtrl);
		UnitAwakenCtrl.UpdateView(_1, _1);
		m_lastUnitViewType = ENInnerPipeLineMaskType.ClickAwakenSkill;
	}

	private void UpdateReinforceUnitView(int _1, int _1)
	{
		ChangeCurUnitCtrl(UnitReinforceCtrl);
		UnitReinforceCtrl.UpdateView(_1, null, _1: true, _1);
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
				UpdateUnitView(m_charId, classParam, false);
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

	private void ChangeCurUnitCtrl(IInnerUpgradeUnitInfoUIController _1)
	{
		if (m_curUnitInfoCtrl != null && m_curUnitInfoCtrl != _1)
		{
			m_curUnitInfoCtrl.Close();
		}
		m_curUnitInfoCtrl = _1;
	}

	private void EventUnitConfirmButtonCb(ConfigDataInnerPowerUnitInfo _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, _1);
		int _2 = 0;
		bool flag = obj.GamePlayer._0024UmD(m_charId, innerPowerBranch, out _2);
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		IEnumerable<ItemInfo> enumerable;
		if (staticActor == null)
		{
			IEnumerable<ItemInfo> emptyItemInfos = EnumerableEmptyRefs.EmptyItemInfos;
			enumerable = emptyItemInfos;
		}
		else
		{
			enumerable = staticActor._0024XLd(innerPowerBranch);
		}
		IEnumerable<ItemInfo> enumerable2 = enumerable;
		Debug.Log("InnerUpgrade EventUnitConfirmButtonCb errCode=" + _2 + " canLearn=" + flag + " branch=" + innerPowerBranch.ToString() + " charId=" + m_charId);
		EventClickConfirmButtonCb(_1, flag, _2, enumerable2, _1.CostPointCount, SendInnerUpgradeMsg);
	}

	private void EventUnitOnekeyConfirmButtonCb(ConfigDataInnerPowerUnitInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, _1);
		int _2 = 0;
		int _3 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		InnerUpgradeUnitInfoOneKeyUIController.GetNeedItemInfos(m_charId, _1, list, out _2);
		bool flag = _1 != null && projectUPlayerContext.GamePlayer._0024vmD(m_charId, _1.ID, innerPowerBranch, out _3);
		Debug.Log("InnerUpgrade EventUnitOnekeyConfirmButtonCb errCode=" + _3 + " canLearn=" + flag + " ID=" + _1.ID + " branch=" + innerPowerBranch.ToString() + " charId=" + m_charId);
		EventClickConfirmButtonCb(_1, flag, _3, list, _2, SendInnerUpgradeAllMsg);
	}

	private void EventUnitAwakenConfirmButtonCb(ConfigDataInnerPowerUnitInfo _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = staticActor._0024Hmd();
		int _2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024FnD(m_charId, out _2);
		Debug.Log("InnerUpgrade EventUnitAwakenConfirmButtonCb errCode=" + _2 + " canRefine=" + flag + " charId=" + m_charId);
		switch (_2)
		{
		case 11100:
			Pause();
			InnerUpgradeForceUITask.StartTask(m_charId, _1: false, m_currIntent);
			return;
		case 3002:
		{
			foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
			{
				if (!projectUPlayerContext.GamePlayer._0024thD(material))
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
			if (SpecificMaterialUtility.NeedExclusiveInnerForceMaterial(m_charId) && SpecificMaterialUtility.HaveExclusiveInnerForceMaterial(m_charId, out var _3, out var _4) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveInnerForceMaterialUse))
			{
				string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(_4);
				MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), _3, exclusiveMaterialNames), SendRefineNetTask, null, (bool flag2) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveInnerForceMaterialUse, !flag2);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				SendRefineNetTask();
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void SendRefineNetTask()
	{
		CharacterInnerForceRefinedStartNetTask characterInnerForceRefinedStartNetTask = new CharacterInnerForceRefinedStartNetTask(m_charId);
		characterInnerForceRefinedStartNetTask.EventOnStop += (Task task) =>
		{
			CharacterInnerForceRefinedStartNetTask characterInnerForceRefinedStartNetTask2 = task as CharacterInnerForceRefinedStartNetTask;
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

	private void EventUnitAwakenConfirmSkillButtonCb(int _1, int _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_charId, _1);
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || configDataInnerForceArcaneSkillInfo == null)
		{
			return;
		}
		int _2 = 0;
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		bool flag = projectUPlayerContext.GamePlayer._0024inD(m_charId, _1, out _2);
		Debug.Log("InnerUpgrade EventUnitAwakenConfirmSkillButtonCb errCode=" + _2 + " canLearn=" + flag + " skillId=" + _1 + " charId=" + m_charId);
		if (flag)
		{
			if (SpecificMaterialUtility.NeedExclusiveArcaneSkillMaterial(m_charId, _1) && SpecificMaterialUtility.HaveExclusiveArcaneSkillMaterial(m_charId, out var _3, out var _4) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveArcaneSkillMaterialUse))
			{
				string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(_4);
				MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), _3, exclusiveMaterialNames), () =>
				{
					SendLearnNetTask(_1, _1);
				}, null, (bool flag2) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveArcaneSkillMaterialUse, !flag2);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				SendLearnNetTask(_1, _1);
			}
			return;
		}
		if (_2 == 3002)
		{
			foreach (ItemInfo item in repeatedField)
			{
				if (!projectUPlayerContext.GamePlayer._0024thD(item))
				{
					EventClickNeedMaterialCb(item);
					break;
				}
			}
			return;
		}
		CommonUtility.ShowErrorCodeStringInfo(_2);
	}

	private void SendLearnNetTask(int _1, int _1)
	{
		CharacterLearnInnerForceArcaneSkillNetTask characterLearnInnerForceArcaneSkillNetTask = new CharacterLearnInnerForceArcaneSkillNetTask(m_charId, _1);
		characterLearnInnerForceArcaneSkillNetTask.EventOnStop += (Task task) =>
		{
			CharacterLearnInnerForceArcaneSkillNetTask characterLearnInnerForceArcaneSkillNetTask2 = task as CharacterLearnInnerForceArcaneSkillNetTask;
			if (characterLearnInnerForceArcaneSkillNetTask2.Result == 0)
			{
				AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
				obj.SetParam("InnerInfo", configDataInnerPowerInfo.AwakenUnit);
				obj.SetParam(AwakenSkillInfo, _1);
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

	private void EventClickConfirmButtonCb(ConfigDataInnerPowerUnitInfo _1, bool _1, int _1, IEnumerable<ItemInfo> _1, int _1, Action<ConfigDataInnerPowerUnitInfo> _1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (uIIntentCustom == null || _1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (_1)
		{
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ConsumeCommonInner) && staticActor._0024YLd() < _1)
			{
				string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerUseCommonInnerPoint);
				List<ItemInfo> list = new List<ItemInfo>(_1);
				ConfigDataItemInfo innerPowerMaterialItemConfig = SpecificMaterialUtility.InnerPowerMaterialItemConfig;
				if (innerPowerMaterialItemConfig != null)
				{
					list.Add(new ItemInfo
					{
						ItemId = innerPowerMaterialItemConfig.ID,
						ItemType = ItemType.ItemType_Item,
						Count = _1 - staticActor._0024YLd()
					});
				}
				if (SpecificMaterialUtility.NeedExclusiveInnerPowerMaterial(list) && SpecificMaterialUtility.HaveExclusiveInnerPowerMaterial(m_charId, out var _2, out var _3))
				{
					string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(_3);
					text = text + "\n" + string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), _2, exclusiveMaterialNames);
				}
				MessageBox.Show(text, () =>
				{
					_1(_1);
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ConsumeCommonInner, !flag);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				_1(_1);
			}
		}
		else if (!_1 && (_1 == 3002 || _1 == 3224))
		{
			foreach (ItemInfo item in _1)
			{
				if (!projectUPlayerContext.GamePlayer._0024thD(item))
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
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(_1));
		}
	}

	private void SendInnerUpgradeMsg(ConfigDataInnerPowerUnitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		CharacterLearnInnerPowerNetTask characterLearnInnerPowerNetTask = new CharacterLearnInnerPowerNetTask(m_charId, CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, _1));
		characterLearnInnerPowerNetTask.EventOnStop += (Task task) =>
		{
			CharacterLearnInnerPowerNetTask characterLearnInnerPowerNetTask2 = task as CharacterLearnInnerPowerNetTask;
			if (characterLearnInnerPowerNetTask2.Result == 0)
			{
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				obj.SetParam("InnerInfo", _1);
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

	private void SendInnerUpgradeAllMsg(ConfigDataInnerPowerUnitInfo _1)
	{
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, _1);
		ConfigDataInnerPowerUnitInfo firstUnactiveUnit = CharacterInnerUIUtil.GetFirstUnactivedUnit(m_charId, innerPowerBranch);
		if (_1 == null || firstUnactiveUnit == null)
		{
			return;
		}
		CharacterOneClickLearnInnerPowerNetTask characterOneClickLearnInnerPowerNetTask = new CharacterOneClickLearnInnerPowerNetTask(m_charId, innerPowerBranch, _1.ID);
		characterOneClickLearnInnerPowerNetTask.EventOnStop += (Task task) =>
		{
			CharacterOneClickLearnInnerPowerNetTask characterOneClickLearnInnerPowerNetTask2 = task as CharacterOneClickLearnInnerPowerNetTask;
			if (characterOneClickLearnInnerPowerNetTask2.Result == 0)
			{
				UIIntentCustom obj = m_currIntent as UIIntentCustom;
				obj.SetParam("InnerInfo", _1);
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

	private void EventClickNeedMaterialCb(ItemInfo _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		if (configDataItemInfo != null)
		{
			SpecificMaterialType _2 = SpecificMaterialType.UnKnow;
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_InnerPowerPoint || SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(_1.ItemId, out _2))
			{
				SpecificMaterialListUITask.StartUITask(m_charId, _2, CurrentIntent);
			}
			else
			{
				ItemGetApproachUITask.StartUITask(_1.ItemType, _1.ItemId, m_currIntent, _1.Count);
			}
		}
	}

	private void EventClickItemCb(ENInnerPipeLineMaskType _1, object _1)
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		ResetCustomIntent();
		if (uIIntentCustom != null)
		{
			uIIntentCustom.SetParam(CharacterBranchMove, InnerMoveType.Move);
			switch (_1)
			{
			case ENInnerPipeLineMaskType.ClickInnerUnit:
				uIIntentCustom.SetParam("InnerInfo", _1);
				uIIntentCustom.SetParam("CharacterBranch", CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, _1 as ConfigDataInnerPowerUnitInfo));
				break;
			case ENInnerPipeLineMaskType.ClickDSkill:
				uIIntentCustom.SetParam(DSkillInfo, _1);
				break;
			case ENInnerPipeLineMaskType.ClickAwakenSkill:
				uIIntentCustom.SetParam(AwakenSkillInfo, _1);
				break;
			case ENInnerPipeLineMaskType.ClickReinforce:
				uIIntentCustom.SetParam("ReinforceInfo", _1);
				break;
			}
		}
		m_currPipeLineCtx.SetUpdateMask((int)_1);
		StartUpdatePipeLine();
	}
}
