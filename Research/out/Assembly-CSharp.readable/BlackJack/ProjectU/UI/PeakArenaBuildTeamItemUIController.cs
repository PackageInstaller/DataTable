using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamItemUIController : UIControllerBase
{
	public Action<PeakArenaBuildTeamItemUIController> EventOnClick;

	public Action<int> EventOnDelete;

	private PeakArenaBuildTeamUIController.TeamHeroUIData m_data;

	private int m_itemIndex;

	protected int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./LevelBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityStateCtrl;

	[AutoBind("./LevelBGGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./LackTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lackTipObj;

	[AutoBind("./HeroIcon", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_linkHeroObj;

	[AutoBind("./HeroIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_linkHeroHeader;

	[AutoBind("./HeroIcon/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_linkHeroQuality;

	[AutoBind("./DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deleteBtn;

	public PeakArenaBuildTeamUIController.TeamHeroUIData Data => m_data;

	public int ItemIndex => m_itemIndex;

	public int CharId => m_charId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.onClick.RemoveAllListeners();
		m_itemBtn.onClick.AddListener(OnActorItemClick);
		m_deleteBtn.onClick.RemoveAllListeners();
		m_deleteBtn.onClick.AddListener(OnDeleteClick);
	}

	public void UpdateView(int p1, PeakArenaBuildTeamUIController.TeamHeroUIData p2, PeakArenaBuildTeamUIController.TeamTab p3, EquipSeparatorType p4)
	{
		m_itemIndex = p1;
		m_data = p2;
		if (p2 == null || p2.sActor == null)
		{
			m_charId = 0;
			SetUIState(PeakArenaBuildTeamUIController.HeroTab.None);
			m_deleteBtn.SetActiveSafely(p2: false);
			return;
		}
		m_deleteBtn.SetActiveSafely(p2: true);
		m_charId = p2.sActor._0024IJC();
		SetRarity(p2.sActor._0024aGC(), m_charId);
		SetUIState(p2.source);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId);
		if (configDataCharacterInfo != null)
		{
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(p2.sActor._0024JJC()));
			m_levelTxt.text = p2.sActor._0024WgC().ToString();
			ActorSignCareerCtrl.SetInfo(p2.sActor, m_propertyDummy);
		}
		bool flag = p3 != PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam && p3 != PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus && p2.source == PeakArenaBuildTeamUIController.HeroTab.MyHero && p2.BeJoinedWhichGodDemonCharId(p4) > 0;
		m_linkHeroObj.SetActiveSafely(flag);
		if (flag)
		{
			UIUtility.SetSmallHeadIcon(m_linkHeroHeader, m_linkHeroQuality, p2.BeJoinedWhichGodDemonCharId(p4));
		}
	}

	private void SetRarity(Rarity p1, int p2)
	{
		switch (p1)
		{
		case Rarity.Rarity_N:
			m_rarityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		case Rarity.Rarity_R:
			m_rarityStateCtrl.SetToUIStateExtra("R", p2: true, p3: false);
			break;
		case Rarity.Rarity_SR:
			m_rarityStateCtrl.SetToUIStateExtra("SR", p2: true, p3: false);
			break;
		case Rarity.Rarity_SSR:
			m_rarityStateCtrl.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(p2) ? "LLR" : "SSR", p2: true, p3: false);
			break;
		default:
			m_rarityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		}
	}

	private void SetUIState(PeakArenaBuildTeamUIController.HeroTab p1)
	{
		switch (p1)
		{
		case PeakArenaBuildTeamUIController.HeroTab.None:
			m_rootStateCtrl.SetToUIStateExtra("None", p2: true, p3: false);
			break;
		case PeakArenaBuildTeamUIController.HeroTab.MyHero:
			m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			break;
		case PeakArenaBuildTeamUIController.HeroTab.Mercenary:
			m_rootStateCtrl.SetToUIStateExtra("Mercenary", p2: true, p3: false);
			break;
		default:
			m_rootStateCtrl.SetToUIStateExtra("None", p2: true, p3: false);
			break;
		}
		EquipSeparatorType equipSeparatorType = Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType();
		m_lackTipObj.SetActiveSafely(p1 == PeakArenaBuildTeamUIController.HeroTab.MyHero && GameStaticVar.gamePlayer._0024sWd(equipSeparatorType, m_charId, out var _, out var _, out var _));
	}

	private void OnActorItemClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void OnDeleteClick()
	{
		if (EventOnDelete != null)
		{
			EventOnDelete(m_charId);
		}
	}
}
