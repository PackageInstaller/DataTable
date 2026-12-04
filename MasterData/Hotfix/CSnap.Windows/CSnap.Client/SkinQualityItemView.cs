using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SkinQualityItemView : AUIItemView
{
	[SerializeField]
	private Image imgBg;

	[SerializeField]
	private UIList_New listStar;

	public static Texture starQualityBg;

	[SerializeField]
	private GameObject goGotoShow;

	[SerializeField]
	private UIButton btnGotoShow;

	private ModelItem modelItem;

	private int _itemId;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (modelItem == null)
		{
			modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		btnGotoShow.onClick.AddListener(OnBtnGotoShowClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		btnGotoShow.onClick.RemoveListener(OnBtnGotoShowClick);
	}

	public void SetQualityByItemId(int itemId, bool isBig = false, bool showBtn = true)
	{
		_itemId = itemId;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase != null)
		{
			SetQuality(itemsBase.Quality, isBig);
			SetBtnShow(itemId);
		}
	}

	public void SetQuality(int quality, bool isBig = false)
	{
		RefreshSideBg(quality);
		RefreshStarList(quality, isBig);
	}

	private void RefreshSideBg(int quality)
	{
		if (imgBg != null)
		{
			UIUtils.SetImage(quality + 220004, imgBg);
		}
	}

	private void RefreshStarList(int quality, bool isBig = false)
	{
		if (!(listStar == null))
		{
			listStar.Clear();
			for (int i = 1; i <= quality; i++)
			{
				listStar.AddListItem();
			}
		}
	}

	public void SetBtnShow(int itemId)
	{
		UIUtils.SetActive(goGotoShow, modelItem.HasPropertyListByItemId(itemId));
	}

	private void OnBtnGotoShowClick()
	{
		modelItem.PerformaceGotoShow(_itemId);
	}
}
