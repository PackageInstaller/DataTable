using System;
using System.IO;
using LogEngine;
using UnityEngine;

public static class ILPLBPGGMIP
{
	private static bool HGDMAFBJOGM;

	private static string NFGMCLFCKGI;

	public static bool JEKKLONAJKK
	{
		get
		{
			return HGDMAFBJOGM;
		}
		set
		{
			if (HGDMAFBJOGM != value)
			{
				HGDMAFBJOGM = value;
				if (!value)
				{
					NFGMCLFCKGI = null;
				}
			}
		}
	}

	private static float NDNFAOLKGEG(NOIBENINIII AGFOOEIJDHF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	private static void EGIPPINICBN(string ODKPJDPIGOE)
	{
		LoggerHelper.Info(ODKPJDPIGOE);
		try
		{
			if (NFGMCLFCKGI == null)
			{
				string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "LocalCache", "Log"));
				Directory.CreateDirectory(fullPath);
				NFGMCLFCKGI = Path.Combine(fullPath, "TurnTrace_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
				File.AppendAllText(NFGMCLFCKGI, "# TurnTrace f=帧号 uid=实例 类型 tag 数据;段内实测转角=同段 seg.end.yaw - seg.start.yaw\n");
			}
			File.AppendAllText(NFGMCLFCKGI, ODKPJDPIGOE + "\n");
		}
		catch (Exception)
		{
		}
	}

	public static void ICDONPOAKBI(NOIBENINIII AGFOOEIJDHF, float FPNDPJKLOFN, float MKLGCENPBKL)
	{
		if (HGDMAFBJOGM && AGFOOEIJDHF != null)
		{
			EGIPPINICBN(MHNDHHHNDFB(AGFOOEIJDHF, "seg.start") + " step=" + FPNDPJKLOFN.ToString("F1") + " dur=" + MKLGCENPBKL.ToString("F3") + " yaw=" + NDNFAOLKGEG(AGFOOEIJDHF).ToString("F1"));
		}
	}

	public static void FMBCMGAKBJF(NOIBENINIII AGFOOEIJDHF)
	{
		if (HGDMAFBJOGM && AGFOOEIJDHF != null)
		{
			EGIPPINICBN(MHNDHHHNDFB(AGFOOEIJDHF, "seg.end") + " yaw=" + NDNFAOLKGEG(AGFOOEIJDHF).ToString("F1"));
		}
	}

	public static void BIJDNGKHKAP(NOIBENINIII AGFOOEIJDHF, float DCNALOKMJLP)
	{
		if (HGDMAFBJOGM && AGFOOEIJDHF != null)
		{
			EGIPPINICBN(MHNDHHHNDFB(AGFOOEIJDHF, "follow") + " d=" + DCNALOKMJLP.ToString("F1") + " yaw=" + NDNFAOLKGEG(AGFOOEIJDHF).ToString("F1"));
		}
	}

	private static string MHNDHHHNDFB(NOIBENINIII AGFOOEIJDHF, string LCHEENAAGGA)
	{
		return string.Concat("[TurnTrace] f=", Time.frameCount, " uid=", AGFOOEIJDHF.DECAHODEMEC, " ", AGFOOEIJDHF.EOOGFICNNAN, " ", LCHEENAAGGA);
	}
}
