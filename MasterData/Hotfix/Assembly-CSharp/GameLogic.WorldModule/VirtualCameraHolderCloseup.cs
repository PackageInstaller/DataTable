using System.Collections.Generic;
using Cinemachine;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.WorldModule;

public class VirtualCameraHolderCloseup : VirtualCameraHolderMultiTarget
{
	public float checkDistance = 5f;

	public float checkHeight = 1f;

	public AnimationCurve fovCurve;

	public float[] angles = new float[6] { 45f, 90f, 135f, -45f, -90f, -135f };

	private float _defaultFov = 60f;

	protected override void Awake()
	{
		base.Awake();
		if (_mainCamera != null)
		{
			_defaultFov = _mainCamera.fieldOfView;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		CinemachineImpulseManager.Instance.Clear();
		if (!MonoSingleton<WorldCameraCradle>.Valid())
		{
			return;
		}
		CinemachineBrain cmBrain = MonoSingleton<WorldCameraCradle>.Get().CmBrain;
		if (cmBrain == null)
		{
			return;
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null)
		{
			return;
		}
		DCombater markTarget = MonoSingleton<DCombatFramePlayer>.Get().MarkTarget;
		if (markTarget == null)
		{
			return;
		}
		Vector3 position = validCombater.BindChar.ActiveModel.CachedTrans.position;
		Vector3 position2 = markTarget.BindChar.ActiveModel.CachedTrans.position;
		Vector3 vector = (position2 + position) / 2f;
		Vector3 vector2 = (position2 - position).normalized * checkDistance;
		List<Vector3> list = new List<Vector3>();
		float[] array = angles;
		foreach (float y in array)
		{
			Vector3 vector3 = Quaternion.Euler(0f, y, 0f) * vector2;
			list.Add(vector + vector3);
		}
		Vector3 cradlePos = cmBrain.transform.position;
		cradlePos.y = 0f;
		list.Sort((Vector3 a, Vector3 b) => Vector3.Distance(cradlePos, a).CompareTo(Vector3.Distance(cradlePos, b)));
		for (int num = 0; num < list.Count; num++)
		{
			Vector3 vector4 = list.get_Item(num) - vector;
			Vector3 forward = cmBrain.transform.forward;
			forward.y = 0f;
			float num2 = Vector3.SignedAngle(forward, vector4, Vector3.up);
			if (!Physics.Raycast(vector + Vector3.up * checkHeight, vector4, checkDistance, LayerMask.GetMask(CustomLayer.Barrier.ToString(), CustomLayer.BarrierScene1.ToString())))
			{
				Vector3 eulerAngles = _vcam.transform.eulerAngles;
				eulerAngles.y = num2 + cmBrain.transform.transform.eulerAngles.y - 180f;
				_vcam.transform.eulerAngles = eulerAngles;
				break;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: false);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: true);
		if (_mainCamera != null)
		{
			_mainCamera.fieldOfView = (_vcam.m_Lens.FieldOfView = _defaultFov);
		}
	}

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		SetGroupParam(1);
		SetLookAt();
		float effectLifeProgress = GetEffectLifeProgress();
		if (gameObject.activeInHierarchy && fovCurve != null && effectLifeProgress >= 0f && effectLifeProgress < 1f)
		{
			float fieldOfView = fovCurve.Evaluate(effectLifeProgress);
			_vcam.m_Lens.FieldOfView = fieldOfView;
		}
	}
}
