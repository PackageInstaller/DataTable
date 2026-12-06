using Animancer;
using UnityEngine;

public class IGBPNDDFDLM : NNPGLAJLNAD, LNCHMBEDHHA
{
	internal sealed class FOHKFBFIOBH
	{
		internal static bool JJFGGHEFGDM;

		private readonly IGBPNDDFDLM JCHMDFLIJAF;

		private bool PBLJPAJIPNG;

		private float DAJCDMAMFBD;

		private float KJCCGFFEBPG;

		internal FOHKFBFIOBH(IGBPNDDFDLM EIPIMJNNHOG)
		{
			JCHMDFLIJAF = EIPIMJNNHOG;
		}

		internal void LIJJPFCFLFP(float PHLIBECGKMO)
		{
			if (!JCHMDFLIJAF.HPLPLMKEOED(out var LJHGFNLKFAC))
			{
				KAFNEIJAPKK(PHLIBECGKMO);
				return;
			}
			JCHMDFLIJAF.IOJILAMIENP(LJHGFNLKFAC);
			if (JCHMDFLIJAF.HPLPLMKEOED(out LJHGFNLKFAC) && !IJBPPIOEGIF())
			{
				ABGDELHOBGB(LJHGFNLKFAC);
				KAFNEIJAPKK(PHLIBECGKMO);
			}
		}

		internal void PGPINEPFJAJ(bool EMKEKBECIGD = true)
		{
			if (PBLJPAJIPNG)
			{
				ILPLBPGGMIP.FMBCMGAKBJF(JCHMDFLIJAF.JKNJPNHNFMA);
				KJCCGFFEBPG = 0f;
				PBLJPAJIPNG = false;
				DAJCDMAMFBD = 0f;
				JCHMDFLIJAF.KPKLKLDIGGE(GNAMGJEJLCM.UseStandRotate);
				JCHMDFLIJAF.PADJHECFOCO("Idle", 0, 0.1f);
			}
		}

		private void PPLPIGFMLJO(float FPNDPJKLOFN)
		{
			KJCCGFFEBPG = FPNDPJKLOFN;
			PBLJPAJIPNG = true;
			JCHMDFLIJAF.EIDJDAGCEFJ(GNAMGJEJLCM.UseStandRotate, GEGICPNHHCL.Rotation);
			float num = JCHMDFLIJAF.JKNJPNHNFMA.JOHAFKBDFPB.HPHKPDEPOGL / 100f;
			if (JCHMDFLIJAF.AMBHEKNMBLJ("Rotate") > 0f)
			{
				float num2 = JCHMDFLIJAF.ONNKHFBNFLC(FPNDPJKLOFN);
				num *= num2;
			}
			AnimancerState animancerState = JCHMDFLIJAF.PADJHECFOCO("Rotate", 0, 0f, null, num);
			JCHMDFLIJAF.CJINIBIHACP(animancerState, FPNDPJKLOFN);
			if (animancerState != null && animancerState.Length > 0f)
			{
				DAJCDMAMFBD = Mathf.Max(0.01f, animancerState.Length);
			}
			else
			{
				DAJCDMAMFBD = Mathf.Max(0.01f, JCHMDFLIJAF.FBOOMOFOMDA);
			}
			DAJCDMAMFBD /= num;
			ILPLBPGGMIP.ICDONPOAKBI(JCHMDFLIJAF.JKNJPNHNFMA, FPNDPJKLOFN, DAJCDMAMFBD);
		}

		private void GEKJPHGFKJC(float FPNDPJKLOFN)
		{
			PPLPIGFMLJO(FPNDPJKLOFN);
		}

		private bool JBMIBHPGBOL(out float BPIEDBPOLHJ)
		{
			BPIEDBPOLHJ = 0f;
			if (!JCHMDFLIJAF.MPMGIDGNFCI(out var _, out var MOPKCNNKJOB))
			{
				return false;
			}
			float current = JCHMDFLIJAF.MACLGJIKEJE() + (PBLJPAJIPNG ? KJCCGFFEBPG : 0f);
			float target = Mathf.Atan2(MOPKCNNKJOB.x, MOPKCNNKJOB.z) * 57.29578f;
			BPIEDBPOLHJ = Mathf.DeltaAngle(current, target);
			return true;
		}

