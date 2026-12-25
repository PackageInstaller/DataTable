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

	public void Refresh(FaBaoFuMoSlotUIData p1)
	{
		m_data = p1;
		if (p1 != null)
		{
			SetState(p1.state);
			SetHero(p1.charId);
		}
		else
		{
			SetState(FaBaoFuMoSlotState.Locked);
		}
	}

	private void SetState(FaBaoFuMoSlotState p1)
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
}
