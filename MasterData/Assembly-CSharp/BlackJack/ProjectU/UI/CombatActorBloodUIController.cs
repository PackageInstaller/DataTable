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

	public void OnHit(BloodChangeWrap p1)
	{
		UpdateTotalDamage(p1.ShowBloodChange + p1.ShowShieldChange);
		UpdateShieldValue(p1.ShieldChange, p1.IsLastHit, p3: false);
		UpdateShiValue();
		int p2 = -1;
		int num = ((ActorInfo == null) ? (-1) : ActorInfo.ExtraHpBarCurIndex);
		if (m_bloodValue + p1.BloodChange <= 0 && p1.IsLastHit && num == p1.ExtraHpBarCurIndex)
		{
			p2 = num;
		}
		UpdateBloodValue(p1.BloodChange, p1.IsLastHit, p3: false);
		UpdateExtraHpBar(p2, p1.ExtraHpBarCurIndex, num);
	}

	public void UpdateActorInfo()
	{
		m_damageUIState.SetActiveSafely(p2: false);
		m_totalDamageValue = 0;
		m_icon.sprite = Singleton<LoaderManager>.Instance.GetResource(ActorInfo.CharacterShowInfo.Head) as Sprite;
		m_name.text = ActorInfo.Name;
		m_level.text = ActorInfo.Level.ToString();
		CommonUIStateController propertyComp = m_propertyComp;
		string p;
		if (PropertyAdvantag == 1)
		{
			p = "Advantage";
		}
		else
		{
			p = ((PropertyAdvantag == -1) ? "Inferiority" : "None");
		}
		propertyComp.SetToUIStateExtra(p);
		ActorSignCareerCtrl.SetInfo(ActorInfo, m_propertyDummy);
		if (m_shieldSlider != null)
		{
			m_shieldSlider.SetActiveSafely(ActorInfo._0024zTb());
		}
		if (m_shiSlider != null)
		{
			m_shiSlider.SetActiveSafely(ActorInfo.CareerType == CareerType.CareerType_Rider);
		}
		m_bloodValue = ActorInfo.Hp;
		m_shieldValue = ActorInfo.Shield;
		UpdateShieldValue(0, p2: true, p3: true);
		UpdateBloodValue(0, p2: true, p3: true);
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

	private void UpdateShieldValue(int p1, bool p2, bool p3)
	{
		if (ActorInfo == null)
		{
			return;
		}
		m_shieldValue = Mathf.Max(0, Mathf.Min(ActorInfo.MaxShield, m_shieldValue + p1));
		if (m_shieldText != null)
		{
			m_shieldText.text = $"{m_shieldValue}/{ActorInfo.MaxShield}";
		}
		float duration = (p3 ? 0f : 0.3f);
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
		if (p2 && m_shieldBarBack != null)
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

	private void UpdateBloodValue(int p1, bool p2, bool p3)
	{
		if (ActorInfo == null)
		{
			return;
		}
		m_bloodValue = Mathf.Max(0, Mathf.Min(ActorInfo.MaxHp, m_bloodValue + p1));
		if (m_bloodText != null)
		{
			m_bloodText.text = $"{m_bloodValue}/{ActorInfo.MaxHp}";
		}
		float duration = (p3 ? 0f : 0.3f);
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
		if (p2 && m_bloodSliderBack != null)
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

	private void UpdateTotalDamage(int p1)
	{
		m_totalDamageValue += p1;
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
			m_headState.SetToUIStateExtra("DianCang", p2: true);
		}
		else
		{
			m_headState.SetToUIStateExtra(flag ? "We" : "Enemy", p2: true);
		}
	}

	private void UpdateExtraHpBar(int p1 = -1, int p2 = -1, int p3 = -1)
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
				m_HpBarMgr.UpdateBloodInfo(ActorInfo, p1, p2, p3);
			}
			else
			{
				uint p4 = Convert.ToUInt32("65E2A2", 16);
				m_bloodFill.color = UIUtility.HexToColor(p4);
			}
			m_bloodItemParent.SetActiveSafely(flag);
			m_nextBloodFill.SetActiveSafely(flag);
		}
	}
}
