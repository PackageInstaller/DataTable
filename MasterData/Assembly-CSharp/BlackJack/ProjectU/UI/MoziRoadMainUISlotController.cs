using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMainUISlotController : UIControllerBase
{
	public enum UIState
	{
		Normal,
		Empty,
		Lock
	}

	public Action<int, MoziRoadMainUISlotController> EventOnSlotBtnClick;

	private int m_index;

	private bool m_isLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public int index => m_index;

	public bool isLock => m_isLock;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_redPointObj.SetActive(value: false);
		SetButtonClickListener("m_slotBtn", OnSlotBtnClick);
	}

	public void Init(int _1)
	{
		m_index = _1;
	}

	public void SetUIState(UIState _1)
	{
		m_isLock = _1 == UIState.Lock;
		m_rootStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	public void SetIcon(string _1)
	{
		m_iconImage.sprite = AssetUtility.GetSprite(_1);
	}

	public void SetRedPoint(bool _1)
	{
		m_redPointObj.SetActiveSafely(_1);
	}

	private void OnSlotBtnClick(UIControllerBase _1)
	{
		if (EventOnSlotBtnClick != null)
		{
			EventOnSlotBtnClick(m_index, this);
		}
	}

	private string GetStateName(UIState _1)
	{
		return _1 switch
		{
			UIState.Empty => "Empty", 
			UIState.Lock => "Lock", 
			UIState.Normal => "Nomal", 
			_ => "Lock", 
		};
	}
}
