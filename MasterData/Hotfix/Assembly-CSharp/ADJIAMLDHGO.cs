using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADJIAMLDHGO : AKHIBLOHJJK, JJDOKEJBKHO, EMEKPCBMGEN
{
	private sealed class OMCCDAPAOCD : BPOJACEDBJE
	{
		private readonly ADJIAMLDHGO DNCPDCJEAIG;

		public bool GIHBJHKCDEC => DNCPDCJEAIG.GIHBJHKCDEC();

		public void GFHPBOKBDNO(KMFPCHDNGGL EKKHGACDHMG)
		{
			DNCPDCJEAIG.HNHDGMGEMHF.NILCOJBALGE(EKKHGACDHMG);
			uint num = EKKHGACDHMG.LOPKEJPFBGK?.OKBECJAMLBF.EEIHHPDOLBF ?? 0;
			if (EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.MoveToTarget && EKKHGACDHMG.KKGEHCPMFDC.ENADOCEEBKN == AEMMAGNNCEO.QuickBar && EKKHGACDHMG.GIHHHFIMCIK != AEMMAGNNCEO.QuickBar && num != 0)
			{
				EBKIANCIKLJ.OPEPMEOBHPC(EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA, num != EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA);
			}
			if (EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.BulletAutoTransfer && num != 0 && NBIGHOPNEMG.HJDOGMMOIGF != null && JCFBEKBMEJI.AFHDFIAFOOI.JOLPNEKAHIL(EKKHGACDHMG.KKGEHCPMFDC.DMPHBCMIKDG, out var GLMHFKJLMDP))
			{
				EBKIANCIKLJ.EMFDBACHKDH(GLMHFKJLMDP, EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA, num != EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA);
			}
			if (EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.Discard || EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.DiscardWeaponAmmo)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2003023, EKKHGACDHMG.BPALELNKPLE.KOKKEMABOMA, GLHBGBMADKM: true);
			}
			if (EKKHGACDHMG.HPJHGCMDJAB == MBIMBJGPBPH.EquipAttachment && EKKHGACDHMG.KFAIMCDKAAO != 0)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2012013, EKKHGACDHMG.KFAIMCDKAAO, GLHBGBMADKM: true);
			}
		}

		public void KKPHLJGIEPA(GPJAEDPFLBP IMJEPJKHLDA, EKOFJMJNECE IEELGIJIDAL, bool GGDEDHHKGPD)
		{
			DNCPDCJEAIG.KKPHLJGIEPA(IMJEPJKHLDA, IEELGIJIDAL, GGDEDHHKGPD);
		}

		public void EJNEMMODOEN(GPJAEDPFLBP IMJEPJKHLDA, EKOFJMJNECE IEELGIJIDAL, bool GGDEDHHKGPD, PALJNICKNKO MGECHKNIMJO, NPHEKAAIDDM LMFOKGLHPDN)
		{
			DNCPDCJEAIG.EJNEMMODOEN(IMJEPJKHLDA, IEELGIJIDAL, GGDEDHHKGPD, MGECHKNIMJO, LMFOKGLHPDN);
		}

		public OMCCDAPAOCD(ADJIAMLDHGO AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}

		public void IGCGMLMBNDN(KMFPCHDNGGL EKKHGACDHMG)
		{
			DNCPDCJEAIG.MNCDKAKEKFF?.DFGAMKPDAPI(EKKHGACDHMG, GDOHPHAFIEO: true);
			DNCPDCJEAIG.DJLLMGDKBEC?.DFGAMKPDAPI(EKKHGACDHMG, GDOHPHAFIEO: true);
		}

		public void LDECIMICHDJ(KMFPCHDNGGL EKKHGACDHMG, HIHIFAFGBPG EHIGCJEFAAM, Action GFKAJJIAEMB, Action LJKOKGPOBMA)
		{
			bool flag = EKKHGACDHMG.IHNDKMICNLL == ELDAAGKAHNP.DestroyInstalledEquipmentAttachment;
			string jJHIEGJDPCP = (flag ? "EquipPluginReplaceTip" : "EquipPluginInstallTip");
			string text = EBKIANCIKLJ.GMBACJEEACH(flag ? 2012011 : 2012004);
			if (flag)
			{
				text = string.Format(text, LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EHIGCJEFAAM.MLMJINPDLGI)?.MOLMKCBPIAH.EFBNCCHMFCE);
			}
			MessageBox.CEBEEOFFCCD(jJHIEGJDPCP, text, GFKAJJIAEMB, LJKOKGPOBMA, GAMGJNIMBJF: true);
		}

		public void IBEHAMAGNMP(LIMFKCHNNFL IPAFCICPCMG)
		{
			if (IPAFCICPCMG.JGDLJNCCNHI)
			{
				DNCPDCJEAIG.OLIEDOMKLCN();
			}
			if (IPAFCICPCMG.EELNDJNMDHK)
			{
				DNCPDCJEAIG.ILPIFHBBPHO();
			}
		}

		public void AELAMCHCIKC(AJJHPCKPHJO NJLELAOLJLP, KMFPCHDNGGL OBEPKIONOOC)
		{
			DNCPDCJEAIG.NMAGEDKCMLG(NJLELAOLJLP, OBEPKIONOOC);
		}

		public void AOHMEANEKKM(KMFPCHDNGGL EKKHGACDHMG, bool GGDEDHHKGPD)
		{
			DNCPDCJEAIG.MNCDKAKEKFF?.LDAPGKFIGML(EKKHGACDHMG, GGDEDHHKGPD);
			DNCPDCJEAIG.DJLLMGDKBEC?.DFGAMKPDAPI(EKKHGACDHMG, GDOHPHAFIEO: false);
			if (GGDEDHHKGPD && DCFDDOJEJBE.PIGKKGKMGLP(EKKHGACDHMG.HPJHGCMDJAB))
			{
				DNCPDCJEAIG.OLIEDOMKLCN();
			}
			if (GGDEDHHKGPD)
			{
				DNCPDCJEAIG.ONMKONKDJND();
			}
		}
	}

	private readonly struct AHDDEHJAKCM(EKOFJMJNECE IEELGIJIDAL) : IEquatable<AHDDEHJAKCM>
	{
		private readonly AEMMAGNNCEO LMJLKHAKKGA = IEELGIJIDAL.ENADOCEEBKN;

		private readonly int LDCFPLLIDMB = IEELGIJIDAL.DMPHBCMIKDG;

		private readonly MEIPFEEBMBE OCCCLCFEDKB = IEELGIJIDAL.BCMMAKBMAKL;

		private readonly LCBANOFJPJE DAACPIOJJIB = IEELGIJIDAL.MKFFCONPOEJ;

		public bool Equals(AHDDEHJAKCM FAGMGGJEEDO)
		{
			if (LMJLKHAKKGA == FAGMGGJEEDO.LMJLKHAKKGA && LDCFPLLIDMB == FAGMGGJEEDO.LDCFPLLIDMB && OCCCLCFEDKB == FAGMGGJEEDO.OCCCLCFEDKB)
			{
				return DAACPIOJJIB == FAGMGGJEEDO.DAACPIOJJIB;
			}
			return false;
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is AHDDEHJAKCM fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (int)(((uint)((((int)LMJLKHAKKGA * 397) ^ LDCFPLLIDMB) * 397) ^ (uint)OCCCLCFEDKB) * 397) ^ (int)DAACPIOJJIB;
		}
	}

	private readonly struct CMELLOFHKDO(HIHIFAFGBPG OEDJAIAEONJ, int EKBHLHACOJD)
	{
		public readonly HIHIFAFGBPG HLBEMDFFEFE = OEDJAIAEONJ;

		public readonly int JNLNDLKGKDB = EKBHLHACOJD;
	}

	[CompilerGenerated]
	private sealed class PHNJFFLEIBP
	{
		public Action onCompleted;

		internal void KDAMBCGEGNI(LIJGIKEGEAI _)
		{
			onCompleted?.Invoke();
		}

		public PHNJFFLEIBP()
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

	[CompilerGenerated]
	private sealed class KGIHOMMEADB
	{
		public ADJIAMLDHGO _003C_003E4__this;

		public int generation;

		public EKOFJMJNECE target;

		public HIHIFAFGBPG currentItem;

		public bool scrollIntoView;

		public NPHEKAAIDDM feedbackSnapshot;

		public int waitedFrames;

		internal void ADFMJCBKNKG(object _)
		{
			if (_003C_003E4__this.KMJPFGJPCFB(generation))
			{
				_003C_003E4__this.OLMCMHGPBIL(target, currentItem, scrollIntoView);
			}
		}

		public KGIHOMMEADB()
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

		internal void AEJNCENPNOG(object _)
		{
			if (_003C_003E4__this.KMJPFGJPCFB(generation))
			{
				_003C_003E4__this.CBAEDLFMKLB(target, feedbackSnapshot, waitedFrames + 1, scrollIntoView);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HOGLMHIOCPI
	{
		public int generation;

		public AEMMAGNNCEO capturedZone;

		public int capturedIndex;

		public MEIPFEEBMBE capturedWeaponSlot;

		public ADJIAMLDHGO _003C_003E4__this;

		public HOGLMHIOCPI()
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

		internal void MMFCAJCPLFF(object _)
		{
			if (_003C_003E4__this.KMJPFGJPCFB(generation))
			{
				_003C_003E4__this.MNCDKAKEKFF?.CPCLEJNLKOE(capturedZone, capturedIndex, capturedWeaponSlot);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LDFNPIGDAOF
	{
		public Action<bool> completeDrop;

		public LDFNPIGDAOF()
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

		internal void HIGDOEHABCP(LIJGIKEGEAI completion)
		{
			completeDrop?.Invoke(completion.GGJJMCMGOBO);
		}
	}

	[CompilerGenerated]
	private sealed class ICIALFKHGPE
	{
		public ADJIAMLDHGO _003C_003E4__this;

		public int generation;

		public int slotIndex;

		internal void FFDFNEJINHO(object _)
		{
			if (_003C_003E4__this.KMJPFGJPCFB(generation))
			{
				_003C_003E4__this.BOLGKBNHIJM?.MEHIAHBDJNJ(slotIndex);
			}
		}

		public ICIALFKHGPE()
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

	private static readonly int HGNDEOCFBMD = Animator.StringToHash("FadeOut");

	private ONCELLAHMEC EKIFNCJAABB = new ONCELLAHMEC();

	private OLHHGGHMBEM MMACAGOKCKF;

	private DIEHIGIJJBF MNCDKAKEKFF;

	private IBMDKDADNHP JDLMMAFNIHI;

	private DMHAJONNMGG JLKAFNINKCJ;

	private DJCONEAELBK JIBDGFJIFMO;

	private LBOPOFJPNFD HJGAKLDIKHA;

	private NCEEKHKAMOD BGJLAFPINKK;

	private PDAEKOFCEBE GGLPDACGJPN;

	private OOBKANFKPLN DJLLMGDKBEC;

	private readonly OOIEEGGIECF CFHAEMGJDGO = new OOIEEGGIECF();

	private Action<bool> FFHLFIDOLJD;

	private int BDFEHIDAFHA = -1;

	private bool GJIGHJHNFGP;

	private int CJFKPJGLFCN = -1;

	private bool PBMHBPEKFDP;

	private int PEBDLKLOECF = -1;

	private bool KJLHHLOMPCL;

	private bool NKDKHJDOJPE;

	private bool PLPOHJPFCAG;

	private bool DDECDBIDNOH;

	private bool PBOFDLNDINP;

	private bool LFHAOOKJCAE;

	private HIHIFAFGBPG NFFIOELNLAP;

	private RectTransform IENHPKBENIL;

	private int IDMEIPLABEB;

	private DCFDDOJEJBE EIDDPGDLCHB;

	private PBIJIHAGHLO CHBAHFABGMM;

	private const int AJLKIFNBAAL = 30;

	private readonly Dictionary<AHDDEHJAKCM, CMELLOFHKDO> GIBHIJJNOJO = new Dictionary<AHDDEHJAKCM, CMELLOFHKDO>();

	private EFCOCGGDIFI JNLNELEEFJL;

	private DAOEFGHANHO FNBLIIBIPOP;

	private long CMNFCMJBAPM = -1L;

	private uint LMBGMGCNGGH;

	private bool BIEIGFJJDPO;

	private bool MHPOJFAJOCM;

	private bool MFGCICHIEMI;

	internal const string MKOAPFHOOAG = "ES/PlayerDetails/ESPlayerDetailsPackageItem.prefab";

	private GameObject LOMANNJKLPH;

	private GameObject JKBEMAEBOND;

	private CanvasGroup IPENGMFCFJB;

	private UISortingOrderController GHMCIIOCKFB;

	private UISortingOrderController JNFOOGMOLFL;

	private HIDInputBindMainPage KLDKBFMKJKF;

	private PEGBFOAECNI LBNOPFJOEFL;

	private LuaBindingNew FEFBJDPLGNI;

	private bool BDFLDPLJFNI;

	private RectTransform ECKBIGPENHE;

	private readonly Vector3[] OEIHOLAJJBO = new Vector3[4];

	private DNHOGGDJAMB CDCHLBGEKAL;

	private AJPHANBFPEK JDFBJOAHCEK;

	private DAOEFGHANHO BOLGKBNHIJM;

	private CNIDJNAKMND OLJGAOEMLEG;

	private RectTransform BCMCJPJBHGL;

	private bool EMHOAKBKBPK;

	private uint HAHJJEFLGEJ;

	private int DOHFECCFCMK = -1;

	private int JCKIDKKBOCP;

	public bool FHPKCCCJPNL => PBOFDLNDINP;

	public override string OIMGENJLJHB => "Bag";

	public override OEJACKPCJAB FKCKMFIFDGD
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private PBIJIHAGHLO HNHDGMGEMHF => CHBAHFABGMM ?? (CHBAHFABGMM = new FNDELNPLAFC());

	private DCFDDOJEJBE MOPHGBJFOIP => EIDDPGDLCHB ?? (EIDDPGDLCHB = new DCFDDOJEJBE(new OMCCDAPAOCD(this)));

	internal Transform NGJEELJBNFN
	{
		get
		{
			if (!(LOMANNJKLPH != null))
			{
				return null;
			}
			return LOMANNJKLPH.transform;
		}
	}

	public event Action<bool> OLIHJDOLLAA;

	private void MBEMLGGLCPB()
	{
		EKIFNCJAABB = null;
		MMACAGOKCKF = null;
		MNCDKAKEKFF = null;
		JDLMMAFNIHI = null;
		JLKAFNINKCJ = null;
		JIBDGFJIFMO = null;
		HJGAKLDIKHA = null;
		BGJLAFPINKK = null;
		GGLPDACGJPN = null;
		DJLLMGDKBEC = null;
		EIDDPGDLCHB = null;
		FFHLFIDOLJD = null;
		BDFEHIDAFHA = -1;
		GJIGHJHNFGP = false;
		CJFKPJGLFCN = -1;
		CDCHLBGEKAL = null;
		KJLHHLOMPCL = false;
		NKDKHJDOJPE = false;
		PLPOHJPFCAG = false;
		DDECDBIDNOH = false;
		LFHAOOKJCAE = false;
		NKEHDIOEMOC();
	}

	private void EJNEMMODOEN(GPJAEDPFLBP IMJEPJKHLDA, EKOFJMJNECE IEELGIJIDAL, bool GGDEDHHKGPD, PALJNICKNKO MGECHKNIMJO, NPHEKAAIDDM LMFOKGLHPDN)
	{
		if (GGDEDHHKGPD)
		{
			FKPMDEMLBMG(IMJEPJKHLDA, 0);
			CBAEDLFMKLB(IEELGIJIDAL, LMFOKGLHPDN, 0);
		}
		else
		{
			FKPMDEMLBMG(IMJEPJKHLDA, 0);
		}
	}

	private static bool GAKLBKAKIIN(EKOFJMJNECE IEELGIJIDAL, HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (!OEDJAIAEONJ.AFFJPPPMDLD)
		{
			if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL == MEIPFEEBMBE.Ammo)
			{
				return OEDJAIAEONJ.KOKKEMABOMA != 0;
			}
			return false;
		}
		return true;
	}

	private bool JEFBLJHCPEH()
	{
		if (CFHAEMGJDGO.ENOAAPCJDNH)
		{
			return !OOIEEGGIECF.GLADHHIACBA(CFHAEMGJDGO.FOGGPDJOKBP);
		}
		return false;
	}

	private bool CKLEHMAHBIO(EKOFJMJNECE IEELGIJIDAL)
	{
		if (EBOHDGGEAPP(IEELGIJIDAL, out var JCKLKPMBLED))
		{
			return JCKLKPMBLED;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null || IEELGIJIDAL.DMPHBCMIKDG < 0)
		{
			return false;
		}
		switch (IEELGIJIDAL.ENADOCEEBKN)
		{
		case AEMMAGNNCEO.MainBag:
		{
			if (eFCOCGGDIFI.LKBJPPDPODL(IEELGIJIDAL.DMPHBCMIKDG, out var OEDJAIAEONJ))
			{
				return !OEDJAIAEONJ.AFFJPPPMDLD;
			}
			return false;
		}
		case AEMMAGNNCEO.SafeBox:
		{
			if (eFCOCGGDIFI.IBPBMCJMHOH(IEELGIJIDAL.DMPHBCMIKDG, out var OEDJAIAEONJ3))
			{
				return !OEDJAIAEONJ3.AFFJPPPMDLD;
			}
			return false;
		}
		case AEMMAGNNCEO.Equipment:
		{
			if (eFCOCGGDIFI.OHCCKNEHHPO(IEELGIJIDAL.DMPHBCMIKDG, out var OEDJAIAEONJ2))
			{
				return !OEDJAIAEONJ2.AFFJPPPMDLD;
			}
			return false;
		}
		case AEMMAGNNCEO.Weapon:
		{
			if (IEELGIJIDAL.BCMMAKBMAKL != MEIPFEEBMBE.None && eFCOCGGDIFI.MNHLJHAFPFC(IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.BCMMAKBMAKL, out var OEDJAIAEONJ4))
			{
				return !OEDJAIAEONJ4.AFFJPPPMDLD;
			}
			return false;
		}
		case AEMMAGNNCEO.QuickBar:
		{
			List<HIHIFAFGBPG> list = eFCOCGGDIFI.BFGKPJFFPDE();
			if (list != null && IEELGIJIDAL.DMPHBCMIKDG < list.Count)
			{
				return !list.get_Item(IEELGIJIDAL.DMPHBCMIKDG).AFFJPPPMDLD;
			}
			return false;
		}
		case AEMMAGNNCEO.WeaponPlugin:
			return true;
		default:
			return false;
		}
	}

	private void IIIGEDEJFMC()
	{
		BOLGKBNHIJM?.DCIALPAMCIM(GFBEEHOFBJP);
	}

	private void LMLMPOBPJAA()
	{
		if (PLPOHJPFCAG && DJLLMGDKBEC != null && DJLLMGDKBEC.NFPCBJLKFBL())
		{
			Camera pKONBMECNDM = DOPCMNCHACH();
			Vector2 HOCCILHDMBC;
			if (Input.mouseScrollDelta.y != 0f)
			{
				DJLLMGDKBEC.PNDFNANGLFG(Input.mousePosition, pKONBMECNDM, KDPKBGNDFLA: true);
			}
			else if (PGHBPDANOHP(out HOCCILHDMBC))
			{
				DJLLMGDKBEC.PNDFNANGLFG(HOCCILHDMBC, pKONBMECNDM, KDPKBGNDFLA: false);
			}
		}
	}

	private void JEHKJPHIFLP()
	{
		BOLGKBNHIJM?.IEMPBEBGNEE();
		NHBAFONIGAG();
	}

	private void NHBAFONIGAG()
	{
		BOLGKBNHIJM?.ENGADFKMDHK(EFBEAHLFGJL.Solved, NBFLLOOIEMA: false);
		IMGJCKONECM.JIEKJGNMANP?.Invoke();
	}

	private void KABPBKBDLAG(CHNNJKNHILK JGNFBLIAMCK)
	{
		if (LIEHHGJCDIF(JGNFBLIAMCK).AFGHBBMPKNC && JGNFBLIAMCK.HJIBEKLKJEC)
		{
			ACBGAIFGGCP(JGNFBLIAMCK);
		}
	}

	private void EMIMBNMAOFP()
	{
		NFFIOELNLAP = HIHIFAFGBPG.KCACOICILOO;
		IENHPKBENIL = null;
		MMACAGOKCKF?.EMIMBNMAOFP();
	}

	public override void GCOIBHGFMOC()
	{
		DHOPONJPOAF();
		DKJOIIJIMHI();
		KDELDCJPAEA();
		MGILGGPLHHP();
		if (HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.CEMIHDNAOKB -= OKNCOCGLBJL;
			HJGAKLDIKHA.EEBNBHAKNDH -= PFEHMDCFCAA;
		}
		BGJLAFPINKK?.HODPFDFFGMB();
		HJGAKLDIKHA?.FKBEHNIDJED();
		EMIMBNMAOFP();
		GAECHPFAONK();
		EKIFNCJAABB?.HDOHIOILNED();
		AMAKFPFBGPF();
		MMACAGOKCKF?.MHEEICBDOEE();
		EKIFNCJAABB?.DFDGLBKDCCA();
		JDLMMAFNIHI?.MHEEICBDOEE();
		OLIHJDOLLAA = null;
		MBEMLGGLCPB();
	}

	private void NIDKGDFCGFO()
	{
		if (BOLGKBNHIJM == null)
		{
			PIPOGBLFIFH();
		}
		else
		{
			JDFBJOAHCEK?.NAFPBLLLBAE();
		}
		JDFBJOAHCEK?.FDCFJGFDDIL(MNCDKAKEKFF?.KNHEHGGCIGE ?? false);
	}

	private bool DBCFOGBHNFK()
	{
		if (BDFLDPLJFNI && PLPOHJPFCAG && IMGJCKONECM.GIHKAGKCKEL != null && IMGJCKONECM.GIHKAGKCKEL.AIKMPMJHOKM())
		{
			return IMGJCKONECM.GIHKAGKCKEL.LHDDJDPHNAC();
		}
		return false;
	}

	private void IEIMMJGAAJN()
	{
		if (!GJIGHJHNFGP)
		{
			return;
		}
		if (DJLLMGDKBEC == null || !DJLLMGDKBEC.FONLPDDIDNJ())
		{
			ALKFKNGIPGJ();
		}
		else if (!DDPADEAKBCI())
		{
			if (CJFKPJGLFCN < 0)
			{
				CJFKPJGLFCN = Time.frameCount;
			}
			else if (CJFKPJGLFCN < Time.frameCount)
			{
				OLIEDOMKLCN();
			}
		}
	}

	internal void ADBEDPHHIAH()
	{
		DHOPONJPOAF();
		MMACAGOKCKF?.IPCKPAHGACE();
		HJGAKLDIKHA?.KPGNPMFHDLM();
		PLPOHJPFCAG = false;
		DDECDBIDNOH = false;
		LFHAOOKJCAE = false;
		OACCJMAIILG();
		EMIMBNMAOFP();
		GAECHPFAONK();
		MMACAGOKCKF?.FOOOLPIBEPI();
		GGLPDACGJPN?.ADBEDPHHIAH();
		BGJLAFPINKK?.ANGCMEMJBKO(GJNDCOKIPLN: false);
	}

	public void DHGLLHMJKIL(Action<bool> GGCLJEADALM)
	{
		EMIMBNMAOFP();
		if (GGCLJEADALM != null)
		{
			if (FFHLFIDOLJD == GGCLJEADALM)
			{
				GGCLJEADALM(obj: true);
				return;
			}
			GAECHPFAONK();
			FFHLFIDOLJD = GGCLJEADALM;
			FFHLFIDOLJD(obj: true);
		}
	}

	private bool IJJGOMGCGMD(FILBJFEGLHE BLBAOLKJKLI)
	{
		if (EMHOAKBKBPK && BLBAOLKJKLI != null && BLBAOLKJKLI.BFPDEPBEOAK != BPFHHIAFMNM.WeightPuzzle && BLBAOLKJKLI.BFPDEPBEOAK != BPFHHIAFMNM.ItemPuzzle && HAHJJEFLGEJ == BLBAOLKJKLI.ALHIJNLHOHE && DOHFECCFCMK == BLBAOLKJKLI.FEOHJKIIAIF)
		{
			return JCKIDKKBOCP != PPPDMBIHKIF(BLBAOLKJKLI.GJNEHOJGGBA);
		}
		return true;
	}

	[CompilerGenerated]
	private void ODJHJFAENIC()
	{
		IMGJCKONECM.GIHKAGKCKEL?.MAOEINAPANH();
	}

	private void IJIFNAEBHON()
	{
		if (EBHIECIPIEF() && !BFHNJOHEMDK.GCMEBJMCLBO(JJBIPDIFJAP.OtherActions))
		{
			BOLGKBNHIJM?.BFDEFCOGPCA();
		}
	}

	private void PIPOGBLFIFH()
	{
		LuaBindingNew luaBindingNew = MMACAGOKCKF?.HJGHAKKNEHB;
		if (!(luaBindingNew == null))
		{
			JDFBJOAHCEK = new AJPHANBFPEK(luaBindingNew.transform, this);
			OLJGAOEMLEG = DJMHOCDONNO();
			BOLGKBNHIJM = new DAOEFGHANHO(JDFBJOAHCEK, this, OLJGAOEMLEG, HNHDGMGEMHF);
			BOLGKBNHIJM.FLLPOKCLHNI += JEHKJPHIFLP;
			EKIFNCJAABB.HEOGKCMOCPC(BOLGKBNHIJM);
			BCMCJPJBHGL = JDFBJOAHCEK.PBBOFCFIFIO;
			BOLGKBNHIJM.BNMIMODLHDJ();
		}
	}

	private bool EOBCNOKKDOF(EKOFJMJNECE IEELGIJIDAL, HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (JCFBEKBMEJI.AFHDFIAFOOI != null)
		{
			return JCFBEKBMEJI.AFHDFIAFOOI.EBCFNNBNCGM(IEELGIJIDAL, OEDJAIAEONJ, GGLPDACGJPN != null && GGLPDACGJPN.GIHBJHKCDEC());
		}
		return false;
	}

	internal static GameObject MHGNGDAFGBB(Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("DarKovResidentBag", typeof(RectTransform));
		gameObject.SetActive(value: false);
		gameObject.layer = NMMILDIJDLE.gameObject.layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.sizeDelta = Vector2.zero;
		rectTransform.localScale = Vector3.zero;
		CanvasGroup canvasGroup = gameObject.AddComponent<CanvasGroup>();
		canvasGroup.blocksRaycasts = false;
		canvasGroup.interactable = false;
		gameObject.AddComponent<UISortingOrderController>().enabled = false;
		HIDInputBindMainPage hIDInputBindMainPage = gameObject.AddComponent<HIDInputBindMainPage>();
		hIDInputBindMainPage.CommonEscSupport = true;
		hIDInputBindMainPage.LPGHBBNLIFA();
		if (NCLIFGJMABN.KMAGMOFBKMM() && !NCLIFGJMABN.LEHIDDCFGEA())
		{
			GFPSNavigableGrid gFPSNavigableGrid = gameObject.AddComponent<GFPSNavigableGrid>();
			if (gFPSNavigableGrid.data == null)
			{
				gFPSNavigableGrid.data = new NavGridData();
			}
			gFPSNavigableGrid.data.autoFindFirst = true;
			gFPSNavigableGrid.IIAIDHOLOLB(FDCJJFFPCJJ: true);
		}
		return gameObject;
	}

	private static bool KJPNBEBLLDN()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0x24*/;
	}

	internal bool INEOCLGPACC(JDOEBBAABDG AGFOOEIJDHF, RectTransform LPFCFCPOCMH)
	{
		if (LOMANNJKLPH == null || JKBEMAEBOND == null)
		{
			return false;
		}
		if (IMGJCKONECM.GIHKAGKCKEL != null && IMGJCKONECM.GIHKAGKCKEL != AGFOOEIJDHF)
		{
			throw new InvalidOperationException("The resident bag already has a dialog owner.");
		}
		IMGJCKONECM.EMKOHNOLFJN(AGFOOEIJDHF);
		JIBDGFJIFMO?.NGGCCIAGABF(AGFOOEIJDHF.MLLNNPOCEDM.transform);
		ECKBIGPENHE = LPFCFCPOCMH;
		JNFOOGMOLFL = AGFOOEIJDHF.MLLNNPOCEDM.GetComponent<UISortingOrderController>();
		GHMCIIOCKFB.enabled = true;
		GHMCIIOCKFB.PrefabRelativeSortingOrder = 1;
		GHMCIIOCKFB.CDGBJPIFIIN(JNFOOGMOLFL);
		KLDKBFMKJKF.IBNJIPPNIJI(AGFOOEIJDHF.HFAKLOGEFPC);
		KLDKBFMKJKF.BFGEOJCDCFD(AGFOOEIJDHF.LNLDGGEBFHI);
		return true;
	}

	private bool NACGGAFGOMD(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			if (!NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out var LAPAMFKFBEM) || LAPAMFKFBEM.ENADOCEEBKN == AEMMAGNNCEO.None)
			{
				return false;
			}
			IEELGIJIDAL = LAPAMFKFBEM;
		}
		return KPPIDEGHDGN(IEELGIJIDAL, AIEBAHMNNCD);
	}

	private bool JNBDCNFHLFD(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD, out bool DMABCFMOFHP)
	{
		DMABCFMOFHP = false;
		if (BOLGKBNHIJM == null || !BOLGKBNHIJM.LPKGOMMPKNJ(IEELGIJIDAL, AIEBAHMNNCD, LCJIOMGHFNF: true, out var LALDIAJMAIA))
		{
			return false;
		}
		DMABCFMOFHP = AKOBLOMDOHC(LALDIAJMAIA);
		if (DMABCFMOFHP && LALDIAJMAIA.HPJHGCMDJAB == OIHHGKKOHJB.LocalCompleted)
		{
			HNHDGMGEMHF.FPAPOHKMACF(OBKKFMJNPNJ.Release, AIEBAHMNNCD.HLBEMDFFEFE.KOKKEMABOMA);
		}
		return true;
	}

	private bool FANFAEHGDLK(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD != null)
		{
			if (AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.MainBag && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.SafeBox && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.TempBag && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.QuickBar && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.Equipment)
			{
				return AIEBAHMNNCD.FOGGPDJOKBP == AEMMAGNNCEO.Weapon;
			}
			return true;
		}
		return false;
	}

	private void BCPDADICNMM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		BGJLAFPINKK?.JFJANACKJJK(HOCCILHDMBC, PKONBMECNDM);
	}

	private bool EBOHDGGEAPP(EKOFJMJNECE IEELGIJIDAL, out bool JCKLKPMBLED)
	{
		JCKLKPMBLED = false;
		if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag || BOLGKBNHIJM == null)
		{
			return false;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (BOLGKBNHIJM.GNMCNKMNPBO)
		{
			HIHIFAFGBPG hIHIFAFGBPG = eFCOCGGDIFI?.DFICFNPOFCB(IEELGIJIDAL.DMPHBCMIKDG) ?? HIHIFAFGBPG.KCACOICILOO;
			JCKLKPMBLED = !hIHIFAFGBPG.AFFJPPPMDLD || hIHIFAFGBPG.DCNCKLOKFJM == JCGNEDCDKPI.Empty;
		}
		else
		{
			MLJMBAEDINK mLJMBAEDINK = BOLGKBNHIJM.JKBOINOLJAF;
			JCKLKPMBLED = mLJMBAEDINK == null || !OKMJPDGGFMN(mLJMBAEDINK, IEELGIJIDAL.DMPHBCMIKDG);
		}
		return true;
	}

	public void FHAFLNDCIPC(bool LNNJAJPDCIK)
	{
		GGLPDACGJPN?.JCNGJHMOBBE(LNNJAJPDCIK, PLPOHJPFCAG);
	}

	private bool IKPEKDNIGIN(IReadOnlyList<AEMMAGNNCEO> MMJDKIMAJHA, Vector2 HOCCILHDMBC, Camera PKONBMECNDM, EADFMPPKFAD AIEBAHMNNCD, out EKOFJMJNECE IEELGIJIDAL)
	{
		IEELGIJIDAL = EKOFJMJNECE.GBAGCEGMLIF;
		if (JIBDGFJIFMO != null)
		{
			return JIBDGFJIFMO.HFLEGMGKAML(MMJDKIMAJHA, HOCCILHDMBC, PKONBMECNDM, AIEBAHMNNCD, out IEELGIJIDAL);
		}
		return false;
	}

	private bool MGGPFAAINDH(EKOFJMJNECE IEELGIJIDAL)
	{
		if (!JEFBLJHCPEH() || IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.None || IEELGIJIDAL.DMPHBCMIKDG < 0)
		{
			return false;
		}
		return BNOFDOIMFDA(EFOJKLODKMN(IEELGIJIDAL));
	}

	private bool KIBNCHBMHFC(EKOFJMJNECE IEELGIJIDAL)
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		string ACDPFEEBAEG;
		if (eFCOCGGDIFI != null && JEFBLJHCPEH() && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.None && IEELGIJIDAL.DMPHBCMIKDG >= 0 && DCANEKNMLJD(eFCOCGGDIFI, IEELGIJIDAL))
		{
			return eFCOCGGDIFI.EGPOIKDAMIA(EFOJKLODKMN(IEELGIJIDAL), out ACDPFEEBAEG);
		}
		return false;
	}

	private void MGILGGPLHHP()
	{
		if (HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.GNGJECFEKEO -= KHCOPENBCHG;
		}
	}

	public bool MGPJGHFCIDJ(EKOFJMJNECE IEELGIJIDAL)
	{
		if (IBPNNNKJBIJ())
		{
			return true;
		}
		if (JEFBLJHCPEH())
		{
			return MGGPFAAINDH(IEELGIJIDAL);
		}
		if (MGGPFAAINDH(IEELGIJIDAL))
		{
			return true;
		}
		if (GGLPDACGJPN != null)
		{
			return GGLPDACGJPN.MGPJGHFCIDJ(IEELGIJIDAL);
		}
		return false;
	}

	private bool FOHCBJCAMII(EKOFJMJNECE NAPOICNDPCB, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (KJPNBEBLLDN())
		{
			return NFNIFBDDLIG(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
				DMPHBCMIKDG = -1
			}, AIEBAHMNNCD, out NAPOICNDPCB);
		}
		return FCKGEKJPFLJ(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
			DMPHBCMIKDG = 0,
			BCMMAKBMAKL = MEIPFEEBMBE.None
		}, AIEBAHMNNCD);
	}

	private void AKKNNJDMINO()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.Weapon, (EKOFJMJNECE IEELGIJIDAL) => (MNCDKAKEKFF == null) ? POEKHHPIFHJ.GBAGCEGMLIF : MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL), NACGGAFGOMD, HIPELNEMGHA: false, (EADFMPPKFAD dragData) => dragData != null && !BNGIIKOMADA.ODDGPKCJGLP(dragData.HLBEMDFFEFE.KOKKEMABOMA), NOKELILOMOF, CCHDLNAPFDI, GCKHLMFIPPM));
	}

	[CompilerGenerated]
	private void EJIHMNHHOAJ(List<AEMMAGNNCEO> LKOHAPIMMAG)
	{
		MNCDKAKEKFF?.ODHDIODBDCL(LKOHAPIMMAG);
	}

	[CompilerGenerated]
	private POEKHHPIFHJ JGCEMAPPJNA(EKOFJMJNECE IEELGIJIDAL)
	{
		if (MNCDKAKEKFF == null)
		{
			return POEKHHPIFHJ.GBAGCEGMLIF;
		}
		return MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL);
	}

	internal ADJIAMLDHGO(GameObject IIHMKDNGOAA, GameObject IEBFAKLECCE)
	{
		LOMANNJKLPH = IIHMKDNGOAA;
		JKBEMAEBOND = IEBFAKLECCE;
		IPENGMFCFJB = IIHMKDNGOAA.GetComponent<CanvasGroup>();
		GHMCIIOCKFB = IIHMKDNGOAA.GetComponent<UISortingOrderController>();
		KLDKBFMKJKF = IIHMKDNGOAA.GetComponent<HIDInputBindMainPage>();
		FEFBJDPLGNI = IEBFAKLECCE.GetComponent<LuaBindingNew>();
		CCOOIKDKIIJ(new PNEHINGOMOJ(null, default, FEFBJDPLGNI, null, IIHMKDNGOAA.transform, () =>
		{
			IMGJCKONECM.GIHKAGKCKEL?.NLDOADIGHNG();
		}));
		KLDKBFMKJKF.ExternalShowDelegate = DBCFOGBHNFK;
		KLDKBFMKJKF.GMNOJACAHDO(() =>
		{
			IMGJCKONECM.GIHKAGKCKEL?.MAOEINAPANH();
		});
		LBNOPFJOEFL = new PEGBFOAECNI(KLDKBFMKJKF, (bool KOKKONFAHHP) =>
		{
			IMGJCKONECM.GIHKAGKCKEL?.KNNPLOMBCOE(KOKKONFAHHP);
		}, DBCFOGBHNFK);
		IIHMKDNGOAA.SetActive(value: true);
		KLDKBFMKJKF.IJHDOHIDJAF();
	}

	private void DHOPONJPOAF()
	{
		IDMEIPLABEB++;
		EIDDPGDLCHB?.KLHCJCNOCMH();
		EIDDPGDLCHB = null;
		GIBHIJJNOJO?.Clear();
	}

	private bool DHAFGKHABID(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD != null && AIEBAHMNNCD.HLBEMDFFEFE.AFFJPPPMDLD)
		{
			return !BFHNJOHEMDK.ICJNMJHADKE;
		}
		return false;
	}

	private void ALKFKNGIPGJ()
	{
		GJIGHJHNFGP = false;
		CJFKPJGLFCN = -1;
	}

	public override void FJCKNDEFDKB()
	{
		PLPOHJPFCAG = true;
		DDECDBIDNOH = true;
		MMACAGOKCKF?.CDFDPLMBOKD();
		MMACAGOKCKF?.BGAKLKFDACP();
		MMACAGOKCKF?.AGHHMENBCAK(IDJOLHPECMD: true);
		CGOKAEGMCPN();
	}

	private void GAECHPFAONK()
	{
		FFHLFIDOLJD?.Invoke(obj: false);
		FFHLFIDOLJD = null;
		GGLPDACGJPN?.GEPLDHPBAKB();
		PILPDIJBEAB();
	}

	private POEKHHPIFHJ NFMAEKGOEBD(int JHEDMNCMIJJ)
	{
		if (JHEDMNCMIJJ < 0)
		{
			RectTransform rectTransform = MMACAGOKCKF?.PDEOJDGHFJG();
			if (rectTransform != null && rectTransform.gameObject.activeInHierarchy)
			{
				return POEKHHPIFHJ.AFJFBDFDAPO(rectTransform);
			}
			return POEKHHPIFHJ.AFJFBDFDAPO(MNCDKAKEKFF?.JFEOLNMNBJH(AEMMAGNNCEO.QuickBar));
		}
		RectTransform rectTransform2 = MMACAGOKCKF?.NFMAEKGOEBD(JHEDMNCMIJJ);
		if (rectTransform2 != null && rectTransform2.gameObject.activeInHierarchy)
		{
			return POEKHHPIFHJ.AFJFBDFDAPO(rectTransform2);
		}
		return POEKHHPIFHJ.CKJLBPBMKCJ(MNCDKAKEKFF?.NFMAEKGOEBD(JHEDMNCMIJJ));
	}

	private void AMNLELNBBEF()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.Discard, (EKOFJMJNECE _) => POEKHHPIFHJ.GBAGCEGMLIF, KPPIDEGHDGN, HIPELNEMGHA: false, DHAFGKHABID, CIOLMMFAHIA, null, null, DGEBKBMAJDH: true));
	}

	private void ACPNJCHCPBB()
	{
		if (!PLPOHJPFCAG || DJLLMGDKBEC == null || !DJLLMGDKBEC.NFPCBJLKFBL() || BDFEHIDAFHA == Time.frameCount || !PGHBPDANOHP(out var HOCCILHDMBC))
		{
			return;
		}
		Camera pKONBMECNDM = DOPCMNCHACH();
		if (DJLLMGDKBEC.LGFOEGDAPAI(HOCCILHDMBC, pKONBMECNDM))
		{
			return;
		}
		if (IKCNFFAGGMB(HOCCILHDMBC, pKONBMECNDM, out var OHMJKJNBOKD))
		{
			if (OHMJKJNBOKD)
			{
				PBMHBPEKFDP = true;
				PEBDLKLOECF = -1;
			}
		}
		else if (DJLLMGDKBEC.FONLPDDIDNJ())
		{
			GJIGHJHNFGP = true;
			CJFKPJGLFCN = -1;
		}
		else
		{
			OLIEDOMKLCN();
		}
	}

	internal void AJLAPNAAMPO()
	{
		if (!(LOMANNJKLPH == null))
		{
			JDOEBBAABDG jDOEBBAABDG = IMGJCKONECM.GIHKAGKCKEL;
			if (jDOEBBAABDG != null)
			{
				AFCIKELAKHA(jDOEBBAABDG);
			}
			jDOEBBAABDG?.OPKJPIPAFGA(this);
			LBNOPFJOEFL?.Dispose();
			LBNOPFJOEFL = null;
			KLDKBFMKJKF.ExternalShowDelegate = null;
			KLDKBFMKJKF.GMNOJACAHDO(null);
			KLDKBFMKJKF.IJHDOHIDJAF();
			if (KJLHHLOMPCL || MMACAGOKCKF != null)
			{
				GCOIBHGFMOC();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JKBEMAEBOND);
			UnityEngine.Object.Destroy(LOMANNJKLPH);
			JKBEMAEBOND = null;
			LOMANNJKLPH = null;
		}
	}

	[CompilerGenerated]
	private bool LIFIGEJAHLB()
	{
		return BOLGKBNHIJM?.MICCMAMIMIB() ?? false;
	}

	private void KLBONBGDFBE()
	{
		if (PBMHBPEKFDP && !DDPADEAKBCI())
		{
			if (PEBDLKLOECF < 0)
			{
				PEBDLKLOECF = Time.frameCount;
			}
			else if (PEBDLKLOECF < Time.frameCount)
			{
				OACCJMAIILG();
			}
		}
	}

	internal bool JLOBCCGBJGO()
	{
		if (LOMANNJKLPH == null || JKBEMAEBOND == null)
		{
			throw new InvalidOperationException("The resident bag was disposed during preload.");
		}
		if (!KJLHHLOMPCL)
		{
			LPGHBBNLIFA();
			LPPCEGJDNNF();
			ONHBKMAFMMK(KGLHBNLBMMA: true);
			return false;
		}
		if (!NKDKHJDOJPE)
		{
			if (DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.MFIOGNJJLCB == null || JCFBEKBMEJI.AFHDFIAFOOI == null)
			{
				return false;
			}
			EIADAMHJDBD();
			LPPCEGJDNNF();
			ONHBKMAFMMK(KGLHBNLBMMA: true);
			return false;
		}
		if (MNCDKAKEKFF != null && MNCDKAKEKFF.EOFDEJDGBAG)
		{
			return false;
		}
		if (MNCDKAKEKFF == null || !MNCDKAKEKFF.BHKNEMPIAEH)
		{
			throw new InvalidOperationException("Resident bag layout did not complete.");
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)JKBEMAEBOND.transform);
		MNCDKAKEKFF.NCMJKAKEEPL(BLIBIKINDEL: true);
		ONHBKMAFMMK(KGLHBNLBMMA: false);
		return true;
	}

	private ScrollListChild MKJKLIHFOOK()
	{
		return MMACAGOKCKF?.OMJGJEDOJBC();
	}

	ScrollListChild JJDOKEJBKHO.OMJGJEDOJBC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in MKJKLIHFOOK
		return this.MKJKLIHFOOK();
	}

	public bool HOFMLGIIKGD(int BGDOLMNJGOA, HIHIFAFGBPG MJECJKHAEEF)
	{
		return BNOFDOIMFDA(AJJHPCKPHJO.CPHAJOBJLKL(MELNFCGJEBN.DoubleClick, AEMMAGNNCEO.Weapon, BGDOLMNJGOA, MEIPFEEBMBE.Ammo, MJECJKHAEEF, EKOFJMJNECE.GBAGCEGMLIF, GIHBJHKCDEC(), PALJNICKNKO.DoubleClick));
	}

	private void OFKMCANPLDJ()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.QuickBar, (EKOFJMJNECE IEELGIJIDAL) => NFMAEKGOEBD(IEELGIJIDAL.DMPHBCMIKDG), KPPIDEGHDGN, HIPELNEMGHA: true, FANFAEHGDLK, FCKGEKJPFLJ, FOHCBJCAMII));
	}

	private void CNEFAHGNBBG()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.TempBag, BBDAMBAIGHK, KPPIDEGHDGN, HIPELNEMGHA: false, (EADFMPPKFAD dragData) => dragData != null && (dragData.FOGGPDJOKBP == AEMMAGNNCEO.QuickBar || dragData.FOGGPDJOKBP == AEMMAGNNCEO.TempBag || JPDLHBKKPBF(dragData.FOGGPDJOKBP)), FCKGEKJPFLJ, ICBPDBAKHFN, OKMLONAIMLH));
	}

	private CHNNJKNHILK NLAEEBDJBNC()
	{
		Vector2 hOCCILHDMBC = Input.mousePosition;
		Camera pKONBMECNDM = DOPCMNCHACH();
		if (JIBDGFJIFMO == null)
		{
			return CHNNJKNHILK.GBAGCEGMLIF;
		}
		return JIBDGFJIFMO.JJHFOMBKMDM(hOCCILHDMBC, pKONBMECNDM);
	}

	private void JIIOFKMNBIA()
	{
		if (HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.GNGJECFEKEO -= KHCOPENBCHG;
			HJGAKLDIKHA.GNGJECFEKEO += KHCOPENBCHG;
		}
	}

	private static int PPPDMBIHKIF(IReadOnlyList<HIHIFAFGBPG> FJCKKPPFOEF)
	{
		if (FJCKKPPFOEF == null || FJCKKPPFOEF.Count == 0)
		{
			return 0;
		}
		int num = 17;
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			HIHIFAFGBPG hIHIFAFGBPG = FJCKKPPFOEF.get_Item(i);
			num = num * 31 + hIHIFAFGBPG.FJLPDJOIEAI.GetHashCode();
			num = num * 31 + hIHIFAFGBPG.KOKKEMABOMA.GetHashCode();
			num = num * 31 + hIHIFAFGBPG.INBEPFFJIJG;
			num = num * 31 + hIHIFAFGBPG.BKLKONDMCFG;
			num = num * 31 + hIHIFAFGBPG.GOGJIKLCEGG;
			num = num * 31 + hIHIFAFGBPG.FDPOEANBGEB;
			num = num * 31 + hIHIFAFGBPG.EBIIFENCKDE;
			num = num * 31 + hIHIFAFGBPG.MFEDIPDEJIO;
			num = num * 31 + hIHIFAFGBPG.JJDBINEHHEK;
			num = num * 31 + (hIHIFAFGBPG.MDGMOALONOI ? 1 : 0);
		}
		return num;
	}

	private bool GKGPHBNAKPL(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD == null)
		{
			return false;
		}
		if (AIEBAHMNNCD.FOGGPDJOKBP == AEMMAGNNCEO.QuickBar)
		{
			return false;
		}
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return NACGGAFGOMD(IEELGIJIDAL, AIEBAHMNNCD);
		}
		if (KJPNBEBLLDN() && IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.MainBag && IEELGIJIDAL.DMPHBCMIKDG < 0)
		{
			if (NFNIFBDDLIG(IEELGIJIDAL, AIEBAHMNNCD, out var IEELGIJIDAL2))
			{
				return KPPIDEGHDGN(IEELGIJIDAL2, AIEBAHMNNCD);
			}
			return false;
		}
		if (KJPNBEBLLDN() && NGEAJLJJINL(IEELGIJIDAL.ENADOCEEBKN))
		{
			return KPPIDEGHDGN(IEELGIJIDAL, AIEBAHMNNCD);
		}
		return false;
	}

	[CompilerGenerated]
	private void ELENKMHELHA(bool KOKKONFAHHP)
	{
		IMGJCKONECM.GIHKAGKCKEL?.KNNPLOMBCOE(KOKKONFAHHP);
	}

	public void EKNPEFOMMPO(LKBDNFLEOMD HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK, Action<bool> KBABNGFNGEN)
	{
		if (HFNFOEKEPCP != null && HJGAKLDIKHA != null && OEDJAIAEONJ.AFFJPPPMDLD)
		{
			HJGAKLDIKHA.HGFDPDNEPPB(HFNFOEKEPCP, OEDJAIAEONJ, BGDOLMNJGOA, KMGKMBGJOCK, KBABNGFNGEN);
		}
	}

	public bool GFBEEHOFBJP(EKOFJMJNECE IEELGIJIDAL)
	{
		if (JEFBLJHCPEH())
		{
			return KIBNCHBMHFC(IEELGIJIDAL);
		}
		if (KIBNCHBMHFC(IEELGIJIDAL))
		{
			return true;
		}
		if (GGLPDACGJPN != null)
		{
			return GGLPDACGJPN.GFBEEHOFBJP(IEELGIJIDAL);
		}
		return false;
	}

	private void FOMEONIBLHE()
	{
		GJLLHNIDDDH gJLLHNIDDDH = ICNIPAJJIFC(MMACAGOKCKF.AIADMCNOJME);
		GJLLHNIDDDH gJLLHNIDDDH2 = ICNIPAJJIFC(MMACAGOKCKF.CGCGKPOLJKK);
		DPGGMDJGCNH jBHMHFFBJLF = INFLNCKEKPL(MMACAGOKCKF.NALMFCKAJIG);
		if (gJLLHNIDDDH != null && gJLLHNIDDDH2 != null)
		{
			DJLLMGDKBEC = new OOBKANFKPLN(gJLLHNIDDDH, gJLLHNIDDDH2, jBHMHFFBJLF, IMGJCKONECM.JIEKJGNMANP, DOMOCEDGHBM, GAECHPFAONK, (bool KGLHBNLBMMA) =>
			{
				BOLGKBNHIJM?.JDJCPGIGDNL(KGLHBNLBMMA);
			});
			EKIFNCJAABB.HEOGKCMOCPC(DJLLMGDKBEC);
			DJLLMGDKBEC.BNMIMODLHDJ();
		}
	}

	public void BHCAKNNPNIC()
	{
		EMIMBNMAOFP();
		GAECHPFAONK();
	}

	private void AMAKFPFBGPF()
	{
		if (BOLGKBNHIJM != null)
		{
			BOLGKBNHIJM.FLLPOKCLHNI -= JEHKJPHIFLP;
		}
		OLJGAOEMLEG?.GCOIBHGFMOC();
		JIBDGFJIFMO?.NKEHDIOEMOC();
	}

	private void LGIMMOIAEJC(IKLFLDNFNEF CJEEBPIAIHK)
	{
		CBAEDLFMKLB(CJEEBPIAIHK.KKGEHCPMFDC, new NPHEKAAIDDM
		{
			PIGBKLHFGHF = CJEEBPIAIHK.HDIMNFFLLNH,
			HLBEMDFFEFE = CJEEBPIAIHK.JDGEEPJCNBK
		}, 0, CJEEBPIAIHK.HBCPCMCHKAA);
	}

	public bool NHIALCOCIDK(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI)
	{
		return NHIALCOCIDK(IMJEPJKHLDA, FBGBLGMJDKI, null);
	}

	private void AOHHOMOHLDP()
	{
		EMHOAKBKBPK = false;
		HAHJJEFLGEJ = 0u;
		DOHFECCFCMK = -1;
		JCKIDKKBOCP = 0;
	}

	private static bool OKMJPDGGFMN(MLJMBAEDINK MJCKAFAFJCH, int MFKPKHGPOCK)
	{
		for (int i = 0; i < MJCKAFAFJCH.GKGCFLDIIOG.Count; i++)
		{
			if (MJCKAFAFJCH.GKGCFLDIIOG.get_Item(i).IHAMPONAFPJ == MFKPKHGPOCK)
			{
				return true;
			}
		}
		return false;
	}

	private bool AKOBLOMDOHC(EFLAOGDCAFB LALDIAJMAIA)
	{
		switch (LALDIAJMAIA.HPJHGCMDJAB)
		{
		case OIHHGKKOHJB.Rejected:
			PHMMPDHDMEH(LALDIAJMAIA);
			return false;
		case OIHHGKKOHJB.LocalCompleted:
			return true;
		case OIHHGKKOHJB.ForwardBagAction:
		{
			LDFNPIGDAOF CS_0024_003C_003E8__locals2 = new LDFNPIGDAOF();
			CS_0024_003C_003E8__locals2.completeDrop = BOLGKBNHIJM?.PPPDGDKOFFM(LALDIAJMAIA.KDCLMONKAND);
			return BNOFDOIMFDA(LALDIAJMAIA.MGBMEOHNEEK, (LIJGIKEGEAI completion) =>
			{
				CS_0024_003C_003E8__locals2.completeDrop?.Invoke(completion.GGJJMCMGOBO);
			});
		}
		default:
			return false;
		}
	}

	private void GDAAFLNIKLK()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		IFKGKJIPCAB iFKGKJIPCAB = eFCOCGGDIFI?.NIPCPBBNHPI();
		if (eFCOCGGDIFI == null || iFKGKJIPCAB == null || iFKGKJIPCAB.EDCLJKGNOLE.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(iFKGKJIPCAB.EDCLJKGNOLE.Count);
		bool mDGMOALONOI = false;
		for (int i = 0; i < iFKGKJIPCAB.EDCLJKGNOLE.Count; i++)
		{
			if (!OOJHJOOEOGN.HDJCHJMLFLD(iFKGKJIPCAB.EDCLJKGNOLE.get_Item(i).HLBEMDFFEFE))
			{
				list.Add(i);
				if (!iFKGKJIPCAB.EDCLJKGNOLE.get_Item(i).OCPCPAPOHFG)
				{
					mDGMOALONOI = true;
				}
			}
		}
		eFCOCGGDIFI.AHEAFAHJIJJ(list, mDGMOALONOI);
	}

	private bool GCKHLMFIPPM(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		EKOFJMJNECE LAPAMFKFBEM;
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out LAPAMFKFBEM);
		}
		if (AIEBAHMNNCD != null && IEELGIJIDAL.DMPHBCMIKDG >= 0 && (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin || (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && KIGFIGGANEF(AIEBAHMNNCD.HLBEMDFFEFE, out var KMGKMBGJOCK) && PABELFHAFMA.GKCIBCALDKA(KMGKMBGJOCK))))
		{
			return NHLNKIHAKBE(new EKOFJMJNECE
			{
				ENADOCEEBKN = IEELGIJIDAL.ENADOCEEBKN,
				DMPHBCMIKDG = IEELGIJIDAL.DMPHBCMIKDG
			}, AIEBAHMNNCD, out LAPAMFKFBEM);
		}
		if (AIEBAHMNNCD != null && AIEBAHMNNCD.HLBEMDFFEFE.AFFJPPPMDLD && IEELGIJIDAL.DMPHBCMIKDG >= 0 && IEELGIJIDAL.ENADOCEEBKN == AIEBAHMNNCD.FOGGPDJOKBP && IEELGIJIDAL.DMPHBCMIKDG == AIEBAHMNNCD.ALDJLCIHILA)
		{
			if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && PABELFHAFMA.GKCIBCALDKA(IEELGIJIDAL.BCMMAKBMAKL) && IEELGIJIDAL.BCMMAKBMAKL == AIEBAHMNNCD.BCMMAKBMAKL)
			{
				return true;
			}
			if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin && IEELGIJIDAL.MKFFCONPOEJ != LCBANOFJPJE.None && IEELGIJIDAL.MKFFCONPOEJ == AIEBAHMNNCD.MKFFCONPOEJ)
			{
				return true;
			}
		}
		if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.WeaponPlugin)
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		return AKAOLCEJBPN(IEELGIJIDAL, AIEBAHMNNCD);
	}

	private void DNHBBGKILAN(EKOFJMJNECE IEELGIJIDAL, bool IDJOLHPECMD)
	{
		((IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.QuickBar) ? NFMAEKGOEBD(IEELGIJIDAL.DMPHBCMIKDG) : ((IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Weapon && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.WeaponPlugin) ? (MNCDKAKEKFF?.LDBAHJLPNHA(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF) : (MNCDKAKEKFF?.PCDAFINCNCL(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF))).KHHAIAPMDAF(IDJOLHPECMD, IDJOLHPECMD, OKOFJJMGFKA: false, PBKIFHNHAEO: true);
	}

	private void EMLDDBHGCFG(FILBJFEGLHE BLBAOLKJKLI)
	{
		string PGJKIKKCAPJ = "Temp bag param is null.";
		if (BLBAOLKJKLI == null || !BLBAOLKJKLI.PMHNADPCLIN(out PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[BagSubPanel] Invalid temp bag param: " + PGJKIKKCAPJ);
			return;
		}
		DHOPONJPOAF();
		JLKAFNINKCJ?.JCNGJHMOBBE(LNNJAJPDCIK: true);
		bool flag = GGLPDACGJPN?.JCNGJHMOBBE(LNNJAJPDCIK: true, LDMHEHEFKNL: false) ?? false;
		JDLMMAFNIHI?.AGHHMENBCAK(IDJOLHPECMD: false);
		bool flag2 = IJJGOMGCGMD(BLBAOLKJKLI);
		MMACAGOKCKF?.AGHHMENBCAK(IDJOLHPECMD: true);
		EKIFNCJAABB.HMEDFPFPEAH("MainBag");
		bool flag3 = DANFIMCDDNH();
		BOLGKBNHIJM?.CJINIBIHACP(BLBAOLKJKLI);
		BOLGKBNHIJM?.EEMLEHBIGFP();
		bool flag4 = flag2 || !(BOLGKBNHIJM?.GNMCNKMNPBO ?? true);
		JDFBJOAHCEK?.OHAKLFNBKDL();
		try
		{
			BOLGKBNHIJM?.HFGGJPDOAKG(flag4);
			EKIFNCJAABB.HGOHECHPDNE("BagDetail");
			if (!flag3 & flag)
			{
				EKIFNCJAABB.BJKJLDGBGOL("MainBag");
			}
		}
		finally
		{
			JDFBJOAHCEK?.NGDEFCEECAA();
		}
		if (flag4)
		{
			ELHGKAKKFJD(BLBAOLKJKLI);
		}
		LPFPECHIOOE();
	}

	[CompilerGenerated]
	private POEKHHPIFHJ PBDFMCAAHHI(EKOFJMJNECE IEELGIJIDAL)
	{
		return MNCDKAKEKFF?.LDBAHJLPNHA(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF;
	}

	private void CCKFFECOCJN()
	{
		HCMBEJCPAOB();
		KDELDCJPAEA();
		MGILGGPLHHP();
		if (HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.CEMIHDNAOKB -= OKNCOCGLBJL;
			HJGAKLDIKHA.EEBNBHAKNDH -= PFEHMDCFCAA;
		}
		HJGAKLDIKHA?.FKBEHNIDJED();
		HJGAKLDIKHA = new LBOPOFJPNFD(IMGJCKONECM.FDDBKBEGBNL, IKPEKDNIGIN, new HEEIEAEHNPD(), GKGPHBNAKPL, HNHDGMGEMHF, MMACAGOKCKF, AEHCCNBCIFD, DNHBBGKILAN, (List<AEMMAGNNCEO> LKOHAPIMMAG) =>
		{
			MNCDKAKEKFF?.ODHDIODBDCL(LKOHAPIMMAG);
		}, GBKMBGHHLJG, BOABCIIFMFL);
		HJGAKLDIKHA.EJBIOOEPHDH += KHNOLFDBEOI;
		HJGAKLDIKHA.CEMIHDNAOKB += OKNCOCGLBJL;
		HJGAKLDIKHA.EEBNBHAKNDH += PFEHMDCFCAA;
		JIIOFKMNBIA();
		AMNLELNBBEF();
		OFKMCANPLDJ();
		CIELNEGNDNG();
		AKKNNJDMINO();
		EDAFOIGGAEN();
		MOFBIBGAAJP();
		NNNONKMLAAA();
		CNEFAHGNBBG();
	}

	private void DHLJINAAGDL()
	{
		if (MMACAGOKCKF != null)
		{
			ALHKKCKKECL cPPNEEJEDKF = ALHKKCKKECL.KCACOICILOO;
			if (JCNNGIBCELJ() && !DIECLBJNOND())
			{
				cPPNEEJEDKF = LIEHHGJCDIF(NLAEEBDJBNC());
			}
			cPPNEEJEDKF.BGOFPJJCCLG = PLPOHJPFCAG && IMGJCKONECM != null && IMGJCKONECM.JFJACGAEODM && (BOLGKBNHIJM?.BACILOFMBGK ?? false);
			MMACAGOKCKF.NIEFPLENLKP(cPPNEEJEDKF);
		}
	}

	public bool DPKHFLBHPIH()
	{
		return CDCHLBGEKAL?.DMEHPPIGIFF() ?? false;
	}

	private Camera DOPCMNCHACH()
	{
		if (IMGJCKONECM == null || !(IMGJCKONECM.FDDBKBEGBNL != null))
		{
			return null;
		}
		return IMGJCKONECM.FDDBKBEGBNL.GetComponentInParent<Canvas>()?.worldCamera;
	}

	private void DJOOKLLNMOM()
	{
		ScrollListChild scrollListChild = (IMGJCKONECM.JFJACGAEODM ? MMACAGOKCKF.BIJEGFPKCGO : MMACAGOKCKF.JGFHKAIIBFH);
		scrollListChild.PNIJEOPHBEE();
		scrollListChild.KJKHOEOBEPE(JLDANEKNAAH: true);
		LuaBindingNew component = scrollListChild.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		if (!(component == null))
		{
			MNCDKAKEKFF = new DIEHIGIJJBF(component.transform, this);
			GGLPDACGJPN = new PDAEKOFCEBE(MNCDKAKEKFF, this);
			JLKAFNINKCJ = new DMHAJONNMGG(MNCDKAKEKFF, null);
			MNCDKAKEKFF.EKNJHBGDJPL(JLKAFNINKCJ);
			EKIFNCJAABB.HEOGKCMOCPC(GGLPDACGJPN);
		}
	}

	private bool DCANEKNMLJD(EFCOCGGDIFI GPCMDMHHFIH, EKOFJMJNECE IEELGIJIDAL)
	{
		HIHIFAFGBPG hLBEMDFFEFE = CFHAEMGJDGO.FOGGPDJOKBP.HLBEMDFFEFE;
		if (!OOJHJOOEOGN.NEOOFCJACGA(hLBEMDFFEFE) || IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Equipment)
		{
			return true;
		}
		if (GPCMDMHHFIH.PLAECOPFPMI(IEELGIJIDAL, out var OEDJAIAEONJ))
		{
			return AKDFOIBPNNM.FIJHJAPGDAJ(OEDJAIAEONJ, hLBEMDFFEFE);
		}
		return false;
	}

	private void PFEHMDCFCAA(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD != null)
		{
			MNCDKAKEKFF?.BPMOIHNOLAL(AIEBAHMNNCD.HLBEMDFFEFE);
		}
	}

	public void GBFHDHBEEDN(HIHIFAFGBPG OEDJAIAEONJ, int BGDOLMNJGOA, MEIPFEEBMBE ABPIIJDOEPO, RectTransform GOPJEDPDFCE)
	{
		ALKFKNGIPGJ();
		EMIMBNMAOFP();
		GPJAEDPFLBP iMJEPJKHLDA = new GPJAEDPFLBP
		{
			FOGGPDJOKBP = AEMMAGNNCEO.Weapon,
			ALDJLCIHILA = BGDOLMNJGOA,
			BCMMAKBMAKL = ABPIIJDOEPO,
			MKFFCONPOEJ = LCBANOFJPJE.None,
			HLBEMDFFEFE = OEDJAIAEONJ
		};
		if (!OOIEEGGIECF.GLADHHIACBA(iMJEPJKHLDA) && DJLLMGDKBEC != null && DJLLMGDKBEC.NFPCBJLKFBL() && CFHAEMGJDGO.PHPCCOMOIIE(iMJEPJKHLDA))
		{
			OLIEDOMKLCN();
			return;
		}
		EKIFNCJAABB?.HMEDFPFPEAH("BagDetail");
		DJLLMGDKBEC?.NCIAOADBGBN(OEDJAIAEONJ, AEMMAGNNCEO.Weapon, GOPJEDPDFCE, PHDCIMGMGJH: false, BGDOLMNJGOA, ABPIIJDOEPO);
		if (OOIEEGGIECF.GLADHHIACBA(iMJEPJKHLDA))
		{
			CFHAEMGJDGO.NIJCKENBIHJ();
		}
		else
		{
			CFHAEMGJDGO.FEFCMDCNIAL(iMJEPJKHLDA);
		}
		BDFEHIDAFHA = Time.frameCount;
	}

	private void ONHBKMAFMMK(bool KGLHBNLBMMA)
	{
		((NFLGCFOPDNM)MNCDKAKEKFF)?.IFDNLPAILNI.KJKHOEOBEPE(KGLHBNLBMMA);
		JDLMMAFNIHI?.IFDNLPAILNI.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private static bool KIGFIGGANEF(HIHIFAFGBPG OEDJAIAEONJ, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		KMGKMBGJOCK = MEIPFEEBMBE.None;
		if (OOJHJOOEOGN.HLJCNGGINLH(OEDJAIAEONJ))
		{
			KMGKMBGJOCK = MEIPFEEBMBE.GunWeapon;
			return true;
		}
		if (OOJHJOOEOGN.JKICELBNAPJ(OEDJAIAEONJ))
		{
			KMGKMBGJOCK = MEIPFEEBMBE.Ammo;
			return true;
		}
		if (HPDLAPLJAAE.ILMOFNHLDAB(OEDJAIAEONJ.KOKKEMABOMA, out var CGIPCBMGCGC))
		{
			return HPDLAPLJAAE.FIOGADJHHBI(CGIPCBMGCGC, out KMGKMBGJOCK);
		}
		return false;
	}

	private GFButton KPGMAKEDPOO()
	{
		return MMACAGOKCKF?.FMBBAMHDODP();
	}

	GFButton JJDOKEJBKHO.FMBBAMHDODP()
	{
		//ILSpy generated this explicit interface implementation from .override directive in KPGMAKEDPOO
		return this.KPGMAKEDPOO();
	}

	private void BBNFCMENAHK()
	{
		if (!DALOLDHOHLJ())
		{
			EIADAMHJDBD();
		}
	}

	private bool DOPGJDPOJAL()
	{
		if (GGLPDACGJPN != null)
		{
			return GGLPDACGJPN.GIHBJHKCDEC();
		}
		return false;
	}

	public bool PJNCICNOIKO(long FJLPDJOIEAI)
	{
		if (DOPGJDPOJAL())
		{
			return BOLGKBNHIJM?.DHOMBNLBFDA(FJLPDJOIEAI) ?? false;
		}
		return false;
	}

	private AJJHPCKPHJO EFOJKLODKMN(EKOFJMJNECE IEELGIJIDAL)
	{
		GPJAEDPFLBP gPJAEDPFLBP = CFHAEMGJDGO.FOGGPDJOKBP;
		if (gPJAEDPFLBP.FOGGPDJOKBP != AEMMAGNNCEO.WeaponPlugin)
		{
			return AJJHPCKPHJO.CPHAJOBJLKL(MELNFCGJEBN.DragDrop, gPJAEDPFLBP.FOGGPDJOKBP, gPJAEDPFLBP.ALDJLCIHILA, gPJAEDPFLBP.BCMMAKBMAKL, gPJAEDPFLBP.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), PALJNICKNKO.DetailButton);
		}
		return AJJHPCKPHJO.GBMNFPDKFLP(MELNFCGJEBN.DragDrop, gPJAEDPFLBP.ALDJLCIHILA, gPJAEDPFLBP.MKFFCONPOEJ, gPJAEDPFLBP.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), PALJNICKNKO.DetailButton);
	}

	private void OACCJMAIILG()
	{
		PBMHBPEKFDP = false;
		PEBDLKLOECF = -1;
	}

	private static EKOFJMJNECE HGNDPDCJKEF(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO, LCBANOFJPJE EECFEOEKDHI = LCBANOFJPJE.None)
	{
		return new EKOFJMJNECE
		{
			ENADOCEEBKN = NAALIKDNMLM,
			DMPHBCMIKDG = MFKPKHGPOCK,
			BCMMAKBMAKL = ABPIIJDOEPO,
			MKFFCONPOEJ = EECFEOEKDHI
		};
	}

	private bool OKPIPJGMMFL(GPJAEDPFLBP IMJEPJKHLDA)
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null)
		{
			return true;
		}
		if (!eFCOCGGDIFI.KLEJLFBDNLN(IMJEPJKHLDA.FOGGPDJOKBP, IMJEPJKHLDA.ALDJLCIHILA, out var _, out var OEDJAIAEONJ))
		{
			return IMJEPJKHLDA.HLBEMDFFEFE.AFFJPPPMDLD;
		}
		return !PIGLIHLCPFM(IMJEPJKHLDA.HLBEMDFFEFE, OEDJAIAEONJ);
	}

	private void GPCCJMLAFHI(EADFMPPKFAD AIEBAHMNNCD, EKOFJMJNECE IEELGIJIDAL)
	{
		if (AIEBAHMNNCD != null)
		{
			GPJAEDPFLBP iMJEPJKHLDA = new GPJAEDPFLBP
			{
				FOGGPDJOKBP = AIEBAHMNNCD.FOGGPDJOKBP,
				ALDJLCIHILA = AIEBAHMNNCD.ALDJLCIHILA,
				BCMMAKBMAKL = AIEBAHMNNCD.BCMMAKBMAKL,
				MKFFCONPOEJ = AIEBAHMNNCD.MKFFCONPOEJ,
				HLBEMDFFEFE = AIEBAHMNNCD.HLBEMDFFEFE
			};
			KKPHLJGIEPA(iMJEPJKHLDA, IEELGIJIDAL, GGDEDHHKGPD: false);
		}
	}

	private void BLPMIFMDJHB()
	{
		MMACAGOKCKF = new OLHHGGHMBEM(JKBEMAEBOND.transform, this);
	}

	public void OLIEDOMKLCN()
	{
		ALKFKNGIPGJ();
		CFHAEMGJDGO.NIJCKENBIHJ();
		GAECHPFAONK();
		DJLLMGDKBEC?.BNMIMODLHDJ();
	}

	private void DMNBLDGAGBO(bool AKCGDMPJNAA)
	{
		MMACAGOKCKF?.JCLJMHAELGM(AKCGDMPJNAA);
		JDFBJOAHCEK?.FDCFJGFDDIL(AKCGDMPJNAA);
	}

	void JJDOKEJBKHO.AKLJAKCOFEJ(bool AKCGDMPJNAA)
	{
		//ILSpy generated this explicit interface implementation from .override directive in DMNBLDGAGBO
		this.DMNBLDGAGBO(AKCGDMPJNAA);
	}

	private ALHKKCKKECL LIEHHGJCDIF(CHNNJKNHILK JGNFBLIAMCK)
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		ALHKKCKKECL result = ((eFCOCGGDIFI != null && !DIECLBJNOND()) ? eFCOCGGDIFI.FKKKJNAHAMA(JGNFBLIAMCK, NNCCFAPGPHB(), EBHIECIPIEF()) : ALHKKCKKECL.KCACOICILOO);
		result.BGOFPJJCCLG = BOLGKBNHIJM?.BACILOFMBGK ?? false;
		return result;
	}

	private bool NHLNKIHAKBE(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD, out EKOFJMJNECE LAPAMFKFBEM)
	{
		LAPAMFKFBEM = EKOFJMJNECE.GBAGCEGMLIF;
		if (AIEBAHMNNCD != null && JCFBEKBMEJI.AFHDFIAFOOI != null)
		{
			return JCFBEKBMEJI.AFHDFIAFOOI.NHLNKIHAKBE(AIEBAHMNNCD.HLBEMDFFEFE, IEELGIJIDAL, out LAPAMFKFBEM);
		}
		return false;
	}

	public void CPMFFJBHONB(EKOFJMJNECE IEELGIJIDAL)
	{
		if (!IBPNNNKJBIJ() && (!KIBNCHBMHFC(IEELGIJIDAL) || !MGGPFAAINDH(IEELGIJIDAL)))
		{
			if (GGLPDACGJPN != null && GGLPDACGJPN.GFBEEHOFBJP(IEELGIJIDAL) && GGLPDACGJPN.EFINBEHLNFA(out var IMJEPJKHLDA, out var FBGBLGMJDKI, out var _))
			{
				OLLFFCNFBAJ(IMJEPJKHLDA, FBGBLGMJDKI, IEELGIJIDAL);
			}
			else if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.MainBag && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag)
			{
				GGLPDACGJPN?.NOEIPMNCBPD(IEELGIJIDAL);
				NGFAKPGDHDB(IEELGIJIDAL, EOBCNOKKDOF);
			}
		}
	}

	private void FKPMDEMLBMG(GPJAEDPFLBP IMJEPJKHLDA, int AGKMMFLFEFP)
	{
		NPHEKAAIDDM lMFOKGLHPDN = new NPHEKAAIDDM
		{
			PIGBKLHFGHF = IMJEPJKHLDA.HLBEMDFFEFE.AFFJPPPMDLD,
			HLBEMDFFEFE = IMJEPJKHLDA.HLBEMDFFEFE
		};
		CBAEDLFMKLB(HGNDPDCJKEF(IMJEPJKHLDA.FOGGPDJOKBP, IMJEPJKHLDA.ALDJLCIHILA, IMJEPJKHLDA.BCMMAKBMAKL, IMJEPJKHLDA.MKFFCONPOEJ), lMFOKGLHPDN, AGKMMFLFEFP, FJAIBKIKPOK: false);
		if (IMJEPJKHLDA.DPKHKCKJIAF != AEMMAGNNCEO.None && (IMJEPJKHLDA.DPKHKCKJIAF != IMJEPJKHLDA.FOGGPDJOKBP || IMJEPJKHLDA.INLHKCBDHGO != IMJEPJKHLDA.ALDJLCIHILA))
		{
			CBAEDLFMKLB(HGNDPDCJKEF(IMJEPJKHLDA.DPKHKCKJIAF, IMJEPJKHLDA.INLHKCBDHGO, IMJEPJKHLDA.BCMMAKBMAKL, IMJEPJKHLDA.MKFFCONPOEJ), lMFOKGLHPDN, AGKMMFLFEFP, FJAIBKIKPOK: false);
		}
	}

	[CompilerGenerated]
	private void ILPJAKFLEFI()
	{
		IMGJCKONECM.GIHKAGKCKEL?.NLDOADIGHNG();
	}

	private void AENHEBGALLG()
	{
		ScrollListChild scrollListChild = MMACAGOKCKF?.BLKNJKKFIKC();
		if (scrollListChild != null)
		{
			scrollListChild.PNIJEOPHBEE();
			Transform transform = scrollListChild.JBJILGPFMHJ();
			if (transform != null)
			{
				transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
				JDLMMAFNIHI = new IBMDKDADNHP(transform, IMGJCKONECM.JFJACGAEODM);
			}
		}
		JLKAFNINKCJ = new DMHAJONNMGG(MNCDKAKEKFF, JDLMMAFNIHI);
		MNCDKAKEKFF?.EKNJHBGDJPL(JLKAFNINKCJ);
	}

	public void JFCKMCMPJAO(HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, RectTransform GOPJEDPDFCE, bool PHDCIMGMGJH, int FBGBLGMJDKI = -1, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		ALKFKNGIPGJ();
		EMIMBNMAOFP();
		MEIPFEEBMBE mEIPFEEBMBE = ((!((IMJEPJKHLDA == AEMMAGNNCEO.Weapon) & PHDCIMGMGJH)) ? ABPIIJDOEPO : MEIPFEEBMBE.GunWeapon);
		GPJAEDPFLBP iMJEPJKHLDA = new GPJAEDPFLBP
		{
			FOGGPDJOKBP = IMJEPJKHLDA,
			ALDJLCIHILA = ((FBGBLGMJDKI >= 0) ? FBGBLGMJDKI : OEDJAIAEONJ.JFDBEBMJNEE),
			BCMMAKBMAKL = mEIPFEEBMBE,
			MKFFCONPOEJ = LCBANOFJPJE.None,
			HLBEMDFFEFE = OEDJAIAEONJ
		};
		if (!OOIEEGGIECF.GLADHHIACBA(iMJEPJKHLDA) && DJLLMGDKBEC != null && DJLLMGDKBEC.NFPCBJLKFBL() && CFHAEMGJDGO.PHPCCOMOIIE(iMJEPJKHLDA))
		{
			OLIEDOMKLCN();
			return;
		}
		EKIFNCJAABB?.HMEDFPFPEAH("BagDetail");
		int num;
		if (IMJEPJKHLDA == AEMMAGNNCEO.TempBag)
		{
			DAOEFGHANHO bOLGKBNHIJM = BOLGKBNHIJM;
			if (bOLGKBNHIJM == null || bOLGKBNHIJM.BFPDEPBEOAK != BPFHHIAFMNM.WeightPuzzle)
			{
				DAOEFGHANHO bOLGKBNHIJM2 = BOLGKBNHIJM;
				num = ((bOLGKBNHIJM2 != null && bOLGKBNHIJM2.BFPDEPBEOAK == BPFHHIAFMNM.ItemPuzzle) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
		}
		else
		{
			num = 0;
		}
		bool mMCCHKPCDFC = (byte)num != 0;
		DJLLMGDKBEC?.NCIAOADBGBN(OEDJAIAEONJ, IMJEPJKHLDA, GOPJEDPDFCE, PHDCIMGMGJH, iMJEPJKHLDA.ALDJLCIHILA, mEIPFEEBMBE, mMCCHKPCDFC);
		if (OOIEEGGIECF.GLADHHIACBA(iMJEPJKHLDA))
		{
			CFHAEMGJDGO.NIJCKENBIHJ();
		}
		else
		{
			CFHAEMGJDGO.FEFCMDCNIAL(iMJEPJKHLDA);
		}
		BDFEHIDAFHA = Time.frameCount;
	}

	public void JENPDMDOILB(KBJEBDBCNOF HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, Action<bool> KBABNGFNGEN, int FBGBLGMJDKI = -1, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (HFNFOEKEPCP != null && HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.DBDFAKMEICC(HFNFOEKEPCP, OEDJAIAEONJ, IMJEPJKHLDA, KBABNGFNGEN, FBGBLGMJDKI, ABPIIJDOEPO);
		}
	}

	private bool CCHDLNAPFDI(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		EKOFJMJNECE LAPAMFKFBEM;
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out LAPAMFKFBEM);
		}
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin)
		{
			return NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out LAPAMFKFBEM);
		}
		if (AIEBAHMNNCD == null || !KIGFIGGANEF(AIEBAHMNNCD.HLBEMDFFEFE, out var KMGKMBGJOCK))
		{
			return false;
		}
		if (PABELFHAFMA.GKCIBCALDKA(KMGKMBGJOCK))
		{
			return NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out LAPAMFKFBEM);
		}
		IFKGKJIPCAB iFKGKJIPCAB = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null)
		{
			return false;
		}
		for (int i = 0; i < iFKGKJIPCAB.FJHJBJLCIOC.Count; i++)
		{
			if (FCKGEKJPFLJ(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.Weapon,
				DMPHBCMIKDG = i,
				BCMMAKBMAKL = KMGKMBGJOCK
			}, AIEBAHMNNCD))
			{
				return true;
			}
		}
		return false;
	}

	private void NFPIBKIHEJO(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA || PBOFDLNDINP)
		{
			PBOFDLNDINP = KGLHBNLBMMA;
			OLIHJDOLLAA?.Invoke(KGLHBNLBMMA);
		}
	}

	public void AFDMEACANFL()
	{
		GGLPDACGJPN?.GKPJIDLFHJD();
		IIIGEDEJFMC();
	}

	private void CPCLEJNLKOE(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO)
	{
		HOGLMHIOCPI CS_0024_003C_003E8__locals11 = new HOGLMHIOCPI();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		switch (NAALIKDNMLM)
		{
		case AEMMAGNNCEO.TempBag:
			ACGMKLDPCFP(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.TempBag,
				DMPHBCMIKDG = MFKPKHGPOCK
			});
			break;
		case AEMMAGNNCEO.Equipment:
		case AEMMAGNNCEO.Weapon:
		case AEMMAGNNCEO.SafeBox:
		case AEMMAGNNCEO.MainBag:
			CS_0024_003C_003E8__locals11.generation = IDMEIPLABEB;
			CS_0024_003C_003E8__locals11.capturedZone = NAALIKDNMLM;
			CS_0024_003C_003E8__locals11.capturedIndex = MFKPKHGPOCK;
			CS_0024_003C_003E8__locals11.capturedWeaponSlot = ABPIIJDOEPO;
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
			{
				if (CS_0024_003C_003E8__locals11._003C_003E4__this.KMJPFGJPCFB(CS_0024_003C_003E8__locals11.generation))
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.MNCDKAKEKFF?.CPCLEJNLKOE(CS_0024_003C_003E8__locals11.capturedZone, CS_0024_003C_003E8__locals11.capturedIndex, CS_0024_003C_003E8__locals11.capturedWeaponSlot);
				}
			});
			break;
		case AEMMAGNNCEO.QuickBar:
			break;
		}
	}

	public bool NHIALCOCIDK(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, Action HNLPNIFPNNG)
	{
		PHNJFFLEIBP CS_0024_003C_003E8__locals2 = new PHNJFFLEIBP();
		CS_0024_003C_003E8__locals2.onCompleted = HNLPNIFPNNG;
		return BNOFDOIMFDA(AJJHPCKPHJO.CPHAJOBJLKL(MELNFCGJEBN.DoubleClick, IMJEPJKHLDA, FBGBLGMJDKI, EKOFJMJNECE.GBAGCEGMLIF, GIHBJHKCDEC(), PALJNICKNKO.DoubleClick), (LIJGIKEGEAI _) =>
		{
			CS_0024_003C_003E8__locals2.onCompleted?.Invoke();
		});
	}

	private void NKEHDIOEMOC()
	{
		JDFBJOAHCEK = null;
		BOLGKBNHIJM = null;
		OLJGAOEMLEG = null;
		BCMCJPJBHGL = null;
		AOHHOMOHLDP();
	}

	private static bool JPDLHBKKPBF(AEMMAGNNCEO IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA != AEMMAGNNCEO.MainBag && IMJEPJKHLDA != AEMMAGNNCEO.SafeBox && IMJEPJKHLDA != AEMMAGNNCEO.Equipment && IMJEPJKHLDA != AEMMAGNNCEO.Weapon)
		{
			return IMJEPJKHLDA == AEMMAGNNCEO.WeaponPlugin;
		}
		return true;
	}

	private bool HBAJCFLIBCE(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD, out bool IKJOHEINOBO)
	{
		IKJOHEINOBO = false;
		if (BOLGKBNHIJM == null || !BOLGKBNHIJM.LPKGOMMPKNJ(IEELGIJIDAL, AIEBAHMNNCD, LCJIOMGHFNF: false, out var LALDIAJMAIA))
		{
			return false;
		}
		if (LALDIAJMAIA.HPJHGCMDJAB == OIHHGKKOHJB.ForwardBagAction)
		{
			IKJOHEINOBO = JCFBEKBMEJI.AFHDFIAFOOI?.EGPOIKDAMIA(LALDIAJMAIA.MGBMEOHNEEK, out var _) ?? false;
		}
		else
		{
			IKJOHEINOBO = LALDIAJMAIA.HPJHGCMDJAB != OIHHGKKOHJB.Rejected;
		}
		return true;
	}

	private bool DALOLDHOHLJ()
	{
		if (!(IMGJCKONECM.MMCIMBBDCPD.CEGOMBCLFEM is FILBJFEGLHE bLBAOLKJKLI))
		{
			return false;
		}
		EMLDDBHGCFG(bLBAOLKJKLI);
		return true;
	}

	private AJJHPCKPHJO HFFNDBNFJJE(MELNFCGJEBN BACILMHKPHB, CHNNJKNHILK JGNFBLIAMCK, EKOFJMJNECE IEELGIJIDAL, PALJNICKNKO MGECHKNIMJO)
	{
		if (JGNFBLIAMCK.FOGGPDJOKBP != AEMMAGNNCEO.WeaponPlugin)
		{
			return AJJHPCKPHJO.CPHAJOBJLKL(BACILMHKPHB, JGNFBLIAMCK.FOGGPDJOKBP, JGNFBLIAMCK.ALDJLCIHILA, JGNFBLIAMCK.BCMMAKBMAKL, JGNFBLIAMCK.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), MGECHKNIMJO);
		}
		return AJJHPCKPHJO.GBMNFPDKFLP(BACILMHKPHB, JGNFBLIAMCK.ALDJLCIHILA, JGNFBLIAMCK.MKFFCONPOEJ, JGNFBLIAMCK.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), MGECHKNIMJO);
	}

	private bool EBHIECIPIEF()
	{
		if (DOPGJDPOJAL())
		{
			return BOLGKBNHIJM?.GNMCNKMNPBO ?? false;
		}
		return false;
	}

	internal void BEJNLEGCBEL()
	{
		if (!(LOMANNJKLPH == null) && IMGJCKONECM?.GIHKAGKCKEL != null)
		{
			JDOEBBAABDG jDOEBBAABDG = IMGJCKONECM.GIHKAGKCKEL;
			bool flag = BDFLDPLJFNI && jDOEBBAABDG.BFNMHCFDELN == KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.APPKLJPNHMB.Show && jDOEBBAABDG.MKCMKDOOEJJ && jDOEBBAABDG.MLLNNPOCEDM.activeInHierarchy;
			if (flag)
			{
				HAHPIJOGMHD();
			}
			Vector3 vector = (flag ? Vector3.one : Vector3.zero);
			if (LOMANNJKLPH.transform.localScale != vector)
			{
				LOMANNJKLPH.transform.localScale = vector;
			}
			ONHBKMAFMMK(flag);
			NFPIBKIHEJO(flag);
			if (flag && PLPOHJPFCAG)
			{
				MNCDKAKEKFF?.JDDLCCBHGPB();
				JDFBJOAHCEK?.JDDLCCBHGPB();
				MNCDKAKEKFF?.NCMJKAKEEPL();
			}
			GHMCIIOCKFB.CDGBJPIFIIN(JNFOOGMOLFL);
			bool flag2 = flag && PLPOHJPFCAG && jDOEBBAABDG.AIKMPMJHOKM();
			IPENGMFCFJB.blocksRaycasts = flag2;
			IPENGMFCFJB.interactable = flag2;
			if (flag2)
			{
				KLDKBFMKJKF.LOBPLAJMABN();
				KLDKBFMKJKF.FNKMJFNDJKL(jDOEBBAABDG.FNFPMFMBHJE());
				KLDKBFMKJKF.MANDOPDKCMK(jDOEBBAABDG.HNHAGKEOPNA());
			}
			else
			{
				KLDKBFMKJKF.IJHDOHIDJAF();
			}
		}
	}

	private void ELHGKAKKFJD(FILBJFEGLHE BLBAOLKJKLI)
	{
		EMHOAKBKBPK = BLBAOLKJKLI != null;
		HAHJJEFLGEJ = BLBAOLKJKLI?.ALHIJNLHOHE ?? 0;
		DOHFECCFCMK = BLBAOLKJKLI?.FEOHJKIIAIF ?? (-1);
		JCKIDKKBOCP = PPPDMBIHKIF(BLBAOLKJKLI?.GJNEHOJGGBA);
	}

	private bool HEJFABJEHLE()
	{
		if (PLPOHJPFCAG && IMGJCKONECM.JFJACGAEODM && !LFHAOOKJCAE && NFFIOELNLAP.AFFJPPPMDLD && NFFIOELNLAP.DCNCKLOKFJM == JCGNEDCDKPI.Revealed && IENHPKBENIL != null)
		{
			return IENHPKBENIL.gameObject.activeInHierarchy;
		}
		return false;
	}

	public override void LPGHBBNLIFA()
	{
		if (!KJLHHLOMPCL)
		{
			BLPMIFMDJHB();
			DJOOKLLNMOM();
			NIDKGDFCGFO();
			AENHEBGALLG();
			FOMEONIBLHE();
			ILBKHGEHBME();
			CCKFFECOCJN();
			MMACAGOKCKF?.AFFJALEKGPP();
			PCKFKGHFJNE();
			CKCLBIKCHGP();
			KJLHHLOMPCL = true;
		}
	}

	private static bool JJAJGNAMMLF(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD != null && AIEBAHMNNCD.HLBEMDFFEFE.AFFJPPPMDLD && (BNGIIKOMADA.ODDGPKCJGLP(AIEBAHMNNCD.HLBEMDFFEFE.KOKKEMABOMA) || OOJHJOOEOGN.HDJCHJMLFLD(AIEBAHMNNCD.HLBEMDFFEFE)))
		{
			if (AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.MainBag && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.SafeBox && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.TempBag)
			{
				return AIEBAHMNNCD.FOGGPDJOKBP == AEMMAGNNCEO.WeaponPlugin;
			}
			return true;
		}
		return false;
	}

	private void PILPDIJBEAB()
	{
		BOLGKBNHIJM?.GEPLDHPBAKB();
	}

	internal void DCIHBLBDGBE()
	{
		if (IPENGMFCFJB != null)
		{
			IPENGMFCFJB.blocksRaycasts = false;
			IPENGMFCFJB.interactable = false;
		}
		KLDKBFMKJKF?.IJHDOHIDJAF();
	}

	private void DAPDLJBLJJO()
	{
		BDFLDPLJFNI = false;
		NFPIBKIHEJO(KGLHBNLBMMA: false);
		DCIHBLBDGBE();
		if (LOMANNJKLPH != null)
		{
			LOMANNJKLPH.transform.localScale = Vector3.zero;
		}
		ONHBKMAFMMK(KGLHBNLBMMA: false);
	}

	private void EIADAMHJDBD()
	{
		CBGJGLFMMGG();
		JDLMMAFNIHI?.AGHHMENBCAK(IDJOLHPECMD: true);
		MMACAGOKCKF?.AGHHMENBCAK(IDJOLHPECMD: true);
		DANFIMCDDNH();
		EKIFNCJAABB.HMEDFPFPEAH("MainBag");
	}

	private bool OKMLONAIMLH(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD == null || !OOJHJOOEOGN.NEOOFCJACGA(AIEBAHMNNCD.HLBEMDFFEFE))
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null || !eFCOCGGDIFI.PLAECOPFPMI(IEELGIJIDAL, out var OEDJAIAEONJ) || !OEDJAIAEONJ.AFFJPPPMDLD || !OOJHJOOEOGN.DNGPJHHNOCE(OEDJAIAEONJ, out var _))
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		if (AKDFOIBPNNM.DEOOPCIMHII(OEDJAIAEONJ, AIEBAHMNNCD.HLBEMDFFEFE))
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		return false;
	}

	private void DIEIPCLBJIM(int PJEOMJCMGDJ, int GNMLPKLPIDN)
	{
		if (BOLGKBNHIJM != null)
		{
			if (PJEOMJCMGDJ >= 0)
			{
				BOLGKBNHIJM.PLPMKHCEFHH(PJEOMJCMGDJ);
			}
			if (GNMLPKLPIDN >= 0 && GNMLPKLPIDN != PJEOMJCMGDJ)
			{
				BOLGKBNHIJM.PLPMKHCEFHH(GNMLPKLPIDN);
			}
			if (PJEOMJCMGDJ < 0 && GNMLPKLPIDN < 0)
			{
				BOLGKBNHIJM.OOBMAFNFHCM();
			}
		}
	}

	private bool DIECLBJNOND()
	{
		return ODGAJKMBHNH();
	}

	private void NMAGEDKCMLG(AJJHPCKPHJO NJLELAOLJLP, KMFPCHDNGGL OBEPKIONOOC, bool BHMEPEMFCJP = false)
	{
		BHMEPEMFCJP |= NJLELAOLJLP.BHJJHABHLIL == PALJNICKNKO.QuickTransferKey;
		bool flag = NJLELAOLJLP.BHJJHABHLIL == PALJNICKNKO.DetailButton && NJLELAOLJLP.FOGGPDJOKBP.FOGGPDJOKBP == AEMMAGNNCEO.Weapon && NJLELAOLJLP.FOGGPDJOKBP.BCMMAKBMAKL == MEIPFEEBMBE.Ammo;
		if ((OBEPKIONOOC.MBMIALKNAIK == AEEJGAHDLDJ.TargetSpaceInsufficient || (flag && OBEPKIONOOC.MBMIALKNAIK == AEEJGAHDLDJ.BulletUnloadMainBagFull)) && OBEPKIONOOC.KKGEHCPMFDC.ENADOCEEBKN == AEMMAGNNCEO.MainBag)
		{
			EBKIANCIKLJ.BCHALHMDDGC(2002046);
		}
		else if (!FHOPDGANLOM(OBEPKIONOOC.MBMIALKNAIK))
		{
			if (OBEPKIONOOC.GMDABIOOOPE != HMHABPDEHMH.None)
			{
				int num = IGOOKEAGOEN.ILKEEGLJHAC(OBEPKIONOOC.GMDABIOOOPE);
				EBKIANCIKLJ.BCHALHMDDGC((num != 0) ? num : (BHMEPEMFCJP ? 2002054 : 0));
			}
			else if (BHMEPEMFCJP)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2002054);
			}
		}
	}

	private bool DANFIMCDDNH()
	{
		if (NKDKHJDOJPE)
		{
			return false;
		}
		GGLPDACGJPN?.LPGHBBNLIFA();
		DJLLMGDKBEC?.LPGHBBNLIFA();
		NKDKHJDOJPE = true;
		return true;
	}

	public void PIACMNDLPGG()
	{
		MMACAGOKCKF?.DOIPIKAMMPP?.SetTrigger(HGNDEOCFBMD);
	}

	private bool GIHBJHKCDEC()
	{
		return DOPGJDPOJAL();
	}

	private void PHMMPDHDMEH(EFLAOGDCAFB LALDIAJMAIA)
	{
		if (!FHOPDGANLOM(LALDIAJMAIA.MBMIALKNAIK))
		{
			EBKIANCIKLJ.BCHALHMDDGC(2002054);
		}
	}

	private bool ACGMKLDPCFP(EKOFJMJNECE IEELGIJIDAL)
	{
		ICIALFKHGPE CS_0024_003C_003E8__locals7 = new ICIALFKHGPE();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag || !DOPGJDPOJAL() || BOLGKBNHIJM == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals7.generation = IDMEIPLABEB;
		CS_0024_003C_003E8__locals7.slotIndex = IEELGIJIDAL.DMPHBCMIKDG;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			if (CS_0024_003C_003E8__locals7._003C_003E4__this.KMJPFGJPCFB(CS_0024_003C_003E8__locals7.generation))
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.BOLGKBNHIJM?.MEHIAHBDJNJ(CS_0024_003C_003E8__locals7.slotIndex);
			}
		});
		return true;
	}

	private static bool PGHBPDANOHP(out Vector2 HOCCILHDMBC)
	{
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			HOCCILHDMBC = touch.position;
			return touch.phase == TouchPhase.Began;
		}
		HOCCILHDMBC = Input.mousePosition;
		return Input.GetMouseButtonDown(0);
	}

	public void BCLKHLEAGAM(bool OKOFJJMGFKA)
	{
		OOJHJOOEOGN.DEJGIFDFBOM(BCMCJPJBHGL, OKOFJJMGFKA, JIKPIJPINNL: false, OKOFJJMGFKA: true);
	}

	public void Update()
	{
		if (!PLPOHJPFCAG || IMGJCKONECM?.GIHKAGKCKEL == null)
		{
			return;
		}
		if (IMGJCKONECM.GIHKAGKCKEL.BFNMHCFDELN == KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF.APPKLJPNHMB.Show)
		{
			MNCDKAKEKFF?.CAFPBEEJOHE();
			if (DDECDBIDNOH)
			{
				DIEHIGIJJBF mNCDKAKEKFF = MNCDKAKEKFF;
				if (mNCDKAKEKFF != null && mNCDKAKEKFF.OBIJDOMJOEK())
				{
					DDECDBIDNOH = false;
				}
			}
		}
		HJGAKLDIKHA?.Update();
		BGJLAFPINKK?.Update();
		LMLMPOBPJAA();
		IEIMMJGAAJN();
		KLBONBGDFBE();
		ACPNJCHCPBB();
		DHLJINAAGDL();
		CDCHLBGEKAL?.Update();
		if (HEJFABJEHLE())
		{
			MMACAGOKCKF?.HOKKDJGNIJM();
		}
	}

	private DPGGMDJGCNH INFLNCKEKPL(ScrollListChild KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null)
		{
			return null;
		}
		KGNMBIOBCLO.PNIJEOPHBEE();
		Transform transform = KGNMBIOBCLO.JBJILGPFMHJ();
		if ((object)transform != null)
		{
			transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		DPGGMDJGCNH obj = ((transform != null) ? new DPGGMDJGCNH(transform) : null);
		if (obj != null)
		{
			obj.AGHHMENBCAK(IDJOLHPECMD: false);
			return obj;
		}
		return obj;
	}

	private void HAHPIJOGMHD()
	{
		if (!(ECKBIGPENHE == null))
		{
			ECKBIGPENHE.GetWorldCorners(OEIHOLAJJBO);
			RectTransform rectTransform = (RectTransform)LOMANNJKLPH.transform.parent;
			Vector2 vector = rectTransform.InverseTransformPoint(OEIHOLAJJBO[0]);
			Vector2 vector2 = rectTransform.InverseTransformPoint(OEIHOLAJJBO[2]);
			RectTransform rectTransform2 = (RectTransform)JKBEMAEBOND.transform;
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			Vector2 vector3 = vector - rectTransform.rect.min;
			Vector2 vector4 = vector2 - rectTransform.rect.max;
			if (rectTransform2.offsetMin != vector3)
			{
				rectTransform2.offsetMin = vector3;
			}
			if (rectTransform2.offsetMax != vector4)
			{
				rectTransform2.offsetMax = vector4;
			}
		}
	}

	private void DCFCLIBOKOA()
	{
		if (JDFBJOAHCEK != null)
		{
			BGJLAFPINKK?.MMHLNBCNOFI(JDFBJOAHCEK);
		}
	}

	public bool OLLFFCNFBAJ(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, EKOFJMJNECE IEELGIJIDAL)
	{
		return BNOFDOIMFDA(AJJHPCKPHJO.CPHAJOBJLKL(MELNFCGJEBN.DragDrop, IMJEPJKHLDA, FBGBLGMJDKI, IEELGIJIDAL, GIHBJHKCDEC(), PALJNICKNKO.DetailButton));
	}

	private void MJLACFCCBIG(RectTransform GOPJEDPDFCE)
	{
		if (GOPJEDPDFCE == null || GOPJEDPDFCE == IENHPKBENIL)
		{
			EMIMBNMAOFP();
		}
	}

	void JJDOKEJBKHO.NGFBHKFCGMM(RectTransform GOPJEDPDFCE)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MJLACFCCBIG
		this.MJLACFCCBIG(GOPJEDPDFCE);
	}

	private void NGFAKPGDHDB(EKOFJMJNECE IEELGIJIDAL, Func<EKOFJMJNECE, HIHIFAFGBPG, bool> JIKPIJPINNL)
	{
		BOLGKBNHIJM?.DFCDKLNJAOD(IEELGIJIDAL, JIKPIJPINNL);
	}

	private void ONMKONKDJND()
	{
		DAOEFGHANHO bOLGKBNHIJM = BOLGKBNHIJM;
		if (bOLGKBNHIJM != null && !bOLGKBNHIJM.GNMCNKMNPBO)
		{
			BOLGKBNHIJM.IEMPBEBGNEE();
		}
	}

	private bool BNOFDOIMFDA(AJJHPCKPHJO NJLELAOLJLP, Action<LIJGIKEGEAI> AGMGNMDIKNC)
	{
		if (PLPOHJPFCAG)
		{
			return MOPHGBJFOIP.MJLFCAFBIFN(NJLELAOLJLP, AGMGNMDIKNC);
		}
		return false;
	}

	public void JIEKJGNMANP()
	{
		IMGJCKONECM.JIEKJGNMANP?.Invoke();
	}

	private static bool FHAMABFEDGK(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (!KJPNBEBLLDN() || AIEBAHMNNCD == null || AIEBAHMNNCD.FOGGPDJOKBP == AEMMAGNNCEO.QuickBar)
		{
			return false;
		}
		if ((IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Equipment || IEELGIJIDAL.DMPHBCMIKDG >= 0) && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.WeaponPlugin)
		{
			if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Weapon && IEELGIJIDAL.BCMMAKBMAKL != MEIPFEEBMBE.Ammo && (IEELGIJIDAL.DMPHBCMIKDG < 0 || !PABELFHAFMA.GKCIBCALDKA(IEELGIJIDAL.BCMMAKBMAKL)) && !OOJHJOOEOGN.HLJCNGGINLH(AIEBAHMNNCD.HLBEMDFFEFE))
			{
				return !OOJHJOOEOGN.JKICELBNAPJ(AIEBAHMNNCD.HLBEMDFFEFE);
			}
			return false;
		}
		return true;
	}

	private bool IELDMPIOGCI(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		EKOFJMJNECE IEELGIJIDAL2;
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out IEELGIJIDAL2);
		}
		if (KJPNBEBLLDN())
		{
			return NFNIFBDDLIG(IEELGIJIDAL, AIEBAHMNNCD, out IEELGIJIDAL2);
		}
		if (AIEBAHMNNCD == null)
		{
			return false;
		}
		if (OOJHJOOEOGN.NEOOFCJACGA(AIEBAHMNNCD.HLBEMDFFEFE))
		{
			return GJPNEDBBCGC(AIEBAHMNNCD);
		}
		if (!OOJHJOOEOGN.DNGPJHHNOCE(AIEBAHMNNCD.HLBEMDFFEFE, out var MFKPKHGPOCK))
		{
			return false;
		}
		return FCKGEKJPFLJ(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.Equipment,
			DMPHBCMIKDG = MFKPKHGPOCK,
			BCMMAKBMAKL = MEIPFEEBMBE.None
		}, AIEBAHMNNCD);
	}

	internal void ILPIFHBBPHO()
	{
		ALKFKNGIPGJ();
		GGLPDACGJPN?.JOLJOJBBCON();
		PMAJPKJLNDK();
		CFHAEMGJDGO.NIJCKENBIHJ();
		BHCAKNNPNIC();
		AFDMEACANFL();
	}

	private bool BOABCIIFMFL(BGCIKDPDGNB LBAGFFMFJLC)
	{
		if (!PLPOHJPFCAG || LBAGFFMFJLC == null || !LBAGFFMFJLC.HLBEMDFFEFE.AFFJPPPMDLD || IBPNNNKJBIJ())
		{
			return false;
		}
		return LBAGFFMFJLC.FOGGPDJOKBP switch
		{
			AEMMAGNNCEO.MainBag => GGLPDACGJPN?.GAPEKHDMNBM(LBAGFFMFJLC.ALDJLCIHILA, LBAGFFMFJLC.HLBEMDFFEFE.FJLPDJOIEAI) ?? false, 
			AEMMAGNNCEO.TempBag => BOLGKBNHIJM?.GAPEKHDMNBM(LBAGFFMFJLC.ALDJLCIHILA, LBAGFFMFJLC.HLBEMDFFEFE.FJLPDJOIEAI) ?? false, 
			_ => false, 
		};
	}

	private void FFFHCIEABAM(CHNNJKNHILK JGNFBLIAMCK)
	{
		if (JGNFBLIAMCK.OCKPOMOGBID && !BFHNJOHEMDK.ICJNMJHADKE)
		{
			BNOFDOIMFDA(HFFNDBNFJJE(MELNFCGJEBN.Discard, JGNFBLIAMCK, EKOFJMJNECE.GBAGCEGMLIF, PALJNICKNKO.QuickTransferKey));
		}
	}

	private void ILBKHGEHBME()
	{
		if (JIBDGFJIFMO == null)
		{
			JIBDGFJIFMO = new DJCONEAELBK();
		}
		JIBDGFJIFMO.CMEJMGGKJEF(IMGJCKONECM.FDDBKBEGBNL, MMACAGOKCKF, MNCDKAKEKFF, GGLPDACGJPN);
		JIBDGFJIFMO.NGGCCIAGABF(IMGJCKONECM.GIHKAGKCKEL?.MLLNNPOCEDM.transform);
		LPFPECHIOOE();
	}

	private void IKONHJBMCFJ(HIHIFAFGBPG OEDJAIAEONJ, RectTransform GOPJEDPDFCE)
	{
		if (!IMGJCKONECM.JFJACGAEODM || !OEDJAIAEONJ.AFFJPPPMDLD || OEDJAIAEONJ.DCNCKLOKFJM != JCGNEDCDKPI.Revealed || GOPJEDPDFCE == null)
		{
			EMIMBNMAOFP();
			return;
		}
		NFFIOELNLAP = OEDJAIAEONJ;
		IENHPKBENIL = GOPJEDPDFCE;
		if (!HEJFABJEHLE())
		{
			EMIMBNMAOFP();
		}
		else
		{
			MMACAGOKCKF?.PMDMFAIMKBK(NFFIOELNLAP, IENHPKBENIL);
		}
	}

	void JJDOKEJBKHO.AGAKIHIJBDO(HIHIFAFGBPG OEDJAIAEONJ, RectTransform GOPJEDPDFCE)
	{
		//ILSpy generated this explicit interface implementation from .override directive in IKONHJBMCFJ
		this.IKONHJBMCFJ(OEDJAIAEONJ, GOPJEDPDFCE);
	}

	private bool NNCCFAPGPHB()
	{
		if (DJLLMGDKBEC != null)
		{
			return DJLLMGDKBEC.NFPCBJLKFBL();
		}
		return false;
	}

	private bool JCNNGIBCELJ()
	{
		if (PLPOHJPFCAG && !LFHAOOKJCAE && IMGJCKONECM != null && IMGJCKONECM.JFJACGAEODM && IMGJCKONECM.GIHKAGKCKEL != null)
		{
			return IMGJCKONECM.GIHKAGKCKEL.AIKMPMJHOKM();
		}
		return false;
	}

	private void KDELDCJPAEA()
	{
		if (HJGAKLDIKHA != null)
		{
			HJGAKLDIKHA.GNGJECFEKEO -= BCDCPGIONBC;
			HJGAKLDIKHA.EJHOHKGJKOB -= BCPDADICNMM;
		}
	}

	public bool DOMOCEDGHBM(AJJHPCKPHJO NJLELAOLJLP)
	{
		NJLELAOLJLP.GIHBJHKCDEC = GIHBJHKCDEC();
		if (NJLELAOLJLP.BHJJHABHLIL == PALJNICKNKO.Unknown)
		{
			NJLELAOLJLP.BHJJHABHLIL = PALJNICKNKO.DetailButton;
		}
		return BNOFDOIMFDA(NJLELAOLJLP);
	}

	private void MOFBIBGAAJP()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.SafeBox, (EKOFJMJNECE IEELGIJIDAL) => (MNCDKAKEKFF == null) ? POEKHHPIFHJ.GBAGCEGMLIF : MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL), KPPIDEGHDGN, HIPELNEMGHA: false, null, FCKGEKJPFLJ, ICBPDBAKHFN, OKMLONAIMLH));
	}

	[CompilerGenerated]
	private void ALDCAGGAHLA(bool KGLHBNLBMMA)
	{
		BOLGKBNHIJM?.JDJCPGIGDNL(KGLHBNLBMMA);
	}

	private void DKJOIIJIMHI()
	{
		BHFJEOOGDDK.LGIMMOIAEJC.MODICEEOPPK(LGIMMOIAEJC);
		GIBHIJJNOJO.Clear();
	}

	private bool GBKMBGHHLJG()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		long num = eFCOCGGDIFI?.NGBHMAFOEHA?.BBGPDEPEEIN ?? (-1);
		uint num2 = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.GOOJKACKHMK?.NBMIGHOOAMB?.IDFOJNANKID ?? 0;
		bool flag = GIHBJHKCDEC();
		bool flag2 = BFHNJOHEMDK.ICJNMJHADKE;
		bool flag3 = BFHNJOHEMDK.GCMEBJMCLBO(JJBIPDIFJAP.OtherActions);
		bool num3 = eFCOCGGDIFI == null || num < 0 || JNLNELEEFJL != eFCOCGGDIFI || FNBLIIBIPOP != BOLGKBNHIJM || CMNFCMJBAPM != num || LMBGMGCNGGH != num2 || BIEIGFJJDPO != flag || MHPOJFAJOCM != flag2 || MFGCICHIEMI != flag3;
		JNLNELEEFJL = eFCOCGGDIFI;
		FNBLIIBIPOP = BOLGKBNHIJM;
		CMNFCMJBAPM = num;
		LMBGMGCNGGH = num2;
		BIEIGFJJDPO = flag;
		MHPOJFAJOCM = flag2;
		MFGCICHIEMI = flag3;
		if (!num3)
		{
			if (BOLGKBNHIJM != null)
			{
				return !BOLGKBNHIJM.GNMCNKMNPBO;
			}
			return false;
		}
		return true;
	}

	private bool GJPNEDBBCGC(EADFMPPKFAD AIEBAHMNNCD)
	{
		if (!AKDFOIBPNNM.NPCLIEAPDLP(AIEBAHMNNCD.HLBEMDFFEFE, out var DHGKLLDBDEA))
		{
			return false;
		}
		return FCKGEKJPFLJ(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.Equipment,
			DMPHBCMIKDG = DHGKLLDBDEA,
			BCMMAKBMAKL = MEIPFEEBMBE.None
		}, AIEBAHMNNCD);
	}

	private bool ODGAJKMBHNH()
	{
		if (BOLGKBNHIJM == null)
		{
			return false;
		}
		Vector2 hOCCILHDMBC = Input.mousePosition;
		Camera pKONBMECNDM = DOPCMNCHACH();
		if (!BOLGKBNHIJM.DHENCANJBNO(hOCCILHDMBC, pKONBMECNDM, out var MFKPKHGPOCK))
		{
			return false;
		}
		if (!BOLGKBNHIJM.GNMCNKMNPBO)
		{
			return true;
		}
		HIHIFAFGBPG OEDJAIAEONJ;
		return !BOLGKBNHIJM.MFAPEDFDAME(hOCCILHDMBC, pKONBMECNDM, out MFKPKHGPOCK, out OEDJAIAEONJ);
	}

	private void LLFEIPHIKPO(EKOFJMJNECE IEELGIJIDAL, bool FJAIBKIKPOK = true)
	{
		if (FJAIBKIKPOK)
		{
			CPCLEJNLKOE(IEELGIJIDAL.ENADOCEEBKN, IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.BCMMAKBMAKL);
		}
		switch (IEELGIJIDAL.ENADOCEEBKN)
		{
		case AEMMAGNNCEO.TempBag:
			NMPPJKMDAAK(IEELGIJIDAL, FJAIBKIKPOK: false);
			break;
		case AEMMAGNNCEO.QuickBar:
			if (FNKNLBNHOAO.IHNEBIMFBPP())
			{
				MMACAGOKCKF?.PFEANEFDDHM(IEELGIJIDAL.DMPHBCMIKDG);
			}
			else
			{
				MNCDKAKEKFF?.MIEPLLCLKCL(IEELGIJIDAL.ENADOCEEBKN, IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.BCMMAKBMAKL);
			}
			break;
		case AEMMAGNNCEO.Equipment:
		case AEMMAGNNCEO.Weapon:
		case AEMMAGNNCEO.SafeBox:
		case AEMMAGNNCEO.MainBag:
			MNCDKAKEKFF?.MIEPLLCLKCL(IEELGIJIDAL.ENADOCEEBKN, IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.BCMMAKBMAKL);
			break;
		case AEMMAGNNCEO.WeaponPlugin:
			MNCDKAKEKFF?.DDGKMADGFKA(IEELGIJIDAL.DMPHBCMIKDG, IEELGIJIDAL.MKFFCONPOEJ);
			break;
		case AEMMAGNNCEO.Discard:
			break;
		}
	}

	public void DIAGGHIEABE()
	{
		MNCDKAKEKFF?.FFJAJPKCFAC();
	}

	private void PCKFKGHFJNE()
	{
		if (BGJLAFPINKK == null)
		{
			BGJLAFPINKK = new NCEEKHKAMOD();
		}
		BGJLAFPINKK.HODPFDFFGMB();
		if (MNCDKAKEKFF != null)
		{
			BGJLAFPINKK.MMHLNBCNOFI(MNCDKAKEKFF);
		}
		DCFCLIBOKOA();
		EGIINOFIAPL();
	}

	private void HCMBEJCPAOB()
	{
		BHFJEOOGDDK.LGIMMOIAEJC.MODICEEOPPK(LGIMMOIAEJC);
		BHFJEOOGDDK.LGIMMOIAEJC.BKLNOBHICGJ(LGIMMOIAEJC);
	}

	private bool IKCNFFAGGMB(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out bool OHMJKJNBOKD)
	{
		OHMJKJNBOKD = false;
		if (JIBDGFJIFMO == null || !CFHAEMGJDGO.ENOAAPCJDNH || OOIEEGGIECF.GLADHHIACBA(CFHAEMGJDGO.FOGGPDJOKBP))
		{
			return false;
		}
		AEMMAGNNCEO[] mMJDKIMAJHA = new AEMMAGNNCEO[7]
		{
			AEMMAGNNCEO.MainBag,
			AEMMAGNNCEO.TempBag,
			AEMMAGNNCEO.SafeBox,
			AEMMAGNNCEO.Equipment,
			AEMMAGNNCEO.Weapon,
			AEMMAGNNCEO.QuickBar,
			AEMMAGNNCEO.WeaponPlugin
		};
		GPJAEDPFLBP gPJAEDPFLBP = CFHAEMGJDGO.FOGGPDJOKBP;
		EADFMPPKFAD eADFMPPKFAD = new EADFMPPKFAD(gPJAEDPFLBP.HLBEMDFFEFE, gPJAEDPFLBP.FOGGPDJOKBP, gPJAEDPFLBP.ALDJLCIHILA, null, null, gPJAEDPFLBP.BCMMAKBMAKL, gPJAEDPFLBP.MKFFCONPOEJ);
		bool flag = JIBDGFJIFMO.HFLEGMGKAML(mMJDKIMAJHA, HOCCILHDMBC, PKONBMECNDM, eADFMPPKFAD, out var IEELGIJIDAL);
		eADFMPPKFAD.FIKBFIPGNJJ(DMABCFMOFHP: false);
		if (!flag || IEELGIJIDAL.DMPHBCMIKDG < 0 || !CKLEHMAHBIO(IEELGIJIDAL))
		{
			return false;
		}
		OHMJKJNBOKD = MGGPFAAINDH(IEELGIJIDAL);
		return true;
	}

	private void NNNONKMLAAA()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.MainBag, (EKOFJMJNECE IEELGIJIDAL) => MNCDKAKEKFF?.LDBAHJLPNHA(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF, KPPIDEGHDGN, HIPELNEMGHA: false, (EADFMPPKFAD dragData) => dragData != null && (dragData.FOGGPDJOKBP == AEMMAGNNCEO.TempBag || dragData.FOGGPDJOKBP == AEMMAGNNCEO.QuickBar || JPDLHBKKPBF(dragData.FOGGPDJOKBP)), FCKGEKJPFLJ, ICBPDBAKHFN, OKMLONAIMLH));
	}

	private void EDAFOIGGAEN()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.Equipment, (EKOFJMJNECE IEELGIJIDAL) => (MNCDKAKEKFF == null) ? POEKHHPIFHJ.GBAGCEGMLIF : MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL), KPPIDEGHDGN, HIPELNEMGHA: false, null, FCKGEKJPFLJ, IELDMPIOGCI, OKMLONAIMLH));
	}

	private void EGIINOFIAPL()
	{
		if (HJGAKLDIKHA != null && BGJLAFPINKK != null)
		{
			HJGAKLDIKHA.GNGJECFEKEO -= BCDCPGIONBC;
			HJGAKLDIKHA.EJHOHKGJKOB -= BCPDADICNMM;
			HJGAKLDIKHA.GNGJECFEKEO += BCDCPGIONBC;
			HJGAKLDIKHA.EJHOHKGJKOB += BCPDADICNMM;
		}
	}

	private bool CIOLMMFAHIA(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (DHAFGKHABID(AIEBAHMNNCD) && !OOJHJOOEOGN.HDJCHJMLFLD(AIEBAHMNNCD.HLBEMDFFEFE))
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		return false;
	}

	private bool ACBGAIFGGCP(CHNNJKNHILK JGNFBLIAMCK)
	{
		return BNOFDOIMFDA(HFFNDBNFJJE(JGNFBLIAMCK.NGOANKFFODO, JGNFBLIAMCK, EKOFJMJNECE.GBAGCEGMLIF, PALJNICKNKO.QuickTransferKey));
	}

	public override void BNMIMODLHDJ()
	{
		LPPCEGJDNNF();
	}

	private void CBAEDLFMKLB(EKOFJMJNECE IEELGIJIDAL, NPHEKAAIDDM LMFOKGLHPDN, int AGKMMFLFEFP, bool FJAIBKIKPOK = true)
	{
		KGIHOMMEADB CS_0024_003C_003E8__locals28 = new KGIHOMMEADB();
		CS_0024_003C_003E8__locals28._003C_003E4__this = this;
		CS_0024_003C_003E8__locals28.target = IEELGIJIDAL;
		CS_0024_003C_003E8__locals28.scrollIntoView = FJAIBKIKPOK;
		CS_0024_003C_003E8__locals28.feedbackSnapshot = LMFOKGLHPDN;
		CS_0024_003C_003E8__locals28.waitedFrames = AGKMMFLFEFP;
		if (!PLPOHJPFCAG || !POGGKPINBLH(CS_0024_003C_003E8__locals28.target))
		{
			return;
		}
		CS_0024_003C_003E8__locals28.generation = IDMEIPLABEB;
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null && eFCOCGGDIFI.PLAECOPFPMI(CS_0024_003C_003E8__locals28.target, out CS_0024_003C_003E8__locals28.currentItem) && GAKLBKAKIIN(CS_0024_003C_003E8__locals28.target, CS_0024_003C_003E8__locals28.currentItem) && (!CS_0024_003C_003E8__locals28.feedbackSnapshot.PIGBKLHFGHF || !PIGLIHLCPFM(CS_0024_003C_003E8__locals28.feedbackSnapshot.HLBEMDFFEFE, CS_0024_003C_003E8__locals28.currentItem)))
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
			{
				if (CS_0024_003C_003E8__locals28._003C_003E4__this.KMJPFGJPCFB(CS_0024_003C_003E8__locals28.generation))
				{
					CS_0024_003C_003E8__locals28._003C_003E4__this.OLMCMHGPBIL(CS_0024_003C_003E8__locals28.target, CS_0024_003C_003E8__locals28.currentItem, CS_0024_003C_003E8__locals28.scrollIntoView);
				}
			});
		}
		else
		{
			if (CS_0024_003C_003E8__locals28.waitedFrames >= 30)
			{
				return;
			}
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
			{
				if (CS_0024_003C_003E8__locals28._003C_003E4__this.KMJPFGJPCFB(CS_0024_003C_003E8__locals28.generation))
				{
					CS_0024_003C_003E8__locals28._003C_003E4__this.CBAEDLFMKLB(CS_0024_003C_003E8__locals28.target, CS_0024_003C_003E8__locals28.feedbackSnapshot, CS_0024_003C_003E8__locals28.waitedFrames + 1, CS_0024_003C_003E8__locals28.scrollIntoView);
				}
			});
		}
	}

	private void KKPHLJGIEPA(GPJAEDPFLBP IMJEPJKHLDA, EKOFJMJNECE IEELGIJIDAL, bool GGDEDHHKGPD)
	{
		if (GGDEDHHKGPD)
		{
			FKPMDEMLBMG(IMJEPJKHLDA, 0);
			CBAEDLFMKLB(IEELGIJIDAL, default, 0);
		}
		else
		{
			FKPMDEMLBMG(IMJEPJKHLDA, 0);
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (PLPOHJPFCAG)
		{
			BBNFCMENAHK();
			JIBDGFJIFMO?.KKNEDIENDPH();
		}
	}

	public void JENPDMDOILB(LKBDNFLEOMD HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, Action<bool> KBABNGFNGEN, int FBGBLGMJDKI = -1, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (HFNFOEKEPCP != null)
		{
			if (HJGAKLDIKHA == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("BagSubPanel.RegisterItemDrag failed: bagDragDropController is null");
			}
			else
			{
				HJGAKLDIKHA.DBDFAKMEICC(HFNFOEKEPCP, OEDJAIAEONJ, IMJEPJKHLDA, KBABNGFNGEN, FBGBLGMJDKI, ABPIIJDOEPO);
			}
		}
	}

	internal void LPPCEGJDNNF()
	{
		ADBEDPHHIAH();
		DJLLMGDKBEC?.BNMIMODLHDJ();
		BOLGKBNHIJM?.LPPCEGJDNNF();
		DAPDLJBLJJO();
	}

	private void OLMCMHGPBIL(EKOFJMJNECE IEELGIJIDAL, HIHIFAFGBPG OOCMDBHKBND, bool FJAIBKIKPOK)
	{
		if (GAKLBKAKIIN(IEELGIJIDAL, OOCMDBHKBND))
		{
			AHDDEHJAKCM key = new AHDDEHJAKCM(IEELGIJIDAL);
			if (!GIBHIJJNOJO.TryGetValue(key, out var value) || Time.frameCount - value.JNLNDLKGKDB > 1 || !PIGLIHLCPFM(value.HLBEMDFFEFE, OOCMDBHKBND))
			{
				GIBHIJJNOJO.set_Item(key, new CMELLOFHKDO(OOCMDBHKBND, Time.frameCount));
				LLFEIPHIKPO(IEELGIJIDAL, FJAIBKIKPOK);
			}
		}
	}

	[CompilerGenerated]
	private POEKHHPIFHJ OLAIBMOHOEA(EKOFJMJNECE IEELGIJIDAL)
	{
		return MNCDKAKEKFF?.MADFBHELHDH(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF;
	}

	[CompilerGenerated]
	private POEKHHPIFHJ EEOOMNIPLHA(EKOFJMJNECE IEELGIJIDAL)
	{
		if (MNCDKAKEKFF == null)
		{
			return POEKHHPIFHJ.GBAGCEGMLIF;
		}
		return MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL);
	}

	internal void MNJGOGHDJMC()
	{
		if (!(LOMANNJKLPH == null))
		{
			ADBEDPHHIAH();
			DCIHBLBDGBE();
			GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
			if (gameObject != null && gameObject.transform.IsChildOf(LOMANNJKLPH.transform))
			{
				gameObject.GetComponent<InputField>()?.DeactivateInputField();
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
	}

	private bool NMPPJKMDAAK(EKOFJMJNECE IEELGIJIDAL, bool FJAIBKIKPOK)
	{
		if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag || BOLGKBNHIJM == null)
		{
			return false;
		}
		BOLGKBNHIJM.MFCJPDELFJN(IEELGIJIDAL.DMPHBCMIKDG);
		if (FJAIBKIKPOK)
		{
			ACGMKLDPCFP(IEELGIJIDAL);
		}
		return true;
	}

	[CompilerGenerated]
	private POEKHHPIFHJ KBFAPLONEDH(EKOFJMJNECE IEELGIJIDAL)
	{
		if (MNCDKAKEKFF == null)
		{
			return POEKHHPIFHJ.GBAGCEGMLIF;
		}
		return MNCDKAKEKFF.LDBAHJLPNHA(IEELGIJIDAL);
	}

	private bool ICBPDBAKHFN(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (!KJPNBEBLLDN())
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		EKOFJMJNECE IEELGIJIDAL2;
		return NFNIFBDDLIG(IEELGIJIDAL, AIEBAHMNNCD, out IEELGIJIDAL2);
	}

	private void CIELNEGNDNG()
	{
		HJGAKLDIKHA.EFKBLGNEGBN(new PBMIIPFMOBO(AEMMAGNNCEO.WeaponPlugin, (EKOFJMJNECE IEELGIJIDAL) => MNCDKAKEKFF?.MADFBHELHDH(IEELGIJIDAL) ?? POEKHHPIFHJ.GBAGCEGMLIF, NACGGAFGOMD, HIPELNEMGHA: false, JJAJGNAMMLF, AKAOLCEJBPN, CCHDLNAPFDI, GCKHLMFIPPM));
	}

	private void CBGJGLFMMGG()
	{
		if (DOPGJDPOJAL())
		{
			DHOPONJPOAF();
		}
		JLKAFNINKCJ?.JCNGJHMOBBE(LNNJAJPDCIK: false);
		GGLPDACGJPN?.JCNGJHMOBBE(LNNJAJPDCIK: false, NKDKHJDOJPE);
		EKIFNCJAABB.EPNHNOGMGID("TempBag", "BagDetail");
	}

	private static bool DDPADEAKBCI()
	{
		if (Input.touchCount <= 0)
		{
			return Input.GetMouseButton(0);
		}
		TouchPhase phase = Input.GetTouch(0).phase;
		if (phase != TouchPhase.Ended)
		{
			return phase != TouchPhase.Canceled;
		}
		return false;
	}

	private void EJDCBNELNJJ(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD, List<EKOFJMJNECE> FAGOFPHFOOB)
	{
		if (FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD))
		{
			FAGOFPHFOOB.Add(IEELGIJIDAL);
		}
	}

	private bool OPJBNBELGDH(MELNFCGJEBN BACILMHKPHB, AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI, EKOFJMJNECE IEELGIJIDAL, PALJNICKNKO MGECHKNIMJO)
	{
		return BNOFDOIMFDA(AJJHPCKPHJO.CPHAJOBJLKL(BACILMHKPHB, IMJEPJKHLDA, FBGBLGMJDKI, IEELGIJIDAL, GIHBJHKCDEC(), MGECHKNIMJO));
	}

	private void LPFPECHIOOE()
	{
		BCMCJPJBHGL = JDFBJOAHCEK?.PBBOFCFIFIO;
		JIBDGFJIFMO?.GPIFIGEAKLH(JDFBJOAHCEK, BOLGKBNHIJM, BCMCJPJBHGL);
	}

	private AJJHPCKPHJO EMKFCMMPGMG(EADFMPPKFAD AIEBAHMNNCD, EKOFJMJNECE IEELGIJIDAL)
	{
		if (AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.WeaponPlugin)
		{
			return AJJHPCKPHJO.CPHAJOBJLKL(MELNFCGJEBN.DragDrop, AIEBAHMNNCD.FOGGPDJOKBP, AIEBAHMNNCD.ALDJLCIHILA, AIEBAHMNNCD.BCMMAKBMAKL, AIEBAHMNNCD.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), PALJNICKNKO.DragDrop);
		}
		return AJJHPCKPHJO.GBMNFPDKFLP(MELNFCGJEBN.DragDrop, AIEBAHMNNCD.ALDJLCIHILA, AIEBAHMNNCD.MKFFCONPOEJ, AIEBAHMNNCD.HLBEMDFFEFE, IEELGIJIDAL, GIHBJHKCDEC(), PALJNICKNKO.DragDrop);
	}

	private bool KMJPFGJPCFB(int AFPNBBOHOEO)
	{
		if (PLPOHJPFCAG)
		{
			return AFPNBBOHOEO == IDMEIPLABEB;
		}
		return false;
	}

	public void DGLNFAPBEKB(AEMMAGNNCEO IMJEPJKHLDA, int FBGBLGMJDKI)
	{
		ALKFKNGIPGJ();
		GGLPDACGJPN?.MFCNNCDDDFH(IMJEPJKHLDA, FBGBLGMJDKI);
		IIIGEDEJFMC();
	}

	private bool AKAOLCEJBPN(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return NOKELILOMOF(IEELGIJIDAL, AIEBAHMNNCD);
		}
		if (IEELGIJIDAL.DMPHBCMIKDG >= 0 && IEELGIJIDAL.MKFFCONPOEJ != LCBANOFJPJE.None)
		{
			return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
		}
		return false;
	}

	internal bool IBPNNNKJBIJ()
	{
		return PBMHBPEKFDP;
	}

	[CompilerGenerated]
	private POEKHHPIFHJ IAGLFMBKDJJ(EKOFJMJNECE IEELGIJIDAL)
	{
		return NFMAEKGOEBD(IEELGIJIDAL.DMPHBCMIKDG);
	}

	private void NFLJOMHCDDI(CHNNJKNHILK JGNFBLIAMCK)
	{
		if (JGNFBLIAMCK.IAFFPKECKKN && JGNFBLIAMCK.FOGGPDJOKBP == AEMMAGNNCEO.MainBag)
		{
			BNOFDOIMFDA(HFFNDBNFJJE(MELNFCGJEBN.SplitHalf, JGNFBLIAMCK, EKOFJMJNECE.GBAGCEGMLIF, PALJNICKNKO.QuickTransferKey));
		}
	}

	private static bool NGEAJLJJINL(AEMMAGNNCEO NAALIKDNMLM)
	{
		if (NAALIKDNMLM != AEMMAGNNCEO.Equipment && NAALIKDNMLM != AEMMAGNNCEO.SafeBox && NAALIKDNMLM != AEMMAGNNCEO.QuickBar && NAALIKDNMLM != AEMMAGNNCEO.MainBag)
		{
			return NAALIKDNMLM == AEMMAGNNCEO.TempBag;
		}
		return true;
	}

	private bool KLAEODPIHOH(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (BOLGKBNHIJM == null || BOLGKBNHIJM.GNMCNKMNPBO || !BOLGKBNHIJM.LPKGOMMPKNJ(IEELGIJIDAL, AIEBAHMNNCD, LCJIOMGHFNF: false, out var LALDIAJMAIA))
		{
			return false;
		}
		if (LALDIAJMAIA.HPJHGCMDJAB == OIHHGKKOHJB.ForwardBagAction)
		{
			EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI != null && !eFCOCGGDIFI.COMDICOKIAL(LALDIAJMAIA.MGBMEOHNEEK, out var OBEPKIONOOC))
			{
				NMAGEDKCMLG(LALDIAJMAIA.MGBMEOHNEEK, OBEPKIONOOC, BHMEPEMFCJP: true);
				return true;
			}
		}
		PHMMPDHDMEH(LALDIAJMAIA);
		return true;
	}

	private void GDGKFGOILDC(CHNNJKNHILK JGNFBLIAMCK)
	{
		if (JGNFBLIAMCK.FOGGPDJOKBP != AEMMAGNNCEO.MainBag)
		{
			KABPBKBDLAG(JGNFBLIAMCK);
		}
		else if (JGNFBLIAMCK.HJIBEKLKJEC && LIEHHGJCDIF(JGNFBLIAMCK).AFGHBBMPKNC)
		{
			BNOFDOIMFDA(HFFNDBNFJJE(MELNFCGJEBN.BackpackTempTransfer, JGNFBLIAMCK, EKOFJMJNECE.GBAGCEGMLIF, PALJNICKNKO.QuickTransferKey));
		}
	}

	private static bool PIGLIHLCPFM(HIHIFAFGBPG MDANKFBCFDK, HIHIFAFGBPG KOKKONFAHHP)
	{
		if (MDANKFBCFDK.FJLPDJOIEAI == KOKKONFAHHP.FJLPDJOIEAI && MDANKFBCFDK.KOKKEMABOMA == KOKKONFAHHP.KOKKEMABOMA && MDANKFBCFDK.INBEPFFJIJG == KOKKONFAHHP.INBEPFFJIJG && MDANKFBCFDK.GOGJIKLCEGG == KOKKONFAHHP.GOGJIKLCEGG && MDANKFBCFDK.FDPOEANBGEB == KOKKONFAHHP.FDPOEANBGEB && MDANKFBCFDK.EBIIFENCKDE == KOKKONFAHHP.EBIIFENCKDE && MDANKFBCFDK.MFEDIPDEJIO == KOKKONFAHHP.MFEDIPDEJIO && MDANKFBCFDK.JJDBINEHHEK == KOKKONFAHHP.JJDBINEHHEK && MDANKFBCFDK.DCNCKLOKFJM == KOKKONFAHHP.DCNCKLOKFJM)
		{
			return MDANKFBCFDK.MLMJINPDLGI == KOKKONFAHHP.MLMJINPDLGI;
		}
		return false;
	}

	private CNIDJNAKMND DJMHOCDONNO()
	{
		FPDOOPGCJJI fPDOOPGCJJI = new FPDOOPGCJJI(JDFBJOAHCEK, MMACAGOKCKF);
		AGAHOLMMFOL aGAHOLMMFOL = new AGAHOLMMFOL(MMACAGOKCKF);
		MLDCHMPNPJA mLDCHMPNPJA = new MLDCHMPNPJA(MMACAGOKCKF, () => BOLGKBNHIJM?.MICCMAMIMIB() ?? false);
		return new CNIDJNAKMND(JDFBJOAHCEK, new DKANABDJGGJ[3] { fPDOOPGCJJI, aGAHOLMMFOL, mLDCHMPNPJA }, fPDOOPGCJJI);
	}

	internal void AFCIKELAKHA(JDOEBBAABDG AGFOOEIJDHF)
	{
		if (IMGJCKONECM.GIHKAGKCKEL == AGFOOEIJDHF)
		{
			LPPCEGJDNNF();
			GHMCIIOCKFB.enabled = false;
			GHMCIIOCKFB.CDGBJPIFIIN(null);
			JNFOOGMOLFL = null;
			ECKBIGPENHE = null;
			JIBDGFJIFMO?.NGGCCIAGABF(null);
			IMGJCKONECM.EMKOHNOLFJN(null);
		}
	}

	private void CKCLBIKCHGP()
	{
		CDCHLBGEKAL = new DNHOGGDJAMB(JCNNGIBCELJ, JCNNGIBCELJ, NNCCFAPGPHB, OLIEDOMKLCN, NLAEEBDJBNC, IJIFNAEBHON, GDGKFGOILDC, FFFHCIEABAM, HJIIPKOPCCC, KABPBKBDLAG, NFLJOMHCDDI, LIEHHGJCDIF);
	}

	private bool BNOFDOIMFDA(AJJHPCKPHJO NJLELAOLJLP)
	{
		if (PLPOHJPFCAG)
		{
			return MOPHGBJFOIP.MJLFCAFBIFN(NJLELAOLJLP);
		}
		return false;
	}

	private void BCDCPGIONBC(bool GJNDCOKIPLN)
	{
		BGJLAFPINKK?.ANGCMEMJBKO(GJNDCOKIPLN);
	}

	private POEKHHPIFHJ BBDAMBAIGHK(EKOFJMJNECE IEELGIJIDAL)
	{
		if (JDFBJOAHCEK != null)
		{
			return JDFBJOAHCEK.JEPFPJPICDK(IEELGIJIDAL.DMPHBCMIKDG);
		}
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			return POEKHHPIFHJ.GBAGCEGMLIF;
		}
		return POEKHHPIFHJ.AFJFBDFDAPO(BCMCJPJBHGL);
	}

	private void PMAJPKJLNDK()
	{
		BOLGKBNHIJM?.JOLJOJBBCON();
	}

	private void OKNCOCGLBJL()
	{
		GGLPDACGJPN?.JOLJOJBBCON();
		PMAJPKJLNDK();
	}

	private void KHCOPENBCHG(bool GJNDCOKIPLN)
	{
		LFHAOOKJCAE = GJNDCOKIPLN;
		if (GJNDCOKIPLN)
		{
			JIBDGFJIFMO?.PGJNJLNAIKE();
			EMIMBNMAOFP();
			MMACAGOKCKF?.FOOOLPIBEPI();
		}
		else
		{
			JIBDGFJIFMO?.CEMBMABJBCB();
		}
	}

	private bool KPPIDEGHDGN(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (AIEBAHMNNCD == null)
		{
			return false;
		}
		if (EFOGLCBMIPE(AIEBAHMNNCD, IEELGIJIDAL))
		{
			return false;
		}
		if (JNBDCNFHLFD(IEELGIJIDAL, AIEBAHMNNCD, out var DMABCFMOFHP))
		{
			return DMABCFMOFHP;
		}
		return BNOFDOIMFDA(EMKFCMMPGMG(AIEBAHMNNCD, IEELGIJIDAL));
	}

	private void KHNOLFDBEOI(EADFMPPKFAD AIEBAHMNNCD, EKOFJMJNECE IEELGIJIDAL)
	{
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			if (!NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out var LAPAMFKFBEM))
			{
				if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.Equipment && OOJHJOOEOGN.NEOOFCJACGA(AIEBAHMNNCD.HLBEMDFFEFE))
				{
					FLAJEHHJNIF(AIEBAHMNNCD, IEELGIJIDAL);
				}
				else
				{
					EBKIANCIKLJ.BCHALHMDDGC(2002007);
				}
				return;
			}
			if (LAPAMFKFBEM.ENADOCEEBKN == AEMMAGNNCEO.None)
			{
				return;
			}
			IEELGIJIDAL = LAPAMFKFBEM;
		}
		GPCCJMLAFHI(AIEBAHMNNCD, IEELGIJIDAL);
		FLAJEHHJNIF(AIEBAHMNNCD, IEELGIJIDAL);
	}

	internal void BDAHAPKMOAL(HIHIFAFGBPG OEDJAIAEONJ, int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK, RectTransform GOPJEDPDFCE)
	{
		ALKFKNGIPGJ();
		EMIMBNMAOFP();
		GPJAEDPFLBP iMJEPJKHLDA = new GPJAEDPFLBP
		{
			FOGGPDJOKBP = AEMMAGNNCEO.WeaponPlugin,
			ALDJLCIHILA = BGDOLMNJGOA,
			BCMMAKBMAKL = MEIPFEEBMBE.None,
			MKFFCONPOEJ = KMGKMBGJOCK,
			HLBEMDFFEFE = OEDJAIAEONJ
		};
		if (DJLLMGDKBEC != null && DJLLMGDKBEC.NFPCBJLKFBL() && CFHAEMGJDGO.PHPCCOMOIIE(iMJEPJKHLDA))
		{
			OLIEDOMKLCN();
			return;
		}
		EKIFNCJAABB?.HMEDFPFPEAH("BagDetail");
		DJLLMGDKBEC?.IKAMBECIJAH(OEDJAIAEONJ, BGDOLMNJGOA, KMGKMBGJOCK, GOPJEDPDFCE);
		CFHAEMGJDGO.FEFCMDCNIAL(iMJEPJKHLDA);
		BDFEHIDAFHA = Time.frameCount;
	}

	private GJLLHNIDDDH ICNIPAJJIFC(ScrollListChild KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null)
		{
			return null;
		}
		KGNMBIOBCLO.PNIJEOPHBEE();
		Transform transform = KGNMBIOBCLO.JBJILGPFMHJ();
		if ((object)transform != null)
		{
			transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (!(transform != null))
		{
			return null;
		}
		return new GJLLHNIDDDH(transform);
	}

	private bool FCKGEKJPFLJ(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (HBAJCFLIBCE(IEELGIJIDAL, AIEBAHMNNCD, out var IKJOHEINOBO))
		{
			return IKJOHEINOBO;
		}
		string ACDPFEEBAEG;
		if (AIEBAHMNNCD != null && JCFBEKBMEJI.AFHDFIAFOOI != null)
		{
			return JCFBEKBMEJI.AFHDFIAFOOI.EGPOIKDAMIA(EMKFCMMPGMG(AIEBAHMNNCD, IEELGIJIDAL), out ACDPFEEBAEG);
		}
		return false;
	}

	private void AEHCCNBCIFD(EADFMPPKFAD AIEBAHMNNCD, List<EKOFJMJNECE> FAGOFPHFOOB)
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null || AIEBAHMNNCD == null || !AIEBAHMNNCD.HLBEMDFFEFE.AFFJPPPMDLD || (AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.MainBag && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.TempBag && AIEBAHMNNCD.FOGGPDJOKBP != AEMMAGNNCEO.SafeBox))
		{
			return;
		}
		HIHIFAFGBPG hIHIFAFGBPG = AIEBAHMNNCD.HLBEMDFFEFE;
		if (OOJHJOOEOGN.DNGPJHHNOCE(hIHIFAFGBPG, out var MFKPKHGPOCK) || AKDFOIBPNNM.NPCLIEAPDLP(hIHIFAFGBPG, out MFKPKHGPOCK))
		{
			EJDCBNELNJJ(new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.Equipment,
				DMPHBCMIKDG = MFKPKHGPOCK,
				BCMMAKBMAKL = MEIPFEEBMBE.None
			}, AIEBAHMNNCD, FAGOFPHFOOB);
			return;
		}
		bool flag = BNGIIKOMADA.ODDGPKCJGLP(hIHIFAFGBPG.KOKKEMABOMA);
		MEIPFEEBMBE KMGKMBGJOCK = MEIPFEEBMBE.None;
		if (flag || KIGFIGGANEF(hIHIFAFGBPG, out KMGKMBGJOCK))
		{
			List<IOKBEPFEKPN> list = eFCOCGGDIFI.NIPCPBBNHPI()?.FJHJBJLCIOC;
			int num = 0;
			while (list != null && num < list.Count)
			{
				if (flag)
				{
					for (int i = 0; i < 4; i++)
					{
						EJDCBNELNJJ(new EKOFJMJNECE
						{
							ENADOCEEBKN = AEMMAGNNCEO.WeaponPlugin,
							DMPHBCMIKDG = num,
							BCMMAKBMAKL = MEIPFEEBMBE.None,
							MKFFCONPOEJ = (LCBANOFJPJE)i
						}, AIEBAHMNNCD, FAGOFPHFOOB);
					}
				}
				else
				{
					EJDCBNELNJJ(new EKOFJMJNECE
					{
						ENADOCEEBKN = AEMMAGNNCEO.Weapon,
						DMPHBCMIKDG = num,
						BCMMAKBMAKL = KMGKMBGJOCK
					}, AIEBAHMNNCD, FAGOFPHFOOB);
				}
				num++;
			}
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(hIHIFAFGBPG.KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null && dataById.GJFCJGGJDFM != 0)
		{
			List<HIHIFAFGBPG> list2 = eFCOCGGDIFI.BFGKPJFFPDE();
			int num2 = 0;
			while (list2 != null && num2 < list2.Count)
			{
				EJDCBNELNJJ(new EKOFJMJNECE
				{
					ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
					DMPHBCMIKDG = num2,
					BCMMAKBMAKL = MEIPFEEBMBE.None
				}, AIEBAHMNNCD, FAGOFPHFOOB);
				num2++;
			}
		}
	}

	private static bool EFOGLCBMIPE(EADFMPPKFAD AIEBAHMNNCD, EKOFJMJNECE IEELGIJIDAL)
	{
		if (AIEBAHMNNCD.FOGGPDJOKBP == AEMMAGNNCEO.QuickBar)
		{
			return IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.QuickBar;
		}
		return false;
	}

	private bool NFNIFBDDLIG(EKOFJMJNECE BCFNMDKPOAM, EADFMPPKFAD AIEBAHMNNCD, out EKOFJMJNECE IEELGIJIDAL)
	{
		IEELGIJIDAL = EKOFJMJNECE.GBAGCEGMLIF;
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (AIEBAHMNNCD == null || eFCOCGGDIFI == null || BCFNMDKPOAM.DMPHBCMIKDG >= 0)
		{
			return false;
		}
		GPJAEDPFLBP iMJEPJKHLDA = new GPJAEDPFLBP
		{
			FOGGPDJOKBP = AIEBAHMNNCD.FOGGPDJOKBP,
			ALDJLCIHILA = AIEBAHMNNCD.ALDJLCIHILA,
			BCMMAKBMAKL = AIEBAHMNNCD.BCMMAKBMAKL,
			MKFFCONPOEJ = AIEBAHMNNCD.MKFFCONPOEJ,
			HLBEMDFFEFE = AIEBAHMNNCD.HLBEMDFFEFE
		};
		return eFCOCGGDIFI.NFNIFBDDLIG(iMJEPJKHLDA, BCFNMDKPOAM, GIHBJHKCDEC(), out IEELGIJIDAL);
	}

	private bool FHOPDGANLOM(AEEJGAHDLDJ AAPIANLGOFJ)
	{
		switch (AAPIANLGOFJ)
		{
		case AEEJGAHDLDJ.TargetSpaceInsufficient:
			EBKIANCIKLJ.BCHALHMDDGC(2002008);
			return true;
		case AEEJGAHDLDJ.TargetSlotIncompatible:
			EBKIANCIKLJ.BCHALHMDDGC(2002007);
			return true;
		case AEEJGAHDLDJ.BulletUnloadMainBagFull:
			EBKIANCIKLJ.BCHALHMDDGC(2002047);
			return true;
		case AEEJGAHDLDJ.EquipAttachmentNeedEquipment:
			EBKIANCIKLJ.BCHALHMDDGC(2012005);
			return true;
		case AEEJGAHDLDJ.EquipAttachmentNoAdapter:
			EBKIANCIKLJ.BCHALHMDDGC(2012006);
			return true;
		case AEEJGAHDLDJ.LockedSlotCannotDiscard:
			EBKIANCIKLJ.BCHALHMDDGC(2002053);
			return true;
		case AEEJGAHDLDJ.PendingConflict:
			return true;
		default:
			return false;
		}
	}

	private void FLAJEHHJNIF(EADFMPPKFAD AIEBAHMNNCD, EKOFJMJNECE IEELGIJIDAL)
	{
		if (AIEBAHMNNCD != null && KLAEODPIHOH(IEELGIJIDAL, AIEBAHMNNCD))
		{
			return;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (AIEBAHMNNCD == null || eFCOCGGDIFI == null)
		{
			return;
		}
		if (IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin && IEELGIJIDAL.DMPHBCMIKDG >= 0 && IEELGIJIDAL.MKFFCONPOEJ == LCBANOFJPJE.None)
		{
			FHOPDGANLOM(AEEJGAHDLDJ.TargetSlotIncompatible);
			return;
		}
		AJJHPCKPHJO nJLELAOLJLP = EMKFCMMPGMG(AIEBAHMNNCD, IEELGIJIDAL);
		if (!eFCOCGGDIFI.COMDICOKIAL(nJLELAOLJLP, out var OBEPKIONOOC))
		{
			NMAGEDKCMLG(nJLELAOLJLP, OBEPKIONOOC);
		}
	}

	private void CGOKAEGMCPN()
	{
		BDFLDPLJFNI = true;
		if (!(LOMANNJKLPH == null))
		{
			BEJNLEGCBEL();
		}
	}

	private static bool POGGKPINBLH(EKOFJMJNECE IEELGIJIDAL)
	{
		if (IEELGIJIDAL.DMPHBCMIKDG >= 0)
		{
			if (IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.TempBag && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.MainBag && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.SafeBox && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Equipment && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.QuickBar && IEELGIJIDAL.ENADOCEEBKN != AEMMAGNNCEO.Weapon)
			{
				return IEELGIJIDAL.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin;
			}
			return true;
		}
		return false;
	}

	private void HJIIPKOPCCC(CHNNJKNHILK JGNFBLIAMCK)
	{
		int num = -1;
		if (JGNFBLIAMCK.IAFFPKECKKN && JGNFBLIAMCK.FOGGPDJOKBP == AEMMAGNNCEO.MainBag)
		{
			num = JGNFBLIAMCK.ALDJLCIHILA;
		}
		else if (JGNFBLIAMCK.BFFOGKGOFHL && JGNFBLIAMCK.KKGEHCPMFDC.ENADOCEEBKN == AEMMAGNNCEO.MainBag)
		{
			num = JGNFBLIAMCK.KKGEHCPMFDC.DMPHBCMIKDG;
		}
		if (num >= 0)
		{
			OPJBNBELGDH(MELNFCGJEBN.ToggleBackpackLock, AEMMAGNNCEO.MainBag, num, EKOFJMJNECE.GBAGCEGMLIF, PALJNICKNKO.QuickTransferKey);
		}
	}

	private bool NOKELILOMOF(EKOFJMJNECE IEELGIJIDAL, EADFMPPKFAD AIEBAHMNNCD)
	{
		if (FHAMABFEDGK(IEELGIJIDAL, AIEBAHMNNCD))
		{
			if (!NHLNKIHAKBE(IEELGIJIDAL, AIEBAHMNNCD, out var LAPAMFKFBEM) || LAPAMFKFBEM.ENADOCEEBKN == AEMMAGNNCEO.None)
			{
				return false;
			}
			IEELGIJIDAL = LAPAMFKFBEM;
		}
		return FCKGEKJPFLJ(IEELGIJIDAL, AIEBAHMNNCD);
	}
}
