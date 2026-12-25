using UnityEngine;

public class LockScale : MonoBehaviour
{
	[Header("缩放")]
	public Vector3 mScale;

	private Transform mTrm;

	private void Start()
	{
		mTrm = transform;
	}

	private void LateUpdate()
	{
		Transform parent = mTrm.parent;
		mTrm.parent = null;
		mTrm.localScale = mScale;
		mTrm.parent = parent;
	}
}
