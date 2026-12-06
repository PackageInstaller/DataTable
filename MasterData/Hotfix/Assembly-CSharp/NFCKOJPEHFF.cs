using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public class NFCKOJPEHFF
{
	[CompilerGenerated]
	private readonly DLMNGBFLLFM AFLCNHBGBCI__BackingField = new DLMNGBFLLFM();

	[CompilerGenerated]
	private readonly BEPLHMJGJHJ DOEDKDHCHHA__BackingField = new BEPLHMJGJHJ();

	private List<KEKOLFKLDFI> KLCBNCGKNPH = new List<KEKOLFKLDFI>(2);

	private Transform BKOFEBPKBDF;

	private Transform ELMCFMKDOBF;

	private DLMNGBFLLFM LGPBBBLLCFC
	{
		[CompilerGenerated]
		get
		{
			return AFLCNHBGBCI__BackingField;
		}
	}

	private BEPLHMJGJHJ IBEOIMHLGIN
	{
		[CompilerGenerated]
		get
		{
			return DOEDKDHCHHA__BackingField;
		}
	}

	public void FALCDMCOLAO()
	{
		LGPBBBLLCFC?.GCOIBHGFMOC();
		IBEOIMHLGIN?.GCOIBHGFMOC();
	}

	public void GDCNKNLNPAN(Transform ANDGJDDPPIM, Transform KJBIMLGMBGG)
	{
		BKOFEBPKBDF = ANDGJDDPPIM;
		ELMCFMKDOBF = KJBIMLGMBGG;
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic)
		{
			ELMCFMKDOBF.gameObject.SetActive(value: true);
			ScrollListChild scrollListChild = ELMCFMKDOBF.GetComponent<LuaBindingNew>().GMBACJEEACH<ScrollListChild>("mTrans_Target");
			LuaBindingNew fOJAPKNNALL = ((scrollListChild.transform.childCount != 0) ? scrollListChild.transform.GetChild(0).GetComponent<LuaBindingNew>() : scrollListChild.JBJILGPFMHJ().GetComponent<LuaBindingNew>());
			IBEOIMHLGIN.GDCNKNLNPAN(fOJAPKNNALL);
		}
		else
		{
			BKOFEBPKBDF.gameObject.SetActive(value: false);
			LGPBBBLLCFC.GDCNKNLNPAN(BKOFEBPKBDF.gameObject);
			LGPBBBLLCFC.GKCAIGGFDLA.OBONONEGGED(NMLNGNLNIJB);
			LGPBBBLLCFC.GKCAIGGFDLA.DCBINPMIJKJ(HEANDFJMODL);
		}
	}

	public void HEANDFJMODL(ILFMMMMHDCE IIAFALNHEHI)
	{
		IIAFALNHEHI.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void HEIOIBOCHLK()
	{
		MKMDPCLEGDN();
	}

	public void NMLNGNLNIJB(ILFMMMMHDCE IIAFALNHEHI, KEKOLFKLDFI OIAPNLFMIFI)
	{
		IIAFALNHEHI.AGHHMENBCAK(IDJOLHPECMD: true);
		IIAFALNHEHI.NLIILDCBGNO(OIAPNLFMIFI);
	}

	public void MKMDPCLEGDN()
	{
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF == NODFEJPDEFA.DzEthnic)
		{
			ELMCFMKDOBF.gameObject.SetActive(value: true);
			if (JCFBEKBMEJI.OKBKDCDFEII.GDBPJMCGOPL.OOEIPPGMLKA(out var MDOLILPCBBF))
			{
				if (MDOLILPCBBF.BFNMHCFDELN == BAICNJEFMEH.Complete)
				{
					IBEOIMHLGIN.AKDEGHJPFDD(MKHDLMMIPJG: true);
				}
			}
			else
			{
				IBEOIMHLGIN.AKDEGHJPFDD(MKHDLMMIPJG: true);
			}
			uint dHIALHLNLFH = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.ELOAFFGENEI.BJHIGAPDGBP;
			Dictionary<NDEFOAFPFPE, JEAMCPMBLKL> dictionary = EDHAMJHELMD.IMEHFOJFKKB.OHMGCPKKOOL(dHIALHLNLFH);
			string nDOBIAFECEO = "0/0";
			string mCIBPOANICH = "0/0";
			string nCMJPFBLOLB = "0/0";
			bool flag = true;
			if (dictionary == null)
			{
				flag = false;
			}
			else
			{
				foreach (KeyValuePair<NDEFOAFPFPE, JEAMCPMBLKL> item in dictionary)
				{
					if (item.Key != NDEFOAFPFPE.Green && item.Key != NDEFOAFPFPE.Egg)
					{
						switch (item.Key)
						{
						case NDEFOAFPFPE.Gold:
							nDOBIAFECEO = item.Value.LIBMOBPCIGJ();
							break;
						case NDEFOAFPFPE.Purple:
							mCIBPOANICH = item.Value.LIBMOBPCIGJ();
							break;
						case NDEFOAFPFPE.Blue:
							nCMJPFBLOLB = item.Value.LIBMOBPCIGJ();
							break;
						default:
							continue;
						}
						if (item.Value.KIHBECLLEMO() != 100)
						{
							flag = false;
						}
					}
				}
			}
			IBEOIMHLGIN.EBKAFAJCEOA(nDOBIAFECEO, mCIBPOANICH, nCMJPFBLOLB);
			if (flag)
			{
				IBEOIMHLGIN.GKIGIDGGCCB(MKHDLMMIPJG: true);
			}
		}
		else
		{
			KLCBNCGKNPH.Clear();
			JCFBEKBMEJI.OKBKDCDFEII.GDBPJMCGOPL.ACPAGIJFMEN(ref KLCBNCGKNPH, 1);
			LGPBBBLLCFC.FPNPPHIPMGF(KLCBNCGKNPH.Count > 0);
			LGPBBBLLCFC.GKCAIGGFDLA.NEBGFILMOBN(KLCBNCGKNPH);
		}
	}
}
