using System.Collections.Generic;
using Cinemachine;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.WorldModule;

public class VirtualCameraHolder : MonoBehaviour
{
	public enum EnumLookAt
	{
		None,
		Player,
		Target,
		Alias,
		AliasInGroup
	}

	public enum EnumAxis
	{
		X,
		Y,
		Z
	}

	public bool isAuto;

	public int offset;

	public bool noOff;

	public string holderAlias;

	public bool needFollow = true;

	public EnumLookAt lookAt;

	public string alias;

	public string bindPoint = "v_root";

	public float cameraDistance;

	protected CinemachineVirtualCamera _vcam;

	protected Camera _mainCamera;

	protected CharacterController _followCC;

	protected CharacterController _lookAtCC;

	protected float _followCombaterRadius;

	protected float _lookAtCombaterRadius;

	protected float _passTime;

	protected CommonEffect _rootEffect;

	private List<DCombater> _tempCombaters = new List<DCombater>();

	protected virtual void Awake()
	{
		_vcam = GetComponentInChildren<CinemachineVirtualCamera>();
		if (_vcam == null)
		{
			Debug.LogError("VirtualCameraHolder", name, "has no Vitual Camera");
		}
	}

	protected virtual void Start()
	{
		_mainCamera = MonoSingleton<VGMain>.Get().MainCamera;
	}

	protected virtual void OnEnable()
	{
		_passTime = 0f;
		if (isAuto && MonoSingleton<WorldCameraCradle>.Valid())
		{
			MonoSingleton<WorldCameraCradle>.Get().SwitchOn(this);
		}
	}

	protected virtual void OnDisable()
	{
		if (isAuto && MonoSingleton<WorldCameraCradle>.Valid())
		{
			MonoSingleton<WorldCameraCradle>.Get().SwitchOff(this);
		}
	}

	public virtual void Tick(float deltaTime)
	{
		_passTime += deltaTime;
		if (cameraDistance > 0f)
		{
			CinemachineFramingTransposer cinemachineComponent = _vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
			if (cinemachineComponent != null)
			{
				cinemachineComponent.m_CameraDistance = cameraDistance;
			}
		}
		if (_mainCamera != null)
		{
			_mainCamera.fieldOfView = _vcam.m_Lens.FieldOfView;
		}
	}

	protected virtual void SetFollow()
	{
		if (!needFollow || (!(_vcam.Follow == null) && _vcam.Follow.gameObject.activeInHierarchy))
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater?.BindChar?.ActiveModel != null)
		{
			_vcam.Follow = validCombater.BindChar.ActiveModel.CachedTrans;
			CharacterController component = validCombater.BindChar.ActiveModel.GetComponent<CharacterController>();
			if (component != null)
			{
				_followCC = component;
				_followCombaterRadius = component.radius;
			}
		}
	}

	protected virtual void SetLookAt()
	{
		if (!(_vcam.LookAt == null) && _vcam.LookAt.gameObject.activeInHierarchy)
		{
			return;
		}
		if (lookAt == EnumLookAt.Player)
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater != null && validCombater?.BindChar?.ActiveModel != null)
			{
				_vcam.LookAt = validCombater.BindChar.ActiveModel[bindPoint];
				CharacterController component = validCombater.BindChar.ActiveModel.GetComponent<CharacterController>();
				if (component != null)
				{
					_lookAtCC = component;
					_lookAtCombaterRadius = component.radius;
				}
			}
		}
		else if (lookAt == EnumLookAt.Target)
		{
			if (!MonoSingleton<DCombatFramePlayer>.Valid())
			{
				return;
			}
			DCombater markTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
			if (markTarget != null && markTarget?.BindChar?.ActiveModel != null)
			{
				_vcam.LookAt = markTarget.BindChar.ActiveModel[bindPoint];
				CharacterController component2 = markTarget.BindChar.ActiveModel.GetComponent<CharacterController>();
				if (component2 != null)
				{
					_lookAtCC = component2;
					_lookAtCombaterRadius = component2.radius;
				}
			}
		}
		else
		{
			if (lookAt != EnumLookAt.Alias || alias.IsNullOrEmpty())
			{
				return;
			}
			DCombater combaterByAlias = GetCombaterByAlias(alias);
			if (combaterByAlias != null && combaterByAlias?.BindChar?.ActiveModel != null)
			{
				_vcam.LookAt = combaterByAlias.BindChar.ActiveModel[bindPoint];
				CharacterController component3 = combaterByAlias.BindChar.ActiveModel.GetComponent<CharacterController>();
				if (component3 != null)
				{
					_lookAtCC = component3;
					_lookAtCombaterRadius = component3.radius;
				}
			}
		}
	}

	public virtual void On()
	{
		if (!(_vcam == null))
		{
			_vcam.Priority = 10 + offset;
		}
	}

	public virtual void Off()
	{
		if (!(_vcam == null))
		{
			_vcam.Priority = 10;
		}
	}

	protected virtual DCombater GetCombaterByAlias(string alias)
	{
		if (alias.IsNullOrEmpty())
		{
			return null;
		}
		_tempCombaters.Clear();
		Singleton<DCombatManager>.Get().GetValidCombatersByCharacterAlias(alias, ref _tempCombaters);
		if (_tempCombaters.Count > 0)
		{
			return _tempCombaters.get_Item(0);
		}
		return null;
	}

	protected virtual float GetEffectLifeProgress()
	{
		if (_rootEffect == null)
		{
			Transform parent = transform;
			do
			{
				parent = parent.parent;
				_rootEffect = parent?.GetComponent<CommonEffect>();
			}
			while (parent != null && _rootEffect == null);
		}
		if (_rootEffect != null)
		{
			return 1f - _rootEffect.TimeLeft / _rootEffect.lifeTime;
		}
		return -1f;
	}
}
