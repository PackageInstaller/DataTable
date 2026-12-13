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

public abstract class BattleCardCharDetailInfoUIBase : BattleCardDetailInfoUIBase
{
	public BattleActorChar m_previewActor;

	public StaticActor m_staticActor;

	public List<BattleCardSkillItemUI> m_skillItemList;

	public List<int> skillIdList = new List<int>();

	[AutoBind("./MainRoot/TopActorInfo/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_bloodBar;

	[AutoBind("./MainRoot/TopActorInfo/BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bloodText;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackRangeValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moveValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/PhysicalAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_physicalAttackValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/PhysicalArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_physicalArmorValue;

	[AutoBind("./MainRoot/CenterBasicInfo/LeftContainer/Craft/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_craftValue;

	[AutoBind("./MainRoot/CenterBasicInfo/RightContainer/MagicAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_magicAttackValue;

	[AutoBind("./MainRoot/CenterBasicInfo/RightContainer/MagicArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_magicArmorValue;

	[AutoBind("./MainRoot/BottomSkillInfo/TalentPassiveSkill/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentIcon;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill1;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill2;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillContainer/ActiveSkill1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skill3;

	[AutoBind("./MainRoot/BottomSkillInfo/SkillDescButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillDescButton;

	public event Action<BattleCardInstanceInfo, bool> EventOnShowSkillDes;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItemList = new List<BattleCardSkillItemUI>();
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill1));
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill2));
		m_skillItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleCardSkillItemUI>(m_skill3));
		m_skillDescButton.OnClick.AddListener(() =>
		{
			if (EventOnShowSkillDes != null)
			{
				EventOnShowSkillDes(m_cardInstanceInfo, !m_selfIsRight);
			}
		});
	}

	public override void RefreshUI(BattleCardInstanceInfo _1, bool _1)
	{
		base.RefreshUI(_1, _1);
		m_previewActor = BattleStaticVar.mainBattle._0024BVC(m_cardInstanceInfo.ControllerId, m_cardInstanceInfo.CardInstanceId) as BattleActorChar;
		if (m_previewActor == null)
		{
			if (m_cardInstanceInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				m_staticActor = GameStaticVar.gamePlayer._0024hbD(_1.CardConfigId) as StaticActor;
			}
			else
			{
				m_staticActor = GameStaticVar.gamePlayer._0024HbD(_1.CardConfigId) as StaticActor;
			}
		}
		try
		{
			RefreshBaseUI();
			RefreshPropertyUI();
			RefreshSkillUI();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshBaseUI()
	{
		int num = 0;
		int num2 = 1;
		if (m_previewActor != null)
		{
			num = m_previewActor.GetCurrHp();
			num2 = m_previewActor._0024zFC();
		}
		else if (m_staticActor != null)
		{
			num = (num2 = (int)(long)m_staticActor._0024WoC());
		}
		m_bloodBar.value = (float)num * 1f / (float)num2;
		m_bloodText.text = $"{num}/{num2}";
	}

	private void RefreshPropertyUI()
	{
		try
		{
			if (m_previewActor != null)
			{
				ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(m_previewActor._0024QIC()._0024dEA());
				m_attackRangeValue.text = skillRangeInfoBySkillFormType.SkillSelectRange;
				m_moveValue.text = ((int)(long)m_previewActor._0024WfC() / 1000).ToString();
				m_physicalAttackValue.text = m_previewActor.GetAttack().ToString();
				m_physicalArmorValue.text = m_previewActor._0024SfC().ToString();
				m_magicAttackValue.text = m_previewActor.GetSpirit().ToString();
				m_magicArmorValue.text = m_previewActor._0024TfC().ToString();
				m_craftValue.text = ((int)(long)m_previewActor._0024VfC() / 10).ToString();
				return;
			}
			if (m_staticActor != null)
			{
				ConfigDataSkillRangeInfo configDataSkillRangeInfo = m_staticActor._0024Smd();
				m_attackRangeValue.text = ((configDataSkillRangeInfo == null) ? string.Empty : configDataSkillRangeInfo.CommonSkillSelectRange);
				m_moveValue.text = ((int)(long)m_staticActor._0024WfC() / 1000).ToString();
				m_physicalAttackValue.text = m_staticActor.GetAttack().ToString();
				m_physicalAttackValue.text = m_staticActor._0024SfC().ToString();
				m_magicAttackValue.text = m_staticActor.GetSpirit().ToString();
				m_magicArmorValue.text = m_staticActor._0024TfC().ToString();
				m_craftValue.text = ((int)(long)m_staticActor._0024VfC() / 10).ToString();
				return;
			}
			ConfigDataCharacterInfo characterInfoConfig = m_cardInstanceInfo.CharacterInfoConfig;
			int num = characterInfoConfig?.PropertiesTemplateGroupIds.GetValueSafely(0, 0) ?? 0;
			ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(num);
			if (configDataCharPropertiesTemplate == null)
			{
				return;
			}
			foreach (CommonPropertyInfo properties in configDataCharPropertiesTemplate.PropertiesList)
			{
				switch (properties.Id)
				{
				case PropertiesId.PropertiesId_HpBaseMax:
					m_bloodBar.value = (float)properties.Value * 1f / (float)properties.Value;
					m_bloodText.text = $"{properties.Value}/{properties.Value}";
					break;
				case PropertiesId.PropertiesId_AttackBase:
					m_physicalAttackValue.text = properties.Value.ToString();
					break;
				case PropertiesId.PropertiesId_PhysicDefendBase:
					m_physicalAttackValue.text = properties.Value.ToString();
					break;
				case PropertiesId.PropertiesId_SpiritBase:
					m_magicAttackValue.text = properties.Value.ToString();
					break;
				case PropertiesId.PropertiesId_MagicDefendBase:
					m_magicArmorValue.text = properties.Value.ToString();
					break;
				case PropertiesId.PropertiesId_CriticalRateBase_S:
					m_craftValue.text = (properties.Value / 10).ToString();
					break;
				case PropertiesId.PropertiesId_MovePointBaseMax:
					m_moveValue.text = (properties.Value / 1000).ToString();
					break;
				case PropertiesId.PropertiesId_AdditionalCommonSkillSelectRange_D:
				{
					ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType2 = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(SkillRangeInfoHelper.GetCommonSkillSelectFormByAdditionalRange(ConfigDataLoader.Instance.GetConfigDataSkillInfo(characterInfoConfig.InitNormalSkillId).GridSelectFormType, properties.Value));
					m_attackRangeValue.text = ((skillRangeInfoBySkillFormType2 != null) ? skillRangeInfoBySkillFormType2.CommonSkillSelectRange : string.Empty);
					break;
				}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private int? GetTalentSkillId()
	{
		if (m_previewActor != null)
		{
			return m_previewActor._0024hi();
		}
		if (m_staticActor != null)
		{
			return m_staticActor._0024YoC();
		}
		ConfigDataCharacterInfo characterInfoConfig = m_cardInstanceInfo.CharacterInfoConfig;
		return (characterInfoConfig.StarSkillIdList.Count > 0) ? characterInfoConfig.StarSkillIdList.get_Item(0) : 0;
	}

	private void RefreshSkillUI()
	{
		RefreshTalentIcon(GetTalentSkillId().GetValueOrDefault(), m_talentIcon);
		skillIdList.Clear();
		if (m_previewActor != null)
		{
			foreach (ActorSkillBase item in m_previewActor._0024fhC())
			{
				if (item._0024LSC())
				{
					continue;
				}
				int num = item._0024XsC();
				if (ConfigDataLoader.Instance.IsHomologySkill(num))
				{
					int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(num);
					if (!skillIdList.Contains(homologySkillParentIdByChildId))
					{
						skillIdList.Add(homologySkillParentIdByChildId);
					}
				}
				else
				{
					skillIdList.Add(num);
				}
			}
			foreach (ActorPassiveSkill item2 in m_previewActor._0024THC())
			{
				skillIdList.Add(item2._0024XsC());
			}
		}
		else
		{
			ConfigDataCharacterInfo characterInfoConfig = m_cardInstanceInfo.CharacterInfoConfig;
			skillIdList.AddRange(characterInfoConfig.InitSkillIdList);
			skillIdList.AddRange(characterInfoConfig.InitPassiveSkillIdList);
		}
		for (int i = 0; i < m_skillItemList.Count; i++)
		{
			m_skillItemList.get_Item(i).RefreshUI((skillIdList.Count > i) ? skillIdList.get_Item(i) : 0);
		}
	}

	private void RefreshTalentIcon(int _1, Image _1)
	{
		try
		{
			if (SBSectMechanismUIUtil.GetSkillType(_1) == SkillTypeEnum.PositiveSkill)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataSkillInfo.Icon);
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo == null)
				{
					_1.SetActiveSafely(_1: false);
					return;
				}
				_1.SetActiveSafely(_1: true);
				_1.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
