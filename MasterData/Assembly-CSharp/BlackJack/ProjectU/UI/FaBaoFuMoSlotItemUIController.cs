using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoFuMoSlotItemUIController : UIControllerBase
{
	private FaBaoFuMoSlotUIData m_data;

	public Action<FaBaoFuMoSlotItemUIController> EventOnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rootBtn;

	[AutoBind("./ImageQuality", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./ImageHero", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	public FaBaoFuMoSlotUIData data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_rootBtn", OnSlotClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnClick = null;
		m_data = null;
	}

	public void Refresh(FaBaoFuMoSlotUIData _1)
	{
		m_data = _1;
		if (_1 != null)
		{
			SetState(_1.state);
			SetHero(_1.charId);
		}
		else
		{
			SetState(FaBaoFuMoSlotState.Locked);
		}
	}

	private void SetState(FaBaoFuMoSlotState _1)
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
	}

	private void SetHero(int _1)
	{
		StaticActor staticActor = ((_1 > 0) ? (GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor) : null);
		if (staticActor != null)
		{
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(staticActor._0024IbC()));
			m_heroImg.sprite = ((staticActor._0024mGd() != null) ? AssetUtility.GetSprite(staticActor._0024mGd().GetCharacterCircleHeadIconPath(staticActor._0024ReC())) : null);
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
}
