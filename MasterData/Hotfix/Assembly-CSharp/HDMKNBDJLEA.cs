using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class HDMKNBDJLEA
{
	private Texture2D MLAFELGFMFC;

	private Color[] EEEINIFKGDA;

	private int FAMOEBKFMIF;

	private int EIHNINPMFAJ;

	[CompilerGenerated]
	private float GIIIAKKGFPM__BackingField;

	[CompilerGenerated]
	private float KCMPJNHJGCP__BackingField;

	[CompilerGenerated]
	private float DCKLFFMHAGH__BackingField;

	[CompilerGenerated]
	private KAFKEDNIIGK IKOFLALIONK__BackingField;

	[CompilerGenerated]
	private bool OLAKIHIGOCJ__BackingField;

	public Texture2D IOLKFCPJKBE => MLAFELGFMFC;

	public float OFEPNCOODLA
	{
		[CompilerGenerated]
		get
		{
			return GIIIAKKGFPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIIIAKKGFPM__BackingField = value;
		}
	}

	public float HOHILKCMJKE
	{
		[CompilerGenerated]
		get
		{
			return KCMPJNHJGCP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCMPJNHJGCP__BackingField = value;
		}
	}

	public float KAAKMIPNOMO
	{
		[CompilerGenerated]
		get
		{
			return DCKLFFMHAGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCKLFFMHAGH__BackingField = value;
		}
	}

	public KAFKEDNIIGK AKFJJPOBKKG
	{
		[CompilerGenerated]
		get
		{
			return IKOFLALIONK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKOFLALIONK__BackingField = value;
		}
	}

	public bool HPCGEEKDIEM
	{
		[CompilerGenerated]
		get
		{
			return OLAKIHIGOCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLAKIHIGOCJ__BackingField = value;
		}
	}

	public bool OCPEBBECCNE
	{
		get
		{
			if (MLAFELGFMFC != null)
			{
				return MLAFELGFMFC.filterMode == FilterMode.Point;
			}
			return false;
		}
	}

	public long IOMDHEMBFKO => ((EEEINIFKGDA != null) ? EEEINIFKGDA.LongLength : 0) * 16;

	public long AJMEIBBMIDA
	{
		get
		{
			if (!(MLAFELGFMFC != null))
			{
				return 0L;
			}
			return (long)FAMOEBKFMIF * (long)EIHNINPMFAJ * ((MLAFELGFMFC.format == TextureFormat.RGBAHalf) ? 8 : 4);
		}
	}

	public HDMKNBDJLEA()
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

	public static Vector2 NGBLNLGPNLH(Vector2Int CKEMGEALLMA, float KFGMKBJHBGB, float NECKPKCEBJM, int PCLNDLHAMKN)
	{
		float num = (float)PCLNDLHAMKN + 2f;
		return new Vector2(((float)CKEMGEALLMA.x + 1f + KFGMKBJHBGB) / num, ((float)CKEMGEALLMA.y + 1f + NECKPKCEBJM) / num);
	}

	public void FDCHEKJPFDJ(HDCMBAPDCGE IMJEPJKHLDA)
	{
		if (MLAFELGFMFC == null)
		{
			return;
		}
		KAFKEDNIIGK aFCNNBHAJKO = IMJEPJKHLDA.AFCNNBHAJKO;
		OKINAGCOKEO pJAICFJAHNK = IMJEPJKHLDA.PJAICFJAHNK;
		float num = (OFEPNCOODLA = IMJEPJKHLDA.CFEIHMNHGGE);
		HOHILKCMJKE = (float)aFCNNBHAJKO.BIOCKGJNEOP;
		HPCGEEKDIEM = IMJEPJKHLDA.BMGAJGFHLBE;
		int num2 = 0;
		for (int i = 0; i < EIHNINPMFAJ; i++)
		{
			for (int j = 0; j < FAMOEBKFMIF; j++)
			{
				double num3 = aFCNNBHAJKO.AONBOMAEOHM + ((double)j + 0.5) * aFCNNBHAJKO.BIOCKGJNEOP;
				double num4 = aFCNNBHAJKO.GBOCHNIMIFF + ((double)i + 0.5) * aFCNNBHAJKO.BIOCKGJNEOP;
				Vector3 vector = pJAICFJAHNK.KEEEHFNDALF + pJAICFJAHNK.IJJEHCKPCJO.normalized * (float)num3 + pJAICFJAHNK.POFGIHJHKGH.normalized * (float)num4;
				Vector2 oPADFCOKLIM = new Vector2(vector.x, vector.z);
				float num5 = CMCKAHEHGLF.NNANHFAGKBI(IMJEPJKHLDA.JOCLPKEJGPM, IMJEPJKHLDA.DNHMMHMJGLB, oPADFCOKLIM, num);
				float num6 = (HPCGEEKDIEM ? num5 : CMCKAHEHGLF.NNANHFAGKBI(IMJEPJKHLDA.IEELGIJIDAL, IMJEPJKHLDA.PEBLKFCFNKM, oPADFCOKLIM, num));
				EEEINIFKGDA[num2++] = new Color(0.5f - num5 / (2f * num), 0.5f - num6 / (2f * num), (num5 < 0f) ? 1f : 0f, (num6 < 0f) ? 1f : 0f);
			}
		}
		MLAFELGFMFC.SetPixels(EEEINIFKGDA);
		MLAFELGFMFC.Apply(updateMipmaps: false, makeNoLongerReadable: false);
	}

	public bool PALIFCKHMGC(KAFKEDNIIGK AFCNNBHAJKO, FilterMode MJOJBJIMBME, string LFICKPNJKMG)
	{
		int fGCMPAFPBJP = AFCNNBHAJKO.FGCMPAFPBJP;
		int kLCPEBDGJAM = AFCNNBHAJKO.KLCPEBDGJAM;
		int num;
		if (!(MLAFELGFMFC == null) && fGCMPAFPBJP == FAMOEBKFMIF)
		{
			num = ((kLCPEBDGJAM != EIHNINPMFAJ) ? 1 : 0);
			if (num == 0)
			{
				goto IL_00c3;
			}
		}
		else
		{
			num = 1;
		}
		GCOIBHGFMOC();
		TextureFormat textureFormat = (SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf) ? TextureFormat.RGBAHalf : TextureFormat.RGBA32);
		KAAKMIPNOMO = ((textureFormat == TextureFormat.RGBAHalf) ? 0.001f : (1f / 255f));
		MLAFELGFMFC = new Texture2D(fGCMPAFPBJP, kLCPEBDGJAM, textureFormat, mipChain: false, linear: true);
		MLAFELGFMFC.name = LFICKPNJKMG;
		MLAFELGFMFC.hideFlags = HideFlags.HideAndDontSave;
		MLAFELGFMFC.wrapMode = TextureWrapMode.Clamp;
		MLAFELGFMFC.anisoLevel = 0;
		EEEINIFKGDA = new Color[fGCMPAFPBJP * kLCPEBDGJAM];
		EIHNINPMFAJ = kLCPEBDGJAM;
		FAMOEBKFMIF = fGCMPAFPBJP;
		goto IL_00c3;
		IL_00c3:
		MLAFELGFMFC.filterMode = MJOJBJIMBME;
		AKFJJPOBKKG = AFCNNBHAJKO;
		return (byte)num != 0;
	}

	public void GCOIBHGFMOC()
	{
		if (MLAFELGFMFC != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(MLAFELGFMFC);
			}
			else
			{
				Object.DestroyImmediate(MLAFELGFMFC);
			}
		}
		MLAFELGFMFC = null;
		EEEINIFKGDA = null;
		FAMOEBKFMIF = 0;
		EIHNINPMFAJ = 0;
		OFEPNCOODLA = 0f;
		HPCGEEKDIEM = false;
	}
}