		private void ABGDELHOBGB(float LJHGFNLKFAC)
		{
			if (!PBLJPAJIPNG && !(Mathf.Abs(LJHGFNLKFAC) < JCHMDFLIJAF.KFDHPKEHMOM))
			{
				float num = Mathf.Sign(LJHGFNLKFAC);
				if (!(Mathf.Abs(num) < 0.001f))
				{
					float fPNDPJKLOFN = num * JCHMDFLIJAF.KFDHPKEHMOM;
					KCFENCJGKFC(fPNDPJKLOFN);
				}
			}
		}

		internal void KAFNEIJAPKK(float PHLIBECGKMO)
		{
			if (PBLJPAJIPNG)
			{
				DAJCDMAMFBD -= PHLIBECGKMO;
				if (!(DAJCDMAMFBD > 0f))
				{
					PGPINEPFJAJ();
				}
			}
		}

		private bool IJBPPIOEGIF()
		{
			if (!PBLJPAJIPNG)
			{
				return false;
			}
			if (!JBMIBHPGBOL(out var BPIEDBPOLHJ))
			{
				return false;
			}
			if (Mathf.Abs(BPIEDBPOLHJ) < JCHMDFLIJAF.IBLDIDMCCNK)
			{
				return false;
			}
			if (!JCHMDFLIJAF.HPLPLMKEOED(out var LJHGFNLKFAC))
			{
				return false;
			}
			if (Mathf.Abs(LJHGFNLKFAC) < JCHMDFLIJAF.KFDHPKEHMOM)
			{
				return false;
			}
			float num = Mathf.Sign(LJHGFNLKFAC);
			if (Mathf.Abs(num) < 0.001f)
			{
				return false;
			}
			if (Mathf.Sign(KJCCGFFEBPG) == num)
			{
				return false;
			}
			float fPNDPJKLOFN = num * JCHMDFLIJAF.KFDHPKEHMOM;
			GEKJPHGFKJC(fPNDPJKLOFN);
			return true;
		}

		private void KCFENCJGKFC(float FPNDPJKLOFN)
		{
			if (!(Mathf.Abs(FPNDPJKLOFN) < 0.001f))
			{
				PPLPIGFMLJO(FPNDPJKLOFN);
			}
		}
	}

	private FOHKFBFIOBH CBONHFDNDIG;

	private readonly float FBOOMOFOMDA = 1f;

	private bool PBLJPAJIPNG;

	private float LOCIDICEFHK;

	private float KJCCGFFEBPG;

	private const float BPCFKCIMOLF = 0.05f;

	public override CGNOBJICPKD OHECJJNOFJH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public string FLBFKNJAJHJ => "Stand";

	private FOHKFBFIOBH MONKMNNNAKL => CBONHFDNDIG ?? (CBONHFDNDIG = new FOHKFBFIOBH(this));

	private float IBLDIDMCCNK => KFDHPKEHMOM * 1.35f;

	private float KFDHPKEHMOM => HGPHIFFCKEE();

