using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class BossHp : MonoBehaviour
{
	private static readonly Color[] _HP_COLORS = new Color[7]
	{
		new Color(127f / 255f, 188f / 255f, 1f / 15f),
		new Color(1f / 15f, 188f / 255f, 155f / 255f),
		new Color(1f / 15f, 141f / 255f, 188f / 255f),
		new Color(1f / 15f, 78f / 255f, 188f / 255f),
		new Color(135f / 255f, 0f, 235f / 255f),
		new Color(235f / 255f, 0f, 253f / 255f),
		new Color(253f / 255f, 0f, 148f / 255f)
	};

	private static readonly int _NUMBER_HP_BAR = 2;

	private static readonly float _TIME_BAR_SWITCH = 0.5f;

	public float FrontBarScale = 1f;

	public float BackBarScale = 1f;

	public float FrontBarX;

	public float BackBarX;

	public float FrontBarY;

	public float BackBarY;

	public float FrontBarYMiddle = 6f;

	public float BackBarYMiddle = -6f;

	public UILabel uiLabel_name;

	public UILabel uiLabel_hpStage;

	public DynamicHPBar_arch[] uiArrScript_hpBar = new DynamicHPBar_arch[_NUMBER_HP_BAR];

	public UI2DSprite uiSprite_qteBar;

	public UI2DSprite uiSprite_trait;

	public GameObject uiObj_increase;

	public GameObject uiObj_decrease;

	private uint _bossSerial;

	private bool _barInited;

	private List<Color> _stageColor = new List<Color>();

	private int _currentStage;

	private int _totalStage = 1;

	private float _switchBegingTime;

	private bool _prepareSwitchBar;

	private Dictionary<int, long> _dictmaxHp = new Dictionary<int, long>();

	private int _attackType = -1;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ShieldPointChange>(CallBack_qpChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FakeShieldPointChange>(CallBack_qpChange);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ShieldPointChange>(CallBack_qpChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FakeShieldPointChange>(CallBack_qpChange);
	}

	public void Init(uint in_serial)
	{
		_bossSerial = in_serial;
		_barInited = false;
		_stageColor.Clear();
		_currentStage = 0;
		_totalStage = 1;
		_switchBegingTime = 0f;
		_prepareSwitchBar = false;
		_dictmaxHp.Clear();
		uiLabel_name.text = string.Empty;
		uiArrScript_hpBar[1].uiSprite_bg.depth = 1;
		uiArrScript_hpBar[1].uiSprite_fade.depth = 2;
		uiArrScript_hpBar[1].uiSprite_hp.depth = 3;
		uiArrScript_hpBar[0].uiSprite_bg.depth = 4;
		uiArrScript_hpBar[0].uiSprite_fade.depth = 5;
		uiArrScript_hpBar[0].uiSprite_hp.depth = 6;
		uiArrScript_hpBar[0].transform.localPosition = new Vector3(FrontBarX, FrontBarY, 0f);
		uiArrScript_hpBar[1].transform.localPosition = new Vector3(BackBarX, BackBarY, 0f);
		uiArrScript_hpBar[0].transform.localScale = new Vector3(FrontBarScale, FrontBarScale, 1f);
		uiArrScript_hpBar[1].transform.localScale = new Vector3(BackBarScale, BackBarScale, 1f);
		uiArrScript_hpBar[0].uiSprite_hp.color = Color.white;
		uiArrScript_hpBar[1].uiSprite_hp.color = Color.white;
		NGUITools.SetActive(uiObj_increase, state: false);
		NGUITools.SetActive(uiObj_decrease, state: false);
	}

	private void Update()
	{
		if (_bossSerial == 0)
		{
			return;
		}
		if (_prepareSwitchBar)
		{
			_prepareSwitchBar = false;
			_switchBegingTime = Time.realtimeSinceStartup;
		}
		updateBarSwitch();
		if (!Singleton<CharacterManager>.Valid() || !Singleton<DCombatManager>.Valid())
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(_bossSerial);
		if (validCombater == null)
		{
			return;
		}
		long num = 1L;
		if (validCombater.BindChar != null)
		{
			if (_dictmaxHp.ContainsKey(validCombater.BindChar.Data.ID))
			{
				num = _dictmaxHp.get_Item(validCombater.BindChar.Data.ID);
			}
			else
			{
				num = Math.Max(validCombater.MaxHp, 1L);
				_dictmaxHp.Add(validCombater.BindChar.Data.ID, num);
			}
		}
		float in_phase = (float)validCombater.Hp / (float)num;
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(validCombater.BindChar.Data.ID);
		if (data != null)
		{
			uiLabel_name.text = data.name;
			_attackType = data.attackType;
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null)
			{
				UpdateAttackBonusState(target);
			}
			if (!_barInited)
			{
				_barInited = initHpBar(num, data.bossHpBar);
			}
		}
		if (_barInited)
		{
			updateHpBar(in_phase);
			CallBack_qpChange(validCombater, validCombater.ShieldPoint);
		}
	}

	private bool initHpBar(long in_totlaHP, long in_hpPerBar)
	{
		_totalStage = (int)(in_totlaHP / ((in_hpPerBar > 0) ? in_hpPerBar : 1));
		_totalStage = Math.Max(1, _totalStage);
		_stageColor.Clear();
		for (int i = 0; i < _totalStage; i++)
		{
			if (i >= _HP_COLORS.Length - 1 || i == _totalStage - 1)
			{
				_stageColor.Add(_HP_COLORS[_HP_COLORS.Length - 1]);
				continue;
			}
			if (i == 0)
			{
				_stageColor.Add(_HP_COLORS[i]);
				continue;
			}
			float num = (float)_HP_COLORS.Length / (float)Mathf.Min(_totalStage, _HP_COLORS.Length);
			int num2 = Mathf.FloorToInt((float)i * num);
			_stageColor.Add(_HP_COLORS[num2]);
		}
		uiArrScript_hpBar[0].uiSprite_hp.color = _stageColor.get_Item(0);
		if (_stageColor.Count > 1)
		{
			uiArrScript_hpBar[1].uiSprite_hp.color = _stageColor.get_Item(1);
			NGUITools.SetActive(uiArrScript_hpBar[1].gameObject, state: true);
		}
		else
		{
			NGUITools.SetActive(uiArrScript_hpBar[1].gameObject, state: false);
		}
		return true;
	}

	private void updateHpBar(float in_phase)
	{
		float num = Mathf.Clamp(in_phase, 0f, 1f);
		float num2 = 1f / (float)_totalStage;
		int num3 = _totalStage - 1;
		if (num > 0f)
		{
			num3 = Math.Min(Mathf.FloorToInt((1f - num) / num2), _totalStage - 1);
		}
		if (_currentStage != num3)
		{
			_currentStage = num3;
			_prepareSwitchBar = true;
			return;
		}
		float in_phase2 = (num - (float)(_totalStage - 1 - num3) * num2) / num2;
		int num4 = ((_currentStage % _NUMBER_HP_BAR != 0) ? 1 : 0);
		int num5 = ((_currentStage % _NUMBER_HP_BAR == 0) ? 1 : 0);
		uiArrScript_hpBar[num4].UpdateHpPhase(in_phase2);
		uiArrScript_hpBar[num5].UpdateHpPhase((_currentStage == _totalStage - 1) ? 0f : 1f);
		uiLabel_hpStage.text = Localization.Get("Code_UI__NUM") + (_totalStage - num3);
		if (in_phase == 0f)
		{
			uiLabel_hpStage.text = Localization.Get("Code_UI__NUM") + "0";
		}
	}

	public void UpdateAttackBonusState(Character in_nowChar)
	{
		if (!(in_nowChar == null))
		{
			switch (in_nowChar.Data.attackType)
			{
			case 0:
				GLMisc.SetActive(uiObj_increase, _attackType == 1);
				GLMisc.SetActive(uiObj_decrease, _attackType == 2);
				break;
			case 1:
				GLMisc.SetActive(uiObj_increase, _attackType == 2);
				GLMisc.SetActive(uiObj_decrease, _attackType == 0);
				break;
			case 2:
				GLMisc.SetActive(uiObj_increase, _attackType == 0);
				GLMisc.SetActive(uiObj_decrease, _attackType == 1);
				break;
			default:
				GLMisc.SetActive(uiObj_increase, in_enable: false);
				GLMisc.SetActive(uiObj_decrease, in_enable: false);
				break;
			}
		}
	}

	private bool updateBarSwitch()
	{
		if (_switchBegingTime == 0f)
		{
			return false;
		}
		int num = ((_currentStage % _NUMBER_HP_BAR != 1) ? 1 : 0);
		int num2 = ((_currentStage % _NUMBER_HP_BAR == 1) ? 1 : 0);
		float num3 = (Time.realtimeSinceStartup - _switchBegingTime) / _TIME_BAR_SWITCH;
		if (num3 < 0.5f)
		{
			float t = (num3 - 0f) / 0.5f;
			uiArrScript_hpBar[num].transform.localPosition = new Vector3(FrontBarX, Mathf.Lerp(FrontBarY, FrontBarYMiddle, t), 0f);
			uiArrScript_hpBar[num2].transform.localPosition = new Vector3(BackBarX, Mathf.Lerp(BackBarY, BackBarYMiddle, t), 0f);
		}
		else if (num3 < 1f)
		{
			uiArrScript_hpBar[num].uiSprite_hp.color = _stageColor.get_Item(Mathf.Min(_currentStage + 1, _totalStage - 1));
			uiArrScript_hpBar[num2].uiSprite_hp.color = _stageColor.get_Item(_currentStage);
			float t2 = (num3 - 0.5f) / 0.5f;
			uiArrScript_hpBar[num].uiSprite_bg.depth = 1;
			uiArrScript_hpBar[num].uiSprite_fade.depth = 2;
			uiArrScript_hpBar[num].uiSprite_hp.depth = 3;
			uiArrScript_hpBar[num2].uiSprite_bg.depth = 4;
			uiArrScript_hpBar[num2].uiSprite_fade.depth = 5;
			uiArrScript_hpBar[num2].uiSprite_hp.depth = 6;
			uiArrScript_hpBar[num].transform.localPosition = new Vector3(Mathf.Lerp(FrontBarX, BackBarX, t2), Mathf.Lerp(FrontBarYMiddle, BackBarY, t2), 0f);
			uiArrScript_hpBar[num2].transform.localPosition = new Vector3(Mathf.Lerp(BackBarX, FrontBarX, t2), Mathf.Lerp(BackBarYMiddle, FrontBarY, t2), 0f);
			uiArrScript_hpBar[num].transform.localScale = new Vector3(Mathf.Lerp(FrontBarScale, BackBarScale, t2), Mathf.Lerp(FrontBarScale, BackBarScale, t2), 1f);
			uiArrScript_hpBar[num2].transform.localScale = new Vector3(Mathf.Lerp(BackBarScale, FrontBarScale, t2), Mathf.Lerp(BackBarScale, FrontBarScale, t2), 1f);
		}
		else
		{
			uiArrScript_hpBar[num].uiSprite_hp.color = _stageColor.get_Item(Mathf.Min(_currentStage + 1, _totalStage - 1));
			uiArrScript_hpBar[num2].uiSprite_hp.color = _stageColor.get_Item(_currentStage);
			_switchBegingTime = 0f;
			uiArrScript_hpBar[num].transform.localPosition = new Vector3(BackBarX, BackBarY, 0f);
			uiArrScript_hpBar[num2].transform.localPosition = new Vector3(FrontBarX, FrontBarY, 0f);
			uiArrScript_hpBar[num].transform.localScale = new Vector3(BackBarScale, BackBarScale, 1f);
			uiArrScript_hpBar[num2].transform.localScale = new Vector3(FrontBarScale, FrontBarScale, 1f);
		}
		return true;
	}

	private void CallBack_qpChange(DCombater hitter, int qp)
	{
		if (hitter == null || hitter.BindChar == null || _bossSerial != hitter.BindChar.RemoteSerial)
		{
			return;
		}
		if (hitter.MaxShieldPoint <= 0)
		{
			if (uiSprite_qteBar.transform.parent.gameObject.activeSelf)
			{
				uiSprite_qteBar.transform.parent.gameObject.SetActive(value: false);
			}
			return;
		}
		if (!uiSprite_qteBar.transform.parent.gameObject.activeSelf)
		{
			uiSprite_qteBar.transform.parent.gameObject.SetActive(value: true);
		}
		float fillAmount = Mathf.Clamp01((float)qp / (float)hitter.MaxShieldPoint);
		uiSprite_qteBar.fillAmount = fillAmount;
	}
}
