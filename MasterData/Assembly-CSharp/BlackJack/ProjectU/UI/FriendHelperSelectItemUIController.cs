using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendHelperSelectItemUIController : UIControllerBase
{
	private FriendAidCharSimpleInfo m_aidCharInfo;

	private readonly CharacterSkillItemUIController[] m_skillCtrls = new CharacterSkillItemUIController[3];

	[AutoBind("./Item/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Item/HeroItemDummy/HeroItem/FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_frameImage;

	[AutoBind("./Item/BorderImage2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_relationText;

	[AutoBind("./Item/PersonalReputation/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selfFameText;

	[AutoBind("./Item/OtherReputation/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_helperFameText;

	[AutoBind("./Item/FrameState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_frameStateCtrl;

	[AutoBind("./Item/FrameState/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lastLoginTimeText;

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

	private const int MaxSkillCount = 3;

	public event Action<FriendAidCharSimpleInfo> EventOnInspectBtnClick;

	public event Action<string, string, bool, int> EventOnFriendHelperSelect;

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
		SetButtonClickListener("m_inspectBtn", OnInspectBtnClick);
		SetButtonClickListener("m_selectBtn", OnFriendHelperSelect);
	}

	public void UpdateFriendHelperSelectItem(FriendAidCharSimpleInfo p1)
	{
		m_aidCharInfo = p1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharSimpleInfo.CharId);
		if (configDataCharacterInfo != null)
		{
			m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(p1.CharSimpleInfo.SkinId));
			ActorSignCareerCtrl.SetInfo(p1.CharSimpleInfo, m_propertyDummy);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			m_levelValueText.text = p1.CharSimpleInfo.CharLevel.ToString();
		}
		Rarity rarity = p1.CharSimpleInfo._0024HGb();
		int charId = p1.CharSimpleInfo.CharId;
		UpdateQuality(rarity, charId);
		UIUtility.SetCharacterRareBg(m_qualityImage, rarity, charId);
		UpdateGodWeapon();
		Update3CFrame(p1);
		m_starGroup.SetToUIStateExtra(p1.CharSimpleInfo.Star.ToString());
		UpdateSkillInfo(p1);
		m_playerNameText.text = p1.UserName;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.EquipTitleId);
		m_relationText.text = ConfigDataUtils._0024thb(p1.IsFriend ? StringTableId.StringTableId_FriendTip1 : StringTableId.StringTableId_Stranger);
		int num = ConfigDataUtils._0024Uhb(p1.IsFriend ? ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithFriend : ConfigableConstId.ConfigableConstId_FriendAssistanceSelfRewardWithStranger);
		m_selfFameText.text = num.ToString();
		int num2 = ConfigDataUtils._0024Uhb(p1.IsFriend ? ConfigableConstId.ConfigableConstId_FriendAssistanceFriendReward : ConfigableConstId.ConfigableConstId_FriendAssistanceStrangerReward);
		m_helperFameText.text = num2.ToString();
		if (p1.Online)
		{
			m_frameStateCtrl.SetToUIStateExtra("Online");
			m_lastLoginTimeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FriendOnline);
		}
		else
		{
			m_frameStateCtrl.SetToUIStateExtra("Offline");
			TimeSpan p2 = GameStaticVar.playerContext.GetCurrServerTime() - p1.LogoutTime;
			m_lastLoginTimeText.text = UIUtility.TimeSpanToString5(p2);
		}
		m_overallPowerText.text = p1.BattlePower.ToString();
	}

	private void UpdateSkillInfo(FriendAidCharSimpleInfo p1)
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
		foreach (int selectedActiveSkillId in p1.CharSimpleInfo.SelectedActiveSkillIds)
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
		foreach (int selectedPassiveSkillId in p1.CharSimpleInfo.SelectedPassiveSkillIds)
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

	private void UpdateGodWeapon()
	{
		if (m_aidCharInfo.CharSimpleInfo == null || m_aidCharInfo.CharSimpleInfo.DivineWeaponSimpleInfo == null)
		{
			m_godWeapon.SetActiveSafely(p2: false);
			return;
		}
		if (m_aidCharInfo.CharSimpleInfo.DivineWeaponSimpleInfo.SkillUnitId == 0)
		{
			m_godWeapon.SetActiveSafely(p2: false);
			return;
		}
		if (m_aidCharInfo.CharSimpleInfo.WeaponInstanceInfo != null)
		{
			int weaponId = m_aidCharInfo.CharSimpleInfo.WeaponInstanceInfo.WeaponId;
			ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(weaponId);
			if (configDataCharacterWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo != null && configDataCharacterWeaponInfo.DivineWeaponInfo.IsFake)
			{
				m_godWeapon.SetActiveSafely(p2: false);
				return;
			}
		}
		int skillUnitLevel = m_aidCharInfo.CharSimpleInfo.DivineWeaponSimpleInfo.SkillUnitLevel;
		m_godWeapon.SetActiveSafely(p2: true);
		m_godWeapon.SetToUIStateExtra((skillUnitLevel > 0) ? "Light" : "Gray");
	}

	private void Update3CFrame(FriendAidCharSimpleInfo p1)
	{
		int charId = p1.CharId;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataInnerForceCharacterInfo(charId);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_frameImage.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_Hero.png@Frame_Hero");
			return;
		}
		ActorSign actorSign = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(charId).ActorSign;
		bool haveInnerForceArcaneSkill = p1.CharSimpleInfo.HaveInnerForceArcaneSkill;
		string characterFrameBg = CharacterUIUtility.GetCharacterFrameBg(p1: true, haveInnerForceArcaneSkill, actorSign);
		m_frameImage.sprite = AssetUtility.GetSprite(characterFrameBg);
	}

	private void OnInspectBtnClick(UIControllerBase p1)
	{
		if (EventOnInspectBtnClick != null)
		{
			EventOnInspectBtnClick(m_aidCharInfo);
		}
	}

	private void OnFriendHelperSelect(UIControllerBase p1)
	{
		if (EventOnFriendHelperSelect != null)
		{
			string userId = m_aidCharInfo.UserId;
			string userName = m_aidCharInfo.UserName;
			bool isFriend = m_aidCharInfo.IsFriend;
			int charId = m_aidCharInfo.CharSimpleInfo.CharId;
			EventOnFriendHelperSelect(userId, userName, isFriend, charId);
		}
	}
}
