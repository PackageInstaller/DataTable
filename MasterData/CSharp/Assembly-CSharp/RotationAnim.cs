using UnityEngine;

[ExecuteAlways]
public class RotationAnim : MonoBehaviour
{
	public RectTransform target;

	public Quaternion rotation;

	private void OnValidate()
	{
		target.localRotation = rotation;
	}

	protected void OnDidApplyAnimationProperties()
	{
		target.localRotation = rotation;
	}
}
