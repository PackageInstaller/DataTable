using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeExchangeNewsProductItem : UIModule
{
	protected const string ON_CLICK = "OnClick";

	protected const string ICON = "icon";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_icon;

	private TDHomeExchangeTag m_tagTpl;

	private int m_tagId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("OnClick", bind);
		m_icon = new LImageBinderWrap<string>("icon", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	private void OnClick()
	{
		StoreManager.GetStore<HomeStore>().ExchangeModule.JumpToMakeProductByTag(m_tagId);
	}

	public void SetData(int tagId)
	{
		TDHomeExchangeTag data = TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetData(tagId);
		m_tagTpl = data;
		m_tagId = tagId;
		Refresh();
	}

	public void Refresh()
	{
		m_icon.Value = m_tagTpl.tagIcon.SafeGetDataSlient(0);
	}
}
