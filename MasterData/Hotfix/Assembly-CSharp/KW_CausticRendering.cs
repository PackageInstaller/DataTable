using System.Collections.Generic;
using System.IO;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KW_CausticRendering : MonoBehaviour
{
	public Texture2D depth_tex;

	public RenderTexture causticLod0;

	public RenderTexture causticLod1;

	public RenderTexture causticLod2;

	public RenderTexture causticLod3;

	public RenderTexture causticRT;

	private GameObject FFJBEEIDGJK;

	private GameObject KEALPOHCJJF;

	private GameObject ACEGIMDFCEP;

	private Material AAIENCKNHDO;

	private Material HEJFHPENBOC;

	private Mesh KIBAJMDENOE;

	private Mesh IOHGFDFABMC;

	private ComputeShader CFJBHNHFFDC;

	private int FCCKBBNPECD;

	private CommandBuffer PJOEPJLIBJB;

	private Camera OAJIKLDBIMD;

	private const string DBDPBNHKKMP = "CausticMaps";

	private const string ODNJJKPLJMN = "KW_CausticDepthTexture";

	private const string NDMJDGGJKIP = "KW_CausticDepthData";

	private const string GMIIBAAFEDD = "Assets/ShaderLab/GF2URP/WaterSystem/ComputeCaustic.shader";

	private const string PNKNBBOKAEK = "Assets/ShaderLab/GF2URP/WaterSystem/CausticDecal.shader";

	private int CHMIMDGNBDP = Shader.PropertyToID("KW_CausticDepthTex");

	private int GGCOKLBLJMN = Shader.PropertyToID("KW_CausticDepthOrthoSize");

	private int GFHCHPPBHEG = Shader.PropertyToID("KW_CausticDepth_Near_Far_Dist");

	private int CIJAIPAMPOK = Shader.PropertyToID("KW_CausticDepthPos");

	private const int FAICDFPAIFL = 7855;

	private const int MJGAPBHGJHL = -2;

	private const int PGDMNHHHJLG = 100;

	private int PBKOOBDGMAN;

	private bool MEFCMAPKPHO;

	public static Vector4 LodSettings = new Vector4(10f, 20f, 40f, 80f);

	private void GGLHLOOBHIE()
	{
		KEALPOHCJJF = new GameObject("BakeCausticMesh");
		KEALPOHCJJF.transform.parent = transform;
		KEALPOHCJJF.transform.localPosition += Vector3.up * 7855f;
		KEALPOHCJJF.AddComponent<MeshFilter>().sharedMesh = KIBAJMDENOE;
		KEALPOHCJJF.AddComponent<MeshRenderer>().sharedMaterial = AAIENCKNHDO;
	}

	private void BCNMCAEJCHN(int MICLJJNHJEA)
	{
		causticLod0 = FBLGOECNBDG.JLCBMPAIHCJ(causticLod0, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.R8, null, JMBIMHFNJDD: false, EBBEOJMKNPD: true);
		causticLod1 = FBLGOECNBDG.JLCBMPAIHCJ(causticLod1, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.R8, null, JMBIMHFNJDD: false, EBBEOJMKNPD: true);
		causticLod2 = FBLGOECNBDG.JLCBMPAIHCJ(causticLod2, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.R8, null, JMBIMHFNJDD: false, EBBEOJMKNPD: true);
		causticLod3 = FBLGOECNBDG.JLCBMPAIHCJ(causticLod3, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.R8, null, JMBIMHFNJDD: false, EBBEOJMKNPD: true);
	}

	private async void KFOJBEOIBNO(string EGFEGPBOOPE)
	{
		MEFCMAPKPHO = true;
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		string pathToDepthTex = Path.Combine(path, "CausticMaps", EGFEGPBOOPE, "KW_CausticDepthTexture");
		IGEFBPHHHMP.OrthoDepthParams depthParams = await FBLGOECNBDG.GNAJMIADGJF<IGEFBPHHHMP.OrthoDepthParams>(Path.Combine(path, "CausticMaps", EGFEGPBOOPE, "KW_CausticDepthData"));
		if (depthParams != null)
		{
			if (depth_tex == null)
			{
				depth_tex = await FBLGOECNBDG.DEPGCGLOPGE(pathToDepthTex);
			}
			Shader.SetGlobalTexture(CHMIMDGNBDP, depth_tex);
			Shader.SetGlobalFloat(GGCOKLBLJMN, depthParams.OtrhograpicSize);
			Shader.SetGlobalVector(GFHCHPPBHEG, new Vector3(-2f, 100f, 102f));
			Shader.SetGlobalVector(CIJAIPAMPOK, new Vector3(depthParams.PositionX, depthParams.PositionY, depthParams.PositionZ));
			if (HEJFHPENBOC != null)
			{
				HEJFHPENBOC.EnableKeyword("USE_DEPTH_SCALE");
			}
		}
	}

	private void HGFIJOGCLIJ(Vector3 KENLOIHJKOG, float EEIKODCPNNJ, Dictionary<CommandBuffer, CameraEvent> ADNJDOJONLF)
	{
		if (PJOEPJLIBJB == null)
		{
			PJOEPJLIBJB = new CommandBuffer
			{
				name = "CausticDecal"
			};
		}
		else
		{
			PJOEPJLIBJB.Clear();
		}
		Matrix4x4 matrix = Matrix4x4.TRS(KENLOIHJKOG, Quaternion.identity, new Vector3(EEIKODCPNNJ, 40f, EEIKODCPNNJ));
		PJOEPJLIBJB.DrawMesh(IOHGFDFABMC, matrix, HEJFHPENBOC);
		if (!ADNJDOJONLF.ContainsKey(PJOEPJLIBJB))
		{
			ADNJDOJONLF.Add(PJOEPJLIBJB, CameraEvent.BeforeForwardAlpha);
		}
	}

	public void KHEKPPKCDAI(List<Material> DKIBOEKJJHB)
	{
		if (AAIENCKNHDO == null)
		{
			AAIENCKNHDO = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/ComputeCaustic.shader");
		}
		if (!DKIBOEKJJHB.Contains(AAIENCKNHDO))
		{
			DKIBOEKJJHB.Add(AAIENCKNHDO);
		}
		if (HEJFHPENBOC == null)
		{
			HEJFHPENBOC = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/CausticDecal.shader");
		}
		if (!DKIBOEKJJHB.Contains(HEJFHPENBOC))
		{
			DKIBOEKJJHB.Add(HEJFHPENBOC);
		}
	}

	private void MENGHPCMCDB()
	{
		FFJBEEIDGJK = new GameObject("WaterCausticCamera");
		FFJBEEIDGJK.transform.parent = transform;
		FFJBEEIDGJK.transform.localPosition += Vector3.up * 7855f;
		FFJBEEIDGJK.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		FFJBEEIDGJK.hideFlags = HideFlags.HideAndDontSave;
		OAJIKLDBIMD = FFJBEEIDGJK.AddComponent<Camera>();
		OAJIKLDBIMD.enabled = false;
		OAJIKLDBIMD.allowMSAA = false;
		UniversalAdditionalCameraData universalAdditionalCameraData = FFJBEEIDGJK.AddComponent<UniversalAdditionalCameraData>();
		universalAdditionalCameraData.requiresColorOption = CameraOverrideOption.Off;
		universalAdditionalCameraData.requiresDepthOption = CameraOverrideOption.Off;
		OAJIKLDBIMD.orthographic = true;
		OAJIKLDBIMD.allowMSAA = false;
		OAJIKLDBIMD.allowHDR = false;
		OAJIKLDBIMD.clearFlags = CameraClearFlags.Color;
		OAJIKLDBIMD.backgroundColor = Color.black;
		OAJIKLDBIMD.nearClipPlane = -1f;
		OAJIKLDBIMD.farClipPlane = 1f;
	}

	public void OGLLPNMECFP(Dictionary<ComputeShader, List<int>> CGFMKGMFJPP)
	{
		if (CFJBHNHFFDC == null)
		{
			CFJBHNHFFDC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/KW_Caustic_GPU.compute");
			FCCKBBNPECD = CFJBHNHFFDC.FindKernel("CausticUpdate");
		}
		if (!CGFMKGMFJPP.ContainsKey(CFJBHNHFFDC))
		{
			CGFMKGMFJPP.Add(CFJBHNHFFDC, new List<int> { FCCKBBNPECD });
		}
	}

	private void GLLPBNGMNPF()
	{
		Vector3[] vertices = new Vector3[8]
		{
			new Vector3(-0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, -0.5f, 0.5f),
			new Vector3(-0.5f, -0.5f, 0.5f)
		};
		int[] triangles = new int[36]
		{
			0, 2, 1, 0, 3, 2, 2, 3, 4, 2,
			4, 5, 1, 2, 5, 1, 5, 6, 0, 7,
			4, 0, 4, 3, 5, 4, 7, 5, 7, 6,
			0, 6, 7, 0, 1, 6
		};
		if (IOHGFDFABMC == null)
		{
			IOHGFDFABMC = new Mesh();
		}
		IOHGFDFABMC.Clear();
		IOHGFDFABMC.vertices = vertices;
		IOHGFDFABMC.triangles = triangles;
		IOHGFDFABMC.RecalculateNormals();
	}

	private void KGMGHKEFFMA(ScriptableRenderContext LBAGFFMFJLC, Vector3 NMKIMMPDHHP, Vector3 BCIMKNPIBMD, float MGDCCBABONF, RenderTexture IEELGIJIDAL, float PABOPNAEJPL, float CENNKGKCNOD, bool HIBPCKBOHFO = false)
	{
		Vector3 position = NMKIMMPDHHP + BCIMKNPIBMD * MGDCCBABONF * 0.5f;
		position.y = 7855f;
		OAJIKLDBIMD.transform.position = position;
		OAJIKLDBIMD.orthographicSize = MGDCCBABONF * 0.5f;
		KEALPOHCJJF.transform.position = position;
		KEALPOHCJJF.transform.localScale = Vector3.one * MGDCCBABONF;
		if (HIBPCKBOHFO)
		{
			AAIENCKNHDO.EnableKeyword("USE_CAUSTIC_FILTERING");
		}
		else
		{
			AAIENCKNHDO.DisableKeyword("USE_CAUSTIC_FILTERING");
		}
		AAIENCKNHDO.SetFloat("KW_MeshScale", MGDCCBABONF);
		AAIENCKNHDO.SetFloat("KW_CaustisStrength", PABOPNAEJPL);
		AAIENCKNHDO.SetFloat("KW_CausticDepthScale", CENNKGKCNOD);
		OAJIKLDBIMD.targetTexture = IEELGIJIDAL;
		FBLGOECNBDG.LBKPPLFJAJP(OAJIKLDBIMD);
	}

	public void GCOIBHGFMOC()
	{
		OnDisable();
	}

	public void MNCDGGGKNPH(ScriptableRenderContext LBAGFFMFJLC, Camera OIJBBNILBJH, float PABOPNAEJPL, float CENNKGKCNOD, int OCBCDHOJEOC, int BFAOANDIPJP, int NEJPLNOJAMH, bool HIBPCKBOHFO, bool JGELGGDHJNH, bool IFCLMFGDNDH, float CEHNJAEBHAJ, List<Material> PONDINGMCGP, Dictionary<CommandBuffer, CameraEvent> ADNJDOJONLF, string EGFEGPBOOPE)
	{
		if (causticLod0 == null || OCBCDHOJEOC != causticLod0.width)
		{
			BCNMCAEJCHN(OCBCDHOJEOC);
		}
		if (FFJBEEIDGJK == null)
		{
			MENGHPCMCDB();
		}
		if (PBKOOBDGMAN != NEJPLNOJAMH)
		{
			BILGIPOJLEN(NEJPLNOJAMH, 1.1f);
		}
		if (KEALPOHCJJF == null)
		{
			GGLHLOOBHIE();
		}
		if (IOHGFDFABMC == null)
		{
			GLLPBNGMNPF();
		}
		if (IFCLMFGDNDH && !MEFCMAPKPHO)
		{
			KFOJBEOIBNO(EGFEGPBOOPE);
		}
		Vector3 position = OIJBBNILBJH.transform.position;
		Vector3 forward = OIJBBNILBJH.transform.forward;
		float eEIKODCPNNJ = LodSettings.get_Item(BFAOANDIPJP - 1) * 2f;
		KGMGHKEFFMA(LBAGFFMFJLC, position, forward, LodSettings.x, causticLod0, PABOPNAEJPL, CENNKGKCNOD, HIBPCKBOHFO);
		if (BFAOANDIPJP > 1)
		{
			KGMGHKEFFMA(LBAGFFMFJLC, position, forward, LodSettings.y, causticLod1, PABOPNAEJPL, CENNKGKCNOD, HIBPCKBOHFO);
		}
		if (BFAOANDIPJP > 2)
		{
			KGMGHKEFFMA(LBAGFFMFJLC, position, forward, LodSettings.z, causticLod2, PABOPNAEJPL, CENNKGKCNOD);
		}
		if (BFAOANDIPJP > 3)
		{
			KGMGHKEFFMA(LBAGFFMFJLC, position, forward, LodSettings.w, causticLod3, PABOPNAEJPL, CENNKGKCNOD);
		}
		Vector3 position2 = OIJBBNILBJH.transform.position;
		position2.y = transform.position.y - 15f;
		Vector3 gCCEMEIHEKH = forward * 0.5f;
		HAEMLILFFLE(HEJFHPENBOC, gCCEMEIHEKH, position, eEIKODCPNNJ);
		foreach (Material item in PONDINGMCGP)
		{
			HAEMLILFFLE(item, gCCEMEIHEKH, position, eEIKODCPNNJ);
		}
		HEJFHPENBOC.SetFloat("KW_CaustisStrength", PABOPNAEJPL);
		if (JGELGGDHJNH && CEHNJAEBHAJ > 0.1f)
		{
			HEJFHPENBOC.EnableKeyword("USE_DISPERSION");
			CEHNJAEBHAJ = Mathf.Lerp(CEHNJAEBHAJ * 0.25f, CEHNJAEBHAJ, (float)OCBCDHOJEOC / 1024f);
			HEJFHPENBOC.SetFloat("KW_CausticDispersionStrength", CEHNJAEBHAJ);
		}
		else
		{
			HEJFHPENBOC.DisableKeyword("USE_DISPERSION");
		}
		if (!IFCLMFGDNDH)
		{
			MEFCMAPKPHO = false;
			HEJFHPENBOC.DisableKeyword("USE_DEPTH_SCALE");
		}
		HEJFHPENBOC.DisableKeyword("USE_LOD1");
		HEJFHPENBOC.DisableKeyword("USE_LOD2");
		HEJFHPENBOC.DisableKeyword("USE_LOD3");
		switch (BFAOANDIPJP)
		{
		case 2:
			HEJFHPENBOC.EnableKeyword("USE_LOD1");
			break;
		case 3:
			HEJFHPENBOC.EnableKeyword("USE_LOD2");
			break;
		case 4:
			HEJFHPENBOC.EnableKeyword("USE_LOD3");
			break;
		}
	}

	private void HAEMLILFFLE(Material DJJEAPHOLIM, Vector3 GCCEMEIHEKH, Vector3 LKNPMCIGCPA, float EEIKODCPNNJ)
	{
		if (!(DJJEAPHOLIM == null))
		{
			DJJEAPHOLIM.SetTexture("KW_CausticLod0", causticLod0);
			DJJEAPHOLIM.SetTexture("KW_CausticLod1", causticLod1);
			DJJEAPHOLIM.SetTexture("KW_CausticLod2", causticLod2);
			DJJEAPHOLIM.SetTexture("KW_CausticLod3", causticLod3);
			DJJEAPHOLIM.SetVector("KW_CausticLodSettings", LodSettings);
			DJJEAPHOLIM.SetVector("KW_CausticLodOffset", GCCEMEIHEKH);
			DJJEAPHOLIM.SetVector("KW_CausticLodPosition", LKNPMCIGCPA);
			DJJEAPHOLIM.SetFloat("KW_DecalScale", EEIKODCPNNJ);
		}
	}

	public void EAGFCLAANGC(string EGFEGPBOOPE, Vector3 OPADFCOKLIM, int AEIPCNLMLBC, int LJLDIEMFEOF)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		string iHFHGIAELOF = Path.Combine(path, "CausticMaps", EGFEGPBOOPE, "KW_CausticDepthTexture");
		string gMBKPBMCOOC = Path.Combine(path, "CausticMaps", EGFEGPBOOPE, "KW_CausticDepthData");
		IGEFBPHHHMP.ABFLILPLJMJ(transform, OPADFCOKLIM, AEIPCNLMLBC, LJLDIEMFEOF, -2f, 100f, iHFHGIAELOF, gMBKPBMCOOC);
		GCOIBHGFMOC();
	}

	private void OnDisable()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CFJBHNHFFDC);
		FBLGOECNBDG.NCEJJOPECAA(HEJFHPENBOC);
		FBLGOECNBDG.NCEJJOPECAA(AAIENCKNHDO);
		FBLGOECNBDG.OHPHKOCAHFB(depth_tex, FFJBEEIDGJK, KEALPOHCJJF, ACEGIMDFCEP, KIBAJMDENOE, IOHGFDFABMC);
		FBLGOECNBDG.NJPMBDONFMB(causticLod0, causticLod1, causticLod2, causticLod3, causticRT);
		PBKOOBDGMAN = 0;
		MEFCMAPKPHO = false;
		if (HEJFHPENBOC != null)
		{
			HEJFHPENBOC.DisableKeyword("USE_DEPTH_SCALE");
		}
	}

	private void BILGIPOJLEN(int NEJPLNOJAMH, float NLEPJEHDPIN, bool DAJIKJJHDDA = true)
	{
		PBKOOBDGMAN = NEJPLNOJAMH;
		if (KIBAJMDENOE == null)
		{
			KIBAJMDENOE = new Mesh();
			KIBAJMDENOE.indexFormat = IndexFormat.UInt32;
		}
		Vector3[] array = new Vector3[(NEJPLNOJAMH + 1) * (NEJPLNOJAMH + 1)];
		Vector2[] array2 = new Vector2[array.Length];
		int[] array3 = new int[NEJPLNOJAMH * NEJPLNOJAMH * 6];
		int num = 0;
		for (int i = 0; i <= NEJPLNOJAMH; i++)
		{
			int num2 = 0;
			while (num2 <= NEJPLNOJAMH)
			{
				if (DAJIKJJHDDA)
				{
					array[num] = new Vector3((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, 0f, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN);
				}
				else
				{
					array[num] = new Vector3((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH - 0.5f * NLEPJEHDPIN, 0f);
				}
				array2[num] = new Vector2((float)num2 * NLEPJEHDPIN / (float)NEJPLNOJAMH, (float)i * NLEPJEHDPIN / (float)NEJPLNOJAMH);
				num2++;
				num++;
			}
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (num5 < NEJPLNOJAMH)
		{
			int num6 = 0;
			while (num6 < NEJPLNOJAMH)
			{
				array3[num3] = num4;
				array3[num3 + 3] = (array3[num3 + 2] = num4 + 1);
				array3[num3 + 4] = (array3[num3 + 1] = num4 + NEJPLNOJAMH + 1);
				array3[num3 + 5] = num4 + NEJPLNOJAMH + 2;
				num6++;
				num3 += 6;
				num4++;
			}
			num5++;
			num4++;
		}
		KIBAJMDENOE.Clear();
		KIBAJMDENOE.vertices = array;
		KIBAJMDENOE.uv = array2;
		KIBAJMDENOE.triangles = array3;
	}
}
