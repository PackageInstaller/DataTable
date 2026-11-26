using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleExchangeTagInfo : UIModule
{
	private const string NAME = "name";

	private const string DESC = "desc";

	private LTextMeshProUGUIBinderWrap<string> m_name;

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
	}

	public override void Created()
	{
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		TDHomeExchangeTag data = TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>.GetData((options as ExchangeTagInfoParams).tagId);
		m_name.Value = data.tagName.value;
		m_desc.Value = data.tagDesc.value;
	}
}
