using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class BagGiftUIController : UIControllerBase
{
	private GameObjectPoolIns m_itemInsPool = new GameObjectPoolIns();

	private GameObjectPoolIns m_pointInsPool = new GameObjectPoolIns();

	private List<BagItem> m_bagItems = new List<BagItem>();

	[AutoBind("./Detail/ListScrollView1/Viewport/PointContent/PointImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointImage;

	[AutoBind("./Detail/ListScrollView1/Viewport/PointContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointContent;

	[AutoBind("./Detail/ListScrollView1/Viewport/ItemContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemContent;

	[AutoBind("./Detail/ListScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollView;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBG;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public event Action EventOnClose;

	public event Action<BagItem> EventOnItemClick;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<BagItem> _1)
	{
		m_bagItems.Clear();
		m_bagItems.AddRange(_1);
		m_itemInsPool.Deactive();
		foreach (BagItem bagItem in m_bagItems)
		{
			bool _2 = false;
			CommonItemIconUIController component = m_itemInsPool.Allocate(out _2).GetComponent<CommonItemIconUIController>();
			component.SetItemInfo(bagItem);
			component.SetActiveSafely(_1: true);
			if (_2)
			{
				component.Init();
				component.RegisterItemClickEvent(OnBagItemClick);
			}
		}
		m_pointInsPool.Deactive();
		int num = 0;
		num = _1.Count / 4 * 3;
		if (_1.Count % 4 != 0)
		{
			num += _1.Count % 4;
		}
		for (int i = 0; i < num; i++)
		{
			bool _3 = false;
			m_pointInsPool.Allocate(out _3).SetActiveSafely(_1: true);
		}
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (!(commonItemIconUIController == null) && commonItemIconUIController.BagItem != null && EventOnItemClick != null)
		{
			EventOnItemClick(commonItemIconUIController.BagItem);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBG.onClick.AddListener(OnBackCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset(ConstDefine.m_bagItemResPath)) as GameObject;
		GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		gameObject.SetParent(m_listScrollView.gameObject);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.SetActiveSafely(_1: false);
		m_itemInsPool.Setup(gameObject, m_itemContent);
		m_pointImage.SetActiveSafely(_1: false);
		m_pointInsPool.Setup(m_pointImage, m_pointContent);
		m_listScrollView.onValueChanged.AddListener(delegate
		{
			RectTransform component = m_pointContent.GetComponent<RectTransform>();
			RectTransform component2 = m_itemContent.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
