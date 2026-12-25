using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameBagItemUIController : UIControllerBase
{
	public Action<FlopGameBagItemUIController> EventOnClick;

	public CommonItemIconUIController m_itemCtrl;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	private ConfigDataTearlessGateItemInfo ConfGateItem;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./TopTag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_topTag;

	[AutoBind("./OccupationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_occupationGroup;

	[AutoBind("./OccupationGroup/OccupationImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_occupationImage;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public BagItem BagItem { get; private set; }

	public void ShowItem(BagItem p1)
	{
		BagItem = p1;
		ConfGateItem = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1.m_itemId);
		ShowInternal();
	}

	public void ShowNoItem()
	{
		BagItem = null;
		m_itemCtrl.SetNoItemInfo();
		m_occupationGroup.SetActiveSafely(p2: false);
		m_topTag.SetActiveSafely(p2: false);
		m_itemCtrl.SetNoItemState(p1: true);
		m_selectImage.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_dummy.transform, null);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnClick);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
			m_scrollItemCtrl.EnableLongClick();
		}
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void ShowInternal()
	{
		m_selectImage.SetActiveSafely(p2: false);
		m_itemCtrl.SetItemInfo(BagItem);
		m_occupationGroup.SetActiveSafely(p2: false);
		m_topTag.SetActiveSafely(p2: false);
		if (!string.IsNullOrEmpty(ConfGateItem.Functionicon))
		{
			m_occupationGroup.SetActiveSafely(p2: true);
			m_occupationImage.sprite = AssetUtility.GetSprite(ConfGateItem.Functionicon);
		}
		if (!string.IsNullOrEmpty(ConfGateItem.Typeicon))
		{
			m_topTag.SetToUIStateExtra(ConfGateItem.Typeicon);
		}
	}

	public void ShowFrame(bool p1)
	{
		m_itemCtrl.ShowFrame(p1);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}
}
