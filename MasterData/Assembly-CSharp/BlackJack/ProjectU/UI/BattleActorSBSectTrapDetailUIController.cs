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

		public void UpdateInfo(SkillWrap _1, ConfigDataSkillInfo _1)
		{
			m_mainRoot.SetToUIStateExtra("PositiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1.Icon);
			if (_1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD1");
				m_positiveCdText.text = _1.SkillCd.ToString();
			}
			else
			{
				m_skillStateUIState.SetToUIStateExtra("Normal");
			}
			UpdateSkillEnergyState(_1);
			UpdateSkillSwapInfo(_1.SkillSwap);
		}

		public void UpdateInfo(SkillWrap _1, ConfigDataPassiveSkillInfo _1)
		{
			m_mainRoot.SetToUIStateExtra("PassiveSkill");
			m_activeSkill1Image.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1.Icon);
			if (_1.SkillCd > 0)
			{
				m_skillStateUIState.SetToUIStateExtra("CD2");
				m_passiveCdTest.text = _1.SkillCd.ToString();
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
			if (_1 != null && _1._0024Hub())
			{
				int num = _1.Skill._0024VGA();
				switch (_1.Skill._0024wGA())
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

	public static BattleActorSBSectTrapDetailUIController CreateUIController(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/SBVBattleActorDetailUIPrefab.prefab"), _1, _1: false);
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
		ShowOrHideBattleActorDetailPanel(false, true, false);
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
		UpdateAndShowActorDetailUIInternal(_1, 8);
	}

	protected void UpdateAndShowActorDetailUIInternal(BattleActorInfo _1, int _1)
	{
		if (_1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = _1;
		int num = m_battleActorInfo.BattleActor._0024akC();
		int num2 = m_battleActorInfo.BattleActor._0024AkC();
		m_organInfoConfig = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(num);
		m_organLevelInfo = ConfigDataSelfBuildSectOrganLevelInfo.GetOrganLevelInfoByIdLevel(num, num2);
		ShowOrHideBattleActorDetailPanel(true, false, false);
		UpdateBaseInfo();
		UpdatePropInfo();
		UpdateBuffInfo(_1);
		UpdateSkillInfo();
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
		CommonUIStateController headGroupState = m_headGroupState;
		string text;
		if (TeamUtility.IsHostTeamActorId(m_battleActorInfo.ActorId))
		{
			text = "We";
		}
		else
		{
			text = (TeamUtility.IsFriendTeamActorId(m_battleActorInfo.ActorId) ? "Friend" : "Enemy");
		}
		headGroupState.SetToUIStateExtra(text);
		m_bloodBar.value = (float)m_battleActorInfo.Hp * 1f / (float)m_battleActorInfo.MaxHp;
		m_bloodText.text = $"{m_battleActorInfo.Hp}/{m_battleActorInfo.MaxHp}";
		UpdateBloodPercent();
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024rtb());
		m_shieldBar.value = ((m_battleActorInfo.MaxShield == 0) ? 0f : ((float)m_battleActorInfo.Shield * 1f / (float)m_battleActorInfo.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_battleActorInfo.Shield, m_battleActorInfo.ShieldLifeTime);
		m_shieldTextValue.text = $"{m_battleActorInfo.Shield}/{m_battleActorInfo.MaxShield}";
		if (m_battleActorInfo._0024oTb())
		{
			m_invokeRangeValueText.text = m_battleActorInfo._0024OTb();
		}
		else
		{
			m_invokeRangeValueText.text = m_organInfoConfig.InvokeRangeText;
		}
		m_shapeValueText.text = (m_organInfoConfig.IsGiantism ? "3x3" : "1x1");
	}

	private void UpdatePropInfo()
	{
		Fix64 fix = m_battleActorInfo.BattleActor._0024lHC();
		Fix64 attack = m_battleActorInfo.BattleActor.GetAttack();
		m_physicalAttackValue.text = string.Format(GetPropertyFormatColor(fix, attack), attack);
		Fix64 fix2 = m_battleActorInfo.BattleActor._0024nHC();
		Fix64 fix3 = m_battleActorInfo.BattleActor._0024SfC();
		m_physicalArmorValue.text = string.Format(GetPropertyFormatColor(fix2, fix3), fix3);
		m_battleActorInfo.BattleActor._0024qHC();
		m_battleActorInfo.BattleActor._0024VfC();
		m_battleActorInfo.BattleActor._0024QHC();
		m_battleActorInfo.BattleActor._0024WfC();
		Fix64 fix4 = m_battleActorInfo.BattleActor._0024LHC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(fix4, spirit), spirit);
		Fix64 fix5 = m_battleActorInfo.BattleActor._0024oHC();
		Fix64 fix6 = m_battleActorInfo.BattleActor._0024TfC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(fix5, fix6), fix6);
	}

	private void UpdateBuffInfo(int _1)
	{
		m_buffs.Clear();
		foreach (BattleBuffItemUIController buffItem in m_buffItems)
		{
			buffItem.SetActiveSafely(_1: false);
		}
		m_buffNum.SetActiveSafely(_1: false);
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
			if (i >= _1)
			{
				m_buffNum.SetActiveSafely(_1: true);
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
			battleBuffItemUIController.SetActiveSafely(_1: true);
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
		m_descUIController.ShowOrganSkillDesc(m_organLevelInfo, false, true);
	}

	private void OnClickBuffDetailButton(UIControllerBase _1)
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
		m_bloodPercentValueText.SetActiveSafely(_1: true);
	}
}
