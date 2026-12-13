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
		m_catalogueObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void InitPanel(int _1, int _1, int _1, ILBOperationalActivityBase _1)
	{
		m_currencyCtrl.Init(0, null);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		m_cataloguePool.Deactive();
		m_catalogueList.Clear();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool _2 = false;
				ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_cataloguePool.Allocate(out _2);
				if (_2)
				{
					uLRCollectCatalogueUICtrl.Init(_1: true);
					uLRCollectCatalogueUICtrl.EventOnCatalogueClick += OnCatalogueItemClick;
					uLRCollectCatalogueUICtrl.EventOnLevelItemClick += OnLevelItemClick;
				}
				uLRCollectCatalogueUICtrl.UpdateItem(_1._0024dCe(), _1, i);
				m_catalogueList.Add(uLRCollectCatalogueUICtrl);
			}
		}
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2 = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl3) => uLRCollectCatalogueUICtrl3.CatalogueId == _1);
		if (uLRCollectCatalogueUICtrl2 != null)
		{
			uLRCollectCatalogueUICtrl2.ShowOrHideLevelList(true, true);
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
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm);
		m_activityTimeText.SetTextSafely($"{_1._0024FCe().ToString(text)}-{_1._0024gCe().ToString(text)}");
		m_rewardTimeText.SetTextSafely($"{_1._0024fCe().ToString(text)}-{_1._0024GCe().ToString(text)}");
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

	public void UpdatePanel(int _1)
	{
		foreach (ULRCollectCatalogueUICtrl catalogue in m_catalogueList)
		{
			catalogue.RefreshItem();
			if (_1 == catalogue.CatalogueId)
			{
				catalogue.UpdateLevelList();
				catalogue.ShowOrHideLevelList(true, false);
			}
			else
			{
				catalogue.ShowOrHideLevelList(false, false);
			}
		}
		m_currencyCtrl.Refresh();
	}

	public void UpdateRedPoint(bool _1)
	{
		foreach (ULRCollectCatalogueUICtrl catalogue in m_catalogueList)
		{
			catalogue.UpdateRedPoint(_1);
		}
	}

	public UIProcess GetCatalogueItemShowOrCloseUIProcess(int _1)
	{
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2) => uLRCollectCatalogueUICtrl2.CatalogueId == _1);
		if (uLRCollectCatalogueUICtrl == null)
		{
			return null;
		}
		bool flag = !uLRCollectCatalogueUICtrl.IsDetailPanelShow;
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(uLRCollectCatalogueUICtrl.m_stateCtrl, flag ? "Show" : "Close"));
	}

	public ULRCollectCatalogueUICtrl GetSelectCatalogueItem(int _1)
	{
		return m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl) => uLRCollectCatalogueUICtrl.CatalogueId == _1);
	}

	public void SetCatalogueItemToCenter(int _1, Action _1)
	{
		StartCoroutine(DoSetCatalogueItemToCenter(_1, _1));
	}

	private IEnumerator DoSetCatalogueItemToCenter(int _1, Action _1)
	{
		if (m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl) => uLRCollectCatalogueUICtrl.CatalogueId == _1) == null)
		{
			yield break;
		}
		float targetPosx = GetTargetPosX(_1) * -1f;
		if (Mathf.Approximately(m_catalogueListRoot.anchoredPosition.x, targetPosx))
		{
			_1?.Invoke();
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
		_1?.Invoke();
	}

	private float GetTargetPosX(int _1)
	{
		ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl = m_catalogueList.Find((ULRCollectCatalogueUICtrl uLRCollectCatalogueUICtrl2) => uLRCollectCatalogueUICtrl2.CatalogueId == _1);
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

	private void OnCatalogueItemClick(int _1)
	{
		if (EventOnCatalogueClick != null)
		{
			EventOnCatalogueClick(_1);
		}
	}

	private void OnLevelItemClick(bool _1, int _1, int _1, int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1, _1, _1, _1);
		}
	}
}
