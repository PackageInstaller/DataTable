using UnityEngine;

[ExecuteInEditMode]
public class OutlineLightController : MonoBehaviour
{
	public Material targetMat;

	[Range(0f, 1f)]
	public float maskSize = 0.5f;

	[Range(0f, 1f)]
	public float smoothness = 0.5f;

	public readonly int _ControllerPosWS = Shader.PropertyToID("_ControllerPosWS");

	public readonly int _MaskSize = Shader.PropertyToID("_MaskSize");

	public readonly int _MaskSmoothness = Shader.PropertyToID("_MaskSmoothness");

	private void Update()
	{
		targetMat?.SetVector(_ControllerPosWS, transform.position);
		targetMat?.SetFloat(_MaskSize, maskSize);
		targetMat?.SetFloat(_MaskSmoothness, smoothness);
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(transform.position, Mathf.Max(maskSize, 0.1f));
	}
}
