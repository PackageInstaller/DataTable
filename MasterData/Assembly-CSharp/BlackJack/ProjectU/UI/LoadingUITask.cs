using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LoadingUITask(string _1) : UITask(_1)
{
	private LoadingType m_loadingType;

	private int m_battleSceneId;

	private LoadingUIController m_mainCtrl;

	private readonly List<Action> m_actionOnShowEndList = new List<Action>();

	private readonly List<Action> m_actionOnCloseEndList = new List<Action>();

	private bool m_showAnimationOpenEnd;

	private bool m_needCloseOnShowAnimationOpenEnd;

	private ConfigDataBattleLoadingUIInfo m_battleLoadingUIConfig;

	private PlayerSimpleInfo m_arenaAttackPlayerSimpleInfo;

	private PlayerSimpleInfo m_arenaDefendPlayerSimpleInfo;

	private const string LoadingTypeParam = "LoadingTypeParam";

	private const string OnShowAnimationEndParam = "OnShowAnimationEndParam";

	private const string SceneIDParam = "SceneIDParam";

	private const string AttackPlayerSimpleInfoParam = "AttackPlayerSimpleInfoParam";

	private const string DefendPlayerSimpleInfoParam = "DefendPlayerSimpleInfoParam";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LoadingPrefab",
			m_layerResPath = ConstDefine.m_loadingUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LoadingPrefab",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LoadingUIController"),
			m_ctrlName = "LoadingUIController"
		}
	};

	public bool IsOpen => m_showAnimationOpenEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LoadingUITask StartLoadingUITask(LoadingType _1, FormationPlayerInfo _1, FormationPlayerInfo _1, Action _1 = null)
	{
		PlayerSimpleInfo playerSimpleInfo = new ArenaPlayerSimpleInfo
		{
			HeadIcon = _1.HeadIcon,
			BattleShowIcon = _1.BattleShowIcon,
			Level = _1.Level,
			Name = _1.Name,
			EquipTitle = _1.EquipTitleId
		};
		PlayerSimpleInfo playerSimpleInfo2 = new ArenaPlayerSimpleInfo
		{
			HeadIcon = _1.HeadIcon,
			BattleShowIcon = _1.BattleShowIcon,
			Level = _1.Level,
			Name = _1.Name,
			EquipTitle = _1.EquipTitleId
		};
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", LoadingType.EnterArenaBattleCustom);
		uIIntentCustom.SetParam("AttackPlayerSimpleInfoParam", playerSimpleInfo);
		uIIntentCustom.SetParam("DefendPlayerSimpleInfoParam", playerSimpleInfo2);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType _1, PlayerSimpleInfo _1, PlayerSimpleInfo _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", _1);
		uIIntentCustom.SetParam("AttackPlayerSimpleInfoParam", _1);
		uIIntentCustom.SetParam("DefendPlayerSimpleInfoParam", _1);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType _1, int _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", LoadingType.EnterBattleCustom);
		uIIntentCustom.SetParam("SceneIDParam", _1);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", _1);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static void StopLoadingUITask(Action _1 = null)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask loadingUITask)
		{
			loadingUITask.RegisterOnCloseAnimationEndAction(_1);
			loadingUITask.TryClose();
		}
		else
		{
			_1?.Invoke();
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent((UIIntentCustom)_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		m_dynamicResCacheDict.Clear();
		base.OnStop();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent((UIIntentCustom)_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		m_dynamicResCacheDict.Clear();
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		RegisterOnShowAnimationEndAction(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_loadingType = _1.GetStructParam<LoadingType>("LoadingTypeParam");
		RegisterOnShowAnimationEndAction(_1);
		switch (m_loadingType)
		{
		case LoadingType.Normal:
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(NormalLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(NormalLoadingUIController).Name;
			break;
		case LoadingType.Black:
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(BlackLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(BlackLoadingUIController).Name;
			break;
		case LoadingType.EnterBattleCustom:
		{
			m_battleLoadingUIConfig = null;
			m_battleSceneId = _1.GetStructParam<int>("SceneIDParam");
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_battleSceneId);
			if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.CustomLoadingUI.Count > 0)
			{
				System.Random random = new System.Random(Time.frameCount);
				int num = configDataBattleSceneInfo.CustomLoadingUI.get_Item(random.Next(0, configDataBattleSceneInfo.CustomLoadingUI.Count));
				m_battleLoadingUIConfig = ConfigDataLoader.Instance.GetConfigDataBattleLoadingUIInfo(num);
				m_layerDescArray[0].m_layerResPath = ConstDefine.m_commonLoadingUIResPath;
				m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(CustomBattleLoadingUIController).FullName);
				m_uiCtrlDescArray[0].m_ctrlName = typeof(CustomBattleLoadingUIController).Name;
			}
			break;
		}
		case LoadingType.EnterArenaBattleCustom:
			m_arenaAttackPlayerSimpleInfo = _1.GetClassParam<PlayerSimpleInfo>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = _1.GetClassParam<PlayerSimpleInfo>("DefendPlayerSimpleInfoParam");
			m_layerDescArray[0].m_layerResPath = ConstDefine.m_arenaLoadingUIResPath;
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(ArenaBattleLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(ArenaBattleLoadingUIController).Name;
			break;
		case LoadingType.EnterPeakArenaBattleCustom:
		case LoadingType.EnterPeakArenaPlus:
			m_arenaAttackPlayerSimpleInfo = _1.GetClassParam<PeakArenaPlayerSimpleInfo>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = _1.GetClassParam<PeakArenaPlayerSimpleInfo>("DefendPlayerSimpleInfoParam");
			m_layerDescArray[0].m_layerResPath = ConstDefine.m_topArenaLoadingUIResPath;
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(PeakArenaBattleLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(PeakArenaBattleLoadingUIController).Name;
			break;
		case LoadingType.EnterSouShenPVP:
			m_arenaAttackPlayerSimpleInfo = _1.GetClassParam<SouShenPVPPlayerSimpleInfoClient>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = _1.GetClassParam<SouShenPVPPlayerSimpleInfoClient>("DefendPlayerSimpleInfoParam");
			m_layerDescArray[0].m_layerResPath = ConstDefine.m_souShenPvpLoadingUIResPath;
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(SouShenPVPLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(SouShenPVPLoadingUIController).Name;
			break;
		default:
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(LoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(LoadingUIController).Name;
			break;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 200);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (m_loadingType != LoadingType.EnterArenaBattleCustom && m_loadingType != LoadingType.EnterBattleCustom)
		{
			return m_loadingType == LoadingType.EnterPeakArenaBattleCustom;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (m_loadingType == LoadingType.EnterArenaBattleCustom || m_loadingType == LoadingType.EnterPeakArenaBattleCustom)
		{
			if (m_arenaAttackPlayerSimpleInfo != null)
			{
				list.Add(UIUtility.GetSpinePathByHeadIcon(m_arenaAttackPlayerSimpleInfo.HeadIcon, m_arenaAttackPlayerSimpleInfo.BattleShowIcon));
			}
			if (m_arenaDefendPlayerSimpleInfo != null)
			{
				list.Add(UIUtility.GetSpinePathByHeadIcon(m_arenaDefendPlayerSimpleInfo.HeadIcon, m_arenaDefendPlayerSimpleInfo.BattleShowIcon));
			}
		}
		else if (m_loadingType == LoadingType.EnterBattleCustom)
		{
			list.Add(m_battleLoadingUIConfig.CustomLoadingUI);
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LoadingUIController;
		}
	}

	protected override void UpdateView()
	{
		m_needCloseOnShowAnimationOpenEnd = false;
		m_showAnimationOpenEnd = false;
		if (!m_isOpeningUI)
		{
			OnShowAnimationEnd(_1: true);
			return;
		}
		switch (m_loadingType)
		{
		case LoadingType.Normal:
		case LoadingType.Black:
			m_mainCtrl.ShowLoadingUI(OnShowAnimationEnd);
			break;
		case LoadingType.EnterBattleCustom:
			m_mainCtrl.ShowLoadingUI(OnShowAnimationEnd, m_battleLoadingUIConfig);
			break;
		case LoadingType.EnterArenaBattleCustom:
		case LoadingType.EnterPeakArenaBattleCustom:
		case LoadingType.EnterSouShenPVP:
		case LoadingType.EnterPeakArenaPlus:
			m_mainCtrl.ShowLoadingUI(OnShowAnimationEnd, m_arenaAttackPlayerSimpleInfo, m_arenaDefendPlayerSimpleInfo);
			break;
		default:
			OnShowAnimationEnd(_1: true);
			break;
		}
		AudioPlayUtility.PlayBackGroundMusic("BGM_Loading_0", false, false);
	}

	private void RegisterOnShowAnimationEndAction(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			Action classParam = uIIntentCustom.GetClassParam<Action>("OnShowAnimationEndParam");
			uIIntentCustom.SetParam("OnShowAnimationEndParam", null);
			if (classParam != null && !m_actionOnShowEndList.Contains(classParam))
			{
				m_actionOnShowEndList.Add(classParam);
			}
		}
	}

	private void RegisterOnCloseAnimationEndAction(Action _1)
	{
		if (_1 != null && !m_actionOnCloseEndList.Contains(_1))
		{
			m_actionOnCloseEndList.Add(_1);
		}
	}

	private void OnShowAnimationEnd(bool _1)
	{
		m_showAnimationOpenEnd = true;
		List<Action> list = new List<Action>(m_actionOnShowEndList);
		m_actionOnShowEndList.Clear();
		foreach (Action item in list)
		{
			item();
		}
		if (m_needCloseOnShowAnimationOpenEnd)
		{
			Close();
		}
	}

	private void OnCloseAnimationEnd(bool _1)
	{
		Stop();
		List<Action> list = new List<Action>(m_actionOnCloseEndList);
		m_actionOnCloseEndList.Clear();
		foreach (Action item in list)
		{
			item();
		}
	}

	private void TryClose()
	{
		if (m_showAnimationOpenEnd)
		{
			Close();
		}
		else
		{
			m_needCloseOnShowAnimationOpenEnd = true;
		}
	}

	private void Close()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_StopLoading", false, false);
		m_mainCtrl.HideLoadingUI(OnCloseAnimationEnd);
	}
}
