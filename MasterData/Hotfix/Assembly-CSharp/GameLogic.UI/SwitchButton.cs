using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SwitchButton : SkillButton
{
	[Header("换人按钮")]
	public UI2DSprite uiSprite_hp;

	public UI2DSprite uiSprite_slp;

	public Transform uiTrans_slpFeedback;

	public ParticleSystem particle_heal;

	public Transform trans_ougiEffect;

	public ParticleSystem particle_ougi;

	public UI2DSprite sprite_ougi;

	public GameObject uiObj_slpEffect;

	public GameObject uiObj_switchEffect;

	public GameObject uiObj_skInactive;

	public GameObject uiObj_info;

	public GameObject uiObj_death;

	public UIWidget uiWidget_character;

	private DCombater _dc;

	public bool Active
	{
		get
		{
			if (gameObject.activeSelf)
			{
				return uiSprite_hp.fillAmount > 0f;
			}
			return false;
		}
	}

	protected override void DoClick(bool isPressed)
	{
		if (!isPressed)
		{
			if (button == ControlButton.U)
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_ClickSwitchButton>()?.Invoke(1);
			}
			else if (button == ControlButton.D)
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_ClickSwitchButton>()?.Invoke(2);
			}
		}
	}

	private void Update()
	{
		if (_dc != null && _dc.Alive)
		{
			CheckQteReady();
		}
	}

	public void RefreshData(DCombater dc)
	{
		if (dc != null)
		{
			_dc = dc;
			UpdateHp(dc, dc.Hp, changed: false);
			UpdateRp(dc);
			UpdateSlp(dc);
			UpdateCD(dc);
			EnableSwitch(disabled: false);
			RefreshCharacterState(dc.BindChar, dc.Alive);
			RefreshCharacterElement(dc);
			GLMisc.SetActive(uiObj_slpEffect, in_enable: false);
		}
	}

	public void RefreshDeadData(Character character)
	{
		if (character != null)
		{
			uiSprite_slp.fillAmount = 0f;
			uiSprite_cd.fillAmount = 0f;
		}
		RefreshCharacterState(character, alive: false);
	}

	public void UpdateHp(DCombater dc, long newHp, bool changed)
	{
		if (dc != null && dc == _dc)
		{
			float fillAmount = uiSprite_hp.fillAmount;
			uiSprite_hp.fillAmount = ((dc.MaxHp > 0) ? ((float)newHp / (float)dc.MaxHp * 0.6f) : 0f);
			if ((fillAmount < uiSprite_hp.fillAmount) & changed)
			{
				particle_heal.Play();
			}
		}
	}

	public void UpdateRp(DCombater dc)
	{
		if (dc != null)
		{
			GLMisc.SetActive(trans_ougiEffect, dc.MaxRp > 0 && (float)dc.Rp == (float)dc.MaxRp);
			uiSprite_slp.fillAmount = ((dc.MaxRp > 0) ? ((float)dc.Rp / (float)dc.MaxRp * 0.385f) : 0f);
			uiSprite_slp.color = CommonColor.GetElementColor(dc.elementType);
		}
	}

	public void UpdateSlp(DCombater dc)
	{
	}

	public void UpdateCD(DCombater dc)
	{
		if (dc != null && dc.Team != null && _dc == dc)
		{
			float num = dc.MaxSwitchCD;
			float num2 = dc.SwitchCD;
			if (num2 < dc.Team.StageSkillCD)
			{
				num2 = dc.Team.StageSkillCD;
				num = DCombatTeam.MaxStageSkillCD;
			}
			uiSprite_cd.fillAmount = ((num > 0f) ? (num2 / num) : 0f);
			GLMisc.SetActive(uiObj_switchEffect, num2 >= num);
		}
	}

	public void EnableSwitch(bool disabled)
	{
		GLMisc.SetActive(uiObj_skInactive, disabled);
	}

	private void CheckQteReady()
	{
		bool in_enable = false;
		if (_dc != null && _dc.Team != null)
		{
			float num = _dc.SwitchCD;
			if (num < _dc.Team.StageSkillCD)
			{
				num = _dc.Team.StageSkillCD;
			}
			DCombater stagedCombater = _dc.Team.GetStagedCombater();
			if (stagedCombater != null)
			{
				bool num2 = stagedCombater.SoulLinkPoint >= stagedCombater.MaxSlp && stagedCombater.MaxSlp > 0;
				bool flag = num <= 0f;
				in_enable = (num2 & flag) && MonoSingleton<DCombatFramePlayer>.Get().MarkTarget != null;
			}
		}
		GLMisc.SetActive(uiObj_slpEffect, in_enable);
	}

	private void RefreshCharacterState(Character character, bool alive)
	{
		if (character == null)
		{
			GLMisc.SetActive(gameObject, in_enable: false);
			return;
		}
		GLMisc.SetActive(gameObject, in_enable: true);
		uiSprite_skillIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(character.Data.icon);
		if (!alive)
		{
			uiSprite_skillIcon.shader = Shader.Find("Unlit/Transparent Grayed");
			GLMisc.SetActive(uiObj_info, in_enable: false);
			GLMisc.SetActive(uiObj_death, in_enable: true);
			uiWidget_character.alpha = 0.7f;
		}
		else
		{
			uiSprite_skillIcon.shader = Shader.Find("Unlit/Transparent Colored");
			GLMisc.SetActive(uiObj_info, in_enable: true);
			GLMisc.SetActive(uiObj_death, in_enable: false);
			uiWidget_character.alpha = 1f;
		}
	}

	private void RefreshCharacterElement(DCombater dc)
	{
		Color elementColor = CommonColor.GetElementColor(Convert.ToInt32(dc.BindChar.Data.element_type));
		sprite_ougi.color = elementColor;
		ParticleSystem.MainModule main = particle_ougi.main;
		main.startColor = elementColor;
	}
}
