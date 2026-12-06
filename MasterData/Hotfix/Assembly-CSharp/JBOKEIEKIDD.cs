using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBOKEIEKIDD
{
	[CompilerGenerated]
	private sealed class ALJCPGGAPHJ
	{
		public JBOKEIEKIDD _003C_003E4__this;

		public Action delayCallback;

		internal void FFEHPBGJJAK(object o)
		{
			_003C_003E4__this.CMKLIOPHPCB = null;
			_003C_003E4__this.FPNPPHIPMGF(ECACABAAFDJ: false);
			delayCallback?.Invoke();
		}

		public ALJCPGGAPHJ()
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

	private const float JENMMJFKBCO = 200f;

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private LuaBindingNew EBPOFLJGDIC;

	private Image KACPIPPAIJB;

	private Image GANNFJBHKKE;

	private RectTransform KIEABEFDMGM;

	private SmoothMask GOEEAGAAGKB;

	private ScrollListChild LGGFPJCAEEH;

	private Image OEOOKJEPIAB;

	private RectTransform PCGFHGKNHFK;

	private Image BBIECMPHPKF;

	private RectTransform DKHLICBANIK;

	private CanvasGroup JBDMBEOBEPL;

	private Animator IIELBLPBLKC;

	private ScrollListChild LPIMHGAPMPC;

	private ScrollListChild GABPHPJGEIJ;

	private Image KJJIAINLDPO;

	private ScrollListChild ONAINIKOKHH;

	private SlotItemConfig PIKOINCEOPC;

	private ScrollListChild MOEBNOOOBAF;

	private GameObject PFHGNPPMEMC;

	private Transform MLOABHJEPEE;

	private Text DCLHIBHKHKB;

	private Image FAACDHKLGPN;

	private Image AMNDOCFFENB;

	private Material EFFHHGALKBJ;

	private Material FPFNEOCLEMP;

	private Material GHKNONFKICH;

	private Material DFIPACEOPEP;

	[CompilerGenerated]
	private BIDGEDHFFJD HJECIPAHCOM__BackingField;

	public Func<Vector3, Vector3> DIGBPALPCIE;

	private int GDLEOKDBOJD;

	private float IAOGLLPHLGP;

	private static readonly int IOBHLGHKBAP = Shader.PropertyToID("_SegmentCount");

	private static readonly int EJMJNEHBELF = Shader.PropertyToID("_GapWidth");

	private const string NIBPGEIINMB = "_DYNATTR_MODEL";

	private float NEHLLAKIPDC;

	private float JHFCENDBICK;

	private Tweener ALGGPKJMKLE;

	private float BPONDGJACED;

	private float MFEKGJHFCFB;

	private float OCHAELNAMJB;

	private Tweener FKHBCFFIIAC;

	private AJKNCHEJGEA EJGCOLHEKKL;

	private static readonly int KBAAJGOJAHO = Shader.PropertyToID("_CurrentHP");

	private float IKHFDPFNMEN = 1f;

	private JBGGBKOMPAH AGPDFDOLINH;

	private HLDDHADBIOC NNFMDEOIFLN;

	private bool ADODJDFONAJ;

	private bool NLNANNMGGHK;

	private JLAKIIIGBOI HHKHLCDLMIH;

	private uint FNOCMEMHOOJ = uint.MaxValue;

	private int MECILJPHOKE;

	private const uint APMKGHGENDF = uint.MaxValue;

	private AJKNCHEJGEA CMKLIOPHPCB;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public BIDGEDHFFJD KKGEHCPMFDC
	{
		[CompilerGenerated]
		get
		{
			return HJECIPAHCOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJECIPAHCOM__BackingField = value;
		}
	}

	public bool IDEMKHLLBAF => AGPDFDOLINH?.FEBBNCACOOE ?? false;

	[CompilerGenerated]
	private void IIFJMBEIJAB(object DMLAAAJAFLL)
	{
		float duration = 0.15f;
		FKHBCFFIIAC = DOTween.To(() => BPONDGJACED, (float IMBDBDFDNLH) =>
		{
			BPONDGJACED = IMBDBDFDNLH;
			GANNFJBHKKE.fillAmount = AGHJGDHJHIF(BPONDGJACED);
		}, OCHAELNAMJB, duration).SetEase(Ease.OutExpo).OnComplete(() =>
		{
			FKHBCFFIIAC = null;
		})
			.Play();
	}

	private HLDDHADBIOC DILKJLIAABD()
	{
		if (NNFMDEOIFLN == null)
		{
			ONAINIKOKHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			Transform iIHMKDNGOAA = ONAINIKOKHH.JBJILGPFMHJ();
			NNFMDEOIFLN = new HLDDHADBIOC(iIHMKDNGOAA);
		}
		return NNFMDEOIFLN;
	}

	private void NLKOIMAPLOP(bool KGLHBNLBMMA)
	{
		PFHGNPPMEMC.KJKHOEOBEPE(KGLHBNLBMMA);
		KIEABEFDMGM.KJKHOEOBEPE(KGLHBNLBMMA && KKGEHCPMFDC.IDIBGEAPEPG > 0);
		LGGFPJCAEEH.KJKHOEOBEPE(KGLHBNLBMMA);
		if (!KGLHBNLBMMA)
		{
			MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void KPBLPCBPFBI(uint JKJFFNKCNIF, int JOCLPKEJGPM, int HIDMHKCBMGC, bool LDFDKFBCNIF = false)
	{
		if (HHKHLCDLMIH == null)
		{
			Transform iIHMKDNGOAA = LGGFPJCAEEH.JBJILGPFMHJ();
			HHKHLCDLMIH = new JLAKIIIGBOI(iIHMKDNGOAA);
		}
		int num = 0;
		if (JOCLPKEJGPM == 0)
		{
			FNOCMEMHOOJ = uint.MaxValue;
			num = 0;
			HHKHLCDLMIH.FPNPPHIPMGF(ECACABAAFDJ: false, LDFDKFBCNIF);
			return;
		}
		if (FNOCMEMHOOJ != JKJFFNKCNIF)
		{
			SlotType bNDCKMLMFIF;
			switch (JKJFFNKCNIF)
			{
			case 0u:
				bNDCKMLMFIF = SlotType.Physics;
				num = 5043;
				break;
			case 1u:
				bNDCKMLMFIF = SlotType.Fire;
				num = 5044;
				break;
			case 2u:
				bNDCKMLMFIF = SlotType.Electric;
				num = 5045;
				break;
			case 3u:
				bNDCKMLMFIF = SlotType.Ice;
				num = 5046;
				break;
			case 4u:
				bNDCKMLMFIF = SlotType.Poison;
				num = 5047;
				break;
			case 5u:
				bNDCKMLMFIF = SlotType.Water;
				num = 5048;
				break;
			default:
				HHKHLCDLMIH.FPNPPHIPMGF(ECACABAAFDJ: false, LDFDKFBCNIF);
				return;
			}
			FNOCMEMHOOJ = JKJFFNKCNIF;
			MECILJPHOKE = num;
			SlotItemProp slotItemProp = PIKOINCEOPC.APDIGJBJLDN((int)bNDCKMLMFIF);
			HHKHLCDLMIH.CBJBPFGBMCH(slotItemProp.bgImg, slotItemProp.fillColor);
		}
		JMMPHJNDPOB();
		float num2 = (float)JOCLPKEJGPM / (float)HIDMHKCBMGC;
		HHKHLCDLMIH.JONMCMPPKML(num2);
		if (num2 >= 1f)
		{
			FNOCMEMHOOJ = uint.MaxValue;
		}
		HHKHLCDLMIH.FPNPPHIPMGF(ECACABAAFDJ: true, LDFDKFBCNIF);
	}

	private void OEICPOEFDGI(float EBJKNHPFAMB)
	{
		EBJKNHPFAMB = Mathf.Clamp01(EBJKNHPFAMB);
		IKHFDPFNMEN = EBJKNHPFAMB;
		if (FAACDHKLGPN != null && FAACDHKLGPN.material != null)
		{
			FAACDHKLGPN.material.SetFloat(KBAAJGOJAHO, EBJKNHPFAMB);
		}
	}

	private void BPFJEAONOND()
	{
		LKNLPGCFGBL(KKGEHCPMFDC.CJOCCAMJIHP);
		COEPPEKFPJK(KKGEHCPMFDC.CJOCCAMJIHP);
	}

	private void ADAPIJOPOJG(uint IHCHOJFOAAJ, float MKLGCENPBKL)
	{
		if (KKGEHCPMFDC.IBAGKHCNEMF == JNPPBMJHIBP.None || !KKGEHCPMFDC.ABLGHFNJILN)
		{
			DILKJLIAABD();
			MCEAMEKECIA dataById = LKPKEOCIFAI.GGDABIOELMM.GetDataById(IHCHOJFOAAJ);
			string text = dataById.OIBAEONJIAM;
			if (!string.IsNullOrWhiteSpace(text))
			{
				Sprite iFECOKPIPNB = APCFNMEIDEM.FMDKIMCMDMB(string.Format("{0}/ES/Main/{1}.png", "Assets/_UI/UIRes/Atlas", text));
				ADAPIJOPOJG(iFECOKPIPNB, MKLGCENPBKL);
			}
			else
			{
				ADAPIJOPOJG(dataById.LGJAIJGEABC.EFBNCCHMFCE, MKLGCENPBKL);
			}
		}
	}

	private void CMMNCFGCJOC()
	{
		if (FAACDHKLGPN != null && FPFNEOCLEMP == null)
		{
			EFFHHGALKBJ = FAACDHKLGPN.material;
			if (EFFHHGALKBJ != null)
			{
				FPFNEOCLEMP = new Material(EFFHHGALKBJ);
				FAACDHKLGPN.material = FPFNEOCLEMP;
			}
		}
		if (AMNDOCFFENB != null && DFIPACEOPEP == null)
		{
			GHKNONFKICH = AMNDOCFFENB.material;
			if (GHKNONFKICH != null)
			{
				DFIPACEOPEP = new Material(GHKNONFKICH);
				AMNDOCFFENB.material = DFIPACEOPEP;
				AMNDOCFFENB.material.SetFloat(KBAAJGOJAHO, 1f);
			}
		}
	}

	private bool BAMNFBLMBKH(GHCJGELIJML BBBCBJOMFIE)
	{
		if (BBBCBJOMFIE == null)
		{
			return false;
		}
		if (KKGEHCPMFDC.PEEMMOOCIEB)
		{
			AGPDFDOLINH?.AGHHMENBCAK(IDJOLHPECMD: false);
			LPIMHGAPMPC.KJKHOEOBEPE(JLDANEKNAAH: false);
			ADODJDFONAJ = false;
			return AHDLGLPOMPH(BBBCBJOMFIE);
		}
		GABPHPJGEIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		ADODJDFONAJ = BBPLGHJBEKK().DINDAGPDFAE(BBBCBJOMFIE);
		return ADODJDFONAJ;
	}

	private float AGHJGDHJHIF(float DFEOLOMNKLF)
	{
		if (DFEOLOMNKLF <= 0f || MFEKGJHFCFB <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.Max(DFEOLOMNKLF / MFEKGJHFCFB, NOPECNBKLGJ.IMEHFOJFKKB.HBHAHDPONGI));
	}

	[CompilerGenerated]
	private void BILALKBLMLN(float IMBDBDFDNLH)
	{
		BPONDGJACED = IMBDBDFDNLH;
		GANNFJBHKKE.fillAmount = AGHJGDHJHIF(BPONDGJACED);
	}

	private void LKJLFBHLGIO()
	{
		if (AGPDFDOLINH != null)
		{
			AGPDFDOLINH.GGMBBFPLMHH();
		}
		LPIMHGAPMPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NNFMDEOIFLN != null)
		{
			NNFMDEOIFLN.GGMBBFPLMHH();
		}
	}

	private void DKDGOPKOOGE()
	{
		FODPOOJEFCL(KKGEHCPMFDC != null && !KKGEHCPMFDC.DJBMACBOGOD && !KKGEHCPMFDC.ABLGHFNJILN && KKGEHCPMFDC.IOENGBGCDAL && KKGEHCPMFDC.JCKKEMPFJOB());
	}

	private void NMBMGGJDBCI()
	{
		if (KKGEHCPMFDC != null)
		{
			GNPBBHMMAKN();
		}
	}

	[CompilerGenerated]
	private float JCPILDHPDBE()
	{
		return IKHFDPFNMEN;
	}

	private void APILKNPDHLO(bool NMBFAHLNFFF = true)
	{
		NNFMDEOIFLN?.AGHHMENBCAK(NMBFAHLNFFF);
		AGPDFDOLINH?.AGHHMENBCAK(!NMBFAHLNFFF);
	}

	private void GCCLIEOIHDF(uint JKJFFNKCNIF, int JOCLPKEJGPM, int NHLLDNKMFMG, int HIDMHKCBMGC)
	{
		KPBLPCBPFBI(JKJFFNKCNIF, JOCLPKEJGPM, HIDMHKCBMGC, LDFDKFBCNIF: true);
	}

	private void FODPOOJEFCL(bool KGLHBNLBMMA)
	{
		DCLHIBHKHKB.IADCEMBKBHK(KGLHBNLBMMA ? (KKGEHCPMFDC.MOLMKCBPIAH ?? string.Empty) : string.Empty);
		MLOABHJEPEE.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private void EBIAHNKLMBK()
	{
		if (FNOCMEMHOOJ != uint.MaxValue && HHKHLCDLMIH != null)
		{
			JMMPHJNDPOB();
		}
	}

	public void GCOIBHGFMOC()
	{
		KKGEHCPMFDC.AAECOKILADP.MODICEEOPPK(IFIPBJPFAPE);
		KKGEHCPMFDC.JBEIKGKBHFD.MODICEEOPPK(ADAPIJOPOJG);
		KKGEHCPMFDC.EBGHNNIHJPL.MODICEEOPPK(ADAPIJOPOJG);
		KKGEHCPMFDC.KLGJMMBAEPL.MODICEEOPPK(ADAPIJOPOJG);
		KKGEHCPMFDC.MONDONJOLDN.MODICEEOPPK(GCCLIEOIHDF);
		KKGEHCPMFDC.NJBALBGPIEP.MODICEEOPPK(PJHOEFCKPFM);
		KKGEHCPMFDC.KKJIMLNJNGL.MODICEEOPPK(MBIGBIAMJDM);
		KKGEHCPMFDC.DPOHPFJPLOE.MODICEEOPPK(BPFJEAONOND);
		KKGEHCPMFDC.PBFCNCCCJJA.MODICEEOPPK(EBIAHNKLMBK);
		KKGEHCPMFDC.IIBMFOJBMHC.MODICEEOPPK(NMBMGGJDBCI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43020u, FJBBAPEFNDN);
		FODPOOJEFCL(KGLHBNLBMMA: false);
		NLNANNMGGHK = false;
		BOFKFNHPBGC();
		OAJFINPEKCJ();
		GABPHPJGEIJ?.PNIJEOPHBEE();
		KJJIAINLDPO = null;
		IMMKMILNJCI();
		MOEBNOOOBAF.PNIJEOPHBEE();
	}

	public void FCJDEAAHIDN(Action DMHLOPFJMHI)
	{
		ALJCPGGAPHJ CS_0024_003C_003E8__locals5 = new ALJCPGGAPHJ();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.delayCallback = DMHLOPFJMHI;
		KKGEHCPMFDC?.AAECOKILADP.MODICEEOPPK(IFIPBJPFAPE);
		LKJLFBHLGIO();
		OAJFINPEKCJ();
		NLNANNMGGHK = false;
		IIELBLPBLKC.ResetTrigger("FadeIn");
		IIELBLPBLKC.SetTrigger("FadeOut");
		CMKLIOPHPCB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.17f, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.CMKLIOPHPCB = null;
			CS_0024_003C_003E8__locals5._003C_003E4__this.FPNPPHIPMGF(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals5.delayCallback?.Invoke();
		});
	}

	private void HIKAAMNGPDM(float FCBMFPEBIKL)
	{
		float width = KACPIPPAIJB.rectTransform.rect.width;
		float num = width * KACPIPPAIJB.fillAmount;
		float num2 = (0f - width) / 2f;
		float num3 = width * Mathf.Max(0f, FCBMFPEBIKL - KACPIPPAIJB.fillAmount);
		PCGFHGKNHFK.sizeDelta = new Vector2(num3, PCGFHGKNHFK.sizeDelta.y);
		PCGFHGKNHFK.anchoredPosition = new Vector2(num2 + num + num3 / 2f, PCGFHGKNHFK.anchoredPosition.y);
		OEOOKJEPIAB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void JHOIAICHLNA()
	{
		BBPLGHJBEKK().LPPAJJGAGKC(KKGEHCPMFDC.IBAGKHCNEMF, KKGEHCPMFDC.NJFPJFFGPBE, KKGEHCPMFDC.DCGPIDNMNCJ);
		APILKNPDHLO(NMBFAHLNFFF: false);
	}

	private void HPGFOIMBOID(int JOCLPKEJGPM, int NHLLDNKMFMG, bool LDFDKFBCNIF)
	{
		if (EJGCOLHEKKL != null)
		{
			EJGCOLHEKKL.CMDIPCEEPHO();
			EJGCOLHEKKL = null;
		}
		if (FKHBCFFIIAC != null)
		{
			FKHBCFFIIAC.Kill();
			FKHBCFFIIAC = null;
		}
		OCHAELNAMJB = KKGEHCPMFDC.NDLCNIDOGAJ;
		MFEKGJHFCFB = KKGEHCPMFDC.BOLNHJPCGLC;
		if (!LDFDKFBCNIF)
		{
			float fillAmount = AGHJGDHJHIF(OCHAELNAMJB);
			KACPIPPAIJB.fillAmount = fillAmount;
			GANNFJBHKKE.fillAmount = fillAmount;
			BPONDGJACED = OCHAELNAMJB;
			return;
		}
		EJGCOLHEKKL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object DMLAAAJAFLL) =>
		{
			float duration = 0.15f;
			FKHBCFFIIAC = DOTween.To(() => BPONDGJACED, (float IMBDBDFDNLH) =>
			{
				BPONDGJACED = IMBDBDFDNLH;
				GANNFJBHKKE.fillAmount = AGHJGDHJHIF(BPONDGJACED);
			}, OCHAELNAMJB, duration).SetEase(Ease.OutExpo).OnComplete(() =>
			{
				FKHBCFFIIAC = null;
			})
				.Play();
		});
		float fillAmount2 = KACPIPPAIJB.fillAmount;
		KACPIPPAIJB.fillAmount = AGHJGDHJHIF(OCHAELNAMJB);
		if (JOCLPKEJGPM < NHLLDNKMFMG)
		{
			HIKAAMNGPDM(fillAmount2);
			IIELBLPBLKC?.ResetTrigger("HPLoss");
			IIELBLPBLKC?.SetTrigger("HPLoss");
			return;
		}
		CanvasGroup component = OEOOKJEPIAB.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 0f;
		}
		OEOOKJEPIAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIELBLPBLKC?.ResetTrigger("HPLoss");
	}

	private void IAEJDMFBLHA()
	{
		string fIKLEEAPNAC = DNGPEKOHODC.IBPMBHFBDDD;
		int num = KKGEHCPMFDC.CMPPNBJHLLP;
		if (num <= 0)
		{
			MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCLHIBHKHKB.color = BJELBPNBMGF.JPDCCPKBBJJ(fIKLEEAPNAC, DCLHIBHKHKB.color.a);
			return;
		}
		int num2 = DMAIBPDOCDD.PFHNHIIOKBJ.ODCBCLAGCEA<BKMDJICAOOE>()?.BJHDNLKHMDJ ?? 0;
		num2 *= 10;
		MPFBCKBPNHB dataById = LKPKEOCIFAI.JMMNBCODKKO.GetDataById(num);
		int num3 = 1;
		if (dataById != null)
		{
			if (dataById.MBJGKGONOEP < num2)
			{
				fIKLEEAPNAC = DNGPEKOHODC.IBPMBHFBDDD;
				num3 = 1;
			}
			else if (dataById.MBJGKGONOEP > num2)
			{
				fIKLEEAPNAC = DNGPEKOHODC.AAPJLPPAOFN;
				num3 = 3;
			}
			else
			{
				fIKLEEAPNAC = DNGPEKOHODC.CAPOIGIDCOH;
				num3 = 2;
			}
		}
		MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		LuaBindingNew component = MOEBNOOOBAF.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		if (component.DEEGNNPPAOH<Image>("mImg_Bg", out var LFMBGFBHEBI))
		{
			Sprite sprite = APCFNMEIDEM.EBHDBNMGPPG($"Icon_ESEnemy_{num3}");
			LFMBGFBHEBI.sprite = sprite;
		}
		if (component.DEEGNNPPAOH<Text>("mText_Lv", out var LFMBGFBHEBI2))
		{
			LFMBGFBHEBI2.text = dataById?.EOMLLKAFFJM.EFBNCCHMFCE;
			LFMBGFBHEBI2.color = BJELBPNBMGF.JPDCCPKBBJJ(fIKLEEAPNAC, LFMBGFBHEBI2.color.a);
		}
	}

	public void IONPFMPNALK()
	{
		if (CMKLIOPHPCB != null)
		{
			return;
		}
		if (KKGEHCPMFDC == null)
		{
			OAJFINPEKCJ();
			return;
		}
		if (KKGEHCPMFDC.ABLGHFNJILN && (!KKGEHCPMFDC.DJBMACBOGOD || KKGEHCPMFDC.IBAGKHCNEMF != JNPPBMJHIBP.None))
		{
			ADODJDFONAJ = false;
			BBPLGHJBEKK().LPPAJJGAGKC(KKGEHCPMFDC.IBAGKHCNEMF, KKGEHCPMFDC.NJFPJFFGPBE, KKGEHCPMFDC.DCGPIDNMNCJ);
			if (KKGEHCPMFDC.IBAGKHCNEMF != JNPPBMJHIBP.None)
			{
				APILKNPDHLO(NMBFAHLNFFF: false);
			}
			return;
		}
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			OAJFINPEKCJ();
			return;
		}
		GHCJGELIJML NLNIODAMACF;
		if (KKGEHCPMFDC.PEEMMOOCIEB)
		{
			if (!lKPOBDHKNKA.PIHNMBINDHL(KKGEHCPMFDC.OAGDLHNJPMN, KKGEHCPMFDC.AAACCJEGFNL, KKGEHCPMFDC.FDFMJHOIOBA, out NLNIODAMACF))
			{
				OAJFINPEKCJ();
				return;
			}
		}
		else
		{
			if (!KKGEHCPMFDC.HDAJGJHHFBC)
			{
				OAJFINPEKCJ();
				return;
			}
			if (!lKPOBDHKNKA.AAOKGJCLNDI(KKGEHCPMFDC.HJIAMFJNKGB, KKGEHCPMFDC.KGBAELCCKJF, out NLNIODAMACF))
			{
				OAJFINPEKCJ();
				return;
			}
		}
		if (!BAMNFBLMBKH(NLNIODAMACF))
		{
			OAJFINPEKCJ();
		}
	}

	private bool AHDLGLPOMPH(GHCJGELIJML BBBCBJOMFIE)
	{
		if (GABPHPJGEIJ == null || !OOJNGADBFIK.DDKIEOPNEJF(BBBCBJOMFIE, out var ONKHCFCMHDE) || string.IsNullOrEmpty(ONKHCFCMHDE.GKDIGOENCBN))
		{
			return false;
		}
		Sprite sprite = APCFNMEIDEM.FMDKIMCMDMB(ONKHCFCMHDE.GKDIGOENCBN);
		if (sprite == null)
		{
			return false;
		}
		if (KJJIAINLDPO == null)
		{
			Transform transform = GABPHPJGEIJ.JBJILGPFMHJ();
			LuaBindingNew luaBindingNew = ((transform != null) ? transform.GetComponent<LuaBindingNew>() : null);
			if (luaBindingNew == null || !luaBindingNew.DEEGNNPPAOH<Image>("mImg_Dot", out KJJIAINLDPO))
			{
				GABPHPJGEIJ.PNIJEOPHBEE();
				return false;
			}
		}
		KJJIAINLDPO.sprite = sprite;
		KJJIAINLDPO.color = ONKHCFCMHDE.BBNGAJEBFHD;
		GABPHPJGEIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		return true;
	}

	private void CKOIIDKOMCM(int JOCLPKEJGPM, bool LDFDKFBCNIF = false, bool LFBIBMJFOOB = false)
	{
		if (ALGGPKJMKLE != null)
		{
			ALGGPKJMKLE.Kill();
			ALGGPKJMKLE = null;
		}
		JHFCENDBICK = KKGEHCPMFDC.DABJOKIMEAE;
		NEHLLAKIPDC = KKGEHCPMFDC.IDIBGEAPEPG;
		if (!KKGEHCPMFDC.IOENGBGCDAL)
		{
			OEICPOEFDGI(0f);
			KIEABEFDMGM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (NEHLLAKIPDC == 0f)
		{
			OEICPOEFDGI(0f);
			KIEABEFDMGM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (!LDFDKFBCNIF)
		{
			OEICPOEFDGI(JHFCENDBICK / NEHLLAKIPDC);
			KIEABEFDMGM.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		float duration = 0.08f;
		float iKHFDPFNMEN = IKHFDPFNMEN;
		float num = ((NEHLLAKIPDC == 0f) ? 1f : (JHFCENDBICK / NEHLLAKIPDC));
		ALGGPKJMKLE = DOTween.To(() => IKHFDPFNMEN, OEICPOEFDGI, num, duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			ALGGPKJMKLE = null;
		})
			.Play();
		KIEABEFDMGM.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (LFBIBMJFOOB && num < iKHFDPFNMEN)
		{
			LHKGNEKDMGN(iKHFDPFNMEN, num);
			IIELBLPBLKC?.ResetTrigger("ArmorLoss");
			IIELBLPBLKC?.SetTrigger("ArmorLoss");
		}
	}

	public void MLCBIPNBJLE(BIDGEDHFFJD EIKBPCDDPBM)
	{
		KKGEHCPMFDC = EIKBPCDDPBM;
		EIKBPCDDPBM.AAECOKILADP.BKLNOBHICGJ(IFIPBJPFAPE);
		EIKBPCDDPBM.JBEIKGKBHFD.BKLNOBHICGJ(ADAPIJOPOJG);
		EIKBPCDDPBM.EBGHNNIHJPL.BKLNOBHICGJ(ADAPIJOPOJG);
		EIKBPCDDPBM.KLGJMMBAEPL.BKLNOBHICGJ(ADAPIJOPOJG);
		EIKBPCDDPBM.NJBALBGPIEP.BKLNOBHICGJ(PJHOEFCKPFM);
		EIKBPCDDPBM.MONDONJOLDN.BKLNOBHICGJ(GCCLIEOIHDF);
		EIKBPCDDPBM.KKJIMLNJNGL.BKLNOBHICGJ(MBIGBIAMJDM);
		EIKBPCDDPBM.DPOHPFJPLOE.BKLNOBHICGJ(BPFJEAONOND);
		EIKBPCDDPBM.PBFCNCCCJJA.BKLNOBHICGJ(EBIAHNKLMBK);
		EIKBPCDDPBM.IIBMFOJBMHC.BKLNOBHICGJ(NMBMGGJDBCI);
		Singleton<MessageSystemEx>.Instance.AddListener(43020u, FJBBAPEFNDN);
		GNPBBHMMAKN();
	}

	private void ADAPIJOPOJG(Sprite IFECOKPIPNB, float LMPKNNDBFFF)
	{
		if (KKGEHCPMFDC.IBAGKHCNEMF == JNPPBMJHIBP.None || !KKGEHCPMFDC.ABLGHFNJILN)
		{
			HLDDHADBIOC hLDDHADBIOC = PKFODMFMBEP();
			hLDDHADBIOC.ADAPIJOPOJG(IFECOKPIPNB);
			hLDDHADBIOC.CAHHANAPPPC(LMPKNNDBFFF, PGBJHNLLFLJ);
		}
	}

	private void FJBBAPEFNDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DKDGOPKOOGE();
	}

	private JBGGBKOMPAH BBPLGHJBEKK()
	{
		LPIMHGAPMPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (AGPDFDOLINH == null)
		{
			Transform iIHMKDNGOAA = LPIMHGAPMPC.JBJILGPFMHJ();
			AGPDFDOLINH = new JBGGBKOMPAH(iIHMKDNGOAA);
		}
		return AGPDFDOLINH;
	}

	private void OENJGOMDGGL()
	{
		if (KKGEHCPMFDC.BINOPALHLCI)
		{
			KACPIPPAIJB.color = BJELBPNBMGF.JPDCCPKBBJJ("0aa4ec", KACPIPPAIJB.color.a);
			return;
		}
		uint pMNKNAAFMAO = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GMFACDDDBBA.PMNKNAAFMAO;
		uint kPBDHGCCCKP = KKGEHCPMFDC.DKBMLKJBFGP;
		if (DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(pMNKNAAFMAO, kPBDHGCCCKP) == GKLICMGGPHN.Hostile)
		{
			KACPIPPAIJB.color = BJELBPNBMGF.JPDCCPKBBJJ("f33c3c", KACPIPPAIJB.color.a);
		}
		else
		{
			KACPIPPAIJB.color = BJELBPNBMGF.JPDCCPKBBJJ("0aa4ec", KACPIPPAIJB.color.a);
		}
	}

	private HLDDHADBIOC PKFODMFMBEP()
	{
		HLDDHADBIOC hLDDHADBIOC = DILKJLIAABD();
		hLDDHADBIOC.GGMBBFPLMHH();
		NLNANNMGGHK = true;
		APILKNPDHLO();
		return hLDDHADBIOC;
	}

	private void PGBJHNLLFLJ()
	{
		NLNANNMGGHK = false;
		NNFMDEOIFLN?.AGHHMENBCAK(IDJOLHPECMD: false);
		KKGEHCPMFDC.KEFOBNLPDPC();
		if (KKGEHCPMFDC.ABLGHFNJILN && KKGEHCPMFDC.IBAGKHCNEMF != JNPPBMJHIBP.None)
		{
			JHOIAICHLNA();
		}
	}

	private void PJHOEFCKPFM(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		CKOIIDKOMCM(JOCLPKEJGPM, LDFDKFBCNIF: true, JOCLPKEJGPM < NHLLDNKMFMG);
	}

	private void BOFKFNHPBGC()
	{
		LGGFPJCAEEH.PNIJEOPHBEE();
		HHKHLCDLMIH = null;
	}

	public void GFFFNANFJHM(bool IKJOHEINOBO)
	{
		AGPDFDOLINH?.LIKJEBHKJPC(IKJOHEINOBO);
	}

	[CompilerGenerated]
	private void JPGALJELKCA()
	{
		ALGGPKJMKLE = null;
	}

	private void JLGGPGKENNI()
	{
		PFHGNPPMEMC.KJKHOEOBEPE(KKGEHCPMFDC.OICGMEGOGCJ);
		KIEABEFDMGM.KJKHOEOBEPE(JLDANEKNAAH: false);
		LGGFPJCAEEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		LPIMHGAPMPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ONAINIKOKHH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void IMMKMILNJCI()
	{
		if (AGPDFDOLINH != null)
		{
			AGPDFDOLINH.MHEEICBDOEE();
			LPIMHGAPMPC.PNIJEOPHBEE();
			AGPDFDOLINH = null;
		}
		if (NNFMDEOIFLN != null)
		{
			NNFMDEOIFLN.MHEEICBDOEE();
			ONAINIKOKHH.PNIJEOPHBEE();
			NNFMDEOIFLN = null;
		}
	}

	private void HPGFOIMBOID(int JOCLPKEJGPM, bool LDFDKFBCNIF = false)
	{
		HPGFOIMBOID(JOCLPKEJGPM, JOCLPKEJGPM, LDFDKFBCNIF);
	}

	public void GGMBBFPLMHH()
	{
		FODPOOJEFCL(KGLHBNLBMMA: false);
		OAJFINPEKCJ();
		if (EJGCOLHEKKL != null)
		{
			EJGCOLHEKKL.CMDIPCEEPHO();
			EJGCOLHEKKL = null;
		}
		if (FKHBCFFIIAC != null)
		{
			FKHBCFFIIAC.Kill();
			FKHBCFFIIAC = null;
		}
		CanvasGroup component = OEOOKJEPIAB.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 0f;
		}
		OEOOKJEPIAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIELBLPBLKC?.ResetTrigger("HPLoss");
		if (JBDMBEOBEPL != null)
		{
			JBDMBEOBEPL.alpha = 0f;
		}
		Image bBIECMPHPKF = BBIECMPHPKF;
		if ((object)bBIECMPHPKF != null)
		{
			bBIECMPHPKF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		IIELBLPBLKC?.ResetTrigger("ArmorLoss");
		bool flag = KKGEHCPMFDC.IDIBGEAPEPG > 0;
		KIEABEFDMGM.KJKHOEOBEPE(flag);
		OEICPOEFDGI(flag ? KKGEHCPMFDC.LJDKILEEHKI : 0f);
		FNOCMEMHOOJ = uint.MaxValue;
		FPNPPHIPMGF(ECACABAAFDJ: true);
	}

	private void OAJFINPEKCJ()
	{
		GABPHPJGEIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ADODJDFONAJ || KKGEHCPMFDC == null || !KKGEHCPMFDC.ABLGHFNJILN || KKGEHCPMFDC.IBAGKHCNEMF == JNPPBMJHIBP.None)
		{
			AGPDFDOLINH?.AGHHMENBCAK(IDJOLHPECMD: false);
			ADODJDFONAJ = false;
		}
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		NNFMDEOIFLN?.LCICEPNFNDK(ANONFFFAHIH.EJCBMNDMHIE);
		if (CMKLIOPHPCB == null && DIGBPALPCIE != null)
		{
			MLLNNPOCEDM.transform.position = DIGBPALPCIE(KKGEHCPMFDC.OMOEJCDELDP);
			if (AGPDFDOLINH != null && KKGEHCPMFDC.HDAJGJHHFBC)
			{
				AGPDFDOLINH.GLIOLBKKDPA(DIGBPALPCIE(KKGEHCPMFDC.IGKBCNJKIFD));
			}
		}
	}

	private void LHKGNEKDMGN(float FCBMFPEBIKL, float MIMJLNIBKNC)
	{
		if (!(BBIECMPHPKF == null) && !(DKHLICBANIK == null))
		{
			RectTransform rectTransform = GOEEAGAAGKB.transform as RectTransform;
			if (!(rectTransform == null))
			{
				float width = rectTransform.rect.width;
				float num = width * MIMJLNIBKNC;
				float num2 = (0f - width) / 2f;
				float num3 = width * (FCBMFPEBIKL - MIMJLNIBKNC);
				DKHLICBANIK.sizeDelta = new Vector2(num3, DKHLICBANIK.sizeDelta.y);
				DKHLICBANIK.anchoredPosition = new Vector2(num2 + num + num3 / 2f, DKHLICBANIK.anchoredPosition.y);
				BBIECMPHPKF.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public void GNPBBHMMAKN()
	{
		KKGEHCPMFDC.AAECOKILADP.BKLNOBHICGJ(IFIPBJPFAPE);
		GGMBBFPLMHH();
		DKDGOPKOOGE();
		if (KKGEHCPMFDC.DJBMACBOGOD)
		{
			OENJGOMDGGL();
			JLGGPGKENNI();
			HPGFOIMBOID(KKGEHCPMFDC.NDLCNIDOGAJ);
			IONPFMPNALK();
			return;
		}
		bool flag = KKGEHCPMFDC.IOENGBGCDAL && !KKGEHCPMFDC.ABLGHFNJILN;
		NLKOIMAPLOP(flag);
		if (KKGEHCPMFDC.ABLGHFNJILN)
		{
			OENJGOMDGGL();
			BBPLGHJBEKK().LPPAJJGAGKC(KKGEHCPMFDC.IBAGKHCNEMF, KKGEHCPMFDC.NJFPJFFGPBE, KKGEHCPMFDC.DCGPIDNMNCJ);
			return;
		}
		LKJLFBHLGIO();
		if (KKGEHCPMFDC.PEEMMOOCIEB)
		{
			if (flag)
			{
				IAEJDMFBLHA();
			}
			else
			{
				MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			MOEBNOOOBAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OENJGOMDGGL();
		HPGFOIMBOID(KKGEHCPMFDC.NDLCNIDOGAJ);
		LKNLPGCFGBL(KKGEHCPMFDC.CJOCCAMJIHP);
		COEPPEKFPJK(KKGEHCPMFDC.CJOCCAMJIHP);
		CKOIIDKOMCM(KKGEHCPMFDC.DABJOKIMEAE);
		KPBLPCBPFBI(KKGEHCPMFDC.PNJBKICKDLH, KKGEHCPMFDC.NPJNDCIOGLN, KKGEHCPMFDC.BKPCDPBMIGD);
		NLKOIMAPLOP(flag);
		IONPFMPNALK();
	}

	private void JMMPHJNDPOB()
	{
		if (MECILJPHOKE == 0)
		{
			HHKHLCDLMIH.KCEIBOKCOJG(int.MaxValue);
			return;
		}
		int jJDBINEHHEK = LBKIEKEGODH.EJCGNPBBADP(KKGEHCPMFDC.ACJJFPBKIKB(MECILJPHOKE));
		HHKHLCDLMIH.KCEIBOKCOJG(jJDBINEHHEK);
	}

	private void MBIGBIAMJDM(JNPPBMJHIBP DCNCKLOKFJM)
	{
		if (KKGEHCPMFDC.ABLGHFNJILN && CMKLIOPHPCB == null)
		{
			if (DCNCKLOKFJM == JNPPBMJHIBP.None)
			{
				AGPDFDOLINH?.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			IONPFMPNALK();
		}
	}

	public void IFIPBJPFAPE(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		HPGFOIMBOID(JOCLPKEJGPM, NHLLDNKMFMG, LDFDKFBCNIF: true);
	}

	public JBOKEIEKIDD(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KACPIPPAIJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HpValue");
		GANNFJBHKKE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HpChange");
		KIEABEFDMGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Shield");
		GOEEAGAAGKB = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSmooth_Shield");
		LGGFPJCAEEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Element");
		OEOOKJEPIAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HpLoss");
		PCGFHGKNHFK = OEOOKJEPIAB.rectTransform;
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LPIMHGAPMPC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Bubble");
		EBPOFLJGDIC.DEEGNNPPAOH<ScrollListChild>("mChild_Quest", out GABPHPJGEIJ, GFNKLLBLKLK: false);
		ONAINIKOKHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Chat");
		PIKOINCEOPC = EBPOFLJGDIC.GMBACJEEACH<SlotItemConfig>("mMono_SlotConfig");
		MOEBNOOOBAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_EnemyLvRoot");
		PFHGNPPMEMC = KACPIPPAIJB.transform.parent?.parent?.gameObject;
		MLOABHJEPEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Name");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FAACDHKLGPN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shield");
		AMNDOCFFENB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ShieldBg");
		CMMNCFGCJOC();
		Transform transform = ((KIEABEFDMGM != null) ? KIEABEFDMGM.Find("Root/Img_AromorLoss") : null);
		if (transform != null)
		{
			BBIECMPHPKF = transform.GetComponent<Image>();
			DKHLICBANIK = transform as RectTransform;
			JBDMBEOBEPL = transform.GetComponent<CanvasGroup>();
		}
	}

	[CompilerGenerated]
	private float OHKDGLAFKKD()
	{
		return BPONDGJACED;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (CMKLIOPHPCB != null)
		{
			CMKLIOPHPCB.CMDIPCEEPHO();
			CMKLIOPHPCB = null;
		}
		if (ECACABAAFDJ && KKGEHCPMFDC != null && DIGBPALPCIE != null)
		{
			MLLNNPOCEDM.transform.position = DIGBPALPCIE(KKGEHCPMFDC.OMOEJCDELDP);
		}
		IIELBLPBLKC.ResetTrigger("FadeOut");
		IIELBLPBLKC.SetTrigger("FadeIn");
		MLLNNPOCEDM.SetActive(ECACABAAFDJ);
	}

	private void ADAPIJOPOJG(uint IHCHOJFOAAJ)
	{
		float mKLGCENPBKL = (float)LKPKEOCIFAI.GGDABIOELMM.GetDataById(IHCHOJFOAAJ).GDGOIGINGIB * 0.001f;
		ADAPIJOPOJG(IHCHOJFOAAJ, mKLGCENPBKL);
	}

	private void ADAPIJOPOJG(string IDEKEJKJHCI, float LMPKNNDBFFF)
	{
		if (KKGEHCPMFDC.IBAGKHCNEMF == JNPPBMJHIBP.None || !KKGEHCPMFDC.ABLGHFNJILN)
		{
			HLDDHADBIOC hLDDHADBIOC = PKFODMFMBEP();
			hLDDHADBIOC.ADAPIJOPOJG(IDEKEJKJHCI);
			hLDDHADBIOC.CAHHANAPPPC(LMPKNNDBFFF, PGBJHNLLFLJ);
		}
	}

	private void COEPPEKFPJK(int JJDBINEHHEK)
	{
		if (!(AMNDOCFFENB == null) && !(AMNDOCFFENB.material == null))
		{
			Material material = AMNDOCFFENB.material;
			int num = Mathf.CeilToInt((float)JJDBINEHHEK / 1000f);
			material.SetFloat(IOBHLGHKBAP, num);
			if (JJDBINEHHEK > 0)
			{
				material.EnableKeyword("_DYNATTR_MODEL");
				material.SetFloat(EJMJNEHBELF, 6f);
			}
			else
			{
				material.DisableKeyword("_DYNATTR_MODEL");
				material.SetFloat(EJMJNEHBELF, 0f);
			}
		}
	}

	[CompilerGenerated]
	private void BBECGJIKHAI()
	{
		FKHBCFFIIAC = null;
	}

	public void BGEOHDGJPOC()
	{
		if (FAACDHKLGPN != null && EFFHHGALKBJ != null)
		{
			FAACDHKLGPN.material = EFFHHGALKBJ;
		}
		if (FPFNEOCLEMP != null)
		{
			UnityEngine.Object.Destroy(FPFNEOCLEMP);
			FPFNEOCLEMP = null;
		}
		EFFHHGALKBJ = null;
		if (AMNDOCFFENB != null && GHKNONFKICH != null)
		{
			AMNDOCFFENB.material = GHKNONFKICH;
		}
		if (DFIPACEOPEP != null)
		{
			UnityEngine.Object.Destroy(DFIPACEOPEP);
			DFIPACEOPEP = null;
		}
		GHKNONFKICH = null;
	}

	private void LKNLPGCFGBL(int JJDBINEHHEK)
	{
		if (!(FAACDHKLGPN == null) && !(FAACDHKLGPN.material == null))
		{
			Material material = FAACDHKLGPN.material;
			int num = Mathf.CeilToInt((float)JJDBINEHHEK / 1000f);
			material.SetFloat(IOBHLGHKBAP, num);
			if (JJDBINEHHEK > 0)
			{
				material.EnableKeyword("_DYNATTR_MODEL");
				material.SetFloat(EJMJNEHBELF, 6f);
			}
			else
			{
				material.DisableKeyword("_DYNATTR_MODEL");
				material.SetFloat(EJMJNEHBELF, 0f);
			}
		}
	}
}
