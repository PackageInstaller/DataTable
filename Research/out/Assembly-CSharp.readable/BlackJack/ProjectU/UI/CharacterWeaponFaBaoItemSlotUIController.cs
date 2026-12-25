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

	public void Init(int p1)
	{
		Index = p1;
	}

	public void Refresh(FaBaoFuMoSlotUIData p1, bool p2)
	{
		m_data = p1;
		if (p1 != null)
		{
			SetState(p1.state, p2);
			SetHero(p1.charId);
		}
		else
		{
			SetState(FaBaoFuMoSlotState.Locked, p2);
			SetSelect(p1: false);
		}
	}

	public void SetSelect(bool p1)
	{
		m_selectImg.SetActiveSafely(p1);
	}

	private void SetState(FaBaoFuMoSlotState p1, bool p2)
	{
		switch (p1)
		{
		default:
			m_rootStateCtrl.SetToUIStateExtra("Lock", p2: true, p3: false);
			break;
		case FaBaoFuMoSlotState.UnlockAndEmpty:
			m_rootStateCtrl.SetToUIStateExtra("Add", p2: true, p3: false);
			break;
		case FaBaoFuMoSlotState.Used:
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			break;
		}
		m_clearBtn.SetActiveSafely(p1 == FaBaoFuMoSlotState.Used);
		m_addBtn.SetActiveSafely(p1 == FaBaoFuMoSlotState.UnlockAndEmpty);
		m_grayImg.SetActiveSafely(p1 == FaBaoFuMoSlotState.UnlockAndEmpty && !p2);
	}

	private void SetHero(int p1)
	{
		StaticActor staticActor = ((p1 > 0) ? (GameStaticVar.gamePlayer._0024snD(p1) as StaticActor) : null);
		if (staticActor != null)
		{
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(staticActor._0024aGC()));
			m_heroImg.sprite = ((staticActor._0024Qmd() != null) ? AssetUtility.GetSprite(staticActor._0024Qmd().GetCharacterCircleHeadIconPath(staticActor._0024JJC())) : null);
		}
		else
		{
			m_qualityImg.sprite = null;
			m_heroImg.sprite = null;
		}
	}

	private void OnSlotClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void OnAddBtnClick(UIControllerBase p1)
	{
		if (EventOnAddClick != null)
		{
			EventOnAddClick(this);
		}
	}

	private void OnClearBtnClick(UIControllerBase p1)
	{
		if (EventOnClearClick != null)
		{
			EventOnClearClick(this);
		}
	}
}
