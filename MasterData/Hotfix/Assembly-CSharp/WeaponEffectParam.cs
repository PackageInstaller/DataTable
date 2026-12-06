using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal;

[ExecuteInEditMode]
public class WeaponEffectParam : MonoBehaviour
{
	public GameObject Camera;

	public int GroupId = 100;

	public Vector4 DissolveMask;

	[ColorUsage(true, true)]
	public Color Color = Color.white;

	[Range(0f, 1f)]
	public float Dissolve;

	[Range(0f, 1f)]
	public float PostBloomScale;

	private Vector4 PNCDBLHMIAJ;

	private Color ACOMLCNNAAD = Color.white;

	private float MDBHDOOFIFO;

	private float OMIMKPABNIJ;

	private ScriptableRenderer FDMMKGKDJHI;

	private Material BGJCEOECFAM;

	private void Awake()
	{
		if (Camera == null)
		{
			Debug.LogError("未绑定相机");
			return;
		}
		int renderer = Camera.GetComponent<UniversalAdditionalCameraData>().GetRenderer();
		FDMMKGKDJHI = UniversalRenderPipeline.asset.GetRenderer(renderer);
		foreach (ScriptableRendererFeature rendererFeature in FDMMKGKDJHI.rendererFeatures)
		{
			if (rendererFeature.name == "WeaponInteractiveVFX")
			{
				RenderObjects renderObjects = rendererFeature as RenderObjects;
				BGJCEOECFAM = renderObjects.settings.overrideMaterial;
			}
		}
		PNCDBLHMIAJ = DissolveMask;
		ACOMLCNNAAD = Color;
		MDBHDOOFIFO = Dissolve;
		OMIMKPABNIJ = PostBloomScale;
	}

	private void OnEnable()
	{
		if (FDMMKGKDJHI != null)
		{
			FDMMKGKDJHI.EnableRenderFeatureByGroupId(GroupId, active: true);
		}
	}

	private void OnDisable()
	{
		if (FDMMKGKDJHI != null)
		{
			FDMMKGKDJHI.EnableRenderFeatureByGroupId(GroupId, active: false);
		}
	}

	private void Update()
	{
		if (!(BGJCEOECFAM == null) && !(Camera == null))
		{
			if (!PNCDBLHMIAJ.Equals(DissolveMask))
			{
				BGJCEOECFAM.SetVector("_DissolveMask_ST", DissolveMask);
				PNCDBLHMIAJ = DissolveMask;
			}
			if (!ACOMLCNNAAD.Equals(Color))
			{
				BGJCEOECFAM.SetColor("_Color", Color);
				ACOMLCNNAAD = Color;
			}
			if (!MDBHDOOFIFO.Equals(Dissolve))
			{
				BGJCEOECFAM.SetFloat("_Dissolve", Dissolve);
				MDBHDOOFIFO = Dissolve;
			}
			if (!OMIMKPABNIJ.Equals(PostBloomScale))
			{
				BGJCEOECFAM.SetFloat("_PostBloomScale", PostBloomScale);
				OMIMKPABNIJ = PostBloomScale;
			}
		}
	}
}
