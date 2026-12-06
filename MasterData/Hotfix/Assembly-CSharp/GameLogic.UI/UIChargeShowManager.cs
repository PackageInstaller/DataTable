using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIChargeShowManager : IDisposable
{
	public static readonly int CHARGE_PERIOD_MAX = 3;

	private Transform uiTrans_3D;

	private UIComponent_chargeShow _charge;

	private Camera _mainCamera;

	private Transform _bindPoint;

	private float _lastTime;

	private float _duration;

	private float _current;

	private int _period;

	private int _sa;

	private DCombater _dc;

	private bool _inFight;

	private bool _inited;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ChargeShow>(CallBack_SwitchChargeShow);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackBegin>(CallBack_ShowCharge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackEnd>(CallBack_HideCharge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongRelease>(CallBack_HideCharge);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDStart>(CallBack_HideCharge);
		_bindPoint = null;
		_sa = 0;
		_dc = null;
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			uiTrans_3D = MonoSingleton<UIMgr>.Get().uiObj_3dUI.transform;
			if (_charge == null && uiTrans_3D != null)
			{
				_charge = GLMisc.GetUIComponent<UIComponent_chargeShow>(Name_UIComponent.UIComponent_chargeShow, uiTrans_3D);
				_charge.Reset();
			}
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ChargeShow>(CallBack_SwitchChargeShow);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackBegin>(CallBack_ShowCharge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackEnd>(CallBack_HideCharge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongRelease>(CallBack_HideCharge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDStart>(CallBack_HideCharge);
		_inited = false;
		_mainCamera = null;
		_bindPoint = null;
		_sa = 0;
		_dc = null;
		if (_charge != null)
		{
			GLMisc.ReleaseUIComponent(_charge);
		}
		uiTrans_3D = null;
	}

	public void Update()
	{
		if (_inFight && _inited && _dc != null && _dc.Alive && !(_charge == null) && _charge.Visible && MonoSingleton<DCombatFramePlayer>.Valid() && !MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			UpdateProgress();
			UpdatePosition();
		}
	}

	private void CallBack_SwitchChargeShow(DCombater combater, int period, float duration, bool isLast)
	{
		if (!MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			_inFight = false;
			return;
		}
		_inFight = true;
		if (_dc != null && combater != null && _dc.BindChar.RemoteSerial == combater.BindChar.RemoteSerial)
		{
			if (_dc.Stamina >= _dc.StaminaMax)
			{
				_period = Mathf.FloorToInt(_dc.Stamina);
			}
			_charge.SetPeriod(_period, period, isLast);
			_period = period;
			if (!isLast)
			{
				_current = 0f;
				_duration = duration;
			}
			else
			{
				_current = duration;
				_duration = duration;
			}
		}
	}

	private void CallBack_ShowCharge(DCombater combater, SkillAction action, bool withTarget, ActionData ad)
	{
		if (!MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			_inFight = false;
			return;
		}
		_inFight = true;
		if (combater != null && combater.Alive && combater.InManual && action != null && action.Owner.Data.type == 10 && !string.IsNullOrEmpty(action.Data.opHint[0]) && _sa == 0)
		{
			_dc = combater;
			_sa = action.Owner.Data.ID;
			_bindPoint = _dc.BindChar.ActiveModel["v_hud"];
			_charge.Show();
		}
	}

	private void CallBack_HideCharge(DCombater combater, SkillAction action)
	{
		if (_dc != null && _dc == combater && _sa != 0)
		{
			_charge.Hide();
			_dc = null;
			_sa = 0;
			_duration = 0f;
			_period = 0;
			_current = 0f;
			_lastTime = 0f;
		}
	}

	private void CallBack_HideCharge(int index)
	{
		_charge.Hide();
		_dc = null;
		_sa = 0;
		_duration = 0f;
		_period = 0;
		_current = 0f;
		_lastTime = 0f;
	}

	private void CallBack_HideCharge()
	{
		_charge.Hide();
		_dc = null;
		_sa = 0;
		_duration = 0f;
		_period = 0;
		_current = 0f;
		_lastTime = 0f;
	}

	private void CallBack_WorldLoadEnd(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		_charge.Hide();
	}

	private void UpdateProgress()
	{
		float frameTime = GLMisc.GetFrameTime();
		if (_lastTime == 0f)
		{
			_lastTime = frameTime;
		}
		else
		{
			_current += frameTime - _lastTime;
			_charge.SetProgress(_current, _duration);
		}
		_lastTime = frameTime;
	}

	private void UpdatePosition()
	{
		if (_bindPoint == null)
		{
			_charge.Hide();
		}
		else
		{
			_charge.UpdatePosition(_bindPoint.position);
		}
	}
}
