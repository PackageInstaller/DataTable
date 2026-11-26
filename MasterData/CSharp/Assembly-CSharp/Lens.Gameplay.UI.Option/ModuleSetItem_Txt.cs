namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_Txt : ModuleSetItemBase
{
	private const string NAME = "Name";

	private LTextMeshProUGUIBinderWrap<string> m_name;

	public override void BindComponent()
	{
		base.BindComponent();
		m_name = new LTextMeshProUGUIBinderWrap<string>("Name", bind);
	}

	public override void Created()
	{
	}

	public override void InitShow()
	{
		m_name.Value = config.optionPara4.value;
	}

	public override void RefreshShow()
	{
	}
}
