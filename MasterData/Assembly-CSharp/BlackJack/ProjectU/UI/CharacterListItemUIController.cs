using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterListItemUIController : UIControllerBase
{
	public enum CharacterListItemType
	{
		CharacterList,
		MonterRiver,
		Cfg,
		ImmediateGrade,
		FriendAid,
		CharacterChg,
		Appoint,
		EquipSeparator,
		PVPSeasonData
	}

	private ScrollItemBaseUIController m_scrollItemCtrl;

	private CharacterShowInfo m_showInfo;

	private int m_index;

	private CharacterListItemType m_type;

	public Action<CharacterListItemUIController> EventOnHeroItemClick;

	public Action<CharacterListItemUIController> EventOnCheckBtnClick;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./ConflictState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_conflictState;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityGroup;

	[AutoBind("./QualityGroup/LLR/LLRFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_llrFrameImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./SelectedGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtIndexNum;

	[AutoBind("./SelectedGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectGroupImage;

	[AutoBind("./QualityGreyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityGrayImage;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./StarBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroupBg;

	[AutoBind("./GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeapon;

	[AutoBind("./YuanXi", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reinforceState;

	[AutoBind("./QualityImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvText;

	[AutoBind("./LevelBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lvBg;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./PieceCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pieceText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public RedPointComponent m_redPointComponent;

	[AutoBind("./YellowMark", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_yellowPointComponent;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage;

	[AutoBind("./CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_checkBtn;

	[AutoBind("./AlreadyHaveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_alreadyHave;

	[AutoBind("./FilterIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_collectIcon;

	[AutoBind("./ChuanGong", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_chuanGong;

	[AutoBind("./SpecialGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_specialGroup;

	[AutoBind("./Forbind", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_forbindObj;

	[AutoBind("./InTeam", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inTeamObj;

	[AutoBind("./Bei", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inSpareTeamObj;

	[AutoBind("./LackTip", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_lackTipObj;

	[AutoBind("./Jian", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_recommendGo;

	public bool IsSelected => m_selectImage.gameObject.activeSelf;

	public int IndexCtrl => m_index;

	public CharacterShowInfo ShowInfo => m_showInfo;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
		SetButtonClickListener("m_checkBtn", OnCheckBtnClick);
	}

	public void Initialize(CharacterShowInfo _1, int _1, CharacterListItemType _1 = CharacterListItemType.CharacterList)
	{
		m_showInfo = _1;
		m_index = _1;
		m_type = _1;
		UpdateInfo();
	}

	public void InitializeCharacter(CharacterShowInfo _1, int _1, int _1 = -1)
	{
		m_showInfo = _1;
		m_index = _1;
		m_type = CharacterListItemType.CharacterList;
		UpdateInfo();
		SetSelect(m_index == _1);
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
			m_scrollItemCtrl.Init(this);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	private void UpdateInfo()
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int composeAndUpStarItemId = m_showInfo.m_growInfo.ComposeAndUpStarItemId;
		Rarity rarity = m_showInfo.m_confInfo.Rarity;
		InitHeroPro();
		SetSelect(_1: false);
		m_lvText.text = "";
		int num = 0;
		BagItem bagItem = obj.GamePlayer._0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, composeAndUpStarItemId);
		if (bagItem != null)
		{
			num = bagItem.m_count;
		}
		int composeCount = m_showInfo.m_growInfo.ComposeCount;
		m_nameText.text = ConfigDataUtils._0024kGb(m_showInfo.m_confInfo.NameStrKey);
		m_godWeapon.SetActiveSafely(_1: false);
		m_alreadyHave.SetActiveSafely(_1: false);
		m_collectIcon.SetActiveSafely(_1: false);
		m_reinforceState.SetActiveSafely(_1: false);
		if (m_type == CharacterListItemType.CharacterList)
		{
			UpdateRedPoint();
			m_collectIcon.SetActiveSafely(GameStaticVar.gamePlayer._0024WhD().Contains(m_showInfo.m_confInfo.ID));
		}
		else
		{
			if (m_redPointComponent != null && m_redPointComponent.mRedpoint != null)
			{
				m_redPointComponent.mRedpoint.SetActiveSafely(_1: false);
			}
			if (m_yellowPointComponent != null && m_yellowPointComponent.mRedpoint != null)
			{
				m_yellowPointComponent.mRedpoint.SetActiveSafely(_1: false);
			}
		}
		if (m_type == CharacterListItemType.Cfg)
		{
			StaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_showInfo.m_confInfo.ID) as StaticActor;
			UIUtility.SetGameObjectChildrenActive(m_starGroup, staticActor?._0024FbC() ?? m_showInfo.m_confInfo.InitStar);
			m_alreadyHave.SetActiveSafely(staticActor != null);
			int num2 = staticActor?._0024ReC() ?? 0;
			m_heroIcon.sprite = AssetUtility.GetSprite(m_showInfo.m_confInfo.GetCharacterHeadIconPath(num2));
			rarity = staticActor?._0024IbC() ?? rarity;
			SetQuality(rarity, CharacterUtil.IsURLCollectionChr(m_showInfo.m_confInfo.ID));
			UIUtility.SetCharacterRareBg(m_qualityImage, rarity, m_showInfo.m_confInfo.ID);
			m_stateController.SetToUIStateExtra("Normal");
			m_lvText.text = "1";
			UpdateGodWeapon();
			UpdateReinforceInfo();
			return;
		}
		if (m_showInfo.m_info != null)
		{
			m_lvText.text = m_showInfo.m_info._0024fbC().ToString();
			m_heroIcon.sprite = AssetUtility.GetSprite(m_showInfo.m_confInfo.GetCharacterHeadIconPath(m_showInfo.m_info._0024ReC()));
			SetHeroImage(false, false);
			UIUtility.SetGameObjectChildrenActive(m_starGroup, m_showInfo.m_info._0024FbC());
			m_stateController.SetToUIStateExtra("Normal");
			rarity = m_showInfo.m_info._0024IbC();
			UIUtility.SetCharacterRareBg(m_qualityImage, rarity, m_showInfo.m_info._0024QeC());
			SetQuality(rarity, CharacterUtil.IsURLCollectionChr(m_showInfo.m_confInfo.ID));
			m_llrFrameImage.SetActiveSafely(_1: true);
			UpdateGodWeapon();
			UpdateReinforceInfo();
			UpdateFrameImage();
			return;
		}
		m_heroIcon.sprite = AssetUtility.GetSprite(m_showInfo.m_confInfo.GetCharacterHeadIconPath());
		SetQuality(rarity, CharacterUtil.IsURLCollectionChr(m_showInfo.m_confInfo.ID));
		m_llrFrameImage.SetActiveSafely(_1: false);
		UIUtility.SetCharacterRareBg(m_qualityImage, rarity, m_showInfo.m_confInfo.ID);
		UpdateFrameImage();
		if (num >= composeCount)
		{
			m_stateController.SetToUIStateExtra("CanGet", true);
			m_qualityImage.SetActiveSafely(_1: true);
			SetHeroImage(true, true);
		}
		else if (num > 0)
		{
			m_stateController.SetToUIStateExtra("Piece", true);
			m_qualityImage.SetActiveSafely(_1: true);
			m_pieceText.text = num + "/" + composeCount;
			SetHeroImage(true, false);
		}
		else
		{
			m_stateController.SetToUIStateExtra("None");
			SetHeroImage(true, false);
		}
	}

	public void ShowConflictState()
	{
		if (gameObject.activeSelf)
		{
			m_conflictState.SetToUIStateExtra("Show");
		}
	}

	public void SetCollectionActive(bool _1)
	{
		m_collectIcon.SetActiveSafely(_1);
	}

	private void SetQuality(Rarity _1, bool _1 = false)
	{
		string text = "N";
		switch (_1)
		{
		case Rarity.Rarity_N:
			text = "N";
			break;
		case Rarity.Rarity_R:
			text = "R";
			break;
		case Rarity.Rarity_SR:
			text = "SR";
			break;
		case Rarity.Rarity_SSR:
			text = ((!_1) ? "SSR" : "LLR");
			break;
		}
		m_qualityGroup.SetToUIStateExtra(text);
	}

	private void UpdateGodWeapon()
	{
	}

	private void UpdateReinforceInfo()
	{
		if (m_showInfo.m_info != null && m_showInfo.m_info._0024hCC())
		{
			bool flag = m_showInfo.m_info._0024ICC().Any();
			m_reinforceState.SetToUIStateExtra(flag ? "Light" : "Gray");
		}
	}

	private void UpdateFrameImage()
	{
		int iD = m_showInfo.m_confInfo.ID;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(iD);
		if (m_showInfo.m_info == null || configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_frameImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero");
			return;
		}
		ActorSign actorSign = m_showInfo.m_confInfo.ActorSign;
		bool has3cSkill = false;
		List<int> list = new List<int>();
		list.AddRange(m_showInfo.m_info._0024vCC());
		list.AddRange(m_showInfo.m_info._0024rCC());
		list.ForEach((int num) =>
		{
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(num))
			{
				has3cSkill = true;
			}
		});
		string characterFrameBg = CharacterUIUtility.GetCharacterFrameBg(_1: true, has3cSkill, actorSign);
		m_frameImage.sprite = AssetUtility.GetSprite(characterFrameBg);
	}

	private void UpdateRedPoint()
	{
		if (m_redPointComponent != null)
		{
			m_redPointComponent._0024Dpb(0, m_showInfo.m_confInfo.ID);
			m_redPointComponent._0024cpb();
		}
		if (m_yellowPointComponent != null)
		{
			m_yellowPointComponent._0024Dpb(0, m_showInfo.m_confInfo.ID);
			m_yellowPointComponent._0024cpb();
		}
	}

	public void SetHeroImage(bool _1, bool _1)
	{
		if (_1)
		{
			m_heroIcon.material = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIXCullGray.mat");
		}
		else
		{
			m_heroIcon.material = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/Materials_ABS/UIMaterial/UIXCull.mat");
		}
		if (_1)
		{
			m_heroIcon.color = new Color(0.976f, 0.976f, 0.224f);
		}
		else
		{
			m_heroIcon.color = new Color(1f, 1f, 1f);
		}
	}

	private void InitHeroPro()
	{
		if (m_showInfo.m_info != null)
		{
			ActorSignCareerCtrl.SetInfo(m_showInfo.m_info, m_propertyDummy);
		}
		else
		{
			ActorSignCareerCtrl.SetInfo(m_showInfo.m_confInfo.ID, m_propertyDummy);
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	public void SetSelectIndex(bool _1)
	{
		m_stateController.SetToUIStateExtra(_1 ? "Selected" : "Normal", true);
		m_txtIndexNum.SetActiveSafely(_1: false);
		m_selectGroupImage.SetActiveSafely(_1: false);
	}

	public void SetSelectIndex(int _1)
	{
		if (_1 < 0)
		{
			m_stateController.SetToUIStateExtra("Normal");
			return;
		}
		m_stateController.SetToUIStateExtra("Selected");
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1 + 1);
		if (configDataNumberInfo != null)
		{
			m_txtIndexNum.text = configDataNumberInfo.Complex;
		}
		else
		{
			m_txtIndexNum.text = _1.ToString();
		}
	}

	public void SetCheckBtnActive(bool _1)
	{
		m_checkBtn.SetActiveSafely(_1);
	}

	public void SetLevelAndStarGroup(bool _1)
	{
		m_lvBg.SetActiveSafely(_1);
		m_lvText.SetActiveSafely(_1);
		m_starGroup.SetActiveSafely(_1);
		m_starGroupBg.SetActiveSafely(_1);
		m_llrFrameImage.SetActiveSafely(_1);
		m_alreadyHave.SetActiveSafely(_1);
	}

	public void SetIsChuanGongActor(bool _1)
	{
		m_chuanGong.SetActiveSafely(_1);
	}

	public void SetIsSpecialActor(bool _1)
	{
		m_specialGroup.SetActiveSafely(_1);
	}

	public void SetIsInPvpTeam(bool _1)
	{
		m_inTeamObj.SetActiveSafely(_1);
	}

	public void SetForbid(bool _1)
	{
		m_forbindObj.SetActiveSafely(_1);
	}

	public void SetIsInSparePvpTeam(bool _1)
	{
		m_inSpareTeamObj.SetActiveSafely(_1);
	}

	public void SetIsLackEquipInPvpTeam(bool _1)
	{
		m_lackTipObj.SetActiveSafely(_1);
	}

	private void OnButtonClick()
	{
		if (m_showInfo != null && EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(this);
		}
	}

	private void OnCheckBtnClick(UIControllerBase _1)
	{
		if (EventOnCheckBtnClick != null)
		{
			EventOnCheckBtnClick(this);
		}
	}

	public int ItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}
}
