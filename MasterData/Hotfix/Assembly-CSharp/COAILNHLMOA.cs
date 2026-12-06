using Animancer;
using UnityEngine;

public sealed class COAILNHLMOA : NIDNNLOIEEE
{
	private enum DKLJLMOLOAO
	{
		None,
		Forbidden,
		Stalled,
		InProgress,
		StandInactive,
		NoFacingPoint,
		WithinTolerance,
		ChaseCutoff
	}

	private sealed class KEGNNFNIFCJ
	{
		private bool NFKCPPNGOAD;

		private float KPEDNOAIGEA;

		private bool BFOFKFJECOO;

		private bool MNAOPCLFDHD;

		private int MFIHJCCNJKB;

		private int JEFIFDIFOJC;

		internal bool PMKEJAGAGAG => NFKCPPNGOAD;

		internal bool MEKKDPMBKAN => JEFIFDIFOJC >= 3;

		internal bool GEAKONLPPHO => BFOFKFJECOO;

		internal bool ANIAFGEAEEI => MNAOPCLFDHD;

		internal bool ALPHFENEEGA
		{
			get
			{
				if (!BFOFKFJECOO)
				{
					return MNAOPCLFDHD;
				}
				return true;
			}
		}

		internal void NELBAFNHFAL()
		{
			BFOFKFJECOO = false;
		}

		internal void LMKAJNKPHBJ(float MKLGCENPBKL)
		{
			KPEDNOAIGEA = MKLGCENPBKL;
		}

		internal bool KKMMKEFBKBJ(float PHLIBECGKMO)
		{
			KPEDNOAIGEA -= PHLIBECGKMO;
			return KPEDNOAIGEA <= 0f;
		}

		internal void LPBMGGIGPKM()
		{
			BFOFKFJECOO = false;
			MNAOPCLFDHD = false;
			MFIHJCCNJKB = 0;
			JEFIFDIFOJC = 0;
		}

		internal void CKAHLPDJBGF()
		{
			NFKCPPNGOAD = true;
			KPEDNOAIGEA = float.MaxValue;
		}

		internal void CFDHPGJCMAB(bool PMFHLIAIJDI)
		{
			NFKCPPNGOAD = false;
			JEFIFDIFOJC++;
			if (!PMFHLIAIJDI)
			{
				MFIHJCCNJKB++;
				BFOFKFJECOO = true;
				if (MFIHJCCNJKB >= 2)
				{
					MNAOPCLFDHD = true;
				}
			}
		}

		public KEGNNFNIFCJ()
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

		internal void FDPIDEKMIHN()
		{
			NFKCPPNGOAD = false;
		}
	}

	private sealed class PGLBDMOMGPD
	{
		private const float PFCGJMMAHNC = 0.1f;

		private const float OOLMJCJIADC = 1f;

		private const float OLHAIMIHNLH = 3f;

		private readonly NOIBENINIII DNCPDCJEAIG;

		private AnimancerState AGJGCDIDOIH;

		private Vector3 BOHLFHDKLBG;

		private bool PDCBHLLACIG;

		internal bool GKINMJIBCBN => DNCPDCJEAIG.DIMLPEDMIBI?.NNGDJJABHDA != null;

		internal bool IICDKFNJBNI
		{
			get
			{
				if (AGJGCDIDOIH != null && AGJGCDIDOIH.IsValid)
				{
					return AGJGCDIDOIH.NormalizedTime >= 1f;
				}
				return false;
			}
		}

