using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public sealed class HomeHeroReputationUITask(string p1) : UITask(typeof(HomeHeroReputationUITask).Name)
{
	private HomeHeroReputationUIController m_mainCtrl;

	public List<IStaticActor> m_staticActors = new List<IStaticActor>();

	private int m_charId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeHeroReputationUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeHeroReputationUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeHeroReputationUI",
			m_attachPath = "/",
			m_ctrlName = "HomeHeroReputationUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeHeroReputationUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeHeroReputationUITask StartTask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(HomeHeroReputationUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is HomeHeroReputationUITask result))
		{
			Debug.LogError($"start {name} error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_staticActors = GameStaticVar.gamePlayer._0024SnD().ToList();
		m_staticActors.Sort(SortChar);
	}

	private int SortChar(IStaticActor p1, IStaticActor p2)
	{
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1._0024IJC());
		HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(p2._0024IJC());
		int count = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCharacterLevelInfo().Count;
		int num = characterInfo2.Level - characterInfo.Level;
		int num2 = characterInfo2.Exp - characterInfo.Exp;
		int num3 = p2._0024AKC() - p1._0024AKC();
		int result = p1._0024IJC() - p2._0024IJC();
		int num4 = ((characterInfo.Level == count) ? 1 : 0);
		int num5 = ((characterInfo2.Level == count) ? 1 : 0);
		int num6 = num4 - num5;
		if (num6 != 0)
		{
			return num6;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		return result;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HomeHeroReputationUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_closeButton", OnBack);
				m_mainCtrl.OnHeroCick += OnOnHeroClick;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnHeroCick -= OnOnHeroClick;
		}
		base.ClearAllContextAndRes();
	}

	private void OnOnHeroClick(HomeHeroReputationItemUIController p1)
	{
		Pause();
		HomeDailyUITask.StartTask(m_currIntent, p1.Actor._0024IJC(), m_staticActors);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.ShowView(m_staticActors);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBack(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
		Singleton<EventManager>.Instance._0024bOb(EventID.Home_Enter);
	}
}
