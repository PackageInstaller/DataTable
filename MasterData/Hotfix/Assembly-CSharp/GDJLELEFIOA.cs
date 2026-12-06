using GF2.FixedMath;
using UnityEngine;

public class GDJLELEFIOA : ALGKEBNCLDD
{
	private enum KDHABGIMLGG
	{
		None,
		TurnToFace,
		RopeStart,
		ClimbLoop,
		RopeEndRise,
		RopeEndMove
	}

	private const string HEPEPMCHJGB = "UseRopeStart";

	private const string CILGPCEJOEA = "UseRopeLoop";

	private const string KJNBJOMEKEF = "UseRopeEnd";

	private const float CAAAEMNADBJ = 1.75f;

	private const float MGKHOPMFOEG = 15f;

	private const float JNCPIKPHFJA = 8f;

	private const float MPJNHBJFFHD = 3f;

	private readonly Vector3 AMAEIJECGEG;

	private readonly float NIGMAMJKGLP;

	private readonly float FIAMCBPHFBK;

	private readonly float GLCPEEPGMGP;

	private readonly float CAGMKINHOMB;

	private readonly Transform OEDHOBOMHMJ;

	private readonly float GBNPIDLLIAH;

	private KDHABGIMLGG OJPIEHLKANI;

	private bool HKOKOAIFFPN;

	private float PJLOHKABJCA;

	private float CAEMNKBFGCG;

	private float IEAPDGBNINK;

	private float PDKCKKBEGDD;

	private float HJLFBPCFBGF;

	private float EADCAAELIAG;

	protected override float LMGNDLDFLLK => 15f;

