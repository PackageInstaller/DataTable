using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class TransformHold : MonoBehaviour
{
	public bool holdPosition;

	public bool holdRotation;

	private Vector3 awakePos;

	private Quaternion awakeRot;

	internal bool IsRuntimeEffectHold { get; set; }

	private void Awake()
	{
		RefreshHold();
	}

	public void RefreshHold()
	{
		awakePos = transform.position;
		awakeRot = transform.rotation;
	}

	private void Update()
	{
		if (holdPosition)
		{
			transform.position = awakePos;
		}
		if (holdRotation)
		{
			transform.rotation = awakeRot;
		}
	}
}
