using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class OJJLAKFLIDI
{
	private List<IMDMDMMKIBM> FJCKKPPFOEF = new List<IMDMDMMKIBM>();

	private Action<int> NMBEFJOGCPC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KPJLAGPJLAM;

	private void NBJKNGMDMKH(int IHCHOJFOAAJ)
	{
		NMBEFJOGCPC?.Invoke(IHCHOJFOAAJ);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).MHEEICBDOEE();
		}
		KPJLAGPJLAM.PNIJEOPHBEE();
		FJCKKPPFOEF.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KPJLAGPJLAM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Options");
	}

	public OJJLAKFLIDI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LAGBGNDFIOG(Action<int> JJKNCOLEFOO)
	{
		NMBEFJOGCPC = JJKNCOLEFOO;
	}

	public void BCDANIFDOMP(List<string> EGDBNFCGDDA)
	{
		for (int i = 0; i < EGDBNFCGDDA.Count; i++)
		{
			IMDMDMMKIBM iMDMDMMKIBM;
			if (i < FJCKKPPFOEF.Count)
			{
				iMDMDMMKIBM = FJCKKPPFOEF.get_Item(i);
			}
			else
			{
				iMDMDMMKIBM = new IMDMDMMKIBM(KPJLAGPJLAM.JBJILGPFMHJ());
				FJCKKPPFOEF.Add(iMDMDMMKIBM);
				iMDMDMMKIBM.BIAOPJMJOEO(NBJKNGMDMKH);
			}
			iMDMDMMKIBM.AGHHMENBCAK(IDJOLHPECMD: true);
			iMDMDMMKIBM.GNPENCOKIBG(i, EGDBNFCGDDA.get_Item(i));
		}
		for (int j = EGDBNFCGDDA.Count; j < FJCKKPPFOEF.Count; j++)
		{
			FJCKKPPFOEF.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
