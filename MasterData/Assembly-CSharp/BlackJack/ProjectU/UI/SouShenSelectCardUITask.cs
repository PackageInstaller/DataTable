using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public sealed class SouShenSelectCardUITask(string _1) : UITask(typeof(SouShenSelectCardUITask).Name)
{
	private List<ConfigDataSouShenSelectCardPoolInfo> m_allSelectCard;

	private SouShenSelectCardUIController m_mainUICtrl;

	private SouShenSelectCardResultUIController m_resultUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SouShenSelectCardUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodHunpuUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SouShenSelectCardResultUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodHunpuCardResultUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenSelectCardUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenSelectCardUIController"),
			m_ctrlName = "SouShenSelectCardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenSelectCardResultUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenSelectCardResultUIController"),
			m_ctrlName = "SouShenSelectCardResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenSelectCardUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenSelectCardUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SouShenSelectCardUITask;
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
		m_allSelectCard = GameStaticVar.gamePlayer._0024GBD().ToList();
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
		m_mainUICtrl = m_uiCtrlArray[0] as SouShenSelectCardUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mainUICtrl.ActionOnDrawCard = OnDrawCard;
			m_mainUICtrl.ActionOnCardPackPreview = OnCardPackPreview;
		}
		m_resultUICtrl = m_uiCtrlArray[1] as SouShenSelectCardResultUIController;
		if (m_resultUICtrl != null)
		{
			m_resultUICtrl.ActionOnCloseBtnClick = CloseResult;
			m_resultUICtrl.ActionOnDrawCard = OnDrawCard;
			m_resultUICtrl.ActionOnDrawAnimEnd = OnDrawAnimEnd;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainUICtrl.ShowUI(m_allSelectCard, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick()
	{
		m_mainUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDrawCard(int _1, int _1)
	{
		if (!GameStaticVar.gamePlayer._0024oEe(_1, _1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		new SouShenSelectCardNetTask(_1, _1).Send((SouShenSelectCardNetTask souShenSelectCardNetTask) =>
		{
			if (souShenSelectCardNetTask.Result == 0)
			{
				MonoSingleton<TimelineManager>.Instance.PlayTimeline(27910679, Vector3.zero, Vector3.zero, DirectorWrapMode.None, delegate
				{
					ShowResult(souShenSelectCardNetTask.PoolInfo, souShenSelectCardNetTask.CardNum, souShenSelectCardNetTask.CardIds, souShenSelectCardNetTask.DecomposeCardIds, souShenSelectCardNetTask.DecomposeItemNum);
				});
			}
		});
	}

	private void OnDrawAnimEnd()
	{
		m_mainUICtrl.RefreshCurrency();
	}

	private void OnCardPackPreview(int _1)
	{
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1);
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataCardContentDescription(configDataSouShenSelectCardPoolInfo.CardPoolDesc), OnContentLinkTextClick);
	}

	private void ShowResult(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_resultUICtrl.ShowUI(_1, _1, _1, _1, _1);
	}

	private void CloseResult()
	{
		SceneManager.Instance.PopLayer(m_layerArray[1] as UISceneLayer);
		m_resultUICtrl.CloseUI(() =>
		{
			m_mainUICtrl.UpdateRightGroup(m_mainUICtrl.SelectedCardPoolId);
		});
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("card") && int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(result) != null)
		{
			SouShenCardDetailUITask.StartUITask(null, result);
		}
	}
}
