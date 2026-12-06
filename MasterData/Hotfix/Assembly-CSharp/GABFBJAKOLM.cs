using System;
using System.Collections.Generic;
using UnityEngine;

public class GABFBJAKOLM<TEnum> : NELFCKKNDPD, FKOILDJOEEA where TEnum : Enum
{
	private TEnum DIMMFDLKHMG;

	private Dictionary<TEnum, GameObject> PLCJOHPGJOH = new Dictionary<TEnum, GameObject>();

	public void GADGPIKLDGC(int EBIKBKEKOHI, AKPOCAGEFHI CHLOOJCBMLD)
	{
		switch (EBIKBKEKOHI)
		{
		case 1:
		{
			global::PLPIIOMCBOM<TEnum, object> pLPIIOMCBOM = (global::PLPIIOMCBOM<TEnum, object>)CHLOOJCBMLD;
			GFLPLGJIAPG(pLPIIOMCBOM.BGHNGDJOPPC, (GameObject)pLPIIOMCBOM.MLFAICGELIL);
			break;
		}
		case 2:
		{
			global::LEPKPCNLOJE<TEnum> lEPKPCNLOJE2 = (global::LEPKPCNLOJE<TEnum>)CHLOOJCBMLD;
			LJBAPOOLLCD(lEPKPCNLOJE2.BGHNGDJOPPC);
			break;
		}
		case 4:
		{
			global::LEPKPCNLOJE<TEnum> lEPKPCNLOJE = (global::LEPKPCNLOJE<TEnum>)CHLOOJCBMLD;
			IEOHHPCDBCJ(lEPKPCNLOJE.BGHNGDJOPPC);
			break;
		}
		case 3:
			LJBAPOOLLCD(default);
			break;
		}
	}

	public void GFLPLGJIAPG(TEnum HCOHFACKKPJ, GameObject LLJMDMEOLKJ)
	{
		PLCJOHPGJOH.Add(HCOHFACKKPJ, LLJMDMEOLKJ);
	}

	public void IEOHHPCDBCJ(TEnum HCOHFACKKPJ)
	{
		PLCJOHPGJOH.Remove(HCOHFACKKPJ);
	}

	public void LJBAPOOLLCD(TEnum HCOHFACKKPJ)
	{
		if (DIMMFDLKHMG.Equals(default(TEnum)) && HCOHFACKKPJ.Equals(default(TEnum)))
		{
			return;
		}
		ref TEnum dIMMFDLKHMG = ref DIMMFDLKHMG;
		object obj = HCOHFACKKPJ;
		if (dIMMFDLKHMG.Equals(obj))
		{
			AGAKLCLLJEN.FPNPPHIPMGF(PLCJOHPGJOH.get_Item(HCOHFACKKPJ), ECACABAAFDJ: false);
			DIMMFDLKHMG = default;
			return;
		}
		if (!DIMMFDLKHMG.Equals(default(TEnum)))
		{
			AGAKLCLLJEN.FPNPPHIPMGF(PLCJOHPGJOH.get_Item(DIMMFDLKHMG), ECACABAAFDJ: false);
		}
		DIMMFDLKHMG = HCOHFACKKPJ;
		if (!DIMMFDLKHMG.Equals(default(TEnum)))
		{
			AGAKLCLLJEN.FPNPPHIPMGF(PLCJOHPGJOH.get_Item(DIMMFDLKHMG), ECACABAAFDJ: true);
		}
	}
}
