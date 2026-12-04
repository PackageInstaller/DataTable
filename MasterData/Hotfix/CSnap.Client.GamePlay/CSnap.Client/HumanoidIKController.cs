using Animancer;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidIKController : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private float _RaycastOriginY = 0.5f;

	[SerializeField]
	private float _RaycastEndY = -0.2f;

	[Tooltip("IK LayerMask")]
	public LayerMask layerMaskIK;

	private Transform _LeftFoot;

	private Transform _RightFoot;

	private bool bIsOpenFootIk;

	private void Awake()
	{
		_Animancer = gameObject.GetComponent<AnimancerComponent>();
	}

	private void OnAnimatorIK(int layerIndex)
	{
		_ = bIsOpenFootIk;
	}

	private void UpdateFootIK(Transform footTransform, AvatarIKGoal goal, float weight, float footBottomHeight)
	{
		Animator animator = _Animancer.Animator;
		animator.SetIKPositionWeight(goal, weight);
		animator.SetIKRotationWeight(goal, weight);
		if (weight != 0f)
		{
			Quaternion iKRotation = animator.GetIKRotation(goal);
			Vector3 vector = iKRotation * Vector3.up;
			Vector3 position = footTransform.position;
			position += vector * _RaycastOriginY;
			float num = _RaycastOriginY - _RaycastEndY;
			if (Physics.Raycast(position, -vector, out var hitInfo, num, layerMaskIK.value))
			{
				position = hitInfo.point;
				position += vector * footBottomHeight;
				animator.SetIKPosition(goal, position);
				Vector3 axis = Vector3.Cross(vector, hitInfo.normal);
				iKRotation = Quaternion.AngleAxis(Vector3.Angle(vector, hitInfo.normal), axis) * iKRotation;
				animator.SetIKRotation(goal, iKRotation);
			}
			else
			{
				position += vector * (footBottomHeight - num);
				animator.SetIKPosition(goal, position);
			}
		}
	}

	public void SetFootIkOpenState(bool newState)
	{
		bIsOpenFootIk = newState;
	}
}
