using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLInTravelItemCtrl : UIControllerBase
{
	private int m_chrId;

	public Action<StaticActor> EventOnClick;

	public StaticActor m_actor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	public TravelHomeBuilding HomeBuilding { get; private set; }

	public void ShowItem(int _1, TravelHomeBuilding _1)
	{
		m_chrId = _1;
		m_actor = GameStaticVar.gamePlayer._0024ahD(m_chrId) as StaticActor;
		HomeBuilding = _1;
		ShowInternal();
	}

	public void ShowNoState(bool _1 = false)
	{
		m_chrId = 0;
		m_actor = null;
		m_ctrl.SetToUIStateExtra(_1 ? "Add" : "Lock");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void ShowInternal()
	{
		if (m_actor != null)
		{
			m_ctrl.SetToUIStateExtra("Normal");
			Rarity rarity = m_actor._0024IbC();
			m_charImage.sprite = AssetUtility.GetSprite(m_actor._0024mGd().GetCharacterCircleHeadIconPath(m_actor._0024ReC()));
			UIUtility.SetCircleRarityImgByCharId(m_actor.GetCharacterId(), rarity, m_rarityImage);
			HomeTravelCharacterInfo characterInfo = HomeBuilding.GetCharacterInfo(m_chrId);
			m_valueText.text = characterInfo.Level.ToString();
		}
	}

	private void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_actor);
		}
	}
}
