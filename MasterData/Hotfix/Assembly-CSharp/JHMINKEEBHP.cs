using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JHMINKEEBHP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct HIIPCIEKAHB
	{
		public uint BJHIGAPDGBP;

		public uint PLOJGEPEHHL;

		public bool GOPKBKPINMJ;
	}

	[CompilerGenerated]
	private sealed class GGIEBPILBIB
	{
		public OIJFLKHENML itemData;

		public MJHJCPICCOD item;

		public GGIEBPILBIB()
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

		internal void GPBKMEBHAED()
		{
			NLMJDPDDGON.IPEDJMHLAML(itemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)item.BDAJNBJMNKM(), null, LEOJMAMPPDH: true);
		}
	}

	private Action EJIJNIFKDJP;

	private Action ANOFMCOJKIN;

	private List<HIIPCIEKAHB> FCJHOGEHIKC = new List<HIIPCIEKAHB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform OMMDMJDGJJE;

	private SuperGridScrollerController NBICILNDJNH;

	private ScrollListChild FKBAHDIEMHH;

	private RectTransform ELFOKGEGEKL;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void LKCMMOJKHFD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			if (KNLOEPNJDIK != null)
			{
				KNLOEPNJDIK.enabled = false;
			}
			LFNDINNAHOM();
		});
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().PFBIHIAOKBP)
		{
			Singleton<MKEEOCNKMMM>.Instance.CNFODOLMJBN((int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					Singleton<MKEEOCNKMMM>.Instance.OKCJFIMIHAK();
					Singleton<MKEEOCNKMMM>.Instance.MLGDPDHIOAB = true;
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(ANOFMCOJKIN, ANOFMCOJKIN, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Dialog, KGHMHGNPKJJ);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				else
				{
					LFNDINNAHOM();
				}
			});
		}
		else
		{
			LFNDINNAHOM();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OMMDMJDGJJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollList");
		NBICILNDJNH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollCtrl");
		FKBAHDIEMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Daily");
		ELFOKGEGEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daily");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void FHFFPEKHGMJ()
	{
		SuperGridScrollerController nBICILNDJNH = NBICILNDJNH;
		nBICILNDJNH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(nBICILNDJNH.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController nBICILNDJNH2 = NBICILNDJNH;
		nBICILNDJNH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(nBICILNDJNH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KGHMHGNPKJJ();
		MDOKDHOMPNJ.gameObject.SetActive(value: false);
		ELFOKGEGEKL?.gameObject.SetActive(value: false);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FHFFPEKHGMJ();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.DMLAAAJAFLL = new MJHJCPICCOD(BPNAMLNEDMJ.transform, OCGOGGDCOFE: true);
	}

	private void HJOMJBKODMC()
	{
		MLMKNPCIAIB(1601u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
			{
				if (KNLOEPNJDIK != null)
				{
					KNLOEPNJDIK.enabled = false;
				}
				LFNDINNAHOM();
			});
		});
	}

	private void LFNDINNAHOM()
	{
		EJIJNIFKDJP?.Invoke();
		OBBAHOMKLNP();
	}

	private void LONFKADMIAH(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		GGIEBPILBIB CS_0024_003C_003E8__locals7 = new GGIEBPILBIB();
		CS_0024_003C_003E8__locals7.item = (MJHJCPICCOD)MHKAFCPGLBK.DMLAAAJAFLL;
		HIIPCIEKAHB hIIPCIEKAHB = FCJHOGEHIKC.get_Item(AJHOHMNKFJH);
		CS_0024_003C_003E8__locals7.itemData = HOMJKCMHFCE.OMFPOKKFHHO(hIIPCIEKAHB.BJHIGAPDGBP);
		CS_0024_003C_003E8__locals7.item.AGBIEHDPONB(CS_0024_003C_003E8__locals7.itemData, (int)hIIPCIEKAHB.PLOJGEPEHHL, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			NLMJDPDDGON.IPEDJMHLAML(CS_0024_003C_003E8__locals7.itemData, -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)CS_0024_003C_003E8__locals7.item.BDAJNBJMNKM(), null, LEOJMAMPPDH: true);
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		CS_0024_003C_003E8__locals7.item.OEHACFHOMIH(hIIPCIEKAHB.GOPKBKPINMJ);
	}

	[CompilerGenerated]
	private void POMBGPDKCGI(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<MKEEOCNKMMM>.Instance.OKCJFIMIHAK();
			Singleton<MKEEOCNKMMM>.Instance.MLGDPDHIOAB = true;
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(ANOFMCOJKIN, ANOFMCOJKIN, EGNEOBEKBEO: false, KGLOKKNMGBF: false, null, null, DBINMACLOFB.Dialog, KGHMHGNPKJJ);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			LFNDINNAHOM();
		}
	}

	private void PPLLHILLAJP()
	{
		JLANDIPLNBF.text = LKPKEOCIFAI.FONPMNHFLIM.GetDataById(Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA().EOGBEMCADBA).MLHKAJMOIDA.EFBNCCHMFCE;
	}

	private void KGHMHGNPKJJ()
	{
		FCJHOGEHIKC.Clear();
		bool gOPKBKPINMJ = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().PFBIHIAOKBP;
		JHCFGJPMEPJ jHCFGJPMEPJ = LKPKEOCIFAI.FONPMNHFLIM.GetDataById(Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA().EOGBEMCADBA).KMHJAMPPJBD;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			uint bJHIGAPDGBP = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint pLOJGEPEHHL = jHCFGJPMEPJ.DNKINNAGKKE[i];
			FCJHOGEHIKC.Add(new HIIPCIEKAHB
			{
				BJHIGAPDGBP = bJHIGAPDGBP,
				PLOJGEPEHHL = pLOJGEPEHHL,
				GOPKBKPINMJ = gOPKBKPINMJ
			});
		}
		NBICILNDJNH.NDHGHLJMJKB = FCJHOGEHIKC.Count;
		NBICILNDJNH.OOBMAFNFHCM();
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
	}

	[CompilerGenerated]
	private void MEJAFJCDAIN(object BPHHALPPCME)
	{
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.enabled = false;
		}
		LFNDINNAHOM();
	}

	public JHMINKEEBHP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		AIFBHMMBMNM = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JNLEBGKABFH jNLEBGKABFH)
		{
			EJIJNIFKDJP = jNLEBGKABFH.JFPNLPHGMGC;
			ANOFMCOJKIN = jNLEBGKABFH.GMNHPOPNMGH;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PPLLHILLAJP();
		OJEBPCEDGBL();
		PEFEECLIDJG();
		HJOMJBKODMC();
	}

	private void PEFEECLIDJG()
	{
		SuperGridScrollerController nBICILNDJNH = NBICILNDJNH;
		nBICILNDJNH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(nBICILNDJNH.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController nBICILNDJNH2 = NBICILNDJNH;
		nBICILNDJNH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(nBICILNDJNH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}
}
