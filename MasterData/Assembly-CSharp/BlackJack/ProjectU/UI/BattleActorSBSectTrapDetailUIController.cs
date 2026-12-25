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

public class BattleActorSBSectTrapDetailUIController : UIControllerBase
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

		public void UpdateInfo(SkillWrap p1, ConfigDataSkillInfo p2)
		{
			m_mainRoot.SetToUIStateExtra("PositiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(p2.Icon);
			if (p1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD1");
				m_positiveCdText.text = p1.SkillCd.ToString();
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(p1);
			UpdateSkillSwapInfo(p2.SkillSwap);
		}

		public void UpdateInfo(SkillWrap p1, ConfigDataPassiveSkillInfo p2)
		{
			m_mainRoot.SetToUIStateExtra("PassiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(p2.Icon);
			if (p1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD2");
				m_passiveCdTest.text = p1.SkillCd.ToString();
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

	private const int MAXBUFFCOUTN = 8;

	protected ConfigDataSelfBuildSectOrganInfo m_organInfoConfig;

	protected ConfigDataSelfBuildSectOrganLevelInfo m_organLevelInfo;

	protected SkillDescUIController m_descUIController;

	protected BattleActorInfo m_battleActorInfo;

	private readonly List<Buf> m_buffs = new List<Buf>();

	private readonly List<SimpleSkillUIItem> m_skillItems = new List<SimpleSkillUIItem>();

	private readonly List<BattleBuffItemUIController> m_buffItems = new List<BattleBuffItemUIController>();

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

	[AutoBind("./Main/Base/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./Main/Base/GMButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./Main/Base/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Main/Detail/PropertyGroup/PhysicalAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalAttackValue;

	[AutoBind("./Main/Detail/PropertyGroup/PhysicalArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalArmorValue;

	[AutoBind("./Main/Detail/PropertyGroup/MagicAttack/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicAttackValue;

	[AutoBind("./Main/Detail/PropertyGroup/MagicArmor/Value", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicArmorValue;

	[AutoBind("./Main/Detail/BuffGroup/BuffDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_buffDescButton;

	[AutoBind("./Main/Detail/BuffGroup/BuffContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent;

	[AutoBind("./Main/Detail/BuffGroup/BuffIcon", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffPrefab;

	[AutoBind("./Main/Detail/BuffGroup/BGGroup/LastBGItem/BuffNum", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buffNum;

	[AutoBind("./Main/Detail/SkillGroup/SkillDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillDescButton;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill1;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill2;

	[AutoBind("./Main/Detail/SkillGroup/SkillContent/Skill3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skill3;

	[AutoBind("./Main/Base/AttackRange/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_invokeRangeValueText;

	[AutoBind("./Main/Base/Movement/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shapeValueText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/SBVBattleActorDetailUIPrefab.prefab";

	public static BattleActorSBSectTrapDetailUIController CreateUIController(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/SBVBattleActorDetailUIPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BattleActorSBSectTrapDetailUIController>(gameObject);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill1));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill2));
		m_skillItems.Add(GameObjectUtility.AddControllerToGameObject<SimpleSkillUIItem>(m_skill3));
		SetButtonClickListener("m_buffDescButton", OnClickBuffDetailButton);
		SetButtonClickListener("m_skillDescButton", OnClickSkillDetailButton);
		ShowOrHideBattleActorDetailPanel(p1: false, p2: true, p3: false);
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
		UpdateAndShowActorDetailUIInternal(p1, 8);
	}

	protected void UpdateAndShowActorDetailUIInternal(BattleActorInfo p1, int p2)
	{
		if (p1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = p1;
		int p3 = m_battleActorInfo.BattleActor._0024XKC();
		int p4 = m_battleActorInfo.BattleActor._0024yKC();
		m_organInfoConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p3);
		m_organLevelInfo = ConfigDataSelfBuildSectOrganLevelInfo.GetOrganLevelInfoByIdLevel(p3, p4);
		ShowOrHideBattleActorDetailPanel(p1: true, p2: false, p3: false);
		UpdateBaseInfo();
		UpdatePropInfo();
		UpdateBuffInfo(p2);
		UpdateSkillInfo();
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
		CommonUIStateController headGroupState = m_headGroupState;
		string p;
		if (TeamUtility.IsHostTeamActorId(m_battleActorInfo.ActorId))
		{
			p = "We";
		}
		else
		{
			p = (TeamUtility.IsFriendTeamActorId(m_battleActorInfo.ActorId) ? "Friend" : "Enemy");
		}
		headGroupState.SetToUIStateExtra(p);
		m_bloodBar.value = (float)m_battleActorInfo.Hp * 1f / (float)m_battleActorInfo.MaxHp;
		m_bloodText.text = $"{m_battleActorInfo.Hp}/{m_battleActorInfo.MaxHp}";
		UpdateBloodPercent();
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024YTb());
		m_shieldBar.value = ((m_battleActorInfo.MaxShield == 0) ? 0f : ((float)m_battleActorInfo.Shield * 1f / (float)m_battleActorInfo.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_battleActorInfo.Shield, m_battleActorInfo.ShieldLifeTime);
		m_shieldTextValue.text = $"{m_battleActorInfo.Shield}/{m_battleActorInfo.MaxShield}";
		if (m_battleActorInfo._0024Vub())
		{
			m_invokeRangeValueText.text = m_battleActorInfo._0024wub();
		}
		else
		{
			m_invokeRangeValueText.text = m_organInfoConfig.InvokeRangeText;
		}
		m_shapeValueText.text = (m_organInfoConfig.IsGiantism ? "3x3" : "1x1");
	}

	private void UpdatePropInfo()
	{
		Fix64 p = m_battleActorInfo.BattleActor._0024hIC();
		Fix64 attack = m_battleActorInfo.BattleActor.GetAttack();
		m_physicalAttackValue.text = string.Format(GetPropertyFormatColor(p, attack), attack);
		Fix64 p2 = m_battleActorInfo.BattleActor._0024jIC();
		Fix64 fix = m_battleActorInfo.BattleActor._0024ogC();
		m_physicalArmorValue.text = string.Format(GetPropertyFormatColor(p2, fix), fix);
		m_battleActorInfo.BattleActor._0024mIC();
		m_battleActorInfo.BattleActor._0024rgC();
		m_battleActorInfo.BattleActor._0024MIC();
		m_battleActorInfo.BattleActor._0024sgC();
		Fix64 p3 = m_battleActorInfo.BattleActor._0024HIC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(p3, spirit), spirit);
		Fix64 p4 = m_battleActorInfo.BattleActor._0024kIC();
		Fix64 fix2 = m_battleActorInfo.BattleActor._0024pgC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(p4, fix2), fix2);
	}

	private void UpdateBuffInfo(int p1)
	{
		m_buffs.Clear();
		foreach (BattleBuffItemUIController buffItem in m_buffItems)
		{
			buffItem.SetActiveSafely(p2: false);
		}
		m_buffNum.SetActiveSafely(p2: false);
		if (m_battleActorInfo.Bufs == null || m_battleActorInfo.Bufs.Count == 0)
		{
			return;
		}
		foreach (Buf buf in m_battleActorInfo.Bufs)
		{
			if (buf != null)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(buf.BufId);
				if (configDataActorBufInfo != null && configDataActorBufInfo.Visible == BuffShowType.BuffShowType_Normal)
				{
					m_buffs.Insert(BattleUtility.IsBuffLifeTimeInfinite(configDataActorBufInfo.LifeTime) ? m_buffs.Count : 0, buf);
				}
			}
		}
		for (int i = 0; i < m_buffs.Count; i++)
		{
			if (i >= p1)
			{
				m_buffNum.SetActiveSafely(p2: true);
				break;
			}
			BattleBuffItemUIController battleBuffItemUIController;
			if (i >= m_buffItems.Count)
			{
				battleBuffItemUIController = GameObjectUtility.AddControllerToGameObject<BattleBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffPrefab, m_buffContent));
				m_buffItems.Add(battleBuffItemUIController);
			}
			else
			{
				battleBuffItemUIController = m_buffItems.get_Item(i);
			}
			battleBuffItemUIController.SetInfo(m_buffs.get_Item(i));
			battleBuffItemUIController.SetActiveSafely(p2: true);
		}
	}

	private void UpdateSkillInfo()
	{
		foreach (SimpleSkillUIItem skillItem in m_skillItems)
		{
			skillItem.Hide();
		}
		int num = 0;
		foreach (SkillWrap positiveSkill in m_battleActorInfo.PositiveSkills)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
			if (configDataSkillInfo != null && configDataSkillInfo.IsDisplayOnUI && m_skillItems.Count > num)
			{
				m_skillItems.get_Item(num).UpdateInfo(positiveSkill, configDataSkillInfo);
				num++;
			}
		}
		foreach (SkillWrap passiveSkill in m_battleActorInfo.PassiveSkills)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(passiveSkill.SkillId);
			if (configDataPassiveSkillInfo != null && configDataPassiveSkillInfo.IsDisplayOnUI && m_skillItems.Count > num)
			{
				_ = passiveSkill.Skill;
				m_skillItems.get_Item(num).UpdateInfo(passiveSkill, configDataPassiveSkillInfo);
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
		m_descUIController.ShowOrganSkillDesc(m_organLevelInfo, p2: false, p3: true);
	}

	private void OnClickBuffDetailButton(UIControllerBase p1)
	{
		if (m_buffs != null && m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs);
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
}
