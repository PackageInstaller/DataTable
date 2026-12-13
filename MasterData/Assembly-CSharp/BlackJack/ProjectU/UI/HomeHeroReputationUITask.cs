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

public sealed class HomeHeroReputationUITask(string _1) : UITask(typeof(HomeHeroReputationUITask).Name)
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

	public static HomeHeroReputationUITask StartTask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(HomeHeroReputationUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is HomeHeroReputationUITask result))
		{
			Debug.LogError($"start {name} error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_staticActors = GameStaticVar.gamePlayer._0024AhD().ToList();
		m_staticActors.Sort(SortChar);
	}

	private int SortChar(IStaticActor _1, IStaticActor _1)
	{
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1._0024QeC());
		HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(_1._0024QeC());
		int count = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCharacterLevelInfo().Count;
		int num = characterInfo2.Level - characterInfo.Level;
		int num2 = characterInfo2.Exp - characterInfo.Exp;
		int num3 = _1._0024GfC() - _1._0024GfC();
		int result = _1._0024QeC() - _1._0024QeC();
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

	private void OnOnHeroClick(HomeHeroReputationItemUIController _1)
	{
		Pause();
		HomeDailyUITask.StartTask(m_currIntent, _1.Actor._0024QeC(), m_staticActors);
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

	private void OnBack(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
		Singleton<EventManager>.Instance._0024RNb(EventID.Home_Enter);
	}
}
