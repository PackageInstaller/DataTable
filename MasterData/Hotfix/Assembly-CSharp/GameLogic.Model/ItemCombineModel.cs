using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.Model;

public class ItemCombineModel : IDataModel
{
	private bool _custom;

	public const int MAX_NUN = 999;

	private int _currSelectTimes;

	private GameData_ItemCombine _itemCombineData;

	private VecInt2[] _sureCostItems;

	private VecInt2[] _extraCostItems;

	private List<VecInt2> _showCostItemList = new List<VecInt2>();

	public int CurrentEntry { get; set; }

	public bool Custom
	{
		get
		{
			return _custom;
		}
		set
		{
			CurrentEntry = 0;
			_custom = value;
			UpdateShowCostItem();
			Singleton<SignalManager>.Get().Find<Signal_ItemCombineCostChanged>()?.Invoke();
		}
	}

	public bool Valid => _itemCombineData != null;

	public GameData_ItemCombine ItemCombineData => _itemCombineData;

	public VecInt2[] SureCostItems => _sureCostItems;

	public List<VecInt2> ShowCostItemList => _showCostItemList;

	public int MaxGlodEnoughNum
	{
		get
		{
			if (_itemCombineData.use_gold <= 0)
			{
				return 999;
			}
			return _itemCombineData.GoldNum / _itemCombineData.use_gold;
		}
	}

