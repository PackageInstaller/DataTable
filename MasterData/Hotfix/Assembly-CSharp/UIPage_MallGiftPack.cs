using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UIPage_MallGiftPack : MonoBehaviour
{
	private static readonly byte _MAX_TOP_BTN_NUM = 4;

	[Header("商品列表")]
	public GameObject uiObj_mallList;

	public NewCommonLoopScrollList loopScrollList;

	[Header("顶部选择按钮")]
	public DEffect_Toggle toggle_top;

	public UI2DSprite sprite_topBg;

	public UIGrid grid_topBtns;

	public GameObject[] uiObj_topBtns = new GameObject[_MAX_TOP_BTN_NUM];

	public UILabel[] label_topNameSelect = new UILabel[_MAX_TOP_BTN_NUM];

	public UILabel[] label_topNameUnselect = new UILabel[_MAX_TOP_BTN_NUM];

	[Header("等级礼包")]
	public GameObject uiObj_levelGift;

	public Page_LevelGift page_LevelGift;

	private List<CSV_shopType> _currShopTypeList = new List<CSV_shopType>();

	private List<CSV_shop> _shopItemList;

	private Dictionary<int, int> _boughtCountDict;

	private Ctrl_Mall _ctrl_Mall;

	private int _shopId;

	private void Awake()
	{
		loopScrollList.refreshFunc = RefreshMallItem;
	}

	public void ShowPage(bool isShow)
	{
		GLMisc.SetActive(transform, isShow);
	}

	public void RefreshPage(List<CSV_shopType> shopTypes, Ctrl_Mall ctrl_Mall)
	{
		_ctrl_Mall = ctrl_Mall;
		_currShopTypeList = shopTypes;
		InitTopBtns();
		toggle_top.SwitchTo(0, null, noSlideAnim: true);
		SwitchGiftShop(0);
	}

	private void InitTopBtns()
	{
		GLMisc.SetActive(uiObj_topBtns, in_enable: false);
		for (int i = 0; i < _currShopTypeList.Count; i++)
		{
			if (i < _MAX_TOP_BTN_NUM)
			{
				CSV_shopType cSV_shopType = _currShopTypeList.get_Item(i);
				GLMisc.SetText(label_topNameSelect[i], GLMisc.StringText(cSV_shopType.name));
				GLMisc.SetText(label_topNameUnselect[i], GLMisc.StringText(cSV_shopType.name));
				GLMisc.SetActive(uiObj_topBtns[i], in_enable: true);
				GLMisc.SetRedPoint(uiObj_topBtns[i].transform, active: false);
			}
		}
		sprite_topBg.width = 250 * _currShopTypeList.Count;
		grid_topBtns.Reposition();
		toggle_top.ResetSliderPos();
	}

	public void RefreshPanel(int shopId, List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount)
	{
		if (shopId == 202)
		{
			RefreshLevelGift(listItem, dictBoughtCount);
		}
		else
		{
			RefreshList(listItem, dictBoughtCount, _shopId != shopId);
			_shopId = shopId;
		}
		TryAutoBuy(listItem, dictBoughtCount);
	}

	private void TryAutoBuy(List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount)
	{
		MallModel model = Singleton<DataModelManager>.Get().GetModel<MallModel>();
		if (model.PendingAutoBuyShopId <= 0 || listItem == null)
		{
			return;
		}
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).id != model.PendingAutoBuyShopId)
			{
				continue;
			}
			_shopId = model.PendingAutoBuyShopId;
			model.PendingAutoBuyShopId = 0;
			Transform transformByDataIndex = loopScrollList.GetTransformByDataIndex(i);
			if (transformByDataIndex != null)
			{
				UIComponent_MallGift component = transformByDataIndex.GetComponent<UIComponent_MallGift>();
				if (component != null)
				{
					component.DoClick();
				}
			}
			break;
		}
	}

	public void RefreshLevelGift(List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount)
	{
		GLMisc.SetActive(uiObj_levelGift, in_enable: true);
		GLMisc.SetActive(uiObj_mallList, in_enable: false);
		page_LevelGift.RefreshPage(listItem, dictBoughtCount);
	}

	public void RefreshList(List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount, bool resetPanel)
	{
		GLMisc.SetActive(uiObj_levelGift, in_enable: false);
		GLMisc.SetActive(uiObj_mallList, in_enable: true);
		if (listItem != null && dictBoughtCount != null)
		{
			_boughtCountDict = dictBoughtCount;
			_shopItemList = listItem;
			_shopItemList.Sort((CSV_shop x, CSV_shop y) =>
			{
				int num = (_boughtCountDict.ContainsKey(x.id) ? _boughtCountDict.get_Item(x.id) : 0);
				int num2 = (_boughtCountDict.ContainsKey(y.id) ? _boughtCountDict.get_Item(y.id) : 0);
				int num3 = ((x.terms_count != 0 && x.terms_count <= num) ? 1 : 0);
				int num4 = ((y.terms_count != 0 && y.terms_count <= num2) ? 1 : 0);
				return (num3 != num4) ? (num3 - num4) : (x.show_order - y.show_order);
			});
			loopScrollList.RefreshList(_shopItemList.Count, resetPanel);
		}
	}

	public void RefreshMallItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _shopItemList.Count)
		{
			CSV_shop cSV_shop = _shopItemList.get_Item(dataIndex);
			int boughtCount = (_boughtCountDict.ContainsKey(cSV_shop.id) ? _boughtCountDict.get_Item(cSV_shop.id) : 0);
			UIComponent_MallGift component = trans.GetComponent<UIComponent_MallGift>();
			if (component != null && cSV_shop != null)
			{
				component.RefreshData(cSV_shop, boughtCount);
			}
		}
	}

	private void SwitchGiftShop(int index)
	{
		if (index >= 0 && index < _currShopTypeList.Count)
		{
			int id = _currShopTypeList.get_Item(index).id;
			_ctrl_Mall.RP_SwitchGiftShop(id);
		}
	}

	public void SwitchPage(int page)
	{
		if (page >= 0 && page < _currShopTypeList.Count)
		{
			toggle_top.SwitchTo(page, () =>
			{
				SwitchGiftShop(page);
			}, noSlideAnim: true);
		}
	}

	public void CB_ClickTopBtn1()
	{
		if (toggle_top.Index != 0)
		{
			toggle_top.SwitchTo(0, () =>
			{
				SwitchGiftShop(0);
			});
		}
	}

	public void CB_ClickTopBtn2()
	{
		if (toggle_top.Index != 1)
		{
			toggle_top.SwitchTo(1, () =>
			{
				SwitchGiftShop(1);
			});
		}
	}

	public void CB_ClickTopBtn3()
	{
		if (toggle_top.Index != 2)
		{
			toggle_top.SwitchTo(2, () =>
			{
				SwitchGiftShop(2);
			});
		}
	}

	public void CB_ClickTopBtn4()
	{
		if (toggle_top.Index != 3)
		{
			toggle_top.SwitchTo(3, () =>
			{
				SwitchGiftShop(3);
			});
		}
	}

	public void RefreshTopRedPoint()
	{
		for (int i = 0; i < _currShopTypeList.Count; i++)
		{
			int id = _currShopTypeList.get_Item(i).id;
			bool show = Singleton<RedManager>.Get().CheckHaveFreeShopItem(id) || Singleton<RedManager>.Get().CheckHaveNewShopItem(id);
			toggle_top.SetRedPoint(i, show, 140, 55);
		}
	}
}
