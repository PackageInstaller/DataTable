using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointInfoItemHeroCtrl : UIControllerBase
{
	public Action<AppointInfoItemHeroCtrl> EventOnHeroItemClick;

	private ScrollItemBaseUIController m_scrollItemCtrl;

	private StaticActor m_actor;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./HeroGroup/HeroImageBg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImageBg;

	[AutoBind("./HeroGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./HeroGroup/BlueSelect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_blueSelect;

	[AutoBind("./HeroGroup/GrayState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_grayState;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Name/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public StaticActor StaticActor => m_actor;

	public void UpdatePanel(StaticActor _1, bool _1)
	{
		m_actor = _1;
		UpdateHeroIcon();
		InitHeroPro();
		SetSelect(_1: false);
		m_grayState.SetToUIStateExtra(_1 ? "Gray" : "None");
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
		}
	}

	public void SetSelect(bool _1)
	{
		m_blueSelect.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	private void UpdateHeroIcon()
	{
		m_heroIcon.sprite = AssetUtility.GetSprite(m_actor._0024mGd().GetCharacterCircleHeadIconPath(m_actor._0024ReC()));
		UIUtility.SetCircleRarityImgByCharId(m_actor._0024QeC(), m_actor._0024IbC(), m_heroImageBg);
		m_nameText.text = ConfigDataUtils._0024kGb(m_actor._0024mGd().NameStrKey);
		m_levelText.text = m_actor._0024fbC().ToString();
	}

	private void InitHeroPro()
	{
		ActorSignCareerCtrl.SetInfo(m_actor, m_propertyDummy);
	}

	private void OnButtonClick()
	{
		if (m_actor != null && EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(this);
		}
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
