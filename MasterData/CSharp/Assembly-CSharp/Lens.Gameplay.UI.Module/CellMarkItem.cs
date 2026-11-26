using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Module;

public class CellMarkItem : UIModule
{
	private const string ICON = "icon";

	private const string MASK = "mask";

	private const string MOUSE_MARK = "mouseMark";

	private const string ON_CLICK_CHOOSE = "onClick_choose";

	private const string ON_POINT_DOWN = "onPointDown";

	private const string ON_POINT_UP = "onPointUp";

	private LImageBinderWrap<string> m_icon;

	private GameObjectBinderWrapBool m_mask;

	private GameObjectBinderWrapBool m_mouseMark;

	private LButtonBinderWrap<UnityAction> m_onClickChoose;

	private LButtonBinderWrap<UnityAction> m_onPointDown;

	private LButtonBinderWrap<UnityAction> m_onPointUp;

	private LImage m_iconImage;

	private string m_iconPath = string.Empty;

	public int Id { get; set; }

	public bool MouseMark
	{
		get
		{
			return m_mouseMark.Value;
		}
		private set
		{
			if (m_mouseMark.Value != value)
			{
				m_mouseMark.Value = value;
			}
		}
	}

	public Action<CellMarkItem> OnChooseCallback { get; set; }

	public string IconPath
	{
		get
		{
			return m_iconPath;
		}
		set
		{
			m_iconPath = value ?? string.Empty;
			m_icon.Value = m_iconPath;
		}
	}

	public string Icon
	{
		get
		{
			return IconPath;
		}
		set
		{
			IconPath = value;
		}
	}

	public bool Mask
	{
		get
		{
			return m_mask.Value;
		}
		set
		{
			m_mask.Value = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_iconImage = bind.GetComponent<LImage>("icon");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_mask = new GameObjectBinderWrapBool("mask", bind);
		m_mouseMark = new GameObjectBinderWrapBool("mouseMark", bind);
		m_onClickChoose = new LButtonBinderWrap<UnityAction>("onClick_choose", bind);
		m_onPointDown = new LButtonBinderWrap<UnityAction>("onPointDown", bind);
		m_onPointUp = new LButtonBinderWrap<UnityAction>("onPointUp", bind);
	}

	public override void Created()
	{
		m_onClickChoose.Add = OnClickChoose;
		m_onPointDown.Add = OnPointDown;
		m_onPointUp.Add = OnPointUp;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_iconImage?.SetNativeSize();
	}

	public override void OnClose()
	{
		OnChooseCallback = null;
		MouseMark = false;
		base.OnClose();
	}

	public void OnPointDown()
	{
		MouseMark = true;
	}

	public void OnPointUp()
	{
		MouseMark = false;
	}

	private void OnClickChoose()
	{
		OnChooseCallback?.Invoke(this);
	}
}
