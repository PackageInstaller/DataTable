using System;
using Animancer;
using UnityEngine;

public class GJOCCOPKCIO : NNPGLAJLNAD, LNCHMBEDHHA
{
	private enum BFJANEFBGAK
	{
		Rolling,
		Roll2Walk,
		Roll2Idle,
		RunTrans,
		Done
	}

	private const float PFNPNDCIHII = 720f;

	private const float EPEMLLEFPPI = 0.1f;

	private const float CLDFIEKGJKE = 3f;

	private Vector3 LJJGJDBMNIO;

	private BFJANEFBGAK GEGHENLENEF;

	private bool MAHDJJJJKFH;

	private float DOKPCFIJHEH;

	private float OJGBNOHECOI;

	private const float DHPKMLKMHIG = 0.25f;

	private bool KKFMEHBBDLE;

	private float FOFIJDHBCCE;

	private bool GOHCNBLGFLM;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public override OHMBIBHOBLB OGLOHJOHBKH => OHMBIBHOBLB.ActiveRoll;

	public string FLBFKNJAJHJ => "Roll";

	private float MIJIMANDCDM
	{
		get
		{
			/*Error: stloc 253 (out-of-bounds)*/;
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}
	}

	private float IICOCIIHADN
	{
		get
		{
			/*Error: stloc 253 (out-of-bounds)*/;
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}
	}

	private void DPCPKHGCKIM(string LCHEENAAGGA, Action AAFICHJBFAP, float GMLNMKJCLGK = 1f)
	{
		if (PADJHECFOCO(LCHEENAAGGA, 0, 0f, AAFICHJBFAP, GMLNMKJCLGK) == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[DarkRoleTest] playFail clip={LCHEENAAGGA} phase={GEGHENLENEF} owner={MCKPAMFKJOH()}");
		}
	}

	public void ECJLBFGJFAI()
	{
		KKFMEHBBDLE = false;
		FOFIJDHBCCE = 0f;
		JMPFMEIHELG.HOFNHGOGACB("IsRoll", IMBDBDFDNLH: false);
		OFCHJEBIIKP(FNMMBOGECDA: true);
	}