	private bool MPMGIDGNFCI(out Vector3 AFEANGCIHIP, out Vector3 MOPKCNNKJOB)
	{
		AFEANGCIHIP = Vector3.zero;
		MOPKCNNKJOB = Vector3.zero;
		if (!BOHOADEPMIH(out AFEANGCIHIP) || !KHJMECKLPGG(AFEANGCIHIP))
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = JKNJPNHNFMA.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		MOPKCNNKJOB = AFEANGCIHIP - gEGBEOJGOOD.NNIKPDKALCI;
		MOPKCNNKJOB.y = 0f;
		if (!KHJMECKLPGG(MOPKCNNKJOB) || MOPKCNNKJOB.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		return true;
	}

	private bool HPLPLMKEOED(out float LJHGFNLKFAC)
	{
		if (!MPMGIDGNFCI(out var AFEANGCIHIP, out var _))
		{
			LJHGFNLKFAC = 0f;
			return false;
		}
		LJHGFNLKFAC = ELCFKKJDDJN(AFEANGCIHIP);
		return true;
	}

	private int DDONOIKKIBH(float ODJFKKLIMOF)
	{
		return (int)(ODJFKKLIMOF / KFDHPKEHMOM);
	}

	private void GEKJPHGFKJC(float FPNDPJKLOFN)
	{
		PPLPIGFMLJO(FPNDPJKLOFN);
	}

	private void BOCDHEJNOML(float DCNALOKMJLP)
	{
		LJPPPOFCJDB(DCNALOKMJLP);
		ILPLBPGGMIP.BIJDNGKHKAP(JKNJPNHNFMA, DCNALOKMJLP);
	}

	private void ABJPHDMJHDG(float PHLIBECGKMO)
	{
		if (PBLJPAJIPNG)
		{
			LOCIDICEFHK -= PHLIBECGKMO;
			if (!(LOCIDICEFHK > 0f))
			{
				LAHBHHCNIKD();
			}
		}
	}

	private float ONNKHFBNFLC(float FPNDPJKLOFN)
	{
		float num = ((JKNJPNHNFMA.LCJGEJKPIFD?.AKFBPHIKGDJ != null) ? ((float)JKNJPNHNFMA.LCJGEJKPIFD.AKFBPHIKGDJ.DIIHCLPEOML) : 0f);
		if (num <= 0f || KFDHPKEHMOM <= 0f)
		{
			return 1f;
		}
		float num2 = Mathf.Clamp(Mathf.Abs(FPNDPJKLOFN) / KFDHPKEHMOM, 0.05f, 1f);
		return 1f + (1f / num2 - 1f) * num / 100f;
	}

	private bool IJBPPIOEGIF()
	{
		if (!PBLJPAJIPNG)
		{
			return false;
		}
		if (!JBMIBHPGBOL(out var BPIEDBPOLHJ))
		{
			return false;
		}
		if (Mathf.Abs(BPIEDBPOLHJ) < IBLDIDMCCNK)
		{
			return false;
		}
		if (!HPLPLMKEOED(out var LJHGFNLKFAC))
		{
			return false;
		}
		if (Mathf.Abs(LJHGFNLKFAC) < KFDHPKEHMOM)
		{
			return false;
		}
		float num = Mathf.Sign(LJHGFNLKFAC);
		if (Mathf.Abs(num) < 0.001f)
		{
			return false;
		}
		if (Mathf.Sign(KJCCGFFEBPG) == num)
		{
			return false;
		}
		float fPNDPJKLOFN = num * KFDHPKEHMOM;
		GEKJPHGFKJC(fPNDPJKLOFN);
		return true;
	}

	private void LAHBHHCNIKD(bool EMKEKBECIGD = true)
	{
		if (PBLJPAJIPNG)
		{
			ILPLBPGGMIP.FMBCMGAKBJF(JKNJPNHNFMA);
		}
		KJCCGFFEBPG = 0f;
		PBLJPAJIPNG = false;
		LOCIDICEFHK = 0f;
		KPKLKLDIGGE(GNAMGJEJLCM.UseStandRotate);
		PADJHECFOCO("Idle", 0, 0.1f);
	}

	private void IOJILAMIENP(float LJHGFNLKFAC)
	{
		float num = Mathf.Abs(LJHGFNLKFAC);
		if (!(num <= KFDHPKEHMOM) && JKNJPNHNFMA.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity)
		{
			float num2 = num - KFDHPKEHMOM - 1f;
			float dCNALOKMJLP = Mathf.Sign(LJHGFNLKFAC) * num2;
			BOCDHEJNOML(dCNALOKMJLP);
		}
	}

	internal void ACHLOHMFKOJ()
	{
		if (PBLJPAJIPNG)
		{
			LAHBHHCNIKD(EMKEKBECIGD: false);
		}
		CBONHFDNDIG?.PGPINEPFJAJ(EMKEKBECIGD: false);
	}

	protected override void IFEOEGOLKAI()
	{
		JKNJPNHNFMA.AAPDEIGHAPB?.BECDHHLDAPL();
	}

	private void KCFENCJGKFC(float FPNDPJKLOFN)
	{
		if (!(Mathf.Abs(FPNDPJKLOFN) < 0.001f))
		{
			PPLPIGFMLJO(FPNDPJKLOFN);
		}
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		COAILNHLMOA aAPDEIGHAPB = JKNJPNHNFMA.AAPDEIGHAPB;
		if (aAPDEIGHAPB != null && aAPDEIGHAPB.OKLKJLAPMGP(PHLIBECGKMO))
		{
			return;
		}
		bool jJFGGHEFGDM = FOHKFBFIOBH.JJFGGHEFGDM;
		if (JKNJPNHNFMA.JOHAFKBDFPB != null && JKNJPNHNFMA.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Turn))
		{
			if (jJFGGHEFGDM)
			{
				MONKMNNNAKL.KAFNEIJAPKK(PHLIBECGKMO);
			}
			else
			{
				ABJPHDMJHDG(PHLIBECGKMO);
			}
			return;
		}
		if (JKNJPNHNFMA.FLOFFJEJKGL != null && !JKNJPNHNFMA.FLOFFJEJKGL.DAEOEFNOBJE)
		{
			if (jJFGGHEFGDM)
			{
				MONKMNNNAKL.KAFNEIJAPKK(PHLIBECGKMO);
			}
			else
			{
				ABJPHDMJHDG(PHLIBECGKMO);
			}
			return;
		}
		if (aAPDEIGHAPB != null && aAPDEIGHAPB.PALAMGDBNIP)
		{
			if (jJFGGHEFGDM)
			{
				MONKMNNNAKL.KAFNEIJAPKK(PHLIBECGKMO);
			}
			else
			{
				ABJPHDMJHDG(PHLIBECGKMO);
			}
			return;
		}
		if (jJFGGHEFGDM)
		{
			MONKMNNNAKL.LIJJPFCFLFP(PHLIBECGKMO);
			return;
		}
		if (!HPLPLMKEOED(out var LJHGFNLKFAC))
		{
			ABJPHDMJHDG(PHLIBECGKMO);
			return;
		}
		IOJILAMIENP(LJHGFNLKFAC);
		if (HPLPLMKEOED(out LJHGFNLKFAC) && !IJBPPIOEGIF())
		{
			ABGDELHOBGB(LJHGFNLKFAC);
			ABJPHDMJHDG(PHLIBECGKMO);
		}
	}

