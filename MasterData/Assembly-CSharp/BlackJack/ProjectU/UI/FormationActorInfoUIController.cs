using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FormationActorInfoUIController : UIControllerBase
{
	public Action<int, int, int, int> EventOnGodDemonChangeSlotChar;

	public Action EventOnGodDemonSlotCharChangeClose;

	public Func<List<FormationStaticActor>> GetFormationListFunc;

	private StaticActor m_staticActor;

	private BattleActorInfo m_battleActor;

	private ConfigDataCharacterInfo m_charConf;

	private bool m_isFriendAidActor;

	private CharacterDetailDataType m_charDataType;

	private List<int> m_formulationCharIdList;

	private bool m_isCharShow;

	private bool m_isEquipShow;

	private bool m_positionIsLeft = true;

	private bool m_enablePreBattleQuickChange;

	private SkillDescUIController m_descUIController;

	private FormationActorEquipInfoUIController m_leftEquipUICtrl;

	private FormationActorEquipInfoUIController m_rightEquipUICtrl;

	private FormationActorEquipHunLianUIController m_leftHunLianUICtrl;

	private FormationActorEquipHunLianUIController m_rightHunLianUICtrl;

	private readonly List<SkillUIItem> m_skillItems = new List<SkillUIItem>();

	[AutoBind(".", AutoBindAttribute.InitState.Inactive, false)]
	protected CommonUIStateController m_mainRootUIController;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_positionUIState;

	[AutoBind("./MainRoot/TopActorInfo/TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_typeGroup;

	[AutoBind("./MainRoot/TopActorInfo/ActorIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_actorHeadIcon;

	[AutoBind("./MainRoot/TopActorInfo/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBar;

	[AutoBind("./MainRoot/TopActorInfo/BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./MainRoot/TopActorInfo/BloodBar/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_extraBloodFill;

	[AutoBind("./MainRoot/TopActorInfo/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_extraCostGroup;

	[AutoBind("./MainRoot/TopActorInfo/CostGroup/CostItem/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_extraCostNumText;

	[AutoBind("./MainRoot/TopActorInfo/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./MainRoot/TopActorInfo/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldText;

	[AutoBind("./MainRoot/TopActorInfo/ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./MainRoot/TopActorInfo/ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./MainRoot/TopActorInfo/RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiBar;

	[AutoBind("./MainRoot/TopActorInfo/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./MainRoot/TopActorInfo/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./MainRoot/TopActorInfo/NameRoot/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackRangeValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/PhysicalAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalAttackValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/PhysicalArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalArmorValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/Craft/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_craftValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_movementValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_movementDesc;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_movementIcon;

	[AutoBind("./MainRoot/CenterBasicInfo/RightContainer/MagicAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicAttackValue;

	[AutoBind("./MainRoot/CenterBasicInfo/RightContainer/MagicArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicArmorValue;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillDescButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillDescButton;

	[AutoBind("./MainRoot/BottomSkillInfo/TalentPassiveSkill", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_talentSkill;

	[AutoBind("./MainRoot/BottomSkillInfo/TalentPassiveSkill/Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_talentSkillImage;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill1;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill2;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_activeSkill3;

	[AutoBind("./MainRoot/ChangeSkillBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_changeSkillButton;

	[AutoBind("./MainRoot/ArrowRoot/ArrowRight", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_arrowRight;

	[AutoBind("./MainRoot/ArrowRoot/ArrowLeft", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_arrowLeft;

	[AutoBind("./MainRoot/ArrowRoot/HunLianRight", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_hunLianRightBtn;

	[AutoBind("./MainRoot/ArrowRoot/HunLianLeft", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_hunLianLeftBtn;

	[AutoBind("./EquipDetailInfo_Left", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipDetailInfoLeft;

	[AutoBind("./EquipDetailInfo_Left_Long", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipDetailInfoLeftLong;

	[AutoBind("./EquipDetailInfo_Right", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipDetailInfoRight;

	[AutoBind("./EquipDetailInfo_Right_Long", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_equipDetailInfoRightLong;

	[AutoBind("./HunLianInfo_Left", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_hunLianLeftPanel;

	[AutoBind("./HunLianInfo_Right", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_hunLianRightPanel;

	[AutoBind("./MainRoot/GMInfo", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_gMInfo;

	[AutoBind("./MainRoot/GMInfo/starsoul", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_starsoulGMText;

	[AutoBind("./MainRoot/GMInfo/weapon", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_weaponGMText;

	private bool IsGodDemon
	{
		get
		{
			if (m_battleActor != null)
			{
				return GodDemonUIUtil.IsGodDemon(m_battleActor.ActorSign);
			}
			if (m_staticActor != null)
			{
				return GodDemonUIUtil.IsGodDemon(m_staticActor._0024gbC());
			}
			if (m_charConf != null)
			{
				return GodDemonUIUtil.IsGodDemon(m_charConf.ID);
			}
			return false;
		}
	}

	private bool IsOwnerActor
	{
		get
		{
			if (m_battleActor == null && m_staticActor == null)
			{
				return false;
			}
			BattleActorInfo battleActor = m_battleActor;
			int num = battleActor?.CharacterId ?? m_staticActor._0024QeC();
			bool flag;
			if (!BattleHelper._0024NUb())
			{
				flag = BattleHelper._0024pUb() || ((BattleStaticVar.battleType != BattleType.BattleType_SkillEffectPreview) ? (GameStaticVar.gamePlayer._0024ahD(num) != null) : (battleActor != null && TeamUtility.IsHostTeamActor(battleActor)));
			}
			else
			{
				int curActivityEntryId = YunShanBigMapUIUtil.GetCurActivityEntryId();
				flag = GameStaticVar.gamePlayer._0024ozd(curActivityEntryId, num) != null;
			}
			if (battleActor != null)
			{
				flag &= TeamUtility.IsHostTeamActor(battleActor);
			}
			bool flag2 = battleActor?._0024Utb() ?? false;
			if (flag && !flag2)
			{
				return !m_isFriendAidActor;
			}
			return false;
		}
	}

	private bool IsEditActor
	{
		get
		{
			if (!m_enablePreBattleQuickChange)
			{
				return false;
			}
			return IsOwnerActor;
		}
	}

	private bool IsPreviewActor
	{
		get
		{
			if (m_battleActor == null && m_staticActor == null)
			{
				return false;
			}
			BattleActorInfo battleActor = m_battleActor;
			bool isOwnerActor = IsOwnerActor;
			bool flag = battleActor?._0024Utb() ?? false;
			if (!(isOwnerActor | flag))
			{
				return m_isFriendAidActor;
			}
			return true;
		}
	}

	public event Action EventOnChangeSoulStoneBtnClick;

	public event Action EventOnChangeAccessoriesBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitEquipDetailPanel(m_equipDetailInfoLeft);
		InitEquipDetailPanel(m_equipDetailInfoLeftLong);
		InitEquipDetailPanel(m_equipDetailInfoRight);
		InitEquipDetailPanel(m_equipDetailInfoRightLong);
		SetButtonClickListener("m_arrowRight", OnClickEquipDetailButton);
		SetButtonClickListener("m_arrowLeft", OnClickEquipDetailButton);
		SetButtonClickListener("m_hunLianRightBtn", OnClickGodDemonDetailButton);
		SetButtonClickListener("m_hunLianLeftBtn", OnClickGodDemonDetailButton);
		SetButtonClickListener("m_skillDescButton", OnClickSkillDescButton);
		m_mainRootUIController.SetToUIStateExtra("Close", true);
		m_isCharShow = false;
		Singleton<EventManager>.Instance._0024ONb<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill3));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill2));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SkillUIItem>(m_activeSkill1));
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024rNb<int, SkillTypeEnum, int, bool>(EventID.Formation_UpdateActorSkill, OnActorSkillChange);
		m_isCharShow = false;
		m_isEquipShow = false;
		m_charConf = null;
		m_isFriendAidActor = false;
		base.Clear();
		if (m_descUIController != null)
		{
			m_descUIController.Clear();
		}
		if (m_leftEquipUICtrl != null)
		{
			m_leftEquipUICtrl.Clear();
			m_leftEquipUICtrl.EventOnChangeSoulStonePackBtnClick -= OnChangeSoulStonePack;
			m_leftEquipUICtrl.EventOnChangeAccessoriesBtnClick -= OnChangeAccessories;
		}
		if (m_rightEquipUICtrl != null)
		{
			m_rightEquipUICtrl.Clear();
			m_rightEquipUICtrl.EventOnChangeSoulStonePackBtnClick -= OnChangeSoulStonePack;
			m_rightEquipUICtrl.EventOnChangeAccessoriesBtnClick -= OnChangeAccessories;
		}
	}

	public void ShowAndUpdateInfo(StaticActor _1, Vector2? _1 = null, bool _1 = true, bool _1 = false, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		StaticActorSourceFromType staticActorSourceFromType = ((m_staticActor != null) ? m_staticActor._0024PGD() : StaticActorSourceFromType.Character);
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = _1;
		m_charDataType = _1;
		m_enablePreBattleQuickChange = _1;
		if (m_staticActor == null)
		{
			return;
		}
		StaticActorSourceFromType staticActorSourceFromType2 = m_staticActor._0024PGD();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_staticActor._0024QeC());
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != m_staticActor._0024QeC() || staticActorSourceFromType != staticActorSourceFromType2;
		m_charConf = configDataCharacterInfo;
		m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataCharacterInfo.GetCharacterHeadIconPath(m_staticActor._0024ReC()));
		m_bloodText.text = string.Format("{0}/{0}", m_staticActor._0024akC());
		m_bloodBar.value = 1f;
		m_levelText.text = m_staticActor._0024fbC().ToString();
		m_name.text = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		m_typeGroup.SetToUIStateExtra("We");
		if (configDataCharacterInfo.ShieldId != 0)
		{
			m_shieldBar.SetActiveSafely(_1: true);
			m_shieldBar.value = 0f;
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, 0, 0);
			m_shieldText.text = $"0/{m_staticActor._0024bkC()}";
		}
		else
		{
			m_shieldBar.SetActiveSafely(_1: false);
		}
		if (_1._0024ibC() == CareerType.CareerType_Rider)
		{
			m_shiBar.SetActiveSafely(_1: true);
			m_shiBar.value = 0f;
		}
		else
		{
			m_shiBar.SetActiveSafely(_1: false);
		}
		ActorSignCareerCtrl.SetInfo(m_staticActor, m_propertyDummy);
		ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024qHd();
		if (configDataSkillRangeInfo != null)
		{
			string text = (configDataCharacterInfo.IsGiantism ? configDataSkillRangeInfo.BossSkillSelectRangeStrKey : configDataSkillRangeInfo.SkillSelectRangeStrKey);
			m_attackRangeValue.text = ConfigDataUtils._0024kGb(text);
		}
		else
		{
			m_attackRangeValue.text = "Config Error";
		}
		m_physicalAttackValue.text = m_staticActor.GetAttack().ToString();
		m_physicalArmorValue.text = m_staticActor._0024WAC().ToString();
		m_craftValue.text = m_staticActor._0024xub().ToString();
		UIUtility.SetCharMoveTypeInfo(m_staticActor._0024QeC(), (float)(int)(long)m_staticActor._0024AbC() / 1000f, m_movementValue, m_movementDesc, m_movementIcon);
		m_magicAttackValue.text = m_staticActor.GetSpirit().ToString();
		m_magicArmorValue.text = m_staticActor._0024XAC().ToString();
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (int item in m_staticActor._0024OCC())
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(item);
			if (configDataSkillInfo != null)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill, m_staticActor, m_battleActor);
				num++;
			}
		}
		foreach (int item2 in m_staticActor._0024sCC())
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item2);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill, m_staticActor, m_battleActor);
				num++;
			}
		}
		m_talentSkill.SetActiveSafely(_1: false);
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_staticActor._0024ckC());
		if (configDataPassiveSkillInfo2 != null)
		{
			m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(m_staticActor, configDataPassiveSkillInfo2.Icon));
			m_talentSkill.SetActiveSafely(_1: true);
		}
		UpdateInfo(flag, _1, _1, _1);
		UpdateExtraBloodInfo(_1._0024QeC());
		UpdateGmInfoUI(_1);
	}

	public void ShowAndUpdateInfoWithBattleActor(BattleActorInfo _1, Vector2? _1 = null, bool _1 = true, bool _1 = false, StaticActor _1 = null, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		StaticActorSourceFromType staticActorSourceFromType = ((m_staticActor != null) ? m_staticActor._0024PGD() : StaticActorSourceFromType.Character);
		BattleActorInfoManager.Instance.UpdateActorHp(_1.BattleActor);
		m_enablePreBattleQuickChange = _1;
		m_isCharShow = true;
		m_battleActor = _1;
		m_staticActor = _1;
		m_charDataType = _1;
		if (m_battleActor != null)
		{
			StaticActorSourceFromType staticActorSourceFromType2 = ((m_staticActor != null) ? m_staticActor._0024PGD() : StaticActorSourceFromType.Character);
			bool flag = m_charConf == null || m_charConf.ID != m_battleActor.CharacterId || !_1.BattleActor._0024jeC() || staticActorSourceFromType != staticActorSourceFromType2;
			m_charConf = m_battleActor.CharacterInfo;
			m_actorHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1.CharacterShowInfo.Head);
			m_bloodText.text = $"{_1.Hp}/{_1.MaxHp}";
			m_bloodBar.value = (float)_1.Hp * 1f / (float)_1.MaxHp;
			m_levelText.text = _1.Level.ToString();
			m_name.text = _1.Name;
			string text;
			if (CharacterUtil.IsURLCollectionChr(_1.CharacterId))
			{
				text = "DianCang";
			}
			else if (TeamUtility.IsHostTeamActorId(_1.ActorId))
			{
				text = "We";
			}
			else
			{
				text = (TeamUtility.IsFriendTeamActorId(_1.ActorId) ? "Friend" : "Enemy");
			}
			m_typeGroup.SetToUIStateExtra(text);
			m_shieldBar.SetActiveSafely(_1._0024ntb());
			if (_1._0024ntb())
			{
				m_shieldBar.value = ((_1.MaxShield == 0) ? 0f : ((float)_1.Shield * 1f / (float)_1.MaxShield));
				BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, _1.Shield, _1.ShieldLifeTime);
				m_shieldText.text = $"{_1.Shield}/{_1.MaxShield}";
			}
			m_shiBar.SetActiveSafely(_1.CareerType == CareerType.CareerType_Rider);
			if (_1.CareerType == CareerType.CareerType_Rider)
			{
				m_shiBar.value = (float)_1.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(_1.CharacterId);
			}
			ActorSignCareerCtrl.SetInfo(m_battleActor, m_propertyDummy);
			ActorSkillBase normalSkill = _1.NormalSkill;
			ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(normalSkill._0024fEA());
			if (skillRangeInfoBySkillFormType != null)
			{
				string text2 = (m_charConf.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
				m_attackRangeValue.text = ConfigDataUtils._0024kGb(text2);
			}
			m_physicalAttackValue.text = normalSkill._0024MdA().ToString();
			m_physicalArmorValue.text = normalSkill._0024OdA().ToString();
			m_craftValue.text = ((int)(long)normalSkill._0024ndA() / 10).ToString();
			UIUtility.SetCharMoveTypeInfo(_1.CharacterId, _1._0024ktb(), m_movementValue, m_movementDesc, m_movementIcon);
			m_magicAttackValue.text = normalSkill._0024odA().ToString();
			m_magicArmorValue.text = normalSkill._0024pdA().ToString();
			m_talentSkill.SetActiveSafely(_1: true);
			InitializeActorSkills(_1.ActorId);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1.TalentPassiveSkillId);
			if (configDataPassiveSkillInfo != null)
			{
				m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(m_staticActor, configDataPassiveSkillInfo.Icon));
				m_talentSkill.SetActiveSafely(_1: true);
			}
			else
			{
				m_talentSkill.SetActiveSafely(_1: false);
			}
			UpdateInfo(flag, _1, _1, _1);
			UpdateExtraBloodInfo(_1.CharacterId);
		}
	}

	private void UpdateInfo(bool _1, Vector2? _1 = null, bool _1 = true, bool _1 = false)
	{
		m_positionUIState.SetActiveSafely(_1: true);
		bool positionIsLeft = m_positionIsLeft;
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x > (float)Screen.width / 2f;
			m_positionUIState.SetToUIStateExtra(m_positionIsLeft ? "Left" : "Right");
		}
		m_mainRootUIController.SetToUIStateExtra("Show", !_1 && m_isFriendAidActor == _1);
		if (_1 || m_isFriendAidActor != _1)
		{
			m_isFriendAidActor = _1;
			CloseActorEquip();
		}
		SetActorEquipDetailCtrl(_1);
		bool flag = TryUpdateGodDemonHunLian();
		bool isPreviewActor = IsPreviewActor;
		bool flag2 = !flag && isPreviewActor && (m_isEquipShow || IsShowQuickEquipChange());
		if (flag2)
		{
			UpdateEquipmentsPanel(positionIsLeft != m_positionIsLeft);
		}
		UpdateEquipDetailButtonState(!(flag | flag2));
		m_changeSkillButton.SetActiveSafely(isPreviewActor);
	}

	public void ShowAndUpdateInfoWithCharId(int _1, int _1 = 0, Vector2? _1 = null, bool _1 = true, bool _1 = false)
	{
		m_isCharShow = true;
		m_battleActor = null;
		m_staticActor = null;
		m_enablePreBattleQuickChange = _1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = m_charConf == null || m_charConf.ID != _1;
		m_charConf = configDataCharacterInfo;
		ConfigDataCharPropertiesTemplate charPropTemplateInfo = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
		if (charPropTemplateInfo == null)
		{
			return;
		}
		Func<PropertiesId, int> func = (PropertiesId propertiesId) =>
		{
			foreach (CommonPropertyInfo properties in charPropTemplateInfo.PropertiesList)
			{
				if (properties.Id == propertiesId)
				{
					return properties.Value;
				}
			}
			return 0;
		};
		if (_1 <= 0)
		{
			_1 = charPropTemplateInfo.StartLevel;
		}
		m_actorHeadIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		m_bloodText.text = string.Format("{0}/{0}", func(PropertiesId.PropertiesId_HpBaseMax));
		m_bloodBar.value = 1f;
		m_levelText.text = _1.ToString();
		m_name.text = configDataCharacterInfo.Name;
		m_typeGroup.SetToUIStateExtra("We");
		if (configDataCharacterInfo.ShieldId != 0)
		{
			m_shieldBar.SetActiveSafely(_1: true);
			int num = func(PropertiesId.PropertiesId_ShieldHpBaseMax);
			m_shieldBar.value = 1f;
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, num, 0);
			m_shieldText.text = string.Format("{0}/{0}", num);
		}
		else
		{
			m_shieldBar.SetActiveSafely(_1: false);
		}
		if (configDataCharacterInfo.Career == CareerType.CareerType_Rider)
		{
			m_shiBar.SetActiveSafely(_1: true);
			m_shiBar.value = 1f;
		}
		else
		{
			m_shiBar.SetActiveSafely(_1: false);
		}
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(ConfigDataLoader.Instance.GetConfigDataSkillInfo(configDataCharacterInfo.InitNormalSkillId).GridSelectFormType);
		if (skillRangeInfoBySkillFormType != null)
		{
			m_attackRangeValue.text = ConfigDataUtils._0024kGb(configDataCharacterInfo.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
		}
		else
		{
			m_attackRangeValue.text = "Config Error";
		}
		m_physicalAttackValue.text = func(PropertiesId.PropertiesId_AttackBase).ToString();
		m_physicalArmorValue.text = func(PropertiesId.PropertiesId_PhysicDefendBase).ToString();
		m_craftValue.text = func(PropertiesId.PropertiesId_CriticalBaseAdd).ToString();
		UIUtility.SetCharMoveTypeInfo(_1, (float)func(PropertiesId.PropertiesId_MovePointBaseMax) / 1000f, m_movementValue, m_movementDesc, m_movementIcon);
		m_magicAttackValue.text = func(PropertiesId.PropertiesId_SpiritBase).ToString();
		m_magicArmorValue.text = func(PropertiesId.PropertiesId_MagicDefendBase).ToString();
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num2 = 0;
		foreach (int initSkillId in configDataCharacterInfo.InitSkillIdList)
		{
			if (num2 >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(initSkillId);
			if (configDataSkillInfo != null)
			{
				m_skillItems.get_Item(num2).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill);
				num2++;
			}
		}
		foreach (int initPassiveSkillId in configDataCharacterInfo.InitPassiveSkillIdList)
		{
			if (num2 >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(initPassiveSkillId);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num2).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill);
				num2++;
			}
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo((configDataCharacterInfo.StarSkillIdList.Count > 0) ? configDataCharacterInfo.StarSkillIdList.get_Item(0) : 0);
		m_talentSkill.SetActiveSafely(configDataPassiveSkillInfo2 != null);
		if (configDataPassiveSkillInfo2 != null)
		{
			m_talentSkillImage.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo2.Icon);
		}
		m_positionUIState.SetActiveSafely(_1: true);
		if (_1.HasValue)
		{
			m_positionIsLeft = _1.Value.x < (float)Screen.width / 2f;
			m_positionUIState.SetToUIStateExtra(m_positionIsLeft ? "Left" : "Right");
		}
		UpdateEquipDetailButtonState(_1: false);
		m_mainRootUIController.SetToUIStateExtra("Show", !flag && m_isFriendAidActor == _1);
		if (flag || m_isFriendAidActor != _1)
		{
			m_isFriendAidActor = _1;
			CloseActorEquip();
		}
		SetActorEquipDetailCtrl(_1: false);
		UpdateEquipmentsPanel(_1: false);
		m_changeSkillButton.SetActiveSafely(_1: false);
	}

	public void HideActorInfoUI()
	{
		m_isCharShow = false;
		m_charConf = null;
		m_mainRootUIController.SetToUIStateExtra("Close", false, false);
		CloseActorEquip();
		m_gMInfo.SetActiveSafely(_1: false);
	}

	private void UpdateEquipDetailButtonState(bool _1)
	{
		if (BattleHelper._0024NUb() || BattleStaticVar.battleType == BattleType.BattleType_SkillEffectPreview)
		{
			_1 = false;
		}
		int num = GameStaticVar.gamePlayer._0024VdD();
		int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FormationPlayerLevel_ShowEquipDetail);
		bool flag = num >= num2;
		bool flag2 = (_1 & flag) && IsPreviewActor;
		bool flag3 = _1 && IsGodDemon;
		m_arrowRight.SetActiveSafely(flag2 && m_positionIsLeft);
		m_arrowLeft.SetActiveSafely(flag2 && !m_positionIsLeft);
		m_hunLianRightBtn.SetActiveSafely(flag3 && m_positionIsLeft);
		m_hunLianLeftBtn.SetActiveSafely(flag3 && !m_positionIsLeft);
	}

	private void InitializeActorSkills(int _1)
	{
		if (!m_isCharShow || m_battleActor == null || m_battleActor.ActorId != _1)
		{
			return;
		}
		foreach (SkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (SkillWrap positiveSkill in m_battleActor.PositiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
			if (configDataSkillInfo == null)
			{
				Debug.LogError("[Skill] 主动技能配置信息不存在 id: " + positiveSkill);
				continue;
			}
			m_skillItems.get_Item(num).UpdateInfo(configDataSkillInfo.Icon, SkillTypeEnum.PositiveSkill, m_staticActor, m_battleActor);
			num++;
		}
		foreach (SkillWrap passiveSkill in m_battleActor.PassiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(passiveSkill.SkillId);
			if (configDataPassiveSkillInfo == null)
			{
				Debug.LogError("[Skill] 被动技能配置信息不存在 id: " + passiveSkill.SkillId);
			}
			else if (configDataPassiveSkillInfo.IsDisplayOnUI)
			{
				m_skillItems.get_Item(num).UpdateInfo(configDataPassiveSkillInfo.Icon, SkillTypeEnum.PassiveSkill, m_staticActor, m_battleActor);
				num++;
			}
		}
	}

	private void InitEquipDetailPanel(GameObject _1)
	{
		_1.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<FormationActorEquipInfoUIController>(_1).SetButtonClickListener("m_closeArrow", OnCloseButtonClick);
	}

	private void SetActorEquipDetailCtrl(bool _1)
	{
		if (m_leftEquipUICtrl != null)
		{
			m_leftEquipUICtrl.EventOnChangeSoulStonePackBtnClick -= OnChangeSoulStonePack;
			m_leftEquipUICtrl.EventOnChangeAccessoriesBtnClick -= OnChangeAccessories;
		}
		if (m_rightEquipUICtrl != null)
		{
			m_rightEquipUICtrl.EventOnChangeSoulStonePackBtnClick -= OnChangeSoulStonePack;
			m_rightEquipUICtrl.EventOnChangeAccessoriesBtnClick -= OnChangeAccessories;
		}
		if (_1)
		{
			m_leftEquipUICtrl = m_equipDetailInfoLeftLong.GetComponent<FormationActorEquipInfoUIController>();
			m_rightEquipUICtrl = m_equipDetailInfoRightLong.GetComponent<FormationActorEquipInfoUIController>();
			m_leftEquipUICtrl.EventOnChangeSoulStonePackBtnClick += OnChangeSoulStonePack;
			m_leftEquipUICtrl.EventOnChangeAccessoriesBtnClick += OnChangeAccessories;
			m_rightEquipUICtrl.EventOnChangeSoulStonePackBtnClick += OnChangeSoulStonePack;
			m_rightEquipUICtrl.EventOnChangeAccessoriesBtnClick += OnChangeAccessories;
		}
		else
		{
			m_leftEquipUICtrl = m_equipDetailInfoLeft.GetComponent<FormationActorEquipInfoUIController>();
			m_rightEquipUICtrl = m_equipDetailInfoRight.GetComponent<FormationActorEquipInfoUIController>();
		}
	}

	private bool IsShowQuickEquipChange()
	{
		if (IsGodDemon)
		{
			return false;
		}
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulSetChange, _1: false);
		bool showQuickEquipChange = LocalUserConfig.Instance.Data.ShowQuickEquipChange;
		return flag & showQuickEquipChange;
	}

	private void UpdateEquipmentsPanel(bool _1)
	{
		m_arrowRight.SetActiveSafely(_1: false);
		m_arrowLeft.SetActiveSafely(_1: false);
		m_hunLianLeftBtn.SetActiveSafely(_1: false);
		m_hunLianRightBtn.SetActiveSafely(_1: false);
		if (BattleHelper._0024NUb() || BattleHelper._0024pUb())
		{
			return;
		}
		if (_1)
		{
			m_leftEquipUICtrl.CloseActorEquipUI(_1: true);
			m_rightEquipUICtrl.CloseActorEquipUI(_1: true);
		}
		if (m_battleActor != null)
		{
			if (m_battleActor.BattleActor._0024jeC())
			{
				if (m_positionIsLeft)
				{
					m_leftEquipUICtrl.UpdateAndShowActorEquipInfo(m_battleActor, m_staticActor, m_charDataType);
				}
				else
				{
					m_rightEquipUICtrl.UpdateAndShowActorEquipInfo(m_battleActor, m_staticActor, m_charDataType);
				}
			}
		}
		else if (m_staticActor != null && m_staticActor._0024PGD() != StaticActorSourceFromType.Mercenary)
		{
			if (m_positionIsLeft)
			{
				m_leftEquipUICtrl.UpdateAndShowActorEquipInfo(m_staticActor, m_charDataType);
			}
			else
			{
				m_rightEquipUICtrl.UpdateAndShowActorEquipInfo(m_staticActor, m_charDataType);
			}
		}
	}

	private void CloseActorEquip()
	{
		m_isEquipShow = false;
		if (m_leftEquipUICtrl != null)
		{
			m_leftEquipUICtrl.CloseActorEquipUI(_1: true);
		}
		if (m_rightEquipUICtrl != null)
		{
			m_rightEquipUICtrl.CloseActorEquipUI(_1: true);
		}
		if (m_leftHunLianUICtrl != null)
		{
			m_leftHunLianUICtrl.Close();
		}
		if (m_rightHunLianUICtrl != null)
		{
			m_rightHunLianUICtrl.Close();
		}
	}

	private void UpdateExtraBloodInfo(int _1)
	{
		m_extraCostGroup.SetActiveSafely(_1: false);
		if (BattleStaticVar.mainBattle == null)
		{
			return;
		}
		bool flag = BattleStaticVar.mainBattle._0024twA() == _1;
		m_extraCostGroup.SetActiveSafely(flag);
		if (m_extraBloodFill == null)
		{
			return;
		}
		if (!flag)
		{
			uint num = Convert.ToUInt32("65E2A2", 16);
			m_extraBloodFill.color = UIUtility.HexToColor(num);
		}
		else
		{
			if (m_extraCostNumText == null)
			{
				return;
			}
			ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(_1);
			if (configDataExtraHpBarCharacterInfo != null)
			{
				m_extraCostNumText.text = configDataExtraHpBarCharacterInfo.ExtraHpBarList.Count.ToString();
				if (!configDataExtraHpBarCharacterInfo.ExtraHpBarList.IsNullOrEmpty())
				{
					uint num2 = Convert.ToUInt32(ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(configDataExtraHpBarCharacterInfo.ExtraHpBarList.get_Item(0)).HpColor, 16);
					m_extraBloodFill.color = UIUtility.HexToColor(num2);
				}
			}
		}
	}

	private void OnClickSkillDescButton(UIControllerBase _1)
	{
		if (m_descUIController == null)
		{
			GameObject asset = base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab");
			if (asset == null)
			{
				Debug.LogError("对象获取失败: SkillDescUIPrefab");
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		}
		if (m_descUIController != null)
		{
			if (m_battleActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_battleActor, m_positionIsLeft, _1: true);
			}
			else if (m_staticActor != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_staticActor, m_positionIsLeft, _1: true);
			}
			else if (m_charConf != null)
			{
				m_descUIController.SkillDescUpdateAndShow(m_charConf, m_positionIsLeft, _1: true);
			}
		}
	}

	private void OnClickEquipDetailButton(UIControllerBase _1)
	{
		m_isEquipShow = true;
		UpdateEquipmentsPanel(_1: false);
	}

	private void OnClickGodDemonDetailButton(UIControllerBase _1)
	{
		if (null == m_leftHunLianUICtrl && m_positionIsLeft)
		{
			m_leftHunLianUICtrl = GameObjectUtility.AddControllerToGameObject<FormationActorEquipHunLianUIController>(m_hunLianLeftPanel);
			m_leftHunLianUICtrl.SetButtonClickListener("m_closeArrow", OnCloseGodDemonBtnClick);
			m_leftHunLianUICtrl.EventOnSlotCharChange = OnGodDemonChangeSlotChar;
			m_leftHunLianUICtrl.EventOnSlotCharChangeClose = OnGodDemonChangeSlotCharClose;
		}
		if (null == m_rightHunLianUICtrl && !m_positionIsLeft)
		{
			m_rightHunLianUICtrl = GameObjectUtility.AddControllerToGameObject<FormationActorEquipHunLianUIController>(m_hunLianRightPanel);
			m_rightHunLianUICtrl.SetButtonClickListener("m_closeArrow", OnCloseGodDemonBtnClick);
			m_rightHunLianUICtrl.EventOnSlotCharChange = OnGodDemonChangeSlotChar;
			m_rightHunLianUICtrl.EventOnSlotCharChangeClose = OnGodDemonChangeSlotCharClose;
		}
		UpdateEquipDetailButtonState(_1: false);
		FormationActorEquipHunLianUIController formationActorEquipHunLianUIController = (m_positionIsLeft ? m_leftHunLianUICtrl : m_rightHunLianUICtrl);
		bool isEditActor = IsEditActor;
		if (!IsOwnerActor || m_staticActor == null)
		{
			if (m_battleActor != null)
			{
				formationActorEquipHunLianUIController.ShowInfoForPreview(m_battleActor, GetMySourceFormulationCharIdList());
			}
			else if (m_staticActor != null)
			{
				formationActorEquipHunLianUIController.ShowInfoForPreview(m_staticActor, GetMySourceFormulationCharIdList());
			}
		}
		else
		{
			formationActorEquipHunLianUIController.ShowInfo(m_staticActor, isEditActor, GetMySourceFormulationCharIdList());
		}
	}

	private List<int> GetMySourceFormulationCharIdList()
	{
		List<int> list = null;
		bool flag = false;
		if (m_battleActor != null)
		{
			list = TeamUtility.GetFormulationListOfActorTeam(m_battleActor);
			flag = list != EnumerableEmptyRefs.EmptyListInts;
		}
		if (flag)
		{
			return list;
		}
		if (GetFormationListFunc == null || m_staticActor == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<FormationStaticActor> list2 = GetFormationListFunc();
		if (m_formulationCharIdList == null)
		{
			m_formulationCharIdList = new List<int>(list2.Count);
		}
		m_formulationCharIdList.Clear();
		foreach (FormationStaticActor item in list2)
		{
			if (BattleHelper._0024WUb(item) == BattleHelper._0024xUb(m_staticActor))
			{
				m_formulationCharIdList.Add(item.CharacterId);
			}
		}
		return m_formulationCharIdList;
	}

	private void OnCloseGodDemonBtnClick(UIControllerBase _1)
	{
		if (null != m_leftHunLianUICtrl)
		{
			m_leftHunLianUICtrl.Close();
		}
		if (null != m_rightHunLianUICtrl)
		{
			m_rightHunLianUICtrl.Close();
		}
		UpdateEquipDetailButtonState(_1: true);
	}

	private void OnGodDemonChangeSlotChar(int _1, int _1, int _1, int _1)
	{
		if (EventOnGodDemonChangeSlotChar != null)
		{
			EventOnGodDemonChangeSlotChar(_1, _1, _1, _1);
		}
	}

	private void OnGodDemonChangeSlotCharClose()
	{
		if (EventOnGodDemonSlotCharChangeClose != null)
		{
			EventOnGodDemonSlotCharChangeClose();
		}
	}

	private bool TryUpdateGodDemonHunLian()
	{
		bool flag = false;
		if (null != m_leftHunLianUICtrl)
		{
			flag |= m_leftHunLianUICtrl.UpdateInfo(m_staticActor, IsEditActor, GetMySourceFormulationCharIdList());
		}
		if (null != m_rightHunLianUICtrl)
		{
			flag |= m_rightHunLianUICtrl.UpdateInfo(m_staticActor, IsEditActor, GetMySourceFormulationCharIdList());
		}
		return flag;
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		if (_1 as FormationActorEquipInfoUIController != null)
		{
			LocalUserConfig.Instance.Data.ShowQuickEquipChange = false;
			LocalUserConfig.Instance.Save();
			CloseActorEquip();
			UpdateEquipDetailButtonState(_1: true);
		}
	}

	private void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		InitializeActorSkills(_1);
	}

	private void OnChangeSoulStonePack()
	{
		if (EventOnChangeSoulStoneBtnClick != null)
		{
			EventOnChangeSoulStoneBtnClick();
		}
	}

	private void OnChangeAccessories()
	{
		if (EventOnChangeAccessoriesBtnClick != null)
		{
			EventOnChangeAccessoriesBtnClick();
		}
	}

	private void UpdateGmInfoUI(StaticActor _1)
	{
		m_gMInfo.SetActiveSafely(_1: false);
	}
}
