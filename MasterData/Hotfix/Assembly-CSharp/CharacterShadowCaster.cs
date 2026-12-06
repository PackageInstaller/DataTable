using UnityEngine;

[ExecuteInEditMode]
public class CharacterShadowCaster : MonoBehaviour
{
	public Transform lookAt;

	public float distance = 2f;

	public int resolution = 1024;

	private int GMIPJPOPGNI = 16;

	public RenderTexture shadowRT;

	private Camera NBKOHMKKJII;

	public Color projectShadowColor = new Color(0f, 0f, 0f, 1f);

	[Tooltip("Fall off from x to y")]
	public Vector2 projectFalloffRange = new Vector2(0f, 1.5f);

	[Range(0f, 1f)]
	[Tooltip("The end attenuation factor of the end point of falloff")]
	public float projectEndAttenuation;

	private const string NKDKBMIPOLJ = "_CharShadowMap";

	private const string BNILJADHMNA = "_CharShadowOffset0";

	private const string HJLFEFLKOPM = "_CharShadowOffset1";

	private const string GGJGBIIFMGB = "_CharShadowOffset2";

	private const string LJKPFDMAPLH = "_CharShadowOffset3";

	private const string EKGHDIMEMKN = "_CharShadowmapSize";

	private const string MGKGNCCHCGH = "_CharShadowParams";

	private const string EAIMEDDBFCI = "_CharShadowBias";

	private const string GNCJBBJLFJK = "_CharLightDirection";

	private const string FCHMCJPBCEH = "_WorldToCharShadow";

	private const string KFLODMOAKFP = "_CharProjectShadowColor";

	private const string OHEADJLIOLM = "_CharProjectShadowParams";

	private const string NJMFEFAAPKC = "_CharProjectShadowCenter";

	private void Start()
	{
		Shader.SetGlobalVector("_CharShadowParams", new Vector4(0f, 0f, 0f, 0f));
	}

	private static Matrix4x4 LBGEGBKJMMJ(Matrix4x4 BNLCOLAPEED, Matrix4x4 MPAEEPBKAFK)
	{
		if (SystemInfo.usesReversedZBuffer)
		{
			BNLCOLAPEED.m20 = 0f - BNLCOLAPEED.m20;
			BNLCOLAPEED.m21 = 0f - BNLCOLAPEED.m21;
			BNLCOLAPEED.m22 = 0f - BNLCOLAPEED.m22;
			BNLCOLAPEED.m23 = 0f - BNLCOLAPEED.m23;
		}
		Matrix4x4 matrix4x = BNLCOLAPEED * MPAEEPBKAFK;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = 0.5f;
		identity.m11 = 0.5f;
		identity.m22 = 0.5f;
		identity.m03 = 0.5f;
		identity.m23 = 0.5f;
		identity.m13 = 0.5f;
		return identity * matrix4x;
	}

	public void COPDHIACDBJ(Light AKGFJPOGHIF, Vector3 EBOLHBOJDFA)
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		if (!lookAt || AKGFJPOGHIF.shadows == LightShadows.None)
		{
			Shader.SetGlobalVector("_CharShadowParams", new Vector4(0f, 0f, 0f, 0f));
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		LPGHBBNLIFA();
		transform.position = lookAt.position + EBOLHBOJDFA * distance;
		transform.forward = (-EBOLHBOJDFA).normalized;
		Matrix4x4 value = LBGEGBKJMMJ(NBKOHMKKJII.projectionMatrix, NBKOHMKKJII.worldToCameraMatrix);
		float num = 2f / NBKOHMKKJII.projectionMatrix.m00 / (float)resolution;
		float num2 = (0f - AKGFJPOGHIF.shadowBias) * num;
		float num3 = (0f - AKGFJPOGHIF.shadowNormalBias) * num;
		if (AKGFJPOGHIF.shadows == LightShadows.Soft)
		{
			num2 *= 2.5f;
			num3 *= 2.5f;
		}
		Shader.SetGlobalVector("_CharShadowParams", new Vector4(AKGFJPOGHIF.shadowStrength, (AKGFJPOGHIF.shadows == LightShadows.Soft) ? 1f : 0f, 0f, 0f));
		Shader.SetGlobalVector("_CharShadowBias", new Vector4(num2, num3, 0f, 0f));
		Shader.SetGlobalVector("_CharLightDirection", new Vector4(EBOLHBOJDFA.x, EBOLHBOJDFA.y, EBOLHBOJDFA.z, 0f));
		Shader.SetGlobalMatrix("_WorldToCharShadow", value);
		Shader.SetGlobalTexture("_CharShadowMap", shadowRT);
		float num4 = 1f / (float)resolution;
		float num5 = 0.5f * num4;
		Shader.SetGlobalVector("_CharShadowOffset0", new Vector4(0f - num5, 0f - num5, 0f, 0f));
		Shader.SetGlobalVector("_CharShadowOffset1", new Vector4(num5, 0f - num5, 0f, 0f));
		Shader.SetGlobalVector("_CharShadowOffset2", new Vector4(0f - num5, num5, 0f, 0f));
		Shader.SetGlobalVector("_CharShadowOffset3", new Vector4(num5, num5, 0f, 0f));
		Shader.SetGlobalVector("_CharShadowmapSize", new Vector4(num4, num4, resolution, resolution));
		Shader.SetGlobalColor("_CharProjectShadowColor", projectShadowColor);
		Shader.SetGlobalVector("_CharProjectShadowParams", new Vector4(projectFalloffRange.x, projectFalloffRange.y, projectEndAttenuation, 0f));
		Vector3 position = lookAt.transform.position;
		Shader.SetGlobalVector("_CharProjectShadowCenter", new Vector4(position.x, position.y, position.z, 1f));
	}

	private void LPGHBBNLIFA()
	{
		if (!NBKOHMKKJII)
		{
			NBKOHMKKJII = GetComponent<Camera>();
		}
		if ((bool)shadowRT && shadowRT.width != resolution)
		{
			Object.Destroy(shadowRT);
			shadowRT = null;
		}
		if (!shadowRT)
		{
			shadowRT = new RenderTexture(resolution, resolution, GMIPJPOPGNI, RenderTextureFormat.Shadowmap, RenderTextureReadWrite.Linear);
			shadowRT.name = "CharShadowMap";
			shadowRT.filterMode = FilterMode.Bilinear;
			NBKOHMKKJII.targetTexture = shadowRT;
			NBKOHMKKJII.aspect = 1f;
			NBKOHMKKJII.useOcclusionCulling = false;
		}
	}
}
