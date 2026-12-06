using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIAttackTipManager : IDisposable
{
	private static readonly string _TARGET_BINDPOINT_PREFIX = "v_target_0";

	private static readonly int _TARGET_BINDPOINT_COUNT = 5;

	private static readonly float _TIP_DURATION_SHOW = 3f;

	private Transform uiTrans_2D;

	private UIComponent_attackTip _tip;

	private Camera _mainCamera;

	private DCombater _target;

	private Transform _hitBody;

	private Transform _hitPoint;

	private float _startTime;

	private bool _inited;

	private VecInt2 _screenSize;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FindTarget>(CallBack_GenAttackTip);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchAttackTip>(CallBack_SwitchAttackTip);
		_target = null;
		_hitBody = null;
		_hitPoint = null;
		if (MonoSingleton<UIMgr>.Valid())
		{
			_inited = true;
			uiTrans_2D = MonoSingleton<UIMgr>.Get().uiWidget_2dUIBackMost.transform;
			if (_tip == null && uiTrans_2D != null)
			{
				_tip = GLMisc.GetUIComponent<UIComponent_attackTip>(Name_UIComponent.UIComponent_attackTip, uiTrans_2D);
			}
			if (_tip != null)
			{
				_tip.Reset();
			}
			_screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FindTarget>(CallBack_GenAttackTip);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(CallBack_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchAttackTip>(CallBack_SwitchAttackTip);
		_inited = false;
		_mainCamera = null;
		_target = null;
		_hitBody = null;
		_hitPoint = null;
		if (_tip != null)
		{
			GLMisc.ReleaseUIComponent(_tip);
		}
		uiTrans_2D = null;
	}

	public void Update()
	{
		if (_inited)
		{
			UpdateTip();
		}
	}

	private void CallBack_GenAttackTip(DCombater from, DCombater target, Collider hitBody)
	{
		if (_tip == null || !MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused || from == null || !from.InManual)
		{
			return;
		}
		if (target == null || hitBody == null || !hitBody.enabled)
		{
			if (_target != null)
			{
				ClearTip();
			}
			return;
		}
		if (target.BindChar == null || target.BindChar.ActiveModel == null)
		{
			ClearTip();
			return;
		}
		_target = target;
		if (hitBody.transform != _hitBody)
		{
			_hitBody = hitBody.transform;
			_hitPoint = _hitBody;
			if (_target.BindChar?.ActiveModel != null && _hitBody != null)
			{
				for (int i = 1; i <= _TARGET_BINDPOINT_COUNT; i++)
				{
					Transform transform = target.BindChar.ActiveModel[_TARGET_BINDPOINT_PREFIX + i];
					if (!(transform == null) && !(target.BindChar.ActiveModel.appearance == transform) && Misc.IsAncestorOf(_hitBody, transform))
					{
						_hitPoint = transform;
						break;
					}
				}
			}
			_tip.PlayAnim(play: true);
		}
		else if (!_tip.IsVisible())
		{
			_tip.PlayAnim(play: true);
		}
		_startTime = Time.realtimeSinceStartup;
	}

	private void CallBack_WorldLoadEnd(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (_tip != null)
		{
			_tip.PlayAnim(play: false);
			_tip.Hide();
		}
	}

	private void CallBack_SwitchAttackTip(bool isForce)
	{
		if (_tip != null)
		{
			_tip.SwitchTip(isForce);
		}
	}

	private void UpdateTip()
	{
		if (_tip == null)
		{
			return;
		}
		if (_hitBody == null)
		{
			if (_tip.IsVisible())
			{
				ClearTip();
			}
		}
		else if (_target == null)
		{
			if (_tip.IsVisible())
			{
				ClearTip();
			}
		}
		else if (Time.realtimeSinceStartup - _startTime > _TIP_DURATION_SHOW || _target.InvalidOrFail || !_target.Started || !MonoSingleton<DCombatFramePlayer>.Valid())
		{
			ClearTip();
		}
		else if (!MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			Vector3 xyz = Vector3.zero;
			if (_mainCamera != null)
			{
				xyz = _mainCamera.WorldToViewportPoint(_hitPoint.position);
			}
			_tip.UpdatePosition(xyz, _screenSize);
		}
	}

	private void ClearTip()
	{
		_target = null;
		_hitBody = null;
		_hitPoint = null;
		if (_tip != null && _tip.IsVisible())
		{
			_tip.PlayAnim(play: false);
			_tip.Hide();
		}
	}
}
