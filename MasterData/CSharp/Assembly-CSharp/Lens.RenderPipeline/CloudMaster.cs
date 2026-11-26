using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class CloudMaster : MonoBehaviour
{
	[Header("Gizmo")]
	public Color color = Color.green;

	public bool displayOutline = true;

	[Header("Overall")]
	public Material cloudRenderingMaterial;

	private Camera cam;

	public float speed1X = 0.5f;

	public float speed1Y = 0.2f;

	public float speed2X = -0.3f;

	public float speed2Y = 0.7f;

	public float scale1 = 12f;

	public float scale2 = 30f;

	[Range(0f, 1f)]
	public float blendRatio = 0.55f;

	[Range(0f, 50f)]
	public float densityMultiplier = 30f;

	[Range(0f, 0.6f)]
	public float densityUniformity = 0.25f;

	[Range(0.2f, 2f)]
	public float densitySoftness = 1.5f;

	[ColorUsage(false, true)]
	public Color cloudHighColor = new Color(0.75f, 0.75f, 0.75f, 1f);

	[ColorUsage(false, true)]
	public Color cloudLowColor = new Color(0.05f, 0.1f, 0.3f, 1f);

	[Range(0f, 0.4f)]
	public float fadeInDist = 0.2f;

	private void OnDrawGizmosSelected()
	{
		if (displayOutline)
		{
			Gizmos.color = color;
			Gizmos.DrawWireCube(transform.position, transform.localScale);
		}
	}

	private void OnEnable()
	{
		cam = GetComponent<Camera>();
	}

	private void Start()
	{
		cloudRenderingMaterial.SetVector("_BoxMin", transform.position - transform.localScale / 2f);
		cloudRenderingMaterial.SetVector("_BoxMax", transform.position + transform.localScale / 2f);
		cloudRenderingMaterial.SetFloat("_Speed1X", speed1X);
		cloudRenderingMaterial.SetFloat("_Speed1Y", speed1Y);
		cloudRenderingMaterial.SetFloat("_Speed2X", speed2X);
		cloudRenderingMaterial.SetFloat("_Speed2Y", speed2Y);
		cloudRenderingMaterial.SetFloat("_Scale1", scale1);
		cloudRenderingMaterial.SetFloat("_Scale2", scale2);
		cloudRenderingMaterial.SetFloat("_DensityMultiplier", densityMultiplier);
		cloudRenderingMaterial.SetFloat("_DensityUniformity", densityUniformity);
		cloudRenderingMaterial.SetFloat("_DensitySoftness", densitySoftness);
		cloudRenderingMaterial.SetColor("_CloudHighColor", cloudHighColor);
		cloudRenderingMaterial.SetColor("_CloudLowColor", cloudLowColor);
		cloudRenderingMaterial.SetFloat("_BlendRatio", blendRatio);
	}

	private void Update()
	{
		cloudRenderingMaterial.SetVector("_BoxMin", transform.position - transform.localScale / 2f);
		cloudRenderingMaterial.SetVector("_BoxMax", transform.position + transform.localScale / 2f);
	}

	private void OnValidate()
	{
		cloudRenderingMaterial.SetFloat("_Speed1X", speed1X);
		cloudRenderingMaterial.SetFloat("_Speed1Y", speed1Y);
		cloudRenderingMaterial.SetFloat("_Speed2X", speed2X);
		cloudRenderingMaterial.SetFloat("_Speed2Y", speed2Y);
		cloudRenderingMaterial.SetFloat("_Scale1", scale1);
		cloudRenderingMaterial.SetFloat("_Scale2", scale2);
		cloudRenderingMaterial.SetFloat("_DensityMultiplier", densityMultiplier);
		cloudRenderingMaterial.SetFloat("_DensityUniformity", densityUniformity);
		cloudRenderingMaterial.SetFloat("_DensitySoftness", densitySoftness);
		cloudRenderingMaterial.SetColor("_CloudHighColor", cloudHighColor);
		cloudRenderingMaterial.SetColor("_CloudLowColor", cloudLowColor);
		cloudRenderingMaterial.SetFloat("_FadeInDist", fadeInDist);
		cloudRenderingMaterial.SetFloat("_BlendRatio", blendRatio);
	}
}
