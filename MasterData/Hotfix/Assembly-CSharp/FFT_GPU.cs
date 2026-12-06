using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FFT_GPU : MonoBehaviour
{
	public enum IBMNJBHDPJD
	{
		Size_32 = 0x20,
		Size_64 = 0x40,
		Size_128 = 0x80,
		Size_256 = 0x100,
		Size_512 = 0x200
	}

	public enum EIMFJMODNPO
	{
		LOD0,
		LOD1,
		LOD2
	}

	[CompilerGenerated]
	private sealed class OLPDBEPCPPC
	{
		public FFT_GPU _003C_003E4__this;

		public int asyncTaskCount;

		public bool initTaskFinish;

		public int size;

		public int anisoLevel;

		internal void JMPAMFFPKCN(string path, UnityEngine.Object obj, object usedata)
		{
			_003C_003E4__this.BEKGOMCDGNC = obj as ComputeShader;
			asyncTaskCount--;
			_003C_003E4__this.HIFGAOBJKNC(asyncTaskCount, initTaskFinish, size, anisoLevel);
		}

		public OLPDBEPCPPC()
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

		internal void CNFBLEIJAGG(string path, UnityEngine.Object obj, object usedata)
		{
			_003C_003E4__this.JFAIDPDGFMP = obj as Shader;
			asyncTaskCount--;
			_003C_003E4__this.HIFGAOBJKNC(asyncTaskCount, initTaskFinish, size, anisoLevel);
		}

		internal void NBLGJEFBENK(string path, UnityEngine.Object obj, object usedata)
		{
			_003C_003E4__this.HAMGGPAFDJM = obj as ComputeShader;
			asyncTaskCount--;
			_003C_003E4__this.HIFGAOBJKNC(asyncTaskCount, initTaskFinish, size, anisoLevel);
		}
	}

	public RenderTexture DisplaceTexture;

	public RenderTexture NormalTexture;

	private RenderTexture AECPECABJCD;

	private RenderTexture JJNGMINGAAP;

	private RenderTexture CFCAFOMIAPM;

	private RenderTexture MKBAIKJPMGA;

	private RenderTexture NDILEMDCLFH;

	private RenderTexture EFMJIGEPEKN;

	private RenderTexture KGPLEJMOLAG;

	private Material APOAGKJMBFH;

	private ComputeShader HAMGGPAFDJM;

	private ComputeShader BEKGOMCDGNC;

	private Shader JFAIDPDGFMP;

	private Texture2D JLAHJCNPOIE;

	private float CAOFILNDBFK;

	private float PEMLKELMDBI;

	private float KFEDFFFCKEC;

	private float LJKHGGMOKOA;

	private int OGIBLIGLHON;

	private int MPJOKEKPPBD;

	private Color[] OHICCHALGOP;

	private bool GMGOIDMFEID;

	private bool JABPLFNFMLK;

	private int BIGFKCEKPKO = Shader.PropertyToID("KW_DispTex");

	private int GJHBGBPJCLM = Shader.PropertyToID("KW_DispTex_LOD1");

	private int JAHBENBPGBM = Shader.PropertyToID("KW_DispTex_LOD2");

	private int HMJOAIKHAFO = Shader.PropertyToID("KW_NormTex");

	private int MHEAJOOEPJN = Shader.PropertyToID("KW_LeanTex");

	private int IJACKMFDBFD = Shader.PropertyToID("KW_NormTex_LOD1");

	private int OFFBIOADDEO = Shader.PropertyToID("KW_NormTex_LOD2");

	private int HPPOIBFGBPG = Shader.PropertyToID("KW_NormMipCount");

	private int PHANOLPJCIF = Shader.PropertyToID("KW_NormMipCount_LOD1");

	private int FMLOFKEOGEC = Shader.PropertyToID("KW_NormMipCount_LOD2");

	private int PFNAEMAJJFO = Shader.PropertyToID("KW_FFTDomainSize");

	private int PACEEGPLCGO = Shader.PropertyToID("KW_FFTDomainSize_LOD1");

	private int NEEMCKHDBNF = Shader.PropertyToID("KW_FFTDomainSize_LOD2");

	private int IKCADEFBFMF = Shader.PropertyToID("KW_NormalLod");

	public bool IIIIEDEGGIB => GMGOIDMFEID;

	public bool AHDLNAENAAB(int MICLJJNHJEA, int GLGBOPLBBCN)
	{
		if (!GMGOIDMFEID || DisplaceTexture.width != MICLJJNHJEA || NormalTexture.anisoLevel != GLGBOPLBBCN)
		{
			return false;
		}
		return true;
	}

	private void GCGBNPPMBHK(int MICLJJNHJEA, float GPHLEGGDIHH, float OMCOIIPHMKH)
	{
		RenderTexture active = RenderTexture.active;
		int num = 0;
		switch (MICLJJNHJEA)
		{
		case 32:
			num = 0;
			break;
		case 64:
			num = 2;
			break;
		case 128:
			num = 4;
			break;
		case 256:
			num = 6;
			break;
		case 512:
			num = 8;
			break;
		}
		Graphics.SetRenderTarget(NDILEMDCLFH);
		BEKGOMCDGNC.SetTexture(num, "inputH", JJNGMINGAAP);
		BEKGOMCDGNC.SetTexture(num, "inputX", CFCAFOMIAPM);
		BEKGOMCDGNC.SetTexture(num, "inputZ", MKBAIKJPMGA);
		BEKGOMCDGNC.SetTexture(num, "inputButterfly", JLAHJCNPOIE);
		BEKGOMCDGNC.SetTexture(num, "output1", NDILEMDCLFH);
		BEKGOMCDGNC.SetTexture(num, "output2", EFMJIGEPEKN);
		BEKGOMCDGNC.SetTexture(num, "output3", KGPLEJMOLAG);
		BEKGOMCDGNC.Dispatch(num, 1, MICLJJNHJEA, 1);
		Graphics.SetRenderTarget(DisplaceTexture);
		BEKGOMCDGNC.SetTexture(num + 1, "inputH", NDILEMDCLFH);
		BEKGOMCDGNC.SetTexture(num + 1, "inputX", EFMJIGEPEKN);
		BEKGOMCDGNC.SetTexture(num + 1, "inputZ", KGPLEJMOLAG);
		BEKGOMCDGNC.SetTexture(num + 1, "inputButterfly", JLAHJCNPOIE);
		BEKGOMCDGNC.SetTexture(num + 1, "output", DisplaceTexture);
		BEKGOMCDGNC.Dispatch(num + 1, MICLJJNHJEA, 1, 1);
		APOAGKJMBFH.SetFloat("KW_FFTDomainSize", GPHLEGGDIHH);
		APOAGKJMBFH.SetTexture("_DispTex", DisplaceTexture);
		int num2 = Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f)) - 4;
		APOAGKJMBFH.SetFloat("_SizeLog", num2);
		APOAGKJMBFH.SetFloat("_WindSpeed", OMCOIIPHMKH);
		Graphics.SetRenderTarget(NormalTexture);
		Graphics.Blit(null, NormalTexture, APOAGKJMBFH, 0);
		RenderTexture.active = active;
	}

	private void CCGEKALPOAB(int MICLJJNHJEA, float GPHLEGGDIHH, float OMCOIIPHMKH, float GFKKFFGNINE, float BBLKLABGMPL)
	{
		if (!(HAMGGPAFDJM == null))
		{
			Graphics.SetRenderTarget(AECPECABJCD);
			HAMGGPAFDJM.SetInt("size", MICLJJNHJEA);
			HAMGGPAFDJM.SetFloat("domainSize", GPHLEGGDIHH);
			HAMGGPAFDJM.SetFloats("turbulence", GFKKFFGNINE);
			HAMGGPAFDJM.SetFloat("windSpeed", OMCOIIPHMKH);
			HAMGGPAFDJM.SetFloat("windRotation", BBLKLABGMPL);
			HAMGGPAFDJM.SetTexture(OGIBLIGLHON, "resultInit", AECPECABJCD);
			HAMGGPAFDJM.Dispatch(OGIBLIGLHON, MICLJJNHJEA / 8, MICLJJNHJEA / 8, 1);
		}
	}

	private void PGHKBOPBFOE(EIMFJMODNPO HGFKHOKAHKO, float LJNCMNKLBGB, float GPHLEGGDIHH, float HEFEDADICAM, Material GBHHJDCNCLH)
	{
		switch (HGFKHOKAHKO)
		{
		case EIMFJMODNPO.LOD0:
			GBHHJDCNCLH.SetTexture(BIGFKCEKPKO, DisplaceTexture);
			GBHHJDCNCLH.SetTexture(HMJOAIKHAFO, NormalTexture);
			GBHHJDCNCLH.SetFloat(PFNAEMAJJFO, GPHLEGGDIHH);
			GBHHJDCNCLH.SetFloat(IKCADEFBFMF, LJNCMNKLBGB);
			GBHHJDCNCLH.SetFloat(HPPOIBFGBPG, HEFEDADICAM);
			break;
		case EIMFJMODNPO.LOD1:
			GBHHJDCNCLH.SetTexture(GJHBGBPJCLM, DisplaceTexture);
			GBHHJDCNCLH.SetTexture(IJACKMFDBFD, NormalTexture);
			GBHHJDCNCLH.SetFloat(PACEEGPLCGO, GPHLEGGDIHH);
			GBHHJDCNCLH.SetFloat(PHANOLPJCIF, HEFEDADICAM);
			break;
		case EIMFJMODNPO.LOD2:
			GBHHJDCNCLH.SetTexture(JAHBENBPGBM, DisplaceTexture);
			GBHHJDCNCLH.SetTexture(OFFBIOADDEO, NormalTexture);
			GBHHJDCNCLH.SetFloat(NEEMCKHDBNF, GPHLEGGDIHH);
			GBHHJDCNCLH.SetFloat(FMLOFKEOGEC, HEFEDADICAM);
			break;
		}
	}

	private void HIFGAOBJKNC(int IPDGMPKAHGF, bool EBINJGJEGKD, int MICLJJNHJEA, int GLGBOPLBBCN)
	{
		if ((IPDGMPKAHGF == 0) & EBINJGJEGKD)
		{
			if (HAMGGPAFDJM != null)
			{
				OGIBLIGLHON = HAMGGPAFDJM.FindKernel("SpectrumInitalize");
				MPJOKEKPPBD = HAMGGPAFDJM.FindKernel("SpectrumUpdate");
			}
			APOAGKJMBFH = new Material(JFAIDPDGFMP);
			JLAHJCNPOIE = new Texture2D(MICLJJNHJEA, Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f)), TextureFormat.RGBAFloat, mipChain: false, linear: true);
			AECPECABJCD = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
			AECPECABJCD.enableRandomWrite = true;
			AECPECABJCD.Create();
			JJNGMINGAAP = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
			JJNGMINGAAP.enableRandomWrite = true;
			JJNGMINGAAP.Create();
			CFCAFOMIAPM = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
			CFCAFOMIAPM.enableRandomWrite = true;
			CFCAFOMIAPM.Create();
			MKBAIKJPMGA = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
			MKBAIKJPMGA.enableRandomWrite = true;
			MKBAIKJPMGA.Create();
			NDILEMDCLFH = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
			NDILEMDCLFH.enableRandomWrite = true;
			NDILEMDCLFH.Create();
			EFMJIGEPEKN = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
			EFMJIGEPEKN.enableRandomWrite = true;
			EFMJIGEPEKN.Create();
			KGPLEJMOLAG = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
			KGPLEJMOLAG.enableRandomWrite = true;
			KGPLEJMOLAG.Create();
			DisplaceTexture = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
			DisplaceTexture.enableRandomWrite = true;
			DisplaceTexture.Create();
			NormalTexture = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
			NormalTexture.filterMode = FilterMode.Trilinear;
			NormalTexture.wrapMode = TextureWrapMode.Repeat;
			NormalTexture.useMipMap = true;
			NormalTexture.anisoLevel = GLGBOPLBBCN;
			DMOOEJLCLCI(MICLJJNHJEA);
			JABPLFNFMLK = false;
			if (enabled)
			{
				GMGOIDMFEID = true;
			}
		}
	}

	private void APHAGDLHFMP(EIMFJMODNPO HGFKHOKAHKO, float LJNCMNKLBGB, float GPHLEGGDIHH, float HEFEDADICAM, ComputeShader GAJPFILOLGN, List<int> LPDANAKILDH)
	{
		foreach (int item in LPDANAKILDH)
		{
			switch (HGFKHOKAHKO)
			{
			case EIMFJMODNPO.LOD0:
				GAJPFILOLGN.SetTexture(item, BIGFKCEKPKO, DisplaceTexture);
				GAJPFILOLGN.SetTexture(item, HMJOAIKHAFO, NormalTexture);
				GAJPFILOLGN.SetFloat(PFNAEMAJJFO, GPHLEGGDIHH);
				GAJPFILOLGN.SetFloat(IKCADEFBFMF, LJNCMNKLBGB);
				GAJPFILOLGN.SetFloat(HPPOIBFGBPG, HEFEDADICAM);
				break;
			case EIMFJMODNPO.LOD1:
				GAJPFILOLGN.SetTexture(item, GJHBGBPJCLM, DisplaceTexture);
				GAJPFILOLGN.SetTexture(item, IJACKMFDBFD, NormalTexture);
				GAJPFILOLGN.SetFloat(PACEEGPLCGO, GPHLEGGDIHH);
				GAJPFILOLGN.SetFloat(PHANOLPJCIF, HEFEDADICAM);
				break;
			case EIMFJMODNPO.LOD2:
				GAJPFILOLGN.SetTexture(item, JAHBENBPGBM, DisplaceTexture);
				GAJPFILOLGN.SetTexture(item, OFFBIOADDEO, NormalTexture);
				GAJPFILOLGN.SetFloat(NEEMCKHDBNF, GPHLEGGDIHH);
				GAJPFILOLGN.SetFloat(FMLOFKEOGEC, HEFEDADICAM);
				break;
			}
		}
	}

	private void DMOOEJLCLCI(int MICLJJNHJEA)
	{
		int num = Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f));
		OHICCHALGOP = new Color[MICLJJNHJEA * num];
		int num2 = 1;
		int num3 = MICLJJNHJEA >> 1;
		for (int i = 0; i < num; i++)
		{
			int num4 = i * MICLJJNHJEA;
			int num5 = 0;
			int num6 = 2 * num2;
			for (int j = 0; j < num3; j++)
			{
				float num7 = 0f;
				for (int k = num5; k < num6; k += 2)
				{
					float f = (float)Math.PI * 2f * num7 * (float)num3 / (float)MICLJJNHJEA;
					float num8 = Mathf.Cos(f);
					float num9 = Mathf.Sin(f);
					OHICCHALGOP[num4 + k / 2] = new Color(num8, 0f - num9, 0f, 1f);
					OHICCHALGOP[num4 + k / 2 + num2] = new Color(0f - num8, num9, 0f, 1f);
					num7++;
				}
				num5 += 4 * num2;
				num6 = num5 + 2 * num2;
			}
			num3 >>= 1;
			num2 <<= 1;
		}
		JLAHJCNPOIE.SetPixels(OHICCHALGOP);
		JLAHJCNPOIE.Apply(updateMipmaps: false, makeNoLongerReadable: true);
	}

	private void GKCPKDIIFCN(int MICLJJNHJEA, int GLGBOPLBBCN)
	{
		GCOIBHGFMOC();
		HAMGGPAFDJM = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/Spectrum_GPU.compute");
		BEKGOMCDGNC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/ComputeFFT_GPU.compute");
		OGIBLIGLHON = HAMGGPAFDJM.FindKernel("SpectrumInitalize");
		MPJOKEKPPBD = HAMGGPAFDJM.FindKernel("SpectrumUpdate");
		JFAIDPDGFMP = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/ComputeNormal.shader");
		APOAGKJMBFH = new Material(JFAIDPDGFMP);
		JLAHJCNPOIE = new Texture2D(MICLJJNHJEA, Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f)), TextureFormat.RGBAFloat, mipChain: false, linear: true);
		AECPECABJCD = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		AECPECABJCD.enableRandomWrite = true;
		AECPECABJCD.Create();
		JJNGMINGAAP = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		JJNGMINGAAP.enableRandomWrite = true;
		JJNGMINGAAP.Create();
		CFCAFOMIAPM = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		CFCAFOMIAPM.enableRandomWrite = true;
		CFCAFOMIAPM.Create();
		MKBAIKJPMGA = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		MKBAIKJPMGA.enableRandomWrite = true;
		MKBAIKJPMGA.Create();
		NDILEMDCLFH = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
		NDILEMDCLFH.enableRandomWrite = true;
		NDILEMDCLFH.Create();
		EFMJIGEPEKN = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
		EFMJIGEPEKN.enableRandomWrite = true;
		EFMJIGEPEKN.Create();
		KGPLEJMOLAG = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.RGFloat);
		KGPLEJMOLAG.enableRandomWrite = true;
		KGPLEJMOLAG.Create();
		DisplaceTexture = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		DisplaceTexture.enableRandomWrite = true;
		DisplaceTexture.Create();
		NormalTexture = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
		NormalTexture.filterMode = FilterMode.Trilinear;
		NormalTexture.wrapMode = TextureWrapMode.Repeat;
		NormalTexture.useMipMap = true;
		NormalTexture.anisoLevel = GLGBOPLBBCN;
		DMOOEJLCLCI(MICLJJNHJEA);
		GMGOIDMFEID = true;
	}

	public void LCJFLABBBOJ(int MICLJJNHJEA, int GLGBOPLBBCN)
	{
		OLPDBEPCPPC CS_0024_003C_003E8__locals30 = new OLPDBEPCPPC();
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.size = MICLJJNHJEA;
		CS_0024_003C_003E8__locals30.anisoLevel = GLGBOPLBBCN;
		if (JABPLFNFMLK)
		{
			return;
		}
		GCOIBHGFMOC();
		GMGOIDMFEID = false;
		JABPLFNFMLK = true;
		CS_0024_003C_003E8__locals30.asyncTaskCount = 0;
		CS_0024_003C_003E8__locals30.initTaskFinish = false;
		if (HAMGGPAFDJM == null)
		{
			CS_0024_003C_003E8__locals30.asyncTaskCount++;
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/Spectrum_GPU.compute", (string path, UnityEngine.Object obj, object usedata) =>
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.HAMGGPAFDJM = obj as ComputeShader;
				CS_0024_003C_003E8__locals30.asyncTaskCount--;
				CS_0024_003C_003E8__locals30._003C_003E4__this.HIFGAOBJKNC(CS_0024_003C_003E8__locals30.asyncTaskCount, CS_0024_003C_003E8__locals30.initTaskFinish, CS_0024_003C_003E8__locals30.size, CS_0024_003C_003E8__locals30.anisoLevel);
			});
		}
		if (BEKGOMCDGNC == null)
		{
			CS_0024_003C_003E8__locals30.asyncTaskCount++;
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<ComputeShader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/ComputeFFT_GPU.compute", (string path, UnityEngine.Object obj, object usedata) =>
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.BEKGOMCDGNC = obj as ComputeShader;
				CS_0024_003C_003E8__locals30.asyncTaskCount--;
				CS_0024_003C_003E8__locals30._003C_003E4__this.HIFGAOBJKNC(CS_0024_003C_003E8__locals30.asyncTaskCount, CS_0024_003C_003E8__locals30.initTaskFinish, CS_0024_003C_003E8__locals30.size, CS_0024_003C_003E8__locals30.anisoLevel);
			});
		}
		if (JFAIDPDGFMP == null)
		{
			CS_0024_003C_003E8__locals30.asyncTaskCount++;
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Shader>("Assets/ShaderLab/GF2URP/WaterSystem/FFT/ComputeNormal.shader", (string path, UnityEngine.Object obj, object usedata) =>
			{
				CS_0024_003C_003E8__locals30._003C_003E4__this.JFAIDPDGFMP = obj as Shader;
				CS_0024_003C_003E8__locals30.asyncTaskCount--;
				CS_0024_003C_003E8__locals30._003C_003E4__this.HIFGAOBJKNC(CS_0024_003C_003E8__locals30.asyncTaskCount, CS_0024_003C_003E8__locals30.initTaskFinish, CS_0024_003C_003E8__locals30.size, CS_0024_003C_003E8__locals30.anisoLevel);
			});
		}
		CS_0024_003C_003E8__locals30.initTaskFinish = true;
	}

	public void FNPOIIJBIIL(EIMFJMODNPO HGFKHOKAHKO, int MICLJJNHJEA, int GLGBOPLBBCN, float GPHLEGGDIHH, float GFKKFFGNINE, float OMCOIIPHMKH, float BBLKLABGMPL, float CFABGGLCDGO, List<Material> PONDINGMCGP, Dictionary<ComputeShader, List<int>> CGFMKGMFJPP)
	{
		if (!GMGOIDMFEID || DisplaceTexture.width != MICLJJNHJEA || NormalTexture.anisoLevel != GLGBOPLBBCN)
		{
			GKCPKDIIFCN(MICLJJNHJEA, GLGBOPLBBCN);
		}
		if (Mathf.Abs(CAOFILNDBFK - GFKKFFGNINE) > 0.001f || Mathf.Abs(PEMLKELMDBI - OMCOIIPHMKH) > 0.01f || Mathf.Abs(KFEDFFFCKEC - BBLKLABGMPL) > 0.01f)
		{
			CAOFILNDBFK = GFKKFFGNINE;
			PEMLKELMDBI = OMCOIIPHMKH;
			KFEDFFFCKEC = BBLKLABGMPL;
			CCGEKALPOAB(MICLJJNHJEA, GPHLEGGDIHH, OMCOIIPHMKH, GFKKFFGNINE, BBLKLABGMPL);
		}
		GKABABJEHAO(MICLJJNHJEA, CFABGGLCDGO, BBLKLABGMPL);
		GCGBNPPMBHK(MICLJJNHJEA, GPHLEGGDIHH, OMCOIIPHMKH);
		int num = Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f)) - 4;
		int num2 = Mathf.RoundToInt(Mathf.Log(MICLJJNHJEA, 2f));
		foreach (Material item in PONDINGMCGP)
		{
			if (!(item == null))
			{
				PGHKBOPBFOE(HGFKHOKAHKO, num, GPHLEGGDIHH, num2, item);
			}
		}
		foreach (KeyValuePair<ComputeShader, List<int>> item2 in CGFMKGMFJPP)
		{
			if (!(item2.Key == null))
			{
				APHAGDLHFMP(HGFKHOKAHKO, num, GPHLEGGDIHH, num2, item2.Key, item2.Value);
			}
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public void GCOIBHGFMOC()
	{
		if (HAMGGPAFDJM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HAMGGPAFDJM);
			HAMGGPAFDJM = null;
		}
		if (BEKGOMCDGNC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BEKGOMCDGNC);
			BEKGOMCDGNC = null;
		}
		if (JFAIDPDGFMP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(JFAIDPDGFMP);
			JFAIDPDGFMP = null;
		}
		FBLGOECNBDG.OHPHKOCAHFB(JLAHJCNPOIE, APOAGKJMBFH);
		FBLGOECNBDG.NJPMBDONFMB(AECPECABJCD, JJNGMINGAAP, CFCAFOMIAPM, MKBAIKJPMGA, NDILEMDCLFH, EFMJIGEPEKN, KGPLEJMOLAG, DisplaceTexture, NormalTexture);
		CAOFILNDBFK = -1f;
		PEMLKELMDBI = -1f;
		KFEDFFFCKEC = -1f;
		GMGOIDMFEID = false;
		JABPLFNFMLK = false;
	}

	private void GKABABJEHAO(int MICLJJNHJEA, float CFABGGLCDGO, float BBLKLABGMPL)
	{
		if (!(HAMGGPAFDJM == null))
		{
			Graphics.SetRenderTarget(JJNGMINGAAP);
			HAMGGPAFDJM.SetFloat("time", CFABGGLCDGO);
			HAMGGPAFDJM.SetTexture(MPJOKEKPPBD, "init0", AECPECABJCD);
			HAMGGPAFDJM.SetTexture(MPJOKEKPPBD, "resultHeight", JJNGMINGAAP);
			HAMGGPAFDJM.SetTexture(MPJOKEKPPBD, "resultDisplaceX", CFCAFOMIAPM);
			HAMGGPAFDJM.SetTexture(MPJOKEKPPBD, "resultDisplaceZ", MKBAIKJPMGA);
			HAMGGPAFDJM.Dispatch(MPJOKEKPPBD, MICLJJNHJEA / 8, MICLJJNHJEA / 8, 1);
		}
	}
}
