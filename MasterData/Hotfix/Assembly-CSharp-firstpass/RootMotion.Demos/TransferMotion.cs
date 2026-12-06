using UnityEngine;

namespace RootMotion.Demos;

public class TransferMotion : MonoBehaviour
{
	[Tooltip("The Transform to transfer motion to.")]
	public Transform to;

	[Range(0f, 1f)]
	[Tooltip("The amount of motion to transfer.")]
	public float transferMotion = 0.9f;

	private Vector3 HOIOOMJHBJL;

	private void OnEnable()
	{
		HOIOOMJHBJL = transform.position;
	}

	private void Update()
	{
		Vector3 vector = transform.position - HOIOOMJHBJL;
		to.position += vector * transferMotion;
		HOIOOMJHBJL = transform.position;
	}
}
