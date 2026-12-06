using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GF2.Message;
using UI.Panel.ActivityKittyCafe.CafeMakePanel;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KAMLBAFOHGG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum IPDCGKBEPFK
	{
		Festival,
		Limited
	}

	public enum FKIPBMBEMLH
	{
		Dialogue,
		Init,
		Playing,
		Pause,
		ShowWindow,
		WinGame
	}

	public class CFAANJFBDPH
	{
		[CompilerGenerated]
		private readonly uint EEHILFMHHOH__BackingField;

		public bool HJHNNCMCBGH;

		[CompilerGenerated]
		private readonly MMNMOENLJMI HBNKAIKFOIB__BackingField;

		public uint BJHIGAPDGBP
		{
			[CompilerGenerated]
			get
			{
				return EEHILFMHHOH__BackingField;
			}
		}

		public MMNMOENLJMI HNOBDDMAMNP
		{
			[CompilerGenerated]
			get
			{
				return HBNKAIKFOIB__BackingField;
			}
		}

		public CFAANJFBDPH(uint IHCHOJFOAAJ)
		{
			EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
			HJHNNCMCBGH = false;
			HBNKAIKFOIB__BackingField = LKPKEOCIFAI.EIKMPICLICC.GetDataById(IHCHOJFOAAJ);
		}
	}

	public class IILEFEIJALF
	{
		public uint KJCIKGFCDEP;

		public IPDCGKBEPFK NCOMDIFMKLO;

		public IILEFEIJALF(uint NAJIIMOICOE, IPDCGKBEPFK NLJONKNPIAL)
		{
			KJCIKGFCDEP = NAJIIMOICOE;
			NCOMDIFMKLO = NLJONKNPIAL;
		}
	}

	private class BEJCDLICIOM
	{
		public Transform BPNAMLNEDMJ;

		public Image HOLIGFLIEDK;

		public Transform AEFOKJIAPPC;

		public Transform LEBCABKNGAB;

		public BEJCDLICIOM(Transform BPNAMLNEDMJ, Image IFECOKPIPNB, Transform AEFOKJIAPPC, Transform LEBCABKNGAB)
		{
			this.BPNAMLNEDMJ = BPNAMLNEDMJ;
			HOLIGFLIEDK = IFECOKPIPNB;
			this.AEFOKJIAPPC = AEFOKJIAPPC;
			this.LEBCABKNGAB = LEBCABKNGAB;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NFKDKDCLBBP : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public KAMLBAFOHGG _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KAMLBAFOHGG kAMLBAFOHGG = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					kAMLBAFOHGG.LANGIGIIELO = FKIPBMBEMLH.Pause;
					kAMLBAFOHGG.HAENBBJNFBG?.OFCHJEBIIKP();
					kAMLBAFOHGG.AHOINJPNMHJ?.OFCHJEBIIKP();
					awaiter = UniTask.Delay((int)KNJKKFOFJLB * 1000).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				kAMLBAFOHGG.LANGIGIIELO = FKIPBMBEMLH.Playing;
				if (kAMLBAFOHGG.LFJDKLIKMGI == null)
				{
					kAMLBAFOHGG.BNDGOEKHNNC();
				}
				else
				{
					kAMLBAFOHGG.BADCLOBLNNM.SetInteger("Temperature", 2);
					kAMLBAFOHGG.LFJDKLIKMGI.EKPALGJNNIE();
					kAMLBAFOHGG.LPKGJAHAIMA();
				}
				kAMLBAFOHGG.GMOEFFMDMFJ.get_Item(kAMLBAFOHGG.BNIBCANBKDG).MDFFJFIEBAO();
				kAMLBAFOHGG.ADAADPAPDCA();
				kAMLBAFOHGG.HJLBODMJBCE = kAMLBAFOHGG.BOKJCDEKANP >= 3;
				kAMLBAFOHGG.OHKJDLLPNAP = false;
				kAMLBAFOHGG.LHCKNHINFIG = false;
				kAMLBAFOHGG.GICBDMJOPJL = 1;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AFKKENDLBBM : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public KAMLBAFOHGG _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KAMLBAFOHGG kAMLBAFOHGG = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					kAMLBAFOHGG.HLDLPIFLFLE(LIGNEHLDCCF: false);
					awaiter = UniTask.Delay((int)KNJKKFOFJLB * 1000).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
				kAMLBAFOHGG.HJHNNCMCBGH();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class DGOLNCNJMEM
	{
		public List<uint> newTargets;

		public KAMLBAFOHGG _003C_003E4__this;

		public DGOLNCNJMEM()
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

		internal void LKLHPMALGCL(int errorCodeNo)
		{
			if (errorCodeNo != -1000001)
			{
				return;
			}
			COGGCDOPKCC.GFABKGKPFLM gFABKGKPFLM = new COGGCDOPKCC.GFABKGKPFLM
			{
				NAJIIMOICOE = _003C_003E4__this.NAJIIMOICOE
			};
			foreach (uint item in newTargets)
			{
				gFABKGKPFLM.OFMLKNCMDKN.Add(LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(item));
			}
			gFABKGKPFLM.GABHIJJKEOE = () =>
			{
				Singleton<LMAIIFAKIDH>.Instance.FNKPDNIBNOD();
			};
			_003C_003E4__this.JKFDPBFPCEB();
			gFABKGKPFLM.FKLGJMMHDNG = _003C_003E4__this.MFKKEAGIFLC;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeSelloutDialog, gFABKGKPFLM);
		}
	}

	[CompilerGenerated]
	private sealed class AINGCEPDJAI
	{
		public int earnings;

		public int oldNum;

		public KAMLBAFOHGG _003C_003E4__this;

		public AINGCEPDJAI()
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

		internal void KEGELPDFJKA(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				NAEBHMKPHOO.MLFCAMEAJCH lCHDHKPOFMB = new NAEBHMKPHOO.MLFCAMEAJCH(PDHEEPMJBLB: _003C_003E4__this.FDDCMJEAKPG().Item1, BDJMFPDEPJH: LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE, JFBKJGDLHGH: _003C_003E4__this.IBCBEBGPFGC.Count, EDJKLFHIFMB: earnings, ICLAKKOKEKM: oldNum);
				_003C_003E4__this.JKFDPBFPCEB();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDailySelloutDialog, lCHDHKPOFMB);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NOAMMKNBBKO : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public KAMLBAFOHGG _003C_003E4__this;

		private uint _003CdialogueId_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KAMLBAFOHGG CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				if (CS_0024_003C_003E8__locals20.NGDMPDEHBIL != null)
				{
					_003CdialogueId_003E5__2 = CS_0024_003C_003E8__locals20.NGDMPDEHBIL.ACKKEJFBADC;
					CS_0024_003C_003E8__locals20.HLDLPIFLFLE(LIGNEHLDCCF: false);
					CS_0024_003C_003E8__locals20.CPABNECANMF(KeyCode.Escape, CS_0024_003C_003E8__locals20.NLHEFBAELJH);
					CS_0024_003C_003E8__locals20.HBOFFMCBFLO(KeyCode.Space);
					CS_0024_003C_003E8__locals20.CHKAIIPBMED.ResetTrigger(EKPALGJNNIE);
					CS_0024_003C_003E8__locals20.CHKAIIPBMED.SetTrigger(JFDGPGHLCKL);
					CS_0024_003C_003E8__locals20.DDAACNGPGEO.CCIKKJPJLHH(AGLHHLLCJJN: true, () =>
					{
						CS_0024_003C_003E8__locals20.DDAACNGPGEO = null;
					});
					awaiter = UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, CS_0024_003C_003E8__locals20.MLLNNPOCEDM.GetCancellationTokenOnDestroy()).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00f1;
				}
				goto end_IL_000e;
				IL_00f1:
				awaiter.GetResult();
				if (CS_0024_003C_003E8__locals20.BFNMHCFDELN == APPKLJPNHMB.Show)
				{
					CS_0024_003C_003E8__locals20.HLDLPIFLFLE(LIGNEHLDCCF: true);
					CS_0024_003C_003E8__locals20.CHKAIIPBMED.KJKHOEOBEPE(JLDANEKNAAH: false);
					CS_0024_003C_003E8__locals20.LANGIGIIELO = FKIPBMBEMLH.Pause;
					CS_0024_003C_003E8__locals20.PFIALDGBFPG();
					CS_0024_003C_003E8__locals20.PHMAEELMAAO(DIFALMIJJAK: true);
					Singleton<EEDEOLNDCFF>.Instance?.KJHPHEEFAOK();
					MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(_003CdialogueId_003E5__2, 1u, 2u);
					Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, _003CdialogueId_003E5__2, (int ONIFPOFFDEJ) =>
					{
						CS_0024_003C_003E8__locals20.BFGJIJMBFGN = true;
					});
					CS_0024_003C_003E8__locals20.NGDMPDEHBIL = null;
					CS_0024_003C_003E8__locals20.FOICDKAJJEC = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class NFBPODDKNJL
	{
		public ENNGOFMOFJA item;

		public KAMLBAFOHGG _003C_003E4__this;

		internal void OLNMIGEJCJM()
		{
			if (item != null)
			{
				item.MHEEICBDOEE();
				_003C_003E4__this.JNGOJMFDGCM.HPHCNHJIOMP(item.IIOABMACGMK);
			}
		}

		public NFBPODDKNJL()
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

	private bool ADKDKLCIJIA;

	private List<LKIGGIKILNI> IPLMCJBGFIH;

	private int BNIBCANBKDG;

	private List<LKIGGIKILNI> LFICKHPMPDP;

	private readonly int FABENHMNNJO = 6;

	private List<CFAANJFBDPH> NKCODOMAPKO;

	private int MBPKFEEDGBD;

	private List<CFAANJFBDPH> HPKEJEIKJDE;

	private int HOLCNAPLIHE;

	private IPDCGKBEPFK NLJONKNPIAL;

	private FKIPBMBEMLH LANGIGIIELO = FKIPBMBEMLH.Init;

	private uint NAJIIMOICOE;

	private bool LKBJICJMKGK = true;

	private float AFBCAAPGAIL;

	private float NDHGCJJJBJM = LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE;

	private double DMPPHGNDFOF;

	private int KDPLDOLNIOD = int.MaxValue;

	private int KCBCBNHFOIG = int.MaxValue;

	private List<float> ELOINOEFNDD;

	[CompilerGenerated]
	private int DBFDFNCALAG__BackingField;

	public int BOACIPLPDDL;

	public bool DHKIOMFIJGE;

	private int NEGPNMNLJCG;

	private CICOLOCCDBC OJDAGHLHNCM;

	private bool MFKKEAGIFLC;

	private bool BFGJIJMBFGN = true;

	private List<KittyCafeMakeSpine> GMOEFFMDMFJ;

	private List<KHLJANAHEGJ> LFEBNNJNGMB;

	private bool HODDLCNKJOC;

	private AJKNCHEJGEA HAENBBJNFBG;

	private AJKNCHEJGEA OGGIDJBPHOA;

	private KFLIAGEDAPH LFJDKLIKMGI;

	public static float PAHFLKLMAIC = 130f;

	public static float KNJKKFOFJLB = 1.5f;

	public static float EDNOCFHFNCE = 0.2f;

	private List<ODBCMLCEBHK> GHINLCCAADH;

	private List<ODBCMLCEBHK> DOIJNMHNMBP;

	private bool FECLOLGCBNI;

	private int PKNFPEFAONK;

	private MMNMOENLJMI BGBIBFMIBCP;

	private AJKNCHEJGEA AHOINJPNMHJ;

	private AJKNCHEJGEA ALNMKDBGEBP;

	private bool OHKJDLLPNAP;

	private bool LHCKNHINFIG;

	private int GICBDMJOPJL;

	private bool HPEOCKHOLKJ;

	private List<KFLIAGEDAPH.DKDIPDDKKCJ> ECFFMGBPNOA = new List<KFLIAGEDAPH.DKDIPDDKKCJ>();

	private int BOKJCDEKANP;

	private bool HJLBODMJBCE;

	private KFLIAGEDAPH.DKDIPDDKKCJ FFGEAAHDHFD;

	private bool GIPIEKABMIK;

	private List<BEJCDLICIOM> DBMBGKEPIPG = new List<BEJCDLICIOM>(3);

	public KittyCafeMakeSpine PJJBPLECFAD;

	private bool GBHGKCPBKDK = true;

	private AJKNCHEJGEA JCEAONGKKFE;

	private uint MNPMGGPNHBN;

	private float DKELGDNMOLJ;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private APBHBAGHJCD NGDMPDEHBIL;

	private HPIOJLJMBLL FOICDKAJJEC;

	public KittyCafeMakeSpine DDAACNGPGEO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Component ALECGJNLLNK;

	private Component BALPIFAECBK;

	private GFButton GNDFPJKMCKC;

	private GFButton KFNBKEJJNNA;

	private GFButton LJLIFHJINPO;

	private GFButton MBJLJHDIGEO;

	private GFButton CPIPAOPLPME;

	private GFButton NDPFMCHHCNA;

	private GFButton MFFNNPBLOBM;

	private GFButton GMNAMFHKFNG;

	private GFButton LPCPOPNJHFM;

	private GFButton HAJODCCCIOH;

	private GFButton EGCDGONFIJK;

	private GFButton FMKKEIHDIKC;

	private GFButton MCCKNPGMNHI;

	private Component BHCHHDEDOPK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild HPOJHHLHOLN;

	private ScrollListChild KAJIADBBMCL;

	private ScrollListChild DIOHNNKPADA;

	private Component HDNOCBKKKCH;

	private RectTransform CDJGOMODJAB;

	private RectTransform HLDAOAONHHA;

	private RectTransform BPHFDKHMCAP;

	private Animator PDBBNODDAHA;

	private Image GCLAMIDCKEG;

	private Component PACFLAJOAII;

	private RectTransform GPFGNKEDPOL;

	private RectTransform IMFEJJCDNJI;

	private Component KEJHOBAACLJ;

	private RectTransform BGILGPNGKJB;

	private RectTransform KKLCLCGJIKM;

	private RectTransform GNFHFEIFCIM;

	private ScrollListChild IIDHHFILHAE;

	private SmoothMask JIOGBBNINNP;

	private RectTransform BMNNMPFDNMJ;

	private RectTransform MHNJAKMHHGE;

	private RectTransform HJKOKKOBNHA;

	private RectTransform PDGPLJFPPDM;

	private Image DLABECIBKKA;

	private RectTransform LDHDDKEBJJM;

	private RectTransform MEOGPBFMAIJ;

	private RectTransform HLDKKPIEIGE;

	private Image DPFPGPIKACP;

	private RectTransform OBNCMONLMLB;

	private RectTransform OGJGPBAHKLC;

	private Animator GNCKOGJNJDO;

	private Text MIFDJNKHAEC;

	private GFButton NADPBMKKKLP;

	private GFButton CDMHCAJBMCM;

	private Text PHFCKFEONJG;

	private Text JNPILGNPHGO;

	private Text CBGMBKKFIHA;

	private SmoothMask AMKFPJFJEFP;

	private ScrollListChild JNGOJMFDGCM;

	private Animator CHKAIIPBMED;

	private GFButton ENIHGNMFCMH;

	private Text NHPFLPCEEAA;

	private Text PKFKHBDEMNG;

	private RectTransform CPGCFLLBDBD;

	private RectTransform CDPLACJGHCJ;

	private Text AEAEMNGPIFA;

	private SmoothMask EIJEINGACII;

	private GFButton JMHELEJKLEP;

	private GFButton GJGDBLOGALK;

	private GFButton OOHDMHEHCJN;

	private GFButton PBDPOLDKPPI;

	private GFButton PAMPOBDMJHM;

	private GFButton LIMNGCBHACB;

	private GFButton JMACGAJJJME;

	private GFButton FHDEKFCNEFD;

	private GFButton OGIFLEFHDFE;

	private GFButton KMMOEDHCOII;

	private GFButton NGKPHDGMDOE;

	private GFButton NEGFPNIABKK;

	private Image PBCKLHGDMFO;

	private Image NFBJKFNNLBE;

	private Image PGCHOBFOFMC;

	private Image HDLHAMGKELJ;

	private Image NIJOMAAAMJD;

	private Image BAKJBGLEABK;

	private Image JGJKIMNLMFJ;

	private Image PFHDPIGIENK;

	private Image MPOPCBFFJEF;

	private Image JKMLCCIBDCP;

	private Image DIJADKFGKFB;

	private Image BKPNKLFFFEE;

	private Image FHHJDMDMAEF;

	private Image OLLCMFBFKJF;

	private Component LPHKIFGKOOP;

	private Image KLMJFCMCPCC;

	private Image PMNLLJODNCD;

	private Image PBCKCLEPGLK;

	private Image KJNAONNIKBD;

	private Image IEJCJJAJEID;

	private TextImgColorList DDKCKKGKDJI;

	private Image IFDBPEJFMPA;

	private Animator KNLOEPNJDIK;

	private Animator BMJFLPHOBEO;

	private ScrollListChild FBMBOEOLGPB;

	private Image LMOJAIEHJMC;

	private Image AFFIIGEKHKM;

	private Image LGKCGGMGLAH;

	private Image JGAFKHMMGJB;

	private RectTransform DAHHHNLFCEP;

	private Animator BADCLOBLNNM;

	private Image GHAHPDCFJOK;

	private Animator GMAMIMAFKMB;

	private Text CODCJAHHAHH;

	private RectTransform CNIFEGIPMAA;

	public Dictionary<KFLIAGEDAPH.DKDIPDDKKCJ, FJNHJMEKMOD> GOBDPKEBJOE = new Dictionary<KFLIAGEDAPH.DKDIPDDKKCJ, FJNHJMEKMOD>();

	public Dictionary<uint, PHHCLFGIMAM> PFGKIMOHBHB = new Dictionary<uint, PHHCLFGIMAM>();

	public List<uint> IBCBEBGPFGC = new List<uint>();

	public List<uint> POEBPIFNBMA = new List<uint>();

	private KittyCafeMakeSpine MGCAMJLFFIN;

	private KittyCafeMakeSpine GPPPKIDPPJC;

	public List<CFAANJFBDPH> MJMBLGGOAKH => NKCODOMAPKO;

	public int EODHPJJNGJH => MBPKFEEDGBD;

	public List<CFAANJFBDPH> FHIEHMGPLHJ => HPKEJEIKJDE;

	public int CABFKOMGPHA => HOLCNAPLIHE;

	public FKIPBMBEMLH NJGEBHKAAEP => LANGIGIIELO;

	private int GFNCMLBLKKJ
	{
		get
		{
			if (IPLMCJBGFIH != null && KCBCBNHFOIG == int.MaxValue)
			{
				KCBCBNHFOIG = 0;
				foreach (LKIGGIKILNI item in IPLMCJBGFIH)
				{
					List<uint> list = (from s in item.EMGKDHAHJFM.Split(',')
						select uint.Parse(s)).ToList();
					if (!string.IsNullOrEmpty(item.NJEHPNJMFCE))
					{
						list.AddRange(from s in item.NJEHPNJMFCE.Split(',')
							select uint.Parse(s));
					}
					foreach (uint item2 in list)
					{
						MMNMOENLJMI dataById = LKPKEOCIFAI.EIKMPICLICC.GetDataById(item2);
						int num = Singleton<LMAIIFAKIDH>.Instance.GEHLIHEGFDH(dataById.BBFMOAKKHLN);
						KCBCBNHFOIG += num;
					}
				}
			}
			return KCBCBNHFOIG;
		}
	}

	private int HCCLIJOBOCJ
	{
		[CompilerGenerated]
		get
		{
			return DBFDFNCALAG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DBFDFNCALAG__BackingField = value;
		}
	}

	public KFLIAGEDAPH ECEADEFBOKC => LFJDKLIKMGI;

	public bool CJEDJCEAMIP => OHKJDLLPNAP;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		uint jIHMFFKGFAF = Singleton<LMAIIFAKIDH>.Instance.NIKBCHNOEKO();
		GFFPOOAGOOM(jIHMFFKGFAF, null);
	}

	private void IGDGBGFLNAO(KittyCafeMakeSpine ENLMGGLOEFO)
	{
		DAHHHNLFCEP.KJKHOEOBEPE(JLDANEKNAAH: true);
		LANGIGIIELO = FKIPBMBEMLH.Dialogue;
	}

	private void BMEGMOIFNIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MFKKEAGIFLC = true;
	}

	public bool PMHGEEMKGBE(KFLIAGEDAPH.DKDIPDDKKCJ KGKPNEBOKHH)
	{
		if (OHKJDLLPNAP && HPEOCKHOLKJ)
		{
			LFJDKLIKMGI.JFKGNNBHFLA(CEDIIINDDMP: true);
			return false;
		}
		return true;
	}

	private void GCGDLIOBCOP()
	{
		CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		LGKCGGMGLAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		JGAFKHMMGJB.KJKHOEOBEPE(JLDANEKNAAH: true);
		CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
		LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AFFIIGEKHKM.KJKHOEOBEPE(JLDANEKNAAH: true);
		int item = FDDCMJEAKPG().Item1;
		JNPILGNPHGO.text = item.ToString();
		PHFCKFEONJG.text = IBCBEBGPFGC.Count.ToString();
		AMKFPJFJEFP.FillAmount = (float)BNIBCANBKDG / (float)IPLMCJBGFIH.Count;
		CBGMBKKFIHA.text = Singleton<LMAIIFAKIDH>.Instance.DBDCHOAKJPH(HCCLIJOBOCJ).ToString();
		AEAEMNGPIFA.text = TimeSpan.FromSeconds(NDHGCJJJBJM).ToString("mm\\:ss");
		EIJEINGACII.FillAmount = NDHGCJJJBJM / (float)LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE;
	}

	private void KGLMENCMMJK(uint BDAJECAJIAP)
	{
		FOICDKAJJEC = LKPKEOCIFAI.JKDPLBJGKMI.GetDataById(BDAJECAJIAP);
		_ = FOICDKAJJEC.OBLCBPDOBOI;
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
		{
			NHPFLPCEEAA.text = FOICDKAJJEC.FCMKJABEDAA.EFBNCCHMFCE;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1)
		{
			NHPFLPCEEAA.text = FOICDKAJJEC.GACIOBIDCLC.EFBNCCHMFCE;
		}
		if (FOICDKAJJEC.OBLCBPDOBOI != 0)
		{
			PKFKHBDEMNG.text = FOICDKAJJEC.EAJCEDBIOPF.EFBNCCHMFCE;
		}
		else
		{
			PKFKHBDEMNG.text = string.Format(FOICDKAJJEC.EAJCEDBIOPF.EFBNCCHMFCE, Singleton<AccountNetCmdHandler>.Instance.GetName());
		}
	}

	public void NFHIHDHODGN()
	{
		if (LANGIGIIELO == FKIPBMBEMLH.Pause)
		{
			LANGIGIIELO = FKIPBMBEMLH.Playing;
		}
	}

	private void ABPNBCKLLCH(GameObject PJIBLJBPEAO)
	{
		LANGIGIIELO = FKIPBMBEMLH.Pause;
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			MIJLJOLFOMF.DOFNKGAFBCF lCHDHKPOFMB = new MIJLJOLFOMF.DOFNKGAFBCF(NAJIIMOICOE, EFDIEAOEGJM: true);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeTargetDialog, lCHDHKPOFMB);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDailyTargetDialog, NDHGCJJJBJM);
		}
	}

	private void FODFGNBPNCI()
	{
		if (LANGIGIIELO != FKIPBMBEMLH.Playing)
		{
			return;
		}
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			NDHGCJJJBJM -= Time.deltaTime;
			if (NDHGCJJJBJM <= 0f)
			{
				NDHGCJJJBJM = 0f;
				LANGIGIIELO = FKIPBMBEMLH.WinGame;
				HJHNNCMCBGH();
				return;
			}
		}
		AFBCAAPGAIL -= Time.deltaTime;
		AFBCAAPGAIL = JFHIBJPBMHB(AFBCAAPGAIL);
		if (!(AFBCAAPGAIL <= 0f))
		{
			return;
		}
		AFBCAAPGAIL = 0f;
		LBNAPMDLJFL(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ, PHJBMJKAIEC: false);
		for (int i = 0; i < GMOEFFMDMFJ.Count; i++)
		{
			KittyCafeMakeSpine kittyCafeMakeSpine = GMOEFFMDMFJ.get_Item(i);
			if (i == BNIBCANBKDG)
			{
				kittyCafeMakeSpine.AKLKDJOMNEE(AGLHHLLCJJN: true, PHJBMJKAIEC: false);
			}
			else
			{
				kittyCafeMakeSpine.GGOMNMCKOBJ();
			}
		}
		BNIBCANBKDG++;
		if (BNIBCANBKDG >= IPLMCJBGFIH.Count)
		{
			LANGIGIIELO = FKIPBMBEMLH.WinGame;
			HJHNNCMCBGH();
			return;
		}
		LFJDKLIKMGI.JHMKOHKHPFB();
		MMBCDLFKANE();
		DPKLKLGGJFL();
		FOLBHFCONGK();
	}

	private void KFINMOHBBMG(int INBEPFFJIJG)
	{
		if (OJDAGHLHNCM == null)
		{
			OJDAGHLHNCM = new CICOLOCCDBC(FBMBOEOLGPB.JBJILGPFMHJ());
		}
		OJDAGHLHNCM.DDFBDNBDPON(NLJONKNPIAL, INBEPFFJIJG).Forget();
	}

	private void PILLLCNBFLO()
	{
	}

	private void JKFDPBFPCEB()
	{
		if (GBHGKCPBKDK)
		{
			KNLOEPNJDIK.SetTrigger("UIFadeOut");
			BMJFLPHOBEO.SetTrigger("FadeOut");
			GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
			GBHGKCPBKDK = false;
		}
	}

	[CompilerGenerated]
	private void OBDPNAKOBGP(GameObject PJIBLJBPEAO)
	{
		if (LANGIGIIELO == FKIPBMBEMLH.Playing)
		{
			LANGIGIIELO = FKIPBMBEMLH.Pause;
			ALIAIBMNBDD.ICMFGLKOGEJ lCHDHKPOFMB = new ALIAIBMNBDD.ICMFGLKOGEJ
			{
				NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(275167),
				HOLNGGADBOO = () =>
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIKittyCafeMakePanel);
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDialog, lCHDHKPOFMB);
		}
	}

	private void FOLBHFCONGK()
	{
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			IEDCBIMBDDC();
		}
		else
		{
			GCGDLIOBCOP();
		}
		MIFDJNKHAEC.text = Singleton<LMAIIFAKIDH>.Instance.OGILLAGFNAL().ToString();
		NADPBMKKKLP.KJKHOEOBEPE(Singleton<LMAIIFAKIDH>.Instance.OGILLAGFNAL() > 0);
	}

	private void GHFOEHPIIIG(KittyCafeMakeSpine BPNAMLNEDMJ)
	{
		foreach (KittyCafeMakeSpine item in GMOEFFMDMFJ)
		{
			if (!item.CJMIODAMPAK)
			{
				return;
			}
		}
		HPOJHHLHOLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		HODDLCNKJOC = true;
		ALBKAOGPPCF();
		if (GMOEFFMDMFJ.get_Item(0).IsDialoguePos)
		{
			foreach (KittyCafeMakeSpine item2 in GMOEFFMDMFJ)
			{
				item2.JPEOECMKEBD();
			}
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.75f, (object BPHHALPPCME) =>
			{
				HOOONAECLID();
				HLDLPIFLFLE(LIGNEHLDCCF: true);
			});
		}
		else
		{
			HOOONAECLID();
			HLDLPIFLFLE(LIGNEHLDCCF: true);
		}
		DLJAFHBHKHA();
	}

	private float OBGGONIMFKA()
	{
		float num = 0f;
		uint num2 = Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(LMAIIFAKIDH.LHLFBNEPPLO.AddTime);
		if (num2 == 0)
		{
			return num;
		}
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(num2);
		if (dataById != null)
		{
			float num3 = (float)dataById.MJBGOAHCLND / 100f;
			num += num3;
		}
		return num;
	}

	private void DIPMJHNPGPF()
	{
		FECLOLGCBNI = true;
		GHINLCCAADH = new List<ODBCMLCEBHK>();
		for (int i = 0; i < 10; i++)
		{
			Transform transform = null;
			transform = ((KAJIADBBMCL.transform.childCount <= i) ? KAJIADBBMCL.GHHMGPGKEBD() : KAJIADBBMCL.transform.GetChild(i));
			ODBCMLCEBHK oDBCMLCEBHK = new ODBCMLCEBHK(transform);
			oDBCMLCEBHK.AGHHMENBCAK(IDJOLHPECMD: false);
			oDBCMLCEBHK.NGEAKPCEBBH(FMDHHEJLPML: true);
			GHINLCCAADH.Add(oDBCMLCEBHK);
		}
	}

	private void ADAADPAPDCA(bool LODEBMEKPDB = false)
	{
		IPLMCJBGFIH.get_Item(BNIBCANBKDG);
		MNJAAJJIJBK();
		uint num;
		if (MBPKFEEDGBD < NKCODOMAPKO.Count)
		{
			num = NKCODOMAPKO.get_Item(MBPKFEEDGBD).BJHIGAPDGBP;
			CNIFEGIPMAA.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (LODEBMEKPDB)
			{
				return;
			}
		}
		else
		{
			num = HPKEJEIKJDE.get_Item(HOLCNAPLIHE).BJHIGAPDGBP;
			CNIFEGIPMAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MMNMOENLJMI mMNMOENLJMI = (BGBIBFMIBCP = LKPKEOCIFAI.EIKMPICLICC.GetDataById(num));
		if (mMNMOENLJMI == null)
		{
			return;
		}
		DCLHIBHKHKB.text = mMNMOENLJMI.DBCHFKDOFCJ.EFBNCCHMFCE;
		int num2 = 0;
		for (int i = 0; i < 10; i++)
		{
			ODBCMLCEBHK oDBCMLCEBHK = GHINLCCAADH.get_Item(i);
			oDBCMLCEBHK.AGHHMENBCAK(IDJOLHPECMD: true);
			oDBCMLCEBHK.NGEAKPCEBBH(FMDHHEJLPML: true);
		}
		GOFFIBLFDIK(mMNMOENLJMI.EMLHMLDBFPE);
		num2 += GHINLCCAADH.get_Item(0).HACMGHNIMIE(mMNMOENLJMI.BBBPCMOAOJK);
		num2 += GHINLCCAADH.get_Item(1).HACMGHNIMIE(mMNMOENLJMI.BEKOFAAOMBN);
		num2 += GHINLCCAADH.get_Item(2).HACMGHNIMIE(mMNMOENLJMI.PKLABFNKNFH);
		num2 += GHINLCCAADH.get_Item(3).HACMGHNIMIE(mMNMOENLJMI.NEBPHJEJMLF);
		for (int j = 4; j < 10; j++)
		{
			if (num2 < 4)
			{
				GHINLCCAADH.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
				GHINLCCAADH.get_Item(j).NGEAKPCEBBH(FMDHHEJLPML: true);
				num2++;
			}
			else
			{
				GHINLCCAADH.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
				GHINLCCAADH.get_Item(j).NGEAKPCEBBH(FMDHHEJLPML: true);
			}
		}
		DOIJNMHNMBP = new List<ODBCMLCEBHK>();
		foreach (ODBCMLCEBHK item in GHINLCCAADH)
		{
			if (item.AOJLKMGGJCD && !item.GBAGCEGMLIF)
			{
				item.EABCIINFCBH(DOIJNMHNMBP.Count == 0);
				DOIJNMHNMBP.Add(item);
				item.PFCMEJCNCJO(DOIJNMHNMBP.Count - 1);
			}
		}
		FECLOLGCBNI = true;
		IMFEJJCDNJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		PKNFPEFAONK = 0;
		ECFFMGBPNOA.Clear();
	}

	public void OCIMBHLMHIA()
	{
		int value = ECEADEFBOKC.OCIMBHLMHIA();
		BADCLOBLNNM.SetInteger("Temperature", value);
	}

	private void DJMENECNOFL()
	{
		uint jIHMFFKGFAF = Singleton<LMAIIFAKIDH>.Instance.NIKBCHNOEKO();
		GFFPOOAGOOM(jIHMFFKGFAF, null);
		GMNLBEEEKMA(0u);
	}

	private void GMNLBEEEKMA(uint IAAFGOJKEDN)
	{
		if (IAAFGOJKEDN != 0)
		{
			MADAOLEBLHJ();
		}
		BGILGPNGKJB.KJKHOEOBEPE(IAAFGOJKEDN == 1);
		KKLCLCGJIKM.KJKHOEOBEPE(IAAFGOJKEDN == 2);
		GNFHFEIFCIM.KJKHOEOBEPE(IAAFGOJKEDN == 3);
	}

	public void HLFFHEJBPGF()
	{
		if (LFICKHPMPDP.Count > 0)
		{
			Vector2 anchoredPosition = HPOJHHLHOLN.GetComponent<RectTransform>().anchoredPosition;
			LKIGGIKILNI lKIGGIKILNI = LFICKHPMPDP.get_Item(0);
			LFICKHPMPDP.RemoveAt(0);
			KHLJANAHEGJ kHLJANAHEGJ = new KHLJANAHEGJ(IIDHHFILHAE.GHHMGPGKEBD());
			LFEBNNJNGMB.Add(kHLJANAHEGJ);
			KittyCafeMakeSpine kittyCafeMakeSpine = KittyCafeMakeSpine.GGIMPGKPCML(HPOJHHLHOLN.transform, lKIGGIKILNI, BHNNAJNKMLD);
			if (null == kittyCafeMakeSpine)
			{
				UnityEngine.Debug.LogError($"mylog: 错误的CafeCustomer： {lKIGGIKILNI.IHCHOJFOAAJ}");
				return;
			}
			Vector2 dPADODCKOMF = new Vector2(anchoredPosition.x - PAHFLKLMAIC * 5f, anchoredPosition.y);
			kittyCafeMakeSpine.FBDPGDOINDK(dPADODCKOMF);
			kittyCafeMakeSpine.OELBFFGPCDD(kHLJANAHEGJ);
			PJJBPLECFAD = kittyCafeMakeSpine;
			GMOEFFMDMFJ.Add(kittyCafeMakeSpine);
		}
	}

	public void LBNAPMDLJFL(uint LJBINOGLNBO, bool PHJBMJKAIEC)
	{
		LKIGGIKILNI dataById = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(LJBINOGLNBO);
		if (dataById == null)
		{
			return;
		}
		if (PHJBMJKAIEC)
		{
			Singleton<LMAIIFAKIDH>.Instance.FNJIBOFJBDB(LMAIIFAKIDH.HIOPOCDMPGL.MeetCustomer, NAJIIMOICOE, 1);
			Singleton<LMAIIFAKIDH>.Instance.FNJIBOFJBDB(LMAIIFAKIDH.HIOPOCDMPGL.SpecialGuests, NAJIIMOICOE, dataById.OBLCBPDOBOI, 1);
		}
		if (!PFGKIMOHBHB.ContainsKey(LJBINOGLNBO))
		{
			PFGKIMOHBHB.Add(LJBINOGLNBO, new PHHCLFGIMAM());
		}
		if ((NLJONKNPIAL == IPDCGKBEPFK.Limited) & PHJBMJKAIEC)
		{
			IBCBEBGPFGC.Add(LJBINOGLNBO);
		}
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			NEGPNMNLJCG++;
		}
		List<uint> list = (from s in dataById.EMGKDHAHJFM.Split(',')
			select uint.Parse(s)).ToList();
		List<uint> list2 = new List<uint>();
		if (!string.IsNullOrEmpty(dataById.NJEHPNJMFCE))
		{
			list2.AddRange(from s in dataById.NJEHPNJMFCE.Split(',')
				select uint.Parse(s));
		}
		float num = list.Count + list2.Count;
		double num2 = EODHPJJNGJH + CABFKOMGPHA;
		DMPPHGNDFOF += num2 / (double)num;
	}

	private void GOFFIBLFDIK(uint KBDANJBLDEE)
	{
		string fMEGPAFPPMG = "Icon_KittyCafe_Temperature_2";
		bool flag = false;
		switch (KBDANJBLDEE)
		{
		case 0u:
			fMEGPAFPPMG = "Icon_KittyCafe_Temperature_2";
			flag = false;
			break;
		case 1u:
			fMEGPAFPPMG = "Icon_KittyCafe_Temperature_1";
			flag = true;
			break;
		case 2u:
			fMEGPAFPPMG = "Icon_KittyCafe_Temperature_3";
			flag = true;
			break;
		}
		GHAHPDCFJOK.sprite = APCFNMEIDEM.MACCCIEPAOO(fMEGPAFPPMG);
		CLBDKFOCJCK(flag);
		GICBDMJOPJL = 0;
		HPEOCKHOLKJ = !flag;
	}

	private void HOOONAECLID()
	{
		HPOJHHLHOLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		PDBBNODDAHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		FGKNJBAMDMC();
		BPKHPEIEODC();
		KICAKPOMOPN();
		BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO.Fast);
		BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO.Expensive);
		BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO.More);
		LANGIGIIELO = FKIPBMBEMLH.Playing;
	}

	public void LPKGJAHAIMA()
	{
		if (!BADCLOBLNNM.gameObject.activeSelf)
		{
			BADCLOBLNNM.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		BADCLOBLNNM.ResetTrigger("FadeOut");
		BADCLOBLNNM.SetTrigger("FadeIn");
	}

	private void DLIDHBPPNMK(KittyCafeMakeSpine ENLMGGLOEFO)
	{
		ENLMGGLOEFO.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
	}

	public void BBJMMLFGDGI()
	{
		int value = ECEADEFBOKC.BBJMMLFGDGI();
		BADCLOBLNNM.SetInteger("Temperature", value);
	}

	private void NOEBDJAMHHK()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NADPBMKKKLP).onClick = OGPKMKKCIAL;
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM).onClick = ABPNBCKLLCH;
		MLMKNPCIAIB(IHNIGKKFKBL.OnKittyCafeUpgrade, BMEGMOIFNIP);
	}

	private void ANAMIBPDPKC()
	{
		if (LANGIGIIELO == FKIPBMBEMLH.Playing)
		{
			if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
			{
				AEAEMNGPIFA.text = TimeSpan.FromSeconds(NDHGCJJJBJM).ToString("mm\\:ss");
				EIJEINGACII.FillAmount = NDHGCJJJBJM / (float)LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE;
			}
			LKIGGIKILNI lKIGGIKILNI = IPLMCJBGFIH.get_Item(BNIBCANBKDG);
			float num = AFBCAAPGAIL / (float)lKIGGIKILNI.HILBHGCCCFF;
			JIOGBBNINNP.FillAmount = 1f - num;
			if (num >= ELOINOEFNDD.get_Item(1))
			{
				DDKCKKGKDJI.JPMGGLICMPB(0);
			}
			else if (ELOINOEFNDD.get_Item(1) > num && num >= ELOINOEFNDD.get_Item(2))
			{
				DDKCKKGKDJI.JPMGGLICMPB(1);
			}
			else if (ELOINOEFNDD.get_Item(2) >= num)
			{
				DDKCKKGKDJI.JPMGGLICMPB(2);
			}
			ELOINOEFNDD.get_Item(2);
		}
	}

	private void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OIDNMMMKHCI();
		};
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (LANGIGIIELO == FKIPBMBEMLH.Playing)
			{
				LANGIGIIELO = FKIPBMBEMLH.Pause;
				ALIAIBMNBDD.ICMFGLKOGEJ lCHDHKPOFMB = new ALIAIBMNBDD.ICMFGLKOGEJ
				{
					NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(275167),
					HOLNGGADBOO = () =>
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIKittyCafeMakePanel);
					}
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDialog, lCHDHKPOFMB);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(ENIHGNMFCMH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (BFGJIJMBFGN)
			{
				BFGJIJMBFGN = false;
				if (LANGIGIIELO == FKIPBMBEMLH.Dialogue && FOICDKAJJEC != null)
				{
					if (FOICDKAJJEC.FJMIGGHJDHN == 0)
					{
						DMEPBEJOLED().Forget();
					}
					else
					{
						KGLMENCMMJK(FOICDKAJJEC.FJMIGGHJDHN);
						BFGJIJMBFGN = true;
					}
				}
			}
		};
	}

	[CompilerGenerated]
	private void AELHAFEOJNO()
	{
		DDAACNGPGEO = null;
	}

	private void BCIOPDFPGPO(APBHBAGHJCD BAAHEMLFNKA, LKIGGIKILNI ONGLHHLABHN)
	{
		DAHHHNLFCEP.KJKHOEOBEPE(JLDANEKNAAH: false);
		Vector2 anchoredPosition = DAHHHNLFCEP.GetComponent<RectTransform>().anchoredPosition;
		DDAACNGPGEO = KittyCafeMakeSpine.GGIMPGKPCML(DAHHHNLFCEP.transform, ONGLHHLABHN, IGDGBGFLNAO);
		if (null == DDAACNGPGEO)
		{
			UnityEngine.Debug.LogError($"mylog: 错误的CafeCustomer： {ONGLHHLABHN.IHCHOJFOAAJ}");
			return;
		}
		Vector2 dPADODCKOMF = new Vector2(anchoredPosition.x, anchoredPosition.y);
		DDAACNGPGEO.FBDPGDOINDK(dPADODCKOMF);
	}

	private void HJHNNCMCBGH()
	{
		JOBAJKIOFGB(HAGLNLAFGNA: false);
		HLDLPIFLFLE(LIGNEHLDCCF: false);
		ALNMKDBGEBP?.OFCHJEBIIKP();
		LKBJICJMKGK = true;
		ALNMKDBGEBP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
			{
				DGOLNCNJMEM CS_0024_003C_003E8__locals13 = new DGOLNCNJMEM();
				CS_0024_003C_003E8__locals13._003C_003E4__this = this;
				CS_0024_003C_003E8__locals13.newTargets = new List<uint>();
				foreach (uint item in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(NAJIIMOICOE).AEBGIGLHENM)
				{
					if (Singleton<LMAIIFAKIDH>.Instance.AHAHNAIPLFC(item) && !POEBPIFNBMA.Contains(item))
					{
						CS_0024_003C_003E8__locals13.newTargets.Add(item);
					}
				}
				Singleton<LMAIIFAKIDH>.Instance.LMIFIJCNMNP();
				Singleton<LMAIIFAKIDH>.Instance.JKHJFJOFKMB(NAJIIMOICOE, CS_0024_003C_003E8__locals13.newTargets, PFGKIMOHBHB, (int errorCodeNo) =>
				{
					if (errorCodeNo == -1000001)
					{
						COGGCDOPKCC.GFABKGKPFLM gFABKGKPFLM = new COGGCDOPKCC.GFABKGKPFLM
						{
							NAJIIMOICOE = CS_0024_003C_003E8__locals13._003C_003E4__this.NAJIIMOICOE
						};
						foreach (uint item2 in CS_0024_003C_003E8__locals13.newTargets)
						{
							gFABKGKPFLM.OFMLKNCMDKN.Add(LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(item2));
						}
						gFABKGKPFLM.GABHIJJKEOE = () =>
						{
							Singleton<LMAIIFAKIDH>.Instance.FNKPDNIBNOD();
						};
						CS_0024_003C_003E8__locals13._003C_003E4__this.JKFDPBFPCEB();
						gFABKGKPFLM.FKLGJMMHDNG = CS_0024_003C_003E8__locals13._003C_003E4__this.MFKKEAGIFLC;
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeSelloutDialog, gFABKGKPFLM);
					}
				});
			}
			else
			{
				AINGCEPDJAI CS_0024_003C_003E8__locals18 = new AINGCEPDJAI();
				CS_0024_003C_003E8__locals18._003C_003E4__this = this;
				CS_0024_003C_003E8__locals18.earnings = Singleton<LMAIIFAKIDH>.Instance.DBDCHOAKJPH(HCCLIJOBOCJ);
				CS_0024_003C_003E8__locals18.oldNum = (int)Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG;
				JMACIPOIOEG();
				Singleton<LMAIIFAKIDH>.Instance.LOJCDBCPOJB((uint)CS_0024_003C_003E8__locals18.earnings, IBCBEBGPFGC, JAKHAOOKDBC(), (int errorCodeNo) =>
				{
					if (errorCodeNo == -1000001)
					{
						NAEBHMKPHOO.MLFCAMEAJCH lCHDHKPOFMB = new NAEBHMKPHOO.MLFCAMEAJCH(PDHEEPMJBLB: CS_0024_003C_003E8__locals18._003C_003E4__this.FDDCMJEAKPG().Item1, BDJMFPDEPJH: LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE, JFBKJGDLHGH: CS_0024_003C_003E8__locals18._003C_003E4__this.IBCBEBGPFGC.Count, EDJKLFHIFMB: CS_0024_003C_003E8__locals18.earnings, ICLAKKOKEKM: CS_0024_003C_003E8__locals18.oldNum);
						CS_0024_003C_003E8__locals18._003C_003E4__this.JKFDPBFPCEB();
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDailySelloutDialog, lCHDHKPOFMB);
					}
				});
			}
			LFJDKLIKMGI.GGMBBFPLMHH();
			BADCLOBLNNM.SetInteger("Temperature", 2);
			GICBDMJOPJL = 1;
			LFJDKLIKMGI.JHMKOHKHPFB();
			BADCLOBLNNM.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	public void ILKJENKLNFJ()
	{
		AHOINJPNMHJ?.OFCHJEBIIKP();
	}

	private uint DCCNGEKNAEF()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		list2.Add(GICBDMJOPJL);
		for (int i = 0; i < 4; i++)
		{
			if (i > ECFFMGBPNOA.Count - 1)
			{
				list2.Add(0);
			}
			else
			{
				list2.Add((int)ECFFMGBPNOA.get_Item(i));
			}
		}
		foreach (CFAANJFBDPH item in NKCODOMAPKO)
		{
			if (!item.HJHNNCMCBGH)
			{
				list.Clear();
				if (item.HNOBDDMAMNP.EMLHMLDBFPE == 0)
				{
					list.Add(1);
				}
				else if (item.HNOBDDMAMNP.EMLHMLDBFPE == 1)
				{
					list.Add(0);
				}
				else if (item.HNOBDDMAMNP.EMLHMLDBFPE == 2)
				{
					list.Add(2);
				}
				list.Add((int)item.HNOBDDMAMNP.BBBPCMOAOJK);
				list.Add((int)item.HNOBDDMAMNP.BEKOFAAOMBN);
				list.Add((int)item.HNOBDDMAMNP.PKLABFNKNFH);
				list.Add((int)item.HNOBDDMAMNP.NEBPHJEJMLF);
				if (list.SequenceEqual(list2))
				{
					item.HJHNNCMCBGH = true;
					return item.BJHIGAPDGBP;
				}
			}
		}
		return 0u;
	}

	public void AOPMJKHLGJI()
	{
		GOBDPKEBJOE.Clear();
		List<uint> list = HIDFMGDEHBC();
		List<uint> list2 = BDHMAKHJKJK();
		foreach (KFLIAGEDAPH.DKDIPDDKKCJ value in Enum.GetValues(typeof(KFLIAGEDAPH.DKDIPDDKKCJ)))
		{
			if (value != KFLIAGEDAPH.DKDIPDDKKCJ.None)
			{
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(EANLGNOHIBE, value.ToString());
				if (list.Contains((uint)value))
				{
					FJNHJMEKMOD fJNHJMEKMOD = new FJNHJMEKMOD(transform, value, LKPKEOCIFAI.PJFJFJJAGON.GetDataById((uint)value), this);
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
					fJNHJMEKMOD.LPPAJJGAGKC(!list2.Contains((uint)value));
					GOBDPKEBJOE.Add(value, fJNHJMEKMOD);
				}
				else
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
	}

	private void BNDGOEKHNNC()
	{
		Transform transform = null;
		transform = ((DIOHNNKPADA.transform.childCount <= 1) ? DIOHNNKPADA.GHHMGPGKEBD() : DIOHNNKPADA.transform.GetChild(1));
		LFJDKLIKMGI = new KFLIAGEDAPH(transform, HKCJMDBAODP);
		BADCLOBLNNM.KJKHOEOBEPE(JLDANEKNAAH: true);
		BADCLOBLNNM.SetInteger("Temperature", 2);
		GICBDMJOPJL = 1;
	}

	public void HJKBGIBHMPG()
	{
		if (LANGIGIIELO == FKIPBMBEMLH.Playing)
		{
			LANGIGIIELO = FKIPBMBEMLH.Pause;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FODFGNBPNCI();
		ANAMIBPDPKC();
	}

	private void IEDCBIMBDDC()
	{
		CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		LGKCGGMGLAH.KJKHOEOBEPE(JLDANEKNAAH: true);
		JGAFKHMMGJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		LMOJAIEHJMC.KJKHOEOBEPE(JLDANEKNAAH: true);
		AFFIIGEKHKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PHFCKFEONJG.text = (IPLMCJBGFIH.Count - BNIBCANBKDG).ToString();
		var (num, num2) = FDDCMJEAKPG();
		JNPILGNPHGO.text = num + "/" + num2;
		AMKFPJFJEFP.FillAmount = (float)BNIBCANBKDG / (float)IPLMCJBGFIH.Count;
		CBGMBKKFIHA.text = HCCLIJOBOCJ + "/" + GFNCMLBLKKJ;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (LKBJICJMKGK)
		{
			if (LANGIGIIELO == FKIPBMBEMLH.WinGame)
			{
				MPCNKJNKGOL();
				if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
				{
					NAJIIMOICOE++;
					if (LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(NAJIIMOICOE) == null)
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
						return;
					}
				}
				if (GMOEFFMDMFJ != null && GMOEFFMDMFJ.Count > 0)
				{
					foreach (KittyCafeMakeSpine item in GMOEFFMDMFJ)
					{
						item.GCOIBHGFMOC();
					}
					GMOEFFMDMFJ.Clear();
				}
			}
			MPCNKJNKGOL();
			PCAKGAFDMAH();
			AOPMJKHLGJI();
			DIPMJHNPGPF();
			FGKNJBAMDMC();
			ADAADPAPDCA();
			FOLBHFCONGK();
			if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
			{
				MIJLJOLFOMF.DOFNKGAFBCF lCHDHKPOFMB = new MIJLJOLFOMF.DOFNKGAFBCF(NAJIIMOICOE, EFDIEAOEGJM: false);
				JKFDPBFPCEB();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeTargetDialog, lCHDHKPOFMB);
			}
			else
			{
				JKFDPBFPCEB();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDailyTargetDialog, NDHGCJJJBJM);
			}
			LANGIGIIELO = FKIPBMBEMLH.ShowWindow;
			LKBJICJMKGK = false;
		}
		else if (LANGIGIIELO == FKIPBMBEMLH.Pause)
		{
			LANGIGIIELO = FKIPBMBEMLH.Playing;
			DLJAFHBHKHA();
		}
		else
		{
			if (LANGIGIIELO != FKIPBMBEMLH.ShowWindow && LANGIGIIELO != FKIPBMBEMLH.WinGame)
			{
				return;
			}
			LANGIGIIELO = FKIPBMBEMLH.Init;
			if (GMOEFFMDMFJ != null && GMOEFFMDMFJ.Count > 0)
			{
				foreach (KittyCafeMakeSpine item2 in GMOEFFMDMFJ)
				{
					item2.GCOIBHGFMOC();
				}
				GMOEFFMDMFJ.Clear();
			}
			MPCNKJNKGOL();
			NNCFKPKCINA();
			FOLBHFCONGK();
		}
	}

	[AsyncStateMachine(typeof(NFKDKDCLBBP))]
	private UniTaskVoid FAPIOHMMNBH()
	{
		NFKDKDCLBBP stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void PHMAEELMAAO(bool DIFALMIJJAK = false)
	{
		HLDLPIFLFLE(LIGNEHLDCCF: false);
		HODDLCNKJOC = false;
		Vector2 anchoredPosition = HPOJHHLHOLN.GetComponent<RectTransform>().anchoredPosition;
		GMOEFFMDMFJ = new List<KittyCafeMakeSpine>();
		LFEBNNJNGMB = new List<KHLJANAHEGJ>();
		LFICKHPMPDP = new List<LKIGGIKILNI>();
		if (IPLMCJBGFIH.Count > FABENHMNNJO)
		{
			LFICKHPMPDP.AddRange(IPLMCJBGFIH.GetRange(FABENHMNNJO, IPLMCJBGFIH.Count - FABENHMNNJO));
		}
		int num = Mathf.Min(FABENHMNNJO, IPLMCJBGFIH.Count);
		for (int i = 0; i < num; i++)
		{
			LKIGGIKILNI lKIGGIKILNI = IPLMCJBGFIH.get_Item(i);
			KHLJANAHEGJ kHLJANAHEGJ = new KHLJANAHEGJ(IIDHHFILHAE.GHHMGPGKEBD());
			LFEBNNJNGMB.Add(kHLJANAHEGJ);
			KittyCafeMakeSpine kittyCafeMakeSpine = KittyCafeMakeSpine.GGIMPGKPCML(HPOJHHLHOLN.transform, lKIGGIKILNI, GHFOEHPIIIG);
			if (null == kittyCafeMakeSpine)
			{
				UnityEngine.Debug.LogError($"mylog: 错误的CafeCustomer： {lKIGGIKILNI.IHCHOJFOAAJ}");
				continue;
			}
			float num2 = PAHFLKLMAIC * (float)i;
			if (DIFALMIJJAK)
			{
				num2 += PAHFLKLMAIC * 2f;
			}
			Vector2 dPADODCKOMF = new Vector2(anchoredPosition.x - num2, anchoredPosition.y);
			kittyCafeMakeSpine.FBDPGDOINDK(dPADODCKOMF, DIFALMIJJAK);
			kittyCafeMakeSpine.OELBFFGPCDD(kHLJANAHEGJ);
			GMOEFFMDMFJ.Add(kittyCafeMakeSpine);
		}
	}

	private void DPKLKLGGJFL()
	{
		HLFFHEJBPGF();
		JOBAJKIOFGB(HAGLNLAFGNA: false);
		HAENBBJNFBG?.OFCHJEBIIKP();
		AHOINJPNMHJ?.OFCHJEBIIKP();
		LANGIGIIELO = FKIPBMBEMLH.Pause;
		FGKNJBAMDMC();
		BPKHPEIEODC();
		HAENBBJNFBG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(KNJKKFOFJLB, (object BPHHALPPCME) =>
		{
			KICAKPOMOPN();
		});
	}

	[CompilerGenerated]
	private void MMLGJLDAMAC(object BPHHALPPCME)
	{
		HLDLPIFLFLE(LIGNEHLDCCF: true);
		LANGIGIIELO = FKIPBMBEMLH.Playing;
		KICAKPOMOPN();
	}

	private List<uint> BDHMAKHJKJK()
	{
		List<uint> list = new List<uint>();
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			return Enumerable.Select(LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(NAJIIMOICOE).KBDANJBLDEE.Split(','), uint.Parse).ToList();
		}
		uint num = Singleton<LMAIIFAKIDH>.Instance.HKNHADGECON;
		return Enumerable.Select(LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num).KBDANJBLDEE.Split(','), uint.Parse).ToList();
	}

	[CompilerGenerated]
	private void COHLECEKBDH(object PDHMIFOADMN)
	{
		GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void KFEECNONNJI(object BPHHALPPCME)
	{
		HOOONAECLID();
		HLDLPIFLFLE(LIGNEHLDCCF: true);
	}

	[CompilerGenerated]
	private void PJGJKGEJIFA(int ONIFPOFFDEJ)
	{
		BFGJIJMBFGN = true;
	}

	[CompilerGenerated]
	private void KMGDEMJCKLM(GameObject PJIBLJBPEAO)
	{
		if (!BFGJIJMBFGN)
		{
			return;
		}
		BFGJIJMBFGN = false;
		if (LANGIGIIELO == FKIPBMBEMLH.Dialogue && FOICDKAJJEC != null)
		{
			if (FOICDKAJJEC.FJMIGGHJDHN == 0)
			{
				DMEPBEJOLED().Forget();
				return;
			}
			KGLMENCMMJK(FOICDKAJJEC.FJMIGGHJDHN);
			BFGJIJMBFGN = true;
		}
	}

	private void HKCJMDBAODP()
	{
		bool flag = false;
		bool flag2 = !OHKJDLLPNAP || !FECLOLGCBNI || PKNFPEFAONK + 1 != DOIJNMHNMBP.Count || !LHCKNHINFIG || !HPEOCKHOLKJ;
		if (flag2 && PKNFPEFAONK > 0 && (BGBIBFMIBCP.NNCMBHOBHKC != 901 || BGBIBFMIBCP.NNCMBHOBHKC != 902 || BGBIBFMIBCP.NNCMBHOBHKC != 903))
		{
			flag = AFMELECDKKB();
			if (flag)
			{
				flag2 = false;
			}
		}
		uint num = 0u;
		if (flag2)
		{
			num = DCCNGEKNAEF();
			if (num != 0)
			{
				flag2 = false;
			}
		}
		else
		{
			num = BGBIBFMIBCP.LNDDNIDDPND;
			NKCODOMAPKO.get_Item(MBPKFEEDGBD).HJHNNCMCBGH = true;
		}
		if (flag2)
		{
			if (PKNFPEFAONK > 0)
			{
				GMOEFFMDMFJ.get_Item(BNIBCANBKDG).DLKLJGCPGML(MGAENHIMKNK: true);
				LFJDKLIKMGI.HJHNNCMCBGH(DJKBBMOMJNC: true);
				MMBCDLFKANE();
				FAPIOHMMNBH().Forget();
			}
			else
			{
				LFJDKLIKMGI.HCACLDKOOCC();
			}
			return;
		}
		BOKJCDEKANP = 0;
		LFJDKLIKMGI.HJHNNCMCBGH(flag);
		MMBCDLFKANE();
		if (flag)
		{
			GMOEFFMDMFJ.get_Item(BNIBCANBKDG).CJKPJNKEKGJ(MGAENHIMKNK: true);
		}
		MMNMOENLJMI dataById = LKPKEOCIFAI.EIKMPICLICC.GetDataById(num);
		int num2 = Singleton<LMAIIFAKIDH>.Instance.GEHLIHEGFDH(dataById.BBFMOAKKHLN);
		HCLFKAEDCKI(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ, num, num2, BBBLCEDDCJM: false);
		KFINMOHBBMG(num2);
		HCCLIJOBOCJ += num2;
		bool flag3 = false;
		for (int i = 0; i < NKCODOMAPKO.Count; i++)
		{
			if (!NKCODOMAPKO.get_Item(i).HJHNNCMCBGH)
			{
				MBPKFEEDGBD = i;
				break;
			}
			if (i == NKCODOMAPKO.Count - 1 && NKCODOMAPKO.get_Item(i).HJHNNCMCBGH)
			{
				MBPKFEEDGBD = NKCODOMAPKO.Count;
				break;
			}
		}
		if (MBPKFEEDGBD >= NKCODOMAPKO.Count && HOLCNAPLIHE >= HPKEJEIKJDE.Count)
		{
			flag3 = true;
			LBNAPMDLJFL(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ, PHJBMJKAIEC: true);
			MFOAOOOLODP(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ);
			for (int j = 0; j < GMOEFFMDMFJ.Count; j++)
			{
				KittyCafeMakeSpine kittyCafeMakeSpine = GMOEFFMDMFJ.get_Item(j);
				if (j == BNIBCANBKDG)
				{
					kittyCafeMakeSpine.BEDIPDHAGKL(1000, AGLHHLLCJJN: true, PHJBMJKAIEC: true).Forget();
				}
				else
				{
					kittyCafeMakeSpine.CPNOBDFEPBA(1000).Forget();
				}
			}
			BNIBCANBKDG++;
		}
		if (BNIBCANBKDG >= IPLMCJBGFIH.Count)
		{
			LANGIGIIELO = FKIPBMBEMLH.WinGame;
			FPPKOLMLEND().Forget();
		}
		else if (flag3)
		{
			DPKLKLGGJFL();
		}
		else
		{
			FAPIOHMMNBH().Forget();
		}
		FOLBHFCONGK();
	}

	[CompilerGenerated]
	private void BBIIJDOLFIL(object BPHHALPPCME)
	{
		JCEAONGKKFE = null;
		GMAMIMAFKMB.SetTrigger("FadeOut");
		JCEAONGKKFE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object PDHMIFOADMN) =>
		{
			GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	private void BPKHPEIEODC()
	{
		LKIGGIKILNI lKIGGIKILNI = IPLMCJBGFIH.get_Item(BNIBCANBKDG);
		DHKIOMFIJGE = false;
		AFBCAAPGAIL = lKIGGIKILNI.HILBHGCCCFF;
	}

	[CompilerGenerated]
	private void LEAADFJJAPB(object BPHHALPPCME)
	{
		KICAKPOMOPN();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<LMAIIFAKIDH>.Instance.CKGFEMMOLIE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(1u, 1u, 0u));
	}

	private void DLJAFHBHKHA()
	{
		if (!GBHGKCPBKDK)
		{
			KNLOEPNJDIK.SetTrigger("UIFadeIn");
			BMJFLPHOBEO.SetTrigger("FadeIn");
			GBHGKCPBKDK = true;
		}
	}

	private void FGKNJBAMDMC()
	{
		MBPKFEEDGBD = 0;
		HOLCNAPLIHE = 0;
		LKIGGIKILNI lKIGGIKILNI = IPLMCJBGFIH.get_Item(BNIBCANBKDG);
		if (!string.IsNullOrEmpty(lKIGGIKILNI.EMGKDHAHJFM))
		{
			List<uint> list = (from s in lKIGGIKILNI.EMGKDHAHJFM.Split(',')
				select uint.Parse(s)).ToList();
			NKCODOMAPKO = new List<CFAANJFBDPH>();
			foreach (uint item3 in list)
			{
				CFAANJFBDPH item = new CFAANJFBDPH(item3);
				NKCODOMAPKO.Add(item);
			}
		}
		else
		{
			NKCODOMAPKO = new List<CFAANJFBDPH>();
		}
		if (!string.IsNullOrEmpty(lKIGGIKILNI.NJEHPNJMFCE))
		{
			List<uint> list2 = lKIGGIKILNI.NJEHPNJMFCE.Split(',')?.Select((string s) => uint.Parse(s)).ToList();
			HPKEJEIKJDE = new List<CFAANJFBDPH>();
			{
				foreach (uint item4 in list2)
				{
					CFAANJFBDPH item2 = new CFAANJFBDPH(item4);
					HPKEJEIKJDE.Add(item2);
				}
				return;
			}
		}
		HPKEJEIKJDE = new List<CFAANJFBDPH>();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JOBAJKIOFGB(bool HAGLNLAFGNA)
	{
		PDBBNODDAHA.ResetTrigger("FadeIn");
		PDBBNODDAHA.ResetTrigger("FadeOut");
		if (HAGLNLAFGNA)
		{
			PDBBNODDAHA.SetTrigger("FadeIn");
		}
		else
		{
			PDBBNODDAHA.SetTrigger("FadeOut");
		}
	}

	private List<uint> HIDFMGDEHBC()
	{
		return new List<uint>(Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BEFJEGNCFIP);
	}

	private void PFIALDGBFPG()
	{
		uint num = Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(LMAIIFAKIDH.LHLFBNEPPLO.NoError);
		if (num != 0 && MGCAMJLFFIN == null)
		{
			MGCAMJLFFIN = NNGNKBKJBEJ(num, LMAIIFAKIDH.LHLFBNEPPLO.NoError);
		}
		num = Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(LMAIIFAKIDH.LHLFBNEPPLO.AddTime);
		if (num != 0 && GPPPKIDPPJC == null)
		{
			GPPPKIDPPJC = NNGNKBKJBEJ(num, LMAIIFAKIDH.LHLFBNEPPLO.AddTime);
		}
		KittyCafeMakeSpine mGCAMJLFFIN = MGCAMJLFFIN;
		if ((object)mGCAMJLFFIN != null)
		{
			mGCAMJLFFIN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		KittyCafeMakeSpine gPPPKIDPPJC = GPPPKIDPPJC;
		if ((object)gPPPKIDPPJC != null)
		{
			gPPPKIDPPJC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private void HPGNKCIGPPJ(object BPHHALPPCME)
	{
		//IL_0005: Invalid comparison between Obj and Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (null == /*Error near IL_0003: ldarga 49 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public KAMLBAFOHGG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		IILEFEIJALF iILEFEIJALF = BLBAOLKJKLI.CEGOMBCLFEM as IILEFEIJALF;
		NLJONKNPIAL = iILEFEIJALF.NCOMDIFMKLO;
		NAJIIMOICOE = iILEFEIJALF.KJCIKGFCDEP;
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			Singleton<LMAIIFAKIDH>.Instance.MMLOGCDOLIB();
		}
	}

	private void PCAKGAFDMAH()
	{
		BNIBCANBKDG = 0;
		IPLMCJBGFIH = new List<LKIGGIKILNI>();
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			foreach (uint item in Singleton<LMAIIFAKIDH>.Instance.LAILPDNPNPN(NAJIIMOICOE))
			{
				LKIGGIKILNI dataById = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(item);
				if (dataById != null)
				{
					IPLMCJBGFIH.Add(dataById);
				}
			}
		}
		else
		{
			Singleton<LMAIIFAKIDH>.Instance.KGODNGEIGND();
			for (int i = 0; i < LKPKEOCIFAI.MEMFGCNAAMO.AAKGPFLNOLE; i++)
			{
				IPLMCJBGFIH.Add(Singleton<LMAIIFAKIDH>.Instance.EEBBBJNJKHB());
			}
		}
		GGNGFCOBONP();
		HCCLIJOBOCJ = 0;
	}

	private void OIDNMMMKHCI()
	{
		if (LFJDKLIKMGI != null)
		{
			OGGIDJBPHOA?.OFCHJEBIIKP();
			AHOINJPNMHJ?.OFCHJEBIIKP();
			LFJDKLIKMGI.JHMKOHKHPFB();
			MMBCDLFKANE();
			HLDLPIFLFLE(LIGNEHLDCCF: false);
			LANGIGIIELO = FKIPBMBEMLH.Pause;
			if (BOKJCDEKANP < 3)
			{
				BOKJCDEKANP = 0;
			}
			OGGIDJBPHOA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LFJDKLIKMGI.BJFKDDOMHPH, (object BPHHALPPCME) =>
			{
				HLDLPIFLFLE(LIGNEHLDCCF: true);
				LANGIGIIELO = FKIPBMBEMLH.Playing;
				KICAKPOMOPN();
			});
		}
	}

	public bool LHDEAKNNHIC(FJNHJMEKMOD EDDPKHKKLEL)
	{
		if (HPKEJEIKJDE.Count <= 0)
		{
			return false;
		}
		if (HOLCNAPLIHE >= HPKEJEIKJDE.Count)
		{
			return false;
		}
		MMNMOENLJMI mMNMOENLJMI = null;
		foreach (CFAANJFBDPH item in HPKEJEIKJDE)
		{
			if (!item.HJHNNCMCBGH && EDDPKHKKLEL.PKBPNAFKLBE == (KFLIAGEDAPH.DKDIPDDKKCJ)item.HNOBDDMAMNP.BBBPCMOAOJK)
			{
				mMNMOENLJMI = item.HNOBDDMAMNP;
				item.HJHNNCMCBGH = true;
				break;
			}
		}
		if (mMNMOENLJMI == null || EDDPKHKKLEL.PKBPNAFKLBE != (KFLIAGEDAPH.DKDIPDDKKCJ)mMNMOENLJMI.BBBPCMOAOJK)
		{
			GMOEFFMDMFJ.get_Item(BNIBCANBKDG).DLKLJGCPGML(MGAENHIMKNK: true);
			return false;
		}
		bool flag = false;
		int num = Singleton<LMAIIFAKIDH>.Instance.GEHLIHEGFDH(mMNMOENLJMI.BBFMOAKKHLN);
		HCLFKAEDCKI(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ, mMNMOENLJMI.LNDDNIDDPND, num, BBBLCEDDCJM: true);
		KFINMOHBBMG(num);
		HCCLIJOBOCJ += num;
		for (int i = 0; i < HPKEJEIKJDE.Count; i++)
		{
			if (!HPKEJEIKJDE.get_Item(i).HJHNNCMCBGH)
			{
				HOLCNAPLIHE = i;
				break;
			}
			if (i == HPKEJEIKJDE.Count - 1 && HPKEJEIKJDE.get_Item(i).HJHNNCMCBGH)
			{
				HOLCNAPLIHE = HPKEJEIKJDE.Count;
				break;
			}
		}
		if (MBPKFEEDGBD >= NKCODOMAPKO.Count && HOLCNAPLIHE >= HPKEJEIKJDE.Count)
		{
			flag = true;
			LBNAPMDLJFL(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ, PHJBMJKAIEC: true);
			MFOAOOOLODP(IPLMCJBGFIH.get_Item(BNIBCANBKDG).IHCHOJFOAAJ);
			for (int j = 0; j < GMOEFFMDMFJ.Count; j++)
			{
				KittyCafeMakeSpine kittyCafeMakeSpine = GMOEFFMDMFJ.get_Item(j);
				if (j == BNIBCANBKDG)
				{
					kittyCafeMakeSpine.AKLKDJOMNEE(AGLHHLLCJJN: true, PHJBMJKAIEC: true);
				}
				else
				{
					kittyCafeMakeSpine.GGOMNMCKOBJ();
				}
			}
			BNIBCANBKDG++;
		}
		if (BNIBCANBKDG >= IPLMCJBGFIH.Count)
		{
			LANGIGIIELO = FKIPBMBEMLH.WinGame;
			HJHNNCMCBGH();
		}
		else if (flag)
		{
			LFJDKLIKMGI.JHMKOHKHPFB();
			MMBCDLFKANE();
			DPKLKLGGJFL();
		}
		else
		{
			ADAADPAPDCA(LODEBMEKPDB: true);
		}
		FOLBHFCONGK();
		return true;
	}

	public void IMOODKPDLCK(GameObject EKAFHDCNNBB)
	{
		Animator component = EKAFHDCNNBB.GetComponent<Animator>();
		if (null != component)
		{
			component.SetTrigger("Shake");
		}
	}

	private KittyCafeMakeSpine NNGNKBKJBEJ(uint OBLCBPDOBOI, LMAIIFAKIDH.LHLFBNEPPLO BDGFOHHAONG)
	{
		HPOJHHLHOLN.KJKHOEOBEPE(JLDANEKNAAH: false);
		Vector2 anchoredPosition = HPOJHHLHOLN.GetComponent<RectTransform>().anchoredPosition;
		KittyCafeMakeSpine kittyCafeMakeSpine = KittyCafeMakeSpine.JGFHBEODFEE(HPOJHHLHOLN.transform, OBLCBPDOBOI, DLIDHBPPNMK);
		Vector2 dPADODCKOMF = new Vector2(anchoredPosition.x, anchoredPosition.y);
		if (BDGFOHHAONG == LMAIIFAKIDH.LHLFBNEPPLO.NoError)
		{
			dPADODCKOMF.x += 325f;
			dPADODCKOMF.y += 115f;
		}
		else
		{
			dPADODCKOMF.x += 285f;
			dPADODCKOMF.y += 76f;
		}
		kittyCafeMakeSpine.FBDPGDOINDK(dPADODCKOMF);
		return kittyCafeMakeSpine;
	}

	[AsyncStateMachine(typeof(NOAMMKNBBKO))]
	private UniTaskVoid DMEPBEJOLED()
	{
		NOAMMKNBBKO stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void BHNNAJNKMLD(KittyCafeMakeSpine ENLMGGLOEFO)
	{
		if (!(PJJBPLECFAD == null))
		{
			Transform transform = HLDAOAONHHA.transform;
			BJBLJPMPKPL bJBLJPMPKPL = new BJBLJPMPKPL(UnityEngine.Object.Instantiate(BPHFDKHMCAP, transform));
			PJJBPLECFAD.NECAHOJONCO(bJBLJPMPKPL);
			bJBLJPMPKPL.NNJFGDCJCGC(FMDHHEJLPML: false);
			PJJBPLECFAD = null;
		}
	}

	private void MPCNKJNKGOL()
	{
		KDPLDOLNIOD = int.MaxValue;
		KCBCBNHFOIG = int.MaxValue;
		MBPKFEEDGBD = 0;
		HOLCNAPLIHE = 0;
		NDHGCJJJBJM = LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE;
		Singleton<LMAIIFAKIDH>.Instance.GNMPPBCIGGN();
		HCCLIJOBOCJ = 0;
		BOACIPLPDDL = 0;
		DHKIOMFIJGE = false;
		MFKKEAGIFLC = false;
		if (LFEBNNJNGMB != null && LFEBNNJNGMB.Count > 0)
		{
			foreach (KHLJANAHEGJ item in LFEBNNJNGMB)
			{
				item.MHEEICBDOEE();
			}
			LFEBNNJNGMB.Clear();
		}
		FBMBOEOLGPB.PNIJEOPHBEE();
		OJDAGHLHNCM = null;
		MNPMGGPNHBN = 0u;
		DKELGDNMOLJ = 0f;
	}

	[AsyncStateMachine(typeof(AFKKENDLBBM))]
	private UniTaskVoid FPPKOLMLEND()
	{
		AFKKENDLBBM stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void GGNGFCOBONP()
	{
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			PFGKIMOHBHB.Clear();
			DMPPHGNDFOF = 0.0;
			{
				foreach (uint item in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(NAJIIMOICOE).AEBGIGLHENM)
				{
					if (Singleton<LMAIIFAKIDH>.Instance.IDCOADIGHNC(item))
					{
						POEBPIFNBMA.Add(item);
					}
				}
				return;
			}
		}
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			IBCBEBGPFGC.Clear();
			PFGKIMOHBHB.Clear();
			DMPPHGNDFOF = 0.0;
		}
	}

	public void HCLFKAEDCKI(uint LJBINOGLNBO, uint MAHPLAAOBNC, int OFHCJKGJBPB, bool BBBLCEDDCJM)
	{
		Singleton<LMAIIFAKIDH>.Instance.FNJIBOFJBDB(LMAIIFAKIDH.HIOPOCDMPGL.RevenueMeets, NAJIIMOICOE, OFHCJKGJBPB);
		Singleton<LMAIIFAKIDH>.Instance.FNJIBOFJBDB(LMAIIFAKIDH.HIOPOCDMPGL.MakingCoffee, NAJIIMOICOE, MAHPLAAOBNC, 1);
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival || NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			if (!PFGKIMOHBHB.ContainsKey(LJBINOGLNBO))
			{
				PFGKIMOHBHB.Add(LJBINOGLNBO, new PHHCLFGIMAM());
			}
			if (BBBLCEDDCJM)
			{
				PFGKIMOHBHB.get_Item(LJBINOGLNBO).JCPNOKPBFLD.Add(MAHPLAAOBNC);
			}
			else
			{
				PFGKIMOHBHB.get_Item(LJBINOGLNBO).PFPFOFBNHBD.Add(MAHPLAAOBNC);
			}
		}
	}

	private void MNJAAJJIJBK()
	{
		for (int i = 0; i < NKCODOMAPKO.Count; i++)
		{
			DBMBGKEPIPG.get_Item(i).BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			MMNMOENLJMI mMNMOENLJMI = NKCODOMAPKO.get_Item(i).HNOBDDMAMNP;
			DBMBGKEPIPG.get_Item(i).HOLIGFLIEDK.sprite = APCFNMEIDEM.EMGCMEFOLIM(mMNMOENLJMI.LPJJJAIBMCO);
			DBMBGKEPIPG.get_Item(i).AEFOKJIAPPC.KJKHOEOBEPE(NKCODOMAPKO.get_Item(i).HJHNNCMCBGH);
			DBMBGKEPIPG.get_Item(i).LEBCABKNGAB.KJKHOEOBEPE(MBPKFEEDGBD == i);
		}
		int num = 0;
		for (int j = NKCODOMAPKO.Count; j < 3; j++)
		{
			int num2 = j - NKCODOMAPKO.Count;
			if (HPKEJEIKJDE.Count <= num2)
			{
				DBMBGKEPIPG.get_Item(j).BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				continue;
			}
			DBMBGKEPIPG.get_Item(j).BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			int index = num;
			MMNMOENLJMI mMNMOENLJMI2 = HPKEJEIKJDE.get_Item(index).HNOBDDMAMNP;
			DBMBGKEPIPG.get_Item(j).HOLIGFLIEDK.sprite = APCFNMEIDEM.EMGCMEFOLIM(mMNMOENLJMI2.LPJJJAIBMCO);
			DBMBGKEPIPG.get_Item(j).AEFOKJIAPPC.KJKHOEOBEPE(HPKEJEIKJDE.get_Item(index).HJHNNCMCBGH);
			DBMBGKEPIPG.get_Item(j).LEBCABKNGAB.KJKHOEOBEPE(HOLCNAPLIHE == num2);
			num++;
		}
	}

	[CompilerGenerated]
	private void NGCCHBPEEJK(GameObject PJIBLJBPEAO)
	{
		OIDNMMMKHCI();
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void KNFLAEJEEKE(KFLIAGEDAPH.DKDIPDDKKCJ KGKPNEBOKHH)
	{
		if (KGKPNEBOKHH == KFLIAGEDAPH.DKDIPDDKKCJ.Hot || KGKPNEBOKHH == KFLIAGEDAPH.DKDIPDDKKCJ.Ice)
		{
			CFADMFOHHDN(KGKPNEBOKHH);
		}
		else
		{
			if (PKNFPEFAONK < DOIJNMHNMBP.Count && !LHCKNHINFIG)
			{
				bool flag = DOIJNMHNMBP.get_Item(PKNFPEFAONK).MNKHDIHLMBK(KGKPNEBOKHH);
				FECLOLGCBNI &= flag;
				if (!flag)
				{
					BOKJCDEKANP++;
				}
			}
			else
			{
				FECLOLGCBNI = false;
			}
			PKNFPEFAONK++;
			ECFFMGBPNOA.Add(KGKPNEBOKHH);
			LFJDKLIKMGI.JFKGNNBHFLA(CEDIIINDDMP: false);
			AHOINJPNMHJ?.OFCHJEBIIKP();
			if (FECLOLGCBNI && HPEOCKHOLKJ && PKNFPEFAONK == DOIJNMHNMBP.Count)
			{
				AHOINJPNMHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object BPHHALPPCME) =>
				{
					//IL_0005: Invalid comparison between Obj and Unknown
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (null == /*Error near IL_0003: ldarga 49 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error: End of method reached without returning.*/;
				});
			}
			if (PKNFPEFAONK >= DOIJNMHNMBP.Count)
			{
				LHCKNHINFIG = true;
				if (FECLOLGCBNI)
				{
					OHKJDLLPNAP = true;
				}
				PKNFPEFAONK = DOIJNMHNMBP.Count - 1;
			}
			foreach (ODBCMLCEBHK item in DOIJNMHNMBP)
			{
				item.EABCIINFCBH(PKNFPEFAONK == item.JGHOMMNALCB);
			}
		}
		IMFEJJCDNJI.KJKHOEOBEPE(!FECLOLGCBNI);
	}

	private void OGPKMKKCIAL(GameObject PJIBLJBPEAO)
	{
		LANGIGIIELO = FKIPBMBEMLH.Pause;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeBuffDialog, BOACIPLPDDL);
	}

	private float JFHIBJPBMHB(float AFBCAAPGAIL)
	{
		if (DHKIOMFIJGE)
		{
			return AFBCAAPGAIL;
		}
		if (Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(LMAIIFAKIDH.LHLFBNEPPLO.AddTime) == 0)
		{
			return AFBCAAPGAIL;
		}
		LKIGGIKILNI lKIGGIKILNI = IPLMCJBGFIH.get_Item(BNIBCANBKDG);
		float num = (float)lKIGGIKILNI.HILBHGCCCFF * ELOINOEFNDD.get_Item(2);
		if (AFBCAAPGAIL <= num)
		{
			DHKIOMFIJGE = true;
			AFBCAAPGAIL += (float)lKIGGIKILNI.HILBHGCCCFF * OBGGONIMFKA();
			BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO.AddTime);
			GPPPKIDPPJC?.GLMALDFAFJB();
		}
		return AFBCAAPGAIL;
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			MLMKNPCIAIB(IHNIGKKFKBL.OnGetNewitem, POMFCIKMDEG);
		}
	}

	public void CFADMFOHHDN(KFLIAGEDAPH.DKDIPDDKKCJ KGKPNEBOKHH)
	{
		switch (KGKPNEBOKHH)
		{
		case KFLIAGEDAPH.DKDIPDDKKCJ.Hot:
			GICBDMJOPJL++;
			GICBDMJOPJL = Mathf.Min(GICBDMJOPJL, 2);
			break;
		case KFLIAGEDAPH.DKDIPDDKKCJ.Ice:
			GICBDMJOPJL--;
			GICBDMJOPJL = Mathf.Max(GICBDMJOPJL, 0);
			break;
		}
		uint num = BGBIBFMIBCP.EMLHMLDBFPE;
		if (GICBDMJOPJL == 0 && num == 1)
		{
			HPEOCKHOLKJ = true;
		}
		else if (GICBDMJOPJL == 1 && num == 0)
		{
			HPEOCKHOLKJ = true;
		}
		else if (GICBDMJOPJL == 2 && num == 2)
		{
			HPEOCKHOLKJ = true;
		}
		else
		{
			HPEOCKHOLKJ = false;
		}
		AHOINJPNMHJ?.OFCHJEBIIKP();
		if (OHKJDLLPNAP && HPEOCKHOLKJ)
		{
			AHOINJPNMHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object BPHHALPPCME) =>
			{
				//IL_0005: Invalid comparison between Obj and Unknown
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (null == /*Error near IL_0003: ldarga 49 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			LFJDKLIKMGI.JFKGNNBHFLA(CEDIIINDDMP: false);
		}
		CLBDKFOCJCK(!HPEOCKHOLKJ);
	}

	private bool AFMELECDKKB()
	{
		uint num = Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(LMAIIFAKIDH.LHLFBNEPPLO.NoError);
		if (num == 0)
		{
			return false;
		}
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(num);
		if (dataById != null && BOACIPLPDDL < dataById.MJBGOAHCLND)
		{
			BOACIPLPDDL++;
			BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO.NoError);
			MGCAMJLFFIN.IPKPIFCJLKM();
			return true;
		}
		return false;
	}

	public void MFOAOOOLODP(uint LJBINOGLNBO)
	{
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			LKIGGIKILNI dataById = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(LJBINOGLNBO);
			NDHGCJJJBJM += (float)dataById.KJIHNMJKODH;
			MNPMGGPNHBN++;
			DKELGDNMOLJ += (float)dataById.KJIHNMJKODH;
			AGGEHNOPHML((float)dataById.KJIHNMJKODH);
		}
	}

	public void JMACIPOIOEG()
	{
		ONHEOOIDFPE oNHEOOIDFPE = new ONHEOOIDFPE
		{
			AGKKGEAMLAB = MNPMGGPNHBN,
			KJIHNMJKODH = DKELGDNMOLJ
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.KittyCafeExtraLog, null, oNHEOOIDFPE);
	}

	private void ALBKAOGPPCF()
	{
		Transform transform = HLDAOAONHHA.transform;
		for (int i = 0; i < GMOEFFMDMFJ.Count; i++)
		{
			Transform transform2 = null;
			transform2 = ((i >= transform.childCount) ? UnityEngine.Object.Instantiate(BPHFDKHMCAP, transform) : transform.GetChild(i));
			BJBLJPMPKPL bJBLJPMPKPL = new BJBLJPMPKPL(transform2);
			GMOEFFMDMFJ.get_Item(i).NECAHOJONCO(bJBLJPMPKPL);
			bJBLJPMPKPL.NNJFGDCJCGC(FMDHHEJLPML: false);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NNCFKPKCINA()
	{
		if (NLJONKNPIAL == IPDCGKBEPFK.Limited)
		{
			PFIALDGBFPG();
			PHMAEELMAAO();
			return;
		}
		LKIGGIKILNI lKIGGIKILNI = null;
		foreach (LKIGGIKILNI item in IPLMCJBGFIH)
		{
			if (item.OFHENGCDFGM == 2)
			{
				lKIGGIKILNI = item;
				break;
			}
		}
		if (lKIGGIKILNI != null && Singleton<LMAIIFAKIDH>.Instance.EFKHHDEDAMH(lKIGGIKILNI))
		{
			APBHBAGHJCD bAAHEMLFNKA = Singleton<LMAIIFAKIDH>.Instance.OLHGFAGBACC.get_Item(lKIGGIKILNI.OBLCBPDOBOI);
			KFAOKJLJDKE(bAAHEMLFNKA, lKIGGIKILNI);
		}
		else
		{
			PFIALDGBFPG();
			PHMAEELMAAO();
		}
	}

	private void GFFPOOAGOOM(uint JIHMFFKGFAF, MGEBOGFNPFB PJEFJIFMIHF)
	{
		if (PJEFJIFMIHF != null)
		{
			GMNLBEEEKMA(PJEFJIFMIHF.IOEKNJMJJPD.NAAHNBEKLLO);
		}
	}

	private void MADAOLEBLHJ()
	{
		GPFGNKEDPOL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GPFGNKEDPOL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void MMBCDLFKANE()
	{
		BADCLOBLNNM.ResetTrigger("FadeIn");
		BADCLOBLNNM.SetTrigger("FadeOut");
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Des");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Delete");
		KFNBKEJJNNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Icecream");
		LJLIFHJINPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cotton");
		MBJLJHDIGEO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cream");
		CPIPAOPLPME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Caramel");
		NDPFMCHHCNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Strberry");
		MFFNNPBLOBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Orange");
		GMNAMFHKFNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Matcha");
		LPCPOPNJHFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Bluberry");
		HAJODCCCIOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ice");
		EGCDGONFIJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Water");
		FMKKEIHDIKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Milk");
		MCCKNPGMNHI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Coffee");
		BHCHHDEDOPK = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_CafeCollect");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HPOJHHLHOLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SpineRoot");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		DIOHNNKPADA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCup");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_RedPoint");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		HLDAOAONHHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DotList");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		PDBBNODDAHA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DrinksWant");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PACFLAJOAII = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_CafeNum");
		GPFGNKEDPOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PropCollection");
		IMFEJJCDNJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DeleteTips");
		KEJHOBAACLJ = EBPOFLJGDIC.GMBACJEEACH<Component>("mAnimator_TipRoot");
		BGILGPNGKJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Prop1");
		KKLCLCGJIKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Prop2");
		GNFHFEIFCIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Prop3");
		IIDHHFILHAE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ThinkingRoot");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		BMNNMPFDNMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon1");
		MHNJAKMHHGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish");
		HJKOKKOBNHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNow");
		PDGPLJFPPDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon2");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Icon");
		LDHDDKEBJJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish_1");
		MEOGPBFMAIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNow_1");
		HLDKKPIEIGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon3");
		DPFPGPIKACP = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Icon_1");
		OBNCMONLMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish_2");
		OGJGPBAHKLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNow_2");
		GNCKOGJNJDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCenter");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		NADPBMKKKLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnSpeed");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		JNPILGNPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_3");
		CBGMBKKFIHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_4");
		AMKFPJFJEFP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_1");
		JNGOJMFDGCM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTip");
		CHKAIIPBMED = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Chat");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Next");
		NHPFLPCEEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_1");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		CDPLACJGHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrNum");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		EIJEINGACII = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_2");
		JMHELEJKLEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Tea");
		GJGDBLOGALK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Coconut");
		OOHDMHEHCJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Coconut_1");
		PBDPOLDKPPI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeType1");
		PAMPOBDMJHM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeType");
		LIMNGCBHACB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CakeType_1");
		JMACGAJJJME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cheese ");
		FHDEKFCNEFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Nut");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		KMMOEDHCOII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type_1");
		NGKPHDGMDOE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type_2");
		NEGFPNIABKK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type_3");
		PBCKLHGDMFO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone");
		NFBJKFNNLBE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_1");
		PGCHOBFOFMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_2");
		HDLHAMGKELJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_3");
		NIJOMAAAMJD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_4");
		BAKJBGLEABK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_5");
		JGJKIMNLMFJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_6");
		PFHDPIGIENK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_7");
		MPOPCBFFJEF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_8");
		JKMLCCIBDCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_9");
		DIJADKFGKFB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_10");
		BKPNKLFFFEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_11");
		FHHJDMDMAEF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_12");
		OLLCMFBFKJF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_13");
		LPHKIFGKOOP = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_ImgNone_14");
		KLMJFCMCPCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_15");
		PMNLLJODNCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_16");
		PBCKCLEPGLK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_17");
		KJNAONNIKBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_18");
		IEJCJJAJEID = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNone_19");
		DDKCKKGKDJI = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ImgBar");
		IFDBPEJFMPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BMJFLPHOBEO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpStep");
		FBMBOEOLGPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpResourceTip");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		AFFIIGEKHKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCatIcon");
		LGKCGGMGLAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon_1");
		JGAFKHMMGJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIconFinish");
		DAHHHNLFCEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineDialogueData");
		BADCLOBLNNM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpTemperatureBar");
		GHAHPDCFJOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_1");
		GMAMIMAFKMB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AddTip");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		CNIFEGIPMAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTemperature");
	}

	[CompilerGenerated]
	private void CILIPIOMHPI(object BPHHALPPCME)
	{
		if (NLJONKNPIAL == IPDCGKBEPFK.Festival)
		{
			DGOLNCNJMEM CS_0024_003C_003E8__locals13 = new DGOLNCNJMEM();
			CS_0024_003C_003E8__locals13._003C_003E4__this = this;
			CS_0024_003C_003E8__locals13.newTargets = new List<uint>();
			foreach (uint item in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(NAJIIMOICOE).AEBGIGLHENM)
			{
				if (Singleton<LMAIIFAKIDH>.Instance.AHAHNAIPLFC(item) && !POEBPIFNBMA.Contains(item))
				{
					CS_0024_003C_003E8__locals13.newTargets.Add(item);
				}
			}
			Singleton<LMAIIFAKIDH>.Instance.LMIFIJCNMNP();
			Singleton<LMAIIFAKIDH>.Instance.JKHJFJOFKMB(NAJIIMOICOE, CS_0024_003C_003E8__locals13.newTargets, PFGKIMOHBHB, (int errorCodeNo) =>
			{
				if (errorCodeNo == -1000001)
				{
					COGGCDOPKCC.GFABKGKPFLM gFABKGKPFLM = new COGGCDOPKCC.GFABKGKPFLM
					{
						NAJIIMOICOE = CS_0024_003C_003E8__locals13._003C_003E4__this.NAJIIMOICOE
					};
					foreach (uint item2 in CS_0024_003C_003E8__locals13.newTargets)
					{
						gFABKGKPFLM.OFMLKNCMDKN.Add(LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(item2));
					}
					gFABKGKPFLM.GABHIJJKEOE = () =>
					{
						Singleton<LMAIIFAKIDH>.Instance.FNKPDNIBNOD();
					};
					CS_0024_003C_003E8__locals13._003C_003E4__this.JKFDPBFPCEB();
					gFABKGKPFLM.FKLGJMMHDNG = CS_0024_003C_003E8__locals13._003C_003E4__this.MFKKEAGIFLC;
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeSelloutDialog, gFABKGKPFLM);
				}
			});
		}
		else
		{
			AINGCEPDJAI CS_0024_003C_003E8__locals18 = new AINGCEPDJAI();
			CS_0024_003C_003E8__locals18._003C_003E4__this = this;
			CS_0024_003C_003E8__locals18.earnings = Singleton<LMAIIFAKIDH>.Instance.DBDCHOAKJPH(HCCLIJOBOCJ);
			CS_0024_003C_003E8__locals18.oldNum = (int)Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG;
			JMACIPOIOEG();
			Singleton<LMAIIFAKIDH>.Instance.LOJCDBCPOJB((uint)CS_0024_003C_003E8__locals18.earnings, IBCBEBGPFGC, JAKHAOOKDBC(), (int errorCodeNo) =>
			{
				if (errorCodeNo == -1000001)
				{
					NAEBHMKPHOO.MLFCAMEAJCH lCHDHKPOFMB = new NAEBHMKPHOO.MLFCAMEAJCH(PDHEEPMJBLB: CS_0024_003C_003E8__locals18._003C_003E4__this.FDDCMJEAKPG().Item1, BDJMFPDEPJH: LKPKEOCIFAI.MEMFGCNAAMO.EDALPOLGGAE, JFBKJGDLHGH: CS_0024_003C_003E8__locals18._003C_003E4__this.IBCBEBGPFGC.Count, EDJKLFHIFMB: CS_0024_003C_003E8__locals18.earnings, ICLAKKOKEKM: CS_0024_003C_003E8__locals18.oldNum);
					CS_0024_003C_003E8__locals18._003C_003E4__this.JKFDPBFPCEB();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeDailySelloutDialog, lCHDHKPOFMB);
				}
			});
		}
		LFJDKLIKMGI.GGMBBFPLMHH();
		BADCLOBLNNM.SetInteger("Temperature", 2);
		GICBDMJOPJL = 1;
		LFJDKLIKMGI.JHMKOHKHPFB();
		BADCLOBLNNM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void AALOHKMLNNK(object BPHHALPPCME)
	{
		//IL_0005: Invalid comparison between Obj and Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (null == /*Error near IL_0003: ldarga 49 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private (int, int) FDDCMJEAKPG()
	{
		if (KDPLDOLNIOD == int.MaxValue)
		{
			KDPLDOLNIOD = 0;
			foreach (LKIGGIKILNI item in IPLMCJBGFIH)
			{
				KDPLDOLNIOD += item.EMGKDHAHJFM.Split(',').Length;
				if (!string.IsNullOrEmpty(item.NJEHPNJMFCE))
				{
					KDPLDOLNIOD += item.NJEHPNJMFCE.Split(',').Length;
				}
			}
		}
		int num = 0;
		foreach (KeyValuePair<uint, PHHCLFGIMAM> item2 in PFGKIMOHBHB)
		{
			num += item2.Value.PFPFOFBNHBD.Count + item2.Value.JCPNOKPBFLD.Count;
		}
		return (num, KDPLDOLNIOD);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		uint mKLGCENPBKL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - Singleton<LMAIIFAKIDH>.Instance.CKGFEMMOLIE;
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralLoginLog, null, new AGIMAGDJPMG(1u, 2u, mKLGCENPBKL));
		if (GMOEFFMDMFJ != null && GMOEFFMDMFJ.Count > 0)
		{
			foreach (KittyCafeMakeSpine item in GMOEFFMDMFJ)
			{
				item.GCOIBHGFMOC();
			}
		}
		MGCAMJLFFIN?.GCOIBHGFMOC();
		MGCAMJLFFIN = null;
		GPPPKIDPPJC?.GCOIBHGFMOC();
		GPPPKIDPPJC = null;
		if (LFEBNNJNGMB != null && LFEBNNJNGMB.Count > 0)
		{
			foreach (KHLJANAHEGJ item2 in LFEBNNJNGMB)
			{
				item2.MHEEICBDOEE();
			}
			LFEBNNJNGMB.Clear();
		}
		DDAACNGPGEO?.GCOIBHGFMOC();
		HAENBBJNFBG?.OFCHJEBIIKP();
		OGGIDJBPHOA?.OFCHJEBIIKP();
		AHOINJPNMHJ?.OFCHJEBIIKP();
		ALNMKDBGEBP?.OFCHJEBIIKP();
		JCEAONGKKFE?.OFCHJEBIIKP();
		BOKJCDEKANP = 0;
		if (CDJGOMODJAB.gameObject.activeSelf)
		{
			CDJGOMODJAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		JNGOJMFDGCM.PNIJEOPHBEE();
		LFJDKLIKMGI?.MHEEICBDOEE();
		MODICEEOPPK();
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
		}
	}

	private void KICAKPOMOPN()
	{
		LANGIGIIELO = FKIPBMBEMLH.Playing;
		JOBAJKIOFGB(HAGLNLAFGNA: true);
		if (LFJDKLIKMGI == null)
		{
			BNDGOEKHNNC();
		}
		else
		{
			LFJDKLIKMGI.EKPALGJNNIE();
			LPKGJAHAIMA();
			BADCLOBLNNM.SetInteger("Temperature", 2);
		}
		GMOEFFMDMFJ.get_Item(BNIBCANBKDG).MDFFJFIEBAO();
		ADAADPAPDCA();
		HJLBODMJBCE = BOKJCDEKANP >= 3;
		OHKJDLLPNAP = false;
		LHCKNHINFIG = false;
		GICBDMJOPJL = 1;
	}

	private void IHFGDHGIMHD()
	{
	}

	private void KFAOKJLJDKE(APBHBAGHJCD BAAHEMLFNKA, LKIGGIKILNI ONGLHHLABHN)
	{
		KittyCafeMakeSpine mGCAMJLFFIN = MGCAMJLFFIN;
		if ((object)mGCAMJLFFIN != null)
		{
			mGCAMJLFFIN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KittyCafeMakeSpine gPPPKIDPPJC = GPPPKIDPPJC;
		if ((object)gPPPKIDPPJC != null)
		{
			gPPPKIDPPJC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		BCIOPDFPGPO(BAAHEMLFNKA, ONGLHHLABHN);
		BNNKECLECDE dataById = LKPKEOCIFAI.LBAPELPFKHD.GetDataById(BAAHEMLFNKA.JFNDJMMLDHM);
		if (dataById != null && dataById.BJHIGAPDGBP.Length != 0)
		{
			HBOFFMCBFLO(KeyCode.Escape);
			CPABNECANMF(KeyCode.Space, ENIHGNMFCMH);
			CHKAIIPBMED.KJKHOEOBEPE(JLDANEKNAAH: true);
			CHKAIIPBMED.ResetTrigger(JFDGPGHLCKL);
			CHKAIIPBMED.SetTrigger(EKPALGJNNIE);
			NGDMPDEHBIL = BAAHEMLFNKA;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(NGDMPDEHBIL.JFNDJMMLDHM, 1u, 1u);
			KGLMENCMMJK(dataById.BJHIGAPDGBP[0]);
			JKFDPBFPCEB();
		}
	}

	public void BMJGPJACDCM(LMAIIFAKIDH.LHLFBNEPPLO BDGFOHHAONG)
	{
		NFBPODDKNJL CS_0024_003C_003E8__locals7 = new NFBPODDKNJL();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		uint num = Singleton<LMAIIFAKIDH>.Instance.GNMGHPKCDCF.get_Item(BDGFOHHAONG);
		if (num == 0)
		{
			return;
		}
		CDJGOMODJAB.KJKHOEOBEPE(JLDANEKNAAH: true);
		CS_0024_003C_003E8__locals7.item = new ENNGOFMOFJA(JNGOJMFDGCM.JBJILGPFMHJ());
		CS_0024_003C_003E8__locals7.item.AJEODGCDBDF(num, () =>
		{
			if (CS_0024_003C_003E8__locals7.item != null)
			{
				CS_0024_003C_003E8__locals7.item.MHEEICBDOEE();
				CS_0024_003C_003E8__locals7._003C_003E4__this.JNGOJMFDGCM.HPHCNHJIOMP(CS_0024_003C_003E8__locals7.item.IIOABMACGMK);
			}
		}).Forget();
	}

	private void CDPLPHNGLJK()
	{
		DBMBGKEPIPG.Add(new BEJCDLICIOM(BMNNMPFDNMJ, GCLAMIDCKEG, MHNJAKMHHGE, HJKOKKOBNHA));
		DBMBGKEPIPG.Add(new BEJCDLICIOM(PDGPLJFPPDM, DLABECIBKKA, LDHDDKEBJJM, MEOGPBFMAIJ));
		DBMBGKEPIPG.Add(new BEJCDLICIOM(HLDKKPIEIGE, DPFPGPIKACP, OBNCMONLMLB, OGJGPBAHKLC));
	}

	private void HLDLPIFLFLE(bool LIGNEHLDCCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = 24;
		if ((int)/*Error near IL_0006: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		NOEBDJAMHHK();
		BKLNOBHICGJ();
		CDPLPHNGLJK();
		MPCNKJNKGOL();
		ADKDKLCIJIA = false;
		PDBBNODDAHA.KJKHOEOBEPE(JLDANEKNAAH: false);
		BADCLOBLNNM.KJKHOEOBEPE(JLDANEKNAAH: false);
		ELOINOEFNDD = new List<float>();
		string[] array = LKPKEOCIFAI.MEMFGCNAAMO.HGCCHMLNCMO.Split(',');
		ELOINOEFNDD.Add(array[0].PEJFEFKAJNC() / 100f);
		ELOINOEFNDD.Add(array[1].PEJFEFKAJNC() / 100f);
		ELOINOEFNDD.Add(array[2].PEJFEFKAJNC() / 100f);
	}

	private void CLBDKFOCJCK(bool BDNEIAJJCCF)
	{
		BMJFLPHOBEO.SetBool("Error", BDNEIAJJCCF);
	}

	private void AGGEHNOPHML(float LIECIHFGIAJ)
	{
		UnityEngine.Debug.LogError($"AddTimeTip!! extraTime = {LIECIHFGIAJ}");
		JCEAONGKKFE?.OFCHJEBIIKP();
		GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		CODCJAHHAHH.text = $"+{(int)LIECIHFGIAJ}s";
		GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: true);
		JCEAONGKKFE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			JCEAONGKKFE = null;
			GMAMIMAFKMB.SetTrigger("FadeOut");
			JCEAONGKKFE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object PDHMIFOADMN) =>
			{
				GMAMIMAFKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		});
	}

	public double JAKHAOOKDBC()
	{
		if (NEGPNMNLJCG == 0)
		{
			return 0.0;
		}
		return DMPPHGNDFOF / (double)NEGPNMNLJCG;
	}

	private void POMFCIKMDEG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int jIHMFFKGFAF = (int)DKMPBDOFJNA.PGLIFEADPLM;
		MGEBOGFNPFB pJEFJIFMIHF = (MGEBOGFNPFB)DKMPBDOFJNA.NGKDJOAJPGD;
		GFFPOOAGOOM((uint)jIHMFFKGFAF, pJEFJIFMIHF);
	}
}
