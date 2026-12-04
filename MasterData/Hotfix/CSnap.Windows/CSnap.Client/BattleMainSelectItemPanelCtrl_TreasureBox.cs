using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class BattleMainSelectItemPanelCtrl_TreasureBox : IBattleMainSelectItemPanelCtrl, IResetable
{
	private uint mInteractId;

	private int mHandleState;

	private OnInteractBtnHudPanelItemListChange mItemListChangeCallBack;

	public void OnOpen(InteractBtnHudOpenParam _openParam, OnInteractBtnHudPanelItemListChange _itemListChangeCallBack)
	{
		mItemListChangeCallBack = _itemListChangeCallBack;
		Signals.Get<InteractFillItemChangeSignal>().AddListener(OnInteractFillItemChange);
	}

	public void OnClose()
	{
		Reset();
	}

	public void OnUpdate()
	{
	}

	public void Reset()
	{
		Signals.Get<InteractFillItemChangeSignal>().RemoveListener(OnInteractFillItemChange);
		mItemListChangeCallBack = null;
		mInteractId = 0u;
		mHandleState = 0;
	}

	public IBattleMainSelectItem GetItemInfoProxy()
	{
		return CommonObjectPool.Instance().GetOneObject<BattleMainSelectItem_TreasureBox>();
	}

	private void OnInteractFillItemChange(uint _interactId)
	{
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetEntity(_interactId);
		if (entity != null)
		{
			InteractHandleStateComponent component = entity.GetComponent<InteractHandleStateComponent, Game>();
			if (component != null)
			{
				mInteractId = _interactId;
				mHandleState = component.HandleStateId;
				mItemListChangeCallBack(component.FillItemList);
			}
		}
	}

	public void SelectItem(int _itemId, int _num)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			uint? num = PawnUtil.LocalRoleEntity(world)?.ID;
			if (num.HasValue)
			{
				InteractUtils.SelectItemFromTreasureBox(world, num.Value, mInteractId, mHandleState, _itemId, _num);
			}
		}
	}
}