	private void BJEBDMLKPFI()
	{
		KOGLJBPFAHL kOGLJBPFAHL = GIHKAGKCKEL?.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL == null)
		{
			HJHNNCMCBGH();
			return;
		}
		if (AMAEIJECGEG.sqrMagnitude > 0.0001f)
		{
			GIHKAGKCKEL.OONPPDDLLNL?.DFLKFLJECPK(AMAEIJECGEG);
		}
		kOGLJBPFAHL.CFGJOCOGOOL(EADPGMDHEOC.Interact);
		HKOKOAIFFPN = true;
		OJPIEHLKANI = KDHABGIMLGG.RopeStart;
		kOGLJBPFAHL.PADJHECFOCO("UseRopeStart", 0, 0f, CPIECJGFBCJ);
	}

	private void DJFKCLDFFKM(float PHLIBECGKMO)
	{
		if (!(OEDHOBOMHMJ == null))
		{
			CAEMNKBFGCG += PHLIBECGKMO;
			float t = Mathf.Clamp01(CAEMNKBFGCG / IEAPDGBNINK);
			CPANHNEBCHI(Mathf.Lerp(PJLOHKABJCA, GBNPIDLLIAH, t));
		}
	}

	private void CPANHNEBCHI(float IIDLNHFNHMB)
	{
		if (!(OEDHOBOMHMJ == null))
		{
			Vector3 position = OEDHOBOMHMJ.position;
			position.y = IIDLNHFNHMB;
			OEDHOBOMHMJ.position = position;
		}
	}

	private bool COELIICMILP()
	{
		if (GIHKAGKCKEL == null)
		{
			return true;
		}
		Vector3 vector = GIHKAGKCKEL.KEDKDBNFCJF;
		vector.y = 0f;
		Vector3 aMAEIJECGEG = AMAEIJECGEG;
		aMAEIJECGEG.y = 0f;
		if (vector.sqrMagnitude < 0.0001f || aMAEIJECGEG.sqrMagnitude < 0.0001f)
		{
			return true;
		}
		return Vector3.Angle(vector, aMAEIJECGEG) <= 8f;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		GAOGGDGIJIC();
		switch (OJPIEHLKANI)
		{
		case KDHABGIMLGG.TurnToFace:
			ENHJIGIADGI(PHLIBECGKMO);
			break;
		case KDHABGIMLGG.ClimbLoop:
			EJGAMLHJCMA(PHLIBECGKMO);
			break;
		case KDHABGIMLGG.RopeEndRise:
			DJFKCLDFFKM(PHLIBECGKMO);
			FCCEEFOGOLM(PHLIBECGKMO);
			break;
		case KDHABGIMLGG.RopeEndMove:
			DJFKCLDFFKM(PHLIBECGKMO);
			OHHBNBHFPFI(PHLIBECGKMO);
			break;
		case KDHABGIMLGG.RopeStart:
			break;
		}
	}

	private float LAMKBKKGDIG()
	{
		if (!(OEDHOBOMHMJ != null))
		{
			return GBNPIDLLIAH;
		}
		return OEDHOBOMHMJ.position.y;
	}

	private void CCBHBNPCHIP()
	{
		OJPIEHLKANI = KDHABGIMLGG.RopeEndRise;
		KOGLJBPFAHL kOGLJBPFAHL = GIHKAGKCKEL?.DIMLPEDMIBI?.NNGDJJABHDA;
		PJLOHKABJCA = LAMKBKKGDIG();
		CAEMNKBFGCG = 0f;
		IEAPDGBNINK = Mathf.Min(0.5f, kOGLJBPFAHL?.AMBHEKNMBLJ("UseRopeEnd") ?? 0.5f);
		kOGLJBPFAHL?.PADJHECFOCO("UseRopeEnd", 0, 0.1f, null);
	}

	private void GCDPLDNPJDM(Vector3 NAFHJNMHMON, float IIDLNHFNHMB)
	{
		Vector3 pLBJLNMMDCI = new Vector3(NAFHJNMHMON.x, IIDLNHFNHMB, NAFHJNMHMON.z);
		GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(pLBJLNMMDCI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
	}

	private void IOAAEEIDOJJ()
	{
		CPANHNEBCHI(GBNPIDLLIAH);
		ANBGGEDEFAC();
	}

	private void FCCEEFOGOLM(float PHLIBECGKMO)
	{
		if (GIHKAGKCKEL == null)
		{
			return;
		}
		Vector3 nAFHJNMHMON = GIHKAGKCKEL.FGFGFDDKLPC;
		float num = nAFHJNMHMON.y + GLCPEEPGMGP * PHLIBECGKMO;
		GCDPLDNPJDM(nAFHJNMHMON, num);
		if (num > FIAMCBPHFBK)
		{
			OJPIEHLKANI = KDHABGIMLGG.RopeEndMove;
			PDKCKKBEGDD = 0f;
			HJLFBPCFBGF = num;
			if (CAGMKINHOMB <= 0f)
			{
				GKJDKLMLKAM();
			}
		}
	}

	private void ANBGGEDEFAC()
	{
		if (HKOKOAIFFPN)
		{
			GIHKAGKCKEL?.DIMLPEDMIBI?.NNGDJJABHDA?.CCJBKIFNNGC(EADPGMDHEOC.Interact);
			HKOKOAIFFPN = false;
		}
	}

	private void GAOGGDGIJIC()
	{
		if (AMAEIJECGEG.sqrMagnitude > 0.0001f)
		{
			GIHKAGKCKEL?.OONPPDDLLNL?.LAJJFAHLDBI(AMAEIJECGEG, BEDJEKGHIAN.Skill);
		}
	}

	protected override void LKMIJANHBGE()
	{
		if (GIHKAGKCKEL == null)
		{
			HJHNNCMCBGH();
			return;
		}
		OJPIEHLKANI = KDHABGIMLGG.TurnToFace;
		EADCAAELIAG = 0f;
		GAOGGDGIJIC();
	}

	public GDJLELEFIOA(Vector3 ADBPFMOCLAF, float KBAIKAJANAC, float MALEIAKFLEI, float AAIFMMFCMDE, float MDOJDLBHBPL, Transform MFKMHPNOCHN, float IKHOBIANMEJ)
	{
		AMAEIJECGEG = ADBPFMOCLAF;
		NIGMAMJKGLP = KBAIKAJANAC;
		FIAMCBPHFBK = MALEIAKFLEI;
		GLCPEEPGMGP = Mathf.Max(0.01f, AAIFMMFCMDE);
		CAGMKINHOMB = Mathf.Max(0f, MDOJDLBHBPL);
		OEDHOBOMHMJ = MFKMHPNOCHN;
		GBNPIDLLIAH = IKHOBIANMEJ;
	}

	private void OHHBNBHFPFI(float PHLIBECGKMO)
	{
		if (GIHKAGKCKEL != null)
		{
			float b = CAGMKINHOMB - PDKCKKBEGDD;
			float num = Mathf.Min(GLCPEEPGMGP * PHLIBECGKMO, b);
			PDKCKKBEGDD += num;
			Vector3 pLBJLNMMDCI = GIHKAGKCKEL.FGFGFDDKLPC + AMAEIJECGEG * num;
			pLBJLNMMDCI.y = HJLFBPCFBGF;
			GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(pLBJLNMMDCI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
			if (PDKCKKBEGDD >= CAGMKINHOMB - 0.0001f)
			{
				GKJDKLMLKAM();
			}
		}
	}

	private void CPIECJGFBCJ()
	{
		OJPIEHLKANI = KDHABGIMLGG.ClimbLoop;
		GIHKAGKCKEL?.DIMLPEDMIBI?.NNGDJJABHDA?.PADJHECFOCO("UseRopeLoop", 0, 0.05f, null);
	}

	private void EJGAMLHJCMA(float PHLIBECGKMO)
	{
		if (GIHKAGKCKEL != null)
		{
			Vector3 nAFHJNMHMON = GIHKAGKCKEL.FGFGFDDKLPC;
			float num = nAFHJNMHMON.y + GLCPEEPGMGP * PHLIBECGKMO;
			bool flag = num >= NIGMAMJKGLP;
			if (flag)
			{
				num = NIGMAMJKGLP;
			}
			GCDPLDNPJDM(nAFHJNMHMON, num);
			CPANHNEBCHI(num + 1.75f);
			if (flag)
			{
				CCBHBNPCHIP();
			}
		}
	}

	private void ENHJIGIADGI(float PHLIBECGKMO)
	{
		EADCAAELIAG += PHLIBECGKMO;
		if (COELIICMILP() || EADCAAELIAG >= 3f)
		{
			BJEBDMLKPFI();
		}
	}

	protected override void KKBFJJFBNAC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	private void GKJDKLMLKAM()
	{
		IOAAEEIDOJJ();
		HJHNNCMCBGH();
	}

	protected override void PGOBNPCMNHA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}
}
