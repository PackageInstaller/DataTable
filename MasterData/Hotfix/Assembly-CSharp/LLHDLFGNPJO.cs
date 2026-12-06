using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using SuperScrollView;
using UnityEngine;

public class LLHDLFGNPJO : OGCELHEDEOL
{
	private List<EHHOIKPPCHM> DGALNCOEBDL = new List<EHHOIKPPCHM>();

	private bool GIPIEKABMIK;

	private void KFPHNKPNIPP(LoopGridViewItem FDMMKGKDJHI)
	{
		FDMMKGKDJHI.DMLAAAJAFLL = new MJHJCPICCOD(FDMMKGKDJHI.HEBBAPGFALO);
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.IJLCPDBIFMK(null, null);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: false);
		MODICEEOPPK();
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(5000u, PKEOFDKMMBD);
		}
	}

	public override void LCLBPPALKCI()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF3*/;
		}
	}

	public LLHDLFGNPJO(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
	}

	private void OBCHDOFBGGJ()
	{
		DGALNCOEBDL = new List<EHHOIKPPCHM>();
		foreach (EHHOIKPPCHM item in Singleton<OCOKBDONLOK>.Instance.PHGIHMLDDHF)
		{
			EHHOIKPPCHM eHHOIKPPCHM = new EHHOIKPPCHM(item);
			eHHOIKPPCHM.KDHBOCEPDEK();
			DGALNCOEBDL.Add(eHHOIKPPCHM);
		}
	}

	private void BPPNBAJFGOE(MJHJCPICCOD KACOAKLCHFH)
	{
		MJHJCPICCOD mJHJCPICCOD;
		if ((mJHJCPICCOD = KACOAKLCHFH) != null)
		{
			NKINECPCMLK.OIBCJJHAMLC oIBCJJHAMLC = new NKINECPCMLK.OIBCJJHAMLC();
			mJHJCPICCOD.EHHOIKPPCHM.FBFCHIFCLBO();
			oIBCJJHAMLC.FIJLEGBOPFE = mJHJCPICCOD.EHHOIKPPCHM.GCOIMLPPGIH;
			oIBCJJHAMLC.KBIJKOGOPAO = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeHandbookPanel, oIBCJJHAMLC);
		}
	}

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		CIKOMNEDFOD.IJLCPDBIFMK(KFPHNKPNIPP, IBKHNIKNMJB);
		OBCHDOFBGGJ();
		CIKOMNEDFOD.JMHDNEKCGIL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(630028)));
		CIKOMNEDFOD.HALBLDBLPBA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.NFFCHAAKGHF(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHIPDIGOGID(KGLHBNLBMMA: true);
		CIKOMNEDFOD.LEAFIDEGJOA(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EEGAJKHOFHG(KGLHBNLBMMA: true);
		BKLNOBHICGJ();
	}

	public override void OOBMAFNFHCM()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xF3*/;
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DGALNCOEBDL.Clear();
		DGALNCOEBDL = null;
	}

	private void AOLNMJKEGHO()
	{
		OBCHDOFBGGJ();
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, PKEOFDKMMBD);
		}
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		MJHJCPICCOD mJHJCPICCOD = FJBGLHBOJJI.DMLAAAJAFLL as MJHJCPICCOD;
		EHHOIKPPCHM bBCIAKKJAGH = DGALNCOEBDL.get_Item(LMOJOLOLOCJ);
		if (mJHJCPICCOD != null)
		{
			mJHJCPICCOD.GEPCEIIKLAO(bBCIAKKJAGH);
			mJHJCPICCOD.KAEKFEPMOGF(JMIBAFKJDJF: false);
			mJHJCPICCOD.PPCLPDHBEPJ(BPPNBAJFGOE);
			mJHJCPICCOD.PIFEODEPDGD();
		}
	}

	private void HLJGLJDHNLF()
	{
		AOLNMJKEGHO();
		CIKOMNEDFOD.LEAFIDEGJOA(DGALNCOEBDL.Count == 0);
		CIKOMNEDFOD.GNKHACPHJAH(DGALNCOEBDL.Count);
		CIKOMNEDFOD.LEIOLHOIMBN();
	}

	private void PKEOFDKMMBD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<OCOKBDONLOK>.Instance.JJMDJGJNBFB() && IHIJNGMLPPK != null && IHIJNGMLPPK.PGLIFEADPLM != null && HOMJKCMHFCE.OMFPOKKFHHO((uint)IHIJNGMLPPK.PGLIFEADPLM).PAPJDGEPNMB == 132)
		{
			HLJGLJDHNLF();
		}
	}
}
