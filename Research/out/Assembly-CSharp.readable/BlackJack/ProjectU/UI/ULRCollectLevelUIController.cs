using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectLevelUIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	private List<ULRCollectCatalogueUICtrl> m_catalogueList = new List<ULRCollectCatalogueUICtrl>();

	private GameObjectPool<ULRCollectCatalogueUICtrl> m_cataloguePool = new GameObjectPool<ULRCollectCatalogueUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_currencyRoot;

	[AutoBind("./DetailGroup/ListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_catalogueListRootViewport;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_catalogueListRoot;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_catalogueObj;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_catalogueRootLayOut;

	[AutoBind("./BottomGorup/TimeGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./BottomGorup/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeText;

	public event Action<int> EventOnCatalogueClick;

	public event Action<bool, int, int, int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_currencyRoot);
		GameObjectUtility.AddControllerToGameObject<ULRCollectCatalogueUICtrl>(m_catalogueObj);
		m_cataloguePool.Setup(m_catalogueObj, m_catalogueListRoot.gameObject);
		m_catalogueObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void InitPanel(int p1, int p2, int p3, ILBOperationalActivityBase p4)
	{
		m_currencyCtrl.Init(0, null);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2);
		m_cataloguePool.Deactive();
		m_catalogueList.Clear();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool p5 = false;
				ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_cataloguePool.Allocate(out p5);
				if (p5)
				{
					uLRCollectCatalogueUICtrl.Init(p1: true);
					uLRCollectCatalogueUICtrl.EventOnCatalogueClick += OnCatalogueItemClick;
					uLRCollectCatalogueUICtrl.EventOnLevelItemClick += OnLevelItemClick;
				}
				uLRCollectCatalogueUICtrl.UpdateItem(p4._0024eke(), p1, i);
				m_catalogueList.Add(uLRCollectCatalogueUICtrl);
			}
		}
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2 = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl3) => uLRCollectCatalogueUICtrl3.CatalogueId == p3);
		if (uLRCollectCatalogueUICtrl2 != null)
		{
			uLRCollectCatalogueUICtrl2.ShowOrHideLevelList(p1: true, p2: true);
			float x = GetTargetPosX(uLRCollectCatalogueUICtrl2.CatalogueId) * -1f;
			Vector2 anchoredPosition = m_catalogueListRoot.anchoredPosition;
			anchoredPosition.x = x;
			m_catalogueListRoot.anchoredPosition = anchoredPosition;
		}
		else
		{
			Vector2 anchoredPosition2 = m_catalogueListRoot.anchoredPosition;
			anchoredPosition2.x = 0f;
			m_catalogueListRoot.anchoredPosition = anchoredPosition2;
		}
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_activityTimeText.SetTextSafely($"{p4._0024Gke().ToString(text)}-{p4._0024hke().ToString(text)}");
		m_rewardTimeText.SetTextSafely($"{p4._0024gke().ToString(text)}-{p4._0024Hke().ToString(text)}");
	}

	public void HideCatalogueList()
	{
		for (int i = 0; i < m_catalogueList.Count; i++)
		{
			m_catalogueList.get_Item(i).HideItem();
		}
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < m_catalogueList.Count; i++)
		{
			m_catalogueList.get_Item(i).PlayShowState(0.1f * (float)i);
		}
	}

	public void UpdatePanel(int p1)
	{
		foreach (ULRCollectCatalogueUICtrl catalogue in m_catalogueList)
		{
			catalogue.RefreshItem();
			if (p1 == catalogue.CatalogueId)
			{
				catalogue.UpdateLevelList();
				catalogue.ShowOrHideLevelList(p1: true, p2: false);
			}
			else
			{
				catalogue.ShowOrHideLevelList(p1: false, p2: false);
			}
		}
		m_currencyCtrl.Refresh();
	}

	public void UpdateRedPoint(bool p1)
	{
		foreach (ULRCollectCatalogueUICtrl catalogue in m_catalogueList)
		{
			catalogue.UpdateRedPoint(p1);
		}
	}

	public UIProcess GetCatalogueItemShowOrCloseUIProcess(int p1)
	{
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2) => uLRCollectCatalogueUICtrl2.CatalogueId == p1);
		if (uLRCollectCatalogueUICtrl == null)
		{
			return null;
		}
		bool flag = !uLRCollectCatalogueUICtrl.IsDetailPanelShow;
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(uLRCollectCatalogueUICtrl.m_stateCtrl, flag ? "Show" : "Close"));
	}

	public ULRCollectCatalogueUICtrl GetSelectCatalogueItem(int p1)
	{
		return m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl) => uLRCollectCatalogueUICtrl.CatalogueId == p1);
	}

	public void SetCatalogueItemToCenter(int p1, Action p2)
	{
		StartCoroutine(DoSetCatalogueItemToCenter(p1, p2));
	}

	private IEnumerator DoSetCatalogueItemToCenter(int p1, Action p2)
	{
		if (m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl) => uLRCollectCatalogueUICtrl.CatalogueId == p1) == null)
		{
			yield break;
		}
		float targetPosx = GetTargetPosX(p1) * -1f;
		if (Mathf.Approximately(m_catalogueListRoot.anchoredPosition.x, targetPosx))
		{
			p2?.Invoke();
			yield break;
		}
		float startPosX = m_catalogueListRoot.anchoredPosition.x;
		float totalTime = 0.2f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float t = time / totalTime;
			float x = Mathf.Lerp(startPosX, targetPosx, t);
			Vector2 anchoredPosition = m_catalogueListRoot.anchoredPosition;
			anchoredPosition.x = x;
			m_catalogueListRoot.anchoredPosition = anchoredPosition;
			yield return null;
		}
		Vector2 anchoredPosition2 = m_catalogueListRoot.anchoredPosition;
		anchoredPosition2.x = targetPosx;
		m_catalogueListRoot.anchoredPosition = anchoredPosition2;
		p2?.Invoke();
	}

	private float GetTargetPosX(int p1)
	{
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2) => uLRCollectCatalogueUICtrl2.CatalogueId == p1);
		if (uLRCollectCatalogueUICtrl == null)
		{
			return 0f;
		}
		int num = m_catalogueList.IndexOf(uLRCollectCatalogueUICtrl);
		float num2 = (float)m_catalogueRootLayOut.padding.left + (float)num * (uLRCollectCatalogueUICtrl.BookWidth + m_catalogueRootLayOut.spacing) - m_catalogueRootLayOut.spacing;
		float num3 = (float)m_catalogueRootLayOut.padding.left + uLRCollectCatalogueUICtrl.TotalWidth + (float)(m_catalogueList.Count - 1) * (uLRCollectCatalogueUICtrl.BookWidth + m_catalogueRootLayOut.spacing) + (float)m_catalogueRootLayOut.padding.right;
		if (num3 - num2 < m_catalogueListRootViewport.rect.width)
		{
			num2 = num3 - m_catalogueListRootViewport.rect.width;
		}
		return num2;
	}

	private void OnCatalogueItemClick(int p1)
	{
		if (EventOnCatalogueClick != null)
		{
			EventOnCatalogueClick(p1);
		}
	}

	private void OnLevelItemClick(bool p1, int p2, int p3, int p4)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1, p2, p3, p4);
		}
	}
}
