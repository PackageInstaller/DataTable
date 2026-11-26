using System;
using Azur.Gameplay.Table;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueDragonBuffItem : UIModule
{
	private const string GO_SELECTED = "go_selected";

	private const string IMG_ATTACK = "img_attack";

	private const string BTN_CLICK = "btn_click";

	private GameObjectBinderWrapBool m_goSelected;

	private LImageBinderWrap<string> m_imgAttack;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private int m_dragonId;

	private Action<int> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_imgAttack = new LImageBinderWrap<string>("img_attack", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_btnClick.Add = OnClickItem;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRogueDragonBuffItemOptions cellRogueDragonBuffItemOptions)
		{
			m_dragonId = cellRogueDragonBuffItemOptions.dragonId;
			m_clickCallback = cellRogueDragonBuffItemOptions.clickCallback;
		}
	}

	public void RefreshUI()
	{
		if (m_dragonId != 0)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonId);
			m_imgAttack.Value = data.GetIcon(0);
			m_goSelected.Value = false;
		}
	}

	private void OnClickItem()
	{
		m_clickCallback?.Invoke(m_dragonId);
	}

	public void RefreshSelected(int id)
	{
		m_goSelected.Value = id == m_dragonId;
	}
}
