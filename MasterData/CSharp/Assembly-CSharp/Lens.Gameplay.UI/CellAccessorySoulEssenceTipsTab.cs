using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySoulEssenceTipsTab : UIModule
{
	private const string ACTIVE_BG = "active_bg";

	private const string ACTIVE_ROOT = "active_root";

	private const string ON_BTN_CLICKED = "on_btn_clicked";

	private GameObjectBinderWrapBool m_activeBg;

	private GameObjectBinderWrapBool m_activeRoot;

	private LButtonBinderWrap<UnityAction> m_onBtnClicked;

	private Action m_onClickAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_onBtnClicked = new LButtonBinderWrap<UnityAction>("on_btn_clicked", bind);
	}

	public override void Created()
	{
		m_onBtnClicked.Add = OnClick;
	}

	public override void OnClose()
	{
		m_onBtnClicked.Remove = OnClick;
	}

	public void ResigterOnBtnClicked(Action action)
	{
		m_onClickAction = action;
	}

	public void UnResigterOnBtnClicked()
	{
		m_onClickAction = null;
	}

	private void OnClick()
	{
		m_onClickAction?.Invoke();
	}

	public void SetIsSelected(bool isSelected)
	{
		m_activeBg.Value = !isSelected;
		m_activeRoot.Value = isSelected;
	}
}
