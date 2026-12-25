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

	public int CharId => m_charInfo._0024Fgb();

	public string UserId => m_charInfo.UserId;

	public event Action<BotGameAssistCharInfo> EventOnInspectBtnClick;

	public event Action<string, string, int> EventOnHelperSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		GameObject p = GameObjectInstanteUtil.Instantiate(asset, m_skill1Root, p3: false);
		m_skillCtrls[0] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p);
		GameObject p2 = GameObjectInstanteUtil.Instantiate(asset, m_skill2Root, p3: false);
		m_skillCtrls[1] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p2);
		GameObject p3 = GameObjectInstanteUtil.Instantiate(asset, m_skill3Root, p3: false);
		m_skillCtrls[2] = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p3);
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

	public void SetSelectState(bool p1)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Selected" : "Normal");
	}

	public void UpdateHelperSelectItem(int p1, BotGameAssistCharInfo p2, BotGameAssistUserInfo p3)
	{
		m_charInfo = p2;
		m_userInfo = p3;
		m_actor = StaticActor.Builder._0024yOB(m_charInfo.CharInfo) as StaticActor;
		CharSimpleInfo p4 = m_actor._0024pMD();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charInfo._0024Fgb());
		if (configDataCharacterInfo != null)
		{
			m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(m_charInfo.CharInfo.m_currentSkin));
			ActorSignCareerCtrl.SetInfo(m_charInfo.CharInfo, m_propertyDummy);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			m_levelValueText.text = m_charInfo.CharInfo.m_level.ToString();
		}
		Rarity rarity = m_actor._0024aGC();
		int charId = m_charInfo.CharInfo.m_charId;
		UpdateQuality(rarity, charId);
		UIUtility.SetCharacterRareBg(m_qualityImage, rarity, charId);
		UpdateGodWeapon(p4);
		Update3CFrame(p4);
		m_starGroup.SetToUIStateExtra(m_actor._0024xgC().ToString());
		UpdateSkillInfo(p4);
		m_playerNameText.text = p3.UserInfoRT.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p3.UserInfoRT.EquipTitleId);
		m_overallPowerText.text = m_actor._0024AKC().ToString();
		if (m_userInfo != null)
		{
			CommonUIStateController rankStateCtrl = m_rankStateCtrl;
			string p5;
			if (m_userInfo.Rank == 1)
			{
				p5 = "one";
			}
			else if (m_userInfo.Rank == 2)
			{
				p5 = "two";
			}
			else
			{
				p5 = ((m_userInfo.Rank == 3) ? "three" : "Num");
			}
			rankStateCtrl.SetToUIStateExtra(p5);
			m_rankText.SetTextSafely(m_userInfo.Rank);
		}
		m_seasonText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSeasonNumber), UIUtility.GetChineseNumbers(p1)));
	}

	private void UpdateSkillInfo(CharSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		CharacterSkillItemUIController[] skillCtrls = m_skillCtrls;
		for (int i = 0; i < skillCtrls.Length; i++)
		{
			skillCtrls[i].gameObject.SetActiveSafely(p2: false);
		}
		int num = 0;
		foreach (int selectedActiveSkillId in p1.SelectedActiveSkillIds)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(selectedActiveSkillId);
			if (configDataSkillInfo != null && configDataSkillInfo.IsDisplayOnUI)
			{
				m_skillCtrls[num].SetActiveSafely(p2: true);
				m_skillCtrls[num].ShowSkillItemInfo(selectedActiveSkillId, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: false);
				m_skillCtrls[num].SetCostGroupActive(p1: true);
				num++;
			}
		}
		foreach (int selectedPassiveSkillId in p1.SelectedPassiveSkillIds)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(selectedPassiveSkillId);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillCtrls[num].SetActiveSafely(p2: true);
				m_skillCtrls[num].ShowSkillItemInfo(selectedPassiveSkillId, SkillTypeEnum.PassiveSkill, SkillStatus.Learned, p4: false);
				m_skillCtrls[num].SetCostGroupActive(p1: true);
				num++;
			}
		}
	}

	private void UpdateQuality(Rarity p1, int p2)
	{
		string p3 = "N";
		switch (p1)
		{
		case Rarity.Rarity_N:
			p3 = "N";
			break;
		case Rarity.Rarity_R:
			p3 = "R";
			break;
		case Rarity.Rarity_SR:
			p3 = "SR";
			break;
		case Rarity.Rarity_SSR:
			p3 = (CharacterUtil.IsURLCollectionChr(p2) ? "LLR" : "SSR");
			break;
		}
		m_qualityGroup.SetToUIStateExtra(p3);
	}

	private void UpdateGodWeapon(CharSimpleInfo p1)
	{
		if (p1 == null || p1.DivineWeaponSimpleInfo == null)
		{
			m_godWeapon.SetActiveSafely(p2: false);
			return;
		}
		if (p1.DivineWeaponSimpleInfo.SkillUnitId == 0)
		{
			m_godWeapon.SetActiveSafely(p2: false);
			return;
		}
		if (p1.WeaponInstanceInfo != null)
		{
			int weaponId = p1.WeaponInstanceInfo.WeaponId;
			ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(weaponId);
			if (configDataCharacterWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo.IsFake)
			{
				m_godWeapon.SetActiveSafely(p2: false);
				return;
			}
		}
		int skillUnitLevel = p1.DivineWeaponSimpleInfo.SkillUnitLevel;
		m_godWeapon.SetActiveSafely(p2: true);
		m_godWeapon.SetToUIStateExtra((skillUnitLevel > 0) ? "Light" : "Gray");
	}

	private void Update3CFrame(CharSimpleInfo p1)
	{
		int charId = p1.CharId;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataInnerForceCharacterInfo(charId);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_frameImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero");
			return;
		}
		ActorSign actorSign = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(charId).ActorSign;
		bool haveInnerForceArcaneSkill = p1.HaveInnerForceArcaneSkill;
		string characterFrameBg = CharacterUIUtility.GetCharacterFrameBg(p1: true, haveInnerForceArcaneSkill, actorSign);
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
			int arg2 = m_charInfo._0024Fgb();
			EventOnHelperSelect(userId, arg, arg2);
		}
	}
}
