using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPLOEIMEGLI : EHKDLBMHLFP
{
	public struct KDKNOODEDEK
	{
		public uint BJHIGAPDGBP;

		public uint PLOJGEPEHHL;

		public bool GOPKBKPINMJ;
	}

	private long DFENLGALDEA;

	private bool BMLKMGNMLNB;

	private List<KDKNOODEDEK> FCJHOGEHIKC = new List<KDKNOODEDEK>();

	private List<IJDLBLINOOP> LGJKCKLGMBF = new List<IJDLBLINOOP>();

	private IJDLBLINOOP JLFPGKMHHCG;

	private AJKNCHEJGEA ONLFHIEELIE;

	private AJKNCHEJGEA OPGNFJILAEI;

	private bool HDKFDPEAMHJ;

	private Action ANJOHJCAHBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button LKCDBAIEFKO;

	private RectTransform FJHBGEKFMPH;

	private RectTransform OMMDMJDGJJE;

	private SuperGridScrollerController NBICILNDJNH;

	private ScrollListChild FKBAHDIEMHH;

	private RectTransform ELFOKGEGEKL;

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	public LPLOEIMEGLI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		DFENLGALDEA = Singleton<MKEEOCNKMMM>.Instance.DMOHGDOLALP();
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is EDAMKOJMMDE)
		{
			EDAMKOJMMDE eDAMKOJMMDE = BLBAOLKJKLI.CEGOMBCLFEM as EDAMKOJMMDE;
			HDKFDPEAMHJ = eDAMKOJMMDE.JDAIKKCGNKN;
			ANJOHJCAHBJ = eDAMKOJMMDE.JFPNLPHGMGC;
		}
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		MJHJCPICCOD iMBDBDFDNLH = new MJHJCPICCOD(BPNAMLNEDMJ.transform, OCGOGGDCOFE: true);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PCFANCANBJF();
		MBMFECBJPGK();
		JLFPGKMHHCG = null;
		FHFFPEKHGMJ();
	}

	private void AOILCGFGLJB()
	{
		if (JLFPGKMHHCG != null)
		{
			BMLKMGNMLNB = false;
			PCFANCANBJF();
			ONLFHIEELIE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				JLFPGKMHHCG.IAAIFCMHKBI();
			});
			OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
			{
				Singleton<MKEEOCNKMMM>.Instance.HFIGBCPCIDD((int CLPIBAHMDDP) =>
				{
					if (CLPIBAHMDDP == -1000001)
					{
						if (JLFPGKMHHCG != null)
						{
							JLFPGKMHHCG.CINGBNDIAGE();
							JLFPGKMHHCG = null;
						}
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					}
					BMLKMGNMLNB = true;
				});
			});
		}
		else
		{
			BMLKMGNMLNB = true;
		}
	}

	private void OEKHJGKDEBL()
	{
		List<KLDHPECOMOF> list = LKPKEOCIFAI.IHJNICFJENP.GetList();
		list.Sort((KLDHPECOMOF a, KLDHPECOMOF b) => a.KBNKKBJPLHF.CompareTo(b.KBNKKBJPLHF));
		for (int num = 0; num < list.Count; num++)
		{
			KLDHPECOMOF kLDHPECOMOF = list.get_Item(num);
			if (kLDHPECOMOF.PAPJDGEPNMB == Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA().KFGKFADHLEO)
			{
				JHCFGJPMEPJ jHCFGJPMEPJ = kLDHPECOMOF.KMHJAMPPJBD;
				uint iHCHOJFOAAJ = jHCFGJPMEPJ.OMLJOLDNBOE[0];
				uint cCFNJIAIHMB = jHCFGJPMEPJ.DNKINNAGKKE[0];
				IJDLBLINOOP iJDLBLINOOP = new IJDLBLINOOP(FKBAHDIEMHH.GHHMGPGKEBD());
				iJDLBLINOOP.PKBKGFGNFBL(iHCHOJFOAAJ, cCFNJIAIHMB, kLDHPECOMOF.KBNKKBJPLHF);
				if (iJDLBLINOOP.CINGBNDIAGE())
				{
					JLFPGKMHHCG = iJDLBLINOOP;
				}
				LGJKCKLGMBF.Add(iJDLBLINOOP);
			}
		}
	}

	private void FHFFPEKHGMJ()
	{
		SuperGridScrollerController nBICILNDJNH = NBICILNDJNH;
		nBICILNDJNH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(nBICILNDJNH.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController nBICILNDJNH2 = NBICILNDJNH;
		nBICILNDJNH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(nBICILNDJNH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPLLHILLAJP();
		OJEBPCEDGBL();
		PEFEECLIDJG();
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		ANJOHJCAHBJ?.Invoke();
		Singleton<MKEEOCNKMMM>.Instance.INGJHFJLHMC();
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = JFFKFDKKCBB;
	}

	private void MBMFECBJPGK()
	{
		for (int num = LGJKCKLGMBF.Count - 1; num >= 0; num--)
		{
			LGJKCKLGMBF.get_Item(num).MHEEICBDOEE();
		}
		LGJKCKLGMBF.Clear();
	}

	private void PPLLHILLAJP()
	{
		JLANDIPLNBF.text = LKPKEOCIFAI.FONPMNHFLIM.GetDataById(Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA().EOGBEMCADBA).MLHKAJMOIDA.EFBNCCHMFCE;
	}

	private void PEFEECLIDJG()
	{
		SuperGridScrollerController nBICILNDJNH = NBICILNDJNH;
		nBICILNDJNH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(nBICILNDJNH.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController nBICILNDJNH2 = NBICILNDJNH;
		nBICILNDJNH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(nBICILNDJNH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	private void KGHMHGNPKJJ()
	{
		FCJHOGEHIKC.Clear();
		bool flag = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().PFBIHIAOKBP;
		FJHBGEKFMPH.gameObject.SetActive(flag);
		LKCDBAIEFKO.gameObject.SetActive(!flag);
		JHCFGJPMEPJ jHCFGJPMEPJ = LKPKEOCIFAI.FONPMNHFLIM.GetDataById(Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA().EOGBEMCADBA).KMHJAMPPJBD;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			uint bJHIGAPDGBP = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint pLOJGEPEHHL = jHCFGJPMEPJ.DNKINNAGKKE[i];
			FCJHOGEHIKC.Add(new KDKNOODEDEK
			{
				BJHIGAPDGBP = bJHIGAPDGBP,
				PLOJGEPEHHL = pLOJGEPEHHL,
				GOPKBKPINMJ = flag
			});
		}
		NBICILNDJNH.NDHGHLJMJKB = FCJHOGEHIKC.Count;
		NBICILNDJNH.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		FJHBGEKFMPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceived");
		OMMDMJDGJJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollList");
		NBICILNDJNH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollCtrl");
		FKBAHDIEMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Daily");
		ELFOKGEGEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daily");
	}

	private void JFFKFDKKCBB(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<MKEEOCNKMMM>.Instance.CNFODOLMJBN((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = ((!HDKFDPEAMHJ) ? new PBAGCMJFFDJ(null, KGHMHGNPKJJ) : new PBAGCMJFFDJ(CEPFIGOLDCO, CEPFIGOLDCO));
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void LONFKADMIAH(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		MJHJCPICCOD mJHJCPICCOD = (MJHJCPICCOD)MHKAFCPGLBK.DMLAAAJAFLL;
		KDKNOODEDEK kDKNOODEDEK = FCJHOGEHIKC.get_Item(AJHOHMNKFJH);
		mJHJCPICCOD.OEFDOBHINHI(kDKNOODEDEK.BJHIGAPDGBP, (int)kDKNOODEDEK.PLOJGEPEHHL, 0L);
		mJHJCPICCOD.OEHACFHOMIH(kDKNOODEDEK.GOPKBKPINMJ);
	}

	private void PCFANCANBJF()
	{
		if (ONLFHIEELIE != null)
		{
			ONLFHIEELIE.OFCHJEBIIKP();
			ONLFHIEELIE = null;
		}
		if (OPGNFJILAEI != null)
		{
			OPGNFJILAEI.OFCHJEBIIKP();
			OPGNFJILAEI = null;
		}
	}

	private void CEPFIGOLDCO()
	{
		if (HDKFDPEAMHJ)
		{
			Singleton<MKEEOCNKMMM>.Instance.INGJHFJLHMC();
			Singleton<MKEEOCNKMMM>.Instance.HGDNLAJCGPG();
		}
		else
		{
			KGHMHGNPKJJ();
		}
	}

	[CompilerGenerated]
	private void NCIFNDLMHKM(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = ((!HDKFDPEAMHJ) ? new PBAGCMJFFDJ(null, KGHMHGNPKJJ) : new PBAGCMJFFDJ(CEPFIGOLDCO, CEPFIGOLDCO));
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	[CompilerGenerated]
	private void KEHPIJADOMD(object BPHHALPPCME)
	{
		JLFPGKMHHCG.IAAIFCMHKBI();
	}

	[CompilerGenerated]
	private void HFBANICBLNI(object BPHHALPPCME)
	{
		Singleton<MKEEOCNKMMM>.Instance.HFIGBCPCIDD((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				if (JLFPGKMHHCG != null)
				{
					JLFPGKMHHCG.CINGBNDIAGE();
					JLFPGKMHHCG = null;
				}
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
			BMLKMGNMLNB = true;
		});
	}

	[CompilerGenerated]
	private void GOAFELMBBID(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			if (JLFPGKMHHCG != null)
			{
				JLFPGKMHHCG.CINGBNDIAGE();
				JLFPGKMHHCG = null;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		BMLKMGNMLNB = true;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KGHMHGNPKJJ();
		if (HDKFDPEAMHJ)
		{
			GDAFPBPJKPG.interactable = false;
			MDOKDHOMPNJ.gameObject.SetActive(value: false);
			ELFOKGEGEKL?.gameObject.SetActive(value: false);
		}
		else
		{
			GDAFPBPJKPG.interactable = true;
			MDOKDHOMPNJ.gameObject.SetActive(value: true);
			ELFOKGEGEKL?.gameObject.SetActive(value: true);
			OEKHJGKDEBL();
			AOILCGFGLJB();
		}
	}
}
