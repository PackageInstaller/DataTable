using UnityEngine;

[ExecuteAlways]
[DefaultExecutionOrder(10)]
public class RadialBlurCenter : MonoBehaviour
{
	public Renderer renderer;

	public bool isGlobalRadial;

	private MaterialPropertyBlock propBlock;

	private Camera camera;

	private void OnEnable()
	{
		propBlock = new MaterialPropertyBlock();
		GetCamera();
	}

	private void Update()
	{
		UpdateFunction();
	}

	private void UpdateFunction()
	{
		if ((bool)renderer)
		{
			GetCamera();
			if ((bool)camera)
			{
				Shader.SetGlobalVector("_CenterPost", camera.WorldToViewportPoint(transform.position));
			}
			renderer.AZGetPropertyBlock("RadialBlurCenter", propBlock);
			propBlock.SetVector("_Center", transform.position);
			renderer.AZSetPropertyBlock("RadialBlurCenter", propBlock);
		}
		if (isGlobalRadial)
		{
			GetCamera();
			if ((bool)camera)
			{
				Shader.SetGlobalVector("_RadialBlurCenter", camera.WorldToViewportPoint(transform.position));
				Shader.SetGlobalVector("_CenterPost", camera.WorldToViewportPoint(transform.position));
			}
		}
	}

	private void GetCamera()
	{
		camera = Camera.main;
	}
}
