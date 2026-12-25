using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinDishItemController : UIControllerBase
{
	public enum UIState
	{
		NormalState,
		InuseState,
		LockState
	}

	private int m_dishID;

	private UIState m_currState;

	private const string NormalState = "Normal";

	private const string InuseState = "Inuse";

	private const string LockState = "Lock";

	[Header("UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[Header("按钮")]
	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[Header("菜品图标")]
	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_dishImage;

	[Header("菜品名称")]
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dishName;

	[Header("菜品描述")]
	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dishDesc;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_redMark;

	public void UpdateInfo(HomeXianLinDishUIController.AutoDishInfo p1)
	{
		m_dishID = p1.m_dishID;
		m_dishName.text = p1.m_dishName;
		m_dishDesc.text = p1.m_dishDesc;
		m_dishImage.sprite = p1.m_sprite;
		SetRedPoint(p1: false);
	}

	public void SetUIState(UIState p1)
	{
		switch (p1)
		{
		case UIState.NormalState:
			m_currState = UIState.NormalState;
			m_stateController.SetToUIStateExtra("Normal", p2: true);
			break;
		case UIState.InuseState:
			m_currState = UIState.InuseState;
			m_stateController.SetToUIStateExtra("Inuse", p2: true);
			break;
		case UIState.LockState:
			m_currState = UIState.LockState;
			m_stateController.SetToUIStateExtra("Lock", p2: true);
			break;
		}
	}

	public void SetLockInitState(bool p1)
	{
		if (p1)
		{
			SetUIState(UIState.NormalState);
		}
		else
		{
			SetUIState(UIState.LockState);
		}
	}

	public UIState GetUIState()
	{
		return m_currState;
	}

	public int GetItemID()
	{
		return m_dishID;
	}

	public void RegisterDishItemClickEvent(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_button", p1);
	}

	public void SetRedPoint(bool p1)
	{
		m_redMark.SetActiveSafely(p1);
	}
}
