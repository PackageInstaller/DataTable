using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleComboMobile : UIModule, IUpdateSystem
{
	private const string GO_COMBO = "goCombo";

	private const string TXT_COMBO = "txt_combo";

	private const string TXT_COMBO_BG = "txt_combo_bg";

	private const string TXT_DAMAGE = "txt_damage";

	private const string TXT_DAMAGE_BG = "txt_damage_bg";

	private const string TXT_COMBO30_BG_2 = "txt_combo30_bg_2";

	private const string FX1_OBJ = "fx1_obj";

	private const string GO_999BG = "go_999bg";

	private GameObjectBinderWrapBool m_goCombo;

	private LTextBinderWrap<string> m_txtCombo;

	private LTextBinderWrap<string> m_txtComboBg;

	private LTextBinderWrap<string> m_txtDamage;

	private LTextBinderWrap<string> m_txtDamageBg;

	private LTextBinderWrap<string> m_txtCombo30Bg2;

	private GameObjectBinderWrapBool m_fx1Obj;

	private GameObjectBinderWrapBool m_go999bg;

	private const string PAR_GLOW = "par_glow";

	private const string COMBO_DMG_EFFECT = "comboDmgEffect";

	private const string NUM_ANIM = "numAnim";

	private const string SHOW_ANIM = "showAnim";

	private ParticleSystem m_parGlow;

	private ComboTextEffect m_comboDmgEffect;

	private Animation m_numAnim;

	private Animation m_showAnim;

	private bool _bHide;

	private int _oldCombo;

	private int _currentCombo;

	private int _oldDamage;

	private int _currentDamage;

	public override void BindComponent()
	{
		base.BindComponent();
		m_parGlow = bind.GetComponent<ParticleSystem>("par_glow");
		m_comboDmgEffect = bind.GetComponent<ComboTextEffect>("comboDmgEffect");
		m_numAnim = bind.GetComponent<Animation>("numAnim");
		m_showAnim = bind.GetComponent<Animation>("showAnim");
		m_goCombo = new GameObjectBinderWrapBool("goCombo", bind);
		m_txtCombo = new LTextBinderWrap<string>("txt_combo", bind);
		m_txtComboBg = new LTextBinderWrap<string>("txt_combo_bg", bind);
		m_txtDamage = new LTextBinderWrap<string>("txt_damage", bind);
		m_txtDamageBg = new LTextBinderWrap<string>("txt_damage_bg", bind);
		m_txtCombo30Bg2 = new LTextBinderWrap<string>("txt_combo30_bg_2", bind);
		m_fx1Obj = new GameObjectBinderWrapBool("fx1_obj", bind);
		m_go999bg = new GameObjectBinderWrapBool("go_999bg", bind);
	}

	public override void Created()
	{
		InitNodeState();
	}

	private void InitNodeState()
	{
		m_txtCombo.Value = string.Empty;
		m_txtComboBg.Value = string.Empty;
		m_txtDamage.Value = string.Empty;
		m_txtDamageBg.Value = string.Empty;
		m_txtCombo30Bg2.Value = string.Empty;
		m_fx1Obj.Value = false;
		m_go999bg.Value = false;
	}

	public override void OnOpen()
	{
		RegisterListeners();
		m_goCombo.Value = false;
		_bHide = true;
		InitCombo();
	}

	public void OnUpdate(float time)
	{
		if (_oldCombo != _currentCombo)
		{
			InterRefreshCombo(_currentCombo);
		}
		if (_oldDamage != _currentDamage)
		{
			InterRefreshTotalDamage(_currentDamage);
		}
		if (_bHide && m_showAnim.gameObject.activeSelf && (!gameObject.activeInHierarchy || !m_showAnim.IsPlaying("anim_battle_combo_stopAndHide")))
		{
			m_goCombo.Value = false;
		}
	}

	public override void OnShow()
	{
		if (_bHide)
		{
			m_goCombo.Value = false;
			return;
		}
		m_showAnim.Stop();
		m_showAnim.Play("anim_battle_combo_show");
	}

	private void InitCombo()
	{
		int comboCount = AzurWorld.UIBattleDataMgr.GetComboCount();
		if (comboCount > 0)
		{
			float comboTotalDamange = AzurWorld.UIBattleDataMgr.GetComboTotalDamange();
			ComboEventArgs e = ClassManager.Get<ComboEventArgs>();
			e.comboCount = comboCount;
			e.totalDamange = comboTotalDamange;
			OnRefreshCombo(e);
			ClassManager.Free(e);
		}
	}

	private void OnRefreshCombo(Lens.Gameplay.Modules.BigWorld.BaseEventArgs arg)
	{
		ComboEventArgs e = arg as ComboEventArgs;
		_currentCombo = e.comboCount;
		_currentDamage = Mathf.RoundToInt(e.totalDamange);
	}

	private void InterRefreshTotalDamage(int totalDamage)
	{
		m_comboDmgEffect.SetNum(totalDamage);
		_oldDamage = totalDamage;
	}

	private void InterRefreshCombo(int combo)
	{
		m_goCombo.Value = true;
		if (_oldCombo.Equals(combo))
		{
			return;
		}
		_oldCombo = combo;
		if (!(m_comboDmgEffect == null))
		{
			if (_bHide)
			{
				m_showAnim.Stop();
				m_showAnim.Play("anim_battle_combo_show");
				_bHide = false;
			}
			string value = ((combo > 999) ? "999" : combo.ToString());
			m_numAnim.Stop();
			m_parGlow.Simulate(0f);
			m_parGlow.Play();
			m_txtCombo.Value = value;
			m_txtComboBg.Value = value;
			m_txtCombo30Bg2.Value = value;
			m_go999bg.Value = combo > 999;
			if (combo < 30)
			{
				m_fx1Obj.Value = false;
				m_numAnim.Play("anim_battle_combo_numjump_less30");
			}
			else if (combo < 100)
			{
				m_fx1Obj.Value = false;
				m_numAnim.Play("anim_battle_combo_numjump_less100");
			}
			else
			{
				m_fx1Obj.Value = true;
				m_numAnim.Play("anim_battle_combo_numjump");
			}
		}
	}

	private void OnComboDisappear(Lens.Gameplay.Modules.BigWorld.BaseEventArgs arg)
	{
		_oldCombo = 0;
		_oldDamage = 0;
		_currentCombo = 0;
		_currentDamage = 0;
		_bHide = true;
		if (m_showAnim.gameObject.activeInHierarchy)
		{
			m_showAnim.Play("anim_battle_combo_stopAndHide");
			return;
		}
		m_showAnim.Stop();
		m_goCombo.Value = false;
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.RefreshCombo, OnRefreshCombo);
		ExternalManager.AddEvent(EExternalEventType.ComboDisappear, OnComboDisappear);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.RefreshCombo, OnRefreshCombo);
		ExternalManager.RemoveEvent(EExternalEventType.ComboDisappear, OnComboDisappear);
	}

	public override void OnClose()
	{
		RemoveListeners();
	}
}
