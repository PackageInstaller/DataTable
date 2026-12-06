using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LJJHLHMEMJP : global::ABGCCGFOAND<JIINDNHMLGA>
{
	[CompilerGenerated]
	private sealed class FKCFFACMCLC
	{
		public LJJHLHMEMJP _003C_003E4__this;

		public List<uint> obstacleIds;

		internal void HEBCFPNPCLP()
		{
			_003C_003E4__this.GCNNPOCMFCF(obstacleIds);
		}

		public FKCFFACMCLC()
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

	private const float NHJGHFINFLK = 0.25f;

	private global::EGKIFDODHGM<uint, uint> GKPODLDLJFJ;

	private readonly List<List<uint>> MLFMNKPBBHE = new List<List<uint>>();

	protected override void BDMKGIBHDEE()
	{
		base.BDMKGIBHDEE();
		if (DNCPDCJEAIG?.KOLPLDHJBPC != null && GKPODLDLJFJ == null)
		{
			GKPODLDLJFJ = DNDBKIGAABC;
			DNCPDCJEAIG.KOLPLDHJBPC.DNDBKIGAABC.BKLNOBHICGJ(GKPODLDLJFJ);
		}
	}

	public Action LHGIKIFJBCO()
	{
		FKCFFACMCLC CS_0024_003C_003E8__locals7 = new FKCFFACMCLC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		IOGEODDMGCJ nIDNEAJCGIG = DNCPDCJEAIG.NIDNEAJCGIG;
		AGHPFPLIHLN eFNIKCHMADF = DNCPDCJEAIG.EFNIKCHMADF;
		if (eFNIKCHMADF == null || eFNIKCHMADF.CAALNAJGKJO != 222 || nIDNEAJCGIG == null || !nIDNEAJCGIG.LHMBJEGNMBN)
		{
			return null;
		}
		CS_0024_003C_003E8__locals7.obstacleIds = new List<uint>();
		MLFMNKPBBHE.Add(CS_0024_003C_003E8__locals7.obstacleIds);
		try
		{
			GBKHGKCNLLH.ICBOBKCDFBF[] hCGOICAFHMJ = nIDNEAJCGIG.HCGOICAFHMJ;
			foreach (GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF in hCGOICAFHMJ)
			{
				uint num = 0u;
				if (iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Cube)
				{
					num = DMAIBPDOCDD.PHJDODJPJOB.NCFMDPEDLIP(DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI, iCBOBKCDFBF.OCIPEFDNGOB, iCBOBKCDFBF.LLNFIDOBHCG, DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN, FDCNIHBPOAJ: false);
				}
				else if (iCBOBKCDFBF.NLCEOGLCJCH == JJHIGFGHGMP.Sphere)
				{
					num = DMAIBPDOCDD.PHJDODJPJOB.BDDEPABKDDN(DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI, iCBOBKCDFBF.OCIPEFDNGOB.x, 0f, iCBOBKCDFBF.LLNFIDOBHCG, DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN, FDCNIHBPOAJ: false);
				}
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.obstacleIds.Add(num);
				}
			}
		}
		catch
		{
			GCNNPOCMFCF(CS_0024_003C_003E8__locals7.obstacleIds);
			throw;
		}
		return () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.GCNNPOCMFCF(CS_0024_003C_003E8__locals7.obstacleIds);
		};
	}

	private void GCNNPOCMFCF(List<uint> OLGOFKIOLBH)
	{
		if (MLFMNKPBBHE.Remove(OLGOFKIOLBH))
		{
			for (int i = 0; i < OLGOFKIOLBH.Count; i++)
			{
				DMAIBPDOCDD.PHJDODJPJOB.OMGHEMBAFNK(OLGOFKIOLBH.get_Item(i));
			}
			OLGOFKIOLBH.Clear();
		}
	}

	private bool LHBAFAJKOKB(Vector3 MJKKFAGFKPA, out float PFFIOILDCDB, out float LCHDAMLLOII, out bool JKIBJBDMBKB)
	{
		PFFIOILDCDB = 0f;
		LCHDAMLLOII = 0f;
		JKIBJBDMBKB = false;
		IOGEODDMGCJ nIDNEAJCGIG = DNCPDCJEAIG.NIDNEAJCGIG;
		if (nIDNEAJCGIG == null || !nIDNEAJCGIG.LHMBJEGNMBN)
		{
			return false;
		}
		Quaternion quaternion = DNCPDCJEAIG.COAJIAIFHLN.GKNDENADGJN;
		GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = nIDNEAJCGIG.HJOOGFPJGEP;
		Vector3 vector = DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI + quaternion * iCBOBKCDFBF.LLNFIDOBHCG;
		Vector3 vector2 = iCBOBKCDFBF.OCIPEFDNGOB * 0.5f;
		PFFIOILDCDB = vector.y + vector2.y;
		LCHDAMLLOII = vector.y - vector2.y;
		Vector3 vector3 = Quaternion.Inverse(quaternion) * (MJKKFAGFKPA - vector);
		JKIBJBDMBKB = Mathf.Abs(vector3.x) <= vector2.x && Mathf.Abs(vector3.z) <= vector2.z;
		return true;
	}

	public override void GCOIBHGFMOC()
	{
		GDFKFAFGJGG();
		if (DNCPDCJEAIG?.KOLPLDHJBPC != null && GKPODLDLJFJ != null)
		{
			DNCPDCJEAIG.KOLPLDHJBPC.DNDBKIGAABC.MODICEEOPPK(GKPODLDLJFJ);
			GKPODLDLJFJ = null;
		}
	}

	public unsafe void CCKBFACFJAO()
	{
		/*Error: stloc 46 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid field token*/;
	}

	private void MMBKLLONKFD(NOIBENINIII IIPBFMBCHIO, float PFFIOILDCDB, float LCHDAMLLOII)
	{
		Vector3 cFEBNCIFPFM = IIPBFMBCHIO.FGFGFDDKLPC;
		cFEBNCIFPFM.y = LCHDAMLLOII;
		float kAPFPJGADNO = Mathf.Min(5f, (PFFIOILDCDB - LCHDAMLLOII) * 0.5f);
		float bJHLHCCENOK = Mathf.Min(LCHDAMLLOII + 0.25f, IIPBFMBCHIO.FGFGFDDKLPC.y - 0.25f);
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.JEKAPBCHDAD(new KCGGDHKFJBC(cFEBNCIFPFM, kAPFPJGADNO, bJHLHCCENOK));
		IIPBFMBCHIO.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}

	protected override void NDNCBJFDINA(FHKMCLOJIBG CBJNHMPKKCN)
	{
		if (!LCPOGIPMFNJ())
		{
			CBJNHMPKKCN.MBPPEJKHOEG = false;
		}
	}

	private void DNDBKIGAABC(uint AGJFLBMADJA, uint BLDCAGLHICC)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.FEFHBDAHJNK == null)
		{
			return;
		}
		bool flag = AGJFLBMADJA == 222 && BLDCAGLHICC == 223;
		bool flag2 = AGJFLBMADJA == 223 && BLDCAGLHICC == 222;
		if ((!flag && !flag2) || !LHBAFAJKOKB(nOIBENINIII.FGFGFDDKLPC, out var PFFIOILDCDB, out var LCHDAMLLOII, out var JKIBJBDMBKB) || !JKIBJBDMBKB)
		{
			return;
		}
		if (flag)
		{
			if (nOIBENINIII.FGFGFDDKLPC.y < PFFIOILDCDB - 0.01f)
			{
				LDMPHDBNMGH(nOIBENINIII, PFFIOILDCDB);
			}
		}
		else if (Mathf.Abs(nOIBENINIII.FGFGFDDKLPC.y - PFFIOILDCDB) <= 0.25f)
		{
			MMBKLLONKFD(nOIBENINIII, PFFIOILDCDB, LCHDAMLLOII);
		}
	}

	private void LDMPHDBNMGH(NOIBENINIII IIPBFMBCHIO, float PFFIOILDCDB)
	{
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.JEKAPBCHDAD(new JEEGDFKIKBO(PFFIOILDCDB));
		IIPBFMBCHIO.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}

	private unsafe void GDFKFAFGJGG()
	{
		/*Error: stloc 46 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0005: Stack underflow*/;
		/*Error near IL_0005: Invalid field token*/;
	}

	public override void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		GDFKFAFGJGG();
		base.LBDLCCAFBDM(IMKMEEMFBJP);
	}

	public bool LCPOGIPMFNJ()
	{
		return LBKIEKEGODH.PMOFAPMNOPN(DDFILLABJKL.FFEKGHBPMJC);
	}
}
