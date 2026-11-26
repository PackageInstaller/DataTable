using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellMapFilterItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string IMG_ICON_OFF = "img_iconOff";

	private const string IS_ON = "isOn";

	private const string ON_CHECK = "onCheck";

	private const string TXT_NAME = "txt_Name";

	private const string COLOR_IMG_LINE = "color_imgLine";

	private const string TOGGLE_RECT = "toggleRect";

	private LImageBinderWrap<string> m_imgIcon;

	private LImageBinderWrap<string> m_imgIconOff;

	private LToggleBinderWrapBool m_isOn;

	private LToggleBinderWrap<UnityAction<bool>> m_onCheck;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrapColor m_colorImgLine;

	private RectTransform m_toggleRect;

	private string iconPath;

	private string txtName;

	public float Type { get; set; }

	public string IconPath
	{
		get
		{
			return iconPath;
		}
		set
		{
			iconPath = value;
			if (!string.IsNullOrEmpty(value))
			{
				m_imgIcon.Value = value;
				m_imgIconOff.Value = value;
			}
		}
	}

	public string TxtName
	{
		get
		{
			return txtName;
		}
		set
		{
			txtName = value;
			if (!string.IsNullOrEmpty(value))
			{
				OnCheck(m_isOn.Value);
			}
		}
	}

	public bool IsOn
	{
		get
		{
			return m_isOn.Value;
		}
		set
		{
			m_isOn.Value = value;
			OnCheck(value);
		}
	}

	public Action<CellMapFilterItem, bool> ClickCallback { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgIconOff = new LImageBinderWrap<string>("img_iconOff", bind);
		m_isOn = new LToggleBinderWrapBool("isOn", bind);
		m_onCheck = new LToggleBinderWrap<UnityAction<bool>>("onCheck", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
		m_colorImgLine = new LImageBinderWrapColor("color_imgLine", bind);
		m_toggleRect = bind.GetComponent<RectTransform>("toggleRect");
	}

	public override void Created()
	{
		m_onCheck.Add = (bool isOn) =>
		{
			OnCheck(isOn);
			ClickCallback?.Invoke(this, isOn);
		};
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		ClickCallback = null;
	}

	public void SetCheckState(bool isOn)
	{
		m_isOn.Value = isOn;
		OnCheck(isOn);
	}

	private void OnCheck(bool isOn)
	{
		string colorKey = (isOn ? "#4d4939ff" : "#4d4939cc");
		string htmlString = (isOn ? "#ea901e" : "#8f8470");
		if (!string.IsNullOrEmpty(txtName))
		{
			m_txtName.Value = GameUtil.FillColor(txtName, colorKey);
		}
		if (ColorUtility.TryParseHtmlString(htmlString, out var color))
		{
			m_colorImgLine.Value = color;
		}
	}

	public GameObject GetRaycastGo()
	{
		return m_toggleRect.gameObject;
	}
}
