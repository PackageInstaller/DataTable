using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class BattleMainSelectItemPanelCtrl_CallDp : IBattleMainSelectItemPanelCtrl, IResetable
{
	private uint mInteractId;

	private int mHandleState;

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
			return true;
		}
		return false;
	}

	public void Reset()
	{
		mItemListChangeCallBack = null;
		mInteractId = 0u;
		mHandleState = 0;
		mUsableIndexList.Clear();
	}

	public IBattleMainSelectItem GetItemInfoProxy()
	{
		return CommonObjectPool.Instance().GetOneObject<BattleMainSelectItem_CallDp>();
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
		if (component != null)
		{
			mHandleState = component.HandleStateId;
			InteractDpCtrlComponent component2 = entity.GetComponent<InteractDpCtrlComponent, Game>();
			if (component2 != null)
			{
				mUsableIndexList.Clear();
				mUsableIndexList.Add(component2.CtrlIndex);
				mUsableIndexList.Add(1);
				mItemListChangeCallBack(mUsableIndexList);
			}
		}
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
				selectDpCtrlReliableMsg.SelfIndex = _ctrlIndex;
				ReliableEventUtil.ClientSendReliableEvent(world, selectDpCtrlReliableMsg);
			}
		}
	}
}
