using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKCMKOLDLKG
{
	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild LBFCLLPICCC;

	public void PKBKGFGNFBL(string FGEANDDHBBM, List<MPCAEBJJGFD> MJBEIBBKNIN)
	{
		MDPHBEDHNFI.text = FGEANDDHBBM;
		for (int i = 0; i < MJBEIBBKNIN.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i < ILGGFPCLDGM.Count)
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(LBFCLLPICCC.JBJILGPFMHJ());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			ILGGFPCLDGM.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI((uint)MJBEIBBKNIN.get_Item(i).IMJMMNPMIEH, MJBEIBBKNIN.get_Item(i).INBEPFFJIJG, 0L);
		}
		for (int j = MJBEIBBKNIN.Count; j < ILGGFPCLDGM.Count; j++)
		{
			ILGGFPCLDGM.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LBFCLLPICCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Reward");
	}

	public FKCMKOLDLKG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		LBFCLLPICCC.PNIJEOPHBEE();
	}
}
