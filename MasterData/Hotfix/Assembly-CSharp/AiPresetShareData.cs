using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using LogEngine;

[Serializable]
public class AiPresetShareData
{
	public const string Head = "APC:";

	public const byte CurrentVersion = 2;

	public byte Version;

	public byte[] Data;

	[NonSerialized]
	private FPPKIEHPIGK _formatter;

	public string JGHJPHAPLFG()
	{
		int num = Data?.Length ?? 0;
		byte[] array = new byte[1 + num];
		array[0] = Version;
		for (int i = 0; i < num; i++)
		{
			array[1 + i] = Data[i];
		}
		return "APC:" + Convert.ToBase64String(array);
	}

	public static bool DBDMEMKMPNB(string FCMKJABEDAA)
	{
		if (FCMKJABEDAA.Length % 4 != 0)
		{
			return false;
		}
		if (!new Regex("^[a-zA-Z0-9+/]*={0,2}$").IsMatch(FCMKJABEDAA))
		{
			return false;
		}
		return true;
	}

	public static void MLMGJKIELBH(string DKMPBDOFJNA)
	{
		LoggerHelper.Error("[火控预设分享码]" + DKMPBDOFJNA);
	}

	public uint LDIAODDCMCN()
	{
		if (Data == null || _formatter == null)
		{
			return 0u;
		}
		return _formatter.LDIAODDCMCN(Data);
	}

	public uint FKMMFJLPCFD()
	{
		if (Data == null || _formatter == null)
		{
			return 0u;
		}
		return (uint)(_formatter.JFEMOLAGPKP(Data) / 10);
	}

	public uint MLDAFJNLOII()
	{
		if (Data == null || _formatter == null)
		{
			return 0u;
		}
		return _formatter.MLDAFJNLOII(Data);
	}

	public AiPresetShareData(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND, uint IGCJNJFJMDD, uint OCHCAIHNBBF, KBKDCPKCMCA GCEOMCCEHII)
	{
		LPGHBBNLIFA(GLMHFKJLMDP, MIGNINMBJFH, FGJIMDMJBCA, ALIOJGHMKND, IGCJNJFJMDD, OCHCAIHNBBF, GCEOMCCEHII);
	}

	public static AiPresetShareData AHJJMDCPBHD(string NFOBLNLKADE)
	{
		try
		{
			if (NFOBLNLKADE.StartsWith("APC:"))
			{
				NFOBLNLKADE = NFOBLNLKADE.Substring("APC:".Length, NFOBLNLKADE.Length - "APC:".Length);
			}
			if (!DBDMEMKMPNB(NFOBLNLKADE))
			{
				return null;
			}
			byte[] array = Convert.FromBase64String(NFOBLNLKADE);
			if (array.Length < 6)
			{
				return null;
			}
			AiPresetShareData aiPresetShareData = new AiPresetShareData();
			aiPresetShareData.Version = array[0];
			aiPresetShareData._formatter = LINLDOJBOCI(aiPresetShareData.Version);
			aiPresetShareData.Data = new byte[array.Length - 1];
			for (int i = 0; i < array.Length - 2; i++)
			{
				aiPresetShareData.Data[i] = array[1 + i];
			}
			return aiPresetShareData;
		}
		catch (Exception ex)
		{
			MLMGJKIELBH(ex.ToString());
		}
		return null;
	}

	public uint GDDIBLBPLFH()
	{
		if (Data == null || _formatter == null)
		{
			return 0u;
		}
		return (uint)(_formatter.JFEMOLAGPKP(Data) % 10);
	}

	public List<MLMMPABNOGP> NEPJFFCNCHM()
	{
		if (Data == null || _formatter == null)
		{
			return new List<MLMMPABNOGP>();
		}
		return _formatter.FDDGLFNJIBK(Data);
	}

