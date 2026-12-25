using UnityEngine;

public class TestSceneOverlayColor : MonoBehaviour
{
	public Color mColor = Color.white;

	public bool mbStartUpdate;

	private static readonly string msShaderProperty = "_SceneColor";

	private void Start()
	{
	}

	private void Update()
	{
		if (mbStartUpdate)
		{
			SetColorGlobalReverse();
		}
	}

	private void SetColorGlobalReverse()
	{
		Shader.SetGlobalColor(msShaderProperty, Color.white - 1f * mColor);
	}
}
