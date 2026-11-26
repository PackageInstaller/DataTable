using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleCommonDropDown : UIModule
{
	public enum EEvent
	{
		Select
	}

	private const string TEXT_NAME = "txt_name";

	private const string CLICK_DROPDOWN = "click_dropdown";

	private const string RECT_CONTENT = "rect_content";

	private const string TOGGLE_ARROW = "toggle_arrow";

	protected BinderWrap<string> p_name;

	protected ActionBinderWrap p_clickDropDown;

	protected BinderWrap<bool> p_content;

	protected BinderWrap<bool> p_toggleArrow;

	private const string LIST_OPTIONS = "list_options";

	private LList p_list;

	private const string TEXT_OPTION = "txt_option";

	private const string BUTTON = "button";

	protected IList<string> p_dropDownOptions;

	protected TableComponent<ModuleDropDownOption> p_table;

	public override void BindComponent()
	{
		base.BindComponent();
		p_name = new BinderWrap<string>("txt_name", bind);
		p_clickDropDown = new ActionBinderWrap("click_dropdown", bind);
		p_content = new BinderWrap<bool>("rect_content", bind);
		p_toggleArrow = new BinderWrap<bool>("toggle_arrow", bind);
		p_list = bind.GetComponent<LList>("list_options");
	}

	public override void Created()
	{
		p_table = AddComponent<TableComponent<ModuleDropDownOption>>();
		p_content.value = false;
		p_toggleArrow.value = false;
		p_clickDropDown += new UnityAction(ClickDropDown);
	}

	public override void Destroy()
	{
		p_clickDropDown -= new UnityAction(ClickDropDown);
		base.Destroy();
		p_dropDownOptions = null;
	}

	public void ClickDropDown()
	{
		p_content.value = !p_content.value;
		p_toggleArrow.value = !p_toggleArrow.value;
		if (parent is ModuleMapPointPanelDelete moduleMapPointPanelDelete)
		{
			moduleMapPointPanelDelete.SetIsAreaDropdown(p_content.value);
		}
		if (p_content.value)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(p_list.transform.parent as RectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate((p_content.bindData.obj as GameObject).transform as RectTransform);
		}
	}

	public void SetOptions(IList<string> options, int selected)
	{
		p_dropDownOptions = options;
		p_name.value = "";
		p_list.totalCount = options.Count;
		p_list.ReloadData();
		p_table.Clear();
		for (int i = 0; i < options.Count; i++)
		{
			string text = options.get_Item(i);
			if (i == selected)
			{
				p_name.value = text;
			}
			GameObject go = p_list.transform.GetChild(i).gameObject;
			ModuleDropDownOption moduleDropDownOption = p_table.Spawn(go, i);
			int index = i;
			moduleDropDownOption.Refresh(text, i == selected, () =>
			{
				ClickOption(index);
			});
		}
	}

	public void ClickOption(int index)
	{
		if (p_dropDownOptions != null && index < p_dropDownOptions.Count)
		{
			p_name.value = p_dropDownOptions.get_Item(index);
			p_content.value = false;
			p_toggleArrow.value = false;
			for (int i = 0; i < p_dropDownOptions.Count; i++)
			{
				p_table.GetCellByIndex(i).active.value = i == index;
			}
			Emit(EEvent.Select, index);
			if (parent is ModuleMapPointPanelDelete moduleMapPointPanelDelete)
			{
				moduleMapPointPanelDelete.SetIsAreaDropdown(p_content.value);
			}
		}
	}

	public override void OnPreOpen()
	{
		p_content.value = false;
		p_toggleArrow.value = false;
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
	}
}