		internal float ODBEEEINGEE(float LJHGFNLKFAC, bool BDAJPKMHDKK)
		{
			KOGLJBPFAHL nNGDJJABHDA = DNCPDCJEAIG.DIMLPEDMIBI.NNGDJJABHDA;
			Vector3 bOHLFHDKLBG = DNCPDCJEAIG.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
			bOHLFHDKLBG.y = 0f;
			BOHLFHDKLBG = bOHLFHDKLBG;
			DNCPDCJEAIG.MNBPAODDDJG.GNNGNFPEMPB.HHMAJHLPDKB(GNAMGJEJLCM.UseStandRotate, GEGICPNHHCL.Rotation);
			if (BDAJPKMHDKK)
			{
				nNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Rotate);
				PDCBHLLACIG = true;
			}
			float num = DNCPDCJEAIG.JOHAFKBDFPB.HPHKPDEPOGL / 100f;
			AnimancerState animancerState = nNGDJJABHDA.PADJHECFOCO("Rotate", 0, 0f, null, null, num);
			nNGDJJABHDA.CJINIBIHACP(animancerState, LJHGFNLKFAC);
			AGJGCDIDOIH = animancerState;
			num = animancerState?.Speed ?? num;
			float b = ((animancerState != null && animancerState.Length > 0f) ? animancerState.Length : 1f);
			if (animancerState == null || !(animancerState.Length > 0f))
			{
				return Mathf.Min(Mathf.Max(0.01f, b) / Mathf.Max(0.01f, num), 3f);
			}
			return 3f;
		}

