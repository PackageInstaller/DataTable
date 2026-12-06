using System.Collections.Generic;
using Cinemachine;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CinemachineShaker : MonoBehaviour
{
	public ShakeMode mode = ShakeMode.recoil;

	public bool useEffDrct = true;

	public Vector3 direction;

	public float strength = 1f;

	public float duration = 1f;

	public float delay;

	private CinemachineImpulseSource _shake;

	private CommonEffect _effect;

	private static Dictionary<string, CinemachineImpulseSource> _shakeDic = new Dictionary<string, CinemachineImpulseSource>();

	public static void ShakerInit()
	{
		_shakeDic.Clear();
	}

	private void Start()
	{
		_effect = base.gameObject.GetComponent<CommonEffect>();
		if (_effect == null)
		{
			return;
		}
		DCombater combaterByEffect = Singleton<DCombatEffectManager>.Get().GetCombaterByEffect(_effect);
		if ((combaterByEffect != null && combaterByEffect.IsSupporter && !MonoSingleton<VGMain>.Get().InDevPlay) || !MonoSingleton<WorldMgrBase>.Valid())
		{
			return;
		}
		if (_shakeDic.ContainsKey(base.gameObject.name))
		{
			_shake = _shakeDic.get_Item(base.gameObject.name);
			if (_shake == null)
			{
				return;
			}
		}
		else
		{
			string path = $"Prefab/Effect/CinemachineImpulse/CameraShake_{mode}";
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
			if (gameObject != null)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject, MonoSingleton<WorldMgrBase>.Get().transform);
				if (gameObject2 == null)
				{
					return;
				}
				gameObject2.transform.position = transform.position;
				gameObject2.transform.rotation = transform.rotation;
				_shake = gameObject2.GetComponent<CinemachineImpulseSource>();
				if (_shake == null)
				{
					return;
				}
				_shakeDic.Add(base.gameObject.name, _shake);
				if (mode == ShakeMode.shake6d)
				{
					_shake.m_ImpulseDefinition.m_TimeEnvelope.m_SustainTime = duration;
				}
				else
				{
					_shake.m_ImpulseDefinition.m_ImpulseShape = (CinemachineImpulseDefinition.ImpulseShapes)mode;
					_shake.m_ImpulseDefinition.m_ImpulseDuration = duration;
				}
			}
		}
		DoShake();
	}

	private void OnEnable()
	{
		if (!(_effect == null))
		{
			DoShake();
		}
	}

	private void DoShake()
	{
		if (!(_shake == null) && (!_effect.useDelay || _effect.DelayTime != -1f))
		{
			if (useEffDrct)
			{
				direction = transform.forward;
			}
			_shake.m_DefaultVelocity = direction * strength;
			if (delay > 0f)
			{
				Invoke("Shake", delay);
			}
			else
			{
				Shake();
			}
		}
	}

	private void Shake()
	{
		CinemachineImpulseManager.Instance.Clear();
		_shake.GenerateImpulse();
	}
}
