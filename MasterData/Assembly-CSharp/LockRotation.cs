using UnityEngine;

public class LockRotation : MonoBehaviour
{
	private Transform mTrm;

	public Quaternion rotation = Quaternion.identity;

	private void Start()
	{
		mTrm = transform;
	}

	private void LateUpdate()
	{
		mTrm.localRotation = rotation;
	}
}
