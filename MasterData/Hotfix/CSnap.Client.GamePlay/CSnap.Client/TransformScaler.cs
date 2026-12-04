using UnityEngine;

namespace CSnap.Client;

public class TransformScaler : MonoBehaviour
{
	public float MinDistance = 1f;

	public float MaxDistance = 10f;

	public float MinScale = 1f;

	public float MaxScale = 2f;

	public void ResetScale()
	{
		transform.localScale = Vector3.one;
	}
}
