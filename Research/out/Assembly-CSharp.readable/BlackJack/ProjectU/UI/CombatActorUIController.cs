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

	public void UpdateActorBasicInfo(BattleActorInfo p1, BattleActorInfo p2, BattleActorInfo p3, CooperateStateType p4)
	{
		m_selfActorInfo = p1;
		m_opponentActorInfo = p2;
		m_helperActorInfo = p3;
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(p1.CharacterShowInfo.Head) as Sprite;
		m_name.text = p1.Name;
		m_levelText.text = p1.Level.ToString();
		string p5;
		if (CharacterUtil.IsURLCollectionChr(p1.CharacterId))
		{
			p5 = "DianCang";
		}
		else if (TeamUtility.IsHostTeamActorId(p1.ActorId))
		{
			p5 = "We";
		}
		else
		{
			p5 = (TeamUtility.IsFriendTeamActorId(p1.ActorId) ? "Friend" : "Enemy");
		}
		m_typeGroup.SetToUIStateExtra(p5);
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		m_bloodBar.value = (float)p1.Hp * 1f / (float)p1.MaxHp;
		UpdateHpValue(m_bloodBarBack, m_bloodText, p1.Hp, p1.MaxHp);
		UpdateExtraHpBar();
		if (p1._0024zTb())
		{
			m_shieldBar.value = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			m_shieldBar1.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			m_shieldBar2.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
			UpdateHpValueWithImage(m_shieldBarBack, m_shieldText, p1.Shield, p1.MaxShield);
			BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, p1.Shield, m_selfActorInfo.ShieldLifeTime);
		}
		m_shieldBar.SetActiveSafely(p1._0024zTb());
		m_shiBar.SetActiveSafely(m_selfActorInfo.CareerType == CareerType.CareerType_Rider);
		UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), 0f, 0.2f);
		m_holdActorUIState.SetToUIStateExtra("None");
		if (p3 != null)
		{
			m_helperHeadIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(p3.CharacterShowInfo.Head) as Sprite;
			m_helperName.text = p3.Name;
			m_helperLevelText.text = p3.Level.ToString();
			UpdateHpValue(m_helperBloodBar, m_helperBloodText, p3.Hp, p3.MaxHp);
			if (p3._0024zTb())
			{
				m_helperShieldBar.SetActiveSafely(p2: true);
				UpdateHpValue(m_helperShieldBar, m_helperShieldText, p3.Shield, p3.MaxShield);
				BattleUtility.UpdateShieldLifeTime(m_helperShieldLifeTimeRoot, m_helperShieldLifeTime, p3.Shield, p3.ShieldLifeTime);
			}
			else
			{
				m_helperShieldBar.SetActiveSafely(p2: false);
			}
			m_helperShiBar.SetActiveSafely(p3.CareerType == CareerType.CareerType_Rider);
			UpdateRiderShi(m_helperShiBar, m_helperShiPreviewBar, p3.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(p3.CharacterId));
			ActorSignCareerCtrl.SetInfo(p3.CharacterId, m_propertyXieLiDummy);
			switch (p4)
			{
			case CooperateStateType.Guard:
				m_cooperateState.SetToUIStateExtra("Guard");
				break;
			case CooperateStateType.Attack:
				m_cooperateState.SetToUIStateExtra("Attack");
				break;
			default:
				m_cooperateState.SetActiveSafely(p2: false);
				break;
			}
			m_helperUIState.SetToUIStateExtra("Show");
		}
		else
		{
			m_helperUIState.SetToUIStateExtra("Close", p2: true);
		}
		m_totalDamageValue = 0;
		m_damageUIState.SetActiveSafely(p2: false);
	}

	public void UpdateActorSkillPropNumBeforeCastSkill(BattleActorInfo p1, BattleActorInfo p2, int p3, bool p4)
	{
		m_bloodTipRoot.SetActiveSafely(p2: false);
		m_shieldTipRoot.SetActiveSafely(p2: false);
		m_attackStageRoot.SetActiveSafely(p2: false);
		m_attackerSkillId = p3;
		ActorSkillBase actorSkillBase = p1.BattleActor._0024piC(p3);
		ActorSkillBase normalSkill = p2.NormalSkill;
		if (p1.ActorId == m_selfActorInfo.ActorId)
		{
			if (p1.NormalSkillId != p3)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
				if (configDataSkillInfo != null)
				{
					m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
				}
				m_skillIcon.SetActiveSafely(p2: true);
			}
			else
			{
				m_skillIcon.SetActiveSafely(p2: false);
			}
			if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)actorSkillBase._0024pdA(), p4);
			}
			else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)actorSkillBase._0024QdA(), p4);
			}
			if (normalSkill != null)
			{
				if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, p1._0024xTb(), p4);
				}
				else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, p1._0024WTb(), p4);
				}
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, p2.BattleActor));
			return;
		}
		m_skillIcon.SetActiveSafely(p2: false);
		if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
		{
			m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, p2._0024WTb(), p4);
		}
		else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
		{
			m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, p2._0024xTb(), p4);
		}
		if (normalSkill != null)
		{
			if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)normalSkill._0024QdA(), p4);
			}
			else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)normalSkill._0024pdA(), p4);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, p1.BattleActor));
		}
		else
		{
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(p2.BattleActor, p1.BattleActor));
		}
	}

	public void UpdateActorPropNumBySnapshot(BattleActorInfo p1, BattleActorInfo p2, int p3, bool p4)
	{
		if (m_propSnapshot == null)
		{
			UpdateActorSkillPropNumBeforeCastSkill(p1, p2, p3, p4);
		}
		else
		{
			if (p1 == null || p2 == null)
			{
				return;
			}
			m_bloodTipRoot.SetActiveSafely(p2: false);
			m_shieldTipRoot.SetActiveSafely(p2: false);
			m_attackStageRoot.SetActiveSafely(p2: false);
			ActorSkillBase actorSkillBase = p1.BattleActor._0024ZiC(p3);
			ActorSkillBase normalSkill = p2.NormalSkill;
			if (actorSkillBase == null || normalSkill == null)
			{
				return;
			}
			if (p1.ActorId == m_selfActorInfo.ActorId)
			{
				if (p1.NormalSkillId != p3)
				{
					ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
					if (configDataSkillInfo != null && !string.IsNullOrEmpty(configDataSkillInfo.Icon))
					{
						m_skillIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataSkillInfo.Icon);
						m_skillIcon.SetActiveSafely(p2: true);
					}
					else
					{
						m_skillIcon.SetActiveSafely(p2: false);
					}
				}
				else
				{
					m_skillIcon.SetActiveSafely(p2: false);
				}
				ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot3) => battleActorPropSnapshot3.m_actorId == p1.ActorId);
				if (battleActorPropSnapshot == null)
				{
					Debug.LogError("找不到属性快照信息 " + p1.Name);
					return;
				}
				if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
				{
					m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
					m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)battleActorPropSnapshot._0024Rab(PropertiesId.PropertiesId_Attack_F), p4);
				}
				else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
				{
					m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
					m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)battleActorPropSnapshot._0024Rab(PropertiesId.PropertiesId_Spirit_F), p4);
				}
				if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, (int)(long)battleActorPropSnapshot._0024Rab(PropertiesId.PropertiesId_MagicDefend_F), p4);
				}
				else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, (int)(long)battleActorPropSnapshot._0024Rab(PropertiesId.PropertiesId_PhysicDefend_F), p4);
				}
				m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, p2.BattleActor));
				return;
			}
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2 = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot3) => battleActorPropSnapshot3.m_actorId == p2.ActorId);
			if (battleActorPropSnapshot2 == null)
			{
				Debug.LogError("找不到属性快照信息 " + p2.Name);
				return;
			}
			m_skillIcon.SetActiveSafely(p2: false);
			if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
				m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, (int)(long)battleActorPropSnapshot2._0024Rab(PropertiesId.PropertiesId_PhysicDefend_F), p4);
			}
			else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
				m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, (int)(long)battleActorPropSnapshot2._0024Rab(PropertiesId.PropertiesId_MagicDefend_F), p4);
			}
			if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)battleActorPropSnapshot2._0024Rab(PropertiesId.PropertiesId_Spirit_F), p4);
			}
			else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)battleActorPropSnapshot2._0024Rab(PropertiesId.PropertiesId_Attack_F), p4);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, p1.BattleActor));
		}
	}

	public void UpdateActorSnapshotProp(ActionProcessBattleActorPropSnapshot p1)
	{
		m_propSnapshot = p1;
	}

	public void UpdateActorBlood()
	{
		m_bloodTipRoot.SetActiveSafely(p2: false);
		m_shieldTipRoot.SetActiveSafely(p2: false);
		UpdateHpValue(m_bloodBar, m_bloodText, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, 0f, 0.2f);
		UpdateHpValue(m_bloodBarBack, null, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, 0.2f, 0.2f);
		if (m_selfActorInfo._0024zTb())
		{
			UpdateHpValue(m_shieldBar, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBar1, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBar2, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0f, 0.2f);
			UpdateHpValueWithImage(m_shieldBarBack, null, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, 0.2f, 0.2f);
		}
		m_shieldBar.SetActiveSafely(m_selfActorInfo._0024zTb());
		m_shiBar.SetActiveSafely(m_selfActorInfo.CareerType == CareerType.CareerType_Rider);
		UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), 0f, 0.2f);
		UpdateExtraHpBar();
	}

	public void PreviewDamage(int p1, int p2, int p3, bool p4, bool p5, bool p6, bool p7, bool p8, bool p9)
	{
		m_bloodTipRoot.SetActiveSafely(p2: false);
		m_shieldTipRoot.SetActiveSafely(p2: false);
		if (p1 == m_selfActorInfo.ActorId)
		{
			if (p5 | p7 | p8)
			{
				bool flag = true;
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIFireTip);
				if (p5)
				{
					text += $"<color=#DC661FFF>{ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIDoubleHitTip)}</color>";
					flag = false;
				}
				if (p7)
				{
					text += string.Format("{0}<color=#DC661FFF>{1}</color>", flag ? string.Empty : "、", ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIChasingStrikeTip));
					flag = false;
				}
				if (p8)
				{
					text += string.Format("{0}<color=#DC661FFF>{1}</color>", flag ? string.Empty : "、", ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIDodgeTip));
				}
				m_attackStageText.text = text;
				m_attackStageRoot.SetActiveSafely(p2: true);
			}
			else
			{
				m_attackStageRoot.SetActiveSafely(p2: false);
			}
		}
		else if (p4 | p9)
		{
			string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIFireTip);
			bool flag2 = true;
			if (p4)
			{
				text2 += $"<color=#DC661FFF>{ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIAttackFastTip)}</color>";
				flag2 = false;
			}
			if (p9)
			{
				text2 += string.Format("{0}<color=#DC661FFF>{1}</color>", flag2 ? string.Empty : "、", ConfigDataUtils._0024thb(StringTableId.StringTableId_CombatBattleUIDodgeTip));
			}
			m_attackStageText.text = text2;
			m_attackStageRoot.SetActiveSafely(p2: true);
		}
		else
		{
			m_attackStageRoot.SetActiveSafely(p2: false);
		}
		int num = ((p1 == m_selfActorInfo.ActorId) ? p3 : p2);
		if (num > 0)
		{
			m_shieldBar.SetActiveSafely(m_selfActorInfo._0024zTb());
			if (m_selfActorInfo._0024zTb())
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
					m_shieldTipRoot.SetActiveSafely(p2: true);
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
					m_bloodTipRoot.SetActiveSafely(p2: true);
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
				m_bloodTipRoot.SetActiveSafely(p2: true);
			}
		}
		if (p1 != m_selfActorInfo.ActorId)
		{
			PreviewRiderShi(m_selfActorInfo, m_shiBar, m_shiPreviewBar, num, p5, p7, p9);
		}
	}

	public void ShowDamage(ActionProcessOnHit p1, BattleActorInfo p2, int p3, Action p4)
	{
		m_attackStageRoot.SetActiveSafely(p2: false);
		m_bloodTipRoot.SetActiveSafely(p2: false);
		m_shieldTipRoot.SetActiveSafely(p2: false);
		if ((p1.m_damageInfo.m_damageFlag & 2) != 0)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.m_owner._0024mGC());
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
				if (configDataCharacterShowInfo != null)
				{
					AudioPlayUtility.PlaySoundIndependently(configDataCharacterShowInfo.DodgeVoice);
				}
			}
			AudioPlayUtility.PlaySoundIndependently("EFT_CombatUI_Dodge");
			if (m_selfActorInfo != null && p1.m_owner._0024wgC() == m_selfActorInfo.ActorId)
			{
				m_onceActorUIState.SetToUIStateExtra("Dodge", p2: false, p3: true, (bool flag) =>
				{
					if (p4 != null)
					{
						p4();
					}
				});
			}
			else if (m_helperActorInfo != null && p1.m_owner._0024wgC() == m_helperActorInfo.ActorId)
			{
				if (p4 != null)
				{
					p4();
				}
			}
			else if (p4 != null)
			{
				p4();
			}
			return;
		}
		if (m_selfActorInfo != null && p1.m_owner._0024wgC() == m_selfActorInfo.ActorId)
		{
			UpdateHpValue(m_bloodBar, null, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, m_delayShowBloodChangeTime1);
			UpdateHpValue(m_bloodBarBack, m_bloodText, m_selfActorInfo.Hp, m_selfActorInfo.MaxHp, m_delayShowBloodChangeTime2);
			UpdateExtraHpBar(p1);
			if (m_selfActorInfo._0024zTb())
			{
				m_shieldBar.SetActiveSafely(p2: true);
				m_shieldBar.value = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				m_shieldBar1.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				m_shieldBar2.fillAmount = ((m_selfActorInfo.MaxShield == 0) ? 0f : ((float)m_selfActorInfo.Shield * 1f / (float)m_selfActorInfo.MaxShield));
				UpdateHpValueWithImage(m_shieldBarBack, m_shieldText, m_selfActorInfo.Shield, m_selfActorInfo.MaxShield, m_delayShowBloodChangeTime2);
			}
			else
			{
				m_shieldBar.SetActiveSafely(p2: false);
			}
		}
		else if (m_helperActorInfo != null && p1.m_owner._0024wgC() == m_helperActorInfo.ActorId)
		{
			UpdateHpValue(m_helperBloodBar, m_helperBloodText, m_helperActorInfo.Hp, m_helperActorInfo.MaxHp, m_delayShowBloodChangeTime1);
			if (m_helperActorInfo._0024zTb())
			{
				m_helperShieldBar.SetActiveSafely(p2: true);
				UpdateHpValue(m_helperShieldBar, m_helperShieldText, m_helperActorInfo.Shield, m_helperActorInfo.MaxShield, m_delayShowBloodChangeTime2);
			}
			else
			{
				m_helperShieldBar.SetActiveSafely(p2: false);
			}
		}
		if (p1.m_damageInfo != null && (p1.m_damageInfo.m_srcActor == null || (p1.m_damageInfo.m_srcActor != null && m_selfActorInfo != null && m_selfActorInfo.ActorId == p1.m_damageInfo.m_srcActor._0024wgC())))
		{
			if (p4 != null)
			{
				p4();
			}
			return;
		}
		if (GMManager.Instance.IsOpen)
		{
			string text = PlayerPrefs.GetString("nextCombatParam", string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split('|');
				if (p1.m_damageInfo != null && p1.m_damageInfo.m_destActor != null && p1.m_damageInfo.m_destActor._0024wgC() == int.Parse(array[0]))
				{
					p1.m_damageInfo.m_showDamage = int.Parse(array[1]);
					if (int.Parse(array[2]) > 0)
					{
						p1.m_damageInfo.m_damageFlag = 1;
					}
				}
				PlayerPrefs.SetString(text, string.Empty);
				PlayerPrefs.Save();
			}
		}
		m_totalDamageValue += p1.m_damageInfo.m_showDamage;
		m_damageText.text = m_totalDamageValue.ToString();
		m_damageText1.SetTextSafely(m_totalDamageValue);
		m_damageUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (p4 != null)
			{
				p4();
			}
		});
		SetDamageTxtStateName(p1.m_damageInfo);
		if ((p1.m_damageInfo.m_damageFlag & 1) != 0)
		{
			m_criticalState.SetToUIStateExtra("Show");
		}
		else
		{
			m_criticalState.SetActiveSafely(p2: false);
		}
		int num = 0;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
		if (configDataSkillInfo != null)
		{
			num = configDataSkillInfo.QuickFightAttkEffect;
		}
		if (num == 0 && p2 != null && p2.CharacterShowInfo != null)
		{
			num = p2.CharacterShowInfo.QuickFightAttkEffect;
		}
		DeSpawnDamageEffect();
		m_damageEffect = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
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

	public void ShowRiderShiChange(ActionProcessRiderShiChange p1, Action p2)
	{
		if (m_selfActorInfo != null && p1.m_actorId == m_selfActorInfo.ActorId)
		{
			UpdateRiderShi(m_shiBar, m_shiPreviewBar, m_selfActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_selfActorInfo.CharacterId), m_delayShowBloodChangeTime1);
		}
		else if (m_helperActorInfo != null && p1.m_actorId == m_helperActorInfo.ActorId)
		{
			UpdateRiderShi(m_helperShiBar, m_helperShiPreviewBar, m_helperActorInfo.RiderShi, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_helperActorInfo.CharacterId), m_delayShowBloodChangeTime1);
		}
		p2?.Invoke();
	}

	public void CooperateGuardAnnounce(BattleActorInfo p1)
	{
		m_helperActorInfo = p1;
		m_helperUIState.SetToUIStateExtra("Close");
		UpdateActorBasicInfo(m_helperActorInfo, m_opponentActorInfo, null, CooperateStateType.None);
		UpdateGuardActorDetailInfo(m_opponentActorInfo, m_selfActorInfo, m_attackerSkillId);
	}

	private void SetDamageTxtStateName(DamageInfo p1)
	{
		m_damageText.fontSize = m_defaultFontSize;
		_ = p1.m_damageFlag;
		if (BattleStaticVar.battleType != BattleType.BattleType_CTriditionalStyle)
		{
			m_damageTextState.SetToUIStateExtra("1Crit", p2: true);
			return;
		}
		if (m_damageSteps == null)
		{
			string[] array = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_DamageHurtValue).Split('|');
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
		if ((p1.m_damageFlag & 1) != 0)
		{
			arg = "Crit";
		}
		int count = m_damageSteps.Count;
		int num = Math.Abs(p1.m_showDamage);
		int j;
		for (j = 0; j < count && j < 4 && num >= m_damageSteps.get_Item(j); j++)
		{
		}
		int fontSize = (int)((float)m_defaultFontSize * m_fontMultiples.get_Item(j));
		m_damageText.fontSize = fontSize;
		m_damageText1.fontSize = fontSize;
		string p2 = $"{j + 1}{arg}";
		m_damageTextState.SetToUIStateExtra(p2, p2: true);
	}

	private void UpdateGuardActorDetailInfo(BattleActorInfo p1, BattleActorInfo p2, int p3)
	{
		m_bloodTipRoot.SetActiveSafely(p2: false);
		m_shieldTipRoot.SetActiveSafely(p2: false);
		m_attackStageRoot.SetActiveSafely(p2: false);
		m_attackerSkillId = p3;
		if (p1 == null || p2 == null)
		{
			return;
		}
		ActorSkillBase actorSkillBase = p1._0024xub(p3);
		if (actorSkillBase == null)
		{
			actorSkillBase = p1._0024Xub(p3);
		}
		if (actorSkillBase == null)
		{
			return;
		}
		ActorSkillBase normalSkill = p2.NormalSkill;
		if (p1.ActorId == m_selfActorInfo.ActorId)
		{
			if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, (int)(long)actorSkillBase._0024pdA());
			}
			else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, (int)(long)actorSkillBase._0024QdA());
			}
			if (normalSkill != null)
			{
				if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, p1._0024xTb());
				}
				else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
				{
					m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
					m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, p1._0024WTb());
				}
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(actorSkillBase, p2.BattleActor));
			return;
		}
		m_skillIcon.SetActiveSafely(p2: false);
		if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Physic))
		{
			m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_physicDefendValue, p2.PhysicDefendValue);
		}
		else if (actorSkillBase._0024vCA(SkillGroup.SkillGroup_Magic))
		{
			m_armorDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicDefendDesc);
			m_armorValue.text = GetPropertyFormatString(ref m_magicDefendValue, p2.MagicDefendValue);
		}
		if (normalSkill != null)
		{
			if (normalSkill._0024vCA(SkillGroup.SkillGroup_Magic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MagicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_magicAttackValue, p2.MagicAttackValue);
			}
			else if (normalSkill._0024vCA(SkillGroup.SkillGroup_Physic))
			{
				m_attackDesc.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_PhysicAttackDesc);
				m_attackValue.text = GetPropertyFormatString(ref m_physicAttackValue, p2.PhysicAttackValue);
			}
			m_propertyComp.SetToUIStateExtra(PropertyCompareFunc(normalSkill, p1.BattleActor));
		}
	}

	public void CooperateAnnounce(ActionProcessCooperateProcess p1, CooperateType p2, Action p3)
	{
		if (m_helperActorInfo == null || p1.m_owner._0024wgC() != m_helperActorInfo.ActorId)
		{
			return;
		}
		int skillId = p1.m_skillId;
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
		if (configDataSkillInfo != null)
		{
			m_helperSkillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(configDataSkillInfo.Icon) as Sprite;
			m_helperSkillAnnounceText.text = ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey);
		}
		else if (p3 != null)
		{
			p3();
		}
		switch (p2)
		{
		case CooperateType.CooperateType_ChangeSign:
			m_helperUIState.SetToUIStateExtra("Show", p2: true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
			break;
		case CooperateType.CooperateType_AddBuff:
			m_helperUIState.SetToUIStateExtra("Show", p2: true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
			break;
		case CooperateType.CooperateType_Debuff:
			m_helperUIState.SetToUIStateExtra("Show", p2: true);
			m_helperSkillAnnounceUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (p3 != null)
				{
					p3();
				}
			});
			break;
		default:
			if (p3 != null)
			{
				p3();
			}
			break;
		}
	}

	public void TriggerBuffAnnounce(int p1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		if (configDataActorBufInfo != null && !string.IsNullOrEmpty(configDataActorBufInfo.Icon))
		{
			m_damageUIState.SetActiveSafely(p2: false);
			switch (configDataActorBufInfo.TriggerBehaviorType)
			{
			case TriggerBehaviorType.TriggerBehaviorType_Skill:
				m_skillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Skill");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Talent:
				m_skillAnnounceTalentIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Gift");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Soul:
				m_skillAnnounceSoulIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Soul");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
				break;
			case TriggerBehaviorType.TriggerBehaviorType_Trinket:
				m_skillAnnounceIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataActorBufInfo.Icon);
				m_skillTypeUIState.SetToUIStateExtra("Equip");
				m_skillAnnounceUIState.SetToUIStateExtra("Show");
				m_skillAnnounceText.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
				break;
			}
		}
	}

	public void TriggerSkillAnnounce(int p1, BattleActorBase p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			m_skillAnnounceUIState.SetToUIStateExtra("Show");
			m_skillAnnounceIcon.sprite = AssetUtility.GetSprite(CommonUtility.GetEffectSkinSkillIcon(p2, configDataSkillInfo.Icon));
			m_skillAnnounceText.text = ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey);
		}
	}

	public bool CheckSelfOrHelpActor(int p1)
	{
		if (m_selfActorInfo == null || p1 != m_selfActorInfo.ActorId)
		{
			if (m_helperActorInfo != null)
			{
				return p1 == m_helperActorInfo.ActorId;
			}
			return false;
		}
		return true;
	}

	public bool CheckSelfActor(int p1)
	{
		if (m_selfActorInfo != null)
		{
			return p1 == m_selfActorInfo.ActorId;
		}
		return false;
	}

	public void AttachBuff(int p1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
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
		m_helperUIState.SetToUIStateExtra("Close", p2: true, p3: false);
	}

	private void PreviewRiderShi(BattleActorInfo p1, Slider p2, Slider p3, int p4, bool p5, bool p6, bool p7)
	{
		if (p1.CareerType != CareerType.CareerType_Rider)
		{
			return;
		}
		List<ConfigDataActorBufInfo> list = p1._0024Mub(FightLogicFlag.FightLogicFlag_ImmuneRemoveShiOnHit);
		if (((p4 <= 0) | p7) || (list != null && list.Count > 0))
		{
			p3.SetActiveSafely(p2: false);
			return;
		}
		int num = 1;
		if (p5)
		{
			num++;
		}
		if (p6)
		{
			num++;
		}
		p3.SetActiveSafely(p2: true);
		p3.value = p2.value;
		float endValue = (float)Mathf.Max(0, p1.RiderShi - num) * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(p1.CharacterId);
		p2.DOValue(endValue, 0.2f).SetEase(Ease.OutBounce);
	}

	private void UpdateRiderShi(Slider p1, Slider p2, int p3, int p4, float p5 = 0f, float p6 = 0f)
	{
		if (!p1.gameObject.activeSelf)
		{
			return;
		}
		p2.SetActiveSafely(p2: false);
		if (p5 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(p5, () =>
			{
				DOTween.Kill(p1);
				if (p6 > 0f)
				{
					p1.DOValue((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
				}
				else
				{
					p1.value = (float)p3 * 1f / (float)p4;
				}
			});
		}
		else
		{
			DOTween.Kill(p1);
			if (p6 > 0f)
			{
				p1.DOValue((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
			}
			else
			{
				p1.value = (float)p3 * 1f / (float)p4;
			}
		}
	}

	private void UpdateHpValue(Slider p1, Text p2, int p3, int p4, float p5 = 0f, float p6 = 0f)
	{
		if (p5 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(p5, () =>
			{
				if (p6 > 0f)
				{
					p1.DOValue((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
				}
				else
				{
					p1.value = ((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4));
				}
				if (p2 != null)
				{
					p2.text = $"{p3}";
				}
			});
		}
		else
		{
			if (p6 > 0f)
			{
				p1.DOValue((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
			}
			else
			{
				p1.value = ((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4));
			}
			if (p2 != null)
			{
				p2.text = $"{p3}";
			}
		}
	}

	private void UpdateHpValueWithImage(Image p1, Text p2, int p3, int p4, float p5 = 0f, float p6 = 0f)
	{
		if (p5 > 0f)
		{
			Singleton<TimerManager>.Instance.Start(p5, () =>
			{
				if (p6 > 0f)
				{
					p1.DOFillAmount((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
				}
				else
				{
					p1.fillAmount = ((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4));
				}
				if (p2 != null)
				{
					p2.text = $"{p3}";
				}
			});
		}
		else
		{
			if (p6 > 0f)
			{
				p1.DOFillAmount((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4), p6).SetEase(Ease.OutSine);
			}
			else
			{
				p1.fillAmount = ((p4 == 0) ? 0f : ((float)p3 * 1f / (float)p4));
			}
			if (p2 != null)
			{
				p2.text = $"{p3}";
			}
		}
	}

	private void TweenHpValue(Slider p1, Text p2, int p3, int p4)
	{
		p1.DOValue((float)p3 * 1f / (float)p4, 0.2f).SetEase(Ease.OutBounce);
		if (p2 != null)
		{
			p2.text = $"{p3}";
		}
	}

	private string GetPropertyFormatString(ref int p1, int p2, bool p3 = false)
	{
		string result;
		if (p2 == p1 || !p3)
		{
			result = p2.ToString();
		}
		else
		{
			string text = "<color=#ff0000>{0}</color>";
			string text2 = "<color=#00ff00>{0}</color>";
			result = string.Format((p2 > p1) ? text2 : text, p2);
		}
		p1 = p2;
		return result;
	}

	private string PropertyCompareFunc(ActorSkillBase p1, BattleActorChar p2)
	{
		ActorSign? p3 = null;
		if (m_propSnapshot != null && m_propSnapshot.m_actorPropSnapshots != null)
		{
			ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot = m_propSnapshot.m_actorPropSnapshots.Find((ActionProcessBattleActorPropSnapshot.BattleActorPropSnapshot battleActorPropSnapshot2) => battleActorPropSnapshot2.m_actorId == p2._0024wgC());
			if (battleActorPropSnapshot != null)
			{
				p3 = battleActorPropSnapshot.m_actorSign;
			}
		}
		int num = BattleHelper._0024Mvb(p1, p2, p3);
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

	private string PropertyCompareFunc(BattleActorChar p1, BattleActorChar p2)
	{
		int num = BattleHelper._0024mvb(p1._0024XgC(), p2._0024XgC());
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

	private bool CheckBufState(ConfigDataActorBufInfo p1, FightLogicFlag p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.HasFightLogicFlag(p2))
		{
			return true;
		}
		if (p1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			foreach (int funcParam in p1.FuncParams)
			{
				if (CheckBufState(ConfigDataLoader.Instance.GetConfigDataActorBufInfo(funcParam), p2))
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
			Singleton<ParticleManager>.Instance._0024Ipb(m_damageEffect);
			m_damageEffect = null;
		}
	}

	private void UpdateExtraHpBar(ActionProcessOnHit p1 = null)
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
			int p2 = -1;
			if (p1 != null && p1.m_damageInfo != null)
			{
				DamageInfo damageInfo = p1.m_damageInfo;
				extraHpBarCurIndex = damageInfo.m_extraHpBarCurIndex;
				if (m_selfActorInfo.Hp - damageInfo.m_damage <= 0)
				{
					p2 = damageInfo.m_extraHpBarCurIndex;
				}
			}
			m_HpBarMgr.UpdateBloodInfo(m_selfActorInfo, p2, extraHpBarCurIndex);
		}
		else
		{
			uint p3 = Convert.ToUInt32("65E2A2", 16);
			m_bloodFill.color = UIUtility.HexToColor(p3);
			p3 = Convert.ToUInt32("892A2A", 16);
			m_backColor.from = UIUtility.HexToColor(p3);
			p3 = Convert.ToUInt32("FFB5B5", 16);
			m_backColor.to = UIUtility.HexToColor(p3);
		}
		m_bloodItemParent.SetActiveSafely(flag);
		m_nextBloodFill.SetActiveSafely(flag);
	}
}
