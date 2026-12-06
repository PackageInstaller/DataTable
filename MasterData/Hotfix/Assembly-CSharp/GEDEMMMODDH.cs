using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEDEMMMODDH : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class JJJNPLNONOP
	{
		public GEDEMMMODDH _003C_003E4__this;

		public uint curTime;

		public uint targetTime;

		internal void HHOIMLNHKAD(object go)
		{
			if (!_003C_003E4__this.ENHIMJHLHCD)
			{
				curTime = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (curTime >= targetTime)
				{
					_003C_003E4__this.ENHIMJHLHCD = true;
					_003C_003E4__this.HIBECECNPBA();
				}
				else
				{
					_003C_003E4__this.HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(260605, NJLJGIPKOMP.DPNHHMCGAOC(targetTime));
				}
			}
		}

		public JJJNPLNONOP()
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

	private AJKNCHEJGEA BFPELLHLGIE;

	private bool ENHIMJHLHCD;

	private MJHJCPICCOD MJKHLCJIFFN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Button HHLCCPMCHCB;

	private ScrollListChild JLBFFDBJBKG;

	private CanvasGroup KIDCMLGHFJD;

	private CanvasGroup OKCJBOLFEFA;

	private Text JLANDIPLNBF;

	private Text HOCBFALEKIO;

	private RectTransform BPHOHGJFFDP;

	[CompilerGenerated]
	private void IELAFPIHDJF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			HIBECECNPBA();
			MJKHLCJIFFN?.FJMNGEOGJKF(NJIEDNKDMOC: true);
		}
	}

	public override void OHFINPJHGHO()
	{
		JJJNPLNONOP CS_0024_003C_003E8__locals12 = new JJJNPLNONOP();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		ENHIMJHLHCD = Singleton<LFKMGDBADNM>.Instance.ONJEFNGPFOB(FNGJOOCFPDL);
		CS_0024_003C_003E8__locals12.curTime = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		CS_0024_003C_003E8__locals12.targetTime = Singleton<LFKMGDBADNM>.Instance.DEONMKLEMOJ(FNGJOOCFPDL);
		HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(260605, NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals12.targetTime));
		BFPELLHLGIE?.OFCHJEBIIKP();
		if (ENHIMJHLHCD)
		{
			return;
		}
		BFPELLHLGIE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object go) =>
		{
			if (!CS_0024_003C_003E8__locals12._003C_003E4__this.ENHIMJHLHCD)
			{
				CS_0024_003C_003E8__locals12.curTime = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (CS_0024_003C_003E8__locals12.curTime >= CS_0024_003C_003E8__locals12.targetTime)
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.ENHIMJHLHCD = true;
					CS_0024_003C_003E8__locals12._003C_003E4__this.HIBECECNPBA();
				}
				else
				{
					CS_0024_003C_003E8__locals12._003C_003E4__this.HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(260605, NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals12.targetTime));
				}
			}
		}, null, 0);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		JLBFFDBJBKG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Rewards");
		KIDCMLGHFJD = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mTran_Received");
		OKCJBOLFEFA = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mTran_Receive");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		HIBECECNPBA();
		NPGEAAOLJCC dataById2 = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null && dataById2.BJHIGAPDGBP.Count > 0)
		{
			uint num = dataById2.BJHIGAPDGBP[0];
			IDHAOOPBNPL dataById3 = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById(num);
			if (dataById3 != null && dataById3.MJBEIBBKNIN.OMLJOLDNBOE.Length > 0)
			{
				uint num2 = dataById3.MJBEIBBKNIN.OMLJOLDNBOE[0];
				uint iNBEPFFJIJG = dataById3.MJBEIBBKNIN.DNKINNAGKKE[0];
				if (MJKHLCJIFFN == null)
				{
					MJKHLCJIFFN = new MJHJCPICCOD(JLBFFDBJBKG.transform, OCGOGGDCOFE: true);
					OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
					MJKHLCJIFFN.AGBIEHDPONB(dataById4, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				}
			}
		}
		bool nJIEDNKDMOC = Singleton<LFKMGDBADNM>.Instance.KKEACBCCELD(FNGJOOCFPDL);
		MJKHLCJIFFN?.FJMNGEOGJKF(nJIEDNKDMOC);
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		Singleton<LFKMGDBADNM>.Instance.FAFJFLFBKCN(FNGJOOCFPDL, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				HIBECECNPBA();
				MJKHLCJIFFN?.FJMNGEOGJKF(NJIEDNKDMOC: true);
			}
		});
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public GEDEMMMODDH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void HIBECECNPBA()
	{
		bool flag = Singleton<LFKMGDBADNM>.Instance.ONJEFNGPFOB(FNGJOOCFPDL);
		bool flag2 = Singleton<LFKMGDBADNM>.Instance.KKEACBCCELD(FNGJOOCFPDL);
		HNPDKPBBNJF.BOCNBCKMHOI(OKCJBOLFEFA, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(KIDCMLGHFJD, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(BPHOHGJFFDP, ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = null;
		if (!flag)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(BPHOHGJFFDP, ECACABAAFDJ: true);
			return;
		}
		if (flag2)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(KIDCMLGHFJD, ECACABAAFDJ: true);
			return;
		}
		HNPDKPBBNJF.BOCNBCKMHOI(OKCJBOLFEFA, ECACABAAFDJ: true);
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
	}

	public override void FALCDMCOLAO()
	{
		BFPELLHLGIE?.OFCHJEBIIKP();
		MJKHLCJIFFN?.MHEEICBDOEE();
		base.FALCDMCOLAO();
	}
}
