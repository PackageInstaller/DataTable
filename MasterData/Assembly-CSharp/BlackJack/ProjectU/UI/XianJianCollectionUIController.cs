using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianCollectionUIController : UIControllerBase
{
	private GameObjectPool<XianJianCollectionItemUIController> m_itemPool = new GameObjectPool<XianJianCollectionItemUIController>();

	private List<XianJianCollectionItemUIController> m_itemCtrlList = new List<XianJianCollectionItemUIController>();

	[AutoBind("./CabinetPanel/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectionObjectRoot;

	[AutoBind("./CabinetPanel/ItemGroup/CollectionItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectionObject;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./DetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailPanelStateController;

	[AutoBind("./DetailPanel/ItemInfo/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_detailItemImage;

	[AutoBind("./DetailPanel/DescGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailItemDesText;

	[AutoBind("./DetailPanel/ItemInfo/GetPathInfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailItemGetPathInfoText;

	[AutoBind("./DetailPanel/ItemInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailItemNameText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./DetailPanel/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailPanelBackButton;

	[AutoBind("./DetailPanel/DescGroup/DescScrollView/Viewport/Content/ReadButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_GetRewardButton;

	[AutoBind("./DetailPanel/DescGroup/DescScrollView/Viewport/Content/ReadButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImage;

	[AutoBind("./DetailPanel/DescGroup/DescScrollView/Viewport/Content/ReadButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardCountText;

	[AutoBind("./DetailPanel/DescGroup/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventOnListItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_collectionObject.SetActiveSafely(p2: false);
		m_itemPool.Setup(m_collectionObject, m_collectionObjectRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, bool p2 = false)
	{
		if (p1)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p2, p4: true));
		}
		return null;
	}

	public UIProcess GetDetailPanelShowOrCloseUIProcess(bool p1, bool p2 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_detailPanelStateController, p1 ? "Show" : "Close", p2));
	}

	public void UpdateItemList(List<ConfigDataCollectionInfo> p1, HashSet<int> p2)
	{
		m_itemPool.Deactive();
		m_itemCtrlList.Clear();
		foreach (ConfigDataCollectionInfo item in p1)
		{
			XianJianCollectionItemUIController xianJianCollectionItemUIController = m_itemPool.Allocate(out var p3);
			m_itemCtrlList.Add(xianJianCollectionItemUIController);
			if (p3)
			{
				xianJianCollectionItemUIController.RegisterItemClickEvent(OnListItemClick);
			}
			xianJianCollectionItemUIController.UpdateItem(item, p2.Contains(item.ID));
		}
	}

	public void UpdateDetailPanel(int p1)
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCollectionInfo.ItemId);
		ResetScrollRectPos();
		if (configDataItemInfo != null)
		{
			m_detailItemNameText.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			m_detailItemDesText.text = ConfigDataUtils._0024Shb(configDataCollectionInfo.DescStrKey);
			m_detailItemImage.SetActiveSafely(p2: true);
			m_detailItemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_detailItemGetPathInfoText.text = ConfigDataUtils._0024Shb(configDataCollectionInfo.GetPathStrKey);
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCollectionInfo.Reward);
			int p2 = 0;
			if (PlayerContext.GamePlayer._0024RhD(p1, out p2) && configDataDropGroupInfo != null)
			{
				ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0);
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				m_GetRewardButton.SetActiveSafely(p2: true);
				m_rewardImage.sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
				m_rewardCountText.SetActiveSafely(p2: false);
			}
			else
			{
				m_GetRewardButton.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_detailItemNameText.text = string.Empty;
			m_detailItemDesText.text = string.Empty;
			m_detailItemImage.SetActiveSafely(p2: false);
			m_detailItemGetPathInfoText.text = string.Empty;
			m_GetRewardButton.SetActiveSafely(p2: false);
		}
	}

	private void OnListItemClick(UIControllerBase p1)
	{
		XianJianCollectionItemUIController xianJianCollectionItemUIController = p1 as XianJianCollectionItemUIController;
		if (!(xianJianCollectionItemUIController == null) && !xianJianCollectionItemUIController.IsEmpty && EventOnListItemClick != null)
		{
			EventOnListItemClick(xianJianCollectionItemUIController.CollectionId);
		}
	}

	public void UpdateItemSelected(int p1)
	{
		foreach (XianJianCollectionItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.SetSelected(itemCtrl.CollectionId == p1);
		}
	}

	public void ResetScrollRectPos()
	{
		Vector2 anchoredPosition = m_content.anchoredPosition;
		anchoredPosition.y = 0f;
		m_content.anchoredPosition = anchoredPosition;
	}
}
