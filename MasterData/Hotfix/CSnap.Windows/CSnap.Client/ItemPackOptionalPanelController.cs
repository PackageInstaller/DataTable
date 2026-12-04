#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ItemPackOptionalPanelController : APanelController
{
	private MonoItemPackOptionalPanelController monoData;

	private ModelItem _modelItem;

	private int _itemId;

	private ItemInfo _itemInfo;

	private ItemsBase _tbItemBase;

	private List<RewardData> rewardlist = new List<RewardData>();

	private int _curSel;

	private readonly string[] BGQUALITYICON = new string[6] { "", "", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_1.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_2.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_3.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_4.png" };

	private ItemBoxSkinCheckEnum _type;

	private Dictionary<int, int> multipleChoiceDic = new Dictionary<int, int>();

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (Data != null)
		{
			ItemPackOptional itemPackOptional = Data as ItemPackOptional;
			_itemId = (int)itemPackOptional.ItemInfo.id;
			_itemInfo = itemPackOptional.ItemInfo;
			_type = itemPackOptional.Type;
		}
		if (_itemId == 0)
		{
			CSnapLogInstance.Error("数据不合法");
			return;
		}
		_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (_tbItemBase == null)
		{
			CSnapLogInstance.Error($"Error, ItemsBase can't found the key:{_itemId} !");
			return;
		}
		switch (_type)
		{
		case ItemBoxSkinCheckEnum.Use:
			monoData.btnUse.gameObject.SetActive(value: true);
			break;
		case ItemBoxSkinCheckEnum.Preview:
			monoData.btnUse.gameObject.SetActive(value: false);
			break;
		}
		RefreshUI();
		Signals.Get<CardExchangeMultipleChoiceSignal>().AddListener(ChangeSelect);
	}

	protected override void OnClose()
	{
		Signals.Get<CardExchangeMultipleChoiceSignal>().RemoveListener(ChangeSelect);
		multipleChoiceDic.Clear();
	}

	private void RefreshUI()
	{
		RefreshItemIcon();
		RefreshScrollView();
	}

	private void RefreshItemIcon()
	{
		Color32 qualityColor = UIUtils.GetQualityColor((EItemQuality)_tbItemBase.Quality, false);
		monoData.imgQualityLine.color = qualityColor;
		UIUtils.SetImageAsync(_tbItemBase.Icon, monoData.rawimgRawimgBox);
		LocalizationManager.Instance.TryGetLanguage(8023uL, out var value);
		long itemCount = _modelItem.GetItemCount(_itemId);
		monoData.txtNumber.SetText(value + UIUtils.Number2String(itemCount));
		monoData.txtOwner.SetText(itemCount.ToString());
		RefreshDesc();
	}

	private void RefreshDesc()
	{
		string language = LocalizationManager.Instance.GetLanguage(470uL);
		long itemCount = _modelItem.GetItemCount(_itemId);
		int num = 0;
		foreach (KeyValuePair<int, int> item in multipleChoiceDic)
		{
			num += item.Value;
		}
		string text = $"({num}/{itemCount})";
		monoData.txtItemDes.SetText(language + text);
	}

	private void RefreshScrollView()
	{
		monoData.scrollItem.Clear();
		rewardlist.Clear();
		for (int i = 0; i < _tbItemBase.ItemsShow.Length; i++)
		{
			int[] array = _tbItemBase.ItemsShow[i];
			rewardlist.Add(new RewardData
			{
				id = (uint)array[0],
				count = array[1]
			});
		}
		monoData.scrollItem.SetUpdateFunc(UpdateCell);
		monoData.scrollItem.UpdateScrollView(rewardlist, 0);
		monoData.scrollItem.SetSelectChangeCallback(ItemSelectChangeCallback);
		ItemSelectChangeCallback(-1, 0);
		monoData.scrollItem.ScrollToBegin();
	}

	private void UpdateCell(int index, AUILoopCell cell)
	{
		ItemPackOptionalItem itemPackOptionalItem = (ItemPackOptionalItem)cell;
		if (!(itemPackOptionalItem == null))
		{
			itemPackOptionalItem.SetSelectCount(GetSelectCount((int)rewardlist.get_Item(index).id));
		}
	}

	private void ItemSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_curSel = newIndex;
		}
	}

	private void ChangeSelect(int itemId, int addCount)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in multipleChoiceDic)
		{
			num += item.Value;
		}
		int num2 = (int)ModelFacade4All.GetModel<ModelItem>().GetItemCount(_itemId);
		if (num + addCount > num2)
		{
			Signals.Get<CardExchangeMultipleRefreshSignal>().Dispatch(_itemId, 0);
			monoData.btnUse.interactable = num + addCount > 0;
			monoData.btnUse.isGrey = num + addCount <= 0;
			return;
		}
		if (multipleChoiceDic.ContainsKey(itemId))
		{
			multipleChoiceDic.get_Item(itemId) += addCount;
		}
		else
		{
			multipleChoiceDic.set_Item(itemId, addCount);
		}
		RefreshDesc();
		Signals.Get<CardExchangeMultipleRefreshSignal>().Dispatch(itemId, addCount);
	}

	private int GetSelectCount(int id)
	{
		if (multipleChoiceDic.ContainsKey(id))
		{
			return multipleChoiceDic.get_Item(id);
		}
		return 0;
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	private void OnBtnUseClick()
	{
		List<uint> list = new List<uint>();
		foreach (RewardData item in rewardlist)
		{
			list.Add(item.id);
		}
		List<ItemInfo> itemDataByItemId = ModelFacade4All.GetModel<ModelItem>().GetItemDataByItemId(_itemId);
		foreach (KeyValuePair<int, int> item2 in multipleChoiceDic)
		{
			if (item2.Value > 0)
			{
				int param = list.IndexOf((uint)item2.Key);
				ModelFacade4All.GetModel<ModelItem>().Req_UseItems(itemDataByItemId.get_Item(0).guid, (ulong)item2.Value, (uint)param);
			}
		}
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemPackOptionalPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnUse.onClick.AddListener(OnBtnUseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnUse.onClick.RemoveListener(OnBtnUseClick);
	}
}
