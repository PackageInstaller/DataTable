using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCustomTitle : UIModule
{
	private const string CELL_COLOR = "cell_color";

	private const string CELL_COLOR_TITLE = "cell_color_title";

	private const string CELL_COLOR_STR = "cell_color_str";

	private const string CELL_COLOR_BTN = "cell_color_btn";

	private const string CELL_SELECTED_OBJ = "cell_selected_obj";

	private LImageBinderWrapColor m_cellColorImg;

	private LTextMeshProUGUIBinderWrap<string> m_regionName;

	private LTextMeshProUGUIBinderWrap<string> m_colorStr;

	private LButtonBinderWrap<UnityAction> m_btn;

	private GameObjectBinderWrapBool m_selectedObj;

	private int m_colorId = -1;

	private Action<int> m_callback;

	public int ColorId => m_colorId;

	public override void Created()
	{
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellColorImg = new LImageBinderWrapColor("cell_color", bind);
		m_regionName = new LTextMeshProUGUIBinderWrap<string>("cell_color_title", bind);
		m_colorStr = new LTextMeshProUGUIBinderWrap<string>("cell_color_str", bind);
		m_btn = new LButtonBinderWrap<UnityAction>("cell_color_btn", bind);
		m_selectedObj = new GameObjectBinderWrapBool("cell_selected_obj", bind);
		m_btn.Add = OnClicked;
	}

	public void SetTitle(int index, string colorStr, string colorTitle, Action<int> callback)
	{
		m_colorId = index;
		SetColor(colorStr);
		m_colorStr.Value = colorStr;
		m_regionName.Value = colorTitle;
		m_callback = callback;
	}

	public void SetColor(string colorStr)
	{
		if (colorStr != "")
		{
			if (!colorStr.StartsWith("#"))
			{
				colorStr = "#" + colorStr;
			}
			ColorUtility.TryParseHtmlString(colorStr, out var color);
			m_cellColorImg.Value = color;
			m_colorStr.Value = (colorStr.StartsWith("#") ? colorStr.Substring(1) : colorStr);
		}
	}

	public void OnClicked()
	{
		m_callback?.Invoke(m_colorId);
	}

	public void SetIsSelected(bool isSelected)
	{
		m_selectedObj.Value = isSelected;
	}
}
