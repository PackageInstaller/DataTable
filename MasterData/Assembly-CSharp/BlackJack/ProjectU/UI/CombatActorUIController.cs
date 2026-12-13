using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CombatActorUIController : UIControllerBase
{
	private Transform m_damageEffect;

	private int m_totalDamageValue;

	private BattleActorInfo m_selfActorInfo;

	private BattleActorInfo m_helperActorInfo;

	private BattleActorInfo m_opponentActorInfo;

	private int m_attackerSkillId;

	public float m_delayShowBloodChangeTime1 = 0.2f;

	public float m_delayShowBloodChangeTime2 = 0.4f;

	private ActionProcessBattleActorPropSnapshot m_propSnapshot;

	private int m_physicAttackValue;

	private int m_physicDefendValue;

	private int m_magicAttackValue;

	private int m_magicDefendValue;

	private int m_defaultFontSize;

	private List<float> m_fontMultiples;

	private List<int> m_damageSteps;

	private BattleExtraHpBarManager m_HpBarMgr;

	[AutoBind("./MainRoot/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./MainRoot/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_typeGroup;

	[AutoBind("./MainRoot/HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headIcon;

	[AutoBind("./MainRoot/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./MainRoot/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBar;

	[AutoBind("./MainRoot/BloodBar/BloodBarBack", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBarBack;

	[AutoBind("./MainRoot/BloodBar/BloodBarBack/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	private TweenColor m_backColor;

	[AutoBind("./MainRoot/BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./MainRoot/BloodBar/FillArea/Fill/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_bloodTipRoot;

	[AutoBind("./MainRoot/BloodBar/FillArea/Fill/CountGroup/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodTipText;

	[AutoBind("./MainRoot/BloodBar/FillArea/Fill", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bloodFill;

	[AutoBind("./MainRoot/BloodBar/FillBack", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_nextBloodFill;

	[AutoBind("./MainRoot/CostGroup/CostItem", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_bloodItemPrefab;

	[AutoBind("./MainRoot/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bloodItemParent;

	[AutoBind("./MainRoot/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./MainRoot/ShieldBar/ShieldBarBack", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldBarBack;

	[AutoBind("./MainRoot/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldText;

	[AutoBind("./MainRoot/ShieldBar/FillArea/Fill_Shield", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldBar1;

	[AutoBind("./MainRoot/ShieldBar/FillArea/Fill_Bottom", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_shieldBar2;

	[AutoBind("./MainRoot/ShieldBar/FillArea/Fill/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldTipRoot;

	[AutoBind("./MainRoot/ShieldBar/FillArea/Fill/CountGroup/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldTipText;

	[AutoBind("./MainRoot/ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./MainRoot/ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./MainRoot/RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiBar;

	[AutoBind("./MainRoot/RiderBar/PreviewShiBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiPreviewBar;

	[AutoBind("./MainRoot/SkillAnnounce", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillAnnounceUIState;

	[AutoBind("./MainRoot/SkillAnnounce/SkillIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillTypeUIState;

	[AutoBind("./MainRoot/SkillAnnounce/SkillIconGroup/GiftIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillAnnounceTalentIcon;

	[AutoBind("./MainRoot/SkillAnnounce/SkillIconGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillAnnounceIcon;

	[AutoBind("./MainRoot/SkillAnnounce/SkillIconGroup/Soul", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillAnnounceSoulIcon;

	[AutoBind("./MainRoot/SkillAnnounce/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillAnnounceText;

	[AutoBind("./MainRoot/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./MainRoot/OnceStateRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_onceActorUIState;

	[AutoBind("./MainRoot/HoldStateRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_holdActorUIState;

	[AutoBind("./MainRoot/Attacker/Attack/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackDesc;

	[AutoBind("./MainRoot/Attacker/Attack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackValue;

	[AutoBind("./MainRoot/Attacker/Armor/Desc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_armorDesc;

	[AutoBind("./MainRoot/Attacker/Armor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_armorValue;

	[AutoBind("./MainRoot/Attacker/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillIcon;

	[AutoBind("./MainRoot/PropertyComp", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_propertyComp;

	[AutoBind("./MainRoot/Damage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_damageUIState;

	[AutoBind("./MainRoot/Damage/Content/State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_damageTextState;

	[AutoBind("./MainRoot/Damage/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_damageText;

	[AutoBind("./MainRoot/Damage/Content/Text/Text1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_damageText1;

	[AutoBind("./MainRoot/Damage/Critical", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_criticalState;

	[AutoBind("./MainRoot/AttackStage", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_attackStageRoot;

	[AutoBind("./MainRoot/AttackStage/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackStageText;

	[AutoBind("./MainRoot/DamageEffectRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_damageEffectRoot;

	[AutoBind("./CollaboratorRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_helperUIState;

	[AutoBind("./CollaboratorRoot/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_helperTypeGroup;

	[AutoBind("./CollaboratorRoot/HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_helperHeadIcon;

	[AutoBind("./CollaboratorRoot/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperName;

	[AutoBind("./CollaboratorRoot/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperLevelText;

	[AutoBind("./CollaboratorRoot/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_helperBloodBar;

	[AutoBind("./CollaboratorRoot/BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperBloodText;

	[AutoBind("./CollaboratorRoot/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_helperShieldBar;

	[AutoBind("./CollaboratorRoot/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperShieldText;

	[AutoBind("./CollaboratorRoot/ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_helperShieldLifeTimeRoot;

	[AutoBind("./CollaboratorRoot/ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperShieldLifeTime;

	[AutoBind("./CollaboratorRoot/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyXieLiDummy;

	[AutoBind("./CollaboratorRoot/CooperateState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_cooperateState;

	[AutoBind("./CollaboratorRoot/RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_helperShiBar;

	[AutoBind("./CollaboratorRoot/RiderBar/PreviewShiBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_helperShiPreviewBar;

	[AutoBind("./CollaboratorRoot/SkillAnnounce", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_helperSkillAnnounceUIState;

	[AutoBind("./CollaboratorRoot/SkillAnnounce/SkillIconGroup/SkillIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_helperSkillAnnounceIcon;

	[AutoBind("./CollaboratorRoot/SkillAnnounce/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_helperSkillAnnounceText;

	public int CharacterId => m_selfActorInfo.CharacterId;

	public int CharacterShowId => m_selfActorInfo.CharacterShowInfo.ID;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultFontSize = m_damageText.fontSize;
	}

	public void Hide()
	{
		DeSpawnDamageEffect();
		m_physicAttackValue = 0;
		m_physicDefendValue = 0;
		m_magicAttackValue = 0;
		m_magicDefendValue = 0;
		m_selfActorInfo = null;
		m_helperActorInfo = null;
		m_opponentActorInfo = null;
		m_attackerSkillId = 0;
	}

	public void UpdateActorBasicInfo(BattleActorInfo _1, BattleActorInfo _1, BattleActorInfo _1, CooperateStateType _1)
	{
		m_selfActorInfo = _1;
		m_opponentActorInfo = _1;
		m_helperActorInfo = _1;
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(_1.CharacterShowInfo.Head) as Sprite;
		m_name.text = _1.Name;
		m_levelText.text = _1.Level.ToString();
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
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		m_bloodBar.value = (float)_1.Hp * 1f / (float)_1.MaxHp;
		UpdateHpValue(m_bloodBarBack, m_bloodText, _1.Hp, _1.MaxHp);
		UpdateExtraHpBar();
		if (_1._0024Rtb())
		{
			m_shieldBar.value = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			m_shieldBar1.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			m_shieldBar2.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			UpdateHpValueWithImage(m_shieldBarBack, m_shieldText, _1.Shield, _1.MaxShield);
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, _1.Shield, m_selfActorInfo.ShieldLifeTime);
		}
		m_shieldBar.SetActiveSafely(_1._0024Rtb());
		m_shiBar.SetActiveSafely(m_selfActorInfo.CareerType == CareerType.CareerType_Rider);
		UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), 0f, 0.2f);
		m_holdActorUIState.SetToUIStateExtra("None");
		if (_1 != null)
		{
			m_helperHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(_1.CharacterShowInfo.Head) as Sprite;
			m_helperName.text = _1.Name;
			m_helperLevelText.text = _1.Level.ToString();
			UpdateHpValue(m_helperBloodBar, m_helperBloodText, _1.Hp, _1.MaxHp);
			if (_1._0024Rtb())
			{
				m_helperShieldBar.SetActiveSafely(_1: true);
				UpdateHpValue(m_helperShieldBar, m_helperShieldText, _1.Shield, _1.MaxShield);
				BattleUtility.UpdateShieldLifeTime(m_helperShieldLifeTimeRoot, m_helperShieldLifeTime, _1.Shield, _1.ShieldLifeTime);
			}
			else
			{
				m_helperShieldBar.SetActiveSafely(_1: false);
			}
			m_helperShiBar.SetActiveSafely(_1.CareerType == CareerType.CareerType_Rider);
			UpdateRiderShi(m_helperShiBar, m_helperShiPreviewBar, _1.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(_1.CharacterId));
			ActorSignCareerCtrl.SetInfo(_1.CharacterId, m_propertyXieLiDummy);
			switch (_1)
			{
			case CooperateStateType.Guard:
				m_cooperateState.SetToUIStateExtra("Guard");
				break;
			case CooperateStateType.Attack:
				m_cooperateState.SetToUIStateExtra("Attack");
				break;
			default:
				m_cooperateState.SetActiveSafely(_1: false);
				break;
			}
			m_helperUIState.SetToUIStateExtra("Show");
		}
		else
		{
			m_helperUIState.SetToUIStateExtra("Close", true);
		}
		m_totalDamageValue = 0;
		m_damageUIState.SetActiveSafely(_1: false);
	}

	public void UpdateActorSkillPropNumBeforeCastSkill(BattleActorInfo _1, BattleActorInfo _1, int _1, bool _1)
	{
		m_bloodTipRoot.SetActiveSafely(_1: false);
		m_shieldTipRoot.SetActiveSafely(_1: false);
		m_attackStageRoot.SetActiveSafely(_1: false);
		m_attackerSkillId = _1;
		ActorSkillBase actorSkillBase = _1.BattleActor._0024thC(_1);
		ActorSkillBase normalSkill = _1.NormalSkill;
		if (_1.ActorId == m_selfActorInfo.ActorId)
		{
			if (_1.NormalSkillId != _1)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo != null)
				{
					m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
				}
				m_skillIcon.SetActiveSafely(_1: true);
			}
			else
			{
				m_skillIcon.SetActiveSafely(_1: false);
			}
			if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)actorSkillBase._0024kdA(), _1);
			}
			else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)actorSkillBase._0024LdA(), _1);
			}
			if (normalSkill != null)
			{
				if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, _1._0024Ptb(), _1);
				}
				else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, _1._0024ptb(), _1);
				}
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, _1.BattleActor));
			return;
		}
		m_skillIcon.SetActiveSafely(_1: false);
		if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
		{
			m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, _1._0024ptb(), _1);
		}
		else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
		{
			m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, _1._0024Ptb(), _1);
		}
		if (normalSkill != null)
		{
			if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)normalSkill._0024LdA(), _1);
			}
			else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)normalSkill._0024kdA(), _1);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, _1.BattleActor));
		}
		else
		{
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(_1.BattleActor, _1.BattleActor));
		}
	}

	public void UpdateActorPropNumBySnapshot(BattleActorInfo _1, BattleActorInfo _1, int _1, bool _1)
	{
		if (m_propSnapshot == null)
		{
			UpdateActorSkillPropNumBeforeCastSkill(_1, _1, _1, _1);
		}
		else
		{
			if (_1 == null || _1 == null)
			{
				return;
			}
			m_bloodTipRoot.SetActiveSafely(_1: false);
			m_shieldTipRoot.SetActiveSafely(_1: false);
			m_attackStageRoot.SetActiveSafely(_1: false);
			ActorSkillBase actorSkillBase = _1.BattleActor._0024DHC(_1);
			ActorSkillBase normalSkill = _1.NormalSkill;
			if (actorSkillBase == null || normalSkill == null)
			{
				return;
			}
			if (_1.ActorId == m_selfActorInfo.ActorId)
			{
				if (_1.NormalSkillId != _1)
				{
					ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
					if (configDataSkillInfo != null && !string.IsNullOrEmpty(configDataSkillInfo.Icon))
					{
						m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
						m_skillIcon.SetActiveSafely(_1: true);
					}
					else
					{
						m_skillIcon.SetActiveSafely(_1: false);
					}
				}
				else
				{
					m_skillIcon.SetActiveSafely(_1: false);
				}
				ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot3) => battleActorPropSnapshot3.m_actorId == _1.ActorId);
				if (battleActorPropSnapshot == null)
				{
					Debug.LogError("找不到属性快照信息 " + _1.Name);
					return;
				}
				if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
				{
					m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
					m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)battleActorPropSnapshot._0024nZA(PropertiesId.PropertiesId_Attack_F), _1);
				}
				else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
				{
					m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
					m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)battleActorPropSnapshot._0024nZA(PropertiesId.PropertiesId_Spirit_F), _1);
				}
				if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, (int)(long)battleActorPropSnapshot._0024nZA(PropertiesId.PropertiesId_MagicDefend_F), _1);
				}
				else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, (int)(long)battleActorPropSnapshot._0024nZA(PropertiesId.PropertiesId_PhysicDefend_F), _1);
				}
				m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, _1.BattleActor));
				return;
			}
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2 = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot3) => battleActorPropSnapshot3.m_actorId == _1.ActorId);
			if (battleActorPropSnapshot2 == null)
			{
				Debug.LogError("找不到属性快照信息 " + _1.Name);
				return;
			}
			m_skillIcon.SetActiveSafely(_1: false);
			if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
				m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, (int)(long)battleActorPropSnapshot2._0024nZA(PropertiesId.PropertiesId_PhysicDefend_F), _1);
			}
			else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
				m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, (int)(long)battleActorPropSnapshot2._0024nZA(PropertiesId.PropertiesId_MagicDefend_F), _1);
			}
			if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)battleActorPropSnapshot2._0024nZA(PropertiesId.PropertiesId_Spirit_F), _1);
			}
			else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)battleActorPropSnapshot2._0024nZA(PropertiesId.PropertiesId_Attack_F), _1);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, _1.BattleActor));
		}
	}

	public void UpdateActorSnapshotProp(ActionProcessBattleActorPropSnapshot _1)
	{
		m_propSnapshot = _1;
	}

	public void UpdateActorBlood()
	{
		m_bloodTipRoot.SetActiveSafely(_1: false);
		m_shieldTipRoot.SetActiveSafely(_1: false);
		UpdateHpValue(m_bloodBar, m_bloodText, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, 0f, 0.2f);
		UpdateHpValue(m_bloodBarBack, null, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, 0.2f, 0.2f);
		if (m_selfActorInfo._0024Rtb())
		{
			UpdateHpValue(m_shieldBar, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBar1, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBar2, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBarBack, null, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0.2f, 0.2f);
		}
		m_shieldBar.SetActiveSafely(m_selfActorInfo._0024Rtb());
		m_shiBar.SetActiveSafely(m_selfActorInfo.CareerType == CareerType.CareerType_Rider);
		UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), 0f, 0.2f);
		UpdateExtraHpBar();
	}

	public void PreviewDamage(int _1, int _1, int _1, bool _1, bool _1, bool _1, bool _1, bool _1, bool _1)
	{
		m_bloodTipRoot.SetActiveSafely(_1: false);
		m_shieldTipRoot.SetActiveSafely(_1: false);
		if (_1 == m_selfActorInfo.ActorId)
		{
			if (_1 | _1 | _1)
			{
				bool flag = true;
				string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIFireTip);
				if (_1)
				{
					text += $"<color=#DC661FFF>{ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIDoubleHitTip)}</color>";
					flag = false;
				}
				if (_1)
				{
					text += string.Format("{0}<color=#DC661FFF>{1}</color>", flag ? string.Empty : "、", ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIChasingStrikeTip));
					flag = false;
				}
				if (_1)
				{
					text += string.Format("{0}<color=#DC661FFF>{1}</color>", flag ? string.Empty : "、", ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIDodgeTip));
				}
				m_attackStageText.text = text;
				m_attackStageRoot.SetActiveSafely(_1: true);
			}
			else
			{
				m_attackStageRoot.SetActiveSafely(_1: false);
			}
		}
		else if (_1 | _1)
		{
			string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIFireTip);
			bool flag2 = true;
			if (_1)
			{
				text2 += $"<color=#DC661FFF>{ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIAttackFastTip)}</color>";
				flag2 = false;
			}
			if (_1)
			{
				text2 += string.Format("{0}<color=#DC661FFF>{1}</color>", flag2 ? string.Empty : "、", ConfigDataUtils._0024nGb(StringTableId.StringTableId_CombatBattleUIDodgeTip));
			}
			m_attackStageText.text = text2;
			m_attackStageRoot.SetActiveSafely(_1: true);
		}
		else
		{
			m_attackStageRoot.SetActiveSafely(_1: false);
		}
		int num = ((_1 == m_selfActorInfo.ActorId) ? _1 : _1);
		if (num > 0)
		{
			m_shieldBar.SetActiveSafely(m_selfActorInfo._0024Rtb());
			if (m_selfActorInfo._0024Rtb())
			{
				if (m_selfActorInfo.Shield > num)
				{
					int num2 = m_selfActorInfo.Shield - num;
					if (num2 < 0)
					{
						num2 = 0;
					}
					m_shieldTipText.text = num2.ToString();
					TweenHpValue(m_shieldBar, null, num2, m_selfActorInfo.MaxShield);
					UpdateHpValueWithImage(m_shieldBar1, null, num2, m_selfActorInfo.MaxShield);
					UpdateHpValueWithImage(m_shieldBar2, null, num2, m_selfActorInfo.MaxShield);
					m_shieldTipRoot.SetActiveSafely(_1: true);
				}
				else
				{
					int num3 = m_selfActorInfo.Hp + m_selfActorInfo.Shield - num;
					if (num3 < 0)
					{
						num3 = 0;
					}
					m_bloodTipText.text = num3.ToString();
					TweenHpValue(m_shieldBar, null, 0, m_selfActorInfo.MaxShield);
					UpdateHpValueWithImage(m_shieldBar1, null, 0, m_selfActorInfo.MaxShield);
					UpdateHpValueWithImage(m_shieldBar2, null, 0, m_selfActorInfo.MaxShield);
					TweenHpValue(m_bloodBar, null, num3, m_selfActorInfo.MaxHp);
					m_bloodTipRoot.SetActiveSafely(_1: true);
				}
			}
			else
			{
				int num4 = m_selfActorInfo.Hp - num;
				if (num4 < 0)
				{
					num4 = 0;
				}
				m_bloodTipText.text = num4.ToString();
				TweenHpValue(m_bloodBar, null, num4, m_selfActorInfo.MaxHp);
				m_bloodTipRoot.SetActiveSafely(_1: true);
			}
		}
		if (_1 != m_selfActorInfo.ActorId)
		{
			PreviewRiderShi(m_selfActorInfo, m_shiBar, m_shiPreviewBar, num, _1, _1, _1);
		}
	}

	public void ShowDamage(ActionProcessOnHit _1, BattleActorInfo _1, int _1, Action _1)
	{
		m_attackStageRoot.SetActiveSafely(_1: false);
		m_bloodTipRoot.SetActiveSafely(_1: false);
		m_shieldTipRoot.SetActiveSafely(_1: false);
		if ((_1.m_damageInfo.m_damageFlag & 2) != 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_owner._0024QFC());
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.DodgeVoice);
				}
			}
			AudioPlayUtility.PlaySoundIndependently("EFT_CombatUI_Dodge");
			if (m_selfActorInfo != null && _1.m_owner._0024AFC() == m_selfActorInfo.ActorId)
			{
				m_onceActorUIState.SetToUIStateExtra("Dodge", _1: false, _1: true, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else if (m_helperActorInfo != null && _1.m_owner._0024AFC() == m_helperActorInfo.ActorId)
			{
				if (_1 != null)
				{
					_1();
				}
			}
			else if (_1 != null)
			{
				_1();
			}
			return;
		}
		if (m_selfActorInfo != null && _1.m_owner._0024AFC() == m_selfActorInfo.ActorId)
		{
			UpdateHpValue(m_bloodBar, null, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, m_delayShowBloodChangeTime1);
			UpdateHpValue(m_bloodBarBack, m_bloodText, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, m_delayShowBloodChangeTime2);
			UpdateExtraHpBar(_1);
			if (m_selfActorInfo._0024Rtb())
			{
				m_shieldBar.SetActiveSafely(_1: true);
				m_shieldBar.value = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				m_shieldBar1.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				m_shieldBar2.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				UpdateHpValueWithImage(m_shieldBarBack, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, m_delayShowBloodChangeTime2);
			}
			else
			{
				m_shieldBar.SetActiveSafely(_1: false);
			}
		}
		else if (m_helperActorInfo != null && _1.m_owner._0024AFC() == m_helperActorInfo.ActorId)
		{
			UpdateHpValue(m_helperBloodBar, m_helperBloodText, m_helperActorInfo.Hp, m_helperActorInfo.MaxHp, m_delayShowBloodChangeTime1);
			if (m_helperActorInfo._0024Rtb())
			{
				m_helperShieldBar.SetActiveSafely(_1: true);
				UpdateHpValue(m_helperShieldBar, m_helperShieldText, m_helperActorInfo.Shield, m_helperActorInfo.MaxShield, m_delayShowBloodChangeTime2);
			}
			else
			{
				m_helperShieldBar.SetActiveSafely(_1: false);
			}
		}
		if (_1.m_damageInfo != null && (_1.m_damageInfo.m_srcActor == null || (_1.m_damageInfo.m_srcActor != null && m_selfActorInfo != null && m_selfActorInfo.ActorId == _1.m_damageInfo.m_srcActor._0024AFC())))
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		if (GMManager.Instance.IsOpen)
		{
			string text = PlayerPrefs.GetString("nextCombatParam", string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('|');
				if (_1.m_damageInfo != null && _1.m_damageInfo.m_destActor != null && _1.m_damageInfo.m_destActor._0024AFC() == int.Parse(array[0]))
				{
					_1.m_damageInfo.m_showDamage = int.Parse(array[1]);
					if (int.Parse(array[2]) > 0)
					{
						_1.m_damageInfo.m_damageFlag = 1;
					}
				}
				PlayerPrefs.SetString(text, string.Empty);
				PlayerPrefs.Save();
			}
		}
		m_totalDamageValue += _1.m_damageInfo.m_showDamage;
		m_damageText.text = m_totalDamageValue.ToString();
		m_damageText1.SetTextSafely(m_totalDamageValue);
		m_damageUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
		SetDamageTxtStateName(_1.m_damageInfo);
		if ((_1.m_damageInfo.m_damageFlag & 1) != 0)
		{
			m_criticalState.SetToUIStateExtra("Show");
		}
		else
		{
			m_criticalState.SetActiveSafely(_1: false);
		}
		int num = 0;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			num = configDataSkillInfo.QuickFightAttkEffect;
		}
		if (num == 0 && _1 != null && _1.CharacterShowInfo != null)
		{
			num = _1.CharacterShowInfo.QuickFightAttkEffect;
		}
		DeSpawnDamageEffect();
		m_damageEffect = Singleton<ParticleManager>.Instance._0024BOb(new EfxOptions
		{
			EfxId = num,
			Offset = Vector3.zero,
			Parent = m_damageEffectRoot
		});
		if (m_damageEffect != null)
		{
			m_damageEffect.transform.localPosition = Vector3.zero;
			m_damageEffect.transform.localScale = Vector3.one;
		}
	}

	public void ShowRiderShiChange(ActionProcessRiderShiChange _1, Action _1)
	{
		if (m_selfActorInfo != null && _1.m_actorId == m_selfActorInfo.ActorId)
		{
			UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), m_delayShowBloodChangeTime1);
		}
		else if (m_helperActorInfo != null && _1.m_actorId == m_helperActorInfo.ActorId)
		{
			UpdateRiderShi(m_helperShiBar, m_helperShiPreviewBar, m_helperActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_helperActorInfo.CharacterId), m_delayShowBloodChangeTime1);
		}
		_1?.Invoke();
	}

	public void CooperateGuardAnnounce(BattleActorInfo _1)
	{
		m_helperActorInfo = _1;
		m_helperUIState.SetToUIStateExtra("Close");
		UpdateActorBasicInfo(m_helperActorInfo, m_opponentActorInfo, null, CooperateStateType.None);
		UpdateGuardActorDetailInfo(m_opponentActorInfo, m_selfActorInfo, m_attackerSkillId);
	}

	private void SetDamageTxtStateName(DamageInfo _1)
	{
		m_damageText.fontSize = m_defaultFontSize;
		_ = _1.m_damageFlag;
		if (BattleStaticVar.battleType != BattleType.BattleType_CTriditionalStyle)
		{
			m_damageTextState.SetToUIStateExtra("1Crit", true);
			return;
		}
		if (m_damageSteps == null)
		{
			string[] array = ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_DamageHurtValue).Split('|');
			m_damageSteps = new List<int>();
			string[] array2 = array;
			foreach (string s in array2)
			{
				m_damageSteps.Add(int.Parse(s));
			}
		}
		if (m_fontMultiples == null)
		{
			m_fontMultiples = new List<float>(5) { 1.1f, 1.3f, 1.5f, 1.7f, 2f };
		}
		string arg = string.Empty;
		if ((_1.m_damageFlag & 1) != 0)
		{
			arg = "Crit";
		}
		int count = m_damageSteps.Count;
		int num = Math.Abs(_1.m_showDamage);
		int j;
		for (j = 0; j < count && j < 4 && num >= m_damageSteps.get_Item(j); j++)
		{
		}
		int fontSize = (int)((float)m_defaultFontSize * m_fontMultiples.get_Item(j));
		m_damageText.fontSize = fontSize;
		m_damageText1.fontSize = fontSize;
		string text = $"{j + 1}{arg}";
		m_damageTextState.SetToUIStateExtra(text, true);
	}

	private void UpdateGuardActorDetailInfo(BattleActorInfo _1, BattleActorInfo _1, int _1)
	{
		m_bloodTipRoot.SetActiveSafely(_1: false);
		m_shieldTipRoot.SetActiveSafely(_1: false);
		m_attackStageRoot.SetActiveSafely(_1: false);
		m_attackerSkillId = _1;
		if (_1 == null || _1 == null)
		{
			return;
		}
		ActorSkillBase actorSkillBase = _1._0024PTb(_1);
		if (actorSkillBase == null)
		{
			actorSkillBase = _1._0024qTb(_1);
		}
		if (actorSkillBase == null)
		{
			return;
		}
		ActorSkillBase normalSkill = _1.NormalSkill;
		if (_1.ActorId == m_selfActorInfo.ActorId)
		{
			if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)actorSkillBase._0024kdA());
			}
			else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)actorSkillBase._0024LdA());
			}
			if (normalSkill != null)
			{
				if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, _1._0024Ptb());
				}
				else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, _1._0024ptb());
				}
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, _1.BattleActor));
			return;
		}
		m_skillIcon.SetActiveSafely(_1: false);
		if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Physic))
		{
			m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, _1.PhysicDefendValue);
		}
		else if (actorSkillBase._0024qCA(SkillGroup.SkillGroup_Magic))
		{
			m_armorDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, _1.MagicDefendValue);
		}
		if (normalSkill != null)
		{
			if (normalSkill._0024qCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, _1.MagicAttackValue);
			}
			else if (normalSkill._0024qCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, _1.PhysicAttackValue);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, _1.BattleActor));
		}
	}

	public void CooperateAnnounce(ActionProcessCooperateProcess _1, CooperateType _1, Action _1)
	{
		if (m_helperActorInfo == null || _1.m_owner._0024AFC() != m_helperActorInfo.ActorId)
		{
			return;
		}
		int skillId = _1.m_skillId;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
		if (configDataSkillInfo != null)
		{
			m_helperSkillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(configDataSkillInfo.Icon) as Sprite;
			m_helperSkillAnnounceText.text = ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey);
		}
		else if (_1 != null)
		{
			_1();
		}
		switch (_1)
		{
		case CooperateType.CooperateType_ChangeSign:
			m_helperUIState.SetToUIStateExtra("Show", true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
			break;
		case CooperateType.CooperateType_AddBuff:
			m_helperUIState.SetToUIStateExtra("Show", true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
			break;
		case CooperateType.CooperateType_Debuff:
			m_helperUIState.SetToUIStateExtra("Show", true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1();
				}
			});
			break;
		default:
			if (_1 != null)
			{
				_1();
			}
			break;
		}
	}

	public void TriggerBuffAnnounce(int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo != null && !string.IsNullOrEmpty(configDataActorBufInfo.Icon))
		{
			m_damageUIState.SetActiveSafely(_1: false);
			switch (configDataActorBufInfo.TriggerBehaviorType)
			{
			case TriggerBehaviorType.TriggerBehaviorType_Skill:
				m_skillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Skill");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Talent:
				m_skillAnnounceTalentIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Gift");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Soul:
				m_skillAnnounceSoulIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Soul");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Trinket:
				m_skillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Equip");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey);
				break;
			}
		}
	}

	public void TriggerSkillAnnounce(int _1, BattleActorBase _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			m_skillAnnounceUIState.SetToUIStateExtra("Show");
			m_skillAnnounceIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(_1, configDataSkillInfo.Icon));
			m_skillAnnounceText.text = ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey);
		}
	}

	public bool CheckSelfOrHelpActor(int _1)
	{
		if (m_selfActorInfo == null || _1 != m_selfActorInfo.ActorId)
		{
			if (m_helperActorInfo != null)
			{
				return _1 == m_helperActorInfo.ActorId;
			}
			return false;
		}
		return true;
	}

	public bool CheckSelfActor(int _1)
	{
		if (m_selfActorInfo != null)
		{
			return _1 == m_selfActorInfo.ActorId;
		}
		return false;
	}

	public void AttachBuff(int _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (CheckBufState(configDataActorBufInfo, FightLogicFlag.FightLogicFlag_Stun))
		{
			m_holdActorUIState.SetToUIStateExtra("Stun");
		}
		else if (CheckBufState(configDataActorBufInfo, FightLogicFlag.FightLogicFlag_JinBi))
		{
			m_holdActorUIState.SetToUIStateExtra("JinBi");
		}
	}

	public void HideHelperActorUI()
	{
		m_helperActorInfo = null;
		m_helperUIState.SetToUIStateExtra("Close", true, false);
	}

	private void PreviewRiderShi(BattleActorInfo _1, Slider _1, Slider _1, int _1, bool _1, bool _1, bool _1)
	{
		if (_1.CareerType != CareerType.CareerType_Rider)
		{
			return;
		}
		List<ConfigDataActorBufInfo> list = _1._0024fTb(FightLogicFlag.FightLogicFlag_ImmuneRemoveShiOnHit);
		if (((_1 <= 0) | _1) || (list != null && list.Count > 0))
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		int num = 1;
		if (_1)
		{
			num++;
		}
		if (_1)
		{
			num++;
		}
		_1.SetActiveSafely(_1: true);
		_1.value = _1.value;
		float endValue = (float)Mathf.Max(0, _1.RiderShi - num) * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(_1.CharacterId);
		_1.DOValue(endValue, 0.2f).SetEase(Ease.OutBounce);
	}

	private void UpdateRiderShi(Slider _1, Slider _1, int _1, int _1, float _1 = 0f, float _1 = 0f)
	{
		if (!_1.gameObject.activeSelf)
		{
			return;
		}
		_1.SetActiveSafely(_1: false);
		if (_1 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(_1, () =>
			{
				DOTween.Kill(_1);
				if (_1 > 0f)
				{
					_1.DOValue((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
				}
				else
				{
					_1.value = (float)_1 * 1f / (float)_1;
				}
			});
		}
		else
		{
			DOTween.Kill(_1);
			if (_1 > 0f)
			{
				_1.DOValue((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
			}
			else
			{
				_1.value = (float)_1 * 1f / (float)_1;
			}
		}
	}

	private void UpdateHpValue(Slider _1, Text _1, int _1, int _1, float _1 = 0f, float _1 = 0f)
	{
		if (_1 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(_1, () =>
			{
				if (_1 > 0f)
				{
					_1.DOValue((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
				}
				else
				{
					_1.value = ((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1));
				}
				if (_1 != null)
				{
					_1.text = $"{_1}";
				}
			});
		}
		else
		{
			if (_1 > 0f)
			{
				_1.DOValue((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
			}
			else
			{
				_1.value = ((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1));
			}
			if (_1 != null)
			{
				_1.text = $"{_1}";
			}
		}
	}

	private void UpdateHpValueWithImage(Image _1, Text _1, int _1, int _1, float _1 = 0f, float _1 = 0f)
	{
		if (_1 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(_1, () =>
			{
				if (_1 > 0f)
				{
					_1.DOFillAmount((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
				}
				else
				{
					_1.fillAmount = ((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1));
				}
				if (_1 != null)
				{
					_1.text = $"{_1}";
				}
			});
		}
		else
		{
			if (_1 > 0f)
			{
				_1.DOFillAmount((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1), _1).SetEase(Ease.OutSine);
			}
			else
			{
				_1.fillAmount = ((_1 == 0) ? 0f : ((float)_1 * 1f / (float)_1));
			}
			if (_1 != null)
			{
				_1.text = $"{_1}";
			}
		}
	}

	private void TweenHpValue(Slider _1, Text _1, int _1, int _1)
	{
		_1.DOValue((float)_1 * 1f / (float)_1, 0.2f).SetEase(Ease.OutBounce);
		if (_1 != null)
		{
			_1.text = $"{_1}";
		}
	}

	private string GetPropertyFormatString(ref int _1, int _1, bool _1 = false)
	{
		string result;
		if (_1 == _1 || !_1)
		{
			result = _1.ToString();
		}
		else
		{
			string text = "<color=#ff0000>{0}</color>";
			string text2 = "<color=#00ff00>{0}</color>";
			result = string.Format((_1 > _1) ? text2 : text, _1);
		}
		_1 = _1;
		return result;
	}

	private string PropertyCompareFunc(ActorSkillBase _1, BattleActorChar _1)
	{
		ActorSign? actorSign = null;
		if (m_propSnapshot != null && m_propSnapshot.m_actorPropSnapshots != null)
		{
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2) => battleActorPropSnapshot2.m_actorId == _1._0024AFC());
			if (battleActorPropSnapshot != null)
			{
				actorSign = battleActorPropSnapshot.m_actorSign;
			}
		}
		int num = BattleHelper._0024fUb(_1, _1, actorSign);
		if (num > 0)
		{
			return "Advantage";
		}
		if (num != 0)
		{
			return "Inferiority";
		}
		return "None";
	}

	private string PropertyCompareFunc(BattleActorChar _1, BattleActorChar _1)
	{
		int num = BattleHelper._0024EUb(_1._0024cFC(), _1._0024cFC());
		if (num > 0)
		{
			return "Advantage";
		}
		if (num != 0)
		{
			return "Inferiority";
		}
		return "None";
	}

	private bool CheckBufState(ConfigDataActorBufInfo _1, FightLogicFlag _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.HasFightLogicFlag(_1))
		{
			return true;
		}
		if (_1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			foreach (int funcParam in _1.FuncParams)
			{
				if (CheckBufState(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(funcParam), _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void DeSpawnDamageEffect()
	{
		if (m_damageEffect != null)
		{
			Singleton<ParticleManager>.Instance._0024COb(m_damageEffect);
			m_damageEffect = null;
		}
	}

	private void UpdateExtraHpBar(ActionProcessOnHit _1 = null)
	{
		bool flag = false;
		if (m_HpBarMgr == null)
		{
			m_HpBarMgr = BattleExtraHpBarManager.CreateMgr(CharacterId, m_bloodItemPrefab, m_bloodItemParent, m_bloodFill, m_nextBloodFill, m_backColor);
			flag = m_HpBarMgr != null;
		}
		else
		{
			flag = m_HpBarMgr.UpdateConfigInfo(CharacterId);
		}
		if (flag)
		{
			int extraHpBarCurIndex = m_selfActorInfo.ExtraHpBarCurIndex;
			int num = -1;
			if (_1 != null && _1.m_damageInfo != null)
			{
				DamageInfo damageInfo = _1.m_damageInfo;
				extraHpBarCurIndex = damageInfo.m_extraHpBarCurIndex;
				if (m_selfActorInfo.Hp - damageInfo.m_damage <= 0)
				{
					num = damageInfo.m_extraHpBarCurIndex;
				}
			}
			m_HpBarMgr.UpdateBloodInfo(m_selfActorInfo, num, extraHpBarCurIndex);
		}
		else
		{
			uint num2 = Convert.ToUInt32("65E2A2", 16);
			m_bloodFill.color = UIUtility.HexToColor(num2);
			num2 = Convert.ToUInt32("892A2A", 16);
			m_backColor.from = UIUtility.HexToColor(num2);
			num2 = Convert.ToUInt32("FFB5B5", 16);
			m_backColor.to = UIUtility.HexToColor(num2);
		}
		m_bloodItemParent.SetActiveSafely(flag);
		m_nextBloodFill.SetActiveSafely(flag);
	}
}
