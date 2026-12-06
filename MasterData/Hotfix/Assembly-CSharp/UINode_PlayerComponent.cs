using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_PlayerComponent : MonoBehaviour
{
	private static readonly int BUFF_COUNT_MAX = 10;

	[Header("蓄力槽")]
	public GameObject uiObj_stamina;

	public UI2DSprite sprite_stamina;

	public Transform effect_stamina;

	[Header("BUFF")]
	public GameObject[] arrObj_buff = new GameObject[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffIcon = new UI2DSprite[BUFF_COUNT_MAX];

	public UILabel[] arrLabel_buffCount = new UILabel[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffDuration = new UI2DSprite[BUFF_COUNT_MAX];

	public UI2DSprite[] arrSprite_buffBg = new UI2DSprite[BUFF_COUNT_MAX];

	[Header("技能豆")]
	public Transform trans_bean;

	public UI2DSprite sprite_bean_prog;

	public Transform trans_beanDivider;

	public ParticleSystem particle_heal;

	public UI2DSprite uiSprite_headIcon;

	public UI2DSprite uiSprite_hp;

	public UI2DSprite uiSprite_fadeHp;

	public UILabel uiLabel_hp;

	public UI2DSprite uiSprite_slp;

	private bool _beansGenerated;

	public void Init()
	{
		sprite_stamina.fillAmount = 0f;
		GLMisc.SetActive(trans_bean, in_enable: false);
		_beansGenerated = false;
	}

	public void UIUpdate(List<DCombatBuff> _listBuffs)
	{
		int num = 0;
		foreach (DCombatBuff _listBuff in _listBuffs)
		{
			if (!string.IsNullOrEmpty(_listBuff.Data.icon) && num < BUFF_COUNT_MAX)
			{
				arrLabel_buffCount[num].text = ((_listBuff.Count > 1) ? _listBuff.Count.ToString() : string.Empty);
				if (float.IsInfinity(_listBuff.Life))
				{
					arrSprite_buffDuration[num].fillAmount = 0f;
				}
				else
				{
					arrSprite_buffDuration[num].fillAmount = 1f - _listBuff.Life / _listBuff.Data.life;
				}
				num++;
			}
		}
	}

	public void RefreshHeadIcon(DCombater master)
	{
		uiSprite_headIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(master.BindChar?.Data.icon);
	}

	public void RefreshHp(float ratio)
	{
		uiSprite_hp.fillAmount = ratio;
		uiSprite_fadeHp.fillAmount = ratio;
	}

	public void RefreshStamina(float newCharge, float current, float max)
	{
		TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(sprite_stamina.gameObject, 0.2f);
		tweenFillAmount.from = current / max;
		tweenFillAmount.to = newCharge / max;
		current = newCharge;
		GLMisc.SetActive(effect_stamina, current >= max);
	}

	public void RefreshSlp(DCombater dc)
	{
		uiSprite_slp.fillAmount = ((dc.MaxSlp > 0) ? ((float)dc.SoulLinkPoint / (float)dc.MaxSlp) : 0f);
	}

	public void RefreshBean(DCombater dc, List<DCombatBuff> buffs)
	{
		if (dc == null)
		{
			return;
		}
		if (buffs != null && buffs.Count > 0)
		{
			if (buffs.get_Item(0) is DCombatBuffRecord dCombatBuffRecord)
			{
				sprite_bean_prog.color = CommonColor.GetElementColor(GLMisc.ParseStringToInt(dc.BindChar.OwnerBuddy.ElementType));
				GLMisc.SetActive(trans_bean, in_enable: true);
				GLMisc.HideAllChild(trans_beanDivider);
				Transform child = trans_beanDivider.GetChild(0);
				float num = 80f / (float)dCombatBuffRecord.buffMaxCount;
				for (int i = 0; i < dCombatBuffRecord.buffMaxCount - 1; i++)
				{
					Transform transform = ((i >= trans_beanDivider.childCount) ? Object.Instantiate(child, trans_beanDivider) : trans_beanDivider.GetChild(i));
					transform.localEulerAngles = new Vector3(0f, 0f, 130f - num * (float)(i + 1));
					transform.gameObject.SetActive(value: true);
				}
				sprite_bean_prog.fillAmount = (float)dCombatBuffRecord.buffCount / (float)dCombatBuffRecord.buffMaxCount;
			}
			else
			{
				GLMisc.SetActive(trans_bean, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(trans_bean, in_enable: false);
		}
	}

	public void EnableNode(UIChildNode node, bool enabled)
	{
		if (node == UIChildNode.Stamina)
		{
			GLMisc.SetActive(uiObj_stamina, enabled);
		}
	}

	public void UpdateHpChange(bool add, long hp, long maxHp)
	{
		float fillAmount = (float)hp / (float)maxHp;
		if (!add)
		{
			TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(uiSprite_fadeHp.gameObject, 0.5f);
			tweenFillAmount.from = uiSprite_hp.fillAmount;
			uiSprite_hp.fillAmount = fillAmount;
			tweenFillAmount.to = uiSprite_hp.fillAmount;
			tweenFillAmount.PlayForward();
		}
		else
		{
			uiSprite_hp.fillAmount = fillAmount;
			particle_heal.Play();
		}
	}

	public void UpdateBuff(List<DCombatBuff> buffs)
	{
		int num = -1;
		foreach (DCombatBuff buff in buffs)
		{
			if (string.IsNullOrEmpty(buff.Data.icon))
			{
				continue;
			}
			num++;
			if (num < arrObj_buff.Length)
			{
				GLMisc.SetActive(arrObj_buff[num], in_enable: true);
				arrSprite_buffIcon[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Buff.GetSprite(buff.Data.icon);
				arrLabel_buffCount[num].text = ((buff.Count > 1) ? buff.Count.ToString() : string.Empty);
				if (float.IsInfinity(buff.Life))
				{
					arrSprite_buffDuration[num].fillAmount = 0f;
				}
				else
				{
					arrSprite_buffDuration[num].fillAmount = 1f - buff.Life / buff.Data.life;
				}
				if (buff.Data.show == 1)
				{
					arrSprite_buffBg[num].color = new Color32(45, 61, 188, byte.MaxValue);
				}
				else if (buff.Data.show == 2)
				{
					arrSprite_buffBg[num].color = new Color32(220, 45, 49, byte.MaxValue);
				}
			}
		}
		for (int i = 0; i < BUFF_COUNT_MAX; i++)
		{
			if (i > num)
			{
				GLMisc.SetActive(arrObj_buff[i], in_enable: false);
			}
		}
	}

	public void SetHpText(string hpText)
	{
		uiLabel_hp.text = hpText.ToString();
	}

	public void UpdateBeanCount(List<DCombatBuff> buffs)
	{
		if (buffs != null && buffs.Count > 0 && buffs.get_Item(0) is DCombatBuffRecord dCombatBuffRecord)
		{
			sprite_bean_prog.fillAmount = (float)dCombatBuffRecord.buffCount / (float)dCombatBuffRecord.buffMaxCount;
		}
	}

	public void ShowEffect(bool enabled)
	{
		int layer = (enabled ? 8 : 31);
		Misc.SetLayer(effect_stamina.gameObject, layer);
	}
}
