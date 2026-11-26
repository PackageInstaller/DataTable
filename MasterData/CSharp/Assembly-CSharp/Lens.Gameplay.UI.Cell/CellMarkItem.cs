using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellMarkItem : UIModule
{
	private const string ICON = "icon";

	private const string MASK = "mask";

	private const string ON_CLICK_CHOOSE = "onClick_choose";

	private LImageBinderWrap<string> m_icon;

	private GameObjectBinderWrapBool m_mask;

	private LButtonBinderWrap<UnityAction> m_onClickChoose;

	private string icon;

	private LImage iconImage;

	public string Icon
	{
		get
		{
			return icon;
		}
		set
		{
			icon = value;
			if (!string.IsNullOrEmpty(value))
			{
				m_icon.Value = value;
			}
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
			if (m_mask.Value != value)
			{
				m_mask.Value = value;
			}
		}
	}

	public bool MouseMark { get; set; }

	public int Id { get; set; }

	public Action<CellMarkItem> OnChooseCallback { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_mask = new GameObjectBinderWrapBool("mask", bind);
		m_onClickChoose = new LButtonBinderWrap<UnityAction>("onClick_choose", bind);
	}

	public override void Created()
	{
		m_onClickChoose.Add = OnClick_Choose;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		iconImage = bind.GetComponent<LImage>("icon");
		if (iconImage != null)
		{
			iconImage.SetNativeSize();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		OnChooseCallback = null;
	}

	private void OnClick_Choose()
	{
		OnChooseCallback?.Invoke(this);
	}

	public void OnPointDown()
	{
		MouseMark = true;
	}

	public void OnPointUp()
	{
		MouseMark = false;
	}
}
