using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlopGameRewardUIController : UIControllerBase
{
	private GameObjectPoolIns m_itemInsPool = new GameObjectPoolIns();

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

	public event Action<BagItem> EventOnItemClick;

	public void ShowView()
	{
		m_bagItems.Clear();
		m_itemInsPool.Deactive();
		foreach (BagItem bagItem in m_bagItems)
		{
			bool p = false;
			CommonItemIconUIController component = m_itemInsPool.Allocate(out p).GetComponent<CommonItemIconUIController>();
			component.SetItemInfo(bagItem);
			component.SetActiveSafely(p2: true);
			if (p)
			{
				component.Init();
				component.RegisterItemClickEvent(OnBagItemClick);
			}
		}
	}

	private void OnBagItemClick(UIControllerBase p1)
	{
		CommonItemIconUIController commonItemIconUIController = p1 as CommonItemIconUIController;
		if (!(commonItemIconUIController == null) && commonItemIconUIController.BagItem != null && EventOnItemClick != null)
		{
			EventOnItemClick(commonItemIconUIController.BagItem);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset(ConstDefine.m_bagItemResPath)) as GameObject;
		GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		gameObject.SetParent(m_listScrollView.gameObject);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.SetActiveSafely(p2: false);
		m_itemInsPool.Setup(gameObject, m_itemContent);
	}
}
