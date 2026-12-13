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

public sealed class CharacterEquipForgeUITask(string _1) : UITask(typeof(CharacterEquipForgeUITask).Name)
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

	public static CharacterEquipForgeUITask StartTask(int _1, CharacterEquipInfo _1, UIIntent _1, ForgePanelMode _1 = ForgePanelMode.Upgrade, bool _1 = true, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterEquipForgeUITask).Name);
		uIIntentReturnable.SetParam("CharacterEquipInfo", _1);
		uIIntentReturnable.SetParam("CharacterId", _1);
		uIIntentReturnable.SetParam("PanelMode", _1);
		uIIntentReturnable.SetParam("CharLst", _1);
		uIIntentReturnable.SetParam("CharDataType", _1);
		uIIntentReturnable.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is CharacterEquipForgeUITask result))
		{
			Debug.LogError("start CharacterEquipForgeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom);
		RegisterEvent();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1 as UIIntentCustom, _1: true);
		RegisterEvent();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnNewIntent(_1, _1);
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024nNb<CharacterEquipType>(EventID.CharcaterOneClickEquip, OnEquipOnClick);
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
		Singleton<EventManager>.Instance._0024PNb<CharacterEquipType>(EventID.CharcaterOneClickEquip, OnEquipOnClick);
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

	private void OnEquipOnClick(CharacterEquipType _1)
	{
		m_equipInfo = m_staticActor._0024bhd(_1);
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
		Singleton<EventManager>.Instance._0024MNb(EventID.JewelryPlanAppliedToChar, OnEnchantmentOnCharChanged);
	}

	private void OnJewelryPlanClick(UIControllerBase _1)
	{
		EnchantmentSetUITask.StartUITask((_1 as CharacterEquipForgeUIController).m_staticActor._0024QeC());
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
		Singleton<EventManager>.Instance._0024pNb(EventID.JewelryPlanAppliedToChar, OnEnchantmentOnCharChanged);
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_chrID);
		m_equipInfo = m_staticActor._0024bhd(m_equipInfo.EquipType);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			mChrList = null;
			m_curChrIdx = -1;
			if (CharacterListUITask.s_Instance != null && m_enableCharLst)
			{
				mChrList = CharacterListUITask.s_Instance.CurShowList;
				m_curChrIdx = mChrList.FindIndex((CharacterShowInfo characterShowInfo) => characterShowInfo.m_confInfo.ID == m_chrID);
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

	public void SwitchToChar(bool _1)
	{
		if (m_curChrIdx < 0 || mChrList == null || mChrList.Count == 0)
		{
			return;
		}
		if (_1)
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
			m_equipInfo = m_staticActor._0024bhd(m_mainCtrl.m_equipInfo.EquipType);
		}
		else
		{
			m_equipInfo = m_staticActor._0024bhd(CharacterEquipType.CharacterEquipType_Cuirass);
		}
		if (m_staticActor == null)
		{
			Debug.LogError("Wrong equipInfo: " + m_chrID);
		}
		else
		{
			m_mainCtrl.ShowView(m_staticActor, m_equipInfo, m_panelMode, _1: true);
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

	private void CharacterEquipForgeUIController_OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_EquipEnhance);
	}

	private void OnWeaponOneClickCb(UIControllerBase _1)
	{
		OneGradePanelUITask.StartUITask(OneGradePanelUITask.CharOneGradePanelType.Equip, m_staticActor._0024QeC(), m_equipInfo.EquipType);
	}

	private void CharacterEquipForgeUIController_OnRecommendClick(int _1)
	{
		EnchantmentSuitableCharactersUITask.StartTask(null, _1);
	}

	private void CharacterEquipForgeUIController_OnSuitClick(int _1)
	{
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1);
		StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_staticActor._0024QeC()) as StaticActor;
		if (staticActor != null)
		{
			InstanceBagItem instanceBagItem = staticActor._0024chd(configDataEnchantmentScrollInfo.Equip);
			if (instanceBagItem != null && instanceBagItem.m_itemId == _1)
			{
				EnchantmentTipUITask.StartUITask(instanceBagItem, staticActor);
				return;
			}
		}
		foreach (ConfigDataJewelrySuitInfo value in ConfigDataLoader.Instance.GetAllConfigDataJewelrySuitInfo().Values)
		{
			if (!value.Jewelries.Contains(_1))
			{
				continue;
			}
			List<int> list = new List<int>();
			list.Add(_1);
			foreach (CharacterEquipInfo item in staticActor._0024Bhd())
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

	private void CharacterEquipForgeUIController_OnPanelModeChg(ForgePanelMode _1)
	{
		m_panelMode = _1;
	}

	private void CharacterEquipForgeUIController_EventOnEquiptChg(CharacterEquipInfo _1)
	{
		m_equipInfo = _1;
	}

	private void CharacterEquipForgeUIController_OnGetPathCb(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void CharacterEquipForgeUIController_OnUpgrade(int _1, CharacterEquipType _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance))
		{
			return;
		}
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024GHD(_1, _1, out _2))
		{
			switch (_2)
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
					if (m_playerContext.GamePlayer._0024MOd(confEquipEnhanceInfo.NeedItems.get_Item(i).ItemId, confEquipEnhanceInfo.NeedItems.get_Item(i).ItemType) < count)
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
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else
		{
			if (!(m_currIntent is UIIntentCustom))
			{
				return;
			}
			CharacterEquipEnhanceNetTask characterEquipEnhanceNetTask = new CharacterEquipEnhanceNetTask(_1, _1);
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

	private void CharacterEquipForgeUIController_OnEnchante(int _1, CharacterEquipType _1, long _1, bool _1)
	{
		int scrollInlaidCharId = CustomizedCharacterUIUtility.GetScrollInlaidCharId(m_charDataType, _1);
		if (scrollInlaidCharId > 0 && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ScrollInLayWarning))
		{
			IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, scrollInlaidCharId);
			string arg = ((staticActor != null) ? ConfigDataUtils._0024kGb(staticActor._0024mGd().NameStrKey) : "");
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ScrollInLayed);
			InstanceBagItem instanceBagItem = m_playerContext.GamePlayer._0024lcD<InstanceBagItem>(_1);
			if (instanceBagItem == null)
			{
				DebugUtility._0024Pdb("cant find scroll item, Scroll instanceId" + _1);
				return;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(instanceBagItem.m_itemId);
			string arg2 = "";
			if (configDataItemInfo != null)
			{
				arg2 = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
			}
			format = string.Format(format, arg2, arg);
			MessageBox.Show(format, () =>
			{
				StartEquipEnchanteNetTask(_1, _1, _1, _1);
			}, () =>
			{
			}, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ScrollInLayWarning, !flag);
			});
		}
		else
		{
			StartEquipEnchanteNetTask(_1, _1, _1, _1);
		}
	}

	private void EnchanteResultUIController_OnClose()
	{
		if (m_enchanteResultUILayer != null && m_enchanteResultUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_enchanteResultUILayer);
		}
	}

	private void EnchanteResultUIController_OnAgain(int _1, CharacterEquipType _1, int _1)
	{
	}

	private void EnchanteResultUIController_OnSave()
	{
		StartEnchantmentResultNetTask(_1: true);
	}

	private void StartEquipEnchanteNetTask(int _1, CharacterEquipType _1, long _1, bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhantment))
		{
			return;
		}
		int _2 = 0;
		if (!CustomizedCharacterUIUtility.CanCharacterEquipEnchantment(m_charDataType, _1, _1, _1: true, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		switch (m_charDataType)
		{
		case CharacterDetailDataType.Pvp:
			StartEquipEnchanteNetTask_Pvp(_1, _1, _1);
			break;
		case CharacterDetailDataType.SBSect:
			StartEquipEnchanteNetTask_SBSect(_1, _1, _1);
			break;
		case CharacterDetailDataType.EquipSeparator:
			EquipSeparatorWrapper.SendEquipEnchanteMsg(_1, _1, (bool flag) =>
			{
				if (flag)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
					StartUpdatePipeLine();
				}
			});
			break;
		default:
			StartEquipEnchanteNetTask_Normal(_1, _1, _1);
			break;
		}
	}

	private void StartEquipEnchanteNetTask_Normal(int _1, long _1, bool _1)
	{
		CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask = new CharacterEquipEnchanteNetTask(_1, _1, _1);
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

	private void StartEquipEnchanteNetTask_Pvp(int _1, long _1, bool _1)
	{
		new CustomizedCharEquipScrollReqNetTask(_1, _1).Send((CustomizedCharEquipScrollReqNetTask customizedCharEquipScrollReqNetTask) =>
		{
			if (customizedCharEquipScrollReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
				StartUpdatePipeLine();
			}
		});
	}

	private void StartEquipEnchanteNetTask_SBSect(int _1, long _1, bool _1)
	{
		new SBSectCharEquipScrollReqNetTask(_1, _1).Send((SBSectCharEquipScrollReqNetTask sBSectCharEquipScrollReqNetTask) =>
		{
			if (sBSectCharEquipScrollReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.EnchanteScroll);
				StartUpdatePipeLine();
			}
		});
	}

	private void StartEnchantmentResultNetTask(bool _1)
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		ConfirmEnchantmentResultNetTask confirmEnchantmentResultNetTask = new ConfirmEnchantmentResultNetTask(_1);
		confirmEnchantmentResultNetTask.EventOnStop += (Task task) =>
		{
			if (task is ConfirmEnchantmentResultNetTask { IsNetworkError: false } confirmEnchantmentResultNetTask2)
			{
				if (confirmEnchantmentResultNetTask2.Result == 0)
				{
					_1 = confirmEnchantmentResultNetTask2.Apply;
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

	private void OnShowEnchanteResultUIController(List<CommonPropertyInfo> _1, int _1)
	{
		if (m_currIntent is UIIntentCustom)
		{
			if (m_enchanteResultUILayer != null && m_enchanteResultUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_enchanteResultUILayer);
			}
			m_enchanteResultCtrl.ShowView(m_equipInfo, _1, _1);
		}
	}

	private void OnEnchantmentOnCharChanged()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void InitDataFromIntent(UIIntentCustom _1, bool _1 = false)
	{
		if (_1 != null)
		{
			if (!_1)
			{
				m_equipInfo = null;
				m_staticActor = null;
			}
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (_1.TryGetParam("equipType", out var _2))
			{
				equipSeparatorType = (EquipSeparatorType)_2;
			}
			if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType);
			}
			if (m_equipInfo == null && _1.TryGetParam("CharacterEquipInfo", out _2))
			{
				m_equipInfo = _2 as CharacterEquipInfo;
			}
			if (_1.TryGetParam("CharDataType", out _2))
			{
				m_charDataType = (CharacterDetailDataType)_2;
			}
			if (_1.TryGetParam("CharacterId", out _2))
			{
				m_chrID = (int)_2;
				m_staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, m_chrID);
			}
			if (_1.TryGetParam("PanelMode", out _2))
			{
				m_panelMode = (ForgePanelMode)_2;
			}
			if (_1.TryGetParam("CharLst", out _2))
			{
				m_enableCharLst = (bool)_2;
			}
			Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		}
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (_1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
