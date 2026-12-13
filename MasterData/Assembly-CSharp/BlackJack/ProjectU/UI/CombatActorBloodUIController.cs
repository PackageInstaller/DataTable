using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CombatActorBloodUIController : UIControllerBase
{
	private int m_totalDamageValue;

	private int m_bloodValue;

	private int m_shieldValue;

	private BattleExtraHpBarManager m_HpBarMgr;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_headState;

	[AutoBind("./HeadGroup/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./BloodBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodSlider;

	[AutoBind("./BloodBar/BloodBarBack", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_bloodSliderBack;

	[AutoBind("./BloodBar/BloodText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bloodText;

	[AutoBind("./ShieldBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldSlider;

	[AutoBind("./ShieldBar/ShieldBarBack", AutoBindAttribute.InitState.NotInit, false)]
	protected Slider m_shieldBarBack;

	[AutoBind("./ShieldBar/ShieldText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldText;

	[AutoBind("./ShieldBar/Shield_Image", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shieldLifeTimeRoot;

	[AutoBind("./ShieldBar/Shield_Image/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_shieldLifeTime;

	[AutoBind("./NameGroup/Name", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_name;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_level;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./PropertyComp", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_propertyComp;

	[AutoBind("./Damage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_damageUIState;

	[AutoBind("./Damage/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_damageText;

	[AutoBind("./BloodBar/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bloodFill;

	[AutoBind("./BloodBar/FillBack", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_nextBloodFill;

	[AutoBind("./BloodBar/CostGroup/CostItem", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_bloodItemPrefab;

	[AutoBind("./BloodBar/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bloodItemParent;

	[AutoBind("./RiderBar", AutoBindAttribute.InitState.Inactive, false)]
	protected Slider m_shiSlider;

	public BattleActorInfo ActorInfo { get; set; }

	public int PropertyAdvantag { get; set; }

	public void OnHit(BloodChangeWrap _1)
	{
		UpdateTotalDamage(_1.ShowBloodChange + _1.ShowShieldChange);
		UpdateShieldValue(_1.ShieldChange, _1.IsLastHit, _1: false);
		UpdateShiValue();
		int num = -1;
		int num2 = ((ActorInfo == null) ? (-1) : ActorInfo.ExtraHpBarCurIndex);
		if (m_bloodValue + _1.BloodChange <= 0 && _1.IsLastHit && num2 == _1.ExtraHpBarCurIndex)
		{
			num = num2;
		}
		UpdateBloodValue(_1.BloodChange, _1.IsLastHit, _1: false);
		UpdateExtraHpBar(num, _1.ExtraHpBarCurIndex, num2);
	}

	public void UpdateActorInfo()
	{
		m_damageUIState.SetActiveSafely(_1: false);
		m_totalDamageValue = 0;
		m_icon.sprite = Singleton<LoaderManager>.Instance.GetResource(ActorInfo.CharacterShowInfo.Head) as Sprite;
		m_name.text = ActorInfo.Name;
		m_level.text = ActorInfo.Level.ToString();
		CommonUIStateController propertyComp = m_propertyComp;
		string text;
		if (PropertyAdvantag == 1)
		{
			text = "Advantage";
		}
		else
		{
			text = ((PropertyAdvantag == -1) ? "Inferiority" : "None");
		}
		propertyComp.SetToUIStateExtra(text);
		ActorSignCareerCtrl.SetInfo(ActorInfo, m_propertyDummy);
		if (m_shieldSlider != null)
		{
			m_shieldSlider.SetActiveSafely(ActorInfo._0024ntb());
		}
		if (m_shiSlider != null)
		{
			m_shiSlider.SetActiveSafely(ActorInfo.CareerType == CareerType.CareerType_Rider);
		}
		m_bloodValue = ActorInfo.Hp;
		m_shieldValue = ActorInfo.Shield;
		UpdateShieldValue(0, true, true);
		UpdateBloodValue(0, true, true);
		UpdateShiValue();
		UpdateHeadUIState();
		int extraHpBarCurIndex = ActorInfo.ExtraHpBarCurIndex;
		UpdateExtraHpBar(-1, extraHpBarCurIndex);
	}

	public void UpdateShiValue()
	{
		if (m_shiSlider != null && ActorInfo != null)
		{
			m_shiSlider.value = (float)ActorInfo.RiderShi * 1f / (float)ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(ActorInfo.CharacterId);
		}
	}

	private void UpdateShieldValue(int _1, bool _1, bool _1)
	{
		if (ActorInfo == null)
		{
			return;
		}
		m_shieldValue = Mathf.Max(0, Mathf.Min(ActorInfo.MaxShield, m_shieldValue + _1));
		if (m_shieldText != null)
		{
			m_shieldText.text = $"{m_shieldValue}/{ActorInfo.MaxShield}";
		}
		float duration = (_1 ? 0f : 0.3f);
		if (m_shieldSlider != null)
		{
			if (ActorInfo.MaxShield == 0)
			{
				m_shieldSlider.value = 0f;
			}
			else
			{
				m_shieldSlider.value = (float)m_shieldValue * 1f / (float)ActorInfo.MaxShield;
			}
		}
		BattleUtility.UpdateShieldLifeTime(m_shieldLifeTimeRoot, m_shieldLifeTime, ActorInfo.Shield, ActorInfo.ShieldLifeTime);
		if (_1 && m_shieldBarBack != null)
		{
			if (ActorInfo.MaxShield == 0)
			{
				m_shieldBarBack.DOValue(0f, duration).SetEase(Ease.OutSine);
			}
			else
			{
				m_shieldBarBack.DOValue((float)m_shieldValue * 1f / (float)ActorInfo.MaxShield, duration).SetEase(Ease.OutSine);
			}
		}
	}

	private void UpdateBloodValue(int _1, bool _1, bool _1)
	{
		if (ActorInfo == null)
		{
			return;
		}
		m_bloodValue = Mathf.Max(0, Mathf.Min(ActorInfo.MaxHp, m_bloodValue + _1));
		if (m_bloodText != null)
		{
			m_bloodText.text = $"{m_bloodValue}/{ActorInfo.MaxHp}";
		}
		float duration = (_1 ? 0f : 0.3f);
		if (m_bloodSlider != null)
		{
			if (ActorInfo.MaxHp == 0)
			{
				m_bloodSlider.value = 0f;
			}
			else
			{
				m_bloodSlider.value = (float)m_bloodValue * 1f / (float)ActorInfo.MaxHp;
			}
		}
		if (_1 && m_bloodSliderBack != null)
		{
			if (ActorInfo.MaxHp == 0)
			{
				m_bloodSliderBack.DOValue(0f, duration).SetEase(Ease.OutSine);
			}
			else
			{
				m_bloodSliderBack.DOValue((float)m_bloodValue * 1f / (float)ActorInfo.MaxHp, duration).SetEase(Ease.OutSine);
			}
		}
	}

	private void UpdateTotalDamage(int _1)
	{
		m_totalDamageValue += _1;
		if (m_totalDamageValue == int.MinValue)
		{
			m_totalDamageValue++;
			Debug.LogError("totalDamage is error");
		}
		m_damageText.text = Mathf.Abs(m_totalDamageValue).ToString();
		m_damageUIState.SetToUIStateExtra("Show");
	}

	private void UpdateHeadUIState()
	{
		bool flag = TeamUtility.IsFriendTeamType(ActorInfo.TeamType);
		if (CharacterUtil.IsURLCollectionChr(ActorInfo.CharacterId))
		{
			m_headState.SetToUIStateExtra("DianCang", true);
		}
		else
		{
			m_headState.SetToUIStateExtra(flag ? "We" : "Enemy", true);
		}
	}

	private void UpdateExtraHpBar(int _1 = -1, int _1 = -1, int _1 = -1)
	{
		if (ActorInfo != null)
		{
			bool flag = false;
			if (m_HpBarMgr == null)
			{
				m_HpBarMgr = BattleExtraHpBarManager.CreateMgr(ActorInfo.CharacterId, m_bloodItemPrefab, m_bloodItemParent, m_bloodFill, m_nextBloodFill, null);
				flag = m_HpBarMgr != null;
			}
			else
			{
				flag = m_HpBarMgr.UpdateConfigInfo(ActorInfo.CharacterId);
			}
			if (flag)
			{
				m_HpBarMgr.UpdateBloodInfo(ActorInfo, _1, _1, _1);
			}
			else
			{
				uint num = Convert.ToUInt32("65E2A2", 16);
				m_bloodFill.color = UIUtility.HexToColor(num);
			}
			m_bloodItemParent.SetActiveSafely(flag);
			m_nextBloodFill.SetActiveSafely(flag);
		}
	}
}
