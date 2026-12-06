using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class JKOBBBKOBKC : global::IDMLPJNFGGC<JKOBBBKOBKC>
{
	private long FJNPCEMKACL;

	public override void FCJANODCMOJ()
	{
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, NNPJANHKLCC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BMMDCJKAIMM>(AFKDMDMGOAJ.MsgScBeginnerLvTsChange, NMKIDPCJELL);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, GPGPEGBEEJH);
	}

	public override void HIEEPMPIBJD()
	{
	}

	private void NMKIDPCJELL(BMMDCJKAIMM BPNAMLNEDMJ)
	{
		FJNPCEMKACL = BPNAMLNEDMJ.LKFEDOIJIOO;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, NNPJANHKLCC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BMMDCJKAIMM>(AFKDMDMGOAJ.MsgScBeginnerLvTsChange, NMKIDPCJELL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, GPGPEGBEEJH);
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		List<GGJFNNLNFCH> list = LKPKEOCIFAI.LAPCJNJBBLM.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GGJFNNLNFCH gGJFNNLNFCH = list.get_Item(i);
			if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(35u, gGJFNNLNFCH.IHCHOJFOAAJ) != 2)
			{
				return false;
			}
		}
		return true;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		List<GGJFNNLNFCH> list = LKPKEOCIFAI.LAPCJNJBBLM.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GGJFNNLNFCH gGJFNNLNFCH = list.get_Item(i);
			if (PDGJLOLEHNK(gGJFNNLNFCH.IHCHOJFOAAJ) == 1)
			{
				return 1u;
			}
		}
		return 0u;
	}

	private void NNPJANHKLCC(LBGPOBDBGOB BPNAMLNEDMJ)
	{
		FJNPCEMKACL = BPNAMLNEDMJ.ACKBJCHJADL.LKFEDOIJIOO;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int PDGJLOLEHNK(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(35u, IHCHOJFOAAJ);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		List<GGJFNNLNFCH> list = LKPKEOCIFAI.LAPCJNJBBLM.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			GGJFNNLNFCH gGJFNNLNFCH = list.get_Item(i);
			if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(35u, gGJFNNLNFCH.IHCHOJFOAAJ) != 2)
			{
				return false;
			}
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (DKPKAKAEJLO.IMEHFOJFKKB.IMPDMOFAAAH(FJNPCEMKACL, num, 5) >= 1)
		{
			return true;
		}
		return false;
	}

	public override void PDMONGPIPCG()
	{
	}

	public void GIHDLJJCEOL(uint HNPMAKOFEGO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BeginnerLevel, HNPMAKOFEGO, JJKNCOLEFOO);
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Rank";
	}
}
