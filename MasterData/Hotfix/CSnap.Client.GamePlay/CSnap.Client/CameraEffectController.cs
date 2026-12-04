using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class CameraEffectController
{
	public CameraEffectState state;

	public bool IsDebugMode;

	private Dictionary<CameraEffectLayer, List<CameraEffectBase>> _cameraEffectDictionary;

	public CameraEffectController()
	{
		state.RotationDelta = Quaternion.identity;
		state.PositionDelta = Vector3.zero;
		state.FovDelta = 0f;
		_cameraEffectDictionary = new Dictionary<CameraEffectLayer, List<CameraEffectBase>>();
	}

	public void OnShutDown()
	{
		foreach (List<CameraEffectBase> value in _cameraEffectDictionary.Values)
		{
			value.Clear();
		}
		_cameraEffectDictionary.Clear();
	}

	public void AddCameraEffect(CameraEffectBase newCameraEffect)
	{
		if (!_cameraEffectDictionary.TryGetValue(newCameraEffect.EffectLayer, out var value))
		{
			_cameraEffectDictionary.Add(newCameraEffect.EffectLayer, new List<CameraEffectBase> { newCameraEffect });
		}
		else
		{
			CameraEffectBase obj = value.Find((CameraEffectBase x) => x.EffectName == newCameraEffect.EffectName);
			if (obj != null)
			{
				value.Remove(obj);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			value.Add(newCameraEffect);
			value.Sort();
		}
		_ = IsDebugMode;
	}

	public void RemoveCameraEffect(CameraEffectLayer effectLayer, string effectName, bool isImmediately = false)
	{
		if (!_cameraEffectDictionary.TryGetValue(effectLayer, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			CameraEffectBase obj = value.get_Item(i);
			if (obj.EffectName == effectName)
			{
				if (isImmediately)
				{
					value.Remove(obj);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
				else
				{
					obj.StartExit = true;
				}
				break;
			}
		}
	}

	public void RemoveCameraEffect(string effectName, bool isImmediately = false)
	{
		foreach (List<CameraEffectBase> value in _cameraEffectDictionary.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				CameraEffectBase obj = value.get_Item(i);
				if (obj.EffectName == effectName)
				{
					if (isImmediately)
					{
						value.Remove(obj);
						CommonObjectPool.Instance().RecycleToPool(ref obj);
					}
					else
					{
						obj.StartExit = true;
					}
					return;
				}
			}
		}
	}

	public bool GetCameraEffectExist(CameraEffectLayer layer)
	{
		if (_cameraEffectDictionary.TryGetValue(layer, out var value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public void RemoveCameraEffect(CameraEffectBase cameraEffect)
	{
		if (_cameraEffectDictionary.TryGetValue(cameraEffect.EffectLayer, out var value))
		{
			value.Remove(cameraEffect);
			CommonObjectPool.Instance().RecycleToPool(ref cameraEffect);
		}
	}

	public void RemoveAllCameraEffectOnLayer(CameraEffectLayer effectLayer)
	{
		if (_cameraEffectDictionary.TryGetValue(effectLayer, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				CameraEffectBase obj = value.get_Item(num);
				value.Remove(value.get_Item(num));
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
	}

	public void UpdateCameraEffects(float dt, Quaternion playerRotation, Transform root = null)
	{
		foreach (List<CameraEffectBase> value in _cameraEffectDictionary.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				CameraEffectBase obj = value.get_Item(i);
				obj.LifeTime += dt;
				if (i > 0 || (obj.Duration >= 0f && obj.LifeTime >= obj.Duration))
				{
					obj.StartExit = true;
				}
				if (!obj.StartExit)
				{
					continue;
				}
				if (obj is CameraShakeEffect cameraShakeEffect)
				{
					if (cameraShakeEffect.TryExit())
					{
						value.Remove(obj);
						CommonObjectPool.Instance().RecycleToPool(ref obj);
					}
					else if (i > 0)
					{
						obj.ApplyFrameState(dt, playerRotation, ref state, root);
						if (!IsDebugMode)
						{
						}
					}
				}
				else
				{
					value.Remove(obj);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
			}
			if (value.Count > 0)
			{
				value.get_Item(0).ApplyFrameState(dt, playerRotation, ref state, root);
				_ = IsDebugMode;
			}
		}
	}

	public void ClearFrameState()
	{
		state.Clear();
	}
}
