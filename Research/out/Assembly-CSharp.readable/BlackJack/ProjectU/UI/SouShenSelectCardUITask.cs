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

public sealed class SouShenSelectCardUITask(string p1) : UITask(typeof(SouShenSelectCardUITask).Name)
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

	public static SouShenSelectCardUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(SouShenSelectCardUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as SouShenSelectCardUITask;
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
		m_allSelectCard = GameStaticVar.gamePlayer._0024ICD().ToList();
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
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainUICtrl.ShowUI(m_allSelectCard, p);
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

	private void OnDrawCard(int p1, int p2)
	{
		if (!GameStaticVar.gamePlayer._0024WFe(p1, p2, out var p3))
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			return;
		}
		new SouShenSelectCardNetTask(p1, p2).Send((SouShenSelectCardNetTask souShenSelectCardNetTask) =>
		{
			if (souShenSelectCardNetTask.Result == 0)
			{
				MonoSingleton<TimelineManager>.Instance.PlayTimeline(27910679, Vector3.zero, Vector3.zero, DirectorWrapMode.None, (int num) =>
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

	private void OnCardPackPreview(int p1)
	{
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(p1);
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataCardContentDescription(configDataSouShenSelectCardPoolInfo.CardPoolDesc), OnContentLinkTextClick);
	}

	private void ShowResult(SouShenCardPoolInfo p1, int p2, List<int> p3, List<int> p4, int p5)
	{
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_resultUICtrl.ShowUI(p1, p2, p3, p4, p5);
	}

	private void CloseResult()
	{
		SceneManager.Instance.PopLayer(m_layerArray[1] as UISceneLayer);
		m_resultUICtrl.CloseUI(() =>
		{
			m_mainUICtrl.UpdateRightGroup(m_mainUICtrl.SelectedCardPoolId);
		});
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("card") && int.TryParse(p2, out var result) && ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(result) != null)
		{
			SouShenCardDetailUITask.StartUITask(null, result);
		}
	}
}
