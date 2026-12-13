using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistSelectItemUIController : UIControllerBase
{
	private BotGameAssistCharInfo m_charInfo;

	private StaticActor m_actor;

	private BotGameAssistUserInfo m_userInfo;

	private readonly CharacterSkillItemUIController[] m_skillCtrls = new CharacterSkillItemUIController[3];

	[AutoBind("./Item/NameTagDummy/FrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./Item/NameTagDummy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Item/HeroItemDummy/HeroItem/FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_frameImage;

	[AutoBind("./Item/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_overallPowerText;

	[AutoBind("./Item/ItemGroup/SkillItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skill1Root;

	[AutoBind("./Item/ItemGroup/SkillItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skill2Root;

	[AutoBind("./Item/ItemGroup/SkillItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skill3Root;

	[AutoBind("./Item/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_inspectBtn;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./Item/HeroItemDummy/HeroItem/GodWeapon", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godWeapon;

	[AutoBind("./Item/HeroItemDummy/HeroItem/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityGroup;

	[AutoBind("./Item/HeroItemDummy/HeroItem/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Item/HeroItemDummy/HeroItem/QualityImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Item/HeroItemDummy/HeroItem/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starGroup;

	[AutoBind("./Item/HeroItemDummy/HeroItem/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Item/HeroItemDummy/HeroItem/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Item/HeroItemDummy/HeroItem/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Item/Season/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./Item/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	[AutoBind("./Item/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankStateCtrl;

	[AutoBind("./Item/SelectImag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	private const int MaxSkillCount = 3;

	public int CharId => m_charInfo._0024Zfb();

	public string UserId => m_charInfo.UserId;

	public event Action<BotGameAssistCharInfo> EventOnInspectBtnClick;

	public event Action<string, string, int> EventOnHelperSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_skill1Root, _1: false);
		m_skillCtrls[0] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset, m_skill2Root, _1: false);
		m_skillCtrls[1] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject2);
		GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(asset, m_skill3Root, _1: false);
		m_skillCtrls[2] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject3);
	}

	public void Init()
	{
		m_inspectBtn.onClick.RemoveListener(OnInspectBtnClick);
		m_inspectBtn.onClick.AddListener(OnInspectBtnClick);
		m_selectBtn.onClick.RemoveListener(OnHelperSelect);
		m_selectBtn.onClick.AddListener(OnHelperSelect);
		m_skillCtrls[0] = m_skill1Root.GetComponentInChildren<CharacterSkillItemUIController>();
		m_skillCtrls[1] = m_skill2Root.GetComponentInChildren<CharacterSkillItemUIController>();
		m_skillCtrls[2] = m_skill3Root.GetComponentInChildren<CharacterSkillItemUIController>();
	}

	public void SetSelectState(bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Selected" : "Normal");
	}

	public void UpdateHelperSelectItem(int _1, BotGameAssistCharInfo _1, BotGameAssistUserInfo _1)
	{
		m_charInfo = _1;
		m_userInfo = _1;
		m_actor = StaticActor.Builder._0024PoB(m_charInfo.CharInfo) as StaticActor;
		CharSimpleInfo charSimpleInfo = m_actor._0024nLD();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charInfo._0024Zfb());
		if (configDataCharacterInfo != null)
		{
			m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_charInfo.CharInfo.m_currentSkin));
			ActorSignCareerCtrl.SetInfo(m_charInfo.CharInfo, m_propertyDummy);
			m_nameText.text = ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey);
			m_levelValueText.text = m_charInfo.CharInfo.m_level.ToString();
		}
		Rarity rarity = m_actor._0024EFC();
		int charId = m_charInfo.CharInfo.m_charId;
		UpdateQuality(rarity, charId);
		UIUtility.SetCharacterRareBg(m_qualityImage, rarity, charId);
		UpdateGodWeapon(charSimpleInfo);
		Update3CFrame(charSimpleInfo);
		m_starGroup.SetToUIStateExtra(m_actor._0024BFC().ToString());
		UpdateSkillInfo(charSimpleInfo);
		m_playerNameText.text = _1.UserInfoRT.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.UserInfoRT.EquipTitleId);
		m_overallPowerText.text = m_actor._0024dJC().ToString();
		if (m_userInfo != null)
		{
			CommonUIStateController rankStateCtrl = m_rankStateCtrl;
			string text;
			if (m_userInfo.Rank == 1)
			{
				text = "one";
			}
			else if (m_userInfo.Rank == 2)
			{
				text = "two";
			}
			else
			{
				text = ((m_userInfo.Rank == 3) ? "three" : "Num");
			}
			rankStateCtrl.SetToUIStateExtra(text);
			m_rankText.SetTextSafely(m_userInfo.Rank);
		}
		m_seasonText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaSeasonNumber), UIUtility.GetChineseNumbers(_1)));
	}

	private void UpdateSkillInfo(CharSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		CharacterSkillItemUIController[] skillCtrls = m_skillCtrls;
		for (int i = 0; i < skillCtrls.Length; i++)
		{
			skillCtrls[i].gameObject.SetActiveSafely(_1: false);
		}
		int num = 0;
		foreach (int selectedActiveSkillId in _1.SelectedActiveSkillIds)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(selectedActiveSkillId);
			if (configDataSkillInfo != null && configDataSkillInfo.IsDisplayOnUI)
			{
				m_skillCtrls[num].SetActiveSafely(_1: true);
				m_skillCtrls[num].ShowSkillItemInfo(selectedActiveSkillId, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, false);
				m_skillCtrls[num].SetCostGroupActive(_1: true);
				num++;
			}
		}
		foreach (int selectedPassiveSkillId in _1.SelectedPassiveSkillIds)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(selectedPassiveSkillId);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillCtrls[num].SetActiveSafely(_1: true);
				m_skillCtrls[num].ShowSkillItemInfo(selectedPassiveSkillId, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, false);
				m_skillCtrls[num].SetCostGroupActive(_1: true);
				num++;
			}
		}
	}

	private void UpdateQuality(Rarity _1, int _1)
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
			text = (CharacterUtil.IsURLCollectionChr(_1) ? "LLR" : "SSR");
			break;
		}
		m_qualityGroup.SetToUIStateExtra(text);
	}

	private void UpdateGodWeapon(CharSimpleInfo _1)
	{
		if (_1 == null || _1.DivineWeaponSimpleInfo == null)
		{
			m_godWeapon.SetActiveSafely(_1: false);
			return;
		}
		if (_1.DivineWeaponSimpleInfo.SkillUnitId == 0)
		{
			m_godWeapon.SetActiveSafely(_1: false);
			return;
		}
		if (_1.WeaponInstanceInfo != null)
		{
			int weaponId = _1.WeaponInstanceInfo.WeaponId;
			ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(weaponId);
			if (configDataCharacterWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo.IsFake)
			{
				m_godWeapon.SetActiveSafely(_1: false);
				return;
			}
		}
		int skillUnitLevel = _1.DivineWeaponSimpleInfo.SkillUnitLevel;
		m_godWeapon.SetActiveSafely(_1: true);
		m_godWeapon.SetToUIStateExtra((skillUnitLevel > 0) ? "Light" : "Gray");
	}

	private void Update3CFrame(CharSimpleInfo _1)
	{
		int charId = _1.CharId;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataInnerForceCharacterInfo(charId);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_frameImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero");
			return;
		}
		ActorSign actorSign = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(charId).ActorSign;
		bool haveInnerForceArcaneSkill = _1.HaveInnerForceArcaneSkill;
		string characterFrameBg = CharacterUIUtility.GetCharacterFrameBg(_1: true, haveInnerForceArcaneSkill, actorSign);
		m_frameImage.sprite = AssetUtility.GetSprite(characterFrameBg);
	}

	private void OnInspectBtnClick()
	{
		if (EventOnInspectBtnClick != null)
		{
			EventOnInspectBtnClick(m_charInfo);
		}
	}

	private void OnHelperSelect()
	{
		if (EventOnHelperSelect != null)
		{
			string userId = m_charInfo.UserId;
			string arg = m_userInfo.UserInfoRT.Name;
			int arg2 = m_charInfo._0024Zfb();
			EventOnHelperSelect(userId, arg, arg2);
		}
	}
}
