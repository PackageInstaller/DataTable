using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PNNFACPHJMJ : LAFHHMMEIFI
{
	private List<HAJPDBCPEJG> JMPAMAHIFAE = new List<HAJPDBCPEJG>();

	private bool PDKHDGMHHJA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private Image GBPKIOJKBPO;

	private Image DHAIJNHGOKM;

	private Image OIIBGJOGPKD;

	private Button MFOACPGPPMN;

	private SuperGridScrollerController AMDJFMOAJML;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HAJPDBCPEJG dMLAAAJAFLL = JMPAMAHIFAE.get_Item(JFDBEBMJNEE);
		KGCAAADMIFC obj = OIAPNLFMIFI.DMLAAAJAFLL as KGCAAADMIFC;
		obj.MJOIPNPBIKH = OJCCDAKGFGH;
		obj.PKBKGFGNFBL(dMLAAAJAFLL);
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, ECACABAAFDJ: true);
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		BBAHFHJFANH(KOIOGLNOFPH: false);
	}

	[CompilerGenerated]
	private void IFNFHOMINDK(object BPHHALPPCME)
	{
		AMDJFMOAJML.NDHGHLJMJKB = JMPAMAHIFAE.Count;
		AMDJFMOAJML.OOBMAFNFHCM();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		if (JMPAMAHIFAE.Count <= 0)
		{
			RepeatedField<uint> source = LKPKEOCIFAI.HEGMKLOFHBM.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP;
			JMPAMAHIFAE = source.Select((uint id) => LKPKEOCIFAI.NHLDDIDODAE.GetDataById(id)).ToList();
			JDFJOKBIIHK();
		}
		PPLLHILLAJP();
	}

	public override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, HOEONJGOGON);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, HOEONJGOGON);
	}

	public void MHEEICBDOEE()
	{
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		KGCAAADMIFC iMBDBDFDNLH = new KGCAAADMIFC(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void HOEONJGOGON(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		BBAHFHJFANH(KOIOGLNOFPH: true);
	}

	private void BBAHFHJFANH(bool KOIOGLNOFPH)
	{
		if (!PDKHDGMHHJA || KOIOGLNOFPH)
		{
			JDFJOKBIIHK();
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				AMDJFMOAJML.NDHGHLJMJKB = JMPAMAHIFAE.Count;
				AMDJFMOAJML.OOBMAFNFHCM();
			});
			PDKHDGMHHJA = true;
		}
	}

	public PNNFACPHJMJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, HOEONJGOGON);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, HOEONJGOGON);
		AMDJFMOAJML.FNDPOPNPFMI = GKLOCCJHCMN;
		AMDJFMOAJML.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void OJCCDAKGFGH()
	{
		List<uint> list = new List<uint>();
		foreach (HAJPDBCPEJG item in JMPAMAHIFAE)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, item.IHCHOJFOAAJ) == PNJFNFMIEAA.CanReceive)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, list.ToArray(), (int code) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_RewardList");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		OIIBGJOGPKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DownLine");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		AMDJFMOAJML = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuper_RewardList");
	}

	private void JDFJOKBIIHK()
	{
		JMPAMAHIFAE.Sort((HAJPDBCPEJG a, HAJPDBCPEJG b) =>
		{
			PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, a.IHCHOJFOAAJ);
			PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, b.IHCHOJFOAAJ);
			int num = pNJFNFMIEAA switch
			{
				PNJFNFMIEAA.Received => 2, 
				PNJFNFMIEAA.CanReceive => 0, 
				_ => 1, 
			};
			int num2 = pNJFNFMIEAA2 switch
			{
				PNJFNFMIEAA.Received => 2, 
				PNJFNFMIEAA.CanReceive => 0, 
				_ => 1, 
			};
			return (num != num2) ? num.CompareTo(num2) : a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
		});
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
		}
	}
}
