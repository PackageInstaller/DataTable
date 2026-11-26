using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleCombo : UIModule, IUpdateSystem
{
	protected class Const
	{
		public static string goCombo = "goCombo";

		public static string txt_combo = "txt_combo";

		public static string txt_combo_bg = "txt_combo_bg";

		public static string txt_damage = "txt_damage";

		public static string txt_damage_bg = "txt_damage_bg";

		public static string txt_showCombo = "txt_showCombo";

		public static string txt_showCombo_bg = "txt_showCombo_bg";

		public static string txt_combo30 = "txt_combo30";

		public static string txt_combo30_bg = "txt_combo30_bg";

		public static string txt_combo30_bg_2 = "txt_combo30_bg_2";

		public static string txt_comboMask30 = "txt_comboMask30";

		public static string txt_comboMask30_bg = "txt_comboMask30_bg";

		public static string txt_comboMask = "txt_comboMask";

		public static string txt_comboMask_bg = "txt_comboMask_bg";

		public static string txt_combo100 = "txt_combo100";

		public static string txt_combo100_bg = "txt_combo100_bg";

		public static string fx1_obj = "fx1_obj";
	}

	private Animation _showAnim;

	private ComboTextEffect _comboDmgEft;

	private Animation _numAnim;

	private ParticleSystem _particleGlow;

	private bool _bHide;

	private int _oldCombo;

	private int _currentCombo;

	private int _oldDamage;

	private int _currentDamage;

	public override void Created()
	{
		InitNodeState();
	}

	private void InitNodeState()
	{
		bind.SetString(Const.txt_combo, string.Empty);
		bind.SetString(Const.txt_combo_bg, string.Empty);
		bind.SetString(Const.txt_damage, string.Empty);
		bind.SetString(Const.txt_damage_bg, string.Empty);
		bind.SetString(Const.txt_showCombo, string.Empty);
		bind.SetString(Const.txt_showCombo_bg, string.Empty);
		bind.SetString(Const.txt_combo30, string.Empty);
		bind.SetString(Const.txt_combo30_bg, string.Empty);
		bind.SetString(Const.txt_combo30_bg_2, string.Empty);
		bind.SetString(Const.txt_comboMask30, string.Empty);
		bind.SetString(Const.txt_comboMask30_bg, string.Empty);
		bind.SetString(Const.txt_comboMask, string.Empty);
		bind.SetString(Const.txt_comboMask_bg, string.Empty);
		bind.SetString(Const.txt_combo100, string.Empty);
		bind.SetString(Const.txt_combo100_bg, string.Empty);
		bind.SetBool(Const.fx1_obj, val: false);
		_showAnim = bind.GetComponent<Animation>("showAnim");
		_comboDmgEft = bind.GetComponent<ComboTextEffect>("comboDmgEffect");
		_numAnim = bind.GetComponent<Animation>("numAnim");
		_particleGlow = bind.GetComponent<ParticleSystem>("par_glow");
	}

	public override void OnOpen()
	{
		RegisterListeners();
		bind.SetBool(Const.goCombo, val: false);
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
		if (_bHide && _showAnim.gameObject.activeSelf && (!gameObject.activeInHierarchy || !_showAnim.IsPlaying("anim_battle_combo_stopAndHide")))
		{
			bind.SetBool(Const.goCombo, val: false);
		}
	}

	public override void OnShow()
	{
		if (_bHide)
		{
			bind.SetBool(Const.goCombo, val: false);
			return;
		}
		_showAnim.Stop();
		_showAnim.Play("anim_battle_combo_show");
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
		_comboDmgEft.SetNum(totalDamage);
		_oldDamage = totalDamage;
	}

	private void InterRefreshCombo(int combo)
	{
		bind.SetBool(Const.goCombo, val: true);
		if (_oldCombo.Equals(combo))
		{
			return;
		}
		_oldCombo = combo;
		if (!(_numAnim == null))
		{
			if (_bHide)
			{
				_showAnim.Stop();
				_showAnim.Play("anim_battle_combo_show");
				_bHide = false;
			}
			string val = ((combo > 999) ? "999" : combo.ToString());
			_numAnim.Stop();
			_particleGlow.Simulate(0f);
			_particleGlow.Play();
			if (combo < 30)
			{
				bind.SetBool(Const.fx1_obj, val: false);
				_numAnim.Play("anim_battle_combo_numjump_less30");
				bind.SetString(Const.txt_showCombo, val);
				bind.SetString(Const.txt_showCombo_bg, val);
				bind.SetString(Const.txt_combo, val);
				bind.SetString(Const.txt_combo_bg, val);
			}
			else if (combo < 100)
			{
				bind.SetBool(Const.fx1_obj, val: false);
				_numAnim.Play("anim_battle_combo_numjump_less100");
				bind.SetString(Const.txt_combo30, val);
				bind.SetString(Const.txt_combo30_bg, val);
				bind.SetString(Const.txt_combo30_bg_2, val);
				bind.SetString(Const.txt_comboMask30, val);
				bind.SetString(Const.txt_comboMask30_bg, val);
			}
			else
			{
				bind.SetBool(Const.fx1_obj, val: true);
				_numAnim.Play("anim_battle_combo_numjump");
				bind.SetString(Const.txt_comboMask, val);
				bind.SetString(Const.txt_comboMask_bg, val);
				bind.SetString(Const.txt_combo100, val);
				bind.SetString(Const.txt_combo100_bg, val);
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
		if (_showAnim.gameObject.activeInHierarchy)
		{
			_showAnim.Play("anim_battle_combo_stopAndHide");
			return;
		}
		_showAnim.Stop();
		bind.SetBool(Const.goCombo, val: false);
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