	private void ABGDELHOBGB(float LJHGFNLKFAC)
	{
		if (!PBLJPAJIPNG && !(Mathf.Abs(LJHGFNLKFAC) < KFDHPKEHMOM))
		{
			float num = Mathf.Sign(LJHGFNLKFAC);
			if (!(Mathf.Abs(num) < 0.001f))
			{
				float fPNDPJKLOFN = num * KFDHPKEHMOM;
				KCFENCJGKFC(fPNDPJKLOFN);
			}
		}
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		base.AKACFDCEELM(FNMMBOGECDA);
		JKNJPNHNFMA.AAPDEIGHAPB?.POAJOBJACIN();
		LAHBHHCNIKD(EMKEKBECIGD: false);
		CBONHFDNDIG?.PGPINEPFJAJ(EMKEKBECIGD: false);
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH.x) && !float.IsInfinity(IMBDBDFDNLH.x) && !float.IsNaN(IMBDBDFDNLH.y) && !float.IsInfinity(IMBDBDFDNLH.y) && !float.IsNaN(IMBDBDFDNLH.z))
		{
			return !float.IsInfinity(IMBDBDFDNLH.z);
		}
		return false;
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		JKNJPNHNFMA.AAPDEIGHAPB?.IFNFLMDDEHI();
		PADJHECFOCO("Idle", 0, 0.1f);
		JMPFMEIHELG.JLMFMPLFJFL("FormState", 0);
		FLMPPNAKELO(Vector3.zero);
	}

	public bool JBMIBHPGBOL(out float BPIEDBPOLHJ)
	{
		BPIEDBPOLHJ = 0f;
		if (!MPMGIDGNFCI(out var _, out var MOPKCNNKJOB))
		{
			return false;
		}
		float current = MACLGJIKEJE() + (PBLJPAJIPNG ? KJCCGFFEBPG : 0f);
		float target = Mathf.Atan2(MOPKCNNKJOB.x, MOPKCNNKJOB.z) * 57.29578f;
		BPIEDBPOLHJ = Mathf.DeltaAngle(current, target);
		return true;
	}

	private AnimancerState PPLPIGFMLJO(float FPNDPJKLOFN)
	{
		KJCCGFFEBPG = FPNDPJKLOFN;
		PBLJPAJIPNG = true;
		EIDJDAGCEFJ(GNAMGJEJLCM.UseStandRotate, GEGICPNHHCL.Rotation);
		float num = JKNJPNHNFMA.JOHAFKBDFPB.HPHKPDEPOGL / 100f;
		if (AMBHEKNMBLJ("Rotate") > 0f)
		{
			float num2 = ONNKHFBNFLC(FPNDPJKLOFN);
			num *= num2;
		}
		AnimancerState animancerState = PADJHECFOCO("Rotate", 0, 0f, null, num);
		CJINIBIHACP(animancerState, FPNDPJKLOFN);
		if (animancerState != null && animancerState.Length > 0f)
		{
			LOCIDICEFHK = Mathf.Max(0.01f, animancerState.Length);
		}
		else
		{
			LOCIDICEFHK = Mathf.Max(0.01f, FBOOMOFOMDA);
		}
		LOCIDICEFHK /= num;
		ILPLBPGGMIP.ICDONPOAKBI(JKNJPNHNFMA, FPNDPJKLOFN, LOCIDICEFHK);
		return animancerState;
	}
}
