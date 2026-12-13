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
		m_skillDetailUIController.SetActiveSafely(_1: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_tipsDummy.transform);
		m_buffDetailUIController.SetActiveSafely(_1: false);
		m_skillDescText.OnLinkClick.RemoveAllListeners();
		m_skillDescText.OnLinkClick.AddListener(OnClickLinkText);
		SetButtonClickListener("m_buffDescButton", OnClickBuffDetailButton);
	}

	public static BattleActorMRIDetailUICtrl CreateUIController(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodBattleActorDetailUIPrefab.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<BattleActorMRIDetailUICtrl>(gameObject);
	}

	public void UpdateAndShowActorDetailUI(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			HideActorDetailUI();
			return;
		}
		m_battleActorInfo = _1;
		ShowOrHideBattleActorDetailPanel(true, false, false);
		UpdateBaseInfo();
		UpdatePropertyUI();
		UpdateSkillUI();
		UpdateBuffInfo(10);
	}

	public void HideActorDetailUI(bool _1 = false)
	{
		ShowOrHideBattleActorDetailPanel(_1: false, _1, _1: false);
	}

	private void ShowOrHideBattleActorDetailPanel(bool _1, bool _1, bool _1)
	{
		m_mainUIState.SetToUIStateExtra(_1 ? "Show" : "Close", _1, _1, delegate
		{
			m_mainUIState.SetActiveSafely(_1);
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
		m_funangNumText.text = BattleStaticVar.mainBattle._0024ZQC(m_battleActorInfo.ControllerId).ToString();
		m_shoufuNumText.text = BattleStaticVar.mainBattle._0024XQC(m_battleActorInfo.ControllerId).Count.ToString();
		ActorSignCareerCtrl.SetInfo(m_battleActorInfo, m_propertyDummy);
		m_shieldBar.SetActiveSafely(m_battleActorInfo._0024ntb());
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
		m_bloodPercentValueText.SetActiveSafely(_1: true);
	}

	private void UpdatePropertyUI()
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
		Fix64 fix6 = m_battleActorInfo.BattleActor._0024qdC();
		Fix64 spirit = m_battleActorInfo.BattleActor.GetSpirit();
		m_magicAttackValue.text = string.Format(GetPropertyFormatColor(fix6, spirit), spirit);
		Fix64 fix7 = m_battleActorInfo.BattleActor._0024SdC();
		Fix64 fix8 = m_battleActorInfo.BattleActor._0024XAC();
		m_magicArmorValue.text = string.Format(GetPropertyFormatColor(fix7, fix8), fix8);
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

	private void UpdateSkillUI()
	{
		ControllerId controllerId = m_battleActorInfo.ControllerId;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024BqC(controllerId);
		m_skillImage.sprite = AssetUtility.GetSprite(battleActorSouShenMonsterRefiner._0024bHA().SepllIcon);
		m_skillCostText.text = battleActorSouShenMonsterRefiner._0024BHA().ToString();
		m_skillNameText.text = battleActorSouShenMonsterRefiner._0024bHA().SpellEffectName;
		m_skillDescText.text = battleActorSouShenMonsterRefiner._0024bHA().SpellEffectDesc;
		m_skillDescTextScrollRect.ScrollToTop();
		bool flag = battleActorSouShenMonsterRefiner._0024bHA().SpellEffects.IsNullOrEmpty();
		bool flag2 = battleActorSouShenMonsterRefiner._0024bHA().TalentId.IsNullOrEmpty();
		bool flag3 = flag;
		m_passiveTag.SetActiveSafely(flag3);
		bool flag4 = flag & flag2;
		m_costGroup.SetActiveSafely(!flag4 && !flag3);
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

	private void OnClickBuffDetailButton(UIControllerBase _1)
	{
		if (m_buffs != null && m_buffs.Count > 0)
		{
			BattleBuffInfoGroupUITask.ShowBuffList(m_buffs);
		}
	}

	private void OnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			if (_1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else if (_1 == "buff")
			{
				m_buffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
