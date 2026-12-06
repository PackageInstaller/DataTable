using System;
using Animancer;
using GF.DarKov;
using UnityEngine;

public class OOMBBKHOAPC : NNPGLAJLNAD, OMMJFDDFHCO
{
	private enum PAIGPDPJNHH
	{
		Inactive,
		Enter,
		Tacing,
		WaitExit,
		Exit
	}

	private PAIGPDPJNHH JPJCJDLPNCF;

	private bool MGBAFGJJBJE;

	private float LAHIFDDCNCA;

	private float FPIAMOKCJND;

	private float MHGDHNKNPMG;

	private bool DAHNADCFADK;

	private bool LPDMACMLAMJ;

	private string EPJFADJEFPA;

	private bool FOJNMHGLHNJ;

	private float BHCLPCODNFM;

	private const float KGPACEHJKLC = 0.2f;

	private const float NLENCKCJFFD = 900f;

	private const float PGLNBNEPPHN = 0.15f;

	private Vector2 OCBEJKNLMKB;

	private AnimancerState NIMADNBENCL;

	private bool MCFDKALKMCA;

	public override CGNOBJICPKD OHECJJNOFJH
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void AEEHBMICGEM(float PHLIBECGKMO)
	{
		if (JPJCJDLPNCF != PAIGPDPJNHH.WaitExit)
		{
			return;
		}
		ADLEIKMGMIA();
		OKOKDNNMLMC();
		if (FPIAMOKCJND > 0f)
		{
			FPIAMOKCJND -= PHLIBECGKMO;
			if (FPIAMOKCJND <= 0f)
			{
				EBOAIFHGNCL();
			}
		}
	}

	private void AILIMHENLOP()
	{
		AnimancerState animancerState = PADJHECFOCO("Fire", 2, 0f, GLDEDEMJOJN);
		NIMADNBENCL = ((animancerState != null && !animancerState.IsLooping) ? animancerState : null);
		JMPFMEIHELG.HOFNHGOGACB("FireActingKey", NIMADNBENCL != null);
	}

	private void FDOPAENPNCL(bool GJALMEEPINC)
	{
		LPDMACMLAMJ = true;
		MGBAFGJJBJE = false;
		KAMAIIJFIPE();
		AILIMHENLOP();
	}

