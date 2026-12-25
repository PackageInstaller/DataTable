using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LoadingUITask(string p1) : UITask(p1)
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

	public static LoadingUITask StartLoadingUITask(LoadingType p1, FormationPlayerInfo p2, FormationPlayerInfo p3, Action p4 = null)
	{
		PlayerSimpleInfo p5 = new ArenaPlayerSimpleInfo
		{
			HeadIcon = p2.HeadIcon,
			BattleShowIcon = p2.BattleShowIcon,
			Level = p2.Level,
			Name = p2.Name,
			EquipTitle = p2.EquipTitleId
		};
		PlayerSimpleInfo p6 = new ArenaPlayerSimpleInfo
		{
			HeadIcon = p3.HeadIcon,
			BattleShowIcon = p3.BattleShowIcon,
			Level = p3.Level,
			Name = p3.Name,
			EquipTitle = p3.EquipTitleId
		};
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", LoadingType.EnterArenaBattleCustom);
		uIIntentCustom.SetParam("AttackPlayerSimpleInfoParam", p5);
		uIIntentCustom.SetParam("DefendPlayerSimpleInfoParam", p6);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", p4);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType p1, PlayerSimpleInfo p2, PlayerSimpleInfo p3, Action p4 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", p1);
		uIIntentCustom.SetParam("AttackPlayerSimpleInfoParam", p2);
		uIIntentCustom.SetParam("DefendPlayerSimpleInfoParam", p3);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", p4);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType p1, int p2, Action p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", LoadingType.EnterBattleCustom);
		uIIntentCustom.SetParam("SceneIDParam", p2);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", p3);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static LoadingUITask StartLoadingUITask(LoadingType p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LoadingUITask).Name);
		uIIntentCustom.SetParam("LoadingTypeParam", p1);
		uIIntentCustom.SetParam("OnShowAnimationEndParam", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as LoadingUITask;
	}

	public static void StopLoadingUITask(Action p1 = null)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask loadingUITask)
		{
			loadingUITask.RegisterOnCloseAnimationEndAction(p1);
			loadingUITask.TryClose();
		}
		else
		{
			p1?.Invoke();
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent((UIIntentCustom)p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		m_dynamicResCacheDict.Clear();
		base.OnStop();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent((UIIntentCustom)p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		m_dynamicResCacheDict.Clear();
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		RegisterOnShowAnimationEndAction(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_loadingType = p1.GetStructParam<LoadingType>("LoadingTypeParam");
		RegisterOnShowAnimationEndAction(p1);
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
			m_battleSceneId = p1.GetStructParam<int>("SceneIDParam");
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_battleSceneId);
			if (configDataBattleSceneInfo != null && configDataBattleSceneInfo.CustomLoadingUI.Count > 0)
			{
				System.Random random = new System.Random(Time.frameCount);
				int p2 = configDataBattleSceneInfo.CustomLoadingUI.get_Item(random.Next(0, configDataBattleSceneInfo.CustomLoadingUI.Count));
				m_battleLoadingUIConfig = ConfigDataLoader.Instance.GetConfigDataBattleLoadingUIInfo(p2);
				m_layerDescArray[0].m_layerResPath = ConstDefine.m_commonLoadingUIResPath;
				m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(CustomBattleLoadingUIController).FullName);
				m_uiCtrlDescArray[0].m_ctrlName = typeof(CustomBattleLoadingUIController).Name;
			}
			break;
		}
		case LoadingType.EnterArenaBattleCustom:
			m_arenaAttackPlayerSimpleInfo = p1.GetClassParam<PlayerSimpleInfo>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = p1.GetClassParam<PlayerSimpleInfo>("DefendPlayerSimpleInfoParam");
			m_layerDescArray[0].m_layerResPath = ConstDefine.m_arenaLoadingUIResPath;
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(ArenaBattleLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(ArenaBattleLoadingUIController).Name;
			break;
		case LoadingType.EnterPeakArenaBattleCustom:
		case LoadingType.EnterPeakArenaPlus:
			m_arenaAttackPlayerSimpleInfo = p1.GetClassParam<PeakArenaPlayerSimpleInfo>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = p1.GetClassParam<PeakArenaPlayerSimpleInfo>("DefendPlayerSimpleInfoParam");
			m_layerDescArray[0].m_layerResPath = ConstDefine.m_topArenaLoadingUIResPath;
			m_uiCtrlDescArray[0].m_ctrlTypeDNName = new TypeDNName(typeof(PeakArenaBattleLoadingUIController).FullName);
			m_uiCtrlDescArray[0].m_ctrlName = typeof(PeakArenaBattleLoadingUIController).Name;
			break;
		case LoadingType.EnterSouShenPVP:
			m_arenaAttackPlayerSimpleInfo = p1.GetClassParam<SouShenPVPPlayerSimpleInfoClient>("AttackPlayerSimpleInfoParam");
			m_arenaDefendPlayerSimpleInfo = p1.GetClassParam<SouShenPVPPlayerSimpleInfoClient>("DefendPlayerSimpleInfoParam");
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
			OnShowAnimationEnd(p1: true);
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
			OnShowAnimationEnd(p1: true);
			break;
		}
		AudioPlayUtility.PlayBackGroundMusic("BGM_Loading_0", p2: false, p3: false);
	}

	private void RegisterOnShowAnimationEndAction(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			Action classParam = uIIntentCustom.GetClassParam<Action>("OnShowAnimationEndParam");
			uIIntentCustom.SetParam("OnShowAnimationEndParam", null);
			if (classParam != null && !m_actionOnShowEndList.Contains(classParam))
			{
				m_actionOnShowEndList.Add(classParam);
			}
		}
	}

	private void RegisterOnCloseAnimationEndAction(Action p1)
	{
		if (p1 != null && !m_actionOnCloseEndList.Contains(p1))
		{
			m_actionOnCloseEndList.Add(p1);
		}
	}

	private void OnShowAnimationEnd(bool p1)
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

	private void OnCloseAnimationEnd(bool p1)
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_StopLoading", p2: false, p3: false);
		m_mainCtrl.HideLoadingUI(OnCloseAnimationEnd);
	}
}
