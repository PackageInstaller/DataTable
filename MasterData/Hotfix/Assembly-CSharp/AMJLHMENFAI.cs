using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMJLHMENFAI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NFIKLKAHJHO
	{
		public int i;

		public AMJLHMENFAI _003C_003E4__this;

		internal void JNCKABEKGGN()
		{
			_003C_003E4__this.DGKKIKMCOBG(i);
		}

		public NFIKLKAHJHO()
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MDKALKCNEOL
	{
		public uint now;

		public long next;
	}

	private List<ELCLECKEIGP.FMNHLNNEMIO> EAKGMNBLMNH = new List<ELCLECKEIGP.FMNHLNNEMIO>();

	private ELCLECKEIGP.FMNHLNNEMIO GDAMKCDEIMN;

	private List<ELCLECKEIGP.DJHIIOKMHGH> CIDGJFIDLAP = new List<ELCLECKEIGP.DJHIIOKMHGH>();

	private List<KJOHDFKHEIJ> DILOIPJHLDE = new List<KJOHDFKHEIJ>();

	private ELCLECKEIGP.DJHIIOKMHGH ECGIAJNIINE;

	private KJOHDFKHEIJ CDNHLKELLOB;

	private int AOAFLAMAOKK;

	private long LFMKFBJHBEC = long.MaxValue;

	private List<IDGCJGNMBMD> MMACABJNDCI = new List<IDGCJGNMBMD>();

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CMCGFHBFLKD;

	private RectTransform HPNIEEEHHFO;

	private Button NLHEFBAELJH;

	private SuperGridScrollerController ACMHOLFIKCH;

	private Image MAPEPBNPBGI;

	private Image NOIGMJFFMKG;

	private Text KKCAKFGEILN;

	private Animator KNLOEPNJDIK;

	private Text BENCIODCELI;

	private RectTransform AIMALKJOFOJ;

	private RectTransform GFMAALELJOD;

	private SuperGridScrollerController FDGJALFJJFL;

	private Text BIPOJNKLOJN;

	private Button IPLDBNFEOAE;

	private GFButton PBKOIBBMCLO;

	private GFButton HBKIENBOAFH;

	private RectTransform CIOPJKHPGFF;

	private RectTransform EIILHPIBDAF;

	private RectTransform FFPBDKLHFGA;

	private Image MNKFEBFJDBL;

	private TextImgColorList JGDDFILHGGM;

	private Text IDELPIJMEEI;

	private void EHHAELDELOD()
	{
		NGKKDGMEDHC dataById = LKPKEOCIFAI.KNONNLCMMDK.GetDataById(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK);
		if (dataById != null)
		{
			BIPOJNKLOJN.IADCEMBKBHK(dataById.GLJEKJNOIEN.EFBNCCHMFCE);
		}
	}

	public void JECKKBJIKJE(LoopGridViewItem FJBGLHBOJJI)
	{
		KJOHDFKHEIJ item = (KJOHDFKHEIJ)(FJBGLHBOJJI.DMLAAAJAFLL = new KJOHDFKHEIJ(FJBGLHBOJJI.HEBBAPGFALO));
		DILOIPJHLDE.Add(item);
	}

	private bool LKBNBFAPKLO()
	{
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= LFMKFBJHBEC;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		GICBJJFNKFH(MPDFFMEMKHO: false);
		Singleton<ELCLECKEIGP>.Instance.BOHCCBJECKE(ELCLECKEIGP.AKDIIHABLOL.Finish);
	}

	private long HFJGIIHLGLC()
	{
		MDKALKCNEOL mDKALKCNEOL = default;
		mDKALKCNEOL.now = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		mDKALKCNEOL.next = long.MaxValue;
		long num = Singleton<ELCLECKEIGP>.Instance.IFJJKBIAPBP;
		if (num <= 0)
		{
			return mDKALKCNEOL.next;
		}
		List<ELCLECKEIGP.FMNHLNNEMIO> list = Singleton<ELCLECKEIGP>.Instance.JJKGJFHCBOC();
		List<ELCLECKEIGP.DJHIIOKMHGH> list2 = Singleton<ELCLECKEIGP>.Instance.JNBGFPPIGCD();
		for (int i = 0; i < list.Count; i++)
		{
			BAGCEBBLDIP((num + list.get_Item(i).AKFBPHIKGDJ?.PJGLDKEOBNI) ?? 0, ref mDKALKCNEOL);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			BAGCEBBLDIP((num + list2.get_Item(j).AKFBPHIKGDJ?.PJGLDKEOBNI) ?? 0, ref mDKALKCNEOL);
		}
		return mDKALKCNEOL.next;
	}

	public void LMHOHCCLCNP(ELCLECKEIGP.FMNHLNNEMIO OFKAECKPDPN)
	{
		ADOMJAAACGC(OFKAECKPDPN);
	}

	public void ICODFGEGLPD(LoopGridViewItem FJBGLHBOJJI)
	{
		BBDOKNONGHK bBDOKNONGHK = new BBDOKNONGHK(FJBGLHBOJJI.HEBBAPGFALO);
		bBDOKNONGHK.NACJGPJCCJF(LMHOHCCLCNP);
		FJBGLHBOJJI.DMLAAAJAFLL = bBDOKNONGHK;
	}

	[CompilerGenerated]
	private void AKJMHAOBOJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)6;
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Invalid branch target*/;
	}

	[CompilerGenerated]
	private void DNFHKNCBDLE(GameObject BPHHALPPCME)
	{
		BLAJOLBMPNN();
	}

	private void BEFOBHPEBGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(CMCGFHBFLKD).onClick = (GameObject BPHHALPPCME) =>
		{
			HAHDMCKHILA();
		};
		ButtonEventTriggerListener.GMBACJEEACH(PBKOIBBMCLO).onClick = (GameObject BPHHALPPCME) =>
		{
			GHMJDOMGENG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(IPLDBNFEOAE).onClick = (GameObject BPHHALPPCME) =>
		{
			NECNMOJIHJM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HBKIENBOAFH).onClick = (GameObject BPHHALPPCME) =>
		{
			BLAJOLBMPNN();
		};
		ACMHOLFIKCH.FNDPOPNPFMI = ICODFGEGLPD;
		ACMHOLFIKCH.PLPAJEHLGFB = HMKAJOIDBIH;
		FDGJALFJJFL.FNDPOPNPFMI = JECKKBJIKJE;
		FDGJALFJJFL.PLPAJEHLGFB = HJDPGCHMFHB;
		MLMKNPCIAIB(43050u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			DALIBHAFEMG();
		});
		MLMKNPCIAIB(35023u, (DNJBEJGCEKM msg) =>
		{
			Singleton<ELCLECKEIGP>.Instance.HEEEPONCIDG();
		});
		MLMKNPCIAIB(43051u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)6;
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Invalid branch target*/;
		});
		MLMKNPCIAIB(43052u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)6;
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Invalid branch target*/;
		});
	}

	[CompilerGenerated]
	private void BAOLGODINPF(GameObject BPHHALPPCME)
	{
		HAHDMCKHILA();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		GICBJJFNKFH(MPDFFMEMKHO: false);
	}

	private void GHMJDOMGENG()
	{
		if (GDAMKCDEIMN == null || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<ELCLECKEIGP>.Instance.PCFOLCIHDBD(DGONGLMBHNI.Normal, GDAMKCDEIMN.BJHIGAPDGBP, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL.PDGJBGCPCDD())
			{
				NBNIDKMHOMD.KBECHKOOGKI(IHGPNMHCOND.PvE, GDAMKCDEIMN.BJHIGAPDGBP);
			}
		});
	}

	public void BBELPKJLAMG(bool MPDFFMEMKHO = false)
	{
		NHKOCDBHBOD(MPDFFMEMKHO);
		if (GDAMKCDEIMN == null && EAKGMNBLMNH.Count > 0)
		{
			ELCLECKEIGP.FMNHLNNEMIO fMNHLNNEMIO = EAKGMNBLMNH.get_Item(0);
			Singleton<ELCLECKEIGP>.Instance.BIIGJAFCMAH(fMNHLNNEMIO.BJHIGAPDGBP);
			ADOMJAAACGC(fMNHLNNEMIO);
		}
		OGPJNEOONJM();
	}

	[CompilerGenerated]
	private void LNOLABNANAA(GameObject BPHHALPPCME)
	{
		NECNMOJIHJM();
	}

	public void HMKAJOIDBIH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is BBDOKNONGHK bBDOKNONGHK)
		{
			ELCLECKEIGP.FMNHLNNEMIO fMNHLNNEMIO = EAKGMNBLMNH.get_Item(JFDBEBMJNEE);
			bBDOKNONGHK.PKBKGFGNFBL(fMNHLNNEMIO);
			bBDOKNONGHK.IDEDMIKMBDK(fMNHLNNEMIO.BJHIGAPDGBP == (GDAMKCDEIMN?.BJHIGAPDGBP ?? 0));
		}
	}

	[CompilerGenerated]
	private void DCBJOBDLFOE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (IntPtr)6;
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Invalid branch target*/;
	}

	public void HJDPGCHMFHB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is KJOHDFKHEIJ kJOHDFKHEIJ)
		{
			ELCLECKEIGP.DJHIIOKMHGH dMLAAAJAFLL = CIDGJFIDLAP.get_Item(JFDBEBMJNEE);
			kJOHDFKHEIJ.PKBKGFGNFBL(dMLAAAJAFLL, JFDBEBMJNEE, NJKJBEOLKOC);
			if (JFDBEBMJNEE == AOAFLAMAOKK)
			{
				NJKJBEOLKOC(kJOHDFKHEIJ);
			}
		}
	}

	private void HAHDMCKHILA()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymRewardDialog);
	}

	public void CKHNFBLCBLH()
	{
		foreach (LoopGridViewItem item in ACMHOLFIKCH.MPMPDFCPKKC())
		{
			if (item.DMLAAAJAFLL is BBDOKNONGHK bBDOKNONGHK)
			{
				bBDOKNONGHK.MBGBDLPMPJE(GDAMKCDEIMN?.BJHIGAPDGBP ?? 0);
				bBDOKNONGHK.JMIMJLGFKGJ();
			}
		}
	}

	private void DGKKIKMCOBG(int JFDBEBMJNEE)
	{
		AIMALKJOFOJ.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		GFMAALELJOD.KJKHOEOBEPE(JFDBEBMJNEE == 1);
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			MMACABJNDCI.get_Item(i).GHFBIPNAGJM(JFDBEBMJNEE != i);
		}
		switch (JFDBEBMJNEE)
		{
		case 0:
			NHKOCDBHBOD();
			break;
		case 1:
			DGHJMPGAMOO();
			break;
		}
	}

	private void NECNMOJIHJM()
	{
		if (ECGIAJNIINE == null || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<ELCLECKEIGP>.Instance.PCFOLCIHDBD(DGONGLMBHNI.Witness, ECGIAJNIINE.BJHIGAPDGBP, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL.PDGJBGCPCDD())
			{
				NBNIDKMHOMD.KBECHKOOGKI(IHGPNMHCOND.Spectate, ECGIAJNIINE.BJHIGAPDGBP);
			}
		});
	}

	private void GICBJJFNKFH(bool MPDFFMEMKHO)
	{
		DALIBHAFEMG();
		BBELPKJLAMG(MPDFFMEMKHO);
		LNDBKFNIBPC(MPDFFMEMKHO);
		FIAIBJKGKMO();
	}

	[CompilerGenerated]
	private void IOBFIGGNINL(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL.PDGJBGCPCDD())
		{
			NBNIDKMHOMD.KBECHKOOGKI(IHGPNMHCOND.PvE, GDAMKCDEIMN.BJHIGAPDGBP);
		}
	}

	[CompilerGenerated]
	private void KIPPGBGAJGL(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL.PDGJBGCPCDD())
		{
			NBNIDKMHOMD.KBECHKOOGKI(IHGPNMHCOND.Spectate, ECGIAJNIINE.BJHIGAPDGBP);
		}
	}

	public void NJKJBEOLKOC(KJOHDFKHEIJ OIAPNLFMIFI)
	{
		CDNHLKELLOB?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		CDNHLKELLOB = OIAPNLFMIFI;
		ECGIAJNIINE = CDNHLKELLOB.MDOEPDEILIN;
		CDNHLKELLOB.OCJHPGDFPFE(AEGBDPPNNHC: true);
		AOAFLAMAOKK = CDNHLKELLOB.JGHOMMNALCB;
	}

	public void ADOMJAAACGC(ELCLECKEIGP.FMNHLNNEMIO OFKAECKPDPN, bool AIOGINLADGN = true)
	{
		if (OFKAECKPDPN != null)
		{
			GDAMKCDEIMN = OFKAECKPDPN;
			CKHNFBLCBLH();
			OGPJNEOONJM();
			if (AIOGINLADGN)
			{
				KNLOEPNJDIK.SetTrigger("Switch");
			}
		}
	}

	[CompilerGenerated]
	internal static void BAGCEBBLDIP(long JNBAJOBIJOP, ref MDKALKCNEOL P_1)
	{
		if (JNBAJOBIJOP > P_1.now && JNBAJOBIJOP < P_1.next)
		{
			P_1.next = JNBAJOBIJOP;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BEFOBHPEBGF();
		BEKHLMDIBPO();
		EHHAELDELOD();
		GICBJJFNKFH(MPDFFMEMKHO: true);
		DGKKIKMCOBG(0);
		LFMKFBJHBEC = HFJGIIHLGLC();
	}

	private void DALIBHAFEMG()
	{
		foreach (IDGCJGNMBMD item in MMACABJNDCI)
		{
			item.OOBMAFNFHCM();
		}
	}

	public void OGPJNEOONJM()
	{
		if (GDAMKCDEIMN != null)
		{
			MJMMGICIOHO mJMMGICIOHO = GDAMKCDEIMN.AKFBPHIKGDJ;
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(mJMMGICIOHO.KOPEKKOAHAD);
			string text = FFHMEDHDOCG.BPEHGDCOJGL(dataById?.KDOFGHLOOCC ?? "");
			MAPEPBNPBGI.sprite = APCFNMEIDEM.BILHHAGEHAO("Img_LobbyGym_Chr_" + text);
			string oICLNGFHCKK = Singleton<ELCLECKEIGP>.Instance.KHLMMGHBCKM((ELCLECKEIGP.BBPACABGNMM)mJMMGICIOHO.FCMKJABEDAA);
			string text2 = Singleton<ELCLECKEIGP>.Instance.MLLKJAFEBCF((ELCLECKEIGP.BBPACABGNMM)mJMMGICIOHO.FCMKJABEDAA);
			IDELPIJMEEI.text = text2;
			MNKFEBFJDBL.sprite = APCFNMEIDEM.JKJJINICGJN(oICLNGFHCKK);
			if (mJMMGICIOHO.FCMKJABEDAA - 1 < JGDDFILHGGM.ImageColor.Count)
			{
				MNKFEBFJDBL.color = JGDDFILHGGM.ImageColor.get_Item((int)(mJMMGICIOHO.FCMKJABEDAA - 1));
			}
			KKCAKFGEILN.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE ?? "";
			Sprite sprite = APCFNMEIDEM.BILHHAGEHAO("Img_LobbyGym_Name_" + text);
			NOIGMJFFMKG.sprite = sprite;
			BENCIODCELI.text = mJMMGICIOHO.JNKJGPLPKNN.EFBNCCHMFCE;
		}
	}

	public AMJLHMENFAI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	public void LNDBKFNIBPC(bool MPDFFMEMKHO = false)
	{
		DGHJMPGAMOO(MPDFFMEMKHO, OJMBHLPNFFJ: true);
	}

	[CompilerGenerated]
	private void OGNOPDPCCFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DALIBHAFEMG();
	}

	[CompilerGenerated]
	private void MAHDKOHHLEH(GameObject BPHHALPPCME)
	{
		GHMJDOMGENG();
	}

	[CompilerGenerated]
	private void NKBJPICOOOE(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void DGHJMPGAMOO(bool MPDFFMEMKHO = false, bool OJMBHLPNFFJ = false)
	{
		if (MPDFFMEMKHO)
		{
			CIDGJFIDLAP = Singleton<ELCLECKEIGP>.Instance.JNBGFPPIGCD();
		}
		if (AOAFLAMAOKK == -1)
		{
			int aOAFLAMAOKK = -1;
			for (int i = 0; i < CIDGJFIDLAP.Count; i++)
			{
				if (CIDGJFIDLAP.get_Item(i).BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.Unlocked)
				{
					AOAFLAMAOKK = i;
					break;
				}
				if (CIDGJFIDLAP.get_Item(i).BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.Completed)
				{
					aOAFLAMAOKK = i;
				}
			}
			if (AOAFLAMAOKK == -1)
			{
				AOAFLAMAOKK = aOAFLAMAOKK;
			}
		}
		Singleton<ELCLECKEIGP>.Instance.GCMMNDGHFJP(CIDGJFIDLAP);
		FDGJALFJJFL.NDHGHLJMJKB = CIDGJFIDLAP.Count;
		FDGJALFJJFL.OOBMAFNFHCM();
		if (OJMBHLPNFFJ)
		{
			FDGJALFJJFL.CHMBEHKCGJE(AOAFLAMAOKK);
		}
	}

	private void BEKHLMDIBPO()
	{
		MMACABJNDCI.Add(new IDGCJGNMBMD(EIILHPIBDAF));
		MMACABJNDCI.Add(new IDGCJGNMBMD(FFPBDKLHFGA));
		int num = 0;
		foreach (IDGCJGNMBMD item in MMACABJNDCI)
		{
			NFIKLKAHJHO CS_0024_003C_003E8__locals5 = new NFIKLKAHJHO();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.i = num++;
			item.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.i);
			item.NACJGPJCCJF(() =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.DGKKIKMCOBG(CS_0024_003C_003E8__locals5.i);
			});
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CMCGFHBFLKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnTask");
		HPNIEEEHHFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTask");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		MAPEPBNPBGI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrBg");
		NOIGMJFFMKG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrName");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		AIMALKJOFOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Game");
		GFMAALELJOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WatchBattle");
		FDGJALFJJFL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpWatchBattleList");
		BIPOJNKLOJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskTips");
		IPLDBNFEOAE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_WitnessStart");
		PBKOIBBMCLO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LevelStart");
		HBKIENBOAFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Avg");
		CIOPJKHPGFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointAvgBtn");
		EIILHPIBDAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopTabL");
		FFPBDKLHFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopTabR");
		MNKFEBFJDBL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ContentTag");
		JGDDFILHGGM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ContentTag");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!(Time.time - BILAIJGNGMJ < 1f))
		{
			BILAIJGNGMJ = Time.time;
			if (LKBNBFAPKLO())
			{
				GICBJJFNKFH(MPDFFMEMKHO: false);
				LFMKFBJHBEC = HFJGIIHLGLC();
			}
		}
	}

	public void NHKOCDBHBOD(bool MPDFFMEMKHO = false)
	{
		if (MPDFFMEMKHO)
		{
			EAKGMNBLMNH = Singleton<ELCLECKEIGP>.Instance.JJKGJFHCBOC();
		}
		Singleton<ELCLECKEIGP>.Instance.GCMMNDGHFJP(EAKGMNBLMNH);
		ACMHOLFIKCH.NDHGHLJMJKB = EAKGMNBLMNH.Count;
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	private void FIAIBJKGKMO()
	{
		CIOPJKHPGFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool jLDANEKNAAH = Singleton<ELCLECKEIGP>.Instance.LMMGEHEBNBH();
		HPNIEEEHHFO.KJKHOEOBEPE(jLDANEKNAAH);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		FIAIBJKGKMO();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KJOHDFKHEIJ item in DILOIPJHLDE)
		{
			item.MHEEICBDOEE();
		}
		DILOIPJHLDE.Clear();
		Singleton<ELCLECKEIGP>.Instance.HEEEPONCIDG();
	}

	private void BLAJOLBMPNN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymAvgDialog);
	}
}
