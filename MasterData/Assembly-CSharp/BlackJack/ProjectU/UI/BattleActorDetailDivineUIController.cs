using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorDetailDivineUIController : BattleActorDetailUIController
{
	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_divineWeaponSkillButton;

	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_divineWeaponIcon;

	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig/State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_cdStateCtrl;

	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig/State/CD1/CD", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_cdText;

	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_divineWeaponGradeText;

	[AutoBind("./Main/Detail/GodWeapon/Title", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_title;

	[AutoBind("./Main/Detail/GodWeapon/GodWeaponItem/SlotBig/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_levelGroup;

	private const int BuffMaxCount4DivineWeapon = 10;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_divineWeaponSkillButton", OnDivineWeaponSkillButtonClick);
	}

	public override void UpdateAndShowActorDetailUI(BattleActorInfo _1)
	{
		UpdateAndShowActorDetailUIInternal(_1, 10);
		if (BattleCardGameHelper.IsSouShenMonsterWithEffect(_1.BattleActor, out var _))
		{
			SouShenMonsterEffectInfoUpdate();
		}
		else
		{
			DivineWeaponInfoUpdate();
		}
		if (m_descUIController != null)
		{
			m_descUIController.SetActiveSafely(_1: false);
		}
	}

	private void DivineWeaponInfoUpdate()
	{
		m_levelGroup.SetActiveSafely(_1: true);
		m_title.text = StringTableId.StringTableId_SouShenShenBing.GetString();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterBaseInfo(m_battleActorInfo.CharacterId);
		ConfigDataDivineWeaponInfo divineWeaponInfo = configDataCharacterBaseInfo.Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null || divineWeaponInfo.IsFake)
		{
			return;
		}
		int skillUnitId = configDataCharacterBaseInfo.Weapon.DivineWeaponInfo.SkillUnitId;
		int num = m_battleActorInfo.BattleActor._0024mI().m_divineWeaponUnitInfo._0024VFb();
		m_divineWeaponGradeText.text = UIUtility.GetChineseNumbers(num);
		foreach (KeyValuePair<int, ConfigDataDivineWeaponEnhanceUnitLevelInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataDivineWeaponEnhanceUnitLevelInfo())
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo value = item.Value;
			if (value.UnitId == skillUnitId && value.Level == num)
			{
				m_divineWeaponIcon.sprite = AssetUtility.GetSprite(value.Icon);
				int num2 = CheckDivineSkillCD(value);
				m_cdStateCtrl.SetToUIStateExtra((num2 > 0) ? "CD1" : "Normal");
				m_cdText.text = num2.ToString();
				break;
			}
		}
	}

	private int CheckDivineSkillCD(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
	{
		foreach (int skillBufId in _1.SkillBufIds)
		{
			ActorBufBase actorBufBase = m_battleActorInfo.BattleActor._0024QBC(skillBufId);
			if (actorBufBase != null && actorBufBase._0024ml() > 0)
			{
				return actorBufBase._0024ml();
			}
		}
		return 0;
	}

	private void OnDivineWeaponSkillButtonClick(UIControllerBase _1)
	{
		if (m_descUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab"), transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		}
		m_descUIController.SetActiveSafely(_1: true);
		if (BattleCardGameHelper.IsSouShenMonsterWithEffect(m_battleActorInfo.BattleActor, out var _2))
		{
			m_descUIController.SouShenMonsterEffectDescShow(_2);
		}
		else
		{
			m_descUIController.DivineWeaponSkillDescShow(m_battleActorInfo);
		}
	}

	private void SouShenMonsterEffectInfoUpdate()
	{
		m_cdStateCtrl.SetToUIStateExtra("Normal", true);
		m_levelGroup.SetActiveSafely(_1: false);
		string stringValue = ConfigDataLoader.Instance.GetConfigDataConfigableConst(674).StringValue;
		m_divineWeaponIcon.sprite = AssetUtility.GetSprite(stringValue);
		m_title.text = StringTableId.StringTableId_SouShenHunHe.GetString();
	}
}
