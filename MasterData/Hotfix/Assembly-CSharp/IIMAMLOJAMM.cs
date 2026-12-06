using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class IIMAMLOJAMM
{
	private uint BBADBPKMNDA;

	private IACEPOAHJEE DDBKPCHLJDC;

	private List<JCHMLOHKOKB> PIHGCIGEBBH;

	public uint HADLJHNHFNC => BBADBPKMNDA;

	public bool BBBIBGDDHBL()
	{
		for (int i = 0; i < PIHGCIGEBBH.Count; i++)
		{
			if (!PIHGCIGEBBH.get_Item(i).OCMKMMFMIAG)
			{
				return false;
			}
		}
		return true;
	}

	public void LPGHBBNLIFA(uint BBADBPKMNDA)
	{
		this.BBADBPKMNDA = BBADBPKMNDA;
		DDBKPCHLJDC = LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(BBADBPKMNDA);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IECGOEGLFFA.GetDataById(DDBKPCHLJDC.HMDIKCIHKDD).BJHIGAPDGBP;
		PIHGCIGEBBH = new List<JCHMLOHKOKB>(repeatedField.Count);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			JCHMLOHKOKB jCHMLOHKOKB = JCHMLOHKOKB.EAICCBIHGJE(repeatedField[i]);
			if (jCHMLOHKOKB != null)
			{
				PIHGCIGEBBH.Add(jCHMLOHKOKB);
			}
		}
	}

	public bool JNDMKGADLOC()
	{
		for (int i = 0; i < PIHGCIGEBBH.Count; i++)
		{
			if (PIHGCIGEBBH.get_Item(i).DKDFJMPGGEJ)
			{
				return true;
			}
		}
		if (BBBIBGDDHBL())
		{
			return !KMHCGJFBKIG();
		}
		return false;
	}

	public bool LMJNFBEDHLO()
	{
		return HADLJHNHFNC == 69993;
	}

	public void HIEEPMPIBJD()
	{
		PIHGCIGEBBH.Clear();
	}

	public bool KMHCGJFBKIG()
	{
		if (LMJNFBEDHLO())
		{
			return true;
		}
		return Singleton<AGGGDPHMFMI>.Instance.MHLMOEBFOCN(HADLJHNHFNC) > 0;
	}

	public List<JCHMLOHKOKB> KNEALPHDDAD()
	{
		return PIHGCIGEBBH;
	}

	public IIMAMLOJAMM()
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
