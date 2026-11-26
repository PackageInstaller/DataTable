using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellMapKiboArenaNpcItem : UIModule
{
	protected const string IMG_ICON_OFF = "img_icon_off";

	protected const string IS_ON = "isOn";

	protected const string ON_CHECK = "onCheck";

	protected const string TXT_NAME = "txt_Name";

	protected const string TXT_LV = "txt_Lv";

	protected const string GET_REWARD = "GetReward";

	protected const string IMG_ICON_ON = "img_icon_on";

	protected LImageBinderWrap<string> m_imgIconOff;

	protected LToggleBinderWrapBool m_isOn;

	protected LToggleBinderWrap<UnityAction<bool>> m_onCheck;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected GameObjectBinderWrapBool m_getReward;

	protected LImageBinderWrap<string> m_imgIconOn;

	private bool _isGetReward;

	private string iconPath;

	private string txtName;

	private string txtLevel;

	public int id { get; set; }

	public int duelId { get; set; }

	public bool isGetReward
	{
		get
		{
			return _isGetReward;
		}
		set
		{
			_isGetReward = value;
			m_getReward.Value = _isGetReward;
		}
	}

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
				m_imgIconOn.Value = value;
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
		}
	}

	public string TxtLevel
	{
		get
		{
			return txtLevel;
		}
		set
		{
			txtLevel = value;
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

	public Action<CellMapKiboArenaNpcItem, bool> ClickCallback { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIconOff = new LImageBinderWrap<string>("img_icon_off", bind);
		m_isOn = new LToggleBinderWrapBool("isOn", bind);
		m_onCheck = new LToggleBinderWrap<UnityAction<bool>>("onCheck", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_Name", bind);
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("txt_Lv", bind);
		m_getReward = new GameObjectBinderWrapBool("GetReward", bind);
		m_imgIconOn = new LImageBinderWrap<string>("img_icon_on", bind);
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
		if (!string.IsNullOrEmpty(txtLevel))
		{
			m_txtLv.Value = GameUtil.FillColor(txtLevel, colorKey);
		}
		ColorUtility.TryParseHtmlString(htmlString, out var _);
	}
}
