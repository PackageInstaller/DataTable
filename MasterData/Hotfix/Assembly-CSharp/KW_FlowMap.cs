using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class KW_FlowMap : MonoBehaviour
{
	[Serializable]
	public class FlowMapData
	{
		[SerializeField]
		public int AreaSize;

		[SerializeField]
		public int TextureSize;

		public FlowMapData()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private FlowMapData LCPKKLPAENK;

	private FlowMapData ALKANDONNHD;

	private string NBLLJBBJHBG = "Assets/ShaderLab/GF2URP/WaterSystem/FlowMapEdit.shader";

	private const string OCIEOEOGEJA = "FlowMaps";

	private const string BCFAHFFABKL = "FlowMapTexture";

	private const string HOHOMJLJFCN = "FlowMapData";

	public RenderTexture flowmapRT;

	public Texture2D grayTex;

	public Texture2D flowMapTex2D;

	private Material AIGPPFIKBHD;

	private Vector3 BLLFBDIKFCD;

	private Material FGBHIGHONKC
	{
		get
		{
			if (AIGPPFIKBHD == null)
			{
				AIGPPFIKBHD = FBLGOECNBDG.GKGLLNJPEDM(NBLLJBBJHBG);
			}
			return AIGPPFIKBHD;
		}
	}

	public void KNPOGJKMEMF(int AEIPCNLMLBC, string EGFEGPBOOPE)
	{
		if (LCPKKLPAENK == null)
		{
			LCPKKLPAENK = new FlowMapData
			{
				AreaSize = AEIPCNLMLBC
			};
		}
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		flowmapRT.PCIHEDKGFIN(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "FlowMapTexture"), TextureFormat.RGBAHalf);
		FBLGOECNBDG.NNFGJBHFGOA(Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "FlowMapData"), LCPKKLPAENK);
	}

	public void HMAFDHHABEH(int MICLJJNHJEA, int AEIPCNLMLBC)
	{
		if (flowmapRT == null)
		{
			flowmapRT = FBLGOECNBDG.JLCBMPAIHCJ(flowmapRT, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBHalf, Color.gray, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
		}
		if (flowMapTex2D != null)
		{
			RenderTexture active = RenderTexture.active;
			Graphics.Blit(flowMapTex2D, flowmapRT);
			RenderTexture.active = active;
			FBLGOECNBDG.OHPHKOCAHFB(flowMapTex2D);
		}
		if (LCPKKLPAENK == null)
		{
			LCPKKLPAENK = new FlowMapData();
		}
		LCPKKLPAENK.AreaSize = AEIPCNLMLBC;
		LCPKKLPAENK.TextureSize = MICLJJNHJEA;
		Shader.SetGlobalTexture("KW_FlowMapTex", flowmapRT);
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.NJPMBDONFMB(flowmapRT);
		FBLGOECNBDG.NCEJJOPECAA(AIGPPFIKBHD);
		FBLGOECNBDG.OHPHKOCAHFB(flowMapTex2D, grayTex);
	}

	private Texture2D DLMDBJENEFG()
	{
		if (grayTex == null)
		{
			grayTex = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false, linear: true);
			Color[] array = new Color[4];
			array[0] = (array[1] = (array[2] = (array[3] = Color.gray)));
			grayTex.SetPixels(array);
			grayTex.Apply();
		}
		return grayTex;
	}

	public void CNIJEBLDOPD(string EGFEGPBOOPE)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		string path2 = Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "FlowMapTexture.gz");
		string path3 = Path.Combine(path, "FlowMaps", EGFEGPBOOPE, "FlowMapData.gz");
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		if (File.Exists(path3))
		{
			File.Delete(path3);
		}
		FBLGOECNBDG.PKMBDLAAKGF(flowmapRT, Color.gray);
		Shader.SetGlobalTexture("KW_FlowMapTex", flowmapRT);
	}

	private void OnDisable()
	{
		GCOIBHGFMOC();
	}

	public void JNABCNCFICE(int OLPFNENJJLB, int PAJEODCAJKG)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(OLPFNENJJLB, OLPFNENJJLB, 0, flowmapRT.format, RenderTextureReadWrite.Linear);
		temporary.filterMode = FilterMode.Bilinear;
		float value = (float)PAJEODCAJKG / (float)LCPKKLPAENK.AreaSize;
		LCPKKLPAENK.AreaSize = PAJEODCAJKG;
		FGBHIGHONKC.SetFloat("_UvScale", value);
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(flowmapRT, temporary, FGBHIGHONKC, 1);
		Graphics.Blit(temporary, flowmapRT);
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
	}

	public FlowMapData APEOIODLDOD()
	{
		return ALKANDONNHD;
	}

	public async Task<bool> HCCDGJOJHAO(List<Material> EHLFNMKAPDE, string EGFEGPBOOPE)
	{
		string pathToDepthDataFolder = FBLGOECNBDG.BIPJFPEPAFL();
		ALKANDONNHD = await FBLGOECNBDG.GNAJMIADGJF<FlowMapData>(Path.Combine(pathToDepthDataFolder, "FlowMaps", EGFEGPBOOPE, "FlowMapData"));
		if (ALKANDONNHD == null || ALKANDONNHD.AreaSize == 0)
		{
			Shader.SetGlobalTexture("KW_FlowMapTex", DLMDBJENEFG());
			return false;
		}
		LCPKKLPAENK = ALKANDONNHD;
		if (flowMapTex2D != null)
		{
			FBLGOECNBDG.OHPHKOCAHFB(flowMapTex2D);
		}
		flowMapTex2D = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToDepthDataFolder, "FlowMaps", EGFEGPBOOPE, "FlowMapTexture"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
		if (flowMapTex2D == null)
		{
			return false;
		}
		Shader.SetGlobalTexture("KW_FlowMapTex", flowMapTex2D);
		return true;
	}

	public void HNMLONOMFDP(Vector3 BKLCFCCEMHC, Vector3 OGJLPNEDACM, float GMFEAPEFCJP, float AIFNLOIOJGG, bool DGCGOBKAANG = false)
	{
		float num = (float)LCPKKLPAENK.AreaSize / GMFEAPEFCJP;
		Vector2 vector = new Vector2(BKLCFCCEMHC.x / (float)LCPKKLPAENK.AreaSize + 0.5f, BKLCFCCEMHC.z / (float)LCPKKLPAENK.AreaSize + 0.5f);
		if (OGJLPNEDACM.magnitude < 0.001f)
		{
			OGJLPNEDACM = Vector3.zero;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(flowmapRT.width, flowmapRT.height, 0, flowmapRT.format, RenderTextureReadWrite.Linear);
		temporary.filterMode = FilterMode.Bilinear;
		FGBHIGHONKC.SetVector("_MousePos", vector);
		FGBHIGHONKC.SetVector("_Direction", new Vector2(OGJLPNEDACM.x, OGJLPNEDACM.z));
		FGBHIGHONKC.SetFloat("_Size", num * 0.75f);
		FGBHIGHONKC.SetFloat("_BrushStrength", AIFNLOIOJGG / (GMFEAPEFCJP * 3f));
		FGBHIGHONKC.SetFloat("isErase", DGCGOBKAANG ? 1 : 0);
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(flowmapRT, temporary, FGBHIGHONKC, 0);
		Graphics.Blit(temporary, flowmapRT);
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
	}
}
