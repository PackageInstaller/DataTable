using UnityEngine;

public class DualColorGrading : MonoBehaviour
{
	public Material leftColorGradingMaterial;

	public Material rightColorGradingMaterial;

	private RenderTexture tempRenderTexture;

	public Mesh m_mesh;

	private Camera m_cameraObject;

	public int m_downsample = 1;

	private void Start()
	{
		m_cameraObject = GetComponent<Camera>();
		tempRenderTexture = new RenderTexture(Screen.width, Screen.height, 24);
		tempRenderTexture.filterMode = FilterMode.Bilinear;
		tempRenderTexture.antiAliasing = 1;
		tempRenderTexture.name = "GradingRenderTexture_" + GetInstanceID();
		tempRenderTexture.hideFlags = HideFlags.HideAndDontSave;
		tempRenderTexture.autoGenerateMips = false;
		tempRenderTexture.wrapMode = TextureWrapMode.Clamp;
		m_mesh = CreateQuad();
	}

	private Mesh CreateQuad()
	{
		Mesh mesh = new Mesh();
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, 5f),
			new Vector3(1f, -1f, 5f),
			new Vector3(-1f, 1f, 5f),
			new Vector3(1f, 1f, 5f)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[6] { 0, 2, 1, 1, 2, 3 };
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		return mesh;
	}

	private void OnRenderImage(RenderTexture _1, RenderTexture _1)
	{
		Graphics.SetRenderTarget(tempRenderTexture);
		Graphics.Blit(_1, tempRenderTexture);
		Graphics.SetRenderTarget(_1);
		leftColorGradingMaterial.SetTexture("_MainTex", tempRenderTexture);
		Graphics.DrawTexture(new Rect(0f, 0f, Screen.width / 2, Screen.height), tempRenderTexture, leftColorGradingMaterial);
		rightColorGradingMaterial.SetTexture("_MainTex", tempRenderTexture);
		Graphics.DrawTexture(new Rect(Screen.width / 2, 0f, Screen.width / 2, Screen.height), tempRenderTexture, rightColorGradingMaterial);
		Graphics.Blit(tempRenderTexture, _1);
	}
}
