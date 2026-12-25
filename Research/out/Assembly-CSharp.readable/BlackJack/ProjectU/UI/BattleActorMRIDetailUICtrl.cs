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

public class BattleActorMRIDetailUICtrl : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodBattleActorDetailUIPrefab.prefab";

	public BattleActorInfo m_battleActorInfo;

	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	public readonly List<Buf> m_buffs = new List<Buf>();

	public readonly List<BattleBuffItemUIController> m_buffItems = new List<BattleBuffItemUIController>();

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

	[AutoBind("./Main/Base/ItemGroup1/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shoufuNumText;

	[AutoBind("./Main/Base/ItemGroup2/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_funangNumText;

	[AutoBind("./Main/Base/NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./Main/Base/GMButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_gmButton;

	[AutoBind("./Main/Base/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBar;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldTextValue;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/Icon_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./Main/Base/BloodGroup/ShieldBar/Icon_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./Main/Detail/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillImage;

	[AutoBind("./Main/Detail/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillCostText;

	[AutoBind("./Main/Detail/TextGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillNameText;

	[AutoBind("./Main/Detail/TextGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ScrollRect m_skillDescTextScrollRect;

	[AutoBind("./Main/Detail/TextGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected UnderscoreLinkText m_skillDescText;

	[AutoBind("./Main/Detail/SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_costGroup;

	[AutoBind("./Main/Detail/SkillGroup/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_passiveTag;

	[AutoBind("./Main/Detail/Five/Item01/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalAttackValue;

	[AutoBind("./Main/Detail/Five/Item02/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicAttackValue;

	[AutoBind("./Main/Detail/Five/Item03/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_physicalArmorValue;

	[AutoBind("./Main/Detail/Five/Item04/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_magicArmorValue;

	[AutoBind("./Main/Detail/Five/Item05/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_craftValue;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_tipsDummy;

	[AutoBind("./Main/Detail/BuffGroup/BuffDetailButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_buffDescButton;

	[AutoBind("./Main/Detail/BuffGroup/BuffContent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_buffContent;

	[AutoBind("./Main/Detail/BuffGroup/BuffIcon", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_buffPrefab;

	[AutoBind("./Main/Detail/BuffGroup/BGGroup/LastBGItem/BuffNum", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_buffNum;

	[AutoBind("./Main/Base/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_tipsDummy.transform);
		m_skillDetailUIController.SetActiveSafely(p2: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_tipsDummy.transform);
		m_buffDetailUIController.SetActiveSafely(p2: false);
		m_skillDescText.OnLinkClick.RemoveAllListeners();
		m_skillDescText.OnLinkClick.AddListener(OnClickLinkText);
		SetButtonClickListener("m_buffDescButton", OnClickBuffDetailButton);
	}

	public static BattleActorMRIDetailUICtrl CreateUIController(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodBattleActorDetailUIPrefab.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BattleActorMRIDetailUICtrl>(gameObject);
	}

	public void UpdateAndShowActorDetailUI(BattleActorInfo p1)
	{
		if (p1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = p1;
		ShowOrHideBattleActorDetailPanel(p1: true, p2: false, p3: false);
		UpdateBaseInfo();
		UpdatePropertyUI();
		UpdateSkillUI();
		UpdateBuffInfo(10);
	}

	public void HideActorDetailUI(bool p1 = false)
	{
		ShowOrHideBattleActorDetailPanel(p1: false, p1, p3: false);
	}

	private void ShowOrHideBattleActorDetailPanel(bool p1, bool p2, bool p3)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p1);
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
		m_funangNumText.text = BattleStaticVar.mainBattle._0024CWC(m_battleActorInfo.ControllerId).ToString();
		m_shoufuNumText.text = BattleStaticVar.mainBattle._0024AWC(m_battleActorInfo.ControllerId).Count.ToString();
		ActorSignCareerCtrl.SetInfo(m_battleActorInfo, m_propertyDummy);
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024zTb());
		m_shieldBar.value = ((m_battleActorInfo.MaxShield == 0) ? 0f : ((float)m_battleActorInfo.Shield * 1f / (float)m_battleActorInfo.MaxShield));
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, m_battleActorInfo.Shield, m_battleActorInfo.ShieldLifeTime);
		m_shieldTextValue.text = $"{m_battleActorInfo.Shield}/{m_battleActorInfo.MaxShield}";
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

	private void UpdatePropertyUI()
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
		Fix64 p4 = m_battleActorInfo.BattleActor._0024HIC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(p4, spirit), spirit);
		Fix64 p5 = m_battleActorInfo.BattleActor._0024kIC();
		Fix64 fix3 = m_battleActorInfo.BattleActor._0024pgC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(p5, fix3), fix3);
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

	private void UpdateSkillUI()
	{
		ControllerId controllerId = m_battleActorInfo.ControllerId;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(controllerId);
		m_skillImage.sprite = AssetUtility.GetSprite(battleActorSouShenMonsterRefiner._0024MHA().SepllIcon);
		m_skillCostText.text = battleActorSouShenMonsterRefiner._0024nHA().ToString();
		m_skillNameText.text = battleActorSouShenMonsterRefiner._0024MHA().SpellEffectName;
		m_skillDescText.text = battleActorSouShenMonsterRefiner._0024MHA().SpellEffectDesc;
		m_skillDescTextScrollRect.ScrollToTop();
		bool flag = battleActorSouShenMonsterRefiner._0024MHA().SpellEffects.IsNullOrEmpty();
		bool flag2 = battleActorSouShenMonsterRefiner._0024MHA().TalentId.IsNullOrEmpty();
		bool flag3 = flag;
		m_passiveTag.SetActiveSafely(flag3);
		bool flag4 = flag & flag2;
		m_costGroup.SetActiveSafely(!flag4 && !flag3);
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

	private void OnClickBuffDetailButton(UIControllerBase p1)
	{
		if (m_buffs != null && m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs);
		}
	}

	private void OnClickLinkText(string p1, string p2)
	{
		if (int.TryParse(p2, out var result))
		{
			if (p1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, p3: false);
			}
			else if (p1 == "buff")
			{
				m_buffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
