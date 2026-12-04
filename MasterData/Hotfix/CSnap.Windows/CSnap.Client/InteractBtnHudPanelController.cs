using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Entitas;

namespace CSnap.Client;

public class InteractBtnHudPanelController : APanelController
{
	private static string mItemPath = "";

	private MonoInteractBtnHudPanelController monoData;

	private Dictionary<int, InteractSelectItemInfo> mItemDic;

	private HashSet<int> mCheckSet;

	private Stack<InteractSelectItemInfo> mItemInfoPool;

	private IBattleMainSelectItemPanelCtrl mProxy;

	protected override void OnOpen()
	{
		base.OnOpen();
		mItemDic = new Dictionary<int, InteractSelectItemInfo>();
		mCheckSet = new HashSet<int>();
		mItemInfoPool = new Stack<InteractSelectItemInfo>();
		InteractBtnHudOpenParam interactBtnHudOpenParam = (InteractBtnHudOpenParam)Data;
		if (interactBtnHudOpenParam == null)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
			return;
		}
		InitControllerProxy(interactBtnHudOpenParam.DataType);
		if (mProxy == null)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
			return;
		}
		mProxy.OnOpen(interactBtnHudOpenParam, OnItemListChange);
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		if (mProxy != null)
		{
			mProxy.OnClose();
			IResetable obj = mProxy as IResetable;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			mProxy = null;
		}
		foreach (InteractSelectItemInfo value in mItemDic.Values)
		{
			PushItem(value);
		}
		mItemDic.Clear();
		mItemDic = null;
		mCheckSet.Clear();
		mCheckSet = null;
		mItemInfoPool.Clear();
		mItemInfoPool = null;
		base.OnClose();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		mProxy?.OnUpdate();
	}

	private void InitControllerProxy(EInteractBtnHudDataType _openType)
	{
		switch (_openType)
		{
		case EInteractBtnHudDataType.TreasureBox:
			mProxy = CommonObjectPool.Instance().GetOneObject<BattleMainSelectItemPanelCtrl_TreasureBox>();
			break;
		case EInteractBtnHudDataType.DriftPlatformCtrl:
			mProxy = CommonObjectPool.Instance().GetOneObject<BattleMainSelectItemPanelCtrl_DpCtrl>();
			break;
		case EInteractBtnHudDataType.DriftPlatformCall:
			mProxy = CommonObjectPool.Instance().GetOneObject<BattleMainSelectItemPanelCtrl_CallDp>();
			break;
		}
	}

	private void OnItemListChange(VersionList<int> _itemList)
	{
		mCheckSet.Clear();
		for (int i = 0; i < _itemList.Count; i += 2)
		{
			if (_itemList.get_Item(i + 1) > 0)
			{
				mCheckSet.Add(_itemList.get_Item(i));
			}
		}
		List<InteractSelectItemInfo> list = CollectionPool<List<InteractSelectItemInfo>, InteractSelectItemInfo>.Get();
		foreach (KeyValuePair<int, InteractSelectItemInfo> item in mItemDic)
		{
			if (!mCheckSet.Contains(item.Key))
			{
				list.Add(item.Value);
			}
			else
			{
				mCheckSet.Remove(item.Key);
			}
		}
		foreach (InteractSelectItemInfo item2 in list)
		{
			RemoveItem(item2);
		}
		CollectionPool<List<InteractSelectItemInfo>, InteractSelectItemInfo>.Release(list);
		foreach (int item3 in mCheckSet)
		{
			AddItem(item3);
		}
	}

	private void AddItem(int _itemId)
	{
		if (!mItemDic.ContainsKey(_itemId))
		{
			InteractSelectItemInfo interactSelectItemInfo = PopItem();
			if (!interactSelectItemInfo.Init(_itemId, mProxy.GetItemInfoProxy(), mProxy.SelectItem))
			{
				PushItem(interactSelectItemInfo);
			}
			else
			{
				mItemDic.Add(_itemId, interactSelectItemInfo);
			}
		}
	}

	private void RemoveItem(InteractSelectItemInfo _itemInfo)
	{
		if (!(null == _itemInfo))
		{
			mItemDic.Remove(_itemInfo.GetId());
			PushItem(_itemInfo);
		}
	}

	private InteractSelectItemInfo PopItem()
	{
		if (mItemInfoPool.Count > 0)
		{
			return mItemInfoPool.Pop();
		}
		return AssetFacade4Battle.InstantiateGameObject("BattleInteractBtnItem", monoData.transformRoot).GetComponent<InteractSelectItemInfo>();
	}

	private void PushItem(InteractSelectItemInfo _item)
	{
		mItemInfoPool.Push(_item);
		IResetable obj = _item.GetProxy() as IResetable;
		if (obj != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		_item.Clear();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoInteractBtnHudPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
