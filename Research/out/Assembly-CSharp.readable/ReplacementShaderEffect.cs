using UnityEngine;

[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
[RequireComponent(typeof(Camera))]
public class ReplacementShaderEffect : MonoBehaviour
{
	private const string ReplacementShaderName = "Checkerboard";

	private Camera thisCamera_;

	private static Shader replacementShader_;

	protected Camera ThisCamera
	{
		get
		{
			Camera camera = thisCamera_ ?? GetComponent<Camera>();
			Camera result = camera;
			thisCamera_ = camera;
			return result;
		}
	}

	protected static Shader ReplacementShader
	{
		get
		{
			Shader result = replacementShader_ ?? Shader.Find("Checkerboard");
			replacementShader_ = result;
			return result;
		}
	}
}
