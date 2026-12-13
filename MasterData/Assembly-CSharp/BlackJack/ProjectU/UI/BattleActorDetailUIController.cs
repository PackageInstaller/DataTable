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

		public void UpdateInfo(SkillWrap _1, ConfigDataSkillInfo _1, BattleActorBase _1)
		{
			m_mainRoot.SetToUIStateExtra("PositiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(_1, _1.Icon));
			int _2;
			if (_1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD1");
				m_positiveCdText.text = _1.SkillCd.ToString();
			}
			else if (!_1._0024Bub(out _2) && _2 == 1023)
			{
				m_skillStateUIState.SetToUIStateExtra("Feng");
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(_1);
			UpdateSkillSwapInfo(_1.SkillSwap);
		}

		public void UpdateInfo(SkillWrap _1, ConfigDataPassiveSkillInfo _1, BattleActorBase _1)
		{
			m_mainRoot.SetToUIStateExtra("PassiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(CommonUtility.GetEffectSkinSkillIcon(_1, _1.Icon));
			int _2;
			if (_1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD2");
				m_passiveCdTest.text = _1.SkillCd.ToString();
			}
			else if (!_1._0024Bub(out _2) && (_2 == 1023 || _2 == 3215))
			{
				m_skillStateUIState.SetToUIStateExtra("Feng");
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(_1);
			UpdateSkillSwapInfo(_1.SkillSwap);
		}

		public void Hide()
		{
			m_mainRoot.SetActiveSafely(_1: false);
		}

		private void UpdateSkillEnergyState(SkillWrap _1)
		{
			if (_1 != null && _1._0024dub())
			{
				int num = _1.Skill._0024YGA();
				switch (_1.Skill._0024zGA())
				{
				case 2:
					m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup2.SetToUIStateExtra(num.ToString(), true, false);
					break;
				case 3:
					m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup3.SetToUIStateExtra(num.ToString(), true, false);
					break;
				case 4:
					m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup4.SetToUIStateExtra(num.ToString(), true, false);
					break;
				default:
					m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
					m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
					break;
				}
			}
			else
			{
				m_skillEnergyGroup2.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup3.SetToUIStateExtra("None", true, false);
				m_skillEnergyGroup4.SetToUIStateExtra("None", true, false);
			}
		}

		private void UpdateSkillSwapInfo(int _1)
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1);
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SkillSignIndex > 0)
			{
				m_times.SetActiveSafely(_1: true);
				m_timesText.text = configDataSkillSwapInfo.SkillSignIndex.ToString();
			}
			else
			{
				m_times.SetActiveSafely(_1: false);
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
		ShowOrHideBattleActorDetailPanel(false, true, false);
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

	public void HideActorDetailUI(bool _1 = false)
	{
		ShowOrHideBattleActorDetailPanel(_1: false, _1, _1: false);
	}

	public virtual void UpdateAndShowActorDetailUI(BattleActorInfo _1)
	{
		UpdateAndShowActorDetailUIInternal(_1, 10);
	}

	protected void UpdateAndShowActorDetailUIInternal(BattleActorInfo _1, int _1)
	{
		if (_1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = _1;
		ShowOrHideBattleActorDetailPanel(true, false, false);
		UpdateBaseInfo();
		UpdatePropInfo();
		UpdateBuffInfo(_1);
		UpdateSkillInfo();
		UpdateGodDemon();
		UpdateExtraBloodInfo();
	}

	private void ShowOrHideBattleActorDetailPanel(bool _1, bool _1, bool _1)
	{
		m_mainUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1, delegate
		{
			m_mainUIState.SetActiveSafely(_1);
			if (m_descUIController != null)
			{
				m_descUIController.SetActiveSafely(_1: false);
			}
		});
	}

	private void UpdateBaseInfo()
	{
		m_headIcon.sprite = Singleton<LoaderManager>.Instance.GetResource(m_battleActorInfo.CharacterShowInfo.Head) as Sprite;
		m_name.text = m_battleActorInfo.Name;
		m_levelText.text = m_battleActorInfo.Level.ToString();
		string text;
		if (CharacterUtil.IsURLCollectionChr(m_battleActorInfo.CharacterId))
		{
			text = "DianCang";
		}
		else if (TeamUtility.IsHostTeamActorId(m_battleActorInfo.ActorId))
		{
			text = "We";
		}
		else
		{
			text = (TeamUtility.IsFriendTeamActorId(m_battleActorInfo.ActorId) ? "Friend" : "Enemy");
		}
		m_headGroupState.SetToUIStateExtra(text);
		m_bloodBar.value = (float)m_battleActorInfo.Hp * 1f / (float)m_battleActorInfo.MaxHp;
		m_bloodText.text = $"{m_battleActorInfo.Hp}/{m_battleActorInfo.MaxHp}";
		UpdateBloodPercent();
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024ntb());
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
		ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(normalSkill._0024FEA(out var ));
		if (skillRangeInfoBySkillFormType != null)
		{
			string text2 = (m_battleActorInfo.CharacterInfo.IsGiantism ? skillRangeInfoBySkillFormType.BossSkillSelectRangeStrKey : skillRangeInfoBySkillFormType.SkillSelectRangeStrKey);
			if ( > 0)
			{
				m_attackRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024kGb(text2), Color.green);
			}
			else if ( < 0)
			{
				m_attackRangeText.text = UIUtility.AddColorTag(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024kGb(text2), Color.red);
			}
			else
			{
				m_attackRangeText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FiringRange) + ConfigDataUtils._0024kGb(text2);
			}
		}
	}

	private void UpdatePropInfo()
	{
		Fix64 fix = m_battleActorInfo.BattleActor._0024PdC();
		Fix64 attack = m_battleActorInfo.BattleActor.GetAttack();
		m_physicalAttackValue.text = string.Format(GetPropertyFormatColor(fix, attack), attack);
		Fix64 fix2 = m_battleActorInfo.BattleActor._0024RdC();
		Fix64 fix3 = m_battleActorInfo.BattleActor._0024WAC();
		m_physicalArmorValue.text = string.Format(GetPropertyFormatColor(fix2, fix3), fix3);
		Fix64 fix4 = m_battleActorInfo.BattleActor._0024UdC();
		Fix64 fix5 = m_battleActorInfo.BattleActor._0024ZAC();
		m_craftValue.text = string.Format(GetPropertyFormatColor(fix4, fix5), (int)(long)fix5 / 10);
		Fix64 fix6 = m_battleActorInfo.BattleActor._0024vdC();
		Fix64 fix7 = m_battleActorInfo.BattleActor._0024AbC();
		m_movementText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MoveXSteps), UIUtility.GetMoveTypeStr(m_battleActorInfo.BattleActor._0024jI()) + string.Format(GetPropertyFormatColor(fix6, fix7), (int)(long)fix7 / 1000));
		Fix64 fix8 = m_battleActorInfo.BattleActor._0024qdC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(fix8, spirit), spirit);
		Fix64 fix9 = m_battleActorInfo.BattleActor._0024SdC();
		Fix64 fix10 = m_battleActorInfo.BattleActor._0024XAC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(fix9, fix10), fix10);
	}

	private void UpdateBuffInfo(int _1)
	{
		m_buffsDict.Clear();
		foreach (KeyValuePair<int, List<BattleBuffItemUIController>> item in m_buffItemDict)
		{
			foreach (BattleBuffItemUIController item2 in item.Value)
			{
				item2.SetActiveSafely(_1: false);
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
			for (int i = 0; i < value.Count && i < _1; i++)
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
				battleBuffItemUIController.SetActiveSafely(_1: true);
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
			m_talentSkillIcon.SetActiveSafely(_1: true);
			ActorPassiveSkill actorPassiveSkill = m_battleActorInfo.BattleActor._0024JeC();
			if (actorPassiveSkill != null && actorPassiveSkill._0024BoC() > 0)
			{
				m_talentSkillCdText.text = actorPassiveSkill._0024BoC().ToString();
				m_talentSkillCdRoot.SetActiveSafely(_1: true);
			}
			else
			{
				m_talentSkillCdRoot.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_talentSkillIcon.SetActiveSafely(_1: false);
			m_talentSkillCdRoot.SetActiveSafely(_1: false);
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

	private string GetPropertyFormatColor(Fix64 _1, Fix64 _1)
	{
		string result = "<color=#ff0000>{0}</color>";
		string result2 = "<color=#00ff00>{0}</color>";
		string result3 = "{0}";
		if (_1 > _1)
		{
			return result;
		}
		if (_1 < _1)
		{
			return result2;
		}
		return result3;
	}

	private void OnClickSkillDetailButton(UIControllerBase _1)
	{
		if (!m_battleActorInfo.IsHaveSkill)
		{
			return;
		}
		if (m_descUIController == null)
		{
			GameObject asset = base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("SkillDescUIPrefab");
			if (asset == null)
			{
				Debug.LogError("对象获取失败: SkillDescUIPrefab");
				return;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, transform);
			m_descUIController = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(gameObject);
		}
		m_descUIController.SkillDescUpdateAndShow(m_battleActorInfo, true, false);
	}

	private void OnClickBuffDetailButton(UIControllerBase _1)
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
		m_bloodPercentValueText.SetActiveSafely(_1: true);
	}

	private void UpdateGodDemon()
	{
		bool flag = GodDemonUIUtil.IsGodDemon(m_battleActorInfo.CharacterId);
		bool flag2 = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)m_battleActorInfo.CareerType)?.ShowDescInBattle ?? false;
		m_hunLianButton.SetActiveSafely(flag2 | flag);
		m_goldDemonUI.SetActiveSafely(_1: false);
	}

	private void OnHunLianClick(UIControllerBase _1)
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
		if (m_battleActorInfo.BattleActor._0024fFC() <= 0)
		{
			uint num = Convert.ToUInt32("65E2A2", 16);
			m_bloodFill.color = UIUtility.HexToColor(num);
			m_extraBloodCostGroup.SetActiveSafely(_1: false);
			m_nextBloodFill.SetActiveSafely(_1: false);
			return;
		}
		m_extraBloodCostGroup.SetActiveSafely(_1: true);
		if (m_extraBloodCostGroup != null)
		{
			m_extraBloodCostGroup.SetToUIStateExtra((m_battleActorInfo._0024ntb() || m_battleActorInfo.CareerType == CareerType.CareerType_Rider) ? "Down" : "Up");
		}
		m_nextBloodFill.SetActiveSafely(_1: true);
		if (m_hpBarMgr == null)
		{
			m_hpBarMgr = BattleExtraHpBarManager.CreateMgr(m_battleActorInfo.CharacterId, null, null, m_bloodFill, m_nextBloodFill, null);
		}
		else
		{
			m_hpBarMgr.UpdateConfigInfo(m_battleActorInfo.CharacterId);
		}
		m_hpBarMgr.UpdateBloodInfo(m_battleActorInfo);
		int num2 = m_battleActorInfo.BattleActor._0024fFC();
		int num3 = m_battleActorInfo.BattleActor._0024FFC();
		m_extraBloodNumText.SetTextSafely(num2 - num3);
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

	private int SortBuf(Buf _1, Buf _1)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.BufId);
		ConfigDataActorBufInfo configDataActorBufInfo2 = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1.BufId);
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