	public int MaxItemEnoughNum
	{
		get
		{
			if (!CostItemFull)
			{
				return 0;
			}
			int num = 999;
			foreach (VecInt2 showCostItem in _showCostItemList)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(showCostItem.x);
				num = ((showCostItem.y != 0) ? Math.Min(data.ItemNum / showCostItem.y, num) : 999);
			}
			return num;
		}
	}

	public bool CostItemFull
	{
		get
		{
			VecInt2[] sureCostItems = _sureCostItems;
			for (int i = 0; i < sureCostItems.Length; i++)
			{
				if (sureCostItems[i].x == 0)
				{
					return false;
				}
			}
			return true;
		}
	}

	public int MaxSyntheticNum => Math.Min(MaxGlodEnoughNum, MaxItemEnoughNum);

	public int CurrSelectTimes
	{
		get
		{
			return _currSelectTimes;
		}
		set
		{
			int num = 1;
			int max = Math.Max(num, MaxSyntheticNum);
			_currSelectTimes = Math.Clamp(value, num, max);
			Singleton<SignalManager>.Get().Find<Signal_ItemCombineNumChanged>()?.Invoke();
		}
	}

	public void InitData(int id)
	{
		CurrentEntry = 0;
		_custom = false;
		if (_itemCombineData == null || id != _itemCombineData.ID)
		{
			_itemCombineData = Singleton<DataHub>.Get().GetData<GameData_ItemCombine>(id);
			if (_itemCombineData.NeedNum == _itemCombineData.UseItems.Count)
			{
				_sureCostItems = _itemCombineData.UseItems.ToArray();
			}
			else
			{
				_sureCostItems = new VecInt2[_itemCombineData.NeedNum];
			}
			GameData_ItemCombineEx data = Singleton<DataHub>.Get().GetData<GameData_ItemCombineEx>(id);
			if (data != null)
			{
				_extraCostItems = ((data.ExtraItems != null) ? data.ExtraItems.ToArray() : null);
			}
			UpdateShowCostItem();
		}
	}

	public void SetSureCostItem(VecInt2[] items)
	{
		if (items.Length != _itemCombineData.NeedNum)
		{
			Debug.LogError($"items.Length:{items.Length} != need_num:{_itemCombineData.NeedNum}");
			return;
		}
		_sureCostItems = items;
		UpdateShowCostItem();
		Singleton<SignalManager>.Get().Find<Signal_ItemCombineCostChanged>()?.Invoke();
	}

	public void AutoSetCostItem()
	{
		int num = 0;
		List<VecInt2> list = new List<VecInt2>();
		foreach (VecInt2 useItem in _itemCombineData.UseItems)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(useItem.x);
			if (data.ItemNum >= useItem.y)
			{
				list.Add(useItem);
				num += data.ItemNum / useItem.y;
			}
		}
		if (num < ItemCombineData.NeedNum)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SyntheticTip3"));
			return;
		}
		list.Sort((VecInt2 a, VecInt2 b) =>
		{
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(a.x);
			return Singleton<DataHub>.Get().GetData<GameData_Item>(b.x).ItemNum.CompareTo(data2.ItemNum);
		});
		int num2 = 0;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			int num4 = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(num3).x).ItemNum / list.get_Item(num3).y;
			for (int num5 = 0; num5 < num4; num5++)
			{
				if (num2 < SureCostItems.Length)
				{
					SureCostItems[num2] = list.get_Item(num3);
					num2++;
					if (num2 == SureCostItems.Length)
					{
						break;
					}
				}
			}
			if (num2 == SureCostItems.Length)
			{
				break;
			}
		}
		UpdateShowCostItem();
		Singleton<SignalManager>.Get().Find<Signal_ItemCombineCostChanged>()?.Invoke();
	}

	private void UpdateShowCostItem()
	{
		_showCostItemList.Clear();
		for (int i = 0; i < _sureCostItems.Length; i++)
		{
			VecInt2 item = _sureCostItems[i];
			bool flag = false;
			for (int j = 0; j < _showCostItemList.Count; j++)
			{
				VecInt2 value = _showCostItemList.get_Item(j);
				if (item.x != 0 && value.x == item.x)
				{
					flag = true;
					value.y += item.y;
					_showCostItemList.set_Item(j, value);
					break;
				}
			}
			if (!flag)
			{
				_showCostItemList.Add(item);
			}
		}
		if (!Custom || _extraCostItems == null)
		{
			return;
		}
		for (int k = 0; k < _extraCostItems.Length; k++)
		{
			VecInt2 item2 = _extraCostItems[k];
			bool flag2 = false;
			for (int l = 0; l < _showCostItemList.Count; l++)
			{
				VecInt2 value2 = _showCostItemList.get_Item(l);
				if (item2.x != 0 && value2.x == item2.x)
				{
					flag2 = true;
					value2.y += item2.y;
					_showCostItemList.set_Item(l, value2);
					break;
				}
			}
			if (!flag2)
			{
				_showCostItemList.Add(item2);
			}
		}
	}

	public void Proto_Synthetic(Action callback)
	{
		if (ItemCombineData.Flag == CombineType.Replace)
		{
			List<VecInt2> list = new List<VecInt2>();
			for (int i = 0; i < ShowCostItemList.Count; i++)
			{
				list.Add(new VecInt2(ShowCostItemList.get_Item(i).x, ShowCostItemList.get_Item(i).y * CurrSelectTimes));
			}
			string url = Proto_ItemCombineSelect__combine.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ItemCombineSelect__combine proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.usedItemList);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(proto.DATA.addItemList);
					CurrSelectTimes = 1;
					if (MaxItemEnoughNum == 0)
					{
						SetSureCostItem(new VecInt2[ItemCombineData.NeedNum]);
					}
					Singleton<SignalManager>.Get().Find<Signal_ItemCombineSyntheticChanged>()?.Invoke();
					callback?.Invoke();
				}
			}, _itemCombineData.ID, list);
			return;
		}
		if (ItemCombineData.Flag == CombineType.Suit)
		{
			string url2 = Proto_ItemCombine__suitCombine.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url2, (Proto_ItemCombine__suitCombine proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.usedItemList);
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(proto.DATA.addItemList);
					callback?.Invoke();
					Singleton<SignalManager>.Get().Find<Signal_ItemCombineSyntheticChanged>()?.Invoke();
					CurrSelectTimes = 1;
					Singleton<SignalManager>.Get().Find<Signal_ItemCombine_CombineSuccess>()?.Invoke();
				}
			}, _itemCombineData.ID, CurrSelectTimes, CurrentEntry);
			return;
		}
		string url3 = Proto_ItemCombine__combine.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url3, (Proto_ItemCombine__combine proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.usedItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(proto.DATA.addItemList);
				callback?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_ItemCombineSyntheticChanged>()?.Invoke();
				CurrSelectTimes = 1;
			}
		}, _itemCombineData.ID, CurrSelectTimes);
	}

	public void Dispose()
	{
	}

	public void Reset()
	{
	}
}
