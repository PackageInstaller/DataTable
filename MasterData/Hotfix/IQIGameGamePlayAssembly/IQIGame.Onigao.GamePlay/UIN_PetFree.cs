using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetFree : UIBaseNode
{
	protected class UIB_UIN_PetFree
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnSure { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnSure", out var value2);
			btnSure = value2;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value3);
			commonItem = value3;
		}
	}

	private List<Pet> _petList;

	private Action _onFreeSuccess;

	private ListScrollAdapter<UIN_OneItem> _itemList;

	private List<RawItemData> _showItems;

	private const int REWARD_ITEM_PAIR_SIZE = 2;

	protected UIB_UIN_PetFree ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetFree();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_itemList = InitListScroll<UIN_OneItem>(ui.commonItem, OnLoopItemChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_petList = null;
		_onFreeSuccess = null;
		if (_showItems != null)
		{
			ListPool<RawItemData>.Put(_showItems);
			_showItems = null;
		}
	}

	protected override void AddUGUIListener()
	{
		ui.btnCancel.AddClickEvent(OnClickCancel);
		ui.btnSure.AddClickEvent(OnClickSure);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(List<Pet> petList)
	{
		Show(petList, null);
	}

	public void Show(List<Pet> petList, Action onFreeSuccess)
	{
		_petList = petList;
		_onFreeSuccess = onFreeSuccess;
		Show();
		ShowCostInfo();
	}

	private void OnLoopItemChanged(UIN_OneItem cell, int index)
	{
		RawItemData rawItemData = _showItems.get_Item(index);
		cell.Show(rawItemData.cid, rawItemData.num);
	}

	private void OnClickSure()
	{
		FreePet().Forget();
	}

	private void OnClickCancel()
	{
		ExecuteHide();
	}

	private async UniTaskVoid FreePet()
	{
		foreach (Pet pet in _petList)
		{
			if (pet.isLock)
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFree).Forget();
				return;
			}
			if (pet.currWearer != null)
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFreeWorn).Forget();
				return;
			}
		}
		List<long> petIds = ListPool<long>.Get();
		try
		{
			List<Pet> pets = ListPool<Pet>.Get();
			pets.Clear();
			foreach (Pet pet2 in _petList)
			{
				petIds.Add(pet2.id);
				pets.Add(pet2);
			}
			CNetPet.FreeResultData freeResultData = await PetModule.NetCore.CS_free(petIds);
			if (freeResultData.IsSuccess)
			{
				foreach (Pet item in pets)
				{
					_petList.Remove(item);
				}
				NoticeModule.ShowUIItemGet(freeResultData.getItems);
				MsgDispatcher.Broadcast(MsgEventType.PetListChange);
				Action onFreeSuccess = _onFreeSuccess;
				ExecuteHide();
				onFreeSuccess?.Invoke();
			}
			ListPool<Pet>.Put(pets);
		}
		finally
		{
			ListPool<long>.Put(petIds);
		}
	}

	private void ShowCostInfo()
	{
		int petExpItemCid = TableCenter.global.PetExpItemCid;
		int num = 0;
		Dictionary<int, RawItemData> dictionary = DictionaryPool<int, RawItemData>.Get();
		dictionary.Clear();
		foreach (Pet pet in _petList)
		{
			for (int i = 0; i < pet.cfgData.ReleaseReward.Count; i += 2)
			{
				int num2 = pet.cfgData.ReleaseReward.get_Item(i);
				int num3 = pet.cfgData.ReleaseReward.get_Item(i + 1);
				if (dictionary.TryGetValue(num2, out var value))
				{
					value.num += num3;
				}
				else
				{
					dictionary.Add(num2, new RawItemData(num2, num3));
				}
			}
			num += TableCenter.petLevel.Get(pet.level).ReturnEXP;
		}
		if (petExpItemCid > 0)
		{
			if (dictionary.TryGetValue(petExpItemCid, out var value2))
			{
				value2.num += num;
			}
			else
			{
				dictionary.Add(petExpItemCid, new RawItemData(petExpItemCid, num));
			}
		}
		_showItems = ListPool<RawItemData>.Get();
		_showItems.Clear();
		_showItems.AddRange(dictionary.Values);
		_itemList.RefillCells(_showItems.Count);
		DictionaryPool<int, RawItemData>.Put(dictionary);
	}

	private void ExecuteHide()
	{
		Hide();
	}
}
