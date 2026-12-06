using Cinemachine;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.WorldModule;

public class VirtualCameraHolderFixedPoint : VirtualCameraHolder
{
	public bool useMainPosition = true;

	public float distance;

	public Vector3 point;

	public bool useMainRotation = true;

	private bool _hasStart;

	protected override void Start()
	{
		base.Start();
		Reset();
		_hasStart = true;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (_hasStart)
		{
			Reset();
		}
	}

	private void Reset()
	{
		if (!MonoSingleton<WorldCameraCradle>.Valid())
		{
			return;
		}
		CinemachineBrain cmBrain = MonoSingleton<WorldCameraCradle>.Get().CmBrain;
		if (cmBrain == null)
		{
			return;
		}
		Transform transform = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target)?.BindChar?.ActiveModel?.CachedTrans;
		if (useMainRotation)
		{
			base.transform.rotation = cmBrain.transform.rotation;
		}
		else
		{
			SetLookAt();
		}
		if (!(transform == null))
		{
			if (useMainPosition)
			{
				float num = Vector3.Distance(transform.position, cmBrain.transform.position);
				num -= distance;
				base.transform.position = cmBrain.transform.TransformPoint(new Vector3(0f, 0f, num));
			}
			else
			{
				base.transform.position = transform.TransformPoint(point);
			}
		}
	}
}
