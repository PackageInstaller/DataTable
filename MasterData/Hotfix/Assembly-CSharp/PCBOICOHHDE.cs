using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PCBOICOHHDE : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private GFButton MFOACPGPPMN;

	private Text PEBCCEFGHHI;

	private GFButton KKCBGACAEOC;

	private RectTransform HENGGBNAGAO;

	private RectTransform HFGHFMJGDEH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		PEBCCEFGHHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name0");
		KKCBGACAEOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_W");
		HENGGBNAGAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_RedPoint");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	private void PEFEECLIDJG()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = CCPGOCFMCMO;
	}

	private void AJADEGGCNOK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = null;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.OMIBMHHMEMM.EFBNCCHMFCE;
		foreach (MJHJCPICCOD item in JHDGFPINPLC)
		{
			item.MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		foreach (uint iHCHOJFOAAJ in array)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
			mJHJCPICCOD.EMEKLHGJJBL(AGLECMAEGGA(iHCHOJFOAAJ));
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		IIMAMLOJAMM iIMAMLOJAMM = Singleton<NJBABNLMHMB>.Instance.LJEFMIOKHNP(FNGJOOCFPDL);
		HENGGBNAGAO.KJKHOEOBEPE(iIMAMLOJAMM.JNDMKGADLOC());
	}

	private void CCPGOCFMCMO(GameObject ILBHDFODPJI)
	{
		OIIOOCMHDAO.AMFGFCBLEDG(7u, FNGJOOCFPDL);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityChrSupportQuestPanel, new DFGDMIDDLJN.NGGEOADLPOL
		{
			BBADBPKMNDA = FNGJOOCFPDL
		});
	}

	public void MHEEICBDOEE()
	{
		AJADEGGCNOK();
	}

	public PCBOICOHHDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PEFEECLIDJG();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private bool AGLECMAEGGA(uint IHCHOJFOAAJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			throw /*Error near IL_0003: Stack underflow*/;
		}
		_ = 8;
		/*Error near IL_0019: Read out of bounds.*/;
	}
}
