using System.Collections.Generic;
using UnityEngine;

public class DFJHJOBDKGP : OOMBNALJGFA
{
	private class APHNPBPOBDI
	{
		public uint AEBGIGLHENM;

		public Vector3 FEKDAKHIIKK;

		public float NMEHGNHLPBL;

		public float BHGCPHFHKJO;

		public APHNPBPOBDI()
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

	private readonly Dictionary<uint, APHNPBPOBDI> PALIEIAEIJH = new Dictionary<uint, APHNPBPOBDI>();

	private readonly float KBGPHFELAPG = 10f;

	private readonly float IGLHMKJAJIH = 0.05f;

	private readonly List<uint> DFPHHJBIDFD = new List<uint>();

	public void BFIPENGKPCL(uint MDGKPNMCALN, Vector3 OPADFCOKLIM, float PJCELGCOEBE = 1f)
	{
		if (PALIEIAEIJH.ContainsKey(MDGKPNMCALN))
		{
			APHNPBPOBDI aPHNPBPOBDI = PALIEIAEIJH.get_Item(MDGKPNMCALN);
			aPHNPBPOBDI.FEKDAKHIIKK = OPADFCOKLIM;
			aPHNPBPOBDI.NMEHGNHLPBL = OMHIICNDGBA.FJGEBJEBPJG;
			aPHNPBPOBDI.BHGCPHFHKJO = Mathf.Min(1f, PJCELGCOEBE);
		}
		else
		{
			PALIEIAEIJH.set_Item(MDGKPNMCALN, new APHNPBPOBDI
			{
				AEBGIGLHENM = MDGKPNMCALN,
				FEKDAKHIIKK = OPADFCOKLIM,
				NMEHGNHLPBL = OMHIICNDGBA.FJGEBJEBPJG,
				BHGCPHFHKJO = PJCELGCOEBE
			});
		}
	}

	public void IIEPGKCMAEI(uint MDGKPNMCALN)
	{
		if (PALIEIAEIJH.ContainsKey(MDGKPNMCALN))
		{
			PALIEIAEIJH.Remove(MDGKPNMCALN);
		}
	}

	public Vector3? OJFNNEMKLAM(uint MDGKPNMCALN)
	{
		if (PALIEIAEIJH.ContainsKey(MDGKPNMCALN))
		{
			return PALIEIAEIJH.get_Item(MDGKPNMCALN).FEKDAKHIIKK;
		}
		return null;
	}

	public void NJLKNHJOJIF(AGGEBKLHHBE OCFPBMHKNFO, EFNJNPDBIBH DMLAAAJAFLL, float PHLIBECGKMO)
	{
		if (PALIEIAEIJH.Count == 0)
		{
			return;
		}
		float num = OMHIICNDGBA.FJGEBJEBPJG;
		DFPHHJBIDFD.Clear();
		foreach (KeyValuePair<uint, APHNPBPOBDI> item in PALIEIAEIJH)
		{
			APHNPBPOBDI value = item.Value;
			float num2 = num - value.NMEHGNHLPBL;
			value.BHGCPHFHKJO -= IGLHMKJAJIH * PHLIBECGKMO;
			if (value.BHGCPHFHKJO <= 0f || num2 > KBGPHFELAPG)
			{
				DFPHHJBIDFD.Add(item.Key);
			}
		}
		foreach (uint item2 in DFPHHJBIDFD)
		{
			PALIEIAEIJH.Remove(item2);
		}
	}

	public List<uint> MCICCJHKMKE()
	{
		return new List<uint>(PALIEIAEIJH.Keys);
	}

	public DFJHJOBDKGP(float NFGAIFOHGFO = 10f)
	{
		KBGPHFELAPG = NFGAIFOHGFO;
	}

	public void NIJCKENBIHJ()
	{
		PALIEIAEIJH.Clear();
	}
}
