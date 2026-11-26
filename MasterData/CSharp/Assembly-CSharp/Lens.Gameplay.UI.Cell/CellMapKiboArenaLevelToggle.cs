using System;
using AK.Wwise;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellMapKiboArenaLevelToggle : UIModule
{
	protected const string ICON = "Icon";

	protected const string ICON_SELECT = "Icon_Select";

	protected const string ON_CHANGE = "OnChange";

	protected const string IS_ON = "IsOn";

	protected const string LOCK = "Lock";

	protected const string BTN_LOCK = "btn_Lock";

	protected const string NORMAL_ICON_COLOR = "normal_icon_color";

	protected const string LINE = "line";

	protected LImageBinderWrap<string> m_icon;

	protected LImageBinderWrap<string> m_iconSelect;

	protected LToggleBinderWrap<UnityAction<bool>> m_onChange;

	protected LToggleBinderWrapBool m_isOn;

	protected GameObjectBinderWrapBool m_lock;

	protected LButtonBinderWrap<UnityAction> m_btnLock;

	protected LImageBinderWrapColor m_normalIconColor;

	protected GameObjectBinderWrapBool m_line;

	protected const string TOGGLE = "toggle";

	protected LToggle m_toggle;

	private string iconPath;

	private bool isLock;

	public int ArenaLevel { get; set; }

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
				m_icon.Value = value;
				m_iconSelect.Value = value;
			}
		}
	}

	public bool IsLock
	{
		get
		{
			return isLock;
		}
		set
		{
			isLock = value;
			m_lock.Value = value;
			m_normalIconColor.Value = (value ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
			if ((bool)m_toggle)
			{
				m_toggle.SetShouldBeManaged(!value);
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
		}
	}

	public Action<CellMapKiboArenaLevelToggle, bool> ClickCallback { get; set; }

	public Action<int> ClickLockCallBack { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggle = bind.GetComponent<LToggle>("toggle");
		m_icon = new LImageBinderWrap<string>("Icon", bind);
		m_iconSelect = new LImageBinderWrap<string>("Icon_Select", bind);
		m_onChange = new LToggleBinderWrap<UnityAction<bool>>("OnChange", bind);
		m_isOn = new LToggleBinderWrapBool("IsOn", bind);
		m_lock = new GameObjectBinderWrapBool("Lock", bind);
		m_btnLock = new LButtonBinderWrap<UnityAction>("btn_Lock", bind);
		m_normalIconColor = new LImageBinderWrapColor("normal_icon_color", bind);
		m_line = new GameObjectBinderWrapBool("line", bind);
	}

	public override void Created()
	{
		m_onChange.Add = (bool isOn) =>
		{
			ClickCallback?.Invoke(this, isOn);
		};
		m_btnLock.Add = () =>
		{
			ClickLockCallBack?.Invoke(ArenaLevel);
		};
		m_onChange.Add = (bool isOn) =>
		{
			if (isOn)
			{
				AudioManager.Play("Play_SFX_System_QiboChallenge_External_Click_L2");
			}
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

	public void SetLineActive(bool isShow)
	{
		m_line.Value = isShow;
	}
}
