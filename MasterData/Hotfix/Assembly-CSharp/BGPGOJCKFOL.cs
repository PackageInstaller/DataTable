using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BGPGOJCKFOL : FMABEJIKOKB, IAOOPEPOJDO
{
	private JFFHAAGHAPE OFECGFOFDPB;

	private bool KGLHBNLBMMA;

	private bool PCCADGPMJHE;

	[CompilerGenerated]
	private KIFBGHNCLDL OINMNHMCCOL__BackingField;

	private HashSet<uint> PBFNIJHBGLN = new HashSet<uint>();

	public KIFBGHNCLDL HFMEINEPBBE
	{
		[CompilerGenerated]
		get
		{
			return OINMNHMCCOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OINMNHMCCOL__BackingField = value;
		}
	}

	private void HDMPFEEGCKA(bool AONJIOIEOGI)
	{
		KIFBGHNCLDL kIFBGHNCLDL = HFMEINEPBBE;
		if (kIFBGHNCLDL == null)
		{
			return;
		}
		ulong[] array = kIFBGHNCLDL.EIHJHOPFIBL;
		if (array == null)
		{
			return;
		}
		for (uint num = 0u; num < array.Length; num++)
		{
			uint num2 = kIFBGHNCLDL.OJFFKBHGLHO(num);
			(int, int) tuple = DMAIBPDOCDD.JOFCDBFLMNO.BAMCGKEBAOL(num2);
			Vector3Int fJGNLLKNIHD = new Vector3Int(tuple.Item1, tuple.Item2, 0);
			if (AONJIOIEOGI)
			{
				if (PBFNIJHBGLN.Add(num2))
				{
					DMAIBPDOCDD.NBLJKGGGPJG.LDLOOKIHCMO(1000u, fJGNLLKNIHD);
				}
			}
			else if (PBFNIJHBGLN.Remove(num2))
			{
				DMAIBPDOCDD.NBLJKGGGPJG.BPHECINOEEH(1000u, fJGNLLKNIHD);
			}
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.CloseGrassPreView:
			PCCADGPMJHE = false;
			LCJIONMLBBJ();
			break;
		case GNGCBBDALLC.OpenGrassPreView:
			PCCADGPMJHE = true;
			LCJIONMLBBJ();
			break;
		case GNGCBBDALLC.PhysicActive:
			KGLHBNLBMMA = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			LCJIONMLBBJ();
			break;
		}
	}

	public override void Destroy()
	{
		GNNCIJMMCPK();
	}

	private void GNNCIJMMCPK()
	{
		OFECGFOFDPB?.BACGNJEFFDB();
		HDMPFEEGCKA(AONJIOIEOGI: false);
	}

	private void LCJIONMLBBJ()
	{
		if (!KGLHBNLBMMA || !PCCADGPMJHE)
		{
			GNNCIJMMCPK();
		}
		else
		{
			GFJCNFOPCGO();
		}
	}

	public BGPGOJCKFOL(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
	}

	private void GFJCNFOPCGO()
	{
		if (OFECGFOFDPB == null)
		{
			OFECGFOFDPB = new JFFHAAGHAPE(GIHKAGKCKEL);
			OFECGFOFDPB.BEDLNMOFOIA = GIHKAGKCKEL.EECLMFDFDOC.NMDDKOLKCLD.FAFGFMEBAIL;
		}
		OFECGFOFDPB?.CBBBACEDFIK();
		HDMPFEEGCKA(AONJIOIEOGI: true);
	}

	public override void Init()
	{
		if (GIHKAGKCKEL.EECLMFDFDOC.MIJMFAHIOBP(out var NGKBHCLPODG) && DMAIBPDOCDD.JOFCDBFLMNO.FELPJBFOJMK(NGKBHCLPODG, out var KJLDMPIDMEC))
		{
			HFMEINEPBBE = KIFBGHNCLDL.PKCAGFNOJKK(KJLDMPIDMEC, GIHKAGKCKEL.COAJIAIFHLN, new NNKJABKBECL
			{
				BGHNGDJOPPC = KBCCFPEPHBO.MEKONCAOKFG(GIHKAGKCKEL.EJNJEKKMDMC),
				MLFAICGELIL = KBCCFPEPHBO.MEKONCAOKFG((int)GIHKAGKCKEL.EECLMFDFDOC.JKHMLMIAGKA)
			});
		}
	}
}
