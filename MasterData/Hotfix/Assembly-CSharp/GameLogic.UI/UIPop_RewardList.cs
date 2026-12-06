using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_RewardList : UIBase
{
	private static readonly float DELAY_TIME = 0.15f;

	private static readonly float START_TIME = 0.3f;

	public Transform trans_addTo_Middle;

	public Transform trans_addTo_Left;

	public UIGrid grid_addTo_Middle;

	public UIGrid grid_addTo_Left;

	public Transform trans_rewardListItem;

	[Header("多倍掉落")]
	public GameObject uiObj_dungeonDrop;

	public UILabel label_dungeonDropNum;

	private Transform uiTrans_addTo;

	private UIGrid grid_addTo;

	private Action _finishAction;

	private List<UIComponent_RewardListItem> _listComponent = new List<UIComponent_RewardListItem>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CreateRewardList>(Callback_CreateRewardList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SetFinishAction>(Callback_SetFinishAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RewardList_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CreateRewardList>(Callback_CreateRewardList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SetFinishAction>(Callback_SetFinishAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RewardList_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
	}

	public void CB_Close()
	{
		ClearComponent();
		closeMe();
	}

	private void Callback_SetFinishAction(Action action)
	{
		_finishAction = action;
	}

	public override void CloseAnimCompleted()
	{
		base.CloseAnimCompleted();
		_finishAction?.Invoke();
	}

	private void Callback_CreateRewardList(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem, bool isMerge = true)
	{
		ClearComponent();
		List<ProtoData_Item> list = ConvertShardBuddyItem(ConvertPlayerPiece(listCommonItem));
		List<ProtoData_Item> listFirstItem2 = ConvertShardBuddyItem(ConvertPlayerPiece(listFirstItem));
		List<ProtoData_Item> listExtraItem2 = ConvertShardBuddyItem(ConvertPlayerPiece(listExtraItem));
		if (isMerge)
		{
			list = MergeSameItem(list);
			listFirstItem2 = MergeSameItem(listFirstItem);
			listExtraItem2 = MergeSameItem(listExtraItem);
		}
		InitRewardItemParent(list, listFirstItem2, listExtraItem2);
		UpdateUI(list, listFirstItem2, listExtraItem2);
		PlayShowAnim();
	}

	private void UpdateUI(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem)
	{
		if (listFirstItem != null)
		{
			for (int i = 0; i < listFirstItem.Count; i++)
			{
				if (listFirstItem.get_Item(i) != null)
				{
					CompItemData compData = new CompItemData(listFirstItem.get_Item(i));
					CreateComponent(compData, EnumRewarType.First);
				}
			}
		}
		if (listExtraItem != null)
		{
			for (int j = 0; j < listExtraItem.Count; j++)
			{
				if (listExtraItem.get_Item(j) != null)
				{
					CompItemData compData2 = new CompItemData(listExtraItem.get_Item(j));
					UIComponent_RewardListItem uIComponent_RewardListItem = CreateComponent(compData2, EnumRewarType.Extra);
					if (uIComponent_RewardListItem != null)
					{
						uIComponent_RewardListItem.RefreshExtra(extra: true);
					}
				}
			}
		}
		if (listCommonItem == null)
		{
			return;
		}
		for (int k = 0; k < listCommonItem.Count; k++)
		{
			if (listCommonItem.get_Item(k) != null)
			{
				CompItemData compData3 = new CompItemData(listCommonItem.get_Item(k));
				CreateComponent(compData3, EnumRewarType.Common);
			}
		}
	}

	private UIComponent_RewardListItem CreateComponent(CompItemData compData, EnumRewarType type)
	{
		if (!compData.Valid())
		{
			return null;
		}
		Transform transform = GLMisc.Clone(trans_rewardListItem, uiTrans_addTo, _listComponent.Count + "(" + compData.Item.ID + ")");
		if (transform == null)
		{
			return null;
		}
		UIComponent_RewardListItem component = transform.GetComponent<UIComponent_RewardListItem>();
		if (component == null)
		{
			return null;
		}
		component.RefreshData(compData, (int)type);
		component.SetVisible(enabled: false);
		grid_addTo.Reposition();
		_listComponent.Add(component);
		return component;
	}

	private void PlayShowAnim()
	{
		if (_listComponent == null)
		{
			return;
		}
		for (int i = 0; i < _listComponent.Count; i++)
		{
			int index = i;
			DelayInvoke(START_TIME + (float)index * DELAY_TIME, () =>
			{
				if (index < _listComponent.Count)
				{
					_listComponent.get_Item(index).PlayShowAnim();
					CUWwiseEvent component = _listComponent.get_Item(index).GetComponent<CUWwiseEvent>();
					if (component != null)
					{
						component.Play();
					}
				}
			});
		}
	}

	private void CallBack_RefreshDungeonDrop(string text)
	{
		if (!text.IsNullOrEmpty())
		{
			GLMisc.SetActive(uiObj_dungeonDrop, in_enable: true);
			GLMisc.SetText(label_dungeonDropNum, text);
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonDrop, in_enable: false);
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.SetActive(_listComponent.get_Item(i), in_enable: false);
			UnityEngine.Object.Destroy(_listComponent.get_Item(i).gameObject);
		}
		_listComponent.Clear();
	}

	private void InitRewardItemParent(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem)
	{
		int num = 0;
		if (listCommonItem != null)
		{
			num += listCommonItem.Count;
		}
		if (listFirstItem != null)
		{
			num += listFirstItem.Count;
		}
		if (listExtraItem != null)
		{
			num += listExtraItem.Count;
		}
		if (num <= 4)
		{
			uiTrans_addTo = trans_addTo_Middle;
			grid_addTo = grid_addTo_Middle;
		}
		else
		{
			uiTrans_addTo = trans_addTo_Left;
			grid_addTo = grid_addTo_Left;
		}
	}

	private List<ProtoData_Item> MergeSameItem(List<ProtoData_Item> itemList)
	{
		if (itemList != null)
		{
			Dictionary<int, ProtoData_Item> dictionary = new Dictionary<int, ProtoData_Item>();
			List<ProtoData_Item> list = new List<ProtoData_Item>();
			for (int i = 0; i < itemList.Count; i++)
			{
				ProtoData_Item protoData_Item = itemList.get_Item(i);
				if (protoData_Item == null || protoData_Item.Csv == null)
				{
					continue;
				}
				if (protoData_Item.Csv.overlap > 1)
				{
					if (!dictionary.ContainsKey(protoData_Item.cItemId))
					{
						dictionary.Add(protoData_Item.cItemId, protoData_Item);
					}
					else
					{
						dictionary.get_Item(protoData_Item.cItemId).itemNum += protoData_Item.itemNum;
					}
				}
				else
				{
					list.Add(protoData_Item);
				}
			}
			{
				foreach (KeyValuePair<int, ProtoData_Item> item in dictionary)
				{
					list.Add(item.Value);
				}
				return list;
			}
		}
		return null;
	}

	private List<ProtoData_Item> ConvertPlayerPiece(List<ProtoData_Item> listItem)
	{
		if (listItem == null)
		{
			return null;
		}
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).Csv != null)
			{
				GameData_Item csv = listItem.get_Item(i).Csv;
				if (csv == null)
				{
					continue;
				}
				if (csv.itemType == 14)
				{
					GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(csv.ID);
					if (data == null)
					{
						continue;
					}
					_ = data.value;
					if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.CheckBuddyItemIsConvertPiece(listItem.get_Item(i)))
					{
						string[] array = data.ext1.Split(';');
						int in_csvId = Convert.ToInt32(array[0]);
						int num = Convert.ToInt32(array[1]);
						list.Add(new ProtoData_Item(in_csvId, num * listItem.get_Item(i).itemNum));
						continue;
					}
				}
			}
			list.Add(listItem.get_Item(i));
		}
		return list;
	}

	private List<ProtoData_Item> ConvertShardBuddyItem(List<ProtoData_Item> listItem)
	{
		if (listItem == null)
		{
			return null;
		}
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).Csv != null)
			{
				GameData_Item csv = listItem.get_Item(i).Csv;
				if (csv == null)
				{
					continue;
				}
				if (csv.itemType == 33)
				{
					int shardBuddyConvertNum = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetShardBuddyConvertNum(csv.ID);
					if (shardBuddyConvertNum <= 0)
					{
						list.Add(listItem.get_Item(i));
						continue;
					}
					List<ItemData> itemUseRewardShow = DataMisc.GetItemUseRewardShow(csv.ID);
					if (itemUseRewardShow.Count <= 0)
					{
						list.Add(listItem.get_Item(i));
						continue;
					}
					int itemId = itemUseRewardShow.get_Item(0).itemId;
					int itemNum = itemUseRewardShow.get_Item(0).itemNum;
					if (shardBuddyConvertNum == listItem.get_Item(i).itemNum)
					{
						list.Add(new ProtoData_Item(itemId, itemNum * shardBuddyConvertNum));
						continue;
					}
					list.Add(new ProtoData_Item(itemId, itemNum * shardBuddyConvertNum));
					list.Add(new ProtoData_Item(csv.ID, Mathf.Max(0, listItem.get_Item(i).itemNum - shardBuddyConvertNum)));
					continue;
				}
			}
			list.Add(listItem.get_Item(i));
		}
		return list;
	}

	private int SortItemList(ProtoData_Item x, ProtoData_Item y)
	{
		int sortValue = GetSortValue(x);
		int sortValue2 = GetSortValue(y);
		if (sortValue == sortValue2)
		{
			return (int)(x.itemId - y.itemId);
		}
		return sortValue2 - sortValue;
	}

	private int GetSortValue(ProtoData_Item itemData)
	{
		int num = 0;
		if (itemData != null && itemData.Csv != null)
		{
			if (itemData.Csv.itemType == 14)
			{
				num += 100000;
			}
			else if (itemData.Csv.itemType == 102)
			{
				num += 1000;
			}
			num += itemData.Csv.rare * 10;
		}
		return num;
	}
}
