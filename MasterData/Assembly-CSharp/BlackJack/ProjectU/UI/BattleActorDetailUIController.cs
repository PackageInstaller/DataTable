using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleActorDetailUIController : UIControllerBase
{
	private class SimpleSkillUIItem : UIControllerBase
	{
		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_mainRoot;

		[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
		protected Image m_activeSkill1Image;

		[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_skillStateUIState;

		[AutoBind("./State/CD1/CD", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_positiveCdText;

		[AutoBind("./State/CD2/NumText", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_passiveCdTest;

		[AutoBind("./Times", AutoBindAttribute.InitState.NotInit, false)]
		protected GameObject m_times;

		[AutoBind("./Times/TextNum", AutoBindAttribute.InitState.NotInit, false)]
		protected Text m_timesText;

		[AutoBind("./AngerPointRoot/SkillEnergyGroup2", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_skillEnergyGroup2;

		[AutoBind("./AngerPointRoot/SkillEnergyGroup3", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_skillEnergyGroup3;

		[AutoBind("./AngerPointRoot/SkillEnergyGroup4", AutoBindAttribute.InitState.NotInit, false)]
		protected CommonUIStateController m_skillEnergyGroup4;

		public void UpdateInfo(SkillWrap p1, ConfigDataSkillInfo p2, BattleActorBase p3)
		{
			m_mainRoot.SetToUIStateExtra("PositiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(p3, p2.Icon));
			int p4;
			if (p1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD1");
				m_positiveCdText.text = p1.SkillCd.ToString();
			}
			else if (!p1._0024NUb(out p4) && p4 == 1023)
			{
				m_skillStateUIState.SetToUIStateExtra("Feng");
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(p1);
			UpdateSkillSwapInfo(p2.SkillSwap);
		}

		public void UpdateInfo(SkillWrap p1, ConfigDataPassiveSkillInfo p2, BattleActorBase p3)
		{
			m_mainRoot.SetToUIStateExtra("PassiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(p3, p2.Icon));
			int p4;
			if (p1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD2");
				m_passiveCdTest.text = p1.SkillCd.ToString();
			}
			else if (!p1._0024NUb(out p4) && (p4 == 1023 || p4 == 3215))
			{
				m_skillStateUIState.SetToUIStateExtra("Feng");
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(p1);
			UpdateSkillSwapInfo(p2.SkillSwap);
		}

		public void Hide()
		{
			m_mainRoot.SetActiveSafely(p2: false);
		}

		private void UpdateSkillEnergyState(SkillWrap p1)
		{
			if (p1 != null && p1._0024pUb())
			{
				int num = p1.Skill._0024khA();
				switch (p1.Skill._0024KhA())
				{
				case 2:
					m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup2.SetToUIStateExtra(num.ToString(), p2: true, p3: false);
					break;
				case 3:
					m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup3.SetToUIStateExtra(num.ToString(), p2: true, p3: false);
					break;
				case 4:
					m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup4.SetToUIStateExtra(num.ToString(), p2: true, p3: false);
					break;
				default:
					m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
					break;
				}
			}
			else
			{
				m_skillEnergyGroup2.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", p2: true, p3: false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", p2: true, p3: false);
			}
		}

		private void UpdateSkillSwapInfo(int p1)
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1);
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SkillSignIndex > 0)
			{
				m_times.SetActiveSafely(p2: true);
				m_timesText.text = configDataSkillSwapInfo.SkillSignIndex.ToString();
			}
			else
			{
				m_times.SetActiveSafely(p2: false);
			}
		}
	}

	public const int MAXBUFFCOUTN = 10;

	protected SkillDescUIController m_descUIController;

	protected BattleActorInfo m_battleActorInfo;

	private readonly List<Buf> m_tempBuffs = new List<Buf>();

	private readonly Dictionary<int, List<Buf>> m_buffsDict = new Dictionary<int, List<Buf>>();

	private readonly List<SimpleSkillUIItem> m_skillItems = new List<SimpleSkillUIItem>();

	private readonly Dictionary<int, List<BattleBuffItemUIController>> m_buffItemDict = new Dictionary<int, List<BattleBuffItemUIController>>();

	private readonly Dictionary<int, Transform> m_buffContentDict = new Dictionary<int, Transform>();

	private BattleActorGodDemonInfoUIController m_goldDemonUI;

	private BattleExtraHpBarManager m_hpBarMgr;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./Main/Base/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_headGroupState;

	[AutoBind("./Main/Base/HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headIcon;

	[AutoBind("./Main/Base/BloodGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bloodGroupUIState;

	[AutoBind("./Main/Base/BloodGroup/BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodBar;

	[AutoBind("./Main/Base/BloodGroup/BloodBar/Blood/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./Main/Base/BloodGroup/BloodBar/PercentValue/PercentValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodPercentValueText;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldTextValue;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/Icon_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/Icon_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./Main/Base/BloodGroup/RiderBar", AutoBindAttribute.InitState.Inactive, true)]
	protected Slider m_shiBar;

	[AutoBind("./Main/Base/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./Main/Base/GMButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./Main/Base/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Main/Base/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./Main/Base/AttackRange/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_attackRangeText;

	[AutoBind("./Main/Base/Movement/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_movementText;

	[AutoBind("./Main/Detail/PropertyGroup/PhysicalAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalAttackValue;

	[AutoBind("./Main/Detail/PropertyGroup/PhysicalArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalArmorValue;

	[AutoBind("./Main/Detail/PropertyGroup/MagicAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicAttackValue;

	[AutoBind("./Main/Detail/PropertyGroup/MagicArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicArmorValue;

	[AutoBind("./Main/Detail/PropertyGroup/Critical/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_craftValue;

	[AutoBind("./Main/Detail/BuffGroup/BuffDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_buffDescButton;

	[AutoBind("./Main/Detail/BuffGroup/BuffContent01", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent1;

	[AutoBind("./Main/Detail/BuffGroup/BuffContent02", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent2;

	[AutoBind("./Main/Detail/BuffGroup/BuffContent03", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent3;

	[AutoBind("./Main/Detail/BuffGroup/BuffIcon", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffPrefab;

	[AutoBind("./Main/Detail/SkillGroup/SkillDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillDescButton;

	[AutoBind("./Main/Detail/SkillGroup/TalentPassiveSkill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_talentSkillIcon;

	[AutoBind("./Main/Detail/SkillGroup/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_talentSkillCdRoot;

	[AutoBind("./Main/Detail/SkillGroup/LimitTime/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_talentSkillCdText;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill1;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill2;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill3;

	[AutoBind("./Main/Base/HunLianButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_hunLianButton;

	[AutoBind("./Main/Base/HunLianPanelDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_hunLianPanelDummy;

	[AutoBind("./Main/Base/BloodGroup/BloodBar/BloodBarBack/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_nextBloodFill;

	[AutoBind("./Main/Base/BloodGroup/BloodBar/FillArea/Fill", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_bloodFill;

	[AutoBind("./Main/Base/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_extraBloodCostGroup;

	[AutoBind("./Main/Base/CostGroup/CostItem/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_extraBloodNumText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill1));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill2));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill3));
		SetButtonClickListener("m_buffDescButton", OnClickBuffDetailButton);
		SetButtonClickListener("m_skillDescButton", OnClickSkillDetailButton);
		ShowOrHideBattleActorDetailPanel(p1: false, p2: true, p3: false);
		SetButtonClickListener("m_hunLianButton", OnHunLianClick);
		m_buffContentDict.set_Item(0, m_buffContent1);
		m_buffContentDict.set_Item(1, m_buffContent2);
		m_buffContentDict.set_Item(3, m_buffContent3);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (SimpleSkillUIItem skillItem in m_skillItems)
		{
			skillItem.Clear();
		}
		m_skillItems.Clear();
		if (m_descUIController != null)
		{
			m_descUIController.Clear();
		}
	}

	public void HideActorDetailUI(bool p1 = false)
	{
		ShowOrHideBattleActorDetailPanel(p1: false, p1, p3: false);
	}

	public virtual void UpdateAndShowActorDetailUI(BattleActorInfo p1)
	{
		UpdateAndShowActorDetailUIInternal(p1, 10);
	}

	protected void UpdateAndShowActorDetailUIInternal(BattleActorInfo p1, int p2)
	{
		if (p1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = p1;
		ShowOrHideBattleActorDetailPanel(p1: true, p2: false, p3: false);
		UpdateBaseInfo();
		UpdatePropInfo();
		UpdateBuffInfo(p2);
		UpdateSkillInfo();
		UpdateGodDemon();
		UpdateExtraBloodInfo();
	}

	private void ShowOrHideBattleActorDetailPanel(bool p1, bool p2, bool p3)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p1);
			if (m_descUIController != null)
			{
				m_descUIController.SetActiveSafely(p2: false);
			}
		});
	}

	private void UpdateBaseInfo()
	{
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(m_battleActorInfo.CharacterShowInfo.Head) as Sprite;
		m_name.text = m_battleActorInfo.Name;
		m_levelText.text = m_battleActorInfo.Level.ToString();
		string p;
		if (CharacterUtil.IsURLCollectionChr(m_battleActorInfo.CharacterId))
		{
			p = "DianCang";
		}
		else if (TeamUtility.IsHostTeamActorId(m_battleActorInfo.ActorId))
		{
			p = "We";
		}
		else
		{
			p = (TeamUtility.IsFriendTeamActorId(m_battleActorInfo.ActorId) ? "Friend" : "Enemy");
		}
		m_headGroupState.SetToUIStateExtra(p);
		m_bloodBar.value = (float)m_battleActorInfo.Hp * 1f / (float)m_battleActorInfo.MaxHp;
		m_bloodText.text = $"{m_battleActorInfo.Hp}/{m_battleActorInfo.MaxHp}";
		UpdateBloodPercent();
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024zTb());
		m_shieldBar.value = ((m_battleActorInfo.MaxShield == 0) ? 0f : ((float)m_battleActorInfo.Shield * 1f / (float)m_battleActorInfo.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_battleActorInfo.Shield, m_battleActorInfo.ShieldLifeTime);
		m_shieldTextValue.text = $"{m_battleActorInfo.Shield}/{m_battleActorInfo.MaxShield}";
		if (m_shiBar != null)
		{
			m_shiBar.SetActiveSafely(m_battleActorInfo.CareerType == CareerType.CareerType_Rider);
			if (m_shiBar.gameObject.activeSelf)
			{
				m_shiBar.value = (float)m_battleActorInfo.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(m_battleActorInfo.CharacterId);
			}
		}
		ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_battleActorInfo.CharacterId);
		ActorSignCareerCtrl.SetInfo(m_battleActorInfo, m_propertyDummy);
		ActorSkillBase normalSkill = m_battleActorInfo.NormalSkill;
		if (normalSkill == null)
		{
			return;
		}
		ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(normalSkill._0024iEA(out var p2));
		if (skillRangeInfoBySkillFormType != null)
		{
			string p3 = (m_battleActorInfo.CharacterInfo.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
			if (p2 > 0)
			{
				m_attackRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024thb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024Shb(p3), Color.green);
			}
			else if (p2 < 0)
			{
				m_attackRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024thb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024Shb(p3), Color.red);
			}
			else
			{
				m_attackRangeText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024Shb(p3);
			}
		}
	}

	private void UpdatePropInfo()
	{
		Fix64 p = m_battleActorInfo.BattleActor._0024hIC();
		Fix64 attack = m_battleActorInfo.BattleActor.GetAttack();
		m_physicalAttackValue.text = string.Format(GetPropertyFormatColor(p, attack), attack);
		Fix64 p2 = m_battleActorInfo.BattleActor._0024jIC();
		Fix64 fix = m_battleActorInfo.BattleActor._0024ogC();
		m_physicalArmorValue.text = string.Format(GetPropertyFormatColor(p2, fix), fix);
		Fix64 p3 = m_battleActorInfo.BattleActor._0024mIC();
		Fix64 fix2 = m_battleActorInfo.BattleActor._0024rgC();
		m_craftValue.text = string.Format(GetPropertyFormatColor(p3, fix2), (int)(long)fix2 / 10);
		Fix64 p4 = m_battleActorInfo.BattleActor._0024MIC();
		Fix64 fix3 = m_battleActorInfo.BattleActor._0024sgC();
		m_movementText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoveXSteps), UIUtility.GetMoveTypeStr(m_battleActorInfo.BattleActor._0024jI()) + string.Format(GetPropertyFormatColor(p4, fix3), (int)(long)fix3 / 1000));
		Fix64 p5 = m_battleActorInfo.BattleActor._0024HIC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(p5, spirit), spirit);
		Fix64 p6 = m_battleActorInfo.BattleActor._0024kIC();
		Fix64 fix4 = m_battleActorInfo.BattleActor._0024pgC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(p6, fix4), fix4);
	}

	private void UpdateBuffInfo(int p1)
	{
		m_buffsDict.Clear();
		foreach (KeyValuePair<int, List<BattleBuffItemUIController>> item in m_buffItemDict)
		{
			foreach (BattleBuffItemUIController item2 in item.Value)
			{
				item2.SetActiveSafely(p2: false);
			}
		}
		if (m_battleActorInfo.Bufs == null || m_battleActorInfo.Bufs.Count == 0)
		{
			return;
		}
		UpdateBufData();
		foreach (KeyValuePair<int, List<Buf>> item3 in m_buffsDict)
		{
			List<Buf> value = item3.Value;
			if (value == null)
			{
				continue;
			}
			for (int i = 0; i < value.Count && i < p1; i++)
			{
				if (!m_buffItemDict.ContainsKey(item3.Key))
				{
					m_buffItemDict.set_Item(item3.Key, new List<BattleBuffItemUIController>());
				}
				List<BattleBuffItemUIController> list = m_buffItemDict.get_Item(item3.Key);
				BattleBuffItemUIController battleBuffItemUIController;
				if (i >= list.Count)
				{
					battleBuffItemUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffPrefab, m_buffContentDict.get_Item(item3.Key)));
					list.Add(battleBuffItemUIController);
				}
				else
				{
					battleBuffItemUIController = list.get_Item(i);
				}
				battleBuffItemUIController.SetInfo(value.get_Item(i));
				battleBuffItemUIController.SetActiveSafely(p2: true);
			}
		}
	}

	private void UpdateSkillInfo()
	{
		foreach (SimpleSkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		if (m_battleActorInfo.TalentPassiveSkillId > 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(m_battleActorInfo.TalentPassiveSkillId);
			m_talentSkillIcon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(configDataPassiveSkillInfo.Icon);
			m_talentSkillIcon.SetActiveSafely(p2: true);
			ActorPassiveSkill actorPassiveSkill = m_battleActorInfo.BattleActor._0024bJC();
			if (actorPassiveSkill != null && actorPassiveSkill._0024xtC() > 0)
			{
				m_talentSkillCdText.text = actorPassiveSkill._0024xtC().ToString();
				m_talentSkillCdRoot.SetActiveSafely(p2: true);
			}
			else
			{
				m_talentSkillCdRoot.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_talentSkillIcon.SetActiveSafely(p2: false);
			m_talentSkillCdRoot.SetActiveSafely(p2: false);
		}
		int num = 0;
		foreach (SkillWrap positiveSkill in m_battleActorInfo.PositiveSkills)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
			if (configDataSkillInfo != null && configDataSkillInfo.IsDisplayOnUI && m_skillItems.Count > num)
			{
				m_skillItems.get_Item(num).UpdateInfo(positiveSkill, configDataSkillInfo, m_battleActorInfo.BattleActor);
				num++;
			}
		}
		foreach (SkillWrap passiveSkill in m_battleActorInfo.PassiveSkills)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(passiveSkill.SkillId);
			if (configDataPassiveSkillInfo2 != null && configDataPassiveSkillInfo2.IsDisplayOnUI && m_skillItems.Count > num)
			{
				_ = passiveSkill.Skill;
				m_skillItems.get_Item(num).UpdateInfo(passiveSkill, configDataPassiveSkillInfo2, m_battleActorInfo.BattleActor);
				num++;
			}
		}
	}

	private string GetPropertyFormatColor(Fix64 p1, Fix64 p2)
	{
		string result = "<color=#ff0000>{0}</color>";
		string result2 = "<color=#00ff00>{0}</color>";
		string result3 = "{0}";
		if (p1 > p2)
		{
			return result;
		}
		if (p1 < p2)
		{
			return result2;
		}
		return result3;
	}

	private void OnClickSkillDetailButton(UIControllerBase p1)
	{
		if (!m_battleActorInfo.IsHaveSkill)
		{
			return;
		}
		if (m_descUIController == null)
		{
			GameObject asset = gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab");
			if (asset == null)
			{
				Debug.LogError("对象获取失败: SkillDescUIPrefab");
				return;
			}
			GameObject p2 = GameObjectInstanteUtil.Instantiate(asset, transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(p2);
		}
		m_descUIController.SkillDescUpdateAndShow(m_battleActorInfo, p2: true, p3: false);
	}

	private void OnClickBuffDetailButton(UIControllerBase p1)
	{
		m_tempBuffs.Clear();
		if (m_tempBuffs.IsNullOrEmpty())
		{
			foreach (Buf buf in m_battleActorInfo.Bufs)
			{
				if (buf != null)
				{
					ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
					if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
					{
						m_tempBuffs.Insert(BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime) ? m_tempBuffs.Count : 0, buf);
					}
				}
			}
		}
		if (m_tempBuffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_tempBuffs);
		}
	}

	private void UpdateBloodPercent()
	{
		if (m_battleActorInfo == null)
		{
			m_bloodGroupUIState.SetToUIStateExtra("BloodValue");
			return;
		}
		m_bloodGroupUIState.SetToUIStateExtra("BloodToPercent");
		float num = (float)m_battleActorInfo.Hp * 100f / (float)m_battleActorInfo.MaxHp;
		if (num > 0f && num < 1f)
		{
			num = 1f;
		}
		int num2 = Mathf.FloorToInt(num);
		m_bloodPercentValueText.text = $"{num2}%";
		m_bloodPercentValueText.SetActiveSafely(p2: true);
	}

	private void UpdateGodDemon()
	{
		bool flag = GodDemonUIUtil.IsGodDemon(m_battleActorInfo.CharacterId);
		bool flag2 = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)m_battleActorInfo.CareerType)?.ShowDescInBattle ?? false;
		m_hunLianButton.SetActiveSafely(flag2 | flag);
		m_goldDemonUI.SetActiveSafely(p2: false);
	}

	private void OnHunLianClick(UIControllerBase p1)
	{
		bool flag = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)m_battleActorInfo.CareerType)?.ShowDescInBattle ?? false;
		if (!GodDemonUIUtil.IsGodDemon(m_battleActorInfo.CharacterId))
		{
			if (flag)
			{
				CareerDescUITask.StartUITask(m_battleActorInfo.CareerType, new Vector2(0.5f, -0.1f), m_hunLianButton.gameObject, null);
			}
			return;
		}
		if (m_goldDemonUI == null)
		{
			m_goldDemonUI = BattleActorGodDemonInfoUIController.Bind(m_hunLianPanelDummy);
		}
		m_goldDemonUI.ShowInfo(m_battleActorInfo, TeamUtility.GetFormulationListOfActorTeam(m_battleActorInfo), flag);
	}

	private void UpdateExtraBloodInfo()
	{
		if (m_battleActorInfo.BattleActor._0024zKC() <= 0)
		{
			uint p = Convert.ToUInt32("65E2A2", 16);
			m_bloodFill.color = UIUtility.HexToColor(p);
			m_extraBloodCostGroup.SetActiveSafely(p2: false);
			m_nextBloodFill.SetActiveSafely(p2: false);
			return;
		}
		m_extraBloodCostGroup.SetActiveSafely(p2: true);
		if (m_extraBloodCostGroup != null)
		{
			m_extraBloodCostGroup.SetToUIStateExtra((m_battleActorInfo._0024zTb() || m_battleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Down" : "Up");
		}
		m_nextBloodFill.SetActiveSafely(p2: true);
		if (m_hpBarMgr == null)
		{
			m_hpBarMgr = BattleExtraHpBarManager.CreateMgr(m_battleActorInfo.CharacterId, null, null, m_bloodFill, m_nextBloodFill, null);
		}
		else
		{
			m_hpBarMgr.UpdateConfigInfo(m_battleActorInfo.CharacterId);
		}
		m_hpBarMgr.UpdateBloodInfo(m_battleActorInfo);
		int num = m_battleActorInfo.BattleActor._0024zKC();
		int num2 = m_battleActorInfo.BattleActor._0024ZKC();
		m_extraBloodNumText.SetTextSafely(num - num2);
	}

	private void UpdateBufData()
	{
		foreach (Buf buf in m_battleActorInfo.Bufs)
		{
			if (buf == null)
			{
				continue;
			}
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
			if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
			{
				int key = (int)((configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special) ? IconBackgroundType.IconBackgroundType_Other : configDataActorBufInfo.IconBackgroundType);
				if (!m_buffsDict.ContainsKey(key))
				{
					m_buffsDict.set_Item(key, new List<Buf>());
				}
				m_buffsDict.get_Item(key).Add(buf);
			}
		}
		foreach (KeyValuePair<int, List<Buf>> item in m_buffsDict)
		{
			if (!item.Value.IsNullOrEmpty())
			{
				item.Value.Sort(SortBuf);
			}
		}
	}

	private int SortBuf(Buf p1, Buf p2)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.BufId);
		ConfigDataActorBufInfo configDataActorBufInfo2 = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2.BufId);
		bool flag = configDataActorBufInfo.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special;
		bool flag2 = configDataActorBufInfo2.IconBackgroundType == IconBackgroundType.IconBackgroundType_Special;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (configDataActorBufInfo.OtherBuffFlag != configDataActorBufInfo2.OtherBuffFlag)
		{
			if (!configDataActorBufInfo.OtherBuffFlag)
			{
				return 1;
			}
			return -1;
		}
		if (configDataActorBufInfo.CanBeDispersed != configDataActorBufInfo2.CanBeDispersed)
		{
			if (!configDataActorBufInfo.CanBeDispersed)
			{
				return 1;
			}
			return -1;
		}
		bool flag3 = BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime);
		bool flag4 = BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo2.LifeTime);
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}
}
