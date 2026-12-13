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

	public void UpdateView(int _1, PeakArenaBuildTeamUIController.TeamHeroUIData _1, PeakArenaBuildTeamUIController.TeamTab _1, EquipSeparatorType _1)
	{
		m_itemIndex = _1;
		m_data = _1;
		if (_1 == null || _1.sActor == null)
		{
			m_charId = 0;
			SetUIState(PeakArenaBuildTeamUIController.HeroTab.None);
			m_deleteBtn.SetActiveSafely(_1: false);
			return;
		}
		m_deleteBtn.SetActiveSafely(_1: true);
		m_charId = _1.sActor._0024QeC();
		SetRarity(_1.sActor._0024IbC(), m_charId);
		SetUIState(_1.source);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId);
		if (configDataCharacterInfo != null)
		{
			m_heroIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(_1.sActor._0024ReC()));
			m_levelTxt.text = _1.sActor._0024fbC().ToString();
			ActorSignCareerCtrl.SetInfo(_1.sActor, m_propertyDummy);
		}
		bool flag = _1 != PeakArenaBuildTeamUIController.TeamTab.ReinforceTeam && _1 != PeakArenaBuildTeamUIController.TeamTab.ReinforceTeamPlus && _1.source == PeakArenaBuildTeamUIController.HeroTab.MyHero && _1.BeJoinedWhichGodDemonCharId(_1) > 0;
		m_linkHeroObj.SetActiveSafely(flag);
		if (flag)
		{
			UIUtility.SetSmallHeadIcon(m_linkHeroHeader, m_linkHeroQuality, _1.BeJoinedWhichGodDemonCharId(_1));
		}
	}

	private void SetRarity(Rarity _1, int _1)
	{
		switch (_1)
		{
		case Rarity.Rarity_N:
			m_rarityStateCtrl.SetToUIStateExtra("N", true, false);
			break;
		case Rarity.Rarity_R:
			m_rarityStateCtrl.SetToUIStateExtra("R", true, false);
			break;
		case Rarity.Rarity_SR:
			m_rarityStateCtrl.SetToUIStateExtra("SR", true, false);
			break;
		case Rarity.Rarity_SSR:
			m_rarityStateCtrl.SetToUIStateExtra(CharacterUtil.IsURLCollectionChr(_1) ? "LLR" : "SSR", true, false);
			break;
		default:
			m_rarityStateCtrl.SetToUIStateExtra("N", true, false);
			break;
		}
	}

	private void SetUIState(PeakArenaBuildTeamUIController.HeroTab _1)
	{
		switch (_1)
		{
		case PeakArenaBuildTeamUIController.HeroTab.None:
			m_rootStateCtrl.SetToUIStateExtra("None", true, false);
			break;
		case PeakArenaBuildTeamUIController.HeroTab.MyHero:
			m_rootStateCtrl.SetToUIStateExtra("Normal", true, false);
			break;
		case PeakArenaBuildTeamUIController.HeroTab.Mercenary:
			m_rootStateCtrl.SetToUIStateExtra("Mercenary", true, false);
			break;
		default:
			m_rootStateCtrl.SetToUIStateExtra("None", true, false);
			break;
		}
		EquipSeparatorType equipSeparatorType = Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType();
		m_lackTipObj.SetActiveSafely(_1 == PeakArenaBuildTeamUIController.HeroTab.MyHero && GameStaticVar.gamePlayer._0024mrd(equipSeparatorType, m_charId, out var _, out var _, out var _));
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
