using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HLKOIKHIPDA : LBDJCGMCLHL
{
	[CompilerGenerated]
	private float MEDCBNBNKBJ__BackingField;

	[CompilerGenerated]
	private Vector3 EKEELAFAIHB__BackingField;

	[CompilerGenerated]
	private Quaternion NHEFINONNJB__BackingField;

	[CompilerGenerated]
	private GBKHGKCNLLH.ICBOBKCDFBF[] AADNFMGBNMM__BackingField;

	[CompilerGenerated]
	private List<KeyValuePair<uint, uint>> OPPDBHMEKIN__BackingField;

	[CompilerGenerated]
	private float BOFDHNOIDGJ__BackingField;

	[CompilerGenerated]
	private uint KPNNAHBKOBF__BackingField;

	[CompilerGenerated]
	private uint MPOACJGJIIF__BackingField;

	[CompilerGenerated]
	private uint BFDAMIEGIOD__BackingField;

	public float ECPHDCOPOIK
	{
		[CompilerGenerated]
		get
		{
			return MEDCBNBNKBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MEDCBNBNKBJ__BackingField = value;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		[CompilerGenerated]
		get
		{
			return EKEELAFAIHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKEELAFAIHB__BackingField = value;
		}
	}

	public Quaternion MBBACMGANGM
	{
		[CompilerGenerated]
		get
		{
			return NHEFINONNJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHEFINONNJB__BackingField = value;
		}
	}

	public GBKHGKCNLLH.ICBOBKCDFBF[] DMFODEFHOFF
	{
		[CompilerGenerated]
		get
		{
			return AADNFMGBNMM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AADNFMGBNMM__BackingField = value;
		}
	}

	public List<KeyValuePair<uint, uint>> HEJPAHPHHAP
	{
		[CompilerGenerated]
		get
		{
			return OPPDBHMEKIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPPDBHMEKIN__BackingField = value;
		}
	}

	public float CGAJHDMPFAB
	{
		[CompilerGenerated]
		get
		{
			return BOFDHNOIDGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOFDHNOIDGJ__BackingField = value;
		}
	}

	public uint OJBADDCFKGM
	{
		[CompilerGenerated]
		get
		{
			return KPNNAHBKOBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPNNAHBKOBF__BackingField = value;
		}
	}

	public uint BPBEECCKMDE
	{
		[CompilerGenerated]
		get
		{
			return MPOACJGJIIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPOACJGJIIF__BackingField = value;
		}
	}

	public uint EEIHHPDOLBF
	{
		[CompilerGenerated]
		get
		{
			return BFDAMIEGIOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BFDAMIEGIOD__BackingField = value;
		}
	}

	public HLKOIKHIPDA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
	}

	public void BPNABIONKID(GBKHGKCNLLH.ICBOBKCDFBF[] HCPEGCJLEOB)
	{
		DMFODEFHOFF = HCPEGCJLEOB;
	}

	public void LCBDJPDFEIH(uint IIEHLLLJHAG)
	{
		BPBEECCKMDE = IIEHLLLJHAG;
	}

	public void AHPPCKAIMPI(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		BMPKMJAHGJB = OPADFCOKLIM;
		MBBACMGANGM = LLKOLAIIBDB;
	}

	public void FEFCMDCNIAL(float OELLPPEOGOG)
	{
		ECPHDCOPOIK = OELLPPEOGOG;
	}

	public override void GGMBBFPLMHH()
	{
	}

	public void FEFCMDCNIAL(List<KeyValuePair<uint, uint>> EAMAJMNLDJP, float DKEPMAOAFOC, uint OEHBJHOIKDN, uint DDBCGNCNOKG)
	{
		HEJPAHPHHAP = EAMAJMNLDJP;
		CGAJHDMPFAB = DKEPMAOAFOC;
		JDMEPMBCMDL(OEHBJHOIKDN);
		LCBDJPDFEIH(DDBCGNCNOKG);
	}

	public void JDMEPMBCMDL(uint NDJODELPCEN)
	{
		OJBADDCFKGM = NDJODELPCEN;
	}

	public override void NIJCKENBIHJ()
	{
	}

	public void BPNABIONKID(uint PAPJDGEPNMB, IList<uint> MICLJJNHJEA)
	{
		GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF();
		iCBOBKCDFBF.NLCEOGLCJCH = (JJHIGFGHGMP)PAPJDGEPNMB;
		for (int i = 0; i < MICLJJNHJEA.Count; i++)
		{
			switch (i)
			{
			case 0:
				iCBOBKCDFBF.OCIPEFDNGOB.x = (float)MICLJJNHJEA.get_Item(i) / 100f;
				continue;
			case 1:
				iCBOBKCDFBF.OCIPEFDNGOB.y = (float)MICLJJNHJEA.get_Item(i) / 100f;
				continue;
			}
			if (iCBOBKCDFBF.NLCEOGLCJCH != JJHIGFGHGMP.Sector)
			{
				iCBOBKCDFBF.OCIPEFDNGOB.z = (float)MICLJJNHJEA.get_Item(i) / 100f;
			}
		}
		if (iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Cube || iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Cylinder || iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Sector)
		{
			iCBOBKCDFBF.LLNFIDOBHCG = Vector3.up * iCBOBKCDFBF.OCIPEFDNGOB.y / 2f;
		}
		DMFODEFHOFF = new GBKHGKCNLLH.ICBOBKCDFBF[1] { iCBOBKCDFBF };
	}
}
