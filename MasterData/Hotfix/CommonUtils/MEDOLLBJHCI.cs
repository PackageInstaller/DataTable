using System;

public class MEDOLLBJHCI
{
	public MEDOLLBJHCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static void CINCEPAENNM(IPINJDMLBOM LBAGFFMFJLC, string PKLHFIOPPGF)
	{
		string[] array = PKLHFIOPPGF.Split('⇨');
		JBNPHEGFHAN jBNPHEGFHAN = new JBNPHEGFHAN();
		jBNPHEGFHAN.DHPLDEPBNAE = array[0];
		array = array[1].Split(' ');
		jBNPHEGFHAN.MGBABOEPEIH = array[0];
		string[] pJCCNIHFCHC = array[1].Substring(0, array[1].IndexOf("::", StringComparison.Ordinal)).Split('/');
		array = array[1].Split(new string[1] { "::" }, StringSplitOptions.RemoveEmptyEntries);
		array = array[1].Split('(');
		jBNPHEGFHAN.EEAABNAGLBH = array[0];
		array = array[1].TrimEnd(')').Split(',');
		jBNPHEGFHAN.PAOBFMOHOAO = array;
		LBAGFFMFJLC.AEDKIOKMBBH(pJCCNIHFCHC).EMJEPGKGGCF(jBNPHEGFHAN);
	}
}
