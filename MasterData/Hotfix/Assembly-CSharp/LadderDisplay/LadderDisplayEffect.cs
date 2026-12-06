using UnityEngine;

namespace LadderDisplay;

public class LadderDisplayEffect : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer[] _meshRenderers;

	[SerializeField]
	private Material _mat;

	private Material IMGKLILDDIE;

	[Range(0f, 1f)]
	public float transparentBaseColorAlpha = 0.2f;

	[ColorUsage(false, true)]
	public Color transparentEmission;

	private Color LJPPJJEFCBI;

	public float fadeInTime = 0.2f;

	private float DJNIHCBLPGJ;

	private float INIGOOKCKMG;

	private bool MNJHEGFGKIC;

	private bool DLNNIILCNIB;

	private void Update()
	{
		if (DLNNIILCNIB)
		{
			if (DJNIHCBLPGJ > 0f)
			{
				DJNIHCBLPGJ -= Time.fixedDeltaTime;
				INIGOOKCKMG = (fadeInTime - DJNIHCBLPGJ) * (1f / fadeInTime);
				LJPPJJEFCBI.a = Mathf.Lerp(LJPPJJEFCBI.a, 1f, INIGOOKCKMG);
				IMGKLILDDIE.SetColor("_BaseColor", LJPPJJEFCBI);
				IMGKLILDDIE.SetColor("_EmissionColor", Color.Lerp(transparentEmission, Color.black, INIGOOKCKMG));
			}
			else if (MNJHEGFGKIC)
			{
				DHKFEJHDDBN();
			}
		}
	}

	public static void OAAJHLCLJDA(Material GBHHJDCNCLH, POHIKMGEAFP ONPKJKDBPOO, int MKEMAJFGGCH = 0)
	{
		switch (ONPKJKDBPOO)
		{
		case POHIKMGEAFP.Opaque:
			GBHHJDCNCLH.SetOverrideTag("RenderType", "");
			GBHHJDCNCLH.SetInt("_SrcBlend", 1);
			GBHHJDCNCLH.SetInt("_DstBlend", 0);
			GBHHJDCNCLH.SetInt("_ColorMask1", 15);
			GBHHJDCNCLH.SetInt("_ZWrite", 1);
			GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 2000 + MKEMAJFGGCH;
			GBHHJDCNCLH.SetShaderPassEnabled("ShadowCaster", enabled: true);
			break;
		case POHIKMGEAFP.Cutout:
			GBHHJDCNCLH.SetOverrideTag("RenderType", "TransparentCutout");
			GBHHJDCNCLH.SetInt("_SrcBlend", 1);
			GBHHJDCNCLH.SetInt("_DstBlend", 0);
			GBHHJDCNCLH.SetInt("_ColorMask1", 15);
			GBHHJDCNCLH.SetInt("_ZWrite", 1);
			GBHHJDCNCLH.EnableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 2450 + MKEMAJFGGCH;
			GBHHJDCNCLH.SetShaderPassEnabled("ShadowCaster", enabled: true);
			break;
		case POHIKMGEAFP.Transparent:
			GBHHJDCNCLH.SetOverrideTag("RenderType", "Transparent");
			GBHHJDCNCLH.SetInt("_SrcBlend", 5);
			GBHHJDCNCLH.SetInt("_DstBlend", 10);
			GBHHJDCNCLH.SetInt("_ColorMask1", 7);
			GBHHJDCNCLH.SetInt("_ZWrite", 0);
			GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.EnableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 2750 + MKEMAJFGGCH;
			GBHHJDCNCLH.SetShaderPassEnabled("ShadowCaster", enabled: false);
			break;
		}
	}

	public void DHKFEJHDDBN()
	{
		LPGHBBNLIFA();
		int mKEMAJFGGCH = IMGKLILDDIE.GetInt("_QueueOffset");
		IMGKLILDDIE.SetColor("_EmissionColor", Color.black);
		OAAJHLCLJDA(IMGKLILDDIE, POHIKMGEAFP.Opaque, mKEMAJFGGCH);
		MNJHEGFGKIC = false;
	}

	public void CJOOMOKGCNP()
	{
		LPGHBBNLIFA();
		LJPPJJEFCBI = IMGKLILDDIE.GetColor("_BaseColor");
		LJPPJJEFCBI.a = transparentBaseColorAlpha;
		IMGKLILDDIE.SetColor("_BaseColor", LJPPJJEFCBI);
		IMGKLILDDIE.SetColor("_EmissionColor", transparentEmission);
		int mKEMAJFGGCH = IMGKLILDDIE.GetInt("_QueueOffset");
		OAAJHLCLJDA(IMGKLILDDIE, POHIKMGEAFP.Transparent, mKEMAJFGGCH);
	}

	private void OnDestroy()
	{
		Object.Destroy(IMGKLILDDIE);
		IMGKLILDDIE = null;
	}

	private void OnDisable()
	{
		DLNNIILCNIB = false;
		for (int i = 0; i < _meshRenderers.Length; i++)
		{
			_meshRenderers[i].material = _mat;
		}
	}

	private void LPGHBBNLIFA()
	{
		if (_mat == null || _meshRenderers == null)
		{
			Debug.LogError("Material Miss or _meshRenderers == null");
			return;
		}
		if (IMGKLILDDIE == null)
		{
			IMGKLILDDIE = Object.Instantiate(_mat);
		}
		if (!DLNNIILCNIB)
		{
			DLNNIILCNIB = true;
			for (int i = 0; i < _meshRenderers.Length; i++)
			{
				_meshRenderers[i].material = IMGKLILDDIE;
			}
		}
	}

	public void IDPGJDJNGAF()
	{
		DJNIHCBLPGJ = fadeInTime;
		MNJHEGFGKIC = true;
	}

	public void HDNPGIIGIDN()
	{
		_meshRenderers = GetComponentsInChildren<MeshRenderer>();
		_mat = null;
		MeshRenderer[] meshRenderers = _meshRenderers;
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			if (meshRenderer.sharedMaterial != null)
			{
				_mat = meshRenderer.sharedMaterial;
				break;
			}
		}
	}
}
