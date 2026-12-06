using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule.Operation;

public class AuxOperationManager : IDisposable
{
	private static readonly string _TARGET_BINDPOINT_PREFIX = "v_target_0";

	private static readonly int _TARGET_BINDPOINT_COUNT = 5;

	public static readonly string OPERATION_HINT_MAT_PATH = "UI/mat/";

	private static readonly string AXU_HINT = "AuxHint";

	private OpHintGroup _group;

	private DCombater _target;

	private Transform _hitBody;

	private Transform _hitPoint;

	private Dictionary<DCombater, AuxHintBase> _dictAuxHint;

	public bool InOpration { get; private set; }

	public DCombater Target => _target;

	public Transform HitBody => _hitBody;

	public Transform HitPoint => _hitPoint;

	private AuxOperationManager()
	{
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackBegin>(CallBack_GenOperationHint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ChargeShow>(CallBack_SwitchOperationHint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackEnd>(CallBack_ClearOperationHint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FindTarget>(CallBack_MarkTarget);
		ClearAllHint();
		_dictAuxHint = null;
	}

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackBegin>(CallBack_GenOperationHint);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ChargeShow>(CallBack_SwitchOperationHint);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackEnd>(CallBack_ClearOperationHint);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FindTarget>(CallBack_MarkTarget);
		if (_dictAuxHint != null)
		{
			ClearAllHint();
		}
		else
		{
			_dictAuxHint = new Dictionary<DCombater, AuxHintBase>();
		}
	}

	private void CallBack_GenOperationHint(DCombater combater, SkillAction sa, bool withTarget, ActionData actionData)
	{
		if (combater == null || !combater.InManual || sa == null || sa == null || sa.Owner.Data.type != 10)
		{
			return;
		}
		InOpration = true;
		OpHintGroup opHintGroup = new OpHintGroup(sa.Data.ID, sa.Data.opHint);
		if (_dictAuxHint != null)
		{
			if (_dictAuxHint.ContainsKey(combater))
			{
				UnityEngine.Object.Destroy(_dictAuxHint.get_Item(combater).gameObject);
				_dictAuxHint.set_Item(combater, CreateOperationHint(combater, opHintGroup));
			}
			else
			{
				_dictAuxHint.Add(combater, CreateOperationHint(combater, opHintGroup));
			}
		}
	}

	private void CallBack_SwitchOperationHint(DCombater combater, int period, float duration, bool isLast)
	{
		if (combater != null && _dictAuxHint != null && _dictAuxHint.ContainsKey(combater))
		{
			AuxHintBase auxHintBase = _dictAuxHint.get_Item(combater);
			if (!(auxHintBase == null) && period >= 1)
			{
				auxHintBase.DrawHint(period - 1);
			}
		}
	}

	private void CallBack_MarkTarget(DCombater from, DCombater target, Collider hitBody)
	{
		if (!MonoSingleton<DCombatFramePlayer>.Valid() || MonoSingleton<DCombatFramePlayer>.Get().Paused || from == null || !from.InManual)
		{
			return;
		}
		if (target == null || hitBody == null)
		{
			if (_target != null)
			{
				_target = null;
				_hitBody = null;
				_hitPoint = null;
			}
			return;
		}
		if (target.BindChar == null || target.BindChar.ActiveModel == null)
		{
			_target = null;
			_hitBody = null;
			_hitPoint = null;
			return;
		}
		_target = target;
		if (!(hitBody.transform != _hitBody))
		{
			return;
		}
		_hitBody = hitBody.transform;
		_hitPoint = _hitBody;
		if (!(_target.BindChar?.ActiveModel != null) || !(_hitBody != null))
		{
			return;
		}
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

	private void CallBack_ClearOperationHint(DCombater combater, SkillAction sa)
	{
		if (sa == null)
		{
			Debug.LogError("null skill action");
		}
		else
		{
			if ((combater == null && !combater.InManual) || (sa.Owner == null && sa.Owner.Data.type != 10))
			{
				return;
			}
			if (_dictAuxHint != null && _dictAuxHint.ContainsKey(combater))
			{
				if (_dictAuxHint.get_Item(combater) != null)
				{
					UnityEngine.Object.Destroy(_dictAuxHint.get_Item(combater).gameObject);
				}
				_dictAuxHint.Remove(combater);
			}
			InOpration = false;
			_target = null;
			_hitBody = null;
			_hitPoint = null;
		}
	}

	private AuxHintBase CreateOperationHint(DCombater dc, OpHintGroup group)
	{
		if (dc == null || group == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject(AXU_HINT);
		gameObject.SafeAddComponent<ArrowEffectAuxHint>();
		Misc.SetParent(parent: dc.BindChar.transform, self: gameObject.transform);
		gameObject.transform.position = dc.BindChar.ActiveModel.gameObject.transform.position;
		AuxHintBase component = gameObject.GetComponent<AuxHintBase>();
		if (component != null)
		{
			component.InitData(dc, group);
		}
		return component;
	}

	private void ClearAllHint()
	{
		if (_dictAuxHint == null)
		{
			return;
		}
		foreach (AuxHintBase value in _dictAuxHint.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value.gameObject);
			}
		}
		_dictAuxHint.Clear();
	}
}
