using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipForgeUITask(string p1) : UITask(typeof(CharacterEquipForgeUITask).Name)
{
	public enum ForgePanelMode
	{
		Upgrade,
		Enchante
	}

	private enum PipeLineStateMaskType
	{
		Upgrade,
		EnchanteScroll,
		SaveEnchantment
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CharacterEquipForgeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/EquipForgeUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "EquipEnchanteResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/EnchantmentResultUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterEquipForgeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterEquipForgeUIController"),
			m_ctrlName = "CharacterEquipForgeUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "EquipEnchanteResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EquipEnchanteResultUIController"),
			m_ctrlName = "EquipEnchanteResultUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterEquipForgeUILayer",
			m_attachPath = "./Margin/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	public CharacterEquipForgeUIController m_mainCtrl;

	public EquipEnchanteResultUIController m_enchanteResultCtrl;

	public UISceneLayer m_enchanteResultUILayer;

	public PlayerCurrencyUIController m_playerResourceCtrl;

	public IStaticActor m_staticActor;

	public int m_chrID;

	public CharacterEquipInfo m_equipInfo;

	public ForgePanelMode m_panelMode;

	public bool m_enableCharLst;

	public CharacterDetailDataType m_charDataType;

	public List<CharacterShowInfo> mChrList;

	public int m_curChrIdx;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterEquipForgeUITask StartTask(int p1, CharacterEquipInfo p2, UIIntent p3, ForgePanelMode p4 = ForgePanelMode.Upgrade, bool p5 = true, CharacterDetailDataType p6 = CharacterDetailDataType.Normal, EquipSeparatorType p7 = EquipSeparatorType.EquipSeparatorType_Unknow, Action<bool> p8 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(CharacterEquipForgeUITask).Name);
		uIIntentReturnable.SetParam("CharacterEquipInfo", p2);
		uIIntentReturnable.SetParam("CharacterId", p1);
		uIIntentReturnable.SetParam("PanelMode", p4);
		uIIntentReturnable.SetParam("CharLst", p5);
		uIIntentReturnable.SetParam("CharDataType", p6);
		uIIntentReturnable.SetParam("equipType", p7);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p8) is CharacterEquipForgeUITask result))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1 as UIIntentCustom);
		RegisterEvent();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1 as UIIntentCustom, p2: true);
		RegisterEvent();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnNewIntent(p1, p2);
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024Wob<CharacterEquipType>(EventID.CharcaterOneClickEquip, OnEquipOnClick);
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024zob<CharacterEquipType>(EventID.CharcaterOneClickEquip, OnEquipOnClick);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnEquipOnClick(CharacterEquipType p1)
	{
		m_equipInfo = m_staticActor._0024FMd(p1);
		EnablePipelineStateMask(PipeLineStateMaskType.Upgrade);
		StartUpdatePipeLine();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { ConstDefine.m_equiptItemResPath };
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterEquipForgeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += CharacterEquipForgeUIController_OnCloseCb;
			m_mainCtrl.EventOnUpgrade += CharacterEquipForgeUIController_OnUpgrade;
			m_mainCtrl.EventOnPanelModeChg += CharacterEquipForgeUIController_OnPanelModeChg;
			m_mainCtrl.EventOnEquiptChg += CharacterEquipForgeUIController_EventOnEquiptChg;
			m_mainCtrl.EventOnEnchante += CharacterEquipForgeUIController_OnEnchante;
			m_mainCtrl.EventOnGetPath += CharacterEquipForgeUIController_OnGetPathCb;
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", CharacterEquipForgeUIController_OnExplainCb);
			m_mainCtrl.EventOnSwitchChar = SwitchToChar;
			CharacterEquipForgeUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventRecommendBtClick = (Action<int>)Delegate.Combine(mainCtrl.EventRecommendBtClick, new Action<int>(CharacterEquipForgeUIController_OnRecommendClick));
			CharacterEquipForgeUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventSuitBtClick = (Action<int>)Delegate.Combine(mainCtrl2.EventSuitBtClick, new Action<int>(CharacterEquipForgeUIController_OnSuitClick));
			m_mainCtrl.SetButtonClickListener("m_oneClickUpGradeButton", OnWeaponOneClickCb);
			m_mainCtrl.SetButtonClickListener("m_enchantmentSetButton", OnJewelryPlanClick);
		}
		m_enchanteResultCtrl = m_uiCtrlArray[1] as EquipEnchanteResultUIController;
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			m_enchanteResultUILayer = m_layerArray[1] as UISceneLayer;
		}
		if (m_enchanteResultCtrl != null)
		{
			m_enchanteResultCtrl.EventOnClose += EnchanteResultUIController_OnClose;
			m_enchanteResultCtrl.EventOnAgain += EnchanteResultUIController_OnAgain;
			m_enchanteResultCtrl.EventOnSave += EnchanteResultUIController_OnSave;
		}
		m_playerResourceCtrl = m_uiCtrlArray[2] as PlayerCurrencyUIController;
		if (m_playerResourceCtrl != null)
		{
			m_playerResourceCtrl.InitCurrencyInfo(new ShowCurrencyType[1]);
			m_playerResourceCtrl.m_belongTask = this;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.JewelryPlanAppliedToChar, OnEnchantmentOnCharChanged);
	}

	private void OnJewelryPlanClick(UIControllerBase p1)
	{
		EnchantmentSetUITask.StartUITask((p1 as CharacterEquipForgeUIController).m_staticActor._0024IJC());
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= CharacterEquipForgeUIController_OnCloseCb;
			m_mainCtrl.EventOnUpgrade -= CharacterEquipForgeUIController_OnUpgrade;
			m_mainCtrl.EventOnPanelModeChg -= CharacterEquipForgeUIController_OnPanelModeChg;
			m_mainCtrl.EventOnEquiptChg -= CharacterEquipForgeUIController_EventOnEquiptChg;
			m_mainCtrl.EventOnEnchante -= CharacterEquipForgeUIController_OnEnchante;
			m_mainCtrl.EventOnGetPath -= CharacterEquipForgeUIController_OnGetPathCb;
			CharacterEquipForgeUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventSuitBtClick = (Action<int>)Delegate.Remove(mainCtrl.EventSuitBtClick, new Action<int>(CharacterEquipForgeUIController_OnSuitClick));
			CharacterEquipForgeUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventRecommendBtClick = (Action<int>)Delegate.Remove(mainCtrl2.EventRecommendBtClick, new Action<int>(CharacterEquipForgeUIController_OnRecommendClick));
		}
		if ((bool)m_enchanteResultCtrl)
		{
			m_enchanteResultCtrl.EventOnClose -= EnchanteResultUIController_OnClose;
			m_enchanteResultCtrl.EventOnAgain -= EnchanteResultUIController_OnAgain;
			m_enchanteResultCtrl.EventOnSave -= EnchanteResultUIController_OnSave;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.JewelryPlanAppliedToChar, OnEnchantmentOnCharChanged);
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_chrID);
		m_equipInfo = m_staticActor._0024FMd(m_equipInfo.EquipType);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			mChrList = null;
			m_curChrIdx = -1;
			if (CharacterListUITask.s_Instance != null && m_enableCharLst)
			{
				mChrList = CharacterListUITask.s_Instance.CurShowList;
				m_curChrIdx = mChrList.FindIndex((CharacterShowInfo p1) => p1.m_confInfo.ID == m_chrID);
			}
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
			m_mainCtrl.InitUI(m_enableCharLst, m_charDataType);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.EnchanteScroll))
		{
			m_mainCtrl.ShowViewAftEnchant(m_staticActor, m_panelMode);
			EnchanteResultUIController_OnClose();
			m_mainCtrl.ShowEnhanteSuccess();
		}
		else
		{
			m_mainCtrl.ShowView(m_staticActor, m_equipInfo, m_panelMode);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Upgrade))
		{
			m_mainCtrl.ShowUpgradeSuccess();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SaveEnchantment))
		{
			EnchanteResultUIController_OnClose();
			m_mainCtrl.ShowEnhanteSuccess();
		}
	}

	public void SwitchToChar(bool p1)
	{
		if (m_curChrIdx < 0 || mChrList == null || mChrList.Count == 0)
		{
			return;
		}
		if (p1)
		{
			m_curChrIdx--;
		}
		else
		{
			m_curChrIdx++;
		}
		if (m_curChrIdx < 0)
		{
			m_curChrIdx = mChrList.Count - 1;
		}
		else
		{
			m_curChrIdx %= mChrList.Count;
		}
		m_chrID = mChrList.get_Item(m_curChrIdx).m_confInfo.ID;
		m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_chrID);
		if (m_staticActor == null)
		{
			Debug.LogError("Wrong characterInfo: " + m_chrID);
			return;
		}
		if (m_mainCtrl.m_equipInfo != null)
		{
			m_equipInfo = m_staticActor._0024FMd(m_mainCtrl.m_equipInfo.EquipType);
		}
		else
		{
			m_equipInfo = m_staticActor._0024FMd(CharacterEquipType.CharacterEquipType_Cuirass);
		}
		if (m_staticActor == null)
		{
			Debug.LogError("Wrong equipInfo: " + m_chrID);
		}
		else
		{
			m_mainCtrl.ShowView(m_staticActor, m_equipInfo, m_panelMode, p4: true);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void CharacterEquipForgeUIController_OnCloseCb()
	{
		if (CharacterListUITask.s_Instance != null)
		{
			CharacterListUITask.s_Instance.SaveHeroIntent(m_chrID);
		}
		m_mainCtrl.m_refineToggle.isOn = true;
		m_mainCtrl.m_enchanteUToggle.isOn = false;
		Pause();
		ReturnPrevUITask();
		m_staticActor = null;
		m_equipInfo = null;
		m_panelMode = ForgePanelMode.Upgrade;
	}

	private void CharacterEquipForgeUIController_OnExplainCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_EquipEnhance);
	}

	private void OnWeaponOneClickCb(UIControllerBase p1)
	{
		OneGradePanelUITask.StartUITask(OneGradePanelUITask.CharOneGradePanelType.Equip, m_staticActor._0024IJC(), m_equipInfo.EquipType);
	}

	private void CharacterEquipForgeUIController_OnRecommendClick(int p1)
	{
		EnchantmentSuitableCharactersUITask.StartTask(null, p1);
	}

	private void CharacterEquipForgeUIController_OnSuitClick(int p1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1);
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(m_staticActor._0024IJC()) as StaticActor;
		if (staticActor != null)
		{
			InstanceBagItem instanceBagItem = staticActor._0024GMd(configDataEnchantmentScrollInfo.Equip);
			if (instanceBagItem != null && instanceBagItem.m_itemId == p1)
			{
				EnchantmentTipUITask.StartUITask(instanceBagItem, staticActor);
				return;
			}
		}
		foreach (ConfigDataJewelrySuitInfo value in ConfigDataLoader.Instance.GetAllConfigDataJewelrySuitInfo().Values)
		{
			if (!value.Jewelries.Contains(p1))
			{
				continue;
			}
			List<int> list = new List<int>();
			list.Add(p1);
			foreach (CharacterEquipInfo item in staticActor._0024gMd())
			{
				if (item != null && item.EquipType != configDataEnchantmentScrollInfo.Equip)
				{
					list.Add(item.ScrollId);
				}
			}
			EnchantmentTipUITask.StartUITask(value.ID, list);
			break;
		}
	}

	private void CharacterEquipForgeUIController_OnPanelModeChg(ForgePanelMode p1)
	{
		m_panelMode = p1;
	}

	private void CharacterEquipForgeUIController_EventOnEquiptChg(CharacterEquipInfo p1)
	{
		m_equipInfo = p1;
	}

	private void CharacterEquipForgeUIController_OnGetPathCb(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}

	private void CharacterEquipForgeUIController_OnUpgrade(int p1, CharacterEquipType p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance))
		{
			return;
		}
		int p3 = 0;
		if (!m_playerContext.GamePlayer._0024YND(p1, p2, out p3))
		{
			switch (p3)
			{
			case 3501:
			{
				ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_equipInfo);
				if (confEquipEnhanceInfo == null)
				{
					break;
				}
				for (int i = 0; i < confEquipEnhanceInfo.NeedItems.Count; i++)
				{
					int count = confEquipEnhanceInfo.NeedItems.get_Item(i).Count;
					if (m_playerContext.GamePlayer._0024Sud(confEquipEnhanceInfo.NeedItems.get_Item(i).ItemId, confEquipEnhanceInfo.NeedItems.get_Item(i).ItemType) < count)
					{
						ItemGetApproachUITask.StartUITask(ItemType.ItemType_Material, confEquipEnhanceInfo.NeedItems.get_Item(i).ItemId, m_currIntent, count);
						break;
					}
				}
				break;
			}
			case 2007:
				ItemGetApproachUITask.StartUITask(ItemType.ItemType_Currency, 1, m_currIntent);
				break;
			}
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		else
		{
			if (!(m_currIntent is UIIntentCustom))
			{
				return;
			}
			CharacterEquipEnhanceNetTask characterEquipEnhanceNetTask = new CharacterEquipEnhanceNetTask(p1, p2);
			characterEquipEnhanceNetTask.EventOnStop += (Task task) =>
			{
				if (task is CharacterEquipEnhanceNetTask { IsNetworkError: false } characterEquipEnhanceNetTask2)
				{
					if (characterEquipEnhanceNetTask2.Result == 0)
					{
						EnablePipelineStateMask(PipeLineStateMaskType.Upgrade);
						StartUpdatePipeLine();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(characterEquipEnhanceNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("CharacterEquipEnhanceNetTask is null or error !");
				}
			};
			characterEquipEnhanceNetTask.Start();
		}
	}

	private void CharacterEquipForgeUIController_OnEnchante(int p1, CharacterEquipType p2, long p3, bool p4)
	{
		int scrollInlaidCharId = CustomizedCharacterUIUtility.GetScrollInlaidCharId(m_charDataType, p3);
		if (scrollInlaidCharId > 0 && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ScrollInLayWarning))
		{
			IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, scrollInlaidCharId);
			string arg = ((staticActor != null) ? ConfigDataUtils._0024Shb(staticActor._0024Qmd().NameStrKey) : "");
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ScrollInLayed);
			InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024LiD<InstanceBagItem>(p3);
			if (instanceBagItem == null)
			{
				DebugUtility._0024WDb("cant find scroll item, Scroll instanceId" + p3);
				return;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(instanceBagItem.m_itemId);
			string arg2 = "";
			if (configDataItemInfo != null)
			{
				arg2 = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			}
			format = string.Format(format, arg2, arg);
			MessageBox.Show(format, () =>
			{
				StartEquipEnchanteNetTask(p1, p2, p3, p4);
			}, () =>
			{
			}, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ScrollInLayWarning, !flag);
			});
		}
		else
		{
			StartEquipEnchanteNetTask(p1, p2, p3, p4);
		}
	}

	private void EnchanteResultUIController_OnClose()
	{
		if (m_enchanteResultUILayer != null && m_enchanteResultUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_enchanteResultUILayer);
		}
	}

	private void EnchanteResultUIController_OnAgain(int p1, CharacterEquipType p2, int p3)
	{
	}

	private void EnchanteResultUIController_OnSave()
	{
		StartEnchantmentResultNetTask(p1: true);
	}

	private void StartEquipEnchanteNetTask(int p1, CharacterEquipType p2, long p3, bool p4)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment))
		{
			return;
		}
		int p5 = 0;
		if (!CustomizedCharacterUIUtility.CanCharacterEquipEnchantment(m_charDataType, p1, p3, p4: true, out p5))
		{
			CommonUtility.ShowErrorCodeStringInfo(p5);
			return;
		}
		switch (m_charDataType)
		{
		case CharacterDetailDataType.Pvp:
			StartEquipEnchanteNetTask_Pvp(p1, p3, p4);
			break;
		case CharacterDetailDataType.SBSect:
			StartEquipEnchanteNetTask_SBSect(p1, p3, p4);
			break;
		case CharacterDetailDataType.EquipSeparator:
			EquipSeparatorWrapper.SendEquipEnchanteMsg(p1, p3, (bool flag) =>
			{
				if (flag)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
					StartUpdatePipeLine();
				}
			});
			break;
		default:
			StartEquipEnchanteNetTask_Normal(p1, p3, p4);
			break;
		}
	}

	private void StartEquipEnchanteNetTask_Normal(int p1, long p2, bool p3)
	{
		CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask = new CharacterEquipEnchanteNetTask(p1, p2, p3);
		characterEquipEnchanteNetTask.EventOnStop += (Task task) =>
		{
			if (task is CharacterEquipEnchanteNetTask { IsNetworkError: false } characterEquipEnchanteNetTask2)
			{
				if (characterEquipEnchanteNetTask2.Result == 0)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(characterEquipEnchanteNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		characterEquipEnchanteNetTask.Start();
	}

	private void StartEquipEnchanteNetTask_Pvp(int p1, long p2, bool p3)
	{
		new CustomizedCharEquipScrollReqNetTask(p1, p2).Send((CustomizedCharEquipScrollReqNetTask customizedCharEquipScrollReqNetTask) =>
		{
			if (customizedCharEquipScrollReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
				StartUpdatePipeLine();
			}
		});
	}

	private void StartEquipEnchanteNetTask_SBSect(int p1, long p2, bool p3)
	{
		new SBSectCharEquipScrollReqNetTask(p1, p2).Send((SBSectCharEquipScrollReqNetTask sBSectCharEquipScrollReqNetTask) =>
		{
			if (sBSectCharEquipScrollReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
				StartUpdatePipeLine();
			}
		});
	}

	private void StartEnchantmentResultNetTask(bool p1)
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		ConfirmEnchantmentResultNetTask confirmEnchantmentResultNetTask = new ConfirmEnchantmentResultNetTask(p1);
		confirmEnchantmentResultNetTask.EventOnStop += (Task task) =>
		{
			if (task is ConfirmEnchantmentResultNetTask { IsNetworkError: false } confirmEnchantmentResultNetTask2)
			{
				if (confirmEnchantmentResultNetTask2.Result == 0)
				{
					p1 = confirmEnchantmentResultNetTask2.Apply;
					EnablePipelineStateMask(PipeLineStateMaskType.SaveEnchantment);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(confirmEnchantmentResultNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("StartEnchantmentResultNetTask is null or error !");
			}
		};
		confirmEnchantmentResultNetTask.Start();
	}

	private void OnShowEnchanteResultUIController(List<CommonPropertyInfo> p1, int p2)
	{
		if (m_currIntent is UIIntentCustom)
		{
			if (m_enchanteResultUILayer != null && m_enchanteResultUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_enchanteResultUILayer);
			}
			m_enchanteResultCtrl.ShowView(m_equipInfo, p1, p2);
		}
	}

	private void OnEnchantmentOnCharChanged()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void InitDataFromIntent(UIIntentCustom p1, bool p2 = false)
	{
		if (p1 != null)
		{
			if (!p2)
			{
				m_equipInfo = null;
				m_staticActor = null;
			}
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (p1.TryGetParam("equipType", out var p3))
			{
				equipSeparatorType = (EquipSeparatorType)p3;
			}
			if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType);
			}
			if (m_equipInfo == null && p1.TryGetParam("CharacterEquipInfo", out p3))
			{
				m_equipInfo = p3 as CharacterEquipInfo;
			}
			if (p1.TryGetParam("CharDataType", out p3))
			{
				m_charDataType = (CharacterDetailDataType)p3;
			}
			if (p1.TryGetParam("CharacterId", out p3))
			{
				m_chrID = (int)p3;
				m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_chrID);
			}
			if (p1.TryGetParam("PanelMode", out p3))
			{
				m_panelMode = (ForgePanelMode)p3;
			}
			if (p1.TryGetParam("CharLst", out p3))
			{
				m_enableCharLst = (bool)p3;
			}
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		}
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
