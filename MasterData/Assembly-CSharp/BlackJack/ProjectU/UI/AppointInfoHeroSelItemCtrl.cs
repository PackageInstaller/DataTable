using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointInfoHeroSelItemCtrl : UIControllerBase
{
	public Action<AppointInfoHeroSelItemCtrl> EventOnHeroItemClick;

	private StaticActor m_actor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./Hero/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./Hero/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_proDummy;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public StaticActor StaticActor => m_actor;

	public void ShowItem(StaticActor _1)
	{
		m_actor = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	private void OnButtonClick()
	{
		if (m_actor != null && EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(this);
		}
	}

	private void ShowInternal()
	{
		if (m_actor == null)
		{
			m_ctrl.SetToUIStateExtra("Not");
			return;
		}
		m_ctrl.SetToUIStateExtra("Head");
		m_heroImage.sprite = AssetUtility.GetSprite(m_actor._0024mGd().GetCharacterCircleHeadIconPath(m_actor._0024ReC()));
		UIUtility.SetCircleRarityImgByCharId(m_actor._0024QeC(), m_actor._0024IbC(), m_bgImage);
		ActorSignCareerCtrl.SetInfo(m_actor, m_proDummy);
	}
}
