using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBMIBOGDJJN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class PEENPAFJKFP
	{
		public uint GICFPAGICGE;

		public PEENPAFJKFP()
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

	private sealed class MDJIHGGACBH
	{
		[CompilerGenerated]
		private sealed class FJEBHGONCNE
		{
			public float animationProgress;

			public Action onHalfway;

			public MDJIHGGACBH _003C_003E4__this;

			public Action onComplete;

			public float startAngle;

			public float targetAngle;

			public float startFillAmount;

			internal void JDCOFDDLOCG(float value)
			{
				animationProgress = value;
				HMGCECOCJNP(value);
			}

			internal void HMGCECOCJNP(float value)
			{
				float z = Mathf.LerpUnclamped(startAngle, targetAngle, value);
				Vector3 localEulerAngles = new Vector3(0f, 0f, z);
				_003C_003E4__this.LBMDKELPLAG.rectTransform.localEulerAngles = localEulerAngles;
				_003C_003E4__this.LBMDKELPLAG.fillAmount = Mathf.LerpUnclamped(startFillAmount, 0f, value);
				_003C_003E4__this.KLAHABGNFBK.localEulerAngles = localEulerAngles;
			}

			internal void HBDOMPMNKIP()
			{
				onHalfway();
			}

			public FJEBHGONCNE()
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

			internal float FEHKHEHEMHH()
			{
				return animationProgress;
			}

			internal void LJKHJIPKIAK()
			{
				HMGCECOCJNP(1f);
				_003C_003E4__this.NPCHHNHDMCO = null;
				onComplete?.Invoke();
			}
		}

		private readonly Image LBMDKELPLAG;

		private readonly Animator LPOOFHFENEG;

		private readonly Transform KLAHABGNFBK;

		private Tween NPCHHNHDMCO;

		public void PADJHECFOCO(float CDDIJBKAPEL, float DEFOAMHMDLH, float MKLGCENPBKL, Ease IBCPGDGGKBE, Action NBMEINEPCOJ, Action ONJKPHCOPKN = null)
		{
			FJEBHGONCNE CS_0024_003C_003E8__locals17 = new FJEBHGONCNE();
			CS_0024_003C_003E8__locals17.onHalfway = ONJKPHCOPKN;
			CS_0024_003C_003E8__locals17._003C_003E4__this = this;
			CS_0024_003C_003E8__locals17.onComplete = NBMEINEPCOJ;
			CS_0024_003C_003E8__locals17.startAngle = CDDIJBKAPEL;
			OFCHJEBIIKP();
			LPOOFHFENEG.SetTrigger("TimeChange");
			DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
			MKLGCENPBKL = Mathf.Max(0.01f, MKLGCENPBKL);
			CS_0024_003C_003E8__locals17.animationProgress = 0f;
			CS_0024_003C_003E8__locals17.startFillAmount = LBMDKELPLAG.fillAmount;
			CS_0024_003C_003E8__locals17.targetAngle = CS_0024_003C_003E8__locals17.startAngle - DEFOAMHMDLH * 360f;
			CS_0024_003C_003E8__locals17.HMGCECOCJNP(0f);
			TweenerCore<float, float, FloatOptions> t = DOTween.To(() => CS_0024_003C_003E8__locals17.animationProgress, (float value) =>
			{
				CS_0024_003C_003E8__locals17.animationProgress = value;
				CS_0024_003C_003E8__locals17.HMGCECOCJNP(value);
			}, 1f, MKLGCENPBKL).SetEase(IBCPGDGGKBE);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(t);
			if (CS_0024_003C_003E8__locals17.onHalfway != null)
			{
				sequence.InsertCallback(MKLGCENPBKL * 0.5f, () =>
				{
					CS_0024_003C_003E8__locals17.onHalfway();
				});
			}
			NPCHHNHDMCO = sequence.OnComplete(() =>
			{
				CS_0024_003C_003E8__locals17.HMGCECOCJNP(1f);
				CS_0024_003C_003E8__locals17._003C_003E4__this.NPCHHNHDMCO = null;
				CS_0024_003C_003E8__locals17.onComplete?.Invoke();
			});
		}

		public void OFCHJEBIIKP()
		{
			if (NPCHHNHDMCO != null)
			{
				NPCHHNHDMCO.Kill();
				NPCHHNHDMCO = null;
			}
		}

		public MDJIHGGACBH(Image LBMDKELPLAG, Transform KLAHABGNFBK, Animator LPOOFHFENEG)
		{
			this.LBMDKELPLAG = LBMDKELPLAG;
			this.LPOOFHFENEG = LPOOFHFENEG;
			this.KLAHABGNFBK = KLAHABGNFBK;
		}
	}

	[CompilerGenerated]
	private sealed class IIAGMCCMFFN
	{
		public JBMIBOGDJJN _003C_003E4__this;

		public float showProgress;

		public IIAGMCCMFFN()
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

		internal void HCGDNKAIAJB(int errorCode)
		{
			_003C_003E4__this.BOICJHPHMFC(errorCode, showProgress);
		}
	}

	private const uint CEDKEFJLJND = 1u;

	private const uint JDPFPBBLMJG = 2u;

	private const uint MMHILHNNJKB = 3u;

	private const float GKMDJMMBOBC = 1440f;

	private const float JILJCJLMEOG = 2.4f;

	private const Ease JDMACNNFMMH = Ease.Linear;

	private float DOOFGPJMAJD;

	private bool IOGKIECMKII;

	private Color BPBDKIHPAKF = new Color(1f, 1f, 1f, 1f);

	private Color ADEAOHLFNAJ = new Color(1f, 1f, 1f, 0.2f);

	private MDJIHGGACBH KJBHFDMGPDE;

	private CanvasGroup GKMCGDBEFJA;

	private bool CFFLAAMMOIA;

	private NBFHGAPMCPO CIOOPPOKOKJ;

	private uint EPCKFPPLEFC;

	private bool ALPMGEKAELG;

	private float DFKJOFBPBKH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GCOAFIOCDJL;

	private Text CPHAOAJELPD;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private GFButton BMJIEFINFDM;

	private Button AHPKDCHMMLK;

	private Button OMFMGBIJFIM;

	private ScrollListChild FAALMOIFKAC;

	private UIRadialProgressInput PILMJLPJJPB;

	private RectTransform JKOHDPMFACP;

	private Image MADPLHPMFOF;

	private Image NALKCKFJMIJ;

	private Image BKIONMAOIGH;

	private RectTransform KLINPGCDKGO;

	private RectTransform MKHIDAGGAKH;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private RectTransform HCLKAEMHKOC;

	private RectTransform CELCJNLKPAD;

	private Image FDDNLABEAGE;

	private Image GOKPAFEALHN;

	private Image HJNDJLGJPCO;

	private Image PCAECGECFNC;

	private RectTransform HALGMLJHBGH;

	private Image JPNJKMDBKIB;

	private Image LKDDFFCDNLM;

	private Image NGKDILHCKEA;

	private Text HOCBFALEKIO;

	private ScrollListChild KAJIADBBMCL;

	private Animator KNLOEPNJDIK;

	private RectTransform CJFGBEHPGAK;

	private Image GGHALAHIFDC;

	private Image IJMFAJNPLEL;

	private RectTransform NHEOINGCDGK;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void FJBLEODFGGJ(Image HOLIGFLIEDK, bool AEGBDPPNNHC)
	{
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (!CFFLAAMMOIA)
		{
			OBBAHOMKLNP();
		}
	}

	public float NBIOBJLNHFJ(float DEFOAMHMDLH)
	{
		float value = 0.00069444446f;
		DEFOAMHMDLH = Mathf.Clamp01(DEFOAMHMDLH);
		value = Mathf.Clamp(value, 0.0001f, 1f);
		if (DEFOAMHMDLH <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(Mathf.Floor(DEFOAMHMDLH / value) * value);
	}

	private void MGODLNANOEB()
	{
		if (CFFLAAMMOIA)
		{
			CFFLAAMMOIA = false;
			DOOFGPJMAJD = 0f;
			BIHNLABHMLM();
		}
	}

	private void BOPJBOIMDJF()
	{
		KAJIADBBMCL.PNIJEOPHBEE();
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, GMPCEBHIIIA> item in Singleton<MHJIIPMGNOD>.Instance.MKMFIENDKAH)
		{
			if (LKPKEOCIFAI.DJINGMJOLJH.GetDataById(item.Key).JGKEJECDMNF)
			{
				list.Add(item.Key);
			}
		}
		list = list.OrderBy((uint o) => o).ToList();
		uint aLMPOHCJOPK = 0u;
		foreach (uint item2 in list)
		{
			NKNJPIHGHHA nKNJPIHGHHA = new NKNJPIHGHHA(KAJIADBBMCL.DADLGCOOECC());
			aLMPOHCJOPK = item2;
			nKNJPIHGHHA.PKBKGFGNFBL(item2, Singleton<MHJIIPMGNOD>.Instance.MKMFIENDKAH.get_Item(item2));
		}
		ABBNLNFCFOE(aLMPOHCJOPK);
	}

	public float GPCOJMMNGNM(float DAMOFKMHDKB)
	{
		float num = (12f * 60f - DAMOFKMHDKB) * 0.25f;
		num %= 360f;
		if (num > 180f)
		{
			num -= 360f;
		}
		if (num <= -180f)
		{
			num += 360f;
		}
		return num;
	}

	private void IDNCEBFKAFH(bool NGADOECMJMP)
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

	private bool NGCJPEDGJGK(float CONEILLICCH, float JCECOLIPJCB, float FNGFBFHOLFA)
	{
		float num = Mathf.Repeat(JCECOLIPJCB - CONEILLICCH, 360f);
		float num2 = Mathf.Repeat(FNGFBFHOLFA - CONEILLICCH, 360f);
		if (num2 > 0f)
		{
			return num2 <= num;
		}
		return false;
	}

	private void ABBNLNFCFOE(uint ALMPOHCJOPK)
	{
		IJMFAJNPLEL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GGHALAHIFDC.KJKHOEOBEPE(JLDANEKNAAH: false);
		NHEOINGCDGK.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.LBHOKCBGFIC);
		if (ALMPOHCJOPK == 0)
		{
			NHEOINGCDGK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.MKMFIENDKAH.Count <= 0)
		{
			Debug.LogWarning("天气数据异常，跳过显示");
			HOCBFALEKIO.text = "天气异常";
			return;
		}
		GMPCEBHIIIA gMPCEBHIIIA = Singleton<MHJIIPMGNOD>.Instance.MKMFIENDKAH.get_Item(ALMPOHCJOPK);
		uint num = gMPCEBHIIIA.HJAJDIOHKIK;
		uint val = gMPCEBHIIIA.OHDPBEGBBPK;
		BBEOHKGEHIK dataById = LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(num);
		val = Math.Max(val, 60u);
		if (dataById.JHJGNEGIBHF)
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(2006040, DKPKAKAEJLO.JKANBNOHAHP(val));
			IJMFAJNPLEL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(2006039, DKPKAKAEJLO.JKANBNOHAHP(val));
			GGHALAHIFDC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void BIHNLABHMLM()
	{
		KJBHFDMGPDE.OFCHJEBIIKP();
		IDNCEBFKAFH(NGADOECMJMP: true);
		LJMDEIEDCAO();
		MADPLHPMFOF.fillAmount = 0f;
		Vector3 localEulerAngles = new Vector3(0f, 0f, GPCOJMMNGNM(Singleton<MHJIIPMGNOD>.Instance.EOFKBAMEDIH));
		DFKJOFBPBKH = GPCOJMMNGNM(Singleton<MHJIIPMGNOD>.Instance.EOFKBAMEDIH);
		PILMJLPJJPB.INFDFPFJLGJ(GPCOJMMNGNM(Singleton<MHJIIPMGNOD>.Instance.EOFKBAMEDIH));
		MADPLHPMFOF.transform.localEulerAngles = localEulerAngles;
		BKIONMAOIGH.transform.localEulerAngles = localEulerAngles;
		CJFGBEHPGAK.transform.localEulerAngles = localEulerAngles;
		CPHAOAJELPD.text = "-";
		LDIMAGLOLCN.text = "-";
		NBFHGAPMCPO nBFHGAPMCPO = MHJIIPMGNOD.PIDGDOOLADI(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC);
		GCOAFIOCDJL.text = MHJIIPMGNOD.LEOLMKJOLIN(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC);
		GMKMFJMJLDD.text = nBFHGAPMCPO.LOFOELMBDBM.EFBNCCHMFCE;
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
		CELCJNLKPAD.KJKHOEOBEPE(JLDANEKNAAH: false);
		IOGKIECMKII = true;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		HALGMLJHBGH.KJKHOEOBEPE(JLDANEKNAAH: true);
		BIHNLABHMLM();
		BOPJBOIMDJF();
	}

	private void ODGOFGKMPEJ(float CONEILLICCH, float JCECOLIPJCB)
	{
		FJBLEODFGGJ(FDDNLABEAGE, NGCJPEDGJGK(CONEILLICCH, JCECOLIPJCB, 0f));
		FJBLEODFGGJ(GOKPAFEALHN, NGCJPEDGJGK(CONEILLICCH, JCECOLIPJCB, 90f));
		FJBLEODFGGJ(HJNDJLGJPCO, NGCJPEDGJGK(CONEILLICCH, JCECOLIPJCB, 180f));
		FJBLEODFGGJ(PCAECGECFNC, NGCJPEDGJGK(CONEILLICCH, JCECOLIPJCB, 270f));
	}

	public JBMIBOGDJJN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EPCKFPPLEFC = (MMCIMBBDCPD.CEGOMBCLFEM as PEENPAFJKFP)?.GICFPAGICGE ?? 0;
		PILMJLPJJPB.CBOLAIGEPPC(DOPNDNCHIAB: true);
		KJBHFDMGPDE = new MDJIHGGACBH(MADPLHPMFOF, CJFGBEHPGAK, KNLOEPNJDIK);
		GKMCGDBEFJA = MLLNNPOCEDM.GetComponent<CanvasGroup>();
		if (GKMCGDBEFJA == null)
		{
			GKMCGDBEFJA = MLLNNPOCEDM.AddComponent<CanvasGroup>();
		}
		DLOFEACKEEJ();
	}

	public void LJMDEIEDCAO()
	{
		JKHHJLMJNDP(NALKCKFJMIJ);
		JKHHJLMJNDP(JPNJKMDBKIB);
		JKHHJLMJNDP(LKDDFFCDNLM);
		LKPKEOCIFAI.OODILOLLFGA.ForcePreLoadAll();
		foreach (NBFHGAPMCPO item in LKPKEOCIFAI.OODILOLLFGA.GetList())
		{
			Image image = CLGGEGOFJIC(item.IHCHOJFOAAJ);
			TimeSpan result;
			TimeSpan result2;
			if (image == null)
			{
				Debug.LogWarning($"未找到昼夜时间段对应的进度条，id = {item.IHCHOJFOAAJ}");
			}
			else if (!TimeSpan.TryParse(item.ACFFDNHHDGH, out result) || !TimeSpan.TryParse(item.GINCOJIAGKC, out result2))
			{
				Debug.LogError($"昼夜时间格式错误，id = {item.IHCHOJFOAAJ}, start = {item.ACFFDNHHDGH}, end = {item.GINCOJIAGKC}");
			}
			else
			{
				HCECABCPMOH(image, result, result2);
			}
		}
	}

	private void DNOOHMMFJDN()
	{
		BOPJBOIMDJF();
	}

	private void HCECABCPMOH(Image HOLIGFLIEDK, TimeSpan BKAHDCCPEHL, TimeSpan JIOKLLGBMKC)
	{
		float num = Mathf.Repeat((float)BKAHDCCPEHL.TotalMinutes, 1440f);
		float num2 = Mathf.Repeat(Mathf.Repeat((float)JIOKLLGBMKC.TotalMinutes, 1440f) - num, 1440f);
		if (Mathf.Approximately(num2, 0f))
		{
			num2 = 1440f;
		}
		HOLIGFLIEDK.type = Image.Type.Filled;
		HOLIGFLIEDK.fillMethod = Image.FillMethod.Radial360;
		HOLIGFLIEDK.fillOrigin = 2;
		HOLIGFLIEDK.fillClockwise = true;
		HOLIGFLIEDK.fillAmount = num2 / 1440f;
		HOLIGFLIEDK.rectTransform.localEulerAngles = new Vector3(0f, 0f, GPCOJMMNGNM(num));
	}

	private void BOICJHPHMFC(int JENJHNLHGFO, float BKIKBADCJJP)
	{
		if (!CFFLAAMMOIA)
		{
			return;
		}
		if (JENJHNLHGFO == -1000001)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9700105);
			CELCJNLKPAD.KJKHOEOBEPE(JLDANEKNAAH: false);
			KJBHFDMGPDE.PADJHECFOCO(DFKJOFBPBKH, BKIKBADCJJP, 2.4f, Ease.Linear, MGODLNANOEB, DNOOHMMFJDN);
			NBFHGAPMCPO nBFHGAPMCPO = MHJIIPMGNOD.PIDGDOOLADI(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC);
			bool flag = BFLLKLGICDN();
			if ((flag || nBFHGAPMCPO.IHCHOJFOAAJ == 3 == (CIOOPPOKOKJ.IHCHOJFOAAJ == 3)) && (EPCKFPPLEFC == 0 || ALPMGEKAELG == flag))
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(1f, () =>
			{
				OBBAHOMKLNP();
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object o) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
					{
					});
				});
			});
		}
		else
		{
			CFFLAAMMOIA = false;
			IDNCEBFKAFH(NGADOECMJMP: true);
		}
	}

	private Image CLGGEGOFJIC(uint IHCHOJFOAAJ)
	{
		return IHCHOJFOAAJ switch
		{
			1u => JPNJKMDBKIB, 
			2u => LKDDFFCDNLM, 
			3u => NALKCKFJMIJ, 
			_ => null, 
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		CFFLAAMMOIA = false;
		KJBHFDMGPDE.OFCHJEBIIKP();
	}

	private float KCBGDIBMAIO(float DHGMFPJDFNG)
	{
		float num = 0f - DHGMFPJDFNG;
		num %= 360f;
		if (num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (IOGKIECMKII && PILMJLPJJPB.NAEJIDJEDKH != DOOFGPJMAJD)
		{
			DOOFGPJMAJD = PILMJLPJJPB.NAEJIDJEDKH;
			JONMCMPPKML(DOOFGPJMAJD);
		}
	}

	private bool BFLLKLGICDN()
	{
		if (EPCKFPPLEFC == 0)
		{
			return false;
		}
		GMPCEBHIIIA gMPCEBHIIIA = Singleton<MHJIIPMGNOD>.Instance.EKDPDIHDOJH(EPCKFPPLEFC);
		if (gMPCEBHIIIA == null)
		{
			return false;
		}
		return LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(gMPCEBHIIIA.HJAJDIOHKIK, ignoreEmpty: true)?.JHJGNEGIBHF ?? false;
	}

	private void JONMCMPPKML(float DOOFGPJMAJD)
	{
		float num = NBIOBJLNHFJ(DOOFGPJMAJD);
		MADPLHPMFOF.fillAmount = num;
		float num2 = PILMJLPJJPB.NLLPELMBOHJ(num);
		Vector3 localEulerAngles = new Vector3(0f, 0f, num2);
		BKIONMAOIGH.transform.localEulerAngles = localEulerAngles;
		uint num3 = (uint)((float)Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC + num * 86400f);
		if (num3 > 86400)
		{
			num3 -= 86400;
		}
		NBFHGAPMCPO nBFHGAPMCPO = MHJIIPMGNOD.PIDGDOOLADI(num3);
		CPHAOAJELPD.text = MHJIIPMGNOD.LEOLMKJOLIN(num3);
		LDIMAGLOLCN.text = nBFHGAPMCPO.LOFOELMBDBM.EFBNCCHMFCE;
		if (num == 0f)
		{
			HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			CELCJNLKPAD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
			CELCJNLKPAD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		KCBGDIBMAIO(DFKJOFBPBKH);
		KCBGDIBMAIO(num2);
		CGBMGEDJEOK.GIHGGCIHBLK(9700104);
	}

	private void JKHHJLMJNDP(Image HOLIGFLIEDK)
	{
		if (!(HOLIGFLIEDK == null))
		{
			HOLIGFLIEDK.fillAmount = 0f;
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		CPHAOAJELPD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Adjust");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BMJIEFINFDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dropdown");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PILMJLPJJPB = EBPOFLJGDIC.GMBACJEEACH<UIRadialProgressInput>("mUIRadialProgressInput_GrpProgress");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		MADPLHPMFOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress2");
		NALKCKFJMIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress1");
		BKIONMAOIGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow");
		KLINPGCDKGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScreenList");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		CELCJNLKPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnConfirm");
		FDDNLABEAGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconDay");
		GOKPAFEALHN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconSunset");
		HJNDJLGJPCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconNight");
		PCAECGECFNC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconSunrise");
		HALGMLJHBGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArea");
		JPNJKMDBKIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressDay");
		LKDDFFCDNLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressSunrise");
		NGKDILHCKEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Day");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		GGHALAHIFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgNormal");
		IJMFAJNPLEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgSpecial");
		NHEOINGCDGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint_1");
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		IIAGMCCMFFN CS_0024_003C_003E8__locals6 = new IIAGMCCMFFN();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CFFLAAMMOIA)
		{
			return;
		}
		CS_0024_003C_003E8__locals6.showProgress = NBIOBJLNHFJ(DOOFGPJMAJD);
		if (!(CS_0024_003C_003E8__locals6.showProgress <= 0f))
		{
			uint nIIFDJDJMNP = (uint)(86400f * CS_0024_003C_003E8__locals6.showProgress);
			CFFLAAMMOIA = true;
			IDNCEBFKAFH(NGADOECMJMP: false);
			CIOOPPOKOKJ = MHJIIPMGNOD.PIDGDOOLADI(Singleton<MHJIIPMGNOD>.Instance.JICNCBDEDPC);
			ALPMGEKAELG = BFLLKLGICDN();
			Singleton<MHJIIPMGNOD>.Instance.DGGKIIMBBGH(nIIFDJDJMNP, (int errorCode) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BOICJHPHMFC(errorCode, CS_0024_003C_003E8__locals6.showProgress);
			});
		}
	}

	[CompilerGenerated]
	private void AHDBCDOGPFJ()
	{
		OBBAHOMKLNP();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(1f, () =>
			{
			});
		});
	}
}
