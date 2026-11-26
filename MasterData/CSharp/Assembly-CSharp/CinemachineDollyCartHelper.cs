using Cinemachine;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteAlways]
public class CinemachineDollyCartHelper : SubEffectBase
{
	[SerializeField]
	private AnimationCurve _animationCurve;

	private Transform _target;

	private CinemachinePathBase _pathBase;

	private CinemachineDollyCart _dollyCart;

	private void Awake()
	{
		_pathBase = GetComponentInChildren<CinemachinePathBase>();
		_dollyCart = GetComponentInChildren<CinemachineDollyCart>();
	}

	public override void Play()
	{
		base.Play();
		if ((bool)_dollyCart)
		{
			_dollyCart.m_Position = 0f;
		}
	}

	protected override void UnBind()
	{
		base.UnBind();
		_target = null;
	}

	public override void SetTarget(Transform target)
	{
		base.SetTarget(target);
		_target = target;
	}

	private void LateUpdate()
	{
		if ((bool)_target && (bool)_dollyCart && (bool)_pathBase && _animationCurve != null)
		{
			float pathLength = _pathBase.PathLength;
			if (!(pathLength <= 0f))
			{
				Transform transform = _dollyCart.transform;
				float time = _dollyCart.m_Position / pathLength;
				Vector3 position = Vector3.Lerp(t: _animationCurve.Evaluate(time), a: transform.position, b: _target.position);
				transform.position = position;
			}
		}
	}
}
