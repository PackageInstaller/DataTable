using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeExchangeSellBoxItem : UIModule
{
	protected const string BASIC_ITEM = "basicItem";

	protected const string REMOVE_ONCLICK = "removeOnclick";

	protected const string ACTIVE_EMPTY = "activeEmpty";

	protected const string ACTIVE_BASIC = "activeBasic";

	protected const string ACTIVE_REMOVE = "activeRemove";

	protected UIBindingBinderWrap<CellBasicItem> m_basicItem;

	protected LButtonBinderWrap<UnityAction> m_removeOnclick;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected GameObjectBinderWrapBool m_activeBasic;

	protected GameObjectBinderWrapBool m_activeRemove;

	protected const string ANIMATION = "animation";

	protected Animation m_animation;

	private bool isEmpty = true;

	private HomeExchangeBoxItemData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_basicItem = new UIBindingBinderWrap<CellBasicItem>("basicItem", bind, this);
		m_removeOnclick = new LButtonBinderWrap<UnityAction>("removeOnclick", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_activeBasic = new GameObjectBinderWrapBool("activeBasic", bind);
		m_activeRemove = new GameObjectBinderWrapBool("activeRemove", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_basicItem.Dispose();
	}

	public override void Created()
	{
		m_removeOnclick.Add = OnClickRemove;
	}

	public void SetData(HomeExchangeBoxItemData data, bool isAdd = false)
	{
		if (isAdd)
		{
			m_animation.Play("anim_home_exchange_sell_boxitem_show");
		}
		else
		{
			m_animation.Play("anim_home_exchange_sell_boxitem_int");
		}
		isEmpty = false;
		m_data = data;
		Refresh(isEmpty);
	}

	public void SetEmpty()
	{
		m_animation.Play("anim_home_exchange_sell_boxitem_hide");
		isEmpty = true;
		Refresh(isEmpty);
	}

	private void OnClickRemove()
	{
		if (!isEmpty)
		{
			StoreManager.GetStore<HomeStore>().ExchangeModule.ReqRemoveExchangeBoxItem(m_data.exchangeItemId, m_data.guid);
		}
	}

	public void Refresh(bool isEmpty)
	{
		m_activeEmpty.Value = isEmpty;
		m_activeBasic.Value = !isEmpty;
		m_activeRemove.Value = !isEmpty;
		if (!isEmpty)
		{
			TDHomeExchangeItem exchangeTpl = m_data.exchangeTpl;
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = exchangeTpl.type,
				itemId = exchangeTpl.itemId,
				itemNum = m_data.num,
				noReddot = true,
				noTip = true,
				bIgnoreFoodBuff = true,
				bSel = true
			};
			m_basicItem.Value.SetDataContent(data, -1);
		}
	}
}
