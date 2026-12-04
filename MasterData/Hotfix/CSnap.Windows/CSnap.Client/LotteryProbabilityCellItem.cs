#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryProbabilityCellItem : AUILoopCell
{
	[SerializeField]
	private ItemLabelItemView _labelItem;

	private MonoLotteryProbabilityCellItem _monoData;

	private ModelLottery _modelLottery;

	private int _configID;

	private int _itemId;

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_1.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_2.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_3.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_Item_QualityBg_4.png"
	};

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLotteryProbabilityCellItem>();
		}
		if (_modelLottery == null)
		{
			_modelLottery = ModelFacade4Lobby.GetModel<ModelLottery>();
		}
		GetComponent<UIButton>().onClick.AddListener(ClickEvent);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		GetComponent<UIButton>().onClick.RemoveListener(ClickEvent);
	}

	private void ClickEvent()
	{
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, 0L, transform);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		LotteryProbabilityCellData lotteryProbabilityCellData = (LotteryProbabilityCellData)dataList.get_Item(index);
		_configID = lotteryProbabilityCellData.id;
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_configID);
		int[] obj = lotteryTable.RewardPool[lotteryProbabilityCellData.Index];
		int num = obj[0];
		int num2 = obj[1];
		_itemId = num;
		int num3 = obj[2];
		if (_modelLottery.IsReceived(_configID, lotteryProbabilityCellData.Index) && lotteryTable.Typ != 3)
		{
			num3 = 0;
		}
		bool active = ModelFacade4All.GetModel<ModelItem>().CheckHaveImportantItem(lotteryTable.RewardPool[index][0]);
		_monoData.goReceived.SetActive(active);
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("itemBase is null id:" + num);
			return;
		}
		if (num2 <= 1)
		{
			_monoData.txtName.SetTBText(itemsBase.Name);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
			string text = value + "×" + IntToStringCache.ToStringCached(num2);
			_monoData.txtName.SetText(text);
		}
		Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(BGQUALITYImage[itemsBase.Quality]);
		ResourceItem resourceItem = new ResourceItem(_itemId);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		if (texture != null)
		{
			_monoData.imgBg.texture = texture;
		}
		UIUtils.SetImageAsync(itemsBase.Icon, _monoData.imgIcon);
		if (num3 <= 0)
		{
			_monoData.txtProbability.SetTBText(506);
			return;
		}
		float num4 = (float)num3 / (float)GetAllProbability();
		string text2;
		if (num4 % 1f == 0f)
		{
			text2 = num4.ToString("P0");
		}
		else
		{
			int num5 = Mathf.Min(2, CountDecimalPlaces(num4 * 100f));
			text2 = num4.ToString($"P{num5}");
		}
		_monoData.txtProbability.SetText(text2);
	}

	private int CountDecimalPlaces(float value)
	{
		string text = value.ToString("F10").TrimEnd('0');
		int num = text.IndexOf('.');
		if (num != -1)
		{
			return text.Length - num - 1;
		}
		return 0;
	}

	private int GetAllProbability()
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_configID);
		int[][] rewardPool = lotteryTable.RewardPool;
		int num = 0;
		for (int i = 0; i < rewardPool.Length; i++)
		{
			if (lotteryTable.Typ == 3)
			{
				num += rewardPool[i][2];
			}
			else if (!_modelLottery.IsReceived(_configID, i))
			{
				num += rewardPool[i][2];
			}
		}
		return num;
	}
}
