using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterWeaponFaBaoItemSlotUIController : UIControllerBase
{
	public int Index;

	private FaBaoFuMoSlotUIData m_data;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rootBtn;

	[AutoBind("./ImageAdd", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearBtn;

	[AutoBind("./ImageQuality", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./ImageHead", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./ImageSelected", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImg;

	[AutoBind("./ImageBGGray", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_grayImg;

	public FaBaoFuMoSlotUIData data => m_data;

	public event Action<CharacterWeaponFaBaoItemSlotUIController> EventOnClick;

	public event Action<CharacterWeaponFaBaoItemSlotUIController> EventOnAddClick;

	public event Action<CharacterWeaponFaBaoItemSlotUIController> EventOnClearClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_rootBtn", OnSlotClick);
		SetButtonClickListener("m_addBtn", OnAddBtnClick);
		SetButtonClickListener("m_clearBtn", OnClearBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClick = null;
		EventOnAddClick = null;
		EventOnClearClick = null;
		m_data = null;
	}

	public void Init(int _1)
	{
		Index = _1;
	}

	public void Refresh(FaBaoFuMoSlotUIData _1, bool _1)
	{
		m_data = _1;
		if (_1 != null)
		{
			SetState(_1.state, _1);
			SetHero(_1.charId);
		}
		else
		{
			SetState(FaBaoFuMoSlotState.Locked, _1);
			SetSelect(_1: false);
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectImg.SetActiveSafely(_1);
	}

	private void SetState(FaBaoFuMoSlotState _1, bool _1)
	{
		switch (_1)
		{
		default:
			m_rootStateCtrl.SetToUIStateExtra("Lock", true, false);
			break;
		case FaBaoFuMoSlotState.UnlockAndEmpty:
			m_rootStateCtrl.SetToUIStateExtra("Add", true, false);
			break;
		case FaBaoFuMoSlotState.Used:
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
			break;
		}
		m_clearBtn.SetActiveSafely(_1 == FaBaoFuMoSlotState.Used);
		m_addBtn.SetActiveSafely(_1 == FaBaoFuMoSlotState.UnlockAndEmpty);
		m_grayImg.SetActiveSafely(_1 == FaBaoFuMoSlotState.UnlockAndEmpty && !_1);
	}

	private void SetHero(int _1)
	{
		StaticActor staticActor = ((_1 > 0) ? (GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor) : null);
		if (staticActor != null)
		{
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(staticActor._0024EFC()));
			m_heroImg.sprite = ((staticActor._0024Old() != null) ? AssetUtility.GetSprite(staticActor._0024Old().GetCharacterCircleHeadIconPath(staticActor._0024NIC())) : null);
		}
		else
		{
			m_qualityImg.sprite = null;
			m_heroImg.sprite = null;
		}
	}

	private void OnSlotClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void OnAddBtnClick(UIControllerBase _1)
	{
		if (EventOnAddClick != null)
		{
			EventOnAddClick(this);
		}
	}

	private void OnClearBtnClick(UIControllerBase _1)
	{
		if (EventOnClearClick != null)
		{
			EventOnClearClick(this);
		}
	}
}
