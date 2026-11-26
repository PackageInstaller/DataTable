using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[ExecuteAlways]
public class RootMotionControllerEditor : MonoBehaviour
{
	public Animator animator;

	public bool applyRootMotion;

	public float offsetValue = 1f;

	public Vector3 deltaPosition;

	public Quaternion deltaRotation;

	public virtual void OnAnimatorMove()
	{
		if (animator != null)
		{
			deltaPosition = animator.deltaPosition * offsetValue;
			deltaRotation = animator.deltaRotation;
			if (applyRootMotion)
			{
				transform.localPosition += deltaPosition;
				transform.localRotation *= deltaRotation;
			}
		}
	}

	private void Update()
	{
		_ = Application.isPlaying;
	}
}
