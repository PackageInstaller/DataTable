using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class DropItemBtnHudPanelController : APanelController
{
	public delegate void DropSelectItemCallBack(int _dropItemID, int _actualId, uint _itemEntityID);

	private MonoDropItemBtnHudPanelController monoData;

	private Dictionary<uint, BaseDropSelectItemInfo> mItemDic;

	private Stack<DropSelectItemInfo> mItemInfoPool;

	private Stack<DropSelectRoleBDInfo> mBDInfoPool;

	protected override void OnOpen()
	{
		base.OnOpen();
		mItemDic = new Dictionary<uint, BaseDropSelectItemInfo>();
		mItemInfoPool = new Stack<DropSelectItemInfo>();
		mBDInfoPool = new Stack<DropSelectRoleBDInfo>();
		Signals.Get<DropItemListAllSignal>().AddListener(OnDropItemFillAll);
	}

	protected override void OnClose()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Signals.Get<DropItemListAllSignal>().RemoveListener(OnDropItemFillAll);
		foreach (BaseDropSelectItemInfo value in mItemDic.Values)
		{
			value.Clear();
			UnityEngine.Object.Destroy(value);
		}
		mItemDic.Clear();
		mItemDic = null;
		Enumerator<DropSelectItemInfo> enumerator2 = mItemInfoPool.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				DropSelectItemInfo current2 = enumerator2.Current;
				current2.Clear();
				UnityEngine.Object.Destroy(current2);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		mItemInfoPool.Clear();
		mItemInfoPool = null;
		Enumerator<DropSelectRoleBDInfo> enumerator3 = mBDInfoPool.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				DropSelectRoleBDInfo current3 = enumerator3.Current;
				current3.Clear();
				UnityEngine.Object.Destroy(current3);
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		mBDInfoPool.Clear();
		mBDInfoPool = null;
		base.OnClose();
	}

	private void OnDropItemFillAll(Dictionary<uint, int> newList)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, BaseDropSelectItemInfo> item in mItemDic)
		{
			if (!newList.ContainsKey(item.Key))
			{
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			PushItem(mItemDic.get_Item(item2));
			mItemDic.Remove(item2);
		}
		foreach (KeyValuePair<uint, int> @new in newList)
		{
			if (mItemDic.ContainsKey(@new.Key))
			{
				continue;
			}
			bool flag = false;
			DropItemConfig dropItemConfig = PbConfigManager.GetTables().TbDropItemConfig.Get(@new.Value);
			if (dropItemConfig != null && dropItemConfig.DropType == EDropItemTypeEnum.SpecialBD)
			{
				flag = true;
			}
			if (flag)
			{
				if (!mItemDic.ContainsKey(@new.Key))
				{
					DropSelectRoleBDInfo value = PopBDItem(@new.Value, @new.Key);
					mItemDic.Add(@new.Key, value);
				}
			}
			else if (!mItemDic.ContainsKey(@new.Key))
			{
				DropSelectItemInfo value2 = PopItem(@new.Value, @new.Key);
				mItemDic.Add(@new.Key, value2);
			}
		}
	}

	private void OnDropItemFillAdd(int dropItemID, uint dropItemEntityID)
	{
		bool flag = false;
		DropItemConfig dropItemConfig = PbConfigManager.GetTables().TbDropItemConfig.Get(dropItemID);
		if (dropItemConfig != null && dropItemConfig.DropType == EDropItemTypeEnum.SpecialBD)
		{
			flag = true;
		}
		if (flag)
		{
			if (!mItemDic.ContainsKey(dropItemEntityID))
			{
				DropSelectRoleBDInfo value = PopBDItem(dropItemID, dropItemEntityID);
				mItemDic.Add(dropItemEntityID, value);
			}
		}
		else if (!mItemDic.ContainsKey(dropItemEntityID))
		{
			DropSelectItemInfo value2 = PopItem(dropItemID, dropItemEntityID);
			mItemDic.Add(dropItemEntityID, value2);
		}
	}

	private void OnDropItemFillRemove(int dropItemID, uint dropItemEntityID)
	{
		if (mItemDic.ContainsKey(dropItemEntityID))
		{
			PushItem(mItemDic.get_Item(dropItemEntityID));
			mItemDic.Remove(dropItemEntityID);
		}
	}

	private DropSelectItemInfo PopItem(int dropItemID, uint dropItemEntityID)
	{
		if (mItemInfoPool.Count > 0)
		{
			DropSelectItemInfo dropSelectItemInfo = mItemInfoPool.Pop();
			dropSelectItemInfo.gameObject.SetActive(value: true);
			dropSelectItemInfo.InitByDropItemID(dropItemID, dropItemEntityID, SelectItem);
			return dropSelectItemInfo;
		}
		DropSelectItemInfo component = AssetFacade4Battle.InstantiateGameObject("BattleDropPickBtnItem", monoData.transformRoot).GetComponent<DropSelectItemInfo>();
		if (component != null)
		{
			component.InitByDropItemID(dropItemID, dropItemEntityID, SelectItem);
		}
		return component;
	}

	private DropSelectRoleBDInfo PopBDItem(int dropItemID, uint dropItemEntityID)
	{
		if (mBDInfoPool.Count > 0)
		{
			DropSelectRoleBDInfo dropSelectRoleBDInfo = mBDInfoPool.Pop();
			dropSelectRoleBDInfo.gameObject.SetActive(value: true);
			dropSelectRoleBDInfo.InitByDropItemID(dropItemID, dropItemEntityID, SelectItem);
			return dropSelectRoleBDInfo;
		}
		DropSelectRoleBDInfo component = AssetFacade4Battle.InstantiateGameObject("BattleDropBDPickBtnItem", monoData.transformRoot).GetComponent<DropSelectRoleBDInfo>();
		if (component != null)
		{
			component.InitByDropItemID(dropItemID, dropItemEntityID, SelectItem);
		}
		return component;
	}

	private void PushItem(BaseDropSelectItemInfo _item)
	{
		_item.gameObject.SetActive(value: false);
		_item.Clear();
		if (_item.GetDropItemType() == EDropItemTypeEnum.SpecialBD)
		{
			mBDInfoPool.Push(_item as DropSelectRoleBDInfo);
		}
		else
		{
			mItemInfoPool.Push(_item as DropSelectItemInfo);
		}
	}

	private void SelectItem(int _dropItemID, int _actualId, uint _itemEntityID)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			uint? num = PawnUtil.LocalRoleEntity(world)?.ID;
			if (num.HasValue)
			{
				InteractUtils.SelectDropItem(world, num.Value, _itemEntityID);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDropItemBtnHudPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
