using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public class NGBJJIPCBBJ
{
	private APNHOPGJGHN.JPCMFKCJLAO PLLNDCFCOHF;

	private RSACryptoServiceProvider IIMGDCPENFA;

	private SHA1 IMPNEJNNELJ;

	private byte[] IMFDHEGEOLN(ref string KFOGJENMMGB)
	{
		byte[] array = PLLNDCFCOHF(ref KFOGJENMMGB);
		if (array == null)
		{
			return null;
		}
		if (array.Length < 128)
		{
			throw new InvalidProgramException(KFOGJENMMGB + " length less than 128!");
		}
		byte[] array2 = new byte[128];
		byte[] array3 = new byte[array.Length - 128];
		Array.Copy(array, array2, 128);
		Array.Copy(array, 128, array3, 0, array3.Length);
		if (!IIMGDCPENFA.VerifyData(array3, IMPNEJNNELJ, array2))
		{
			throw new InvalidProgramException(KFOGJENMMGB + " has invalid signature!");
		}
		return array3;
	}

	[SpecialName]
	public static APNHOPGJGHN.JPCMFKCJLAO MEKONCAOKFG(NGBJJIPCBBJ IIMOIGFBJOJ)
	{
		return IIMOIGFBJOJ.IMFDHEGEOLN;
	}

	public NGBJJIPCBBJ(string AICBLHKPHJC, APNHOPGJGHN.JPCMFKCJLAO PKIDNMFEDKI)
	{
		IIMGDCPENFA = new RSACryptoServiceProvider();
		IIMGDCPENFA.ImportCspBlob(Convert.FromBase64String(AICBLHKPHJC));
		IMPNEJNNELJ = new SHA1CryptoServiceProvider();
		PLLNDCFCOHF = PKIDNMFEDKI;
	}
}
