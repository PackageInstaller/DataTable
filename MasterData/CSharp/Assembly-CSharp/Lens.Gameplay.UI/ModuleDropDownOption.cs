using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleDropDownOption : UIModule
{
	private const string TEXT_NAME = "txt_name";

	private const string ACTIVE = "active";

	private const string ON_CLICK = "on_click";

	public BinderWrap<string> name;

	public BinderWrap<bool> active;

	public ActionBinderWrap onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		name = new BinderWrap<string>("txt_name", bind);
		active = new BinderWrap<bool>("active", bind);
		onClick = new ActionBinderWrap("on_click", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(string name, bool active, UnityAction onClick)
	{
		this.name.value = name;
		this.active.value = active;
		this.onClick.Clear();
		this.onClick += onClick;
	}
}