	public IICHMKNFKGC BBNCHMHMMHK()
	{
		IICHMKNFKGC iICHMKNFKGC = new IICHMKNFKGC();
		uint iMBDBDFDNLH = FKMMFJLPCFD();
		uint num = GDDIBLBPLFH();
		iICHMKNFKGC.NJANGIBCLGM(iMBDBDFDNLH);
		iICHMKNFKGC.GICFFNFJKCM(num);
		List<MLMMPABNOGP> list = NEPJFFCNCHM();
		KBKDCPKCMCA kBKDCPKCMCA = new KBKDCPKCMCA();
		foreach (MLMMPABNOGP item in list)
		{
			kBKDCPKCMCA.PCADMFCELAG.Add(item);
		}
		iICHMKNFKGC.EOGOGNBFFAG.Add(num, kBKDCPKCMCA);
		return iICHMKNFKGC;
	}

	public Dictionary<uint, int> BFKCIPPMKPA()
	{
		if (Data == null || _formatter == null)
		{
			return new Dictionary<uint, int>();
		}
		return _formatter.DIPKFPOAKJL(Data);
	}

	public AiPresetShareData(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND, IICHMKNFKGC AIHIBIFENJL)
	{
		uint num = AIHIBIFENJL.GDDIBLBPLFH();
		LPGHBBNLIFA(GLMHFKJLMDP, MIGNINMBJFH, FGJIMDMJBCA, ALIOJGHMKND, AIHIBIFENJL.FKMMFJLPCFD(), num, AIHIBIFENJL.EOGOGNBFFAG[num]);
	}

	private AiPresetShareData()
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

	public List<uint> FBNJHBCLCKI()
	{
		if (Data == null || _formatter == null)
		{
			return new List<uint>();
		}
		return _formatter.GHPEODIDHAF(Data);
	}

	public static bool ALMGDCMEHJC(string CLPIBAHMDDP)
	{
		if (string.IsNullOrEmpty(CLPIBAHMDDP))
		{
			return false;
		}
		if (!CLPIBAHMDDP.StartsWith("APC:"))
		{
			return false;
		}
		if (!DBDMEMKMPNB(CLPIBAHMDDP.Substring("APC:".Length, CLPIBAHMDDP.Length - "APC:".Length)))
		{
			return false;
		}
		return true;
	}

	private void LPGHBBNLIFA(uint GLMHFKJLMDP, uint MIGNINMBJFH, List<uint> FGJIMDMJBCA, Dictionary<uint, int> ALIOJGHMKND, uint IGCJNJFJMDD, uint OCHCAIHNBBF, KBKDCPKCMCA GCEOMCCEHII)
	{
		_formatter = LINLDOJBOCI(2);
		Version = _formatter.IAFJDOGNNLM;
		List<byte> DMLAAAJAFLL = new List<byte>(8);
		_formatter.PJBKOJGDLMI(GLMHFKJLMDP, MIGNINMBJFH, ref DMLAAAJAFLL);
		_formatter.PKBKGFGNFBL(AGFLMOJPJHF.Talents, FGJIMDMJBCA, ref DMLAAAJAFLL);
		_formatter.PKBKGFGNFBL(AGFLMOJPJHF.TalentLv, ALIOJGHMKND, ref DMLAAAJAFLL);
		_formatter.PKBKGFGNFBL(AGFLMOJPJHF.Setting, IGCJNJFJMDD * 10 + OCHCAIHNBBF, ref DMLAAAJAFLL);
		_formatter.PKBKGFGNFBL(AGFLMOJPJHF.PresetList, GCEOMCCEHII?.PCADMFCELAG, ref DMLAAAJAFLL);
		_formatter = null;
		Data = DMLAAAJAFLL.ToArray();
	}

	private static FPPKIEHPIGK LINLDOJBOCI(byte CIKJEHLNBCI)
	{
		switch (CIKJEHLNBCI)
		{
		case 1:
			return new CBGDCPAEKOF();
		case 2:
			return new FCFPFNKEFEN();
		default:
			MLMGJKIELBH("未知数据版本！");
			return null;
		}
	}
}
