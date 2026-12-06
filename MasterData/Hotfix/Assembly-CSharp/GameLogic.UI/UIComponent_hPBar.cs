using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_hPBar : UIComponentBase, ISceneComponent
{
	public static readonly float HPBAR_RECYCLE_DURATION = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_HPBAR_RECYCLE_DURATION);

	[Header("总节点")]
	public UIWidget uiWidget_bar;

	[Header("标记节点")]
	public UIWidget uiWidget_marker;

	public UI2DSprite uiSprite_boss;

	public UI2DSprite uiSprite_elite;

	[Header("血条节点")]
	public UIWidget uiWidget_hp;

	[Header("HoldUp标记节点")]
	public UIWidget uiWidget_holdUpNormal;

	public UIWidget uiWidget_holdUpSpecial;

	public Animation anim_holdUpNormal;

	public Animation anim_holdUpSpecial;

	[Header("玩家血条")]
	public UIWidget uiWidget_self;

	public UI2DSprite uiSprite_hpSelf;

	public UI2DSprite uiSprite_hpSelfFade;

	[Header("怪物血条")]
	public UIWidget uiWidget_monster;

	public UI2DSprite uiSprite_hpMonster;

	public UI2DSprite uiSprite_shieldMonster;

	public UI2DSprite uiSprite_hpFadeMonster;

	public GameObject uiObj_resistMonster;

	public GameObject uiObj_weakMonster;

	[Header("精英怪物血条")]
	public UIWidget uiWidget_elite;

	public UI2DSprite uiSprite_hpElite;

	public UI2DSprite uiSprite_shieldElite;

	public UI2DSprite uiSprite_hpFadeElite;

	public GameObject uiObj_resistElite;

	public GameObject uiObj_weakElite;

	private DCombater _dc;

	private bool _onlyMarker;

	public Transform BindPoint { get; set; }

	public Transform Transform { get; set; }

	public List<UIWidget> Widgets { get; set; }

	public List<int> BaseDepth { get; set; }

	public DCombater DCombater => _dc;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HpChange>(CallBack_hpChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCombater);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ChangeAvatar>(CallBack_ResetBindPoint);
		((ISceneComponent)this).AwakeComponent(gameObject);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HpChange>(CallBack_hpChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDStart>(CallBack_SwitchCombater);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ChangeAvatar>(CallBack_ResetBindPoint);
		_dc = null;
		((ISceneComponent)this).ClearComponent();
	}

	public override void Reset()
	{
		uiSprite_hpMonster.fillAmount = 1f;
		uiSprite_hpSelf.fillAmount = 1f;
		uiSprite_shieldMonster.fillAmount = 0f;
		_dc = null;
		BindPoint = null;
		if (anim_holdUpNormal != null)
		{
			anim_holdUpNormal.Stop();
		}
		if (anim_holdUpSpecial != null)
		{
			anim_holdUpSpecial.Stop();
		}
	}

	public void Init(DCombater dcombater, CharacterTag tag, bool specialHoldUp)
	{
		if (dcombater == null || dcombater.BindChar == null || _dc == dcombater)
		{
			return;
		}
		_dc = dcombater;
		BindPoint = _dc.BindChar.ActiveModel["v_hud"];
		_onlyMarker = tag.Check(TagEnum.BOSS);
		if (_dc.BindChar != null && Singleton<HoldUpManager>.Get().IsNowCharacterIsHoldUp(_dc.BindChar.Data.ID) && Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp())
		{
			uiWidget_marker.alpha = 0f;
			uiWidget_hp.alpha = 0f;
			if (specialHoldUp)
			{
				uiWidget_holdUpNormal.alpha = 0f;
				uiWidget_holdUpSpecial.alpha = 1f;
				if (anim_holdUpNormal != null)
				{
					anim_holdUpNormal.Stop();
				}
				if (anim_holdUpSpecial != null)
				{
					anim_holdUpSpecial.Play();
				}
			}
			else
			{
				uiWidget_holdUpNormal.alpha = 1f;
				uiWidget_holdUpSpecial.alpha = 0f;
				if (anim_holdUpNormal != null)
				{
					anim_holdUpNormal.Play();
				}
				if (anim_holdUpSpecial != null)
				{
					anim_holdUpSpecial.Stop();
				}
			}
			Singleton<UIPanelDepthManager>.Get().SignIn(CombatUIType.Marker, this);
			uiWidget_bar.alpha = 1f;
			return;
		}
		if (_onlyMarker)
		{
			uiWidget_marker.alpha = 1f;
			if (tag.Check(TagEnum.BOSS))
			{
				uiSprite_boss.alpha = 1f;
				uiSprite_elite.alpha = 0f;
			}
			else
			{
				uiSprite_boss.alpha = 0f;
				uiSprite_elite.alpha = 1f;
			}
			uiWidget_hp.alpha = 0f;
			uiWidget_holdUpNormal.alpha = 0f;
			uiWidget_holdUpSpecial.alpha = 0f;
			Singleton<UIPanelDepthManager>.Get().SignIn(CombatUIType.Marker, this);
			uiWidget_bar.alpha = 1f;
			return;
		}
		uiWidget_marker.alpha = 0f;
		uiWidget_hp.alpha = 1f;
		uiWidget_holdUpNormal.alpha = 0f;
		uiWidget_holdUpSpecial.alpha = 0f;
		Singleton<UIPanelDepthManager>.Get().SignIn(CombatUIType.Hp, this);
		if (dcombater.Camp == Camp.Red)
		{
			uiWidget_self.alpha = 1f;
			uiWidget_monster.alpha = 0f;
			uiWidget_elite.alpha = 0f;
		}
		else if (dcombater.BindChar.Data.type == 3)
		{
			uiWidget_self.alpha = 0f;
			uiWidget_monster.alpha = 0f;
			uiWidget_elite.alpha = 1f;
		}
		else
		{
			uiWidget_self.alpha = 0f;
			uiWidget_monster.alpha = 1f;
			uiWidget_elite.alpha = 0f;
		}
		HpChange(dcombater, dcombater.Hp, dcombater.Hp, fade: false, init: true);
		UpdateElementEndure(dcombater);
		UpdateWeak();
		if (dcombater.InManual || dcombater.BindChar.Data.type == 5)
		{
			uiWidget_bar.alpha = 0f;
		}
	}

	public void UpdateInfo(bool skip)
	{
		if (!((_dc == null || _dc.BindChar == null) | skip) && !_dc.InManual && _dc.BindChar.Data.type != 5)
		{
			uiWidget_bar.alpha = ((_dc.InFighting && !_dc.Cloaking) ? 1 : 0);
			if (_dc.Camp != Camp.Red && !_onlyMarker)
			{
				UpdateElementEndure(_dc);
			}
		}
	}

	public void RecycleHpBar(float recycleTime)
	{
		GameTimer.Create(recycleTime, null, () =>
		{
			uiWidget_bar.alpha = 0f;
			GLMisc.ReleaseUIComponent(this);
		});
	}

	private void CallBack_hpChange(DCombater combater, long oldHp, long newHp, int damageType)
	{
		if (!_onlyMarker)
		{
			HpChange(combater, oldHp, newHp, fade: true, init: false);
		}
	}

	private void CallBack_SwitchCombater()
	{
		if (!_onlyMarker)
		{
			UpdateWeak();
		}
	}

	private void CallBack_ResetBindPoint(DCombater dc)
	{
		if (_dc != null && _dc == dc)
		{
			BindPoint = _dc.BindChar.ActiveModel["v_hud"];
		}
	}

	private void UpdateWeak()
	{
		if (_dc != null && _dc.Alive)
		{
			DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
			if (manualCombater != null && manualCombater.BindChar != null)
			{
				GLMisc.SetActive(uiObj_weakMonster, in_enable: false);
				GLMisc.SetActive(uiObj_weakElite, in_enable: false);
				GLMisc.SetActive(uiObj_resistMonster, in_enable: false);
				GLMisc.SetActive(uiObj_resistElite, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_weakMonster, in_enable: false);
				GLMisc.SetActive(uiObj_weakElite, in_enable: false);
				GLMisc.SetActive(uiObj_resistMonster, in_enable: false);
				GLMisc.SetActive(uiObj_resistElite, in_enable: false);
			}
		}
	}

	private void UpdateElementEndure(DCombater hitter)
	{
		if (hitter == null || hitter.BindChar == null || _dc != hitter || hitter.Core == null)
		{
			return;
		}
		UI2DSprite uI2DSprite = ((hitter.BindChar.Data.type != 3) ? uiSprite_shieldMonster : uiSprite_shieldElite);
		VecInt2 currentElementEndure = hitter.Core.CurrentElementEndure;
		int maxEndure = hitter.Core.ElementEndure.GetMaxEndure(currentElementEndure.x);
		if (currentElementEndure.x == -1 || currentElementEndure.y < 0 || maxEndure == 0 || hitter.Camp == Camp.Red)
		{
			uI2DSprite.fillAmount = 0f;
			return;
		}
		switch (currentElementEndure.x)
		{
		case 1:
			uI2DSprite.color = CommonColor.C_FireTop;
			break;
		case 3:
			uI2DSprite.color = CommonColor.C_IceTop;
			break;
		case 2:
			uI2DSprite.color = CommonColor.C_ThunderTop;
			break;
		case 4:
			uI2DSprite.color = CommonColor.C_WaveTop;
			break;
		default:
			uI2DSprite.color = Color.white;
			break;
		}
		uI2DSprite.fillAmount = (float)currentElementEndure.y / (float)maxEndure;
	}

	private void HpChange(DCombater hitter, long oldHp, long newHp, bool fade, bool init)
	{
		if (_dc == null || hitter != _dc || hitter.BindChar == null || _onlyMarker)
		{
			return;
		}
		float value = ((hitter.MaxHp > 0) ? ((float)oldHp / (float)hitter.MaxHp) : 0f);
		float value2 = ((hitter.MaxHp > 0) ? ((float)newHp / (float)hitter.MaxHp) : 0f);
		value = Mathf.Clamp(value, 0f, 1f);
		value2 = Mathf.Clamp(value2, 0f, 1f);
		uiWidget_bar.alpha = ((!_dc.Cloaking) ? 1 : 0);
		if (hitter.InManual)
		{
			if (fade)
			{
				TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(uiSprite_hpSelfFade.gameObject, 0.5f);
				tweenFillAmount.from = value;
				uiSprite_hpSelf.fillAmount = value2;
				tweenFillAmount.to = value2;
				if (!(tweenFillAmount.to > 0f) || init)
				{
					return;
				}
				GameTimer.CreateOnce("SelfHp", 2f, null, () =>
				{
					if (uiWidget_bar != null)
					{
						uiWidget_bar.alpha = 0f;
					}
				});
				return;
			}
			uiSprite_hpSelf.fillAmount = value2;
			uiSprite_hpSelfFade.fillAmount = value2;
			if (!(value2 > 0f) || init)
			{
				return;
			}
			GameTimer.CreateOnce("SelfHp", 2f, null, () =>
			{
				if (uiWidget_bar != null)
				{
					uiWidget_bar.alpha = 0f;
				}
			});
			return;
		}
		if (hitter.Camp == Camp.Red)
		{
			if (fade)
			{
				TweenFillAmount tweenFillAmount2 = UITweener.Begin<TweenFillAmount>(uiSprite_hpSelfFade.gameObject, 0.5f);
				tweenFillAmount2.from = value;
				uiSprite_hpSelf.fillAmount = value2;
				tweenFillAmount2.to = value2;
			}
			else
			{
				uiSprite_hpSelf.fillAmount = value2;
				uiSprite_hpSelfFade.fillAmount = value2;
			}
		}
		else
		{
			UI2DSprite uI2DSprite;
			UI2DSprite uI2DSprite2;
			if (hitter.BindChar.Data.type == 3)
			{
				uI2DSprite = uiSprite_hpElite;
				uI2DSprite2 = uiSprite_hpFadeElite;
			}
			else
			{
				uI2DSprite = uiSprite_hpMonster;
				uI2DSprite2 = uiSprite_hpFadeMonster;
			}
			if (fade)
			{
				TweenFillAmount tweenFillAmount3 = UITweener.Begin<TweenFillAmount>(uI2DSprite2.gameObject, 0.5f);
				tweenFillAmount3.from = value;
				uI2DSprite.fillAmount = value2;
				tweenFillAmount3.to = value2;
			}
			else
			{
				uI2DSprite.fillAmount = value2;
				uI2DSprite2.fillAmount = value2;
			}
		}
		if (hitter.BindChar.Data.type != 5 || !(value2 > 0f) || init)
		{
			return;
		}
		GameTimer.CreateOnce("ObjectHp" + _dc, 2f, null, () =>
		{
			if (uiWidget_bar != null)
			{
				uiWidget_bar.alpha = 0f;
			}
		});
	}
}
