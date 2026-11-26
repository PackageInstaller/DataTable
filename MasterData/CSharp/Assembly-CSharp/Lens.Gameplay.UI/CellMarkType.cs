using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMarkType : UIModule, IListCell<MarkTypeData>
{
	public enum EEvent
	{
		Select,
		Deselect
	}

	private const string IMAGE = "image";

	private const string COUNT_TEXT = "count_text";

	private const string ACTIVE = "active";

	private const string ON_CLICK = "onClick";

	protected BinderWrap<string> p_image;

	protected BinderWrap<string> p_countText;

	protected BinderWrap<bool> p_active;

	protected ActionBinderWrap p_onClick;

	protected MarkTypeData p_data;

	public MarkTypeData data => p_data;

	public override void BindComponent()
	{
		base.BindComponent();
		p_image = new BinderWrap<string>("image", bind);
		p_countText = new BinderWrap<string>("count_text", bind);
		p_active = new BinderWrap<bool>("active", bind);
		p_onClick = new ActionBinderWrap("onClick", bind);
	}

	public override void Created()
	{
		p_onClick += new UnityAction(ClickIcon);
	}

	public override void Destroy()
	{
		p_onClick -= new UnityAction(ClickIcon);
		base.Destroy();
	}

	public void Refresh(MarkTypeData data)
	{
		p_data = data;
		p_image.value = data.mapIcon;
		p_countText.value = $"X{data.mapPointCount}";
		p_active.value = data.isSelected;
	}

	public void ClickIcon()
	{
		if (p_active.value)
		{
			Emit(EEvent.Deselect, p_data.mapPointType);
		}
		else
		{
			Emit(EEvent.Select, p_data.mapPointType);
		}
	}

	public void Clear()
	{
	}
}