	private float OBCLNMMDLJL()
	{
		KOGLJBPFAHL kOGLJBPFAHL = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL == null)
		{
			return 0f;
		}
		string text = kOGLJBPFAHL.IMDILDAHFMA(0);
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		AnimancerState animancerState = kOGLJBPFAHL.EFLNMFNCJEM(text);
		if (animancerState == null)
		{
			return 0f;
		}
		if (Mathf.Abs(animancerState.Speed) < 0.0001f)
		{
			return 0f;
		}
		float num = animancerState.Length - animancerState.Time;
		if (!(num > 0f))
		{
			return 0f;
		}
		return num;
	}

	private void JLOICOKLIJE()
	{
		if (GOHCNBLGFLM)
		{
			GOHCNBLGFLM = false;
			JKNJPNHNFMA.DIJDNBIMFDD?.ABDJHMBFMBN(DOPNDNCHIAB: true);
		}
	}

	private string MCKPAMFKJOH()
	{
		return $"{JKNJPNHNFMA.EOOGFICNNAN}:{JKNJPNHNFMA.EJNJEKKMDMC}";
	}

	private void MNAACFFHNDN()
	{
		KOGLJBPFAHL kOGLJBPFAHL = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA;
		string text = kOGLJBPFAHL?.IMDILDAHFMA(0);
		if (!string.IsNullOrEmpty(text))
		{
			AnimancerState animancerState = kOGLJBPFAHL.EFLNMFNCJEM(text);
			if (animancerState != null && Mathf.Abs(animancerState.Speed - OJGBNOHECOI) > 0.001f)
			{
				OJGBNOHECOI = animancerState.Speed;
			}
		}
	}

	private bool CDNLJANBNNN()
	{
		string text = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA?.IMDILDAHFMA(0);
		if (!(text == "Roll2Walk"))
		{
			return text == "Roll2Idle";
		}
		return true;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		DOKPCFIJHEH += PHLIBECGKMO;
		if (GEGHENLENEF != BFJANEFBGAK.Done && DOKPCFIJHEH >= 3f)
		{
			string text = JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA?.IMDILDAHFMA(0);
			AnimancerState animancerState = (string.IsNullOrEmpty(text) ? null : JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA?.EFLNMFNCJEM(text));
			ICGIBJMKKJL.JDBICMFCDPD($"[DarkRoleTest] watchdog phase={GEGHENLENEF} clip={text} remain={OBCLNMMDLJL():F3} speed={animancerState?.Speed ?? (-1f):F2} nt={animancerState?.NormalizedTime ?? (-1f):F2} owner={MCKPAMFKJOH()}");
			MAHDJJJJKFH = true;
			GEGHENLENEF = BFJANEFBGAK.Done;
			AFOAGOGKMOG("watchdog");
			return;
		}
		MNAACFFHNDN();
		if (KKFMEHBBDLE)
		{
			FOFIJDHBCCE -= PHLIBECGKMO;
			if (FOFIJDHBCCE <= 0f)
			{
				KKFMEHBBDLE = false;
			}
		}
		switch (GEGHENLENEF)
		{
		case BFJANEFBGAK.RunTrans:
			if (!MAHDJJJJKFH && CDNLJANBNNN())
			{
				float num2 = OBCLNMMDLJL();
				if (num2 > 0f && num2 <= MIJIMANDCDM)
				{
					MAHDJJJJKFH = true;
					AFOAGOGKMOG("earlyRun");
				}
			}
			break;
		case BFJANEFBGAK.Roll2Walk:
			if (!MAHDJJJJKFH && CDNLJANBNNN())
			{
				float num = OBCLNMMDLJL();
				if (num > 0f && num <= IICOCIIHADN)
				{
					MAHDJJJJKFH = true;
					AFOAGOGKMOG("earlyWalk");
				}
			}
			break;
		case BFJANEFBGAK.Roll2Idle:
			break;
		}
	}

	private void AFOAGOGKMOG(string MOCNOCHBIGD)
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		bool flag = JMPFMEIHELG.HMJGALHBBFB("IsMove");
		bool flag2 = JMPFMEIHELG.OOCOIBFDPPE("FormState") == 2;
		if ((flag & flag2) && !GCJLGFHJDGL())
		{
			JKNJPNHNFMA.HPMHAMDGPII.JKCMHNKEAMM(EGJMJPGDGIL: true);
		}
		JKNJPNHNFMA.HPMHAMDGPII.JMPFMEIHELG.HOFNHGOGACB("IsRoll", IMBDBDFDNLH: false);
		JLOICOKLIJE();
	}

	public static int FMLOBABBFDM(NOIBENINIII LHNLBNABPBD)
	{
		if (LHNLBNABPBD == null)
		{
			return 0;
		}
		return (int)LHNLBNABPBD.CCGEDCMGLCK.KHHICPGNPHP(KPNIDJECOML.RollHeatGenerate);
	}

	public GJOCCOPKCIO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	private void LJGGGMKOPJI()
	{
		if (!MAHDJJJJKFH)
		{
			MAHDJJJJKFH = true;
			AFOAGOGKMOG("naturalWalk");
		}
	}

	private bool GCJLGFHJDGL()
	{
		if (JKNJPNHNFMA.FLOFFJEJKGL != null)
		{
			return JKNJPNHNFMA.FLOFFJEJKGL.GCJLGFHJDGL;
		}
		return false;
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		JLOICOKLIJE();
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Roll);
		JKNJPNHNFMA.JOHAFKBDFPB.DDFFPKBKAHM(KPNIDJECOML.RollSpeed);
		KPKLKLDIGGE(GNAMGJEJLCM.UseSprintMotion);
		BOCLKFPEKMF(JMPFMEIHELG.HMJGALHBBFB("IsMove") ? JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC : 1f);
		if (FNMMBOGECDA)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
			JKNJPNHNFMA.HPMHAMDGPII.JMPFMEIHELG.HOFNHGOGACB("IsRoll", IMBDBDFDNLH: false);
		}
		if (KKFMEHBBDLE)
		{
			KKFMEHBBDLE = false;
			if (!FNMMBOGECDA && !JKNJPNHNFMA.PCEENLDJAOB && JAMOLIDDLOA())
			{
				DAKANBDMNCI();
			}
		}
	}

	private void JGLNKEPJBPP()
	{
		AFOAGOGKMOG("idleEnd");
	}

	protected override void HEDCNIKFCDC()
	{
		GPBBPPJKCEH.AGOAADBOENA(JKNJPNHNFMA);
		if (JKNJPNHNFMA.MFIOGNJJLCB.JOKJKBCBJAG(8017) <= 0)
		{
			JKNJPNHNFMA.CCGEDCMGLCK.GMPELDMCFJO(KPNIDJECOML.UnitHeat, FMLOBABBFDM(JKNJPNHNFMA));
		}
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Roll);
		JKNJPNHNFMA.JOHAFKBDFPB.HHMAJHLPDKB(KPNIDJECOML.RollSpeed);
		EIDJDAGCEFJ(GNAMGJEJLCM.UseSprintMotion, GEGICPNHHCL.ActionTranslation | GEGICPNHHCL.Rotation);
		Vector2 vector = (JMPFMEIHELG.HMJGALHBBFB("IsMove") ? JMPFMEIHELG.CCLNPLIBHLP("MoveDirectionKey") : JMPFMEIHELG.CCLNPLIBHLP("InputForwardKey"));
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.y);
		if (vector2.sqrMagnitude < 1E-06f)
		{
			vector2 = JKNJPNHNFMA.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
			vector2.y = 0f;
		}
		LJJGJDBMNIO = vector2.normalized;
		NMEMPNFCFNJ(LJJGJDBMNIO);
		FLMPPNAKELO(LJJGJDBMNIO);
		float num = Mathf.Max(JKNJPNHNFMA.JOHAFKBDFPB.OACGCJKMEEC, 0.1f);
		DPCPKHGCKIM("Rolling", PEJMALEAOKM, num);
		OJGBNOHECOI = num;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		GEGHENLENEF = BFJANEFBGAK.Rolling;
		MAHDJJJJKFH = false;
		DOKPCFIJHEH = 0f;
		KKFMEHBBDLE = false;
		GOHCNBLGFLM = JKNJPNHNFMA.DIJDNBIMFDD?.JHPBPHNNDNB ?? false;
		JKNJPNHNFMA.DIJDNBIMFDD?.ABDJHMBFMBN(DOPNDNCHIAB: false);
	}

	private float FBJPMKLMONA(KPNIDJECOML MMEHAACKJMF)
	{
		return Mathf.Max(JKNJPNHNFMA.JOHAFKBDFPB.IJNKMELAMPO.NCLAJCGCFHB(MMEHAACKJMF), 0.1f);
	}

	public bool FODKBJFNGJD()
	{
		JKIPIOGFIEK fEFHBDAHJNK = JKNJPNHNFMA.FEFHBDAHJNK;
		if (fEFHBDAHJNK != null && fEFHBDAHJNK.HLPEHODEAKL)
		{
			return false;
		}
		if (DEKFDKHELHK)
		{
			KKFMEHBBDLE = true;
			FOFIJDHBCCE = 0.25f;
			return false;
		}
		FNHMGGCMMBG hPMHAMDGPII = JKNJPNHNFMA.HPMHAMDGPII;
		if (hPMHAMDGPII == null || !hPMHAMDGPII.OKAIMHJKFNH())
		{
			return false;
		}
		return DAKANBDMNCI();
	}

	private void IPONEOHEMJA()
	{
		if (!MAHDJJJJKFH)
		{
			MAHDJJJJKFH = true;
			AFOAGOGKMOG("naturalRun");
		}
	}

	private bool JAMOLIDDLOA()
	{
		if (JKNJPNHNFMA.LJLGPNJMHOH != null && JKNJPNHNFMA.LJLGPNJMHOH.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenRunAndRoll))
		{
			return false;
		}
		return !JMPFMEIHELG.HMJGALHBBFB<BLFMFCBHAJC>();
	}

	private void PEJMALEAOKM()
	{
		bool flag = JMPFMEIHELG.HMJGALHBBFB("IsMove");
		bool flag2 = JMPFMEIHELG.OOCOIBFDPPE("FormState") == 2;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		if (GCJLGFHJDGL())
		{
			MAHDJJJJKFH = true;
			GEGHENLENEF = BFJANEFBGAK.Done;
			AFOAGOGKMOG("linkFall");
		}
		else if (flag)
		{
			if (flag2)
			{
				GEGHENLENEF = BFJANEFBGAK.RunTrans;
				MAHDJJJJKFH = false;
				DPCPKHGCKIM("Roll2Walk", IPONEOHEMJA, FBJPMKLMONA(KPNIDJECOML.RunSpeed));
			}
			else
			{
				GEGHENLENEF = BFJANEFBGAK.Roll2Walk;
				MAHDJJJJKFH = false;
				DPCPKHGCKIM("Roll2Walk", LJGGGMKOPJI, FBJPMKLMONA(KPNIDJECOML.WalkSpeed));
			}
		}
		else
		{
			GEGHENLENEF = BFJANEFBGAK.Roll2Idle;
			DPCPKHGCKIM("Roll2Idle", JGLNKEPJBPP);
		}
	}

	private bool DAKANBDMNCI()
	{
		JKIPIOGFIEK fEFHBDAHJNK = JKNJPNHNFMA.FEFHBDAHJNK;
		if (fEFHBDAHJNK != null && fEFHBDAHJNK.HLPEHODEAKL)
		{
			return false;
		}
		if (JMPFMEIHELG.HMJGALHBBFB("IsKnockBack") || JMPFMEIHELG.HMJGALHBBFB<BLFMFCBHAJC>())
		{
			return false;
		}
		if (JKNJPNHNFMA.FLOFFJEJKGL != null && JKNJPNHNFMA.FLOFFJEJKGL.GCJLGFHJDGL)
		{
			return false;
		}
		if (JKNJPNHNFMA.MFIOGNJJLCB.JOKJKBCBJAG(8017) <= 0 && !JKNJPNHNFMA.CCGEDCMGLCK.NKKNGNNCJOH(KPNIDJECOML.RollHeatGenerate))
		{
			return false;
		}
		ALEKCAELCAI gPOLBJDHLIF = JKNJPNHNFMA.GPOLBJDHLIF;
		if (gPOLBJDHLIF != null && !gPOLBJDHLIF.FDOHKKBENMG(CGNOBJICPKD.Full, OHMBIBHOBLB.ActiveRoll))
		{
			return false;
		}
		JMPFMEIHELG.HOFNHGOGACB("IsRoll", IMBDBDFDNLH: true);
		return true;
	}
}