	private void ADLEIKMGMIA()
	{
		if ((JMPFMEIHELG.HMJGALHBBFB("AimHold") && !JMPFMEIHELG.HMJGALHBBFB("Reload")) || (LBKIEKEGODH.KAKGOBDGHCI() && JKNJPNHNFMA.BINOPALHLCI && MCFDKALKMCA))
		{
			IMEMGEDPMFG();
			JKNJPNHNFMA.JOHAFKBDFPB.HHMAJHLPDKB(KPNIDJECOML.AimWalkSpeed);
			JKNJPNHNFMA.ENGDCHEGLNE.AJDLMNKJJDM(JGKHNFNFFLD: true);
		}
		else
		{
			JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.AimWalkSpeed);
			JKNJPNHNFMA.ENGDCHEGLNE.AJDLMNKJJDM(JGKHNFNFFLD: false);
		}
	}

	private void OKOKDNNMLMC()
	{
		if ((JMPFMEIHELG.HMJGALHBBFB("ShootHold") && !LPDMACMLAMJ) || MGBAFGJJBJE)
		{
			IMEMGEDPMFG();
			JKNJPNHNFMA.ENGDCHEGLNE.NKHFHPFOHDP(PBCPLAOCKAP: true);
		}
		else
		{
			JKNJPNHNFMA.ENGDCHEGLNE.NKHFHPFOHDP(PBCPLAOCKAP: false);
		}
	}

	public OOMBBKHOAPC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	private void IMEMGEDPMFG()
	{
		FPIAMOKCJND = 0f;
		if (JPJCJDLPNCF == PAIGPDPJNHH.WaitExit)
		{
			JPJCJDLPNCF = PAIGPDPJNHH.Tacing;
		}
	}

	private bool GPINJKGCFKN()
	{
		return CIFAKKBINOA();
	}

	private void CLOIGAPKOJL(bool GJALMEEPINC)
	{
		LPDMACMLAMJ = false;
		MGBAFGJJBJE = false;
		KAMAIIJFIPE();
		AILIMHENLOP();
	}

	private void PMEFCKFOFOI(float PHLIBECGKMO)
	{
		if (JPJCJDLPNCF != PAIGPDPJNHH.Enter)
		{
			return;
		}
		if (LAHIFDDCNCA > 0f)
		{
			LAHIFDDCNCA -= PHLIBECGKMO;
			if (LAHIFDDCNCA <= 0f)
			{
				GENGPNPFDEI();
				return;
			}
		}
		MIHLKDDMIMN();
		ADLEIKMGMIA();
	}

	private void MIHLKDDMIMN()
	{
		if (!MGBAFGJJBJE)
		{
			MGBAFGJJBJE = JMPFMEIHELG.HMJGALHBBFB("ShootHold");
		}
	}

	private void CHHFCGKKGOK()
	{
		if (NIMADNBENCL != null)
		{
			KOGLJBPFAHL kOGLJBPFAHL = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA;
			if (kOGLJBPFAHL == null || kOGLJBPFAHL.DHFCMGIEMFE(2) != NIMADNBENCL)
			{
				EJNFGBLDBOI();
			}
		}
	}

	private bool GAIPEMFAMBD()
	{
		if (JMPFMEIHELG.HMJGALHBBFB("AimHold"))
		{
			return true;
		}
		if (JMPFMEIHELG.HMJGALHBBFB("ShootHold"))
		{
			if (LPDMACMLAMJ && !JMPFMEIHELG.HMJGALHBBFB("DryFireShoot"))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void EBOAIFHGNCL()
	{
		JMPFMEIHELG.HOFNHGOGACB("TacStateKey", IMBDBDFDNLH: false);
		JPJCJDLPNCF = PAIGPDPJNHH.Exit;
		PHGKKNGGMMC();
		CLLKJOLDFEE(GOEDKIPMIBO.GHHFCIOEHEC);
		PADJHECFOCO("AimStop", 1, 0f, DDENBPPEMKK);
		float mHGDHNKNPMG = AMBHEKNMBLJ("AimStop");
		MHGDHNKNPMG = mHGDHNKNPMG;
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.AimWalkSpeed);
		JKNJPNHNFMA.ENGDCHEGLNE.AJDLMNKJJDM(JGKHNFNFFLD: false);
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.HipFireMoveSpeed);
		JKNJPNHNFMA.ENGDCHEGLNE.NKHFHPFOHDP(PBCPLAOCKAP: false);
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		OALDFGABMCP();
		JKNJPNHNFMA.ENGDCHEGLNE.IJCINCPBPOP.BKLNOBHICGJ(CLOIGAPKOJL);
		JKNJPNHNFMA.ENGDCHEGLNE.IIPGCNHPIKJ.BKLNOBHICGJ(FDOPAENPNCL);
		JKNJPNHNFMA.ENGDCHEGLNE.KPCFOMDPIJO.BKLNOBHICGJ(JKFDBBNJHFA);
	}

	private void DDENBPPEMKK()
	{
		if (DEKFDKHELHK && JPJCJDLPNCF == PAIGPDPJNHH.Exit)
		{
			DAHNADCFADK = true;
			EEDHLDFBAIG();
		}
	}

	private void MKBDLIBMPFH()
	{
		JPJCJDLPNCF = PAIGPDPJNHH.WaitExit;
		FPIAMOKCJND = JKNJPNHNFMA.GOOJKACKHMK.PNKDDNIIAGF();
		if (FPIAMOKCJND <= 0f)
		{
			EBOAIFHGNCL();
		}
	}

	private void EKEALPILFPH(float PHLIBECGKMO)
	{
		if (JPJCJDLPNCF != PAIGPDPJNHH.Tacing && JPJCJDLPNCF != PAIGPDPJNHH.WaitExit)
		{
			return;
		}
		KOGLJBPFAHL kOGLJBPFAHL = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL == null)
		{
			return;
		}
		if (EPJFADJEFPA == "AimMove" && kOGLJBPFAHL.IMDILDAHFMA(1) != EPJFADJEFPA)
		{
			EPJFADJEFPA = null;
			OCBEJKNLMKB = Vector2.zero;
		}
		bool flag = !FOJNMHGLHNJ && CBOCMDOKNNK();
		AnimancerClipsConfig animancerClipsConfig = JKNJPNHNFMA.DIMLPEDMIBI.KEKHHLLMHOM?.LCDCAKOGPLK;
		bool flag2 = JMPFMEIHELG.CCLNPLIBHLP("MoveDirectionKey").sqrMagnitude > 0.0001f;
		if (flag & flag2)
		{
			BHCLPCODNFM = ((animancerClipsConfig != null) ? Mathf.Max(0f, animancerClipsConfig.AimMoveExitGrace) : 0.2f);
		}
		else if (!flag)
		{
			BHCLPCODNFM = 0f;
		}
		else
		{
			BHCLPCODNFM -= PHLIBECGKMO;
		}
		string text = ((flag && (flag2 || (EPJFADJEFPA == "AimMove" && BHCLPCODNFM > 0f))) ? "AimMove" : "Aim");
		if (EPJFADJEFPA != text)
		{
			bool lNHDGAIDPAK = text == "AimMove" || EPJFADJEFPA == "AimMove";
			string lPDCEFFGEMM = kOGLJBPFAHL.IMDILDAHFMA(1);
			AnimancerState animancerState = PADJHECFOCO(text, 1, DJOOEJPKJEJ(animancerClipsConfig, lPDCEFFGEMM, text), null, 1f, lNHDGAIDPAK);
			if (animancerState == null && text == "AimMove")
			{
				FOJNMHGLHNJ = true;
				text = "Aim";
				animancerState = PADJHECFOCO(text, 1, DJOOEJPKJEJ(animancerClipsConfig, lPDCEFFGEMM, text), null, 1f, lNHDGAIDPAK);
			}
			if (animancerState == null)
			{
				return;
			}
			EPJFADJEFPA = text;
			if (text == "AimMove")
			{
				AnimancerState animancerState2 = kOGLJBPFAHL.EFLNMFNCJEM("SlowlyWalk");
				if (animancerState2 != null && animancerState2.IsPlaying)
				{
					animancerState.NormalizedTime = animancerState2.NormalizedTime;
				}
			}
			else
			{
				OCBEJKNLMKB = Vector2.zero;
				BOCLKFPEKMF(1f, 1);
			}
		}
		if (!(EPJFADJEFPA == "AimMove"))
		{
			return;
		}
		Vector2 vector = JMPFMEIHELG.CCLNPLIBHLP("MoveBlendDirKey");
		if (vector.sqrMagnitude > 0.0001f)
		{
			if (OCBEJKNLMKB.sqrMagnitude <= 0.0001f)
			{
				OCBEJKNLMKB = vector.normalized;
			}
			else
			{
				float current = Mathf.Atan2(OCBEJKNLMKB.y, OCBEJKNLMKB.x) * 57.29578f;
				float target = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
				float num = ((animancerClipsConfig != null && animancerClipsConfig.AimMoveTurnSpeed > 0f) ? animancerClipsConfig.AimMoveTurnSpeed : 900f);
				float f = Mathf.MoveTowardsAngle(current, target, num * Mathf.Max(0f, PHLIBECGKMO)) * ((float)Math.PI / 180f);
				OCBEJKNLMKB = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
			}
			CJINIBIHACP(OCBEJKNLMKB.x, OCBEJKNLMKB.y, 1);
		}
		BOCLKFPEKMF(JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC, 1);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (JMPFMEIHELG.HMJGALHBBFB("DryFireShoot"))
		{
			LPDMACMLAMJ = false;
			JMPFMEIHELG.HOFNHGOGACB("DryFireShoot", IMBDBDFDNLH: false);
			JKNJPNHNFMA.ENGDCHEGLNE.INMBCNCDEGA();
		}
		PMEFCKFOFOI(PHLIBECGKMO);
		ABEBBDHOIIO(PHLIBECGKMO);
		AEEHBMICGEM(PHLIBECGKMO);
		PAOIBIOJJBE(PHLIBECGKMO);
		if (JPJCJDLPNCF == PAIGPDPJNHH.Tacing && !MGBAFGJJBJE && !GAIPEMFAMBD())
		{
			MKBDLIBMPFH();
		}
		EKEALPILFPH(PHLIBECGKMO);
		CHHFCGKKGOK();
	}

	private void JKFDBBNJHFA(bool NMBFAHLNFFF)
	{
		if (MCFDKALKMCA != NMBFAHLNFFF)
		{
			MCFDKALKMCA = NMBFAHLNFFF;
			JMPFMEIHELG.HOFNHGOGACB("IsShoot", MCFDKALKMCA);
			if (LBKIEKEGODH.KAKGOBDGHCI() && JKNJPNHNFMA.BINOPALHLCI && (JPJCJDLPNCF == PAIGPDPJNHH.Tacing || JPJCJDLPNCF == PAIGPDPJNHH.WaitExit))
			{
				ADLEIKMGMIA();
			}
		}
	}

	private void PAOIBIOJJBE(float PHLIBECGKMO)
	{
		if (JPJCJDLPNCF != PAIGPDPJNHH.Exit)
		{
			return;
		}
		if (MHGDHNKNPMG > 0f)
		{
			MHGDHNKNPMG -= PHLIBECGKMO;
			if (MHGDHNKNPMG <= 0f)
			{
				DDENBPPEMKK();
				return;
			}
		}
		if (GAIPEMFAMBD())
		{
			OALDFGABMCP();
		}
	}

	private void GLDEDEMJOJN()
	{
		EJNFGBLDBOI();
	}

	private void ABEBBDHOIIO(float PHLIBECGKMO)
	{
		if (JPJCJDLPNCF == PAIGPDPJNHH.Tacing)
		{
			ADLEIKMGMIA();
			OKOKDNNMLMC();
		}
	}

	public static bool LGNIBPGAFJL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static float DJOOEJPKJEJ(AnimancerClipsConfig OHOBGIGFMNL, string LPDCEFFGEMM, string MBBGBFIJHPA)
	{
		if (!(OHOBGIGFMNL != null) || !OHOBGIGFMNL.HBILGNGBCIP(LPDCEFFGEMM, MBBGBFIJHPA, out var MKLGCENPBKL))
		{
			return 0.15f;
		}
		return Mathf.Max(0f, MKLGCENPBKL);
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		base.AKACFDCEELM(FNMMBOGECDA);
		JMPFMEIHELG.HOFNHGOGACB("TacStateKey", IMBDBDFDNLH: false);
		EJNFGBLDBOI();
		MGBAFGJJBJE = false;
		DAHNADCFADK = false;
		JPJCJDLPNCF = PAIGPDPJNHH.Inactive;
		KAMAIIJFIPE();
		PHGKKNGGMMC();
		FOJNMHGLHNJ = false;
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.AimWalkSpeed);
		JKNJPNHNFMA.ENGDCHEGLNE.AJDLMNKJJDM(JGKHNFNFFLD: false);
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.HipFireMoveSpeed);
		JKNJPNHNFMA.ENGDCHEGLNE.NKHFHPFOHDP(PBCPLAOCKAP: false);
		CLLKJOLDFEE(GOEDKIPMIBO.GHHFCIOEHEC);
		JKNJPNHNFMA.ENGDCHEGLNE.IJCINCPBPOP.MODICEEOPPK(CLOIGAPKOJL);
		JKNJPNHNFMA.ENGDCHEGLNE.IIPGCNHPIKJ.MODICEEOPPK(FDOPAENPNCL);
		JKNJPNHNFMA.ENGDCHEGLNE.KPCFOMDPIJO.MODICEEOPPK(JKFDBBNJHFA);
		MCFDKALKMCA = false;
		JMPFMEIHELG.HOFNHGOGACB("IsShoot", IMBDBDFDNLH: false);
	}

	private void KAMAIIJFIPE()
	{
		if (JMPFMEIHELG.HMJGALHBBFB("IsOnlyOneShoot"))
		{
			JMPFMEIHELG.HOFNHGOGACB("IsOnlyOneShoot", IMBDBDFDNLH: false);
			JMPFMEIHELG.HOFNHGOGACB("ShootHold", IMBDBDFDNLH: false);
		}
	}

	private bool CBOCMDOKNNK()
	{
		if (LGNIBPGAFJL() && JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter)
		{
			return JKNJPNHNFMA.JOHAFKBDFPB.EFLDMKLOFGB() == KPNIDJECOML.AimWalkSpeed;
		}
		return false;
	}

	private void EJNFGBLDBOI()
	{
		NIMADNBENCL = null;
		JMPFMEIHELG.HOFNHGOGACB("FireActingKey", IMBDBDFDNLH: false);
	}

	private void OALDFGABMCP()
	{
		JPJCJDLPNCF = PAIGPDPJNHH.Enter;
		JKNJPNHNFMA.JOHAFKBDFPB.HHMAJHLPDKB(KPNIDJECOML.HipFireMoveSpeed);
		DGDOKEJAEMN(GOEDKIPMIBO.GHHFCIOEHEC, JKNJPNHNFMA.OONPPDDLLNL.IOKNADIGOCO);
		float num = AMBHEKNMBLJ("AimStart");
		LAHIFDDCNCA = JKNJPNHNFMA.GOOJKACKHMK.GFBKAECCHPI();
		float gMLNMKJCLGK = ((num != 0f && LAHIFDDCNCA != 0f) ? (num / LAHIFDDCNCA) : 1f);
		PADJHECFOCO("AimStart", 1, 0f, GENGPNPFDEI, gMLNMKJCLGK);
		LAHIFDDCNCA += 0.1f;
		DAHNADCFADK = false;
		MGBAFGJJBJE = false;
		MIHLKDDMIMN();
	}

	private void GENGPNPFDEI()
	{
		if (JPJCJDLPNCF == PAIGPDPJNHH.Enter)
		{
			if (!MGBAFGJJBJE && !GAIPEMFAMBD())
			{
				EBOAIFHGNCL();
				return;
			}
			JPJCJDLPNCF = PAIGPDPJNHH.Tacing;
			JMPFMEIHELG.HOFNHGOGACB("TacStateKey", IMBDBDFDNLH: true);
			EKEALPILFPH(0f);
		}
	}

	public string[] FBFMMNDCNNC()
	{
		string[] array = GKHOAKDBCCJ.PABONOEDNMN;
		string[] array2 = new string[array.Length + 2];
		array.CopyTo(array2, 0);
		array2[array.Length] = "AimHold";
		array2[array.Length + 1] = "ShootHold";
		return array2;
	}

	private void PHGKKNGGMMC()
	{
		EPJFADJEFPA = null;
		BHCLPCODNFM = 0f;
		OCBEJKNLMKB = Vector2.zero;
	}

	public bool JJCOBDLMEKD()
	{
		if (GPINJKGCFKN())
		{
			return false;
		}
		if (DEKFDKHELHK && JPJCJDLPNCF == PAIGPDPJNHH.Exit && DAHNADCFADK)
		{
			return false;
		}
		if (DEKFDKHELHK)
		{
			return true;
		}
		return GAIPEMFAMBD();
	}
}
