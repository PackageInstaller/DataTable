using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public class KW_FluidsSimulation2D : MonoBehaviour
{
	private class KCCBBDMIJLK
	{
		public RenderTexture PJNPJJEBFMD;

		public RenderTexture KJLILCIAGMA;

		public RenderBuffer[] BNACBJHPDBG = new RenderBuffer[2];
	}

	private KCCBBDMIJLK[] NMBLFIKPHGA = new KCCBBDMIJLK[4];

	public Texture2D depth_tex;

	public Texture2D foamTex;

	public RenderTexture prebakedFluidsRT;

	public Texture2D prebakedFluidsTex2D;

	private Material BEGLLAOICAM;

	private Vector3? HOIOOMJHBJL;

	private Vector3? KOMJHKKLBCK;

	private int AGKLIHCPNGJ;

	private int MEAPCKNAPOK;

	private int OGJBDGPJPFJ;

	private float ILFIANHICJI;

	private bool MEFCMAPKPHO;

	private const string CNLNPBLBNIE = "Assets/ShaderLab/GF2URP/WaterSystem/KW_FluidSimulation2D.shader";

	private const string PILIFIAGIDA = "FlowMaps";

	private const string JCIMKEPDMJN = "PrebakedFluidsSim";

	private const string CJIFIFHJFKM = "KW_FluidsDepthTexture";

	private const string ONBKMFLMOGM = "KW_FluidsDepthData";

	private int PCLFEDKOADL = Shader.PropertyToID("KW_FluidsDepthTex");

	private int BOIDIEONJDK = Shader.PropertyToID("KW_FluidsDepthOrthoSize");

	private int HBKOGFBMIGJ = Shader.PropertyToID("KW_FluidsDepth_Near_Far_Dist");

	private int PJNHMHEBOGI = Shader.PropertyToID("KW_FluidsDepthPos");

	private const int MJGAPBHGJHL = -2;

	private const int PGDMNHHHJLG = 100;

	public int skipedFrames;

	public async Task<bool> PIHKBPLJFCG(string EGFEGPBOOPE)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		if (prebakedFluidsTex2D != null)
		{
			FBLGOECNBDG.OHPHKOCAHFB(prebakedFluidsTex2D);
		}
		if (!File.Exists(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "PrebakedFluidsSim") + ".gz"))
		{
			return false;
		}
		prebakedFluidsTex2D = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "PrebakedFluidsSim"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
		Shader.SetGlobalTexture("KW_FluidsPrebaked", prebakedFluidsTex2D);
		return true;
	}

	private void FKBKDDHIHAM(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		for (int i = 0; i < 4; i++)
		{
			if (NMBLFIKPHGA[i] == null)
			{
				NMBLFIKPHGA[i] = new KCCBBDMIJLK();
			}
			NMBLFIKPHGA[i].PJNPJJEBFMD = FBLGOECNBDG.JLCBMPAIHCJ(NMBLFIKPHGA[i].PJNPJJEBFMD, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.ARGBFloat, Color.black);
			NMBLFIKPHGA[i].KJLILCIAGMA = FBLGOECNBDG.JLCBMPAIHCJ(NMBLFIKPHGA[i].KJLILCIAGMA, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.R8, Color.black);
			NMBLFIKPHGA[i].BNACBJHPDBG[0] = NMBLFIKPHGA[i].PJNPJJEBFMD.colorBuffer;
			NMBLFIKPHGA[i].BNACBJHPDBG[1] = NMBLFIKPHGA[i].KJLILCIAGMA.colorBuffer;
		}
		MEAPCKNAPOK = FGCMPAFPBJP;
		OGJBDGPJPFJ = KLCPEBDGJAM;
	}

	private Vector3 KGAHAODHPDO(Camera OIJBBNILBJH, float KLCPEBDGJAM)
	{
		Ray ray = OIJBBNILBJH.ViewportPointToRay(new Vector3(0.5f, 0f, 0f));
		if (new Plane(Vector3.down, KLCPEBDGJAM).Raycast(ray, out var enter))
		{
			return ray.GetPoint(enter);
		}
		return OIJBBNILBJH.transform.position;
	}

	private KCCBBDMIJLK GKKCAJINBBL(KCCBBDMIJLK JLLCLAIJBLO, KCCBBDMIJLK NFHLFNJAIIO, float POHCHMMFELP, float AEIPCNLMLBC, float NEBKIMMPMLP, Vector3 MKEMAJFGGCH, Vector3 MJKKFAGFKPA, bool JLLOGFPNMDC, RenderTexture BFBPAEENADE = null)
	{
		if (JLLOGFPNMDC)
		{
			BEGLLAOICAM.EnableKeyword("CAN_USE_NEXT_LOD");
			BEGLLAOICAM.SetTexture("_FluidsNextLod", BFBPAEENADE);
		}
		else
		{
			BEGLLAOICAM.DisableKeyword("CAN_USE_NEXT_LOD");
		}
		BEGLLAOICAM.SetFloat("_FlowSpeed", POHCHMMFELP);
		BEGLLAOICAM.SetFloat("_AreaSize", AEIPCNLMLBC);
		BEGLLAOICAM.SetFloat("_FoamTexelOffset", NEBKIMMPMLP);
		KCCBBDMIJLK kCCBBDMIJLK = ((AGKLIHCPNGJ % 2 == 0) ? JLLCLAIJBLO : NFHLFNJAIIO);
		KCCBBDMIJLK kCCBBDMIJLK2 = ((AGKLIHCPNGJ % 2 == 0) ? NFHLFNJAIIO : JLLCLAIJBLO);
		BEGLLAOICAM.SetVector("_CurrentPositionOffset", MKEMAJFGGCH / AEIPCNLMLBC);
		BEGLLAOICAM.SetVector("_CurrentFluidMapWorldPos", MJKKFAGFKPA);
		Graphics.SetRenderTarget(kCCBBDMIJLK2.BNACBJHPDBG, kCCBBDMIJLK2.PJNPJJEBFMD.depthBuffer);
		Graphics.Blit(kCCBBDMIJLK.PJNPJJEBFMD, BEGLLAOICAM, 0);
		return kCCBBDMIJLK2;
	}

	public void MPCPIDJJGDP(Camera OIJBBNILBJH, Vector3 PPIHBCMMIKG, int AEIPCNLMLBC, int OLPFNENJJLB, float HLJLAGJMBND, float DJOOOHFGCEL, string EGFEGPBOOPE)
	{
		if (!(prebakedFluidsTex2D == null))
		{
			Vector3 vector = KGAHAODHPDO(OIJBBNILBJH, PPIHBCMMIKG.y);
			Vector3 vector2 = vector + OIJBBNILBJH.transform.forward * AEIPCNLMLBC * 0.5f;
			vector2 += MBCEHBNHCKG(1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB, 1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB);
			if (!HOIOOMJHBJL.HasValue)
			{
				HOIOOMJHBJL = vector2;
			}
			Vector3 value = vector2;
			Vector3? hOIOOMJHBJL = HOIOOMJHBJL;
			Vector3? vector3 = value - hOIOOMJHBJL;
			Vector3 vector4 = vector;
			vector4 += MBCEHBNHCKG(1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB, 1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB);
			if (!KOMJHKKLBCK.HasValue)
			{
				KOMJHKKLBCK = vector4;
			}
			value = vector4;
			hOIOOMJHBJL = KOMJHKKLBCK;
			Vector3? vector5 = value - hOIOOMJHBJL;
			if (MEAPCKNAPOK != OLPFNENJJLB || OGJBDGPJPFJ != OLPFNENJJLB)
			{
				FKBKDDHIHAM(OLPFNENJJLB, OLPFNENJJLB);
			}
			OAIIDHHAJDN();
			if (!MEFCMAPKPHO)
			{
				KFOJBEOIBNO(EGFEGPBOOPE);
			}
			Shader.SetGlobalFloat("KW_FluidsRequiredReadPrebakedSim", (AGKLIHCPNGJ == 0) ? 1 : 0);
			Shader.SetGlobalFloat("KW_FluidsVelocityAreaScale", 0.5f * (float)AEIPCNLMLBC / 40f * HLJLAGJMBND);
			Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod0", vector2);
			Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod1", vector4);
			Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod0", AEIPCNLMLBC);
			Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod1", AEIPCNLMLBC * 4);
			KCCBBDMIJLK kCCBBDMIJLK = GKKCAJINBBL(NMBLFIKPHGA[0], NMBLFIKPHGA[1], HLJLAGJMBND * 0.5f, AEIPCNLMLBC * 4, DJOOOHFGCEL * 2.5f, vector5.Value, vector4, JLLOGFPNMDC: false);
			KCCBBDMIJLK kCCBBDMIJLK2 = GKKCAJINBBL(NMBLFIKPHGA[2], NMBLFIKPHGA[3], HLJLAGJMBND * 1f, AEIPCNLMLBC, DJOOOHFGCEL * 5f, vector3.Value, vector2, JLLOGFPNMDC: true, kCCBBDMIJLK.PJNPJJEBFMD);
			Shader.SetGlobalTexture("KW_Fluids_Lod0", kCCBBDMIJLK2.PJNPJJEBFMD);
			Shader.SetGlobalTexture("KW_FluidsFoam_Lod0", kCCBBDMIJLK2.KJLILCIAGMA);
			Shader.SetGlobalTexture("KW_Fluids_Lod1", kCCBBDMIJLK.PJNPJJEBFMD);
			Shader.SetGlobalTexture("KW_FluidsFoam_Lod1", kCCBBDMIJLK.KJLILCIAGMA);
			HOIOOMJHBJL = vector2;
			KOMJHKKLBCK = vector4;
			AGKLIHCPNGJ++;
		}
	}

	private async void KFOJBEOIBNO(string EGFEGPBOOPE)
	{
		MEFCMAPKPHO = true;
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		string pathToDepthTex = Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "KW_FluidsDepthTexture");
		IGEFBPHHHMP.OrthoDepthParams depthParams = await FBLGOECNBDG.GNAJMIADGJF<IGEFBPHHHMP.OrthoDepthParams>(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "KW_FluidsDepthData"));
		if (depthParams != null)
		{
			if (depth_tex == null)
			{
				depth_tex = await FBLGOECNBDG.DEPGCGLOPGE(pathToDepthTex);
			}
			Shader.SetGlobalTexture(PCLFEDKOADL, depth_tex);
			Shader.SetGlobalFloat(BOIDIEONJDK, depthParams.OtrhograpicSize);
			Shader.SetGlobalVector(HBKOGFBMIGJ, new Vector3(-2f, 100f, 102f));
			Shader.SetGlobalVector(PJNHMHEBOGI, new Vector3(depthParams.PositionX, depthParams.PositionY, depthParams.PositionZ));
		}
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(foamTex);
		OnDisable();
	}

	public void KHEKPPKCDAI(List<Material> DKIBOEKJJHB)
	{
		if (BEGLLAOICAM == null)
		{
			BEGLLAOICAM = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_FluidSimulation2D.shader");
		}
		if (!DKIBOEKJJHB.Contains(BEGLLAOICAM))
		{
			DKIBOEKJJHB.Add(BEGLLAOICAM);
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < 4; i++)
		{
			if (NMBLFIKPHGA[i] != null)
			{
				FBLGOECNBDG.NJPMBDONFMB(NMBLFIKPHGA[i].PJNPJJEBFMD, NMBLFIKPHGA[i].KJLILCIAGMA);
			}
		}
		FBLGOECNBDG.NJPMBDONFMB(prebakedFluidsRT);
		FBLGOECNBDG.NCEJJOPECAA(BEGLLAOICAM);
		FBLGOECNBDG.OHPHKOCAHFB(prebakedFluidsTex2D, depth_tex);
		HOIOOMJHBJL = null;
		MEAPCKNAPOK = 0;
		OGJBDGPJPFJ = 0;
		AGKLIHCPNGJ = 0;
	}

	public void DAFCKKFKBDF(Vector3 PPIHBCMMIKG, int AEIPCNLMLBC, int OLPFNENJJLB, float HLJLAGJMBND, float DJOOOHFGCEL, string FODFCDFMHCG)
	{
		Vector3 vector = PPIHBCMMIKG;
		vector += MBCEHBNHCKG(1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB, 1f * (float)AEIPCNLMLBC / (float)OLPFNENJJLB);
		if (!HOIOOMJHBJL.HasValue)
		{
			HOIOOMJHBJL = vector;
		}
		Vector3 value = vector;
		Vector3? hOIOOMJHBJL = HOIOOMJHBJL;
		Vector3? vector2 = value - hOIOOMJHBJL;
		if (MEAPCKNAPOK != OLPFNENJJLB || OGJBDGPJPFJ != OLPFNENJJLB)
		{
			FKBKDDHIHAM(OLPFNENJJLB, OLPFNENJJLB);
		}
		OAIIDHHAJDN();
		if (!MEFCMAPKPHO)
		{
			KFOJBEOIBNO(FODFCDFMHCG);
		}
		Shader.SetGlobalFloat("KW_FluidsVelocityAreaScale", 0.5f * (float)AEIPCNLMLBC / 40f * HLJLAGJMBND);
		Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod0", vector);
		Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod1", vector * 4f);
		Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod0", AEIPCNLMLBC);
		Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod1", AEIPCNLMLBC * 4);
		if (BEGLLAOICAM != null)
		{
			BEGLLAOICAM.EnableKeyword("KW_FLUIDS_PREBAKE_SIM");
		}
		KCCBBDMIJLK kCCBBDMIJLK = GKKCAJINBBL(NMBLFIKPHGA[2], NMBLFIKPHGA[3], HLJLAGJMBND * 1f, AEIPCNLMLBC, DJOOOHFGCEL * 5f, vector2.Value, vector, JLLOGFPNMDC: false);
		Shader.SetGlobalTexture("KW_Fluids_Lod0", kCCBBDMIJLK.PJNPJJEBFMD);
		Shader.SetGlobalTexture("KW_FluidsFoam_Lod0", kCCBBDMIJLK.KJLILCIAGMA);
		prebakedFluidsRT = kCCBBDMIJLK.PJNPJJEBFMD;
		HOIOOMJHBJL = vector;
		AGKLIHCPNGJ++;
	}

	private void OAIIDHHAJDN()
	{
		if (foamTex == null)
		{
			foamTex = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>("Assets/Scripts/KriptoFX/WaterSystem/WaterResources/Textures/KW_Foam.png");
			Shader.SetGlobalTexture("KW_FluidsFoamTex", foamTex);
		}
	}

	private Vector3 MBCEHBNHCKG(float AIJEGINEDJP, float BIGCEEPFFOO)
	{
		float num = Mathf.Sin(ILFIANHICJI);
		float num2 = Mathf.Cos(ILFIANHICJI);
		Vector3 result = new Vector3(AIJEGINEDJP * num, 0f, BIGCEEPFFOO * num2);
		ILFIANHICJI += 2f;
		return result;
	}

	public void EAGFCLAANGC(string EGFEGPBOOPE, Vector3 OPADFCOKLIM, int AEIPCNLMLBC, int LJLDIEMFEOF)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		string iHFHGIAELOF = Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "KW_FluidsDepthTexture");
		string gMBKPBMCOOC = Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "KW_FluidsDepthData");
		IGEFBPHHHMP.ABFLILPLJMJ(transform, OPADFCOKLIM, AEIPCNLMLBC, LJLDIEMFEOF, -2f, 100f, iHFHGIAELOF, gMBKPBMCOOC);
		MEFCMAPKPHO = false;
	}

	public void GKHGKMDMKIN(string EGFEGPBOOPE)
	{
		if (!(prebakedFluidsRT == null))
		{
			string path = FBLGOECNBDG.BIPJFPEPAFL();
			RenderTexture renderTexture = new RenderTexture(prebakedFluidsRT.width, prebakedFluidsRT.height, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
			Graphics.Blit(prebakedFluidsRT, renderTexture, BEGLLAOICAM, 1);
			renderTexture.PCIHEDKGFIN(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "PrebakedFluidsSim"), TextureFormat.RGBA32);
			renderTexture.Release();
			renderTexture = null;
			AGKLIHCPNGJ = 0;
			if (BEGLLAOICAM != null)
			{
				BEGLLAOICAM.DisableKeyword("KW_FLUIDS_PREBAKE_SIM");
			}
		}
	}
}