		internal PGLBDMOMGPD(NOIBENINIII AGFOOEIJDHF)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
		}

		internal void GFJCOCCCIJE()
		{
			KLEJAKJNEKA kLEJAKJNEKA = DNCPDCJEAIG.DIMLPEDMIBI;
			KOGLJBPFAHL kOGLJBPFAHL = kLEJAKJNEKA?.NNGDJJABHDA;
			if (kOGLJBPFAHL != null)
			{
				string text = kOGLJBPFAHL.IMDILDAHFMA(0);
				float iKALFBEIPAJ = Mathf.Max(kLEJAKJNEKA.KEKHHLLMHOM?.EPKAICDLDAG(text ?? string.Empty, "Idle", 0) ?? 0f, 0.1f);
				kOGLJBPFAHL.PADJHECFOCO("Idle", 0, iKALFBEIPAJ, null, null, 1f, LNHDGAIDPAK: true);
			}
		}

		internal void EHEEKPFDPJG()
		{
			AGJGCDIDOIH = null;
			DNCPDCJEAIG.MNBPAODDDJG.GNNGNFPEMPB.DDFFPKBKAHM(GNAMGJEJLCM.UseStandRotate);
			if (PDCBHLLACIG)
			{
				PDCBHLLACIG = false;
				KOGLJBPFAHL kOGLJBPFAHL = DNCPDCJEAIG.DIMLPEDMIBI?.NNGDJJABHDA;
				if (kOGLJBPFAHL != null)
				{
					kOGLJBPFAHL.CCJBKIFNNGC(EADPGMDHEOC.Rotate);
					DNCPDCJEAIG.HPMHAMDGPII?.FLFNHADCIIH?.MCDGJKBJGGO();
				}
			}
		}

		internal float OGMHKJMPLKM()
		{
			Vector3 bOHLFHDKLBG = BOHLFHDKLBG;
			Vector3 to = DNCPDCJEAIG.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
			to.y = 0f;
			if (bOHLFHDKLBG.sqrMagnitude < 0.0001f || to.sqrMagnitude < 0.0001f)
			{
				return 0f;
			}
			return Vector3.SignedAngle(bOHLFHDKLBG, to, Vector3.up);
		}
	}

	public const float NFMOCCPMPFK = 10f;

	private const float CFDJGEKDPIK = 5f;

	private const float PNKNPAENCFF = 25f;

	private const int HBGAAMDFKEF = 3;

	private readonly KEGNNFNIFCJ CLFOFPABCMD = new KEGNNFNIFCJ();

	private PGLBDMOMGPD LPEIDJECLJI;

	private bool PJKGBIFNDCL;

	public bool PMKEJAGAGAG => CLFOFPABCMD.PMKEJAGAGAG;

	public bool OJICPHLICCN
	{
		get
		{
			if (!CLFOFPABCMD.ALPHFENEEGA)
			{
				return CLFOFPABCMD.MEKKDPMBKAN;
			}
			return true;
		}
	}

	public bool PALAMGDBNIP
	{
		get
		{
			if (DNCPDCJEAIG.OONPPDDLLNL != null)
			{
				return DNCPDCJEAIG.OONPPDDLLNL.HKFFMBHPCLA;
			}
			return false;
		}
	}

	public void NBDKKFDCFAP()
	{
		CLFOFPABCMD.LPBMGGIGPKM();
	}

	private bool HPLPLMKEOED(Vector3? LKPEGFOMFGG, out float LJHGFNLKFAC)
	{
		LJHGFNLKFAC = 0f;
		Vector3 AFEANGCIHIP;
		if (LKPEGFOMFGG.HasValue)
		{
			AFEANGCIHIP = LKPEGFOMFGG.Value;
		}
		else
		{
			NCLDPPBFPJH oONPPDDLLNL = DNCPDCJEAIG.OONPPDDLLNL;
			if (oONPPDDLLNL == null || !oONPPDDLLNL.NNEBJEGKDMB(out AFEANGCIHIP))
			{
				return false;
			}
		}
		GEGBEOJGOOD gEGBEOJGOOD = DNCPDCJEAIG.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = AFEANGCIHIP - gEGBEOJGOOD.NNIKPDKALCI;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		LJHGFNLKFAC = LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, AFEANGCIHIP);
		return true;
	}

	public override void GCOIBHGFMOC()
	{
		FLKHFKCODLD();
		base.GCOIBHGFMOC();
	}

	private DKLJLMOLOAO JFIAEOMPIMN(Vector3? LKPEGFOMFGG, out float LJHGFNLKFAC)
	{
		LJHGFNLKFAC = 0f;
		if (FJBFCGGMCFN())
		{
			return DKLJLMOLOAO.Forbidden;
		}
		if (CLFOFPABCMD.PMKEJAGAGAG)
		{
			return DKLJLMOLOAO.InProgress;
		}
		if (CLFOFPABCMD.MEKKDPMBKAN)
		{
			return DKLJLMOLOAO.ChaseCutoff;
		}
		if (CLFOFPABCMD.ANIAFGEAEEI)
		{
			return DKLJLMOLOAO.Stalled;
		}
		if (!DNBDHDNKCIC())
		{
			return DKLJLMOLOAO.StandInactive;
		}
		if (!HPLPLMKEOED(LKPEGFOMFGG, out LJHGFNLKFAC))
		{
			return DKLJLMOLOAO.NoFacingPoint;
		}
		if (Mathf.Abs(LJHGFNLKFAC) <= 10f)
		{
			return DKLJLMOLOAO.WithinTolerance;
		}
		if (CLFOFPABCMD.GEAKONLPPHO)
		{
			if (Mathf.Abs(LJHGFNLKFAC) <= 25f)
			{
				return DKLJLMOLOAO.Stalled;
			}
			CLFOFPABCMD.NELBAFNHFAL();
		}
		return DKLJLMOLOAO.None;
	}

	public bool OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (!CLFOFPABCMD.PMKEJAGAGAG)
		{
			return false;
		}
		bool flag = CLFOFPABCMD.KKMMKEFBKBJ(PHLIBECGKMO);
		PJKGBIFNDCL = LPEIDJECLJI.IICDKFNJBNI | flag;
		return true;
	}

	public bool CMEHAGHHBEE(Vector3? LKPEGFOMFGG, bool BDAJPKMHDKK = true)
	{
		if (DNCPDCJEAIG == null || !DNCPDCJEAIG.IICLBAHAHAP)
		{
			return false;
		}
		DKLJLMOLOAO dKLJLMOLOAO = JFIAEOMPIMN(LKPEGFOMFGG, out var LJHGFNLKFAC);
		if (dKLJLMOLOAO == DKLJLMOLOAO.InProgress)
		{
			DNCPDCJEAIG.OONPPDDLLNL?.MPJNAMEADEC();
		}
		if (dKLJLMOLOAO != DKLJLMOLOAO.None)
		{
			return false;
		}
		if (LPEIDJECLJI.GKINMJIBCBN)
		{
			DNCPDCJEAIG.OONPPDDLLNL?.MPJNAMEADEC();
			DNCPDCJEAIG.HPMHAMDGPII?.FLFNHADCIIH?.IDLBIJPGCDD<IGBPNDDFDLM>()?.ACHLOHMFKOJ();
			CLFOFPABCMD.CKAHLPDJBGF();
			DNCPDCJEAIG.OONPPDDLLNL?.KFBFBPBGHHG(ECACABAAFDJ: true);
			if (BDAJPKMHDKK)
			{
				DNCPDCJEAIG.HPMHAMDGPII?.JMPFMEIHELG?.HOFNHGOGACB("FullBodyTurning", IMBDBDFDNLH: true);
			}
			CLFOFPABCMD.LMKAJNKPHBJ(LPEIDJECLJI.ODBEEEINGEE(LJHGFNLKFAC, BDAJPKMHDKK));
		}
		return true;
	}

	private void NENPJIDHFLM(bool JCKCPFOEIFK)
	{
		PJKGBIFNDCL = false;
		if (JCKCPFOEIFK)
		{
			float f = LPEIDJECLJI.OGMHKJMPLKM();
			CLFOFPABCMD.CFDHPGJCMAB(Mathf.Abs(f) >= 5f);
		}
		else
		{
			CLFOFPABCMD.FDPIDEKMIHN();
		}
		DNCPDCJEAIG.OONPPDDLLNL?.KFBFBPBGHHG(ECACABAAFDJ: false);
		DNCPDCJEAIG.HPMHAMDGPII?.JMPFMEIHELG?.HOFNHGOGACB("FullBodyTurning", IMBDBDFDNLH: false);
		LPEIDJECLJI.EHEEKPFDPJG();
		if (JCKCPFOEIFK)
		{
			LPEIDJECLJI.GFJCOCCCIJE();
		}
	}

	private bool DNBDHDNKCIC()
	{
		return (DNCPDCJEAIG.HPMHAMDGPII?.JMPFMEIHELG)?.HMJGALHBBFB<IGBPNDDFDLM>() ?? false;
	}

	public void IFNFLMDDEHI()
	{
		CLFOFPABCMD.LPBMGGIGPKM();
		if (CLFOFPABCMD.PMKEJAGAGAG)
		{
			NENPJIDHFLM(JCKCPFOEIFK: false);
		}
		DNCPDCJEAIG.DIMLPEDMIBI?.NNGDJJABHDA?.CCJBKIFNNGC(EADPGMDHEOC.Rotate);
	}

	public void POAJOBJACIN()
	{
		if (CLFOFPABCMD.PMKEJAGAGAG)
		{
			NENPJIDHFLM(JCKCPFOEIFK: false);
		}
		DNCPDCJEAIG?.OONPPDDLLNL?.CHBDNMMIKHP();
	}

	public void FLKHFKCODLD()
	{
		POAJOBJACIN();
		NBDKKFDCFAP();
	}

	public override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		LPEIDJECLJI = new PGLBDMOMGPD(DNCPDCJEAIG);
	}

	private bool FJBFCGGMCFN()
	{
		if (DNCPDCJEAIG.JOHAFKBDFPB != null)
		{
			return DNCPDCJEAIG.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Turn);
		}
		return false;
	}

	internal void BECDHHLDAPL()
	{
		if (CLFOFPABCMD.PMKEJAGAGAG && PJKGBIFNDCL)
		{
			NENPJIDHFLM(JCKCPFOEIFK: true);
		}
	}
}
