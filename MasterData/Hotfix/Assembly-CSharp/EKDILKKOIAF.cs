using UnityEngine;
using UnityEngine.Rendering;

public class EKDILKKOIAF
{
	public class NPNMDOGPJKC
	{
		public int HBGMFPIEBEO;

		public int EIDIBPDDAPG;

		public NPNMDOGPJKC()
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

	private string MKADLNDJOKH = "Assets/ShaderLab/GF2URP/WaterSystem/KW_GaussianBlur.shader";

	private const int JJMJKDCFEAJ = 8;

	public Material LMBICCJCPKH;

	public RenderTexture[] KBCPNLOGFNK = new RenderTexture[8];

	public RenderTexture[] HEMIJEOLLGN = new RenderTexture[8];

	public NPNMDOGPJKC[] CHNGBPBIKGJ = new NPNMDOGPJKC[8];

	public void FPMFNIFLCJH(float PKPIDBBFIGI, RenderTexture CHPGNIOOKNI, RenderTexture FGPMAENBCIF)
	{
		if (LMBICCJCPKH == null)
		{
			LMBICCJCPKH = FBLGOECNBDG.GKGLLNJPEDM(MKADLNDJOKH);
		}
		RenderTexture renderTexture = null;
		float num = Mathf.Log(Mathf.Max(FGPMAENBCIF.width, FGPMAENBCIF.height), 2f) + PKPIDBBFIGI - 8f;
		int num2 = (int)num;
		int num3 = Mathf.Clamp(num2, 1, 8);
		LMBICCJCPKH.SetFloat("_SampleScale", 0.5f + num - (float)num2);
		LMBICCJCPKH.SetFloat("_SampleScale", 0.5f + num - (float)num2);
		int num4 = FGPMAENBCIF.width;
		int num5 = FGPMAENBCIF.height;
		for (int i = 0; i < num3; i++)
		{
			KBCPNLOGFNK[i] = FBLGOECNBDG.JLCBMPAIHCJ(KBCPNLOGFNK[i], num4, num5, 0, CHPGNIOOKNI.format);
			CHNGBPBIKGJ[i] = new NPNMDOGPJKC
			{
				HBGMFPIEBEO = num4,
				EIDIBPDDAPG = num5
			};
			RenderTexture dest = ((num3 == 1) ? FGPMAENBCIF : KBCPNLOGFNK[i]);
			Graphics.Blit((i == 0) ? CHPGNIOOKNI : renderTexture, dest, LMBICCJCPKH, 0);
			num4 /= 2;
			num5 /= 2;
			renderTexture = KBCPNLOGFNK[i];
		}
		for (int num6 = num3 - 2; num6 >= 0; num6--)
		{
			NPNMDOGPJKC nPNMDOGPJKC = CHNGBPBIKGJ[num6];
			HEMIJEOLLGN[num6] = FBLGOECNBDG.JLCBMPAIHCJ(HEMIJEOLLGN[num6], nPNMDOGPJKC.HBGMFPIEBEO, nPNMDOGPJKC.EIDIBPDDAPG, 0, CHPGNIOOKNI.format);
			Graphics.Blit(renderTexture, (num6 == 0) ? FGPMAENBCIF : HEMIJEOLLGN[num6], LMBICCJCPKH, 1);
			renderTexture = HEMIJEOLLGN[num6];
		}
	}

	public void GCOIBHGFMOC()
	{
		for (int i = 0; i < 8; i++)
		{
			if (KBCPNLOGFNK[i] != null)
			{
				KBCPNLOGFNK[i].Release();
			}
			if (HEMIJEOLLGN[i] != null)
			{
				HEMIJEOLLGN[i].Release();
			}
		}
		FBLGOECNBDG.NCEJJOPECAA(LMBICCJCPKH);
	}

