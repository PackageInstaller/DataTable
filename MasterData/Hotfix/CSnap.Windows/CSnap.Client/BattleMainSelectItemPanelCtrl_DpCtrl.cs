using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BattleMainSelectItemPanelCtrl_DpCtrl : IBattleMainSelectItemPanelCtrl, IResetable
{
	private uint mInteractId;

	private int mHandleState;

	private int mSelfIndex;

	private VersionList<int> mUsableIndexList = new VersionList<int>();

	private OnInteractBtnHudPanelItemListChange mItemListChangeCallBack;

	public void OnOpen(InteractBtnHudOpenParam _openParam, OnInteractBtnHudPanelItemListChange _itemListChangeCallBack)
	{
		mItemListChangeCallBack = _itemListChangeCallBack;
		OnInteractFillItemChange(_openParam.EntityId);
	}

	public void OnClose()
	{
		Reset();
	}

	public void OnUpdate()
	{
		if (CheckClose())
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("InteractBtnHudPanelController");
		}
	}

	private bool CheckClose()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return true;
		}
		Entity entity = world.GetEntity(mInteractId);
		if (entity == null || entity.HasTag(17))
		{
			return true;
		}
		InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent, Game>();
		if (component == null)
		{
			return true;
		}
		if (component.HandleStateId != mHandleState)
		{
			Debug.Log($"DpCtrl state 不一样  当前:{component.HandleStateId} mHandleState : {mHandleState}");
			return true;
		}
		BoundaryListenerComponent component2 = entity.GetComponent<BoundaryListenerComponent, Game>();
		if (component2 == null)
		{
			return true;
		}
		uint? num = PawnUtil.LocalRoleEntity(world)?.ID;
		if (!num.HasValue)
		{
			return true;
		}
		if (!component2.CheckInBoundary(num.Value))
		{
			Debug.Log($"DpCtrl 不在范围内  mInteractId:{mInteractId} mHandleState : {mHandleState}");
			return true;
		}
		return false;
	}

	public void Reset()
	{
		mItemListChangeCallBack = null;
		mInteractId = 0u;
		mHandleState = 0;
		mSelfIndex = 0;
		mUsableIndexList.Clear();
	}

	public IBattleMainSelectItem GetItemInfoProxy()
	{
		return CommonObjectPool.Instance().GetOneObject<BattleMainSelectItem_DpCtrl>();
	}

	private void OnInteractFillItemChange(uint _interactId)
	{
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(_interactId);
		if (entity == null)
		{
			return;
		}
		mInteractId = _interactId;
		InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent, Game>();
		if (component == null)
		{
			return;
		}
		mHandleState = component.HandleStateId;
		InteractDpCtrlComponent component2 = entity.GetComponent<InteractDpCtrlComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		mSelfIndex = component2.CtrlIndex;
		mUsableIndexList.Clear();
		foreach (int allCtrlIndex in component2.AllCtrlIndexList)
		{
			if (mSelfIndex != allCtrlIndex)
			{
				mUsableIndexList.Add(allCtrlIndex);
				mUsableIndexList.Add(1);
			}
		}
		mItemListChangeCallBack(mUsableIndexList);
	}

	public void SelectItem(int _ctrlIndex, int _num)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			uint? num = PawnUtil.LocalRoleEntity(world)?.ID;
			if (num.HasValue)
			{
				SelectDpCtrlReliableMsg selectDpCtrlReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<SelectDpCtrlReliableMsg>.Index) as SelectDpCtrlReliableMsg;
				selectDpCtrlReliableMsg.RequestFrame = world.CommandFrame;
				selectDpCtrlReliableMsg.HandleStateId = mHandleState;
				selectDpCtrlReliableMsg.InteractEntityId = mInteractId;
				selectDpCtrlReliableMsg.HandlingCollectorId = num.Value;
				selectDpCtrlReliableMsg.CtrlIndex = _ctrlIndex;
				selectDpCtrlReliableMsg.SelfIndex = mSelfIndex;
				ReliableEventUtil.ClientSendReliableEvent(world, selectDpCtrlReliableMsg);
			}
		}
	}
}
