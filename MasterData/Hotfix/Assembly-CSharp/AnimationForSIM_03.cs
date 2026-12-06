using UnityEngine;

public class AnimationForSIM_03 : MonoBehaviour
{
	public float revertMoveTime = 10f;

	public Vector3 moveSpeed;

	public Vector3 rotateSpeed;

	private float MEKBCNDEDFP;

	private void Update()
	{
		MEKBCNDEDFP += Time.deltaTime;
		if (MEKBCNDEDFP >= revertMoveTime)
		{
			MEKBCNDEDFP = 0f;
			moveSpeed = -moveSpeed;
		}
		transform.localPosition += moveSpeed * Time.deltaTime;
		transform.Rotate(rotateSpeed * Time.deltaTime);
	}
}