	public void FPMFNIFLCJH(float PKPIDBBFIGI, FBLGOECNBDG.AJCBCAJMDHC CHPGNIOOKNI, FBLGOECNBDG.AJCBCAJMDHC FGPMAENBCIF, CommandBuffer FJIJPJEHALB)
	{
		if (LMBICCJCPKH == null || LMBICCJCPKH.shader.name == "Hidden/InternalErrorShader")
		{
			LMBICCJCPKH = FBLGOECNBDG.GKGLLNJPEDM(MKADLNDJOKH);
		}
		FBLGOECNBDG.AJCBCAJMDHC aJCBCAJMDHC = null;
		float num = Mathf.Log(Mathf.Max(FGPMAENBCIF.PIJAIFNMPPK.width, FGPMAENBCIF.PIJAIFNMPPK.height), 2f) + PKPIDBBFIGI - 8f;
		int num2 = (int)num;
		int num3 = Mathf.Clamp(num2, 1, 8);
		LMBICCJCPKH.SetFloat("_SampleScale", 0.5f + num - (float)num2);
		int num4 = FGPMAENBCIF.PIJAIFNMPPK.width;
		int num5 = FGPMAENBCIF.PIJAIFNMPPK.height;
		FBLGOECNBDG.AJCBCAJMDHC[] array = new FBLGOECNBDG.AJCBCAJMDHC[8];
		FBLGOECNBDG.AJCBCAJMDHC[] array2 = new FBLGOECNBDG.AJCBCAJMDHC[8];
		for (int i = 0; i < num3; i++)
		{
			array[i] = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "_blurPassDown" + i, num4, num5, 0, CHPGNIOOKNI.PIJAIFNMPPK.colorFormat);
			CHNGBPBIKGJ[i] = new NPNMDOGPJKC
			{
				HBGMFPIEBEO = num4,
				EIDIBPDDAPG = num5
			};
			FBLGOECNBDG.AJCBCAJMDHC aJCBCAJMDHC2 = ((num3 == 1) ? FGPMAENBCIF : array[i]);
			FJIJPJEHALB.Blit((i == 0) ? CHPGNIOOKNI.MNNBGKPBAKA : aJCBCAJMDHC.MNNBGKPBAKA, aJCBCAJMDHC2.MNNBGKPBAKA, LMBICCJCPKH, 0);
			num4 /= 2;
			num5 /= 2;
			aJCBCAJMDHC = array[i];
		}
		for (int num6 = num3 - 2; num6 >= 0; num6--)
		{
			NPNMDOGPJKC nPNMDOGPJKC = CHNGBPBIKGJ[num6];
			array2[num6] = new FBLGOECNBDG.AJCBCAJMDHC(FJIJPJEHALB, "_blurPassUp" + num6, nPNMDOGPJKC.HBGMFPIEBEO, nPNMDOGPJKC.EIDIBPDDAPG, 0, CHPGNIOOKNI.PIJAIFNMPPK.colorFormat);
			FJIJPJEHALB.Blit(aJCBCAJMDHC.MNNBGKPBAKA, (num6 == 0) ? FGPMAENBCIF.MNNBGKPBAKA : array2[num6].MNNBGKPBAKA, LMBICCJCPKH, 1);
			aJCBCAJMDHC = array2[num6];
		}
		FBLGOECNBDG.AJCBCAJMDHC[] array3 = array;
		foreach (FBLGOECNBDG.AJCBCAJMDHC aJCBCAJMDHC3 in array3)
		{
			if (aJCBCAJMDHC3 != null)
			{
				FJIJPJEHALB.ReleaseTemporaryRT(aJCBCAJMDHC3.IHCHOJFOAAJ);
			}
		}
		array3 = array2;
		foreach (FBLGOECNBDG.AJCBCAJMDHC aJCBCAJMDHC4 in array3)
		{
			if (aJCBCAJMDHC4 != null)
			{
				FJIJPJEHALB.ReleaseTemporaryRT(aJCBCAJMDHC4.IHCHOJFOAAJ);
			}
		}
	}

	public void FPMFNIFLCJH(float PKPIDBBFIGI, RenderTexture CHPGNIOOKNI, RenderTexture FGPMAENBCIF, CommandBuffer PJOEPJLIBJB)
	{
		if (LMBICCJCPKH == null)
		{
			LMBICCJCPKH = FBLGOECNBDG.GKGLLNJPEDM(MKADLNDJOKH);
		}
		RenderTexture renderTexture = null;
		float num = Mathf.Log(Mathf.Max(FGPMAENBCIF.width, FGPMAENBCIF.height), 2f) + PKPIDBBFIGI - 8f;
		int num2 = (int)num;
		int num3 = Mathf.Clamp(num2, 1, 8);
		LMBICCJCPKH.SetFloat("_SampleScale", 0.5f + num - (float)num2);
		PJOEPJLIBJB.SetGlobalFloat("_SampleScale", 0.5f + num - (float)num2);
		int num4 = FGPMAENBCIF.width;
		int num5 = FGPMAENBCIF.height;
		for (int i = 0; i < num3; i++)
		{
			KBCPNLOGFNK[i] = FBLGOECNBDG.JLCBMPAIHCJ(KBCPNLOGFNK[i], num4, num5, 0, CHPGNIOOKNI.format);
			CHNGBPBIKGJ[i] = new NPNMDOGPJKC
			{
				HBGMFPIEBEO = num4,
				EIDIBPDDAPG = num5
			};
			RenderTexture renderTexture2 = ((num3 == 1) ? FGPMAENBCIF : KBCPNLOGFNK[i]);
			PJOEPJLIBJB.Blit((i == 0) ? CHPGNIOOKNI : renderTexture, renderTexture2, LMBICCJCPKH, 0);
			num4 /= 2;
			num5 /= 2;
			renderTexture = KBCPNLOGFNK[i];
		}
		for (int num6 = num3 - 2; num6 >= 0; num6--)
		{
			NPNMDOGPJKC nPNMDOGPJKC = CHNGBPBIKGJ[num6];
			HEMIJEOLLGN[num6] = FBLGOECNBDG.JLCBMPAIHCJ(HEMIJEOLLGN[num6], nPNMDOGPJKC.HBGMFPIEBEO, nPNMDOGPJKC.EIDIBPDDAPG, 0, CHPGNIOOKNI.format);
			PJOEPJLIBJB.Blit(renderTexture, (num6 == 0) ? FGPMAENBCIF : HEMIJEOLLGN[num6], LMBICCJCPKH, 1);
			renderTexture = HEMIJEOLLGN[num6];
		}
	}
}
