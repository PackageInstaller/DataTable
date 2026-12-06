using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AIJGAHNDALM
{
	private uint BJHNEHJHDOP;

	private List<MJHJCPICCOD> FPJCMIPHMCC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private ScrollListChild FAALMOIFKAC;

	private void MNCDGGGKNPH()
	{
		KGJMLFKNLBC dataById = LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(BJHNEHJHDOP);
		if (dataById == null)
		{
			return;
		}
		IOJBJAMMPDH.text = dataById.FBLOENGDHNP.EFBNCCHMFCE;
		int num = 0;
		if (dataById.FDKOONHGBBM != null && dataById.FDKOONHGBBM.OMLJOLDNBOE != null)
		{
			num = dataById.FDKOONHGBBM.OMLJOLDNBOE.Count;
		}
		if (FPJCMIPHMCC.Count < num)
		{
			for (int i = FPJCMIPHMCC.Count; i <= num; i++)
			{
				FPJCMIPHMCC.Add(new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ()));
			}
		}
		for (int j = 0; j < FPJCMIPHMCC.Count; j++)
		{
			if (j < num)
			{
				FPJCMIPHMCC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: true);
				uint num2 = dataById.FDKOONHGBBM.OMLJOLDNBOE[j];
				uint iNBEPFFJIJG = dataById.FDKOONHGBBM.DNKINNAGKKE[j];
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
				FPJCMIPHMCC.get_Item(j).AGBIEHDPONB(dataById2, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				FPJCMIPHMCC.get_Item(j).OEHACFHOMIH(Singleton<LMAIIFAKIDH>.Instance.IDCOADIGHNC(BJHNEHJHDOP));
			}
			else
			{
				FPJCMIPHMCC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint MDGKPNMCALN)
	{
		BJHNEHJHDOP = MDGKPNMCALN;
		MNCDGGGKNPH();
	}

	public AIJGAHNDALM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
