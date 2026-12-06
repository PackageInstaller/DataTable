using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Data;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class Nameplate : MonoBehaviour
{
	private class JJHEPOHCIEA
	{
		public AnimatorControllerParameterType PAPJDGEPNMB;

		public string LOFOELMBDBM;

		public int NHPMKJJBOKC;

		public float LHBGIBIHCMN;

		public bool DGMBKJMDDKC;

		public JJHEPOHCIEA()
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

	private class CIHEFCOBNDE : CBMEDNOMADJ
	{
		private readonly HCMEGELGGDA JMNOHPANNLL;

		private bool? FKLHLBJCFDH;

		public string DGELPIOAEFO()
		{
			return JMNOHPANNLL.FBMJKFNDLHH;
		}

		public bool AOJLKMGGJCD()
		{
			if (FKLHLBJCFDH.HasValue)
			{
				return FKLHLBJCFDH.Value;
			}
			if (JMNOHPANNLL == null)
			{
				FKLHLBJCFDH = false;
				return false;
			}
			FKLHLBJCFDH = JMNOHPANNLL.ADOPBBLOAFE != null;
			return FKLHLBJCFDH.Value;
		}

		public CIHEFCOBNDE(HCMEGELGGDA IOJPEFJHEJM)
		{
			JMNOHPANNLL = IOJPEFJHEJM;
		}

		public int MKDCCIFBIGJ()
		{
			return JMNOHPANNLL.ADOPBBLOAFE.Length;
		}

		public int AHIHKMIMBLO()
		{
			return JMNOHPANNLL.ENDLCOGKOPI();
		}

		public int FJLFBIFFIEK()
		{
			/*Error: Invalid branch target*/;
		}
	}

	private class FDFCJAJNADF : CBMEDNOMADJ
	{
		private readonly HLKACLLOALA NEEBPPIPBBP;

		private bool? FKLHLBJCFDH;

		public int AHIHKMIMBLO()
		{
			return NEEBPPIPBBP.KCDNHHPGFJC(DevelopProperty.Potential);
		}

		public bool AOJLKMGGJCD()
		{
			if (FKLHLBJCFDH.HasValue)
			{
				return FKLHLBJCFDH.Value;
			}
			List<uint> list = LKPKEOCIFAI.CJBBBNEDPJE.CGBKKPPOBCA.ToList();
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(list.get_Item(1));
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG < 1 && (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB == null || Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ != list.get_Item(0)))
			{
				return false;
			}
			return true;
		}

		public int MKDCCIFBIGJ()
		{
			return NEEBPPIPBBP.KCDNHHPGFJC(DevelopProperty.MaxPotential);
		}

		public FDFCJAJNADF(HLKACLLOALA DMLAAAJAFLL)
		{
			NEEBPPIPBBP = DMLAAAJAFLL;
		}

		public string DGELPIOAEFO()
		{
			/*Error: Read out of bounds.*/;
		}

		public int FJLFBIFFIEK()
		{
			return 1;
		}
	}

	public enum JACEABKLOJJ
	{
		None = 0,
		Nobunker = 1,
		Fly = 4
	}

	private enum PPGCNGPECMC
	{
		Normal,
		HurtPre,
		Hurt,
		HurtEnd
	}

	[CompilerGenerated]
	private sealed class BEJGFBAPNED
	{
		public MHDAHALFPGA curBattleObjBuff;

		public OFGOLGMIBEG elementTag;

		public PNJBKICKDLH elementType;

		public Nameplate _003C_003E4__this;

		public Action _003C_003E9__1;

		internal void GAPDOKDOGJI()
		{
			curBattleObjBuff.PKBKGFGNFBL(elementTag.BJHIGAPDGBP, elementTag.DLGPCKOHPFI, elementType, _003C_003E4__this.OKADCKGBFCK.JNNLNPJEGON(elementTag));
		}

		internal void LIHHEFIGDOL(object o)
		{
			curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
			curBattleObjBuff.LLLJADMLHMO(() =>
			{
				curBattleObjBuff.PKBKGFGNFBL(elementTag.BJHIGAPDGBP, elementTag.DLGPCKOHPFI, elementType, _003C_003E4__this.OKADCKGBFCK.JNNLNPJEGON(elementTag));
			});
		}

		public BEJGFBAPNED()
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
	private sealed class HJMPBJBNPDP
	{
		public float changeValue;

		public Nameplate _003C_003E4__this;

		public Material bar;

		public float finalValue;

		public float reduce;

		public HJMPBJBNPDP()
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

		internal void GGNEMOBPKLI()
		{
			if (!(finalValue <= 0f) && !_003C_003E4__this.OKADCKGBFCK.LADOMFNPHAO)
			{
				reduce = 0f;
				if (_003C_003E4__this.EDOCDGDLHCF.Count > 0)
				{
					float iNINKAHFCEO = _003C_003E4__this.EDOCDGDLHCF.Dequeue();
					_003C_003E4__this.HAPANOACOLD();
					_003C_003E4__this.EIEOIKKCGOO(0.2f);
					_003C_003E4__this.KKAOKOIPNEB(bar, iNINKAHFCEO, reduce);
				}
				else
				{
					_003C_003E4__this.BHLOFKFIMCO();
					_003C_003E4__this.GCMJIICMOOP(bar, FOJGNLDHLAA.Normal);
				}
			}
		}

		internal void DJCBCDCLMCN(float x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Result, x);
		}

		internal float MPPBNNHCDAP()
		{
			return changeValue;
		}
	}

	[CompilerGenerated]
	private sealed class CCJKDKFMLCE
	{
		public float changeValue;

		public Nameplate _003C_003E4__this;

		public Material bar;

		internal void LPBANEGPLAE()
		{
			_003C_003E4__this.GCMJIICMOOP(bar, FOJGNLDHLAA.Normal);
		}

		internal float GDFDOHBLIGN()
		{
			return changeValue;
		}

		public CCJKDKFMLCE()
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

		internal void JNOJDMBONKA(float x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Result, x);
		}
	}

	[CompilerGenerated]
	private sealed class DFAHAIOOMCP
	{
		public float changeValue;

		public Nameplate _003C_003E4__this;

		public Material bar;

		public float finalValue;

		public GameObject go;

		internal void IFAPOKCIMCO(float x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Result, x);
		}

		internal float MAJCABGFICH()
		{
			return changeValue;
		}

		internal void JDEDOOODBIE()
		{
			if (finalValue == 0f)
			{
				go.SetActive(value: false);
			}
			_003C_003E4__this.GCMJIICMOOP(bar, FOJGNLDHLAA.Normal);
		}

		public DFAHAIOOMCP()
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
	private sealed class HJINFGOBMKO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Nameplate _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					while ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(ushort*)(nint)/*Error near IL_0002: Stack underflow*/))
					{
					}
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					while ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(ushort*)(nint)/*Error near IL_0002: Stack underflow*/))
					{
					}
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HJINFGOBMKO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			Nameplate nameplate = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (nameplate.NHMPPLPFFNO <= nameplate.DissolveFrameCount)
			{
				nameplate.NHMPPLPFFNO++;
				if (nameplate.FODALHGEJDA != null)
				{
					nameplate.FODALHGEJDA.SetFloat(JOHKBFMDKME, (float)nameplate.NHMPPLPFFNO * 1f / (float)nameplate.DissolveFrameCount);
				}
				if (nameplate.MKKCIKNJJNB != null)
				{
					Graphic[] mKKCIKNJJNB = nameplate.MKKCIKNJJNB;
					foreach (Graphic graphic in mKKCIKNJJNB)
					{
						if (graphic != null)
						{
							graphic.SetAllDirty();
						}
					}
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class KPGLIIDKLLJ
	{
		public Nameplate _003C_003E4__this;

		public Material bar;

		public DOSetter<int> _003C_003E9__4;

		public KPGLIIDKLLJ()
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

		internal void NMBNIAOAAOB(int x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (51 > 4)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		internal void NGODCAPFHOA(int x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (51 > 4)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		internal void CNPEOJEFICE()
		{
			DOTween.To(() =>
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, (int x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (51 > 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}, 1, 0.1f).SetEase(Ease.Linear).SetId(_003C_003E4__this.OCEJHNKAIFA);
		}
	}

	[CompilerGenerated]
	private sealed class NEEIDALNCDJ
	{
		public Nameplate _003C_003E4__this;

		public Material bar;

		public Action<object> _003C_003E9__3;

		internal void CGOFENJKJMJ()
		{
			_003C_003E4__this.EEGCBBNDMPA = null;
			if (_003C_003E4__this.BNAGEHHJPOL)
			{
				JCDJGMKHCPD.OKBGKKEHCIA(_003C_003E4__this.IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, _003C_003E4__this.MKNLOLHLGDL);
				_003C_003E4__this.OOCPFILGMJF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
				{
					_003C_003E4__this.BNAGEHHJPOL = false;
					_003C_003E4__this.HJEDHMDICDI = true;
					_003C_003E4__this.OOCPFILGMJF = null;
					_003C_003E4__this.KLIMFAKGIAJ.color = _003C_003E4__this.MKNLOLHLGDL;
					_003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
					_003C_003E4__this.KDBACIGEHAH(JMIBAFKJDJF: false);
				});
			}
		}

		public NEEIDALNCDJ()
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

		internal void MFLJIFPLLNG(object o)
		{
			_003C_003E4__this.BNAGEHHJPOL = false;
			_003C_003E4__this.HJEDHMDICDI = true;
			_003C_003E4__this.OOCPFILGMJF = null;
			_003C_003E4__this.KLIMFAKGIAJ.color = _003C_003E4__this.MKNLOLHLGDL;
			_003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
			_003C_003E4__this.KDBACIGEHAH(JMIBAFKJDJF: false);
		}

		internal void NPCIIAEOEGL(int x)
		{
			_003C_003E4__this.CAGNOKPFPAH(bar, FOJGNLDHLAA.Normal, x);
		}
	}

	private static readonly Vector3 JCMFHLMMBFE = new Vector3(0f, 20000f, 0f);

	private static readonly string HOMPKLONLJP = "NameplateSwitch";

	private static readonly int NKCDIMKGABE = 0;

	private static readonly int HDEPGHKBJOL = 1;

	private static readonly int NCJJGHECNPA = 2;

	private static readonly int PMPCLEFJBNE = 3;

	private static readonly int AKBAIJLHFFK = 4;

	private static readonly int OGFDOKLKEAB = 99;

	private static readonly string POBDFNGAJCA = "Break";

	private static readonly string KLFHAGGPBFH = "BreaktoRed";

	private static readonly string MHFIFKLKIMG = "GrpNow_0";

	private static readonly string IHCCIEKOGDJ = "GrpAfter_0";

	private static readonly string KOIDNIONGEE = "SteadyGrpNow";

	private static readonly string MGHFKAPEJMP = "SteadyGrpAfter";

	private static readonly int PKHEBIPDCMA = 0;

	private static readonly int KOIACEOLCID = 1;

	private static readonly int ALAOKFEOMEN = 2;

	private static readonly string FODBFLEDPEK = "Preview";

	private static readonly string NLPDDLAEGBB = "Preview2";

	private static readonly int AEOPDOOALEC = 2;

	private static readonly int IBKADHEOJAP = 1;

	private static readonly int NCNHBDBHCCL = 0;

	private static readonly string PODIBHMCHPN = "Break";

	private static readonly string OHENGJMGBPA = "FadeIn";

	private static readonly string DMNAMKFFNAF = "Loop";

	private static readonly string HAKBABIGAHD = "Stop";

	private static readonly string PILHDGOALDH = "Preview";

	private static readonly int MDHBKKEPEHG = 1;

	private static readonly int CBHLOBPFMIH = 2;

	[CompilerGenerated]
	private RectTransform POEHNINOEOD__BackingField;

	protected Transform EANLGNOHIBE;

	protected CanvasGroup MKFKLGALEKF;

	protected Transform NGKAJCDAJBN;

	protected CanvasGroup OJKIOEEIMBA;

	protected Transform ELAGMPENKJM;

	protected Transform FCOOJJACBKH;

	protected Text ONCHCBFAGFG;

	protected Text HEGMEAHAGBP;

	protected Transform MGBMMLMEIFE;

	protected Transform OBEMMOFMOFE;

	protected Transform PEDMEPMEKOO;

	[NonSerialized]
	public Transform TransCriSign;

	private Image EDGKFDNFLDK;

	protected Image PPGMCFOHJED;

	protected Image NDADNJKHPMH;

	protected Image JAKOLEKLDKK;

	protected Image FPNJHPMEFPF;

	private Transform MFOLBPDJDLF;

	private Image JDCANGFAEGE;

	private Text JAPICDNGMCA;

	private Image CAKLODFDEPK;

	private Text IONKHIDBHEG;

	private Animator PJHIGFHJHLN;

	private Transform IODMPPLAAGM;

	private Transform LPAKPALBONF;

	private Animation FAODLEPDHAJ;

	private bool IMJHPHDABCI = true;

	private Transform DOCLALIDMIH;

	private Animator IICGODELPPC;

	private Image LOAKIEHAJHO;

	private Text PMNMCGENPNB;

	private Image ONALFACBLGK;

	private Text IGPOFFPNEPJ;

	protected Transform JALKLBJIJCN;

	private RawImage KLIMFAKGIAJ;

	private RawImage KEGBONGPBCH;

	private RawImage AJFMMDPNOHC;

	protected Transform MNMAHCPEILI;

	protected Transform JCAEFIMHANC;

	protected Transform HPGLJNPCEIH;

	private Transform EJALOOCMLMD;

	private Text HEKKHOILICA;

	private Animator EOBHELMIIEL;

	private CanvasGroup LCIKCAPNAHD;

	private Transform APJPANIDPGH;

	private Transform CMCOGCOAPAM;

	private Transform EPMNFFJHIFE;

	private Transform OEBAPHBKKLG;

	private Image FMFMDCJPIPE;

	private Transform EGEEAGFNIPP;

	private Text FLIPKFAJBCO;

	private Text JLFPKLFNOOD;

	private Animator DIDHLBEMNGA;

	private Text NCFKJLMPPHM;

	private Text HGMLACJMEFG;

	private Animator GECPGOJFPIA;

	[SerializeField]
	protected Material DissolveMaterial;

	[SerializeField]
	protected int DissolveFrameCount;

	[SerializeField]
	public AnimationCurve m_Anim;

	[SerializeField]
	public int m_FillSpeed = 80;

	[SerializeField]
	public float m_ReduceTime = 0.15f;

	private Animator OKFLJFIDGIM;

	private CanvasGroup BBIOOMDFPIA;

	private int NHMPPLPFFNO;

	private static int JOHKBFMDKME = Shader.PropertyToID("_DissolveLerp");

	public PJMEFLLGFDF state;

	private HLKACLLOALA OKADCKGBFCK;

	private long EPOIPEKHEGM;

	private CBMEDNOMADJ DBBGFAOEPIL;

	private MBKIJMJLBMO ACOBHJDKMKO;

	public KIGIFPPMDJM enemyData;

	public HHKDFLPHHAJ enemyUnitData;

	public LPFKNBIDLKJ robotEnemyData;

	public static readonly string[] HPColors = new string[4] { "55acde", "e84a49", "dca930", "47c692" };

	public readonly string[] HPBGColors = new string[4] { "1E5460", "5E240B", "d6a738", "9ac24b" };

	public readonly string[] HPFrameColors = new string[4] { "2D6B7B", "7D3518", "d6a738", "9ac24b" };

	public readonly string[] HPHitColors = new string[4] { "88dbef", "f47675", "eeda4d", "72e5d2" };

	public readonly string[] HPLimitColors = new string[4] { "1c74c1", "c02423", "ca891c", "25a464" };

	private string[] ODPFLIDEAFC = new string[5] { "Icon_SimcombatGold_Enemy_1", "Icon_SimcombatGold_Enemy_2", "Icon_SimcombatGold_Enemy_3", "Icon_SimcombatGold_Enemy_4", "Icon_SimcombatGold_Enemy_5" };

	private string MLNDPMNCDEN = "";

	private AJKNCHEJGEA LJNHMNBLOGC;

	[NonSerialized]
	public int tempSuppressValue;

	private int KMDHINMCGBO;

	private int AFENFIECNCO;

	private StageSide JFEJLNAIFLP;

	private int HIBDLCEOJFC;

	private uint MMCKINNDHKN;

	private uint MKNDMBCNCMP;

	private int FBBAGCCCEKN;

	private bool CBHLHPJLLJI;

	private int MMNFKEOKCEH;

	private bool OKHKJNDNEID;

	private JNPLIJFMHMB HKBPHFMPNKJ = JNPLIJFMHMB.eEmbattle;

	private JJHEPOHCIEA[] AOFIJMPBENJ;

	private JJHEPOHCIEA[] EHKPJODLLHI;

	private List<OICEEAPNEFF> PDKPGOIGJNG = new List<OICEEAPNEFF>(5);

	private int OKAAALHNGMJ;

	private bool JOOAAHEJFBL;

	private List<BPDDOIONLBF> NBOJGIMDCIH = new List<BPDDOIONLBF>();

	private Dictionary<int, int> NBCNBPCKDOP = new Dictionary<int, int>();

	private Dictionary<long, int> CHPAIICCAID = new Dictionary<long, int>();

	private List<int> IAECHIELHGP = new List<int>(4);

	private List<OPGGNLMLNGO> AOOJMKCEFNM = new List<OPGGNLMLNGO>(5);

	protected Transform EHCAKDAKBJG;

	protected Transform FKHKHIGHEIO;

	protected ScrollListChild KGHOOFFAMEM;

	private Transform HALCJCOILJA;

	protected Transform IFCOAIGJCNK;

	private readonly List<MHDAHALFPGA> DHFEABEEDLP = new List<MHDAHALFPGA>();

	private readonly List<MHDAHALFPGA> ANDDBNPAIML = new List<MHDAHALFPGA>();

	private Dictionary<OFGOLGMIBEG, MHDAHALFPGA> GMBBCNOGNDH = new Dictionary<OFGOLGMIBEG, MHDAHALFPGA>();

	private List<OFGOLGMIBEG> OOHHBOOEFGD = new List<OFGOLGMIBEG>();

	private List<OFGOLGMIBEG> LKMAFBGNCGK = new List<OFGOLGMIBEG>();

	private List<int> LKHGPECLIHD = new List<int>();

	private Dictionary<OFGOLGMIBEG, PNJBKICKDLH> MPIJMJPPAIG = new Dictionary<OFGOLGMIBEG, PNJBKICKDLH>();

	private List<HLIHDKEAEEM> PMJBIMLEAEP = new List<HLIHDKEAEEM>();

	private bool NLDKHCCBLFI;

	private Material IFJKBLPNOPK;

	private Material FLAKABEIHBB;

	private Material GIHOKBIOGIP;

	private Material JABIMCAAJFF;

	private Color MKNLOLHLGDL = new Color(207f / 255f, 71f / 255f, 62f / 255f, 0.4f);

	private Color LCMHIAOOGJE = Color.white;

	private int ICHFBFJICDE = 6;

	private Dictionary<Graphic, Material> NKDGEHGECCP;

	private bool IOGKIECMKII;

	private float FPCGJBLOKLC = 1f;

	private int PDHNEAADHCI;

	private (int type, int value) FDDPOJMEGPL;

	private (int type, int value) MEENPBCCDGI;

	private Transform AOEGPJEMNKF;

	private RawImage AFBDEKFDCMO;

	private Animator CFGAIJNFDBO;

	private bool LEKOLGMEAMO;

	private Transform JAGHCEAFOKA;

	private Image BJMCLNDKKOC;

	private Image DEFNLBGIHPA;

	private int PDDNNIFGGOF = 1;

	private string OMDMFANBOJB = "UIRes/Sprites/GeneralUI/Img_NameplateV3_QuestIcon";

	private string BNODMGADEFA = "UIRes/Atlas/Combat/Img_Nameplate_DefendTarget";

	private string EJLANKCCCCA = "UIRes/Atlas/Combat/Img_Nameplate_KillTarget";

	private AJKNCHEJGEA ONNAJCKPGAC;

	private bool DBAIJEIPJBE;

	private bool IDGLHNGAGNC = true;

	private bool PIIBKCOIONI = true;

	private Vector3 OKDGOALJIMJ;

	private Vector3 ANCJGPFFJIE;

	private Tweener KPKPFICGJAI;

	private Tweener KMKOKFMJHAB;

	private Tweener JOIEFCNHJHB;

	private Queue<float> EDOCDGDLHCF = new Queue<float>();

	private Queue<float> HGMJFEPGBOB = new Queue<float>();

	private float ODFNNBFFBBF;

	private float FJBGCMHLOGK;

	private float CHPMNEJNFJK;

	private List<MBLPIKGJDIM> ALHKDBDELBM = new List<MBLPIKGJDIM>();

	private List<FPJOLKOMCBK> EIKLDCDPLAG = new List<FPJOLKOMCBK>();

	private bool PJNEOMIAOBP = true;

	private Vector3 LCKBLJEHGAH;

	private Vector3 EOLCMEAGAII;

	private Material FODALHGEJDA;

	private Graphic[] MKKCIKNJJNB;

	private bool EKIPLJCOAKF;

	private bool GLHGHBOFHJJ;

	private PPGCNGPECMC OECDBJNPFKO;

	private float BGDKOHGIEGB;

	private Tweener GMCKDJENOBF;

	private Tweener JHAFAKMFBAB;

	private readonly string PIACKBKCHDA = "Hitting1";

	private readonly string OCEJHNKAIFA = "Hitting2";

	private readonly string PEBILKCOAFP = "Dead";

	private bool BNAGEHHJPOL;

	private bool HJEDHMDICDI;

	private AJKNCHEJGEA OOCPFILGMJF;

	private Tweener EEGCBBNDMPA;

	private bool JKIJLNAGEJN;

	private readonly List<OICEEAPNEFF> PJJJIAKGBGC = new List<OICEEAPNEFF>(6);

	public RectTransform FJOACGCODEL
	{
		[CompilerGenerated]
		get
		{
			return POEHNINOEOD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POEHNINOEOD__BackingField = value;
		}
	}

	public MBKIJMJLBMO JLICIPDDBBN => ACOBHJDKMKO;

	public int GFCAENBDBEC => AFENFIECNCO;

	private Vector3 CCAHMIICPIF
	{
		set
		{
			transform.localScale = value * FPCGJBLOKLC;
		}
	}

	public bool NCAHGHHGIPF => PIIBKCOIONI;

	public void OAFJLFHLAHP()
	{
		OEBACFCGMDK();
		AKAOCLMNGLG();
		IODMPPLAAGM.gameObject.SetActive(value: false);
		LPAKPALBONF.gameObject.SetActive(value: false);
		FAODLEPDHAJ.Stop();
		DIDHLBEMNGA.NPLHKJDDACM(HAKBABIGAHD);
		GECPGOJFPIA.NPLHKJDDACM(HAKBABIGAHD);
		DGGKOILCEBJ(1f);
		GFHMNDPAILC();
		AILDEJCHBDP();
	}

	public void HNHOCAOGNEF(int PBHBAJEGALE, JGLEJONPJJG PLKKMOJMPPO = null, HOOKCBGHHLC LKALAAJENMF = null, bool CKLHJKFFPED = false)
	{
		CIKLALNKCLE(PBHBAJEGALE);
		if (CKLHJKFFPED)
		{
			IFDEGCAAJFL(PLKKMOJMPPO, LKALAAJENMF, GNCHFNJNEJA: false);
		}
	}

	private void BPDNOJHOPEH()
	{
		PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: false);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, IBKADHEOJAP);
		PJHIGFHJHLN.SetInteger(FODBFLEDPEK, NCNHBDBHCCL);
		PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, NCNHBDBHCCL);
	}

	private void KIBHGJIJBLN(Material OLMDOLGNCOL)
	{
		KPGLIIDKLLJ CS_0024_003C_003E8__locals3 = new KPGLIIDKLLJ();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.bar = OLMDOLGNCOL;
		DOTween.To(() =>
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (int x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (51 > 4)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}, 1, 0.1f).SetEase(Ease.Linear).SetId(PIACKBKCHDA)
			.OnComplete(() =>
			{
				DOTween.To(() =>
				{
					/*Error: Stack underflow*/;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}, (int x) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (51 > 4)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 2;
					/*Error: End of method reached without returning.*/;
				}, 1, 0.1f).SetEase(Ease.Linear).SetId(CS_0024_003C_003E8__locals3._003C_003E4__this.OCEJHNKAIFA);
			});
	}

	private void IAEFPGLLNDB()
	{
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxSpecialEnergy);
		bool flag = num > 0 && HCLNBMPMJLA();
		KGHOOFFAMEM.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		if (PJJJIAKGBGC.Count != num)
		{
			foreach (OICEEAPNEFF item in PJJJIAKGBGC)
			{
				UnityEngine.Object.Destroy(item.EHINKEJEODJ);
				item.NIJCKENBIHJ();
			}
			PJJJIAKGBGC.Clear();
			for (int i = 0; i < num; i++)
			{
				Transform transform = KGHOOFFAMEM.GHHMGPGKEBD(KGHOOFFAMEM.transform);
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				PJJJIAKGBGC.Add(new OICEEAPNEFF(transform.gameObject));
			}
		}
		JDMBMDMMGIG();
	}

	[CompilerGenerated]
	private void FPGNKEKAEAN(object BPHHALPPCME)
	{
		if (!HEGMEAHAGBP.IsDestroyed())
		{
			HEGMEAHAGBP.gameObject.SetActive(value: false);
			tempSuppressValue = 0;
		}
	}

	private int DLKGEPLOCNF(int NABMDEOGLPE, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue, GMBJCDEDILC: true);
		}
		return Mathf.Max(NABMDEOGLPE, FHIAAGBIFOL);
	}

	private void FDDGDLIEKEG()
	{
		int aIOGOLEAILG = (ICHFBFJICDE = DBBGFAOEPIL.MKDCCIFBIGJ());
		if (MNMAHCPEILI != null)
		{
			MNMAHCPEILI.gameObject.SetActive(ICHFBFJICDE != 0);
		}
		if (JCAEFIMHANC != null)
		{
			bool active = HHIBBDKANPC(aIOGOLEAILG);
			JCAEFIMHANC.gameObject.SetActive(active);
		}
		if (ICHFBFJICDE == 0)
		{
			return;
		}
		if (MNMAHCPEILI == null)
		{
			ScrollListChild component = JCAEFIMHANC.GetComponent<ScrollListChild>();
			MNMAHCPEILI = UnityEngine.Object.Instantiate(component.childItem, JCAEFIMHANC);
			LuaBindingNew component2 = MNMAHCPEILI.GetComponent<LuaBindingNew>();
			HPGLJNPCEIH = component2.GMBACJEEACH<Transform>("mTran_DeepChild");
			HPGLJNPCEIH.gameObject.SetActive(value: false);
		}
		if (ICHFBFJICDE <= PDKPGOIGJNG.Count)
		{
			return;
		}
		for (int i = 0; i < ICHFBFJICDE; i++)
		{
			if (PDKPGOIGJNG.Count < i + 1)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(HPGLJNPCEIH.gameObject, HPGLJNPCEIH.parent, worldPositionStays: false);
				gameObject.SetActive(value: true);
				OICEEAPNEFF oICEEAPNEFF = new OICEEAPNEFF(gameObject);
				oICEEAPNEFF.CILJCHFKLKB(DBBGFAOEPIL.FJLFBIFFIEK());
				PDKPGOIGJNG.Add(oICEEAPNEFF);
			}
		}
	}

	private void KKAOKOIPNEB(Material OLMDOLGNCOL, float ININKAHFCEO, float CCDKLNJCLGA)
	{
		HJMPBJBNPDP CS_0024_003C_003E8__locals31 = new HJMPBJBNPDP();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals31.finalValue = ININKAHFCEO;
		CS_0024_003C_003E8__locals31.reduce = CCDKLNJCLGA;
		float num = DPHOJAAHEJL(CS_0024_003C_003E8__locals31.bar, FOJGNLDHLAA.Normal);
		if ((double)Mathf.Abs(CS_0024_003C_003E8__locals31.finalValue - num) < 1E-05)
		{
			BHLOFKFIMCO();
			return;
		}
		float num2 = Mathf.Abs(CS_0024_003C_003E8__locals31.finalValue - num + CS_0024_003C_003E8__locals31.reduce) * (100f / (float)m_FillSpeed);
		if (num2 < 0.2f)
		{
			num2 *= 4f;
		}
		CAGNOKPFPAH(CS_0024_003C_003E8__locals31.bar, FOJGNLDHLAA.Normal, CS_0024_003C_003E8__locals31.finalValue);
		GCMJIICMOOP(CS_0024_003C_003E8__locals31.bar, FOJGNLDHLAA.Result);
		CS_0024_003C_003E8__locals31.changeValue = 0f - (num - CS_0024_003C_003E8__locals31.finalValue + CS_0024_003C_003E8__locals31.reduce);
		KIBHGJIJBLN(CS_0024_003C_003E8__locals31.bar);
		ABNHDGKCJIJ(num2);
		KPKPFICGJAI = DOTween.To(() => CS_0024_003C_003E8__locals31.changeValue, (float x) =>
		{
			CS_0024_003C_003E8__locals31._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals31.bar, FOJGNLDHLAA.Result, x);
		}, 0f, num2).SetEase(m_Anim);
		KPKPFICGJAI.Play();
		KPKPFICGJAI.OnComplete(() =>
		{
			if (!(CS_0024_003C_003E8__locals31.finalValue <= 0f) && !CS_0024_003C_003E8__locals31._003C_003E4__this.OKADCKGBFCK.LADOMFNPHAO)
			{
				CS_0024_003C_003E8__locals31.reduce = 0f;
				if (CS_0024_003C_003E8__locals31._003C_003E4__this.EDOCDGDLHCF.Count > 0)
				{
					float iNINKAHFCEO = CS_0024_003C_003E8__locals31._003C_003E4__this.EDOCDGDLHCF.Dequeue();
					CS_0024_003C_003E8__locals31._003C_003E4__this.HAPANOACOLD();
					CS_0024_003C_003E8__locals31._003C_003E4__this.EIEOIKKCGOO(0.2f);
					CS_0024_003C_003E8__locals31._003C_003E4__this.KKAOKOIPNEB(CS_0024_003C_003E8__locals31.bar, iNINKAHFCEO, CS_0024_003C_003E8__locals31.reduce);
				}
				else
				{
					CS_0024_003C_003E8__locals31._003C_003E4__this.BHLOFKFIMCO();
					CS_0024_003C_003E8__locals31._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals31.bar, FOJGNLDHLAA.Normal);
				}
			}
		});
	}

	private int GIFKDBAFEON((int type, int value) EFKLPICPEEE)
	{
		if (EFKLPICPEEE.type == 1)
		{
			return OKADCKGBFCK.KCDNHHPGFJC((DevelopProperty)EFKLPICPEEE.value);
		}
		if (EFKLPICPEEE.type == 2)
		{
			return OKADCKGBFCK.OCADDOIJBGM((PFFAKNLBFMI)EFKLPICPEEE.value);
		}
		return 0;
	}

	private void IGIBPICHNAN(int MNMPFGBEPLO)
	{
		try
		{
			int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
			int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
			num = ((num + MNMPFGBEPLO > num2) ? (num2 - MNMPFGBEPLO) : num);
			if (num <= 1)
			{
				BDDJIKCFCKA();
				return;
			}
			float num3 = (float)num / (float)num2;
			if (float.IsInfinity(num3) || float.IsNaN(num3))
			{
				num3 = 1f;
			}
			OFIPJGGIFPL(JMIBAFKJDJF: false);
			FFICICDFFCE();
			LFNHCJDBFNC(IFJKBLPNOPK, num3);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"调用的接口有异常 !! : /n {arg}");
		}
	}

	private float DPHOJAAHEJL(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		float num = LADJCICKOEG(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB));
		if (OLMDOLGNCOL == IFJKBLPNOPK && GECPGOJFPIA.gameObject.activeSelf && NCKJEFLCKJB != FOJGNLDHLAA.IsHitting)
		{
			int num2 = math.max(ELGKMKMIMJE(), KMDHINMCGBO);
			if (num2 > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				return GEPOBCMIOFA(num2, num);
			}
		}
		return num;
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (OEAAHDCMOLC())
		{
			BBIOOMDFPIA.alpha = 0.25f;
		}
		else
		{
			BBIOOMDFPIA.alpha = NCAKKBGLALN;
		}
	}

	public void NIIFGAPAOJN()
	{
		DEGHKIPLCEH(EANBKAMAOAJ: true);
	}

	public List<FPJOLKOMCBK> EDMHONHEMPJ(IReadOnlyList<FPJOLKOMCBK> EJPEBFLLLEB)
	{
		EIKLDCDPLAG.Clear();
		for (int i = 0; i < EJPEBFLLLEB.Count; i++)
		{
			FPJOLKOMCBK fPJOLKOMCBK = EJPEBFLLLEB.get_Item(i);
			if (fPJOLKOMCBK.KGHCBLOMOJM != null && fPJOLKOMCBK.KGHCBLOMOJM.KKPPGNAGBME && !fPJOLKOMCBK.LADOMFNPHAO)
			{
				EIKLDCDPLAG.Add(EJPEBFLLLEB.get_Item(i));
			}
		}
		return EIKLDCDPLAG;
	}

	private void GCMJIICMOOP(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAE*/;
	}

	private void HNGCFMPDNJF(Material OLMDOLGNCOL, int LCHEENAAGGA, float IMBDBDFDNLH)
	{
		JCDJGMKHCPD.LCADCPBFPPK(OLMDOLGNCOL, LCHEENAAGGA, IMBDBDFDNLH);
	}

	private bool OEAAHDCMOLC()
	{
		StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM;
		if (stageSide == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && stageSide == OKADCKGBFCK.HPMLIOLJFFH && !OKADCKGBFCK.OHAAPMNAEPF)
		{
			return true;
		}
		return false;
	}

	public void CLEHLBOEKDK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (OKADCKGBFCK == null || OKADCKGBFCK is AGMPMJJAINI || OKADCKGBFCK.HPMLIOLJFFH != StageSide.Player1)
		{
			return;
		}
		long num = OKADCKGBFCK.IEBJBCIMBDM;
		long num2 = Singleton<OGNDAJIEOHA>.Instance.IMHKCEKGNAG;
		if (num2 == 0L && GLHGHBOFHJJ)
		{
			GLHGHBOFHJJ = false;
			APJPANIDPGH.gameObject.SetActive(value: true);
		}
		else if (num != 0L && num2 != 0L && num2 == num)
		{
			GLHGHBOFHJJ = true;
			if (APJPANIDPGH.gameObject.activeSelf)
			{
				APJPANIDPGH.gameObject.SetActive(value: false);
			}
		}
	}

	private bool HCLNBMPMJLA()
	{
		List<HKGPJAKNMDP> list = (Singleton<OGNDAJIEOHA>.Instance?.DKOAFMOOAJI?.FCEHIPINJJN(EPOIPEKHEGM))?.PGKOIBGBNNC(MEMLGCCABGF.SpecialSkill);
		if (list == null)
		{
			return false;
		}
		foreach (HKGPJAKNMDP item in list)
		{
			if (item.OHJJNCNJCCN.EBDCHBBIBIG && !item.NACCAODAPJO())
			{
				return true;
			}
		}
		return false;
	}

	private void FCGELMGFFOJ()
	{
		if (OKADCKGBFCK == null)
		{
			return;
		}
		foreach (OFGOLGMIBEG item in LKMAFBGNCGK)
		{
			if (MPIJMJPPAIG.TryGetValue(item, out var value) && value == PNJBKICKDLH.Buff)
			{
				MPIJMJPPAIG.Remove(item);
			}
		}
		LKMAFBGNCGK.Clear();
		CMFGABDOHOA(OKADCKGBFCK.FPLEFDCHOFI());
		OECCCFELEEL(AMEELOFALDJ.Element);
		PLHNKFNDFEF(OKADCKGBFCK.DBOBMAGBKFF());
		OECCCFELEEL(AMEELOFALDJ.Weapon);
	}

	public static float AGECLPLPMHI(int KOALGAPPHMK, int AHHDLCGAEEC)
	{
		return AGECLPLPMHI(KOALGAPPHMK, (float)AHHDLCGAEEC / (float)KOALGAPPHMK);
	}

	public void CIKLALNKCLE(int PBHBAJEGALE, bool GNCHFNJNEJA = false)
	{
		IODMPPLAAGM.gameObject.SetActive(PBHBAJEGALE != 0);
		LPAKPALBONF.gameObject.SetActive(PBHBAJEGALE != 0 && OKADCKGBFCK.BDILEKECPDO != 0);
		if (GNCHFNJNEJA)
		{
			FAODLEPDHAJ.Play();
		}
		else
		{
			FAODLEPDHAJ.Stop();
		}
	}

	private void AKIINFKBPGG()
	{
		DOCLALIDMIH.gameObject.SetActive(value: false);
	}

	public void BLHKABPFFEM(bool IMBDBDFDNLH)
	{
		if (JKIJLNAGEJN != IMBDBDFDNLH)
		{
			JKIJLNAGEJN = IMBDBDFDNLH;
			JGPOHIHEIPP(FCOOJJACBKH, IMBDBDFDNLH);
			JGPOHIHEIPP(PEDMEPMEKOO, IMBDBDFDNLH);
			JGPOHIHEIPP(ELAGMPENKJM, IMBDBDFDNLH);
			JGPOHIHEIPP(DOCLALIDMIH, IMBDBDFDNLH);
		}
	}

	public void PNBMFHKKNFO(int NAMCNIHPEPF, int GGGCGFDHIEN, bool GNCHFNJNEJA = false)
	{
		OFGOLGMIBEG fFEPINLCAOM = default;
		fFEPINLCAOM.BJHIGAPDGBP = NAMCNIHPEPF;
		fFEPINLCAOM.DLGPCKOHPFI = AMEELOFALDJ.Element;
		NGJNAHHLJAC(fFEPINLCAOM, GNCHFNJNEJA);
		OFGOLGMIBEG fFEPINLCAOM2 = default;
		fFEPINLCAOM2.BJHIGAPDGBP = GGGCGFDHIEN;
		fFEPINLCAOM2.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
		NGJNAHHLJAC(fFEPINLCAOM2, GNCHFNJNEJA);
	}

	private void CAGNOKPFPAH(Material OLMDOLGNCOL, FOJGNLDHLAA NCKJEFLCKJB, float IMBDBDFDNLH)
	{
		if (OLMDOLGNCOL == IFJKBLPNOPK && GECPGOJFPIA.gameObject.activeSelf && NCKJEFLCKJB != FOJGNLDHLAA.IsHitting)
		{
			int num = math.max(ELGKMKMIMJE(), KMDHINMCGBO);
			if (num > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
			{
				float num2 = AGECLPLPMHI(num, IMBDBDFDNLH);
				int num3 = Mathf.CeilToInt(num2);
				if (NCKJEFLCKJB == FOJGNLDHLAA.Normal)
				{
					if (num3 <= 1)
					{
						NCFKJLMPPHM.text = "";
					}
					else
					{
						NCFKJLMPPHM.text = "x" + num3;
					}
					PJPANBCPEFE(num3);
				}
				if (NCKJEFLCKJB == FOJGNLDHLAA.Limit)
				{
					HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
				}
				else
				{
					HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), num2);
				}
			}
			else
			{
				NCFKJLMPPHM.text = "";
				HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
			}
		}
		else
		{
			HNGCFMPDNJF(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(NCKJEFLCKJB), IMBDBDFDNLH);
		}
	}

	public void MLCBIPNBJLE(HLKACLLOALA IEELGIJIDAL, bool MIGNPCBODGN = true)
	{
		EPOIPEKHEGM = IEELGIJIDAL.IEBJBCIMBDM;
		OKADCKGBFCK = IEELGIJIDAL;
		DBBGFAOEPIL = ICDGMEGPLBN();
		enemyData = OKADCKGBFCK.LCJGEJKPIFD;
		enemyUnitData = OKADCKGBFCK.HHKDFLPHHAJ;
		KMDHINMCGBO = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		IEGIDPNGJOF();
		GDLIPJDGHHF();
		tempSuppressValue = OKADCKGBFCK.BDILEKECPDO;
		AFENFIECNCO = OKADCKGBFCK.IHJPDFHFHHD;
		int lCHFINGILBK = OKADCKGBFCK.GDINNFLFIBD;
		int nBDFPGJJKDD = OKADCKGBFCK.OEOOIJHDHDH;
		PFIAOLDJLAP(nBDFPGJJKDD, lCHFINGILBK, OKADCKGBFCK.BOLNHJPCGLC);
		JOOAAHEJFBL = DBBGFAOEPIL.AOJLKMGGJCD();
		if (IAIHHOJAILM())
		{
			JOOAAHEJFBL = false;
			JCAEFIMHANC.gameObject.SetActive(value: false);
			PGCALLHAHON();
		}
		else if (JOOAAHEJFBL)
		{
			OKAAALHNGMJ = DBBGFAOEPIL.AHIHKMIMBLO();
			FDDGDLIEKEG();
			DEGHKIPLCEH();
		}
		else
		{
			JCAEFIMHANC.gameObject.SetActive(value: false);
		}
		IAEFPGLLNDB();
		if (MIGNPCBODGN)
		{
			MPHPIJPJKJG();
		}
		BIJGBIJLOMO();
		LFFLEMFEEBM();
		DFCKMKBPJIJ(enemyUnitData?.BJHIGAPDGBP ?? 0);
		NGCPBMMGAKJ(enemyUnitData?.BJHIGAPDGBP ?? 0);
		MMGKDANJJIE();
		JLPPHMMNOFN();
		GFLOCDNIGCM();
		HKBPHFMPNKJ = JNPLIJFMHMB.eStart;
		FJKICOACDHB();
		CFFHDLJCBPA();
		HEKKHOILICA.text = OKADCKGBFCK.MOLMKCBPIAH;
	}

	public void OLFJCDOCPEA()
	{
		DissolveMaterial.SetFloat(JOHKBFMDKME, 0f);
		BLHKABPFFEM(IMBDBDFDNLH: false);
	}

	public void OAPJFPOFADC(FPJOLKOMCBK HCPOADIFHII)
	{
		if (!EKIPLJCOAKF)
		{
			NKGKLNBDFMN();
		}
	}

	public void IFDEGCAAJFL(JGLEJONPJJG PLKKMOJMPPO, HOOKCBGHHLC LKALAAJENMF, bool GNCHFNJNEJA = true)
	{
		if (PLKKMOJMPPO != null && !OKADCKGBFCK.OCHJKPFNNCA && !FEIGEFKHBMM.KNHLHBEEDKK(PLKKMOJMPPO.HPMLIOLJFFH, OKADCKGBFCK.HPMLIOLJFFH))
		{
			HCMEGELGGDA iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(PLKKMOJMPPO.GPNEDNDNELJ);
			int gGGCGFDHIEN = FKMFKJHEBJL.CBKEMCLAKBG(LKALAAJENMF.IHCHOJFOAAJ, iOJPEFJHEJM);
			int nAMCNIHPEPF = FKMFKJHEBJL.LHLJLJLLGLG(LKALAAJENMF.BJHIGAPDGBP, iOJPEFJHEJM);
			PNBMFHKKNFO(nAMCNIHPEPF, gGGCGFDHIEN, GNCHFNJNEJA);
		}
	}

	public void KDBACIGEHAH(bool JMIBAFKJDJF)
	{
		if (!(HJEDHMDICDI & JMIBAFKJDJF))
		{
			EPMNFFJHIFE?.gameObject?.SetActive(JMIBAFKJDJF);
		}
	}

	private void BHLOFKFIMCO()
	{
		OECDBJNPFKO = PPGCNGPECMC.Normal;
		Transform transform = KLIMFAKGIAJ.transform;
		transform.DOKill();
		transform.localScale = Vector3.one;
		base.transform.DOKill();
		base.transform.localScale = Vector3.one;
		if (PJNEOMIAOBP)
		{
			NGKAJCDAJBN.localPosition = OKDGOALJIMJ;
		}
	}

	public void OMLNKICEMJG(GEDOJPFMCMG EFKLPICPEEE, bool GJNONNLBMBE = false)
	{
		MDPHNIIDJPP(EFKLPICPEEE, GJNONNLBMBE);
	}

	private void MPHPIJPJKJG()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(OKADCKGBFCK.IEBJBCIMBDM) is GEDOJPFMCMG eFKLPICPEEE)
		{
			MDPHNIIDJPP(eFKLPICPEEE, GJNONNLBMBE: true);
		}
	}

	public void NGKJEMABOHC(bool OAEDLIIFILP = true, ulong EONJDPHIHJB = 0uL, bool MNDODCKGNKI = false)
	{
		if (ONNAJCKPGAC != null)
		{
			ONNAJCKPGAC.OFCHJEBIIKP();
			ONNAJCKPGAC = null;
		}
		int num = 0;
		if (OAEDLIIFILP)
		{
			num++;
		}
		else
		{
			if (EONJDPHIHJB != 0L)
			{
				num++;
			}
			if (MNDODCKGNKI)
			{
				num++;
			}
		}
		if (num > PMJBIMLEAEP.Count)
		{
			for (int i = PMJBIMLEAEP.Count; i < num; i++)
			{
				PMJBIMLEAEP.Add(FDFBHLODCHI());
			}
		}
		else if (num < PMJBIMLEAEP.Count)
		{
			for (int j = num; j < PMJBIMLEAEP.Count; j++)
			{
				PMJBIMLEAEP.get_Item(j)?.FPNPPHIPMGF(IMBDBDFDNLH: false);
				Singleton<JKKJNAHBGNJ>.Instance.PGPOCHKNHLD(PMJBIMLEAEP.get_Item(j));
				PMJBIMLEAEP.RemoveAt(j);
			}
		}
		num = 0;
		string text = null;
		if (OAEDLIIFILP)
		{
			text = HOMJKCMHFCE.OEFJKLGKDEC(80352);
			PMJBIMLEAEP.get_Item(num).FJCKNDEFDKB(text);
		}
		else
		{
			if (EONJDPHIHJB != 0L)
			{
				text = ((((EONJDPHIHJB >> 27) & 1) != 1 || ((EONJDPHIHJB >> 36) & 1) != 1) ? HOMJKCMHFCE.OEFJKLGKDEC(80233) : HOMJKCMHFCE.OEFJKLGKDEC(80232));
				PMJBIMLEAEP.get_Item(num).FJCKNDEFDKB(text);
				num++;
			}
			if (MNDODCKGNKI)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(80236);
				PMJBIMLEAEP.get_Item(num).FJCKNDEFDKB(text, EMCJAECHMIJ.Drawback);
			}
		}
		DFGJHPODBEL(ECACABAAFDJ: true);
		DBAIJEIPJBE = true;
	}

	public void JHKBBAOEMDB(bool JLDANEKNAAH)
	{
		gameObject.SetActive(JLDANEKNAAH);
	}

	public void NBNMMOFBCDB()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 0);
	}

	public void IPAEBGPDJMH(float ADJPNLHAAGF)
	{
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, ADJPNLHAAGF);
	}

	public void JJDEONJJAPM(int DFEOLOMNKLF)
	{
		state = PJMEFLLGFDF.kNormal;
		KMDHINMCGBO = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		AFENFIECNCO = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
		int num = ELGKMKMIMJE(MMDIIHDOALH: false);
		IPAEBGPDJMH((float)DFEOLOMNKLF * 1f / (float)num);
		AIHKJJGBPKA(OKADCKGBFCK);
		OFIPJGGIFPL(JMIBAFKJDJF: false);
		AKAOCLMNGLG();
		FCGELMGFFOJ();
		MMGKDANJJIE();
		MPHPIJPJKJG();
	}

	public bool KBHNNINKJLI()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ == 10001)
		{
			return false;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 0)
		{
			return false;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 2)
		{
			return true;
		}
		if (DOIAAKIFOEE.BMMABFOLLPO == 1)
		{
			if (OKADCKGBFCK != null && OKADCKGBFCK.HPMLIOLJFFH != StageSide.Player2)
			{
				return OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player3;
			}
			return true;
		}
		return false;
	}

	private void PLHNKFNDFEF(int MBMCKFJEKAF)
	{
		LKHGPECLIHD = FKMFKJHEBJL.IPPGDILDPGC(MBMCKFJEKAF);
	}

	public void DEGHKIPLCEH(bool EANBKAMAOAJ = false)
	{
		if (!JOOAAHEJFBL || DBBGFAOEPIL.MKDCCIFBIGJ() <= 0)
		{
			return;
		}
		MNMAHCPEILI.gameObject.SetActive(value: true);
		int num = DBBGFAOEPIL.AHIHKMIMBLO();
		string iPNFNHOJNCN = DBBGFAOEPIL.DGELPIOAEFO();
		for (int i = 0; i < PDKPGOIGJNG.Count; i++)
		{
			OICEEAPNEFF oICEEAPNEFF = PDKPGOIGJNG.get_Item(i);
			oICEEAPNEFF.FBENHIABNON(iPNFNHOJNCN);
			if (i < num)
			{
				oICEEAPNEFF.LJCPCLAHIHL();
			}
			else if (EANBKAMAOAJ)
			{
				oICEEAPNEFF.IMIJOLCPFLM();
			}
			else
			{
				oICEEAPNEFF.DJOHALDIEHA();
			}
		}
	}

	public void DCMGKDEFJBN()
	{
		if (EKIPLJCOAKF)
		{
			EKIPLJCOAKF = false;
			CBKOANFPNHI(FMDHHEJLPML: false);
		}
		GONMDIAFIKN();
	}

	public void OBNKPJEOBEJ(long IHCHOJFOAAJ, AMOLJFDNBBA HCPOADIFHII)
	{
		Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(ELAGMPENKJM, (int)IHCHOJFOAAJ, HCPOADIFHII);
	}

	[CompilerGenerated]
	private void FNNGDPKGDEE(object NAPOICNDPCB)
	{
		if (DBAIJEIPJBE)
		{
			return;
		}
		ONNAJCKPGAC = null;
		DFGJHPODBEL(ECACABAAFDJ: true);
		if (PMJBIMLEAEP.Count == 0)
		{
			return;
		}
		foreach (HLIHDKEAEEM item in PMJBIMLEAEP)
		{
			item?.FPNPPHIPMGF(IMBDBDFDNLH: false);
			Singleton<JKKJNAHBGNJ>.Instance.PGPOCHKNHLD(item);
		}
		PMJBIMLEAEP.Clear();
	}

	private void DFGJHPODBEL(bool ECACABAAFDJ)
	{
		if (IDGLHNGAGNC == ECACABAAFDJ)
		{
			return;
		}
		foreach (HLIHDKEAEEM item in PMJBIMLEAEP)
		{
			item?.JHKBBAOEMDB(ECACABAAFDJ);
		}
		IDGLHNGAGNC = ECACABAAFDJ;
	}

	public void FFGOEJLGDEL(int LNMBPJHDCHD)
	{
		if (PJJJIAKGBGC.Count == 0 || LNMBPJHDCHD == 0)
		{
			return;
		}
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.SpecialEnergy);
		int b = num + LNMBPJHDCHD;
		int num2 = Mathf.Min(num, b);
		int num3 = Mathf.Max(num, b);
		for (int i = 0; i < PJJJIAKGBGC.Count; i++)
		{
			if (i >= num2 && i < num3)
			{
				PJJJIAKGBGC.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
				PJJJIAKGBGC.get_Item(i).EMAMIKJJPKD();
				continue;
			}
			PJJJIAKGBGC.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
			if (num > i)
			{
				PJJJIAKGBGC.get_Item(i).LJCPCLAHIHL();
			}
			else
			{
				PJJJIAKGBGC.get_Item(i).IMIJOLCPFLM();
			}
		}
	}

	private bool HHIBBDKANPC(int AIOGOLEAILG)
	{
		if (AIOGOLEAILG > LKPKEOCIFAI.NFHGNKKDPII.FMGOFMJGNCL)
		{
			return false;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.MCDPOOHIEMG() && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2)
		{
			return true;
		}
		if (OKADCKGBFCK.HPMLIOLJFFH != StageSide.Player1 && (OKADCKGBFCK.LCJGEJKPIFD == null || !OKADCKGBFCK.LCJGEJKPIFD.IJFDFJNFCHH))
		{
			if (OKADCKGBFCK.HHKDFLPHHAJ != null)
			{
				return OKADCKGBFCK.HHKDFLPHHAJ.HDLDOEDBAOM;
			}
			return false;
		}
		return true;
	}

	private void PJPANBCPEFE(int MOOIAKONNFG)
	{
		MOOIAKONNFG = Mathf.Max(MOOIAKONNFG - 2, 0);
		string text = JCDJGMKHCPD.GKEEINIMGEP(MOOIAKONNFG);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
		string text2 = JCDJGMKHCPD.GKEEINIMGEP(MOOIAKONNFG + 1);
		ColorUtility.TryParseHtmlString("#" + text2, out var color2);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.JHCPAAEKPLL, color2);
	}

	public bool AIPEKNCNEKB()
	{
		if (GECPGOJFPIA.gameObject.activeSelf && KMDHINMCGBO > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
		{
			int mOOIAKONNFG = Mathf.CeilToInt(AGECLPLPMHI(KMDHINMCGBO, OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp)));
			PJPANBCPEFE(mOOIAKONNFG);
			return true;
		}
		return false;
	}

	private void JGPOHIHEIPP(Transform OFMMBJAKPIN, bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			Vector3 localScale = OFMMBJAKPIN.localScale;
			if (localScale.x > 0f)
			{
				localScale.z = localScale.x;
			}
			localScale.x = 0f;
			OFMMBJAKPIN.localScale = localScale;
		}
		else
		{
			Vector3 localScale2 = OFMMBJAKPIN.localScale;
			localScale2.x = localScale2.z;
			OFMMBJAKPIN.localScale = localScale2;
		}
	}

	public void BABHCHOKBGI()
	{
	}

	private void EFNAOBDHBBO(int LKGPDHDLFOG)
	{
		try
		{
			int pCCDFGIPOCB = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.WillValue);
			int nDLMLAFKFII = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
			MJKMGPHLLMF(pCCDFGIPOCB, nDLMLAFKFII, GMFHBPGCDKC: true, LKGPDHDLFOG);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"调用的接口有异常 !! : /n {arg}");
		}
	}

	private void BMCGJDOPACL(string IADPPFAFLEM, int JJDBINEHHEK, uint IHCHOJFOAAJ)
	{
		if (FMFMDCJPIPE == null || string.IsNullOrEmpty(IADPPFAFLEM))
		{
			return;
		}
		string[] array = IADPPFAFLEM.Split(FOLNGIKNDAM.DLOCGCPIOLD)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && IHCHOJFOAAJ == uint.Parse(text))
			{
				FMFMDCJPIPE.sprite = APCFNMEIDEM.PBDECEBAPDE(ODPFLIDEAFC[JJDBINEHHEK - 1]);
				OEBAPHBKKLG.gameObject.SetActive(value: true);
				break;
			}
		}
	}

	private bool JLBDGAMFEBE()
	{
		if (OKADCKGBFCK.LADOMFNPHAO)
		{
			return true;
		}
		return false;
	}

	public void LFNHCJDBFNC(Material OLMDOLGNCOL, float ININKAHFCEO)
	{
		if (KPKPFICGJAI != null && KPKPFICGJAI.active && KPKPFICGJAI.IsPlaying())
		{
			CAGNOKPFPAH(OLMDOLGNCOL, FOJGNLDHLAA.Result, 0f);
			ODFNNBFFBBF = DPHOJAAHEJL(IFJKBLPNOPK, FOJGNLDHLAA.Result);
			KPKPFICGJAI.Kill();
			if (ININKAHFCEO <= 0f)
			{
				GCMJIICMOOP(OLMDOLGNCOL, FOJGNLDHLAA.Normal);
			}
			KKAOKOIPNEB(OLMDOLGNCOL, ININKAHFCEO, ODFNNBFFBBF);
		}
		else
		{
			ODFNNBFFBBF = 0f;
			KKAOKOIPNEB(OLMDOLGNCOL, ININKAHFCEO, ODFNNBFFBBF);
		}
	}

	public static float AGECLPLPMHI(int KOALGAPPHMK, float IMBDBDFDNLH)
	{
		float f = (float)KOALGAPPHMK / (float)LKPKEOCIFAI.NFHGNKKDPII.JCPAMOEJMDB;
		return IMBDBDFDNLH * (float)Mathf.CeilToInt(f);
	}

	private void KHBILKIONNM(int ODLGJBEFNKN, int MMOOFMKFLBC)
	{
		int num = ODLGJBEFNKN;
		int num2 = MMOOFMKFLBC;
		if (ODLGJBEFNKN > MMOOFMKFLBC)
		{
			num = MMOOFMKFLBC;
			num2 = ODLGJBEFNKN;
		}
		for (int i = 0; i < ICHFBFJICDE; i++)
		{
			if (i >= num && i < num2 && PDKPGOIGJNG.Count > i)
			{
				PDKPGOIGJNG.get_Item(i).DJOHALDIEHA();
			}
		}
	}

	public void DHBIHKIPFEM()
	{
		APJPANIDPGH.gameObject.SetActive(value: false);
	}

	public void LFFLEMFEEBM(List<int> JBCELGIHLDJ = null, List<int> JFNKIECOFIL = null)
	{
		NGBDIAILFMJ(JBCELGIHLDJ, JFNKIECOFIL);
		FCGELMGFFOJ();
	}

	public void ECDABNCMNAP(BHJKFCLIGPC FHAEJGELBFD, KNLFOJIAFEI GJDBMFBMHBB, LGKCHFJHBCM PLDNADKNAIA, bool NKGGHPAMPLD)
	{
		if (GJDBMFBMHBB == null)
		{
			return;
		}
		int num = 0;
		if (FHAEJGELBFD.COAMAIOBFOD.TryGetValue(GJDBMFBMHBB.GPNEDNDNELJ, out var value) && value.TryGetValue(DevelopProperty.Hp, out var value2))
		{
			foreach (OFIPFCGNFJP item in value2)
			{
				if (item.IHGKODKFHHO != null && GJDBMFBMHBB.GPNEDNDNELJ == item.GPNEDNDNELJ)
				{
					long bJHIGAPDGBP = item.IHGKODKFHHO.GFOOCHEGJGC;
					GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP);
					if (gEDOJPFMCMG != null && gEDOJPFMCMG.KHJNDMJFLDB)
					{
						num += item.JCCIOMCKNOH;
					}
				}
			}
		}
		int num2 = GJDBMFBMHBB.FNLEFMLEHNK - num;
		state = PJMEFLLGFDF.kPreviewDamage;
		int num3 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num4 = ELGKMKMIMJE(MMDIIHDOALH: false);
		int num5 = num2 - OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		float num6 = (float)(num3 + num5) * 1f / (float)num4;
		num6 = ((num6 < 0f) ? 0f : num6);
		float iMBDBDFDNLH = (float)num3 * 1f / (float)num4 - num6;
		if (num5 != 0)
		{
			GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Light);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Light, iMBDBDFDNLH);
		}
		int num7 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		bool flag = false;
		if (num3 > num7 || (flag = GECPGOJFPIA.gameObject.activeSelf && num7 > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ))
		{
			FLIPKFAJBCO.text = $"{Math.Floor((float)num3 * 1f / (float)num7 * 100f)}%";
			if (num3 + num5 < num7 && !flag)
			{
				JLFPKLFNOOD.text = "";
			}
			else
			{
				JLFPKLFNOOD.text = $"{Math.Floor((float)(num3 + num5) * 1f / (float)num7 * 100f)}%";
			}
			if (flag)
			{
				int num8 = Mathf.CeilToInt(AGECLPLPMHI(math.max(ELGKMKMIMJE(), KMDHINMCGBO), num6));
				if (num8 <= 1)
				{
					HGMLACJMEFG.text = "";
				}
				else
				{
					HGMLACJMEFG.text = "x" + num8;
				}
			}
			else
			{
				HGMLACJMEFG.text = "";
			}
			DIDHLBEMNGA.NPLHKJDDACM(DMNAMKFFNAF);
			if (HGMLACJMEFG.text != NCFKJLMPPHM.text)
			{
				GECPGOJFPIA.NPLHKJDDACM(DMNAMKFFNAF);
			}
			EGEEAGFNIPP.gameObject.SetActive(value: true);
			if (flag)
			{
				int num9 = ELGKMKMIMJE();
				if (num9 < OKADCKGBFCK.BOLNHJPCGLC)
				{
					CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
				}
				else
				{
					CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, (float)OKADCKGBFCK.BOLNHJPCGLC / (float)num9 - 1f);
				}
			}
			else if (num6 > 1f)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
			}
			else
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, Mathf.Max(num6 - 1f, 0f));
			}
		}
		OFIPJGGIFPL(num6 <= 0f);
		if (!NKGGHPAMPLD)
		{
			IFDEGCAAJFL(FHAEJGELBFD, PLDNADKNAIA);
		}
	}

	private void BIJGBIJLOMO()
	{
		foreach (MHDAHALFPGA item in DHFEABEEDLP)
		{
			item.MHEEICBDOEE();
		}
		DHFEABEEDLP.Clear();
	}

	private void CFFHDLJCBPA()
	{
		bool flag = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxSpecialEnergy) > 0 && HCLNBMPMJLA();
		bool flag2 = MMCKINNDHKN != 0;
		HALCJCOILJA.KJKHOEOBEPE(flag | flag2);
	}

	private void OnDestroy()
	{
		NBCNBPCKDOP.Clear();
		foreach (BPDDOIONLBF item in NBOJGIMDCIH)
		{
			item.NIJCKENBIHJ();
		}
		NBOJGIMDCIH.Clear();
		CHPAIICCAID.Clear();
		IAECHIELHGP.Clear();
		if (ONNAJCKPGAC != null)
		{
			ONNAJCKPGAC.OFCHJEBIIKP();
			ONNAJCKPGAC = null;
		}
		foreach (OICEEAPNEFF item2 in PDKPGOIGJNG)
		{
			item2.NIJCKENBIHJ();
		}
		PDKPGOIGJNG.Clear();
		if (ACOBHJDKMKO != null)
		{
			ACOBHJDKMKO.NIJCKENBIHJ();
			ACOBHJDKMKO = null;
		}
		foreach (OPGGNLMLNGO item3 in AOOJMKCEFNM)
		{
			item3.NIJCKENBIHJ();
		}
		AOOJMKCEFNM.Clear();
		EHCAKDAKBJG = null;
		BIJGBIJLOMO();
		AILDEJCHBDP();
		if (NKDGEHGECCP != null)
		{
			NKDGEHGECCP.Clear();
		}
		if (FODALHGEJDA != null)
		{
			UnityEngine.Object.Destroy(FODALHGEJDA);
		}
		NLDKHCCBLFI = false;
		IFJKBLPNOPK = null;
		FLAKABEIHBB = null;
		GIHOKBIOGIP = null;
		DBAIJEIPJBE = false;
		EIKLDCDPLAG.Clear();
		foreach (HLIHDKEAEEM item4 in PMJBIMLEAEP)
		{
			item4?.GCOIBHGFMOC();
		}
		PMJBIMLEAEP.Clear();
	}

	public void IEOBEFGLKCB(float NLEPJEHDPIN)
	{
		FPCGJBLOKLC = NLEPJEHDPIN;
	}

	private void LNJEBBOOMLN(ref Tweener EMGHKJGHGNK, Material OLMDOLGNCOL, GameObject PJIBLJBPEAO, float ININKAHFCEO, float CCDKLNJCLGA)
	{
		DFAHAIOOMCP CS_0024_003C_003E8__locals19 = new DFAHAIOOMCP();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals19.finalValue = ININKAHFCEO;
		CS_0024_003C_003E8__locals19.go = PJIBLJBPEAO;
		float num = LADJCICKOEG(CS_0024_003C_003E8__locals19.bar, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Normal));
		if ((double)Mathf.Abs(CS_0024_003C_003E8__locals19.finalValue - num) < 1E-05)
		{
			return;
		}
		float num2 = Mathf.Abs(CS_0024_003C_003E8__locals19.finalValue - num + CCDKLNJCLGA) * (100f / (float)m_FillSpeed);
		if (num2 < 0.2f)
		{
			num2 *= 4f;
		}
		CAGNOKPFPAH(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Normal, CS_0024_003C_003E8__locals19.finalValue);
		GCMJIICMOOP(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Result);
		CS_0024_003C_003E8__locals19.changeValue = 0f - (num - CS_0024_003C_003E8__locals19.finalValue + CCDKLNJCLGA);
		EMGHKJGHGNK = DOTween.To(() => CS_0024_003C_003E8__locals19.changeValue, (float x) =>
		{
			CS_0024_003C_003E8__locals19._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Result, x);
		}, 0f, num2).SetEase(m_Anim);
		EMGHKJGHGNK.Play();
		EMGHKJGHGNK.OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals19.finalValue == 0f)
			{
				CS_0024_003C_003E8__locals19.go.SetActive(value: false);
			}
			CS_0024_003C_003E8__locals19._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Normal);
		});
	}

	public void HLLMIOFIBHF(bool JLDANEKNAAH, uint KFHKDLHKMLC, uint JFDBEBMJNEE)
	{
		JAGHCEAFOKA.KJKHOEOBEPE(JLDANEKNAAH);
		if (JLDANEKNAAH)
		{
			NLMPBNPEMJL dataById = LKPKEOCIFAI.AECDJNKGGLH.GetDataById(KFHKDLHKMLC);
			if (dataById != null)
			{
				BJMCLNDKKOC.sprite = APCFNMEIDEM.HJOOAFGFCGB(dataById.GPCAEFFCAME);
				DEFNLBGIHPA.sprite = BJMENJHCOMK.NLMHPCCAKII(JFDBEBMJNEE);
			}
		}
	}

	private void JBLFINNBDHM(List<FPJOLKOMCBK> DDAPOIOBLPI)
	{
		if (ALHKDBDELBM.Count == 0)
		{
			foreach (FPJOLKOMCBK item in DDAPOIOBLPI)
			{
				ALHKDBDELBM.Add(new MBLPIKGJDIM(item.MCECGOJNAPA, item, 1));
			}
		}
		else
		{
			List<FPJOLKOMCBK> list = global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.BPNNBLKPKGL();
			foreach (FPJOLKOMCBK item2 in DDAPOIOBLPI)
			{
				bool flag = false;
				foreach (MBLPIKGJDIM item3 in ALHKDBDELBM)
				{
					if (item2.MCECGOJNAPA == item3.MCECGOJNAPA)
					{
						flag = true;
						item3.Update(0, item2);
					}
				}
				if (!flag)
				{
					list.Add(item2);
				}
			}
			foreach (FPJOLKOMCBK item4 in list)
			{
				ALHKDBDELBM.Add(new MBLPIKGJDIM(item4.MCECGOJNAPA, item4, 1));
			}
			foreach (MBLPIKGJDIM item5 in ALHKDBDELBM)
			{
				bool flag2 = false;
				foreach (FPJOLKOMCBK item6 in DDAPOIOBLPI)
				{
					if (item6.MCECGOJNAPA == item5.MCECGOJNAPA)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					item5.Update(2);
				}
			}
			global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.ReleaseGlobal(list);
		}
		for (int num = ALHKDBDELBM.Count - 1; num >= 0; num--)
		{
			MBLPIKGJDIM mBLPIKGJDIM = ALHKDBDELBM.get_Item(num);
			if (mBLPIKGJDIM == null || mBLPIKGJDIM.MDOEPDEILIN == null || mBLPIKGJDIM.MDOEPDEILIN.KGHCBLOMOJM == null)
			{
				ALHKDBDELBM.RemoveAt(num);
			}
		}
		ALHKDBDELBM.Sort(EECOMKIEFDJ);
	}

	private void PFIAOLDJLAP(int NBDFPGJJKDD, int LCHFINGILBK = 0, int KOALGAPPHMK = 0)
	{
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(LCHFINGILBK, KOALGAPPHMK);
		CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		KEGBONGPBCH.gameObject.SetActive(LCHFINGILBK != 0);
		GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Normal);
		iMBDBDFDNLH = JCDJGMKHCPD.EAMKFKPCEBC(NBDFPGJJKDD, LCHFINGILBK, KOALGAPPHMK);
		CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		AJFMMDPNOHC.gameObject.SetActive(LCHFINGILBK != 0);
	}

	private void NCBICJMNJAM()
	{
		NBCNBPCKDOP.Clear();
		int num = 0;
		for (int i = 0; i < ALHKDBDELBM.Count; i++)
		{
			MBLPIKGJDIM mBLPIKGJDIM = ALHKDBDELBM.get_Item(i);
			if (mBLPIKGJDIM.LHDBHFGNLEJ != 2 && num < BNGMAKOMKFF.MGJINJMKOOC)
			{
				BPDDOIONLBF bPDDOIONLBF;
				if (NBOJGIMDCIH.Count > i)
				{
					bPDDOIONLBF = NBOJGIMDCIH.get_Item(i);
				}
				else
				{
					bPDDOIONLBF = new BPDDOIONLBF(PEDMEPMEKOO);
					NBOJGIMDCIH.Add(bPDDOIONLBF);
				}
				bPDDOIONLBF.Update(mBLPIKGJDIM.MDOEPDEILIN);
				if (!NBCNBPCKDOP.ContainsKey(mBLPIKGJDIM.MCECGOJNAPA))
				{
					NBCNBPCKDOP.Add(mBLPIKGJDIM.MCECGOJNAPA, 0);
				}
				if (mBLPIKGJDIM.LHDBHFGNLEJ == 1)
				{
					bPDDOIONLBF.CNOFNEEHNGM();
				}
				num++;
			}
		}
		for (int j = num; j < NBOJGIMDCIH.Count; j++)
		{
			NBOJGIMDCIH.get_Item(j).FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		if (!AMFOGCOALCN)
		{
			float num = 1f;
			CCAHMIICPIF = Vector3.one * num;
		}
		else
		{
			float num = KOBJHPCPKOI(NKAPEHMHMDB);
			CCAHMIICPIF = Vector3.one * num;
		}
	}

	public void JADHGNPGCKM()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 2);
	}

	public static float GEPOBCMIOFA(int KOALGAPPHMK, float IMBDBDFDNLH)
	{
		float f = (float)KOALGAPPHMK / (float)LKPKEOCIFAI.NFHGNKKDPII.JCPAMOEJMDB;
		return IMBDBDFDNLH / (float)Mathf.CeilToInt(f);
	}

	private void CMFGABDOHOA(int MBMCKFJEKAF)
	{
		LKHGPECLIHD.Clear();
		CICBDNJLIBA.LCKBDCGFPHC(MBMCKFJEKAF, LKHGPECLIHD);
	}

	private void CINDLBPKALH(Image AMMGPBPEEFC, Text AKCDOLOKKFN, int EKBAKPPKAOJ, AMOLJFDNBBA PPCJNFGKMDB)
	{
		AMMGPBPEEFC.sprite = APCFNMEIDEM.HJOOAFGFCGB(PPCJNFGKMDB.HKFOHPNEGBK);
		AKCDOLOKKFN.text = $"{EKBAKPPKAOJ}%";
		string text = PPCJNFGKMDB.PGNBLOOGMGJ(EKBAKPPKAOJ);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		AMMGPBPEEFC.color = color;
		AKCDOLOKKFN.color = color;
	}

	public void CINDLBPKALH(FPJOLKOMCBK OCHPJOOGPJG)
	{
		AMOLJFDNBBA aMOLJFDNBBA = OCHPJOOGPJG?.KGHCBLOMOJM;
		if (aMOLJFDNBBA == null)
		{
			AKIINFKBPGG();
			return;
		}
		DOCLALIDMIH.gameObject.SetActive(value: true);
		CINDLBPKALH(LOAKIEHAJHO, PMNMCGENPNB, OCHPJOOGPJG.NGPABPFGPOL, aMOLJFDNBBA);
		LIPHLPMMFEG(0);
	}

	public void BGFFDFOGOMN(float IMBDBDFDNLH)
	{
	}

	private bool IAIHHOJAILM()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.DKOAFMOOAJI?.FCEHIPINJJN(EPOIPEKHEGM) is HCMEGELGGDA hCMEGELGGDA)
		{
			return hCMEGELGGDA.HDLNAJKJCCN;
		}
		return false;
	}

	private void OEBACFCGMDK()
	{
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Normal);
		GCMJIICMOOP(JABIMCAAJFF, FOJGNLDHLAA.Normal);
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num2 = ELGKMKMIMJE(MMDIIHDOALH: false);
		float iMBDBDFDNLH = (float)num * 1f / (float)num2;
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		OENJGOMDGGL(OKADCKGBFCK.HPMLIOLJFFH, "");
	}

	public void MGENFCLAJHM(BPDDOIONLBF MIHCNICDGBM, FPJOLKOMCBK HCPOADIFHII, int JFDBEBMJNEE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xFB*/;
	}

	public float PEJJBDAHLHH(BDMBBEEBBJP EIPIMJNNHOG, int PEKLGBHAABD)
	{
		OMCGNPHNLIK(EIPIMJNNHOG);
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num2 = ELGKMKMIMJE();
		num = ((num > num2) ? num2 : num);
		float num3 = Mathf.Min((float)(num - PEKLGBHAABD) * 1f / (float)num2, 1f);
		num3 = ((num3 < 0f) ? 0f : num3);
		float iMBDBDFDNLH = (float)num * 1f / (float)num2 - num3;
		if (PEKLGBHAABD != 0)
		{
			GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Light);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Light, iMBDBDFDNLH);
		}
		OFIPJGGIFPL(num3 <= 0f);
		MFOLBPDJDLF.gameObject.SetActive(value: false);
		FCOOJJACBKH.gameObject.SetActive(value: false);
		return num3;
	}

	public void FJKICOACDHB()
	{
		if (!(OKADCKGBFCK is AGMPMJJAINI) && Singleton<OGNDAJIEOHA>.Instance != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null)
		{
			FPNPPHIPMGF(JLDANEKNAAH: false);
		}
	}

	private int GCCCOMFEONA(int KOALGAPPHMK, int FHIAAGBIFOL = 0)
	{
		if (FHIAAGBIFOL == 0)
		{
			FHIAAGBIFOL = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		}
		return Mathf.Max(KOALGAPPHMK, FHIAAGBIFOL);
	}

	public void EPFAEMCGILG(EEBMLCMEKLA IFLOJFMHGPO)
	{
		switch (IFLOJFMHGPO)
		{
		case EEBMLCMEKLA.ShowEnemyCri:
			EDGKFDNFLDK.sprite = APCFNMEIDEM.OOIALDOLBOF(OMDMFANBOJB);
			break;
		case EEBMLCMEKLA.KillTarget:
			EDGKFDNFLDK.sprite = APCFNMEIDEM.OOIALDOLBOF(EJLANKCCCCA);
			break;
		case EEBMLCMEKLA.DefendTarget:
			EDGKFDNFLDK.sprite = APCFNMEIDEM.OOIALDOLBOF(BNODMGADEFA);
			break;
		case EEBMLCMEKLA.None:
			break;
		}
	}

	public void DFCKMKBPJIJ(uint IHCHOJFOAAJ)
	{
		if (OEBAPHBKKLG != null && OEBAPHBKKLG.gameObject != null)
		{
			OEBAPHBKKLG.gameObject.SetActive(value: false);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB != null && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB == 20 && IHCHOJFOAAJ != 0)
		{
			OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
			if (dataById.JBHBOPPCCAK.Count != 0 && !(OEBAPHBKKLG == null))
			{
				KHBOOABEOGJ dataById2 = LKPKEOCIFAI.OPLCJNEJGDI.GetDataById(dataById.JBHBOPPCCAK[0]);
				OEBAPHBKKLG.gameObject.SetActive(value: true);
				BMCGJDOPACL(dataById2.CEOICIIJGNG, 1, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.FGJPLGAPHDM, 2, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.ANFBEELJJLL, 3, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.JIDIPGMLNNM, 4, IHCHOJFOAAJ);
				BMCGJDOPACL(dataById2.LBAMLKGMGGD, 5, IHCHOJFOAAJ);
			}
		}
	}

	private void FLDOHCHBAJP(Material OLMDOLGNCOL, HCEOKBFIEBH EHOBLPENNHP)
	{
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Normal));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Boss));
		JCDJGMKHCPD.HDKIFICMIKD(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(HCEOKBFIEBH.Difficult));
		JCDJGMKHCPD.NJKFMGEGGHO(OLMDOLGNCOL, JCDJGMKHCPD.FPLMOBNONGG.get_Item(EHOBLPENNHP));
	}

	private void HAPANOACOLD()
	{
		DOTween.Pause(PIACKBKCHDA);
		DOTween.Pause(OCEJHNKAIFA);
	}

	public void KBGKIGBJNBA(Material OLMDOLGNCOL, float ININKAHFCEO)
	{
		CCJKDKFMLCE CS_0024_003C_003E8__locals11 = new CCJKDKFMLCE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.bar = OLMDOLGNCOL;
		float num = DPHOJAAHEJL(CS_0024_003C_003E8__locals11.bar, FOJGNLDHLAA.Normal);
		float duration = Mathf.Abs(ININKAHFCEO - num) * (100f / (float)m_FillSpeed);
		GCMJIICMOOP(CS_0024_003C_003E8__locals11.bar, FOJGNLDHLAA.Result);
		CAGNOKPFPAH(CS_0024_003C_003E8__locals11.bar, FOJGNLDHLAA.Normal, ININKAHFCEO);
		CS_0024_003C_003E8__locals11.changeValue = num - ININKAHFCEO;
		TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals11.changeValue, (float x) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals11.bar, FOJGNLDHLAA.Result, x);
		}, 0f, duration).SetEase(Ease.Linear);
		t.OnComplete(() =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.GCMJIICMOOP(CS_0024_003C_003E8__locals11.bar, FOJGNLDHLAA.Normal);
		});
		t.Play();
	}

	public void MMGKDANJJIE(bool GGOAIPJMOHC = false)
	{
		int count = MPIJMJPPAIG.Count;
		FCOOJJACBKH.gameObject.SetActive(count != 0 && KBHNNINKJLI());
		GMBBCNOGNDH.Clear();
		if (DHFEABEEDLP.Count > count)
		{
			for (int i = count; i < DHFEABEEDLP.Count; i++)
			{
				DHFEABEEDLP.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			BEJGFBAPNED CS_0024_003C_003E8__locals25 = new BEJGFBAPNED();
			CS_0024_003C_003E8__locals25._003C_003E4__this = this;
			if (DHFEABEEDLP.Count == j)
			{
				MHDAHALFPGA mHDAHALFPGA = new MHDAHALFPGA(FCOOJJACBKH);
				mHDAHALFPGA.FPNPPHIPMGF(JLDANEKNAAH: false);
				DHFEABEEDLP.Add(mHDAHALFPGA);
			}
			CS_0024_003C_003E8__locals25.elementTag = default;
			if (j < OOHHBOOEFGD.Count)
			{
				CS_0024_003C_003E8__locals25.elementTag = OOHHBOOEFGD.get_Item(j);
			}
			else if (j - OOHHBOOEFGD.Count < LKMAFBGNCGK.Count)
			{
				CS_0024_003C_003E8__locals25.elementTag = LKMAFBGNCGK.get_Item(j - OOHHBOOEFGD.Count);
			}
			CS_0024_003C_003E8__locals25.curBattleObjBuff = DHFEABEEDLP.get_Item(j);
			if (MPIJMJPPAIG.TryGetValue(CS_0024_003C_003E8__locals25.elementTag, out CS_0024_003C_003E8__locals25.elementType))
			{
				if (GGOAIPJMOHC)
				{
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(j, (object o) =>
					{
						CS_0024_003C_003E8__locals25.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
						CS_0024_003C_003E8__locals25.curBattleObjBuff.LLLJADMLHMO(() =>
						{
							CS_0024_003C_003E8__locals25.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals25.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals25.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals25.elementType, CS_0024_003C_003E8__locals25._003C_003E4__this.OKADCKGBFCK.JNNLNPJEGON(CS_0024_003C_003E8__locals25.elementTag));
						});
					});
				}
				else
				{
					CS_0024_003C_003E8__locals25.curBattleObjBuff.PKBKGFGNFBL(CS_0024_003C_003E8__locals25.elementTag.BJHIGAPDGBP, CS_0024_003C_003E8__locals25.elementTag.DLGPCKOHPFI, CS_0024_003C_003E8__locals25.elementType, OKADCKGBFCK.JNNLNPJEGON(CS_0024_003C_003E8__locals25.elementTag));
					CS_0024_003C_003E8__locals25.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: true);
				}
				if (!GMBBCNOGNDH.ContainsKey(CS_0024_003C_003E8__locals25.elementTag))
				{
					GMBBCNOGNDH.Add(CS_0024_003C_003E8__locals25.elementTag, CS_0024_003C_003E8__locals25.curBattleObjBuff);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals25.curBattleObjBuff.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
	}

	public void PBPLEAIEFNO(float MAFKGAEHAII, float IGKKMECGIKH, float BCILGMAAHAO)
	{
		int num = ELGKMKMIMJE(MMDIIHDOALH: false);
		float num2 = OKADCKGBFCK.GDINNFLFIBD;
		float num3 = OKADCKGBFCK.OEOOIJHDHDH;
		float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(num2, num);
		if (IGKKMECGIKH != 0f || BCILGMAAHAO != 0f)
		{
			float iMBDBDFDNLH2 = 0f;
			if (IGKKMECGIKH != 0f)
			{
				float num4 = JCDJGMKHCPD.IPBGANNMLMA(num2 - IGKKMECGIKH, num);
				iMBDBDFDNLH2 = JCDJGMKHCPD.IPBGANNMLMA(num2, num) - num4;
				if (Math.Abs(num3 - MAFKGAEHAII) > 0.001f)
				{
					float num5 = JCDJGMKHCPD.EAMKFKPCEBC(MAFKGAEHAII, num2 - IGKKMECGIKH, num);
					float num6 = JCDJGMKHCPD.EAMKFKPCEBC(num3, num2, num);
					float iMBDBDFDNLH3 = num6 - num5;
					GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Light);
					CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, num6);
					CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Light, iMBDBDFDNLH3);
					AJFMMDPNOHC.gameObject.SetActive(value: true);
				}
			}
			else if (BCILGMAAHAO != 0f)
			{
				float num7 = JCDJGMKHCPD.IPBGANNMLMA(num2 + BCILGMAAHAO, num);
				iMBDBDFDNLH2 = JCDJGMKHCPD.IPBGANNMLMA(num2, num) - num7;
				if (Math.Abs(num3 - MAFKGAEHAII) > 0.001f)
				{
					float num8 = JCDJGMKHCPD.EAMKFKPCEBC(MAFKGAEHAII, num2 + BCILGMAAHAO, num);
					float num9 = JCDJGMKHCPD.EAMKFKPCEBC(num3, num2, num);
					float iMBDBDFDNLH4 = num9 - num8;
					GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Light);
					CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, num9);
					CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Light, iMBDBDFDNLH4);
					AJFMMDPNOHC.gameObject.SetActive(value: true);
				}
			}
			GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Light);
			CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
			CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Light, iMBDBDFDNLH2);
			KEGBONGPBCH.gameObject.SetActive(value: true);
		}
		else if (num2 == 0f)
		{
			KEGBONGPBCH.gameObject.SetActive(value: false);
			AJFMMDPNOHC.gameObject.SetActive(value: false);
		}
	}

	public static float KOBJHPCPKOI(Camera NBKOHMKKJII)
	{
		float result = 1f;
		if (NBKOHMKKJII == null)
		{
			return result;
		}
		float num = Math.Abs(1.5f - NBKOHMKKJII.transform.position.y);
		if (num < 1f)
		{
			num = 1f;
		}
		result = 12f / num;
		if ((double)result > 1.1)
		{
			result = 1.1f;
		}
		else if ((double)result < 0.9)
		{
			result = 0.9f;
		}
		return result;
	}

	public void NGCPBMMGAKJ(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is IOPFGAFMMPO iOPFGAFMMPO)
		{
			uint num = LKPKEOCIFAI.KNKKICKJGDI.GetDataById(iOPFGAFMMPO.NNBEKCIJEKK).LIBLKGEACBI;
			BEFANNEEEME dataById = LKPKEOCIFAI.ICLIMAPLMGB.GetDataById(num);
			OEBAPHBKKLG.gameObject.SetActive(value: false);
			BMCGJDOPACL(dataById.CEOICIIJGNG, 1, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.FGJPLGAPHDM, 2, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.ANFBEELJJLL, 3, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.JIDIPGMLNNM, 4, IHCHOJFOAAJ);
			BMCGJDOPACL(dataById.LBAMLKGMGGD, 5, IHCHOJFOAAJ);
		}
	}

	public void CGANCIBEJML(bool JMIBAFKJDJF)
	{
		if (PIIBKCOIONI != JMIBAFKJDJF)
		{
			PIIBKCOIONI = JMIBAFKJDJF;
			if (JMIBAFKJDJF)
			{
				MKFKLGALEKF.alpha = 1f;
			}
			else
			{
				MKFKLGALEKF.alpha = 0f;
			}
		}
	}

	public void OFGMPCCEDLJ(BDMBBEEBBJP EIPIMJNNHOG, int MNMPFGBEPLO, int CDNPBBCEPAO = 0)
	{
		OMCGNPHNLIK(EIPIMJNNHOG, MNMPFGBEPLO);
		IGIBPICHNAN(MNMPFGBEPLO);
		if (CDNPBBCEPAO != 0)
		{
			EFNAOBDHBBO(CDNPBBCEPAO);
		}
	}

	public bool GIAJIIACKKG()
	{
		if (OKADCKGBFCK != null && OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxSpecialEnergy) > 0)
		{
			return HCLNBMPMJLA();
		}
		return false;
	}

	public void JDMBMDMMGIG()
	{
		if (PJJJIAKGBGC.Count == 0)
		{
			return;
		}
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.SpecialEnergy);
		for (int i = 0; i < PJJJIAKGBGC.Count; i++)
		{
			if (i < num)
			{
				PJJJIAKGBGC.get_Item(i).LJCPCLAHIHL();
			}
			else
			{
				PJJJIAKGBGC.get_Item(i).IMIJOLCPFLM();
			}
		}
	}

	[IteratorStateMachine(typeof(HJINFGOBMKO))]
	private IEnumerator JJGPAJOBOAO()
	{
		//yield-return decompiler failed: get_Current has no body
		return new HJINFGOBMKO(0)
		{
			_003C_003E4__this = this
		};
	}

	private void PGCALLHAHON()
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance?.DKOAFMOOAJI?.FCEHIPINJJN(EPOIPEKHEGM);
		if (gEDOJPFMCMG is HCMEGELGGDA { FIFJBHHOPBL: not null } hCMEGELGGDA)
		{
			if (MNMAHCPEILI == null)
			{
				ScrollListChild component = JCAEFIMHANC.GetComponent<ScrollListChild>();
				MNMAHCPEILI = UnityEngine.Object.Instantiate(component.childItem, JCAEFIMHANC);
				LuaBindingNew component2 = MNMAHCPEILI.GetComponent<LuaBindingNew>();
				HPGLJNPCEIH = component2.GMBACJEEACH<Transform>("mTran_DeepChild");
				HPGLJNPCEIH.gameObject.SetActive(value: false);
			}
			if (ACOBHJDKMKO == null)
			{
				ACOBHJDKMKO = new MBKIJMJLBMO();
			}
			JCAEFIMHANC.gameObject.SetActive(value: true);
			ACOBHJDKMKO.LPGHBBNLIFA(hCMEGELGGDA.FIFJBHHOPBL, gEDOJPFMCMG, HPGLJNPCEIH);
		}
	}

	public void CBKOANFPNHI(bool FMDHHEJLPML)
	{
		if (EKIPLJCOAKF)
		{
			return;
		}
		if (FODALHGEJDA == null)
		{
			FODALHGEJDA = UnityEngine.Object.Instantiate(DissolveMaterial);
		}
		FODALHGEJDA.SetFloat(JOHKBFMDKME, 0f);
		Graphic[] mKKCIKNJJNB;
		if (FMDHHEJLPML)
		{
			EKIPLJCOAKF = true;
			MKKCIKNJJNB = GetComponentsInChildren<Graphic>(includeInactive: true);
			if (NKDGEHGECCP == null)
			{
				NKDGEHGECCP = new Dictionary<Graphic, Material>(MKKCIKNJJNB.Length);
			}
			else
			{
				NKDGEHGECCP.Clear();
			}
			mKKCIKNJJNB = MKKCIKNJJNB;
			foreach (Graphic graphic in mKKCIKNJJNB)
			{
				if (graphic != null && graphic.gameObject.GetComponent<ParticleSystem>() == null)
				{
					NKDGEHGECCP.Add(graphic, graphic.material);
					graphic.material = FODALHGEJDA;
				}
			}
			NHMPPLPFFNO = 0;
			GameRoot.Instance.StartCoroutine(JJGPAJOBOAO());
			return;
		}
		mKKCIKNJJNB = GetComponentsInChildren<Graphic>();
		foreach (Graphic graphic2 in mKKCIKNJJNB)
		{
			if (graphic2 != null)
			{
				graphic2.material = null;
			}
		}
	}

	private void ADDBLGEHHCD(KNLFOJIAFEI GJDBMFBMHBB)
	{
		OFGOLGMIBEG fFEPINLCAOM = default;
		foreach (KeyValuePair<int, int> item in GJDBMFBMHBB.LCCPAGHHCHG)
		{
			List<int> list = new List<int>();
			CICBDNJLIBA.LCKBDCGFPHC(item.Value, list);
			foreach (int item2 in list)
			{
				fFEPINLCAOM.BJHIGAPDGBP = item2;
				fFEPINLCAOM.DLGPCKOHPFI = AMEELOFALDJ.Element;
				bool flag = false;
				foreach (MHDAHALFPGA item3 in DHFEABEEDLP)
				{
					if (item3.ELMGNMOCCHH(fFEPINLCAOM))
					{
						flag = true;
						break;
					}
				}
				foreach (MHDAHALFPGA item4 in ANDDBNPAIML)
				{
					if (item4.ELMGNMOCCHH(fFEPINLCAOM))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					MHDAHALFPGA mHDAHALFPGA = new MHDAHALFPGA(FCOOJJACBKH);
					mHDAHALFPGA.PKBKGFGNFBL(fFEPINLCAOM.BJHIGAPDGBP, fFEPINLCAOM.DLGPCKOHPFI, PNJBKICKDLH.Buff, 1);
					mHDAHALFPGA.FPNPPHIPMGF(JLDANEKNAAH: true);
					mHDAHALFPGA.PNBMFHKKNFO();
					ANDDBNPAIML.Add(mHDAHALFPGA);
				}
			}
		}
	}

	public void PBIAGAHNFNO()
	{
		CPGPPBBIJCG();
	}

	public void IFDEGCAAJFL(BHJKFCLIGPC PPGAIENCJIM, LGKCHFJHBCM PLDNADKNAIA)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(PPGAIENCJIM.DCMABPJDJHK);
		if (gEDOJPFMCMG != null && !OKADCKGBFCK.OCHJKPFNNCA && !FEIGEFKHBMM.KNHLHBEEDKK(gEDOJPFMCMG.HPMLIOLJFFH, OKADCKGBFCK.HPMLIOLJFFH))
		{
			PNBMFHKKNFO(PLDNADKNAIA.BGNGHDPGLFL, PLDNADKNAIA.HHCCPINIOMA, GNCHFNJNEJA: true);
		}
	}

	public void LJAJCGICJMH()
	{
	}

	public void CPGPPBBIJCG()
	{
		state = PJMEFLLGFDF.kPreviewDamage;
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		int num3 = -num;
		float num4 = Mathf.Clamp01((float)(num + num3) * 1f / (float)num2);
		float iMBDBDFDNLH = (float)num * 1f / (float)num2 - num4;
		if (num3 != 0)
		{
			GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Light);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Light, iMBDBDFDNLH);
		}
		int num5 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		if (num > num5 || (GECPGOJFPIA.gameObject.activeSelf && num5 > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ))
		{
			FLIPKFAJBCO.text = $"{Math.Floor((float)num * 1f / (float)num5 * 100f)}%";
			if (num + num3 < num5)
			{
				JLFPKLFNOOD.text = "";
			}
			else
			{
				JLFPKLFNOOD.text = $"{Math.Floor((float)(num + num3) * 1f / (float)num5 * 100f)}%";
			}
			DIDHLBEMNGA.NPLHKJDDACM(DMNAMKFFNAF);
			GECPGOJFPIA.NPLHKJDDACM(OHENGJMGBPA);
			EGEEAGFNIPP.gameObject.SetActive(value: true);
		}
		OFIPJGGIFPL(num4 <= 0f);
	}

	public void NOMOOBLGMEJ(int HBHBKILAEMF, int LAGAOCGCMLE, int GMMEHLDKOPF)
	{
		if ((HBHBKILAEMF > 0 || GMMEHLDKOPF > 0) && GMMEHLDKOPF != 0)
		{
			int pCCDFGIPOCB = HBHBKILAEMF + GMMEHLDKOPF;
			if (HBHBKILAEMF + GMMEHLDKOPF > LAGAOCGCMLE)
			{
				pCCDFGIPOCB = LAGAOCGCMLE;
			}
			int num = EEJFDONKMDF(pCCDFGIPOCB, LAGAOCGCMLE);
			BPDNOJHOPEH();
			if (HBHBKILAEMF + GMMEHLDKOPF <= 0 || HBHBKILAEMF == 0)
			{
				PJHIGFHJHLN.SetInteger(FODBFLEDPEK, AEOPDOOALEC);
			}
			else
			{
				PJHIGFHJHLN.SetInteger(NLPDDLAEGBB, AEOPDOOALEC);
			}
			if (num == NKCDIMKGABE)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, PKHEBIPDCMA);
			}
			else if (num == HDEPGHKBJOL)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, KOIACEOLCID);
			}
			else if (num == AKBAIJLHFFK)
			{
				CAKLODFDEPK.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
				PJHIGFHJHLN.SetInteger(MGHFKAPEJMP, ALAOKFEOMEN);
			}
			IONKHIDBHEG.text = pCCDFGIPOCB.ToString();
		}
	}

	public void BGFFDFOGOMN(int IMBDBDFDNLH)
	{
	}

	public void JMELDCPMNAM()
	{
		foreach (MHDAHALFPGA item in DHFEABEEDLP)
		{
			item.EDJBNOJHAMJ(OKADCKGBFCK.OCHJKPFNNCA);
		}
	}

	private void GDLNDENJHOM(ILEFNKPEDDN HNFBKNDDKJJ)
	{
		if (!JALKLBJIJCN.gameObject.activeSelf)
		{
			JALKLBJIJCN.gameObject.SetActive(value: true);
		}
		if (!NLDKHCCBLFI)
		{
			Material material = UnityEngine.Object.Instantiate(KLIMFAKGIAJ.GetComponent<Graphic>().material);
			KLIMFAKGIAJ.GetComponent<Graphic>().material = material;
			IFJKBLPNOPK = material;
			Material material2 = UnityEngine.Object.Instantiate(KEGBONGPBCH.GetComponent<Graphic>().material);
			KEGBONGPBCH.GetComponent<Graphic>().material = material2;
			FLAKABEIHBB = material2;
			Material material3 = UnityEngine.Object.Instantiate(AJFMMDPNOHC.GetComponent<Graphic>().material);
			AJFMMDPNOHC.GetComponent<Graphic>().material = material3;
			GIHOKBIOGIP = material3;
			Material material4 = UnityEngine.Object.Instantiate(AFBDEKFDCMO.GetComponent<Graphic>().material);
			AFBDEKFDCMO.GetComponent<Graphic>().material = material4;
			JABIMCAAJFF = material4;
			NLDKHCCBLFI = true;
			KLIMFAKGIAJ.gameObject.SetActive(value: true);
		}
		else
		{
			KLIMFAKGIAJ.GetComponent<Graphic>().material = IFJKBLPNOPK;
			KEGBONGPBCH.GetComponent<Graphic>().material = FLAKABEIHBB;
			AJFMMDPNOHC.GetComponent<Graphic>().material = GIHOKBIOGIP;
		}
		KLIMFAKGIAJ.color = LCMHIAOOGJE;
		switch (HNFBKNDDKJJ)
		{
		case ILEFNKPEDDN.Default:
		case ILEFNKPEDDN.Player:
		case ILEFNKPEDDN.Enemy_Normal:
		case ILEFNKPEDDN.Robot:
			GECPGOJFPIA.gameObject.SetActive(value: false);
			FLDOHCHBAJP(IFJKBLPNOPK, HCEOKBFIEBH.Normal);
			break;
		case ILEFNKPEDDN.Enemy_Elite:
			GECPGOJFPIA.gameObject.SetActive(value: false);
			FLDOHCHBAJP(IFJKBLPNOPK, HCEOKBFIEBH.Difficult);
			break;
		case ILEFNKPEDDN.Enemy_Boss:
			GECPGOJFPIA.gameObject.SetActive(value: true);
			GECPGOJFPIA.NPLHKJDDACM(HAKBABIGAHD);
			GECPGOJFPIA.Update(0f);
			JALKLBJIJCN.GetComponent<LayoutElement>().minWidth = 200f;
			FLDOHCHBAJP(IFJKBLPNOPK, HCEOKBFIEBH.Boss);
			break;
		}
	}

	private void AILDEJCHBDP()
	{
		foreach (MHDAHALFPGA item in ANDDBNPAIML)
		{
			item.MHEEICBDOEE();
		}
		ANDDBNPAIML.Clear();
	}

	public void ACELMFBJKAL(Material OLMDOLGNCOL = null)
	{
		NEEIDALNCDJ CS_0024_003C_003E8__locals19 = new NEEIDALNCDJ();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.bar = OLMDOLGNCOL;
		if (CS_0024_003C_003E8__locals19.bar == null)
		{
			CS_0024_003C_003E8__locals19.bar = IFJKBLPNOPK;
		}
		if (BNAGEHHJPOL || EKIPLJCOAKF)
		{
			return;
		}
		BNAGEHHJPOL = true;
		GCMJIICMOOP(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Normal);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, Color.white);
		if (!BNAGEHHJPOL)
		{
			return;
		}
		EEGCBBNDMPA = DOTween.To(() =>
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (int x) =>
		{
			CS_0024_003C_003E8__locals19._003C_003E4__this.CAGNOKPFPAH(CS_0024_003C_003E8__locals19.bar, FOJGNLDHLAA.Normal, x);
		}, 1, 0.2f).SetEase(Ease.Linear).SetId(PEBILKCOAFP)
			.OnComplete(() =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.EEGCBBNDMPA = null;
				if (CS_0024_003C_003E8__locals19._003C_003E4__this.BNAGEHHJPOL)
				{
					JCDJGMKHCPD.OKBGKKEHCIA(CS_0024_003C_003E8__locals19._003C_003E4__this.IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, CS_0024_003C_003E8__locals19._003C_003E4__this.MKNLOLHLGDL);
					CS_0024_003C_003E8__locals19._003C_003E4__this.OOCPFILGMJF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
					{
						CS_0024_003C_003E8__locals19._003C_003E4__this.BNAGEHHJPOL = false;
						CS_0024_003C_003E8__locals19._003C_003E4__this.HJEDHMDICDI = true;
						CS_0024_003C_003E8__locals19._003C_003E4__this.OOCPFILGMJF = null;
						CS_0024_003C_003E8__locals19._003C_003E4__this.KLIMFAKGIAJ.color = CS_0024_003C_003E8__locals19._003C_003E4__this.MKNLOLHLGDL;
						CS_0024_003C_003E8__locals19._003C_003E4__this.CBKOANFPNHI(FMDHHEJLPML: true);
						CS_0024_003C_003E8__locals19._003C_003E4__this.KDBACIGEHAH(JMIBAFKJDJF: false);
					});
				}
			});
	}

	public void FDCHEKJPFDJ(GEDOJPFMCMG IOJPEFJHEJM)
	{
		OKADCKGBFCK.FDCHEKJPFDJ(IOJPEFJHEJM);
	}

	public void ONCLBMBDIPP(bool LAPECPONGPF = false)
	{
		DBAIJEIPJBE = false;
		if (PMJBIMLEAEP.Count == 0)
		{
			return;
		}
		foreach (HLIHDKEAEEM item in PMJBIMLEAEP)
		{
			item.BNMIMODLHDJ();
		}
		if (LAPECPONGPF)
		{
			DFGJHPODBEL(ECACABAAFDJ: false);
		}
		ONNAJCKPGAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object NAPOICNDPCB) =>
		{
			if (!DBAIJEIPJBE)
			{
				ONNAJCKPGAC = null;
				DFGJHPODBEL(ECACABAAFDJ: true);
				if (PMJBIMLEAEP.Count != 0)
				{
					foreach (HLIHDKEAEEM item2 in PMJBIMLEAEP)
					{
						item2?.FPNPPHIPMGF(IMBDBDFDNLH: false);
						Singleton<JKKJNAHBGNJ>.Instance.PGPOCHKNHLD(item2);
					}
					PMJBIMLEAEP.Clear();
				}
			}
		});
	}

	[CompilerGenerated]
	private void JJLICIIGLEG(object BPHHALPPCME)
	{
		HEGMEAHAGBP?.gameObject.SetActive(value: false);
		tempSuppressValue = 0;
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		transform.name = LOFOELMBDBM;
	}

	public void GONMDIAFIKN()
	{
		GLHGHBOFHJJ = false;
		BNAGEHHJPOL = false;
		HJEDHMDICDI = false;
		if (OOCPFILGMJF != null)
		{
			OOCPFILGMJF.OFCHJEBIIKP();
			OOCPFILGMJF = null;
		}
		if (EEGCBBNDMPA != null)
		{
			EEGCBBNDMPA.Kill();
			EEGCBBNDMPA = null;
		}
		if (KPKPFICGJAI != null)
		{
			KPKPFICGJAI.Kill();
			KPKPFICGJAI = null;
		}
		if (NKDGEHGECCP != null)
		{
			foreach (KeyValuePair<Graphic, Material> item in NKDGEHGECCP)
			{
				if (item.Key != null)
				{
					item.Key.material = item.Value;
				}
			}
		}
		EOBHELMIIEL.Rebind();
		DIDHLBEMNGA.Rebind();
		PJHIGFHJHLN.Rebind();
		foreach (HLIHDKEAEEM item2 in PMJBIMLEAEP)
		{
			item2?.LMJEEKKJPBE();
		}
		NBCNBPCKDOP.Clear();
		ALHKDBDELBM.Clear();
		NBNMMOFBCDB();
		FPCGJBLOKLC = 1f;
	}

	public HLIHDKEAEEM FDFBHLODCHI()
	{
		HLIHDKEAEEM hLIHDKEAEEM = Singleton<JKKJNAHBGNJ>.Instance.NHOJKAIJNAL();
		hLIHDKEAEEM.CDGBJPIFIIN(ELAGMPENKJM.transform);
		hLIHDKEAEEM.GGMBBFPLMHH();
		return hLIHDKEAEEM;
	}

	public void AKAOCLMNGLG()
	{
		foreach (MHDAHALFPGA value in GMBBCNOGNDH.Values)
		{
			value.AKAOCLMNGLG();
			value.DGGKOILCEBJ(1f);
		}
		ONCLBMBDIPP();
	}

	public void JDMEPMBCMDL(GameObject LLJMDMEOLKJ)
	{
		if (!HJEDHMDICDI && !(LLJMDMEOLKJ == null))
		{
			EPMNFFJHIFE.KJKHOEOBEPE(JLDANEKNAAH: true);
			LLJMDMEOLKJ.transform.SetParent(EPMNFFJHIFE);
			LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
			LLJMDMEOLKJ.transform.localScale = Vector3.one;
		}
	}

	private void NGJNAHHLJAC(OFGOLGMIBEG FFEPINLCAOM, bool GNCHFNJNEJA = false)
	{
		foreach (KeyValuePair<OFGOLGMIBEG, MHDAHALFPGA> item in GMBBCNOGNDH)
		{
			if (item.Value.ELMGNMOCCHH(FFEPINLCAOM) || item.Value.MCMCLHEOHML(FFEPINLCAOM))
			{
				item.Value.PNBMFHKKNFO(GNCHFNJNEJA);
				if (GNCHFNJNEJA)
				{
					NGKJEMABOHC(OAEDLIIFILP: true, 0uL);
				}
			}
		}
		if (!GNCHFNJNEJA)
		{
			return;
		}
		foreach (MHDAHALFPGA item2 in DHFEABEEDLP)
		{
			if (item2.ELMGNMOCCHH(FFEPINLCAOM) || item2.MCMCLHEOHML(FFEPINLCAOM))
			{
				item2.DGGKOILCEBJ(1f);
			}
			else
			{
				item2.DGGKOILCEBJ(0.7f);
			}
		}
	}

	public void OMCGNPHNLIK(BDMBBEEBBJP JENCAPAELCK, int MNMPFGBEPLO = 0)
	{
		try
		{
			AIGFHIIGOFO();
			DCMGKDEFJBN();
			MLCBIPNBJLE(new AGMPMJJAINI(JENCAPAELCK), MIGNPCBODGN: false);
			OENJGOMDGGL(OKADCKGBFCK.HPMLIOLJFFH, LKPKEOCIFAI.NFHGNKKDPII.ABKAKKAONOF);
			int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
			int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
			num = ((num + MNMPFGBEPLO > num2) ? (num2 - MNMPFGBEPLO) : num);
			float num3 = (float)(num + MNMPFGBEPLO) / (float)num2;
			if (float.IsInfinity(num3) || float.IsNaN(num3))
			{
				num3 = 1f;
			}
			IPAEBGPDJMH(num3);
			GECPGOJFPIA.gameObject.SetActive(value: false);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"调用的接口有异常 !! : /n {arg}");
		}
	}

	private int ELGKMKMIMJE(bool MMDIIHDOALH = true)
	{
		int num = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp, GMBJCDEDILC: true);
		int result = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxHp);
		if (!MMDIIHDOALH && num > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
		{
			return result;
		}
		return num;
	}

	public void EFEMOGKALIA(int LNMBPJHDCHD)
	{
		int num = DBBGFAOEPIL.AHIHKMIMBLO();
		int num2 = num + LNMBPJHDCHD;
		int num3 = num;
		int num4 = num2;
		if (num > num2)
		{
			num3 = num2;
			num4 = num;
		}
		for (int i = 0; i < ICHFBFJICDE; i++)
		{
			if (PDKPGOIGJNG.Count <= i)
			{
				continue;
			}
			OICEEAPNEFF oICEEAPNEFF = PDKPGOIGJNG.get_Item(i);
			if (i >= num3 && i < num4)
			{
				oICEEAPNEFF.FPNPPHIPMGF(ECACABAAFDJ: true);
				oICEEAPNEFF.EMAMIKJJPKD(GOLHHIBEAII: true);
				continue;
			}
			oICEEAPNEFF.FPNPPHIPMGF(ECACABAAFDJ: true);
			if (num > i)
			{
				oICEEAPNEFF.LJCPCLAHIHL();
			}
			else
			{
				oICEEAPNEFF.IMIJOLCPFLM();
			}
		}
	}

	public void CINDLBPKALH(AMOLJFDNBBA PPCJNFGKMDB, int INDILDNFILN, int MBDOFHCDBBP)
	{
		if (PPCJNFGKMDB == null)
		{
			AKIINFKBPGG();
			return;
		}
		DOCLALIDMIH.gameObject.SetActive(value: true);
		CINDLBPKALH(LOAKIEHAJHO, PMNMCGENPNB, INDILDNFILN, PPCJNFGKMDB);
		int num = MBDOFHCDBBP - INDILDNFILN;
		if (num != 0)
		{
			CINDLBPKALH(ONALFACBLGK, IGPOFFPNEPJ, MBDOFHCDBBP, PPCJNFGKMDB);
		}
		LIPHLPMMFEG(num);
	}

	public void LMJAGEFAJGA(uint IHCHOJFOAAJ, POJIACKEABB MGBBGFCFODI)
	{
		if (PIGELAPMIHL.GHMPEKMPECH(MGBBGFCFODI, out var MJHCEJLBFFA))
		{
			Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(ELAGMPENKJM, (int)IHCHOJFOAAJ, MJHCEJLBFFA);
		}
	}

	private void IBEBHGFDKLL(bool GJNONNLBMBE)
	{
		if (MMCKINNDHKN == 0)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(OKADCKGBFCK.IEBJBCIMBDM);
		if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO)
		{
			FPJOLKOMCBK fPJOLKOMCBK = gEDOJPFMCMG.JLDFADONOKJ((int)MMCKINNDHKN);
			int num = fPJOLKOMCBK?.NGPABPFGPOL ?? 0;
			for (int i = 0; i < AOOJMKCEFNM.Count; i++)
			{
				AOOJMKCEFNM.get_Item(i).CEAHMDOGEDF(fPJOLKOMCBK == null || num <= i, GJNONNLBMBE || num <= i);
			}
		}
	}

	private void ABNHDGKCJIJ(float MKLGCENPBKL)
	{
		Transform target = KLIMFAKGIAJ.transform;
		OECDBJNPFKO = PPGCNGPECMC.HurtEnd;
		target.DOScaleY(1f, MKLGCENPBKL).SetEase(m_Anim).OnComplete(() =>
		{
			BHLOFKFIMCO();
		});
	}

	public void LEONDMLFNCC(bool CAIHPBAGPOP = true)
	{
		if (PDHNEAADHCI <= 0)
		{
			return;
		}
		float num = GIFKDBAFEON(FDDPOJMEGPL);
		float num2 = GIFKDBAFEON(MEENPBCCDGI);
		if (num < 0.01f || num2 < 0.01f)
		{
			AOEGPJEMNKF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		AOEGPJEMNKF.KJKHOEOBEPE(JLDANEKNAAH: true);
		float iMBDBDFDNLH = ((num > 0.01f) ? Mathf.Clamp01(num2 / num) : 0f);
		CAGNOKPFPAH(JABIMCAAJFF, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		OPAJIGMEFJB dataById = LKPKEOCIFAI.JENAIADGANK.GetDataById(PDHNEAADHCI, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		if (num2 >= num)
		{
			ColorUtility.TryParseHtmlString("#" + dataById.AGCBCEKILEO, out var color);
			JCDJGMKHCPD.OKBGKKEHCIA(JABIMCAAJFF, JCDJGMKHCPD.FOKGLPDHEIB, color);
			if (!LEKOLGMEAMO & CAIHPBAGPOP)
			{
				CFGAIJNFDBO.KJKHOEOBEPE(JLDANEKNAAH: true);
				LEKOLGMEAMO = true;
			}
		}
		else
		{
			LEKOLGMEAMO = false;
			CFGAIJNFDBO.KJKHOEOBEPE(JLDANEKNAAH: false);
			ColorUtility.TryParseHtmlString("#" + dataById.PJFEHMFBJJF, out var color2);
			JCDJGMKHCPD.OKBGKKEHCIA(JABIMCAAJFF, JCDJGMKHCPD.FOKGLPDHEIB, color2);
		}
	}

	[CompilerGenerated]
	private void MHCJHBKKBIL()
	{
		BHLOFKFIMCO();
	}

	private void Awake()
	{
		FAGHHFMMNLH();
		BBIOOMDFPIA = EANLGNOHIBE.GetComponent<CanvasGroup>();
		OKFLJFIDGIM = transform.GetComponent<Animator>();
		LCKBLJEHGAH = EANLGNOHIBE.localPosition;
		EOLCMEAGAII = ELAGMPENKJM.localPosition;
		OKDGOALJIMJ = NGKAJCDAJBN.localPosition;
		ANCJGPFFJIE = EPMNFFJHIFE.localPosition;
	}

	public void MJKMGPHLLMF(int PCCDFGIPOCB, int NDLMLAFKFII, bool GMFHBPGCDKC = false, int PFOFDJHFBLE = 0)
	{
		if (!IMJHPHDABCI)
		{
			return;
		}
		BPDNOJHOPEH();
		if (PFOFDJHFBLE != 0)
		{
			int num = EEJFDONKMDF(PCCDFGIPOCB, OKADCKGBFCK.IHJPDFHFHHD);
			if (num == NKCDIMKGABE)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
			}
			else if (num == HDEPGHKBJOL)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
			}
			else if (num == AKBAIJLHFFK)
			{
				JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
				PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
			}
			JAPICDNGMCA.text = $"{PCCDFGIPOCB}";
		}
		if (PCCDFGIPOCB == 0)
		{
			PJHIGFHJHLN.SetBool(PODIBHMCHPN, value: true);
		}
		AFENFIECNCO = OKADCKGBFCK.IHJPDFHFHHD;
	}

	public void MDPHNIIDJPP(GEDOJPFMCMG EFKLPICPEEE, bool GJNONNLBMBE = false)
	{
		if ((EFKLPICPEEE == null || KMDHINMCGBO == EFKLPICPEEE.BOLNHJPCGLC) && !GJNONNLBMBE)
		{
			return;
		}
		int num = ELGKMKMIMJE();
		int num2 = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
		float iMBDBDFDNLH = (float)EFKLPICPEEE.FNLEFMLEHNK / (float)num;
		if (GECPGOJFPIA.gameObject.activeSelf && num > LKPKEOCIFAI.NFHGNKKDPII.BFJGPKBDOOJ)
		{
			FLIPKFAJBCO.text = $"{Math.Floor((float)num2 * 1f / (float)num * 100f)}%";
			DIDHLBEMNGA.NPLHKJDDACM(OHENGJMGBPA);
			GECPGOJFPIA.NPLHKJDDACM(OHENGJMGBPA);
			EGEEAGFNIPP.gameObject.SetActive(value: true);
			if (num >= EFKLPICPEEE.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, (float)EFKLPICPEEE.BOLNHJPCGLC / (float)num - 1f);
			}
		}
		else if (num < EFKLPICPEEE.BOLNHJPCGLC)
		{
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
			if (num2 > num)
			{
				FLIPKFAJBCO.text = $"{num2 * 100 / num}%";
			}
			else
			{
				FLIPKFAJBCO.text = "";
			}
			DIDHLBEMNGA.NPLHKJDDACM(OHENGJMGBPA);
			EGEEAGFNIPP.gameObject.SetActive(value: true);
		}
		else if (num >= EFKLPICPEEE.BOLNHJPCGLC)
		{
			CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, (float)EFKLPICPEEE.BOLNHJPCGLC / (float)num - 1f);
			EGEEAGFNIPP.gameObject.SetActive(value: false);
		}
		KMDHINMCGBO = EFKLPICPEEE.BOLNHJPCGLC;
	}

	private void GFHMNDPAILC()
	{
		foreach (MHDAHALFPGA item in DHFEABEEDLP)
		{
			item.LAJHNKLFLOA(HNJIBCAJCLP: false);
		}
	}

	public void CKOIIDKOMCM(bool PLIINILFBNO = false, int NFDJCCCIPEF = 0)
	{
		int num = OKADCKGBFCK.GDINNFLFIBD;
		if (num <= 0)
		{
			KEGBONGPBCH.gameObject.SetActive(value: false);
			CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, 0f);
			AJFMMDPNOHC.gameObject.SetActive(value: false);
			CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, 0f);
			return;
		}
		if (PLIINILFBNO)
		{
			num = NFDJCCCIPEF;
		}
		int num2 = ELGKMKMIMJE(MMDIIHDOALH: false);
		float iMBDBDFDNLH = JCDJGMKHCPD.IPBGANNMLMA(num, num2);
		KEGBONGPBCH.gameObject.SetActive(value: true);
		GCMJIICMOOP(FLAKABEIHBB, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(FLAKABEIHBB, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
		iMBDBDFDNLH = JCDJGMKHCPD.EAMKFKPCEBC(OKADCKGBFCK.OEOOIJHDHDH, num, num2);
		AJFMMDPNOHC.gameObject.SetActive(value: true);
		GCMJIICMOOP(GIHOKBIOGIP, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(GIHOKBIOGIP, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
	}

	public void EENDPEPFBKO(KNLFOJIAFEI GJDBMFBMHBB)
	{
		if (!OKADCKGBFCK.OCHJKPFNNCA)
		{
			JEPFMCEPEAL(GJDBMFBMHBB);
			ADDBLGEHHCD(GJDBMFBMHBB);
		}
	}

	public void LLKMDLBHLIO(FPJOLKOMCBK HCPOADIFHII)
	{
		NKGKLNBDFMN();
		PEDMEPMEKOO.gameObject.SetActive(NBCNBPCKDOP.Count != 0);
	}

	private void GEPIGPAMOHC(float KDOEMGEJCFP)
	{
		FEAOJHGABFL fEAOJHGABFL = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PICEMFNAOGB(OKADCKGBFCK.IEBJBCIMBDM);
		if (fEAOJHGABFL is GEDOJPFMCMG)
		{
			int num = ELGKMKMIMJE(MMDIIHDOALH: false);
			OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.Hp);
			float iMBDBDFDNLH = KDOEMGEJCFP / (float)num;
			if (num < fEAOJHGABFL.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Normal, iMBDBDFDNLH);
			}
			else if (num >= fEAOJHGABFL.BOLNHJPCGLC)
			{
				CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, (float)fEAOJHGABFL.BOLNHJPCGLC / (float)num - 1f);
			}
		}
	}

	private void EIEOIKKCGOO(float MKLGCENPBKL)
	{
		NGKAJCDAJBN.DOShakePosition(MKLGCENPBKL, new Vector3(6f, 2f, 0f));
	}

	private float LADJCICKOEG(Material OLMDOLGNCOL, int LCHEENAAGGA)
	{
		return JCDJGMKHCPD.BHPDELIDIOP(OLMDOLGNCOL, LCHEENAAGGA);
	}

	public void JPHODDKJKJF(LGKCHFJHBCM PLDNADKNAIA, bool GNCHFNJNEJA = false)
	{
		int pBHBAJEGALE = (int)PLDNADKNAIA.COCDDNACICJ;
		CIKLALNKCLE(pBHBAJEGALE, GNCHFNJNEJA);
	}

	public void FAGHHFMMNLH()
	{
		if (IOGKIECMKII)
		{
			return;
		}
		IOGKIECMKII = true;
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		EANLGNOHIBE = component.GMBACJEEACH<Transform>("mRoot");
		MKFKLGALEKF = GetComponent<CanvasGroup>();
		NGKAJCDAJBN = component.GMBACJEEACH<Transform>("mInSceneNodeTrans");
		FJOACGCODEL = NGKAJCDAJBN.GetComponent<RectTransform>();
		ELAGMPENKJM = component.GMBACJEEACH<Transform>("mTipNode");
		OBEMMOFMOFE = component.GMBACJEEACH<Transform>("mKillSign");
		FCOOJJACBKH = component.GMBACJEEACH<Transform>("mImgElement");
		PEDMEPMEKOO = component.GMBACJEEACH<Transform>("mBuffsRoot");
		TransCriSign = component.GMBACJEEACH<Transform>("mTransCriSign");
		if ((bool)TransCriSign)
		{
			Transform transform = TransCriSign.Find("ImgIcon");
			if ((bool)transform)
			{
				EDGKFDNFLDK = transform.GetComponent<Image>();
			}
		}
		JALKLBJIJCN = component.GMBACJEEACH<Transform>("mGrpNormalNewHPBar");
		EJALOOCMLMD = component.GMBACJEEACH<Transform>("mNameplate");
		HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		EOBHELMIIEL.ResetTrigger("FadeIn");
		EOBHELMIIEL.ResetTrigger("FadeOut");
		EOBHELMIIEL.NPLHKJDDACM("FadeIn");
		LCIKCAPNAHD = component.GMBACJEEACH<CanvasGroup>("mRootCanvasGroup");
		APJPANIDPGH = component.GMBACJEEACH<Transform>("mTransCompleted");
		EPMNFFJHIFE = component.GMBACJEEACH<Transform>("mTransEffect");
		KLIMFAKGIAJ = component.GMBACJEEACH<RawImage>("mGrpNormalImgHPBar");
		KEGBONGPBCH = component.GMBACJEEACH<RawImage>("mGrpNormalImgShieldBar");
		AJFMMDPNOHC = component.GMBACJEEACH<RawImage>("mGrpNormalImgVirtualShieldBar");
		JCAEFIMHANC = component.GMBACJEEACH<Transform>("mTransDeep");
		FKHKHIGHEIO = component.GMBACJEEACH<Transform>("mGrpSpBuff");
		KGHOOFFAMEM = component.GMBACJEEACH<ScrollListChild>("mTransSwordSP");
		IFCOAIGJCNK = component.GMBACJEEACH<Transform>("mTransSwordSPLine");
		HALCJCOILJA = component.GMBACJEEACH<Transform>("mGrpIconInfo");
		MFOLBPDJDLF = component.GMBACJEEACH<Transform>("mTransNewSuppress");
		MFOLBPDJDLF.gameObject.SetActive(value: false);
		JDCANGFAEGE = component.GMBACJEEACH<Image>("mImgNewSuppressNow");
		JAPICDNGMCA = component.GMBACJEEACH<Text>("mTxtNewSuppressNow");
		CAKLODFDEPK = component.GMBACJEEACH<Image>("mImgNewSuppressAfter");
		IONKHIDBHEG = component.GMBACJEEACH<Text>("mTxtNewSuppressAfter");
		PJHIGFHJHLN = component.GMBACJEEACH<Animator>("mAnimatorNewSuppress");
		PJHIGFHJHLN.keepAnimatorControllerStateOnDisable = true;
		IODMPPLAAGM = component.GMBACJEEACH<Transform>("mImgCoverNewSuppressNow");
		IODMPPLAAGM.gameObject.SetActive(value: false);
		LPAKPALBONF = component.GMBACJEEACH<Transform>("mImgCoverNewSuppressAfter");
		LPAKPALBONF.gameObject.SetActive(value: false);
		FAODLEPDHAJ = component.GMBACJEEACH<Animation>("mAnimationNewSuppressNow");
		DOCLALIDMIH = component.GMBACJEEACH<Transform>("mTransSpecialBuffRoot");
		IICGODELPPC = component.GMBACJEEACH<Animator>("mAnimatorSpecialBuff");
		LOAKIEHAJHO = component.GMBACJEEACH<Image>("mImgSpecialBuff");
		PMNMCGENPNB = component.GMBACJEEACH<Text>("mTextSpecialBuff");
		ONALFACBLGK = component.GMBACJEEACH<Image>("mImgSpecialBuffAfter");
		IGPOFFPNEPJ = component.GMBACJEEACH<Text>("mTextSpecialBuffAfter");
		OEBAPHBKKLG = component.GMBACJEEACH<Transform>("mTransGold");
		FMFMDCJPIPE = component.GMBACJEEACH<Image>("mIconGold");
		EGEEAGFNIPP = component.GMBACJEEACH<Transform>("mTransLimit");
		EGEEAGFNIPP.gameObject.SetActive(value: false);
		FLIPKFAJBCO = component.GMBACJEEACH<Text>("mTextLimitNow");
		JLFPKLFNOOD = component.GMBACJEEACH<Text>("mTextLimitChange");
		DIDHLBEMNGA = component.GMBACJEEACH<Animator>("mAnimLimit");
		NCFKJLMPPHM = component.GMBACJEEACH<Text>("mTextHpNum");
		HGMLACJMEFG = component.GMBACJEEACH<Text>("mTextHpChange");
		GECPGOJFPIA = component.GMBACJEEACH<Animator>("mAnimatorGrpLayoutNum");
		OJKIOEEIMBA = component.GMBACJEEACH<CanvasGroup>("mInSceneNodeCanvasGroup");
		AOEGPJEMNKF = component.GMBACJEEACH<Transform>("mEnergyProperty");
		AFBDEKFDCMO = component.GMBACJEEACH<RawImage>("mImgEnergyProperty");
		CFGAIJNFDBO = component.GMBACJEEACH<Animator>("mAnimEnergyProperty");
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		JAGHCEAFOKA = component.GMBACJEEACH<Transform>("mTransSub");
		BJMCLNDKKOC = component.GMBACJEEACH<Image>("mSubIcon");
		DEFNLBGIHPA = component.GMBACJEEACH<Image>("mSubNum");
	}

	private CBMEDNOMADJ ICDGMEGPLBN()
	{
		if (Singleton<OGNDAJIEOHA>.Instance?.DKOAFMOOAJI?.FCEHIPINJJN(EPOIPEKHEGM) is HCMEGELGGDA { ADOPBBLOAFE: not null } hCMEGELGGDA)
		{
			return new CIHEFCOBNDE(hCMEGELGGDA);
		}
		return new FDFCJAJNADF(OKADCKGBFCK);
	}

	public void FNKEGAOPJHD(float LCHFINGILBK, float NBDFPGJJKDD)
	{
		int num = ELGKMKMIMJE(MMDIIHDOALH: false);
		float iNINKAHFCEO = JCDJGMKHCPD.IPBGANNMLMA(LCHFINGILBK, num);
		KEGBONGPBCH.gameObject.SetActive(value: true);
		CNOOOMHPDMK(ref KMKOKFMJHAB, FLAKABEIHBB, KEGBONGPBCH.gameObject, iNINKAHFCEO, ref FJBGCMHLOGK);
		float iNINKAHFCEO2 = JCDJGMKHCPD.EAMKFKPCEBC(NBDFPGJJKDD, LCHFINGILBK, num);
		AJFMMDPNOHC.gameObject.SetActive(value: true);
		CNOOOMHPDMK(ref JOIEFCNHJHB, GIHOKBIOGIP, AJFMMDPNOHC.gameObject, iNINKAHFCEO2, ref CHPMNEJNFJK);
	}

	public void AIGFHIIGOFO()
	{
		try
		{
			if (OKADCKGBFCK != null)
			{
				int pCCDFGIPOCB = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.WillValue);
				int bLHIFNLLDDI = OKADCKGBFCK.KCDNHHPGFJC(DevelopProperty.MaxWillValue);
				FFILDIEMKGM(pCCDFGIPOCB, bLHIFNLLDDI);
			}
			NLDKHCCBLFI = false;
			OKADCKGBFCK = null;
			EPOIPEKHEGM = 0L;
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"调用的接口有异常 !! : /n {arg}");
		}
	}

	public void APGKNBGBLAP()
	{
		EOBHELMIIEL.SetInteger("NameplateSwitch", 1);
		transform.SetAsLastSibling();
	}

	private void CLLGLCMHJHB(int ODLGJBEFNKN, int MMOOFMKFLBC)
	{
		int num = ODLGJBEFNKN;
		int num2 = MMOOFMKFLBC;
		if (ODLGJBEFNKN > MMOOFMKFLBC)
		{
			num = MMOOFMKFLBC;
			num2 = ODLGJBEFNKN;
		}
		for (int i = 0; i < ICHFBFJICDE; i++)
		{
			if (i >= num && i < num2 && PDKPGOIGJNG.Count > i)
			{
				PDKPGOIGJNG.get_Item(i).LAENHMMBIHP();
			}
		}
	}

	private int CEAKIMAFMCE(FPJOLKOMCBK JPCOPJPNLCI, FPJOLKOMCBK MNBIFOMOPAC)
	{
		if (JPCOPJPNLCI.KGHCBLOMOJM.AOKPBPMMAFK > MNBIFOMOPAC.KGHCBLOMOJM.AOKPBPMMAFK)
		{
			return -1;
		}
		if (JPCOPJPNLCI.MCECGOJNAPA < MNBIFOMOPAC.MCECGOJNAPA)
		{
			return -1;
		}
		return 1;
	}

	public void FKMOMBDCOJO(bool JMIBAFKJDJF)
	{
		TransCriSign.gameObject.SetActive(JMIBAFKJDJF);
	}

	private void NGBDIAILFMJ(List<int> HDDHOJDEMMN = null, List<int> HNJCIIJICHE = null)
	{
		OOHHBOOEFGD.Clear();
		MPIJMJPPAIG.Clear();
		List<int> list;
		List<int> list2;
		if (OKADCKGBFCK != null)
		{
			list = ((HDDHOJDEMMN != null) ? HDDHOJDEMMN : OKADCKGBFCK.EFGPFIDHMIO);
			list2 = ((HNJCIIJICHE != null) ? HNJCIIJICHE : OKADCKGBFCK.JFNKIECOFIL);
		}
		else
		{
			list = HDDHOJDEMMN;
			list2 = HNJCIIJICHE;
		}
		if (list2 != null && list2.Count > 0)
		{
			OFGOLGMIBEG oFGOLGMIBEG = default;
			foreach (int item in list2)
			{
				if (item != 0)
				{
					oFGOLGMIBEG.BJHIGAPDGBP = item;
					oFGOLGMIBEG.DLGPCKOHPFI = AMEELOFALDJ.Weapon;
					MPIJMJPPAIG.Add(oFGOLGMIBEG, PNJBKICKDLH.Orignal);
					OOHHBOOEFGD.Add(oFGOLGMIBEG);
				}
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		OFGOLGMIBEG oFGOLGMIBEG2 = default;
		foreach (int item2 in list)
		{
			if (item2 != 0)
			{
				oFGOLGMIBEG2.BJHIGAPDGBP = item2;
				oFGOLGMIBEG2.DLGPCKOHPFI = AMEELOFALDJ.Element;
				OOHHBOOEFGD.Add(oFGOLGMIBEG2);
				MPIJMJPPAIG.Add(oFGOLGMIBEG2, PNJBKICKDLH.Orignal);
			}
		}
	}

	public void HAPNACMJOOE(BHJKFCLIGPC FHAEJGELBFD)
	{
		if (PDHNEAADHCI <= 0)
		{
			return;
		}
		float num = GIFKDBAFEON(FDDPOJMEGPL);
		float num2 = GIFKDBAFEON(MEENPBCCDGI);
		float num3 = num;
		float num4 = num2;
		if (FDDPOJMEGPL.type == 1 && FHAEJGELBFD.COAMAIOBFOD.TryGetValue(OKADCKGBFCK.IEBJBCIMBDM, out var value))
		{
			if (value.TryGetValue((DevelopProperty)FDDPOJMEGPL.value, out var value2))
			{
				num3 = value2.Last().PNLGLJCACPE;
			}
			if (value.TryGetValue((DevelopProperty)MEENPBCCDGI.value, out var value3))
			{
				num4 = value3.Last().PNLGLJCACPE;
			}
		}
		if (FDDPOJMEGPL.type == 2 && FHAEJGELBFD.JBICKBLIFDI.TryGetValue(OKADCKGBFCK.IEBJBCIMBDM, out var value4))
		{
			if (value4.TryGetValue(FDDPOJMEGPL.value, out var value5))
			{
				num3 = value5;
			}
			if (value4.TryGetValue(MEENPBCCDGI.value, out var value6))
			{
				num4 = value6;
			}
		}
		float num5 = ((num > 0.01f) ? Mathf.Clamp01(num2 / num) : 0f);
		float num6 = ((num3 > 0.01f) ? Mathf.Clamp01(num4 / num3) : 0f);
		float iMBDBDFDNLH = num5 - num6;
		GCMJIICMOOP(JABIMCAAJFF, FOJGNLDHLAA.Light);
		CAGNOKPFPAH(JABIMCAAJFF, FOJGNLDHLAA.Light, iMBDBDFDNLH);
	}

	private unsafe void AIHKJJGBPKA(HLKACLLOALA EFKLPICPEEE)
	{
		//IL_000f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(double*)(nint)/*Error near IL_000c: Stack underflow*/ = 4.929286580706489E-148;
			if (/*Error near IL_000e: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ > 4)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_003c: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			case 6:
				/*Error: Invalid branch target*/;
			case 7:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_002d: Stack underflow*/ > /*Error near IL_002d: Stack underflow*/)
		{
			if (/*Error near IL_0032: Stack underflow*/ == /*Error near IL_0032: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_003c: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			}
		}
		/*Error near IL_0031: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void NMIJDALPKFI()
	{
		APJPANIDPGH.gameObject.SetActive(value: true);
	}

	private void FFICICDFFCE()
	{
		Transform transform = KLIMFAKGIAJ.transform;
		OECDBJNPFKO = PPGCNGPECMC.HurtPre;
		transform.DOKill();
		transform.localScale = new Vector3(1f, 1.6f, 1f);
		base.transform.DOScale(1.08f, 0.1f);
	}

	public void GDLIPJDGHHF(bool DKBBKNGKPNN = true, int PCCDFGIPOCB = 0, int BLHIFNLLDDI = 0)
	{
		IMJHPHDABCI = true;
		int pCCDFGIPOCB = PCCDFGIPOCB;
		int num = BLHIFNLLDDI;
		if (DKBBKNGKPNN)
		{
			num = OKADCKGBFCK.IHJPDFHFHHD;
			pCCDFGIPOCB = OKADCKGBFCK.BDILEKECPDO;
		}
		if (num == 0)
		{
			IMJHPHDABCI = false;
			MFOLBPDJDLF.gameObject.SetActive(value: false);
			return;
		}
		int num2 = EEJFDONKMDF(pCCDFGIPOCB, num);
		MFOLBPDJDLF.gameObject.SetActive(value: true);
		BPDNOJHOPEH();
		if (num2 == NKCDIMKGABE)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_2");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, PKHEBIPDCMA);
		}
		else if (num2 == HDEPGHKBJOL)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_1");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, KOIACEOLCID);
		}
		else if (num2 == AKBAIJLHFFK)
		{
			JDCANGFAEGE.sprite = APCFNMEIDEM.LJKFCBPIPDA("Icon_Steady_0");
			PJHIGFHJHLN.SetInteger(KOIDNIONGEE, ALAOKFEOMEN);
		}
		JAPICDNGMCA.text = pCCDFGIPOCB.ToString();
	}

	public void NKGKLNBDFMN()
	{
		if (EKIPLJCOAKF || OKADCKGBFCK == null || OKADCKGBFCK.DIKIAIPKKEG == null)
		{
			return;
		}
		List<FPJOLKOMCBK> list = EDMHONHEMPJ(OKADCKGBFCK.DIKIAIPKKEG);
		List<FPJOLKOMCBK> list2 = global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.BPNNBLKPKGL();
		foreach (FPJOLKOMCBK item in list)
		{
			list2.Add(item);
		}
		JBLFINNBDHM(list2);
		NCBICJMNJAM();
		PEDMEPMEKOO.gameObject.SetActive(NBOJGIMDCIH.Count != 0);
		global::CBJBMMNFNCJ<List<FPJOLKOMCBK>>.ReleaseGlobal(list2);
		FCGELMGFFOJ();
		MMGKDANJJIE();
		IBEBHGFDKLL(GJNONNLBMBE: false);
	}

	public void AGLNNACIFDM(int GMMEHLDKOPF)
	{
		if (DBBGFAOEPIL.AHIHKMIMBLO() != 0)
		{
			int oKAAALHNGMJ = OKAAALHNGMJ;
			if (GMMEHLDKOPF > 0)
			{
				CLLGLCMHJHB(oKAAALHNGMJ, oKAAALHNGMJ + GMMEHLDKOPF);
			}
			else if (GMMEHLDKOPF < 0)
			{
				KHBILKIONNM(oKAAALHNGMJ, oKAAALHNGMJ + GMMEHLDKOPF);
			}
			OKAAALHNGMJ = DBBGFAOEPIL.AHIHKMIMBLO();
		}
	}

	public void LOANBGFAPAD(int JDIOPLGDMBD)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xFB*/;
	}

	private void OECCCFELEEL(AMEELOFALDJ JKJFFNKCNIF)
	{
		for (int i = 0; i < LKHGPECLIHD.Count; i++)
		{
			OFGOLGMIBEG oFGOLGMIBEG = new OFGOLGMIBEG
			{
				BJHIGAPDGBP = LKHGPECLIHD.get_Item(i),
				DLGPCKOHPFI = JKJFFNKCNIF
			};
			bool flag = false;
			foreach (OFGOLGMIBEG item in OOHHBOOEFGD)
			{
				if (item.BJHIGAPDGBP == oFGOLGMIBEG.BJHIGAPDGBP && item.DLGPCKOHPFI == oFGOLGMIBEG.DLGPCKOHPFI)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				LKMAFBGNCGK.Add(oFGOLGMIBEG);
			}
			if (!MPIJMJPPAIG.ContainsKey(oFGOLGMIBEG))
			{
				MPIJMJPPAIG.Add(oFGOLGMIBEG, PNJBKICKDLH.Buff);
			}
		}
	}

	private void JLPPHMMNOFN()
	{
		if (OKADCKGBFCK.EPBFGENJKFI == null)
		{
			return;
		}
		MMCKINNDHKN = 0u;
		GCBPHKHPKBE gCBPHKHPKBE = null;
		for (int i = 0; i < OKADCKGBFCK.EPBFGENJKFI.Count; i++)
		{
			HKGPJAKNMDP hKGPJAKNMDP = OKADCKGBFCK.EPBFGENJKFI.get_Item(i);
			if (hKGPJAKNMDP != null && hKGPJAKNMDP.OHJJNCNJCCN.GEGFPOOFMCO != null)
			{
				uint num = hKGPJAKNMDP.OHJJNCNJCCN.GEGFPOOFMCO.EOOIEBLCAEH;
				if (num != 0)
				{
					MMCKINNDHKN = num;
					gCBPHKHPKBE = hKGPJAKNMDP.OHJJNCNJCCN.GEGFPOOFMCO;
				}
			}
		}
		FKHKHIGHEIO.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MMCKINNDHKN != 0)
		{
			EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(MMCKINNDHKN);
			MKNDMBCNCMP = dataById.EEGENEAFABN;
			FKHKHIGHEIO.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (EHCAKDAKBJG == null)
			{
				ScrollListChild component = FKHKHIGHEIO.GetComponent<ScrollListChild>();
				EHCAKDAKBJG = UnityEngine.Object.Instantiate(component.childItem, FKHKHIGHEIO);
				EHCAKDAKBJG.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (MKNDMBCNCMP >= AOOJMKCEFNM.Count)
			{
				for (int j = AOOJMKCEFNM.Count; j <= MKNDMBCNCMP; j++)
				{
					if (AOOJMKCEFNM.Count < j)
					{
						GameObject gameObject = UnityEngine.Object.Instantiate(EHCAKDAKBJG.gameObject);
						gameObject.SetActive(value: true);
						OPGGNLMLNGO oPGGNLMLNGO = new OPGGNLMLNGO(gameObject);
						oPGGNLMLNGO.EGLJGOFGGEE(gCBPHKHPKBE.NCODDOBKFOC);
						gameObject.transform.SetParent(EHCAKDAKBJG.parent, worldPositionStays: false);
						AOOJMKCEFNM.Add(oPGGNLMLNGO);
					}
				}
			}
			IBEBHGFDKLL(GJNONNLBMBE: true);
		}
		IFCOAIGJCNK.gameObject.SetActive(MMCKINNDHKN != 0 && KGHOOFFAMEM.gameObject.activeSelf);
	}

	public void CGAJFFNDHCA()
	{
		FCOOJJACBKH.gameObject.SetActive(KBHNNINKJLI());
	}

	public void BDDJIKCFCKA()
	{
		ACELMFBJKAL();
	}

	public void HAGFDCLIOCH(int KDOEMGEJCFP)
	{
		FFICICDFFCE();
		state = PJMEFLLGFDF.kAniDamage;
		int num = ELGKMKMIMJE(MMDIIHDOALH: false);
		float num2 = (float)KDOEMGEJCFP * 1f / (float)num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		LFNHCJDBFNC(IFJKBLPNOPK, num2);
		GEPIGPAMOHC(KDOEMGEJCFP);
	}

	public void DMBJFNIDAAH(long IHCHOJFOAAJ, HOOKCBGHHLC LKALAAJENMF)
	{
		uint eICKOKPLAJM = OKADCKGBFCK.HOHEFNPLCLH;
		Singleton<ADBOKEOJBJO>.Instance.AJEODGCDBDF(ELAGMPENKJM, (int)IHCHOJFOAAJ, LKALAAJENMF, KHGFLENCFJF: true, eICKOKPLAJM, 1u);
	}

	private void JEPFMCEPEAL(KNLFOJIAFEI GJDBMFBMHBB)
	{
		OFGOLGMIBEG fFEPINLCAOM = default;
		foreach (KeyValuePair<int, int> item in GJDBMFBMHBB.LBLEOIOAMGM)
		{
			fFEPINLCAOM.BJHIGAPDGBP = item.Key;
			fFEPINLCAOM.DLGPCKOHPFI = AMEELOFALDJ.Element;
			foreach (MHDAHALFPGA item2 in DHFEABEEDLP)
			{
				if (item2.ELMGNMOCCHH(fFEPINLCAOM))
				{
					item2.LAJHNKLFLOA(HNJIBCAJCLP: true, item.Value);
					break;
				}
			}
		}
		foreach (KeyValuePair<int, int> item3 in GJDBMFBMHBB.KFIIIANDLNC)
		{
			foreach (MHDAHALFPGA item4 in DHFEABEEDLP)
			{
				if (item4.DIGBKPFPCMB != null && ((1 << item3.Key) & item4.DIGBKPFPCMB.BJHIGAPDGBP) != 0L)
				{
					item4.LAJHNKLFLOA(HNJIBCAJCLP: true, item3.Value);
					break;
				}
			}
		}
	}

	private string BPKBLOAJHHJ(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPHitColors[0] : HPHitColors[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPHitColors[0] : HPHitColors[1]);
			break;
		case StageSide.Player3:
			result = HPHitColors[2];
			break;
		case StageSide.Player4:
			result = HPHitColors[3];
			break;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == StageSide.NAN)
		{
			result = ((StageSide.Player1 == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
		}
		return result;
	}

	private string EFFLKINKJME(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPLimitColors[0] : HPLimitColors[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPLimitColors[0] : HPLimitColors[1]);
			break;
		case StageSide.Player3:
			result = HPLimitColors[2];
			break;
		case StageSide.Player4:
			result = HPLimitColors[3];
			break;
		}
		return result;
	}

	public void OENJGOMDGGL(StageSide FHPKDNAEBCJ, string NKMHIOIBMJN)
	{
		if (!AIPEKNCNEKB())
		{
			string text = AKKLJJFFNLF(FHPKDNAEBCJ);
			ColorUtility.TryParseHtmlString("#" + text, out var color);
			JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.FOKGLPDHEIB, color);
			string text2 = EFFLKINKJME(FHPKDNAEBCJ);
			ColorUtility.TryParseHtmlString("#" + text2, out var color2);
			JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.JHCPAAEKPLL, color2);
		}
		string text3 = BPKBLOAJHHJ(FHPKDNAEBCJ);
		ColorUtility.TryParseHtmlString("#" + text3, out var color3);
		JCDJGMKHCPD.OKBGKKEHCIA(IFJKBLPNOPK, JCDJGMKHCPD.HJPJBCDOLFJ, color3);
	}

	public void OFIPJGGIFPL(bool JMIBAFKJDJF)
	{
		OBEMMOFMOFE.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void FFILDIEMKGM(int PCCDFGIPOCB, int BLHIFNLLDDI)
	{
		BPDNOJHOPEH();
	}

	private void GFLOCDNIGCM()
	{
		if (OKADCKGBFCK.EPBFGENJKFI == null)
		{
			return;
		}
		PDHNEAADHCI = 0;
		for (int i = 0; i < OKADCKGBFCK.EPBFGENJKFI.Count; i++)
		{
			HKGPJAKNMDP hKGPJAKNMDP = OKADCKGBFCK.EPBFGENJKFI.get_Item(i);
			if (hKGPJAKNMDP != null && hKGPJAKNMDP.OHJJNCNJCCN.LIFCHOJGGLN != 0)
			{
				PDHNEAADHCI = hKGPJAKNMDP.OHJJNCNJCCN.LIFCHOJGGLN;
				break;
			}
		}
		OPAJIGMEFJB dataById = LKPKEOCIFAI.JENAIADGANK.GetDataById(PDHNEAADHCI, ignoreEmpty: true);
		AOEGPJEMNKF.KJKHOEOBEPE(dataById != null);
		LEKOLGMEAMO = false;
		if (dataById != null)
		{
			CFGAIJNFDBO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HNGCFMPDNJF(JABIMCAAJFF, JCDJGMKHCPD.FGEHKPNIMHN, dataById.MPGDGALNHOB);
			if (dataById.MPGDGALNHOB > 1)
			{
				JCDJGMKHCPD.NJKFMGEGGHO(JABIMCAAJFF, JCDJGMKHCPD.LDFNKPADKOD);
			}
			else
			{
				JCDJGMKHCPD.HDKIFICMIKD(JABIMCAAJFF, JCDJGMKHCPD.LDFNKPADKOD);
			}
			PFFAKNLBFMI result2;
			if (Enum.TryParse<DevelopProperty>(dataById.FNDIHPPLJBF, out var result))
			{
				FDDPOJMEGPL.type = 1;
				FDDPOJMEGPL.value = (int)result;
			}
			else if (Enum.TryParse<PFFAKNLBFMI>(dataById.FNDIHPPLJBF, out result2))
			{
				FDDPOJMEGPL.type = 2;
				FDDPOJMEGPL.value = (int)result2;
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("属性解析错误 " + dataById.FNDIHPPLJBF);
			}
			PFFAKNLBFMI result4;
			if (Enum.TryParse<DevelopProperty>(dataById.BMOJBAPBCFL, out var result3))
			{
				MEENPBCCDGI.type = 1;
				MEENPBCCDGI.value = (int)result3;
			}
			else if (Enum.TryParse<PFFAKNLBFMI>(dataById.BMOJBAPBCFL, out result4))
			{
				MEENPBCCDGI.type = 2;
				MEENPBCCDGI.value = (int)result4;
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("属性解析错误 " + dataById.BMOJBAPBCFL);
			}
		}
		LEONDMLFNCC();
	}

	public static string AKKLJJFFNLF(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
			break;
		case StageSide.Player3:
			result = HPColors[2];
			break;
		case StageSide.Player4:
			result = HPColors[3];
			break;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == StageSide.NAN)
		{
			result = ((StageSide.Player1 == OAGOCGIFFLP) ? HPColors[0] : HPColors[1]);
		}
		return result;
	}

	public void CNOOOMHPDMK(ref Tweener EMGHKJGHGNK, Material OLMDOLGNCOL, GameObject PJIBLJBPEAO, float ININKAHFCEO, ref float CCDKLNJCLGA)
	{
		if (EMGHKJGHGNK != null && EMGHKJGHGNK.active && EMGHKJGHGNK.IsPlaying())
		{
			CCDKLNJCLGA = LADJCICKOEG(OLMDOLGNCOL, JCDJGMKHCPD.GNIHDIHGNPK.get_Item(FOJGNLDHLAA.Result));
			EMGHKJGHGNK.Kill();
			LNJEBBOOMLN(ref EMGHKJGHGNK, OLMDOLGNCOL, PJIBLJBPEAO, ININKAHFCEO, CCDKLNJCLGA);
		}
		else
		{
			LNJEBBOOMLN(ref EMGHKJGHGNK, OLMDOLGNCOL, PJIBLJBPEAO, ININKAHFCEO, CCDKLNJCLGA);
		}
	}

	public bool LBACENJGAEO()
	{
		return DBBGFAOEPIL is CIHEFCOBNDE;
	}

	private int EECOMKIEFDJ(MBLPIKGJDIM JPCOPJPNLCI, MBLPIKGJDIM MNBIFOMOPAC)
	{
		if (JPCOPJPNLCI.MDOEPDEILIN.KGHCBLOMOJM.AOKPBPMMAFK > MNBIFOMOPAC.MDOEPDEILIN.KGHCBLOMOJM.AOKPBPMMAFK)
		{
			return -1;
		}
		if (JPCOPJPNLCI.MDOEPDEILIN.KGHCBLOMOJM.AOKPBPMMAFK < MNBIFOMOPAC.MDOEPDEILIN.KGHCBLOMOJM.AOKPBPMMAFK)
		{
			return 1;
		}
		if (JPCOPJPNLCI.MCECGOJNAPA > MNBIFOMOPAC.MCECGOJNAPA)
		{
			return 1;
		}
		if (JPCOPJPNLCI.MCECGOJNAPA < MNBIFOMOPAC.MCECGOJNAPA)
		{
			return -1;
		}
		return 0;
	}

	public void IEGIDPNGJOF()
	{
		if (enemyUnitData != null && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2)
		{
			GDLNDENJHOM((ILEFNKPEDDN)enemyUnitData.IILPPJKCLIO);
		}
		else if (enemyData != null && OKADCKGBFCK.HPMLIOLJFFH == StageSide.Player2)
		{
			GDLNDENJHOM((ILEFNKPEDDN)enemyData.LLHOLOLDGHL);
		}
		else
		{
			GDLNDENJHOM(ILEFNKPEDDN.Default);
		}
		GCMJIICMOOP(IFJKBLPNOPK, FOJGNLDHLAA.Normal);
		CAGNOKPFPAH(IFJKBLPNOPK, FOJGNLDHLAA.Limit, 0f);
		EKIPLJCOAKF = false;
	}

	private int EEJFDONKMDF(int PCCDFGIPOCB, int BLHIFNLLDDI)
	{
		if (PCCDFGIPOCB == BLHIFNLLDDI)
		{
			return NKCDIMKGABE;
		}
		if (PCCDFGIPOCB == 0)
		{
			return AKBAIJLHFFK;
		}
		return HDEPGHKBJOL;
	}

	private void LIPHLPMMFEG(int GMMEHLDKOPF)
	{
		int value = ((GMMEHLDKOPF == 0) ? MDHBKKEPEHG : CBHLOBPFMIH);
		IICGODELPPC.SetInteger(PILHDGOALDH, value);
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH, bool GJNONNLBMBE = false)
	{
		if (JLDANEKNAAH != PJNEOMIAOBP)
		{
			PJNEOMIAOBP = JLDANEKNAAH;
			if (!JLDANEKNAAH)
			{
				Vector3 jCMFHLMMBFE = JCMFHLMMBFE;
				OJKIOEEIMBA.alpha = 0f;
				if (OKADCKGBFCK != null && OKADCKGBFCK.EDJCCEJHMCG)
				{
					ELAGMPENKJM.localPosition = jCMFHLMMBFE;
				}
				NGKAJCDAJBN.SetSiblingIndex(0);
				PJNEOMIAOBP = JLDANEKNAAH;
				if (GJNONNLBMBE)
				{
					EPMNFFJHIFE.localPosition = jCMFHLMMBFE;
					ELAGMPENKJM.localScale = Vector3.zero;
				}
			}
			else
			{
				EOBHELMIIEL.ResetTrigger("FadeIn");
				EOBHELMIIEL.ResetTrigger("FadeOut");
				EOBHELMIIEL.NPLHKJDDACM("FadeIn");
				EOBHELMIIEL.Play(0, -1, 0f);
				ELAGMPENKJM.localScale = Vector3.one;
				if (GJNONNLBMBE)
				{
					foreach (HLIHDKEAEEM item in PMJBIMLEAEP)
					{
						item?.LMJEEKKJPBE();
					}
				}
				EPMNFFJHIFE.localPosition = ANCJGPFFJIE;
				EPMNFFJHIFE.localPosition = ANCJGPFFJIE;
				NGKAJCDAJBN.SetSiblingIndex(2);
				if (Singleton<OGNDAJIEOHA>.Instance != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null)
				{
					OJKIOEEIMBA.alpha = 1f;
					if (OKADCKGBFCK != null && OKADCKGBFCK.EDJCCEJHMCG)
					{
						ELAGMPENKJM.localPosition = EOLCMEAGAII;
					}
				}
				else
				{
					OJKIOEEIMBA.alpha = 1f;
				}
			}
		}
		if (GJNONNLBMBE)
		{
			if (PJNEOMIAOBP)
			{
				EPMNFFJHIFE.localPosition = ANCJGPFFJIE;
			}
			else
			{
				EPMNFFJHIFE.localPosition = JCMFHLMMBFE;
			}
		}
	}
}
