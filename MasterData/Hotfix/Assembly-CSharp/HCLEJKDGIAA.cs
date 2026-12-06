using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class HCLEJKDGIAA : NNPGLAJLNAD, LNCHMBEDHHA
{
	private enum EMLINOGEEFM
	{
		None,
		RopeStart,
		ClimbLoop,
		RopeEndRise,
		RopeEndMove
	}

	private const string HEPEPMCHJGB = "UseRopeStart";

	private const string CILGPCEJOEA = "UseRopeLoop";

	private const string KJNBJOMEKEF = "UseRopeEnd";

	private const float CAAAEMNADBJ = 1.75f;

	private const float ALJJFAPPBIL = 0.5f;

	private const float GFBBEINCNOM = 0.25f;

	private BFMNLAJOIGN BACABDKMDBB;

	private EMLINOGEEFM OJPIEHLKANI;

	private float PJLOHKABJCA;

	private float CAEMNKBFGCG;

	private float IEAPDGBNINK;

	private Vector3 LPDPMELFGHI;

	private Vector3 JFMINJNFNLO;

	private float DKCLDPMIINM;

	private bool DDHMPJMPIPE;

	private bool HGKHEOMAGAI;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public override OHMBIBHOBLB OGLOHJOHBKH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string FLBFKNJAJHJ => "Grapple";

	private bool GPCMPPBDAOJ()
	{
		Vector3 vector = JKNJPNHNFMA.COAJIAIFHLN.NNIKPDKALCI + BACABDKMDBB.MPDNCJKBLCC * Mathf.Max(0f, BACABDKMDBB.EAEKLGCPLGA);
		vector.y = BACABDKMDBB.PDHIPPCBEOJ;
		if (!EMKDCEAOPID.FMGGODHBDBA(vector, out var DPPELIBFEDH, 0.5f, -1, CJKIGPHMAKG: false))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Grapple] Landing NavMesh sample failed before start. position:{vector}");
			return false;
		}
		Vector3 vector2 = DPPELIBFEDH - vector;
		if (Mathf.Abs(vector2.y) > 0.5f || vector2.x * vector2.x + vector2.z * vector2.z > 0.0625f)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Grapple] Landing target exceeded limits. position:{vector}, landing:{DPPELIBFEDH}");
			return false;
		}
		JFMINJNFNLO = DPPELIBFEDH;
		return true;
	}

	public HCLEJKDGIAA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	private void EOJOKILBGDD()
	{
		EEPFACLAADJ eEPFACLAADJ = JKNJPNHNFMA.DIMLPEDMIBI.KCIBLBOIOAI;
		if (eEPFACLAADJ != null && !eEPFACLAADJ.HCJLOIEOMLM(JFMINJNFNLO, 0.02f))
		{
			eEPFACLAADJ.MFOBBBPJCLH();
			ICGIBJMKKJL.JDBICMFCDPD($"[Grapple] Landing NavMesh rebind failed. landing:{JFMINJNFNLO}");
		}
		else
		{
			eEPFACLAADJ?.MFOBBBPJCLH();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		BACABDKMDBB = JKNJPNHNFMA.FEFHBDAHJNK?.MFPBDCDKCNE;
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Interact);
		OJPIEHLKANI = EMLINOGEEFM.None;
		DKCLDPMIINM = 0f;
		DDHMPJMPIPE = false;
		HGKHEOMAGAI = false;
		if (BACABDKMDBB == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Grapple] FSM_GrappleAction 缺少 GrapplePerformArgs, 直接结束");
			ECNKCAIAJLH();
			return;
		}
		if (!GPCMPPBDAOJ())
		{
			ECNKCAIAJLH();
			return;
		}
		if (BACABDKMDBB.MPDNCJKBLCC.sqrMagnitude > 0.0001f)
		{
			JKNJPNHNFMA.OONPPDDLLNL?.DFLKFLJECPK(BACABDKMDBB.MPDNCJKBLCC);
		}
		OJPIEHLKANI = EMLINOGEEFM.RopeStart;
		PADJHECFOCO("UseRopeStart", 0, 0f, CPIECJGFBCJ);
	}

	private void ECNKCAIAJLH()
	{
		JMPFMEIHELG.HOFNHGOGACB("IsGrapple", IMBDBDFDNLH: false);
	}

	private void EJGAMLHJCMA(float PHLIBECGKMO)
	{
		Vector3 nAFHJNMHMON = JKNJPNHNFMA.FGFGFDDKLPC;
		float num = nAFHJNMHMON.y + BACABDKMDBB.DNDMAHBJFFD * PHLIBECGKMO;
		bool flag = num + 1.75f >= BACABDKMDBB.DMAAIGFACCJ;
		if (flag)
		{
			num = BACABDKMDBB.DMAAIGFACCJ - 1.75f;
		}
		LFFEPPKCOOE(nAFHJNMHMON, num);
		CPANHNEBCHI(num + 1.75f);
		if (flag)
		{
			CCBHBNPCHIP();
		}
	}

	private void LFFEPPKCOOE(Vector3 NAFHJNMHMON, float IIDLNHFNHMB)
	{
		Vector3 pLBJLNMMDCI = new Vector3(NAFHJNMHMON.x, IIDLNHFNHMB, NAFHJNMHMON.z);
		JKNJPNHNFMA.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(pLBJLNMMDCI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
	}

	private void CPIECJGFBCJ()
	{
		OJPIEHLKANI = EMLINOGEEFM.ClimbLoop;
		PADJHECFOCO("UseRopeLoop", 0, 0.05f);
	}

	private void FCCEEFOGOLM(float PHLIBECGKMO)
	{
		Vector3 nAFHJNMHMON = JKNJPNHNFMA.FGFGFDDKLPC;
		float num = Mathf.Max(BACABDKMDBB.PDHIPPCBEOJ, JFMINJNFNLO.y);
		float num2 = Mathf.Min(nAFHJNMHMON.y + BACABDKMDBB.DNDMAHBJFFD * PHLIBECGKMO, num);
		LFFEPPKCOOE(nAFHJNMHMON, num2);
		if (num2 >= num)
		{
			OJPIEHLKANI = EMLINOGEEFM.RopeEndMove;
			DKCLDPMIINM = 0f;
			LPDPMELFGHI = new Vector3(nAFHJNMHMON.x, num2, nAFHJNMHMON.z);
		}
	}

	private void CPANHNEBCHI(float IIDLNHFNHMB)
	{
		if (BACABDKMDBB != null && !(BACABDKMDBB.EGKDHNDCKCH == null))
		{
			Vector3 position = BACABDKMDBB.EGKDHNDCKCH.position;
			position.y = IIDLNHFNHMB;
			BACABDKMDBB.EGKDHNDCKCH.position = position;
		}
	}

	private void CCBHBNPCHIP()
	{
		OJPIEHLKANI = EMLINOGEEFM.RopeEndRise;
		PJLOHKABJCA = LAMKBKKGDIG();
		CAEMNKBFGCG = 0f;
		float num = JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.AMBHEKNMBLJ("UseRopeEnd");
		IEAPDGBNINK = ((num > 0f) ? Mathf.Min(0.5f, num) : 0.5f);
		PADJHECFOCO("UseRopeEnd", 0, 0.1f, () =>
		{
			DDHMPJMPIPE = true;
			IDKLPGKLGKI();
		});
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		base.AKACFDCEELM(FNMMBOGECDA);
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Interact);
		if (BACABDKMDBB != null && BACABDKMDBB.EGKDHNDCKCH != null)
		{
			CPANHNEBCHI(BACABDKMDBB.GPGGJDEEPOD);
		}
		JMPFMEIHELG.HOFNHGOGACB("IsGrapple", IMBDBDFDNLH: false);
		OJPIEHLKANI = EMLINOGEEFM.None;
		BACABDKMDBB = null;
	}

	private void IDKLPGKLGKI()
	{
		if (DDHMPJMPIPE && HGKHEOMAGAI)
		{
			EOJOKILBGDD();
			ECNKCAIAJLH();
		}
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (BACABDKMDBB != null)
		{
			switch (OJPIEHLKANI)
			{
			case EMLINOGEEFM.ClimbLoop:
				EJGAMLHJCMA(PHLIBECGKMO);
				break;
			case EMLINOGEEFM.RopeEndRise:
				DJFKCLDFFKM(PHLIBECGKMO);
				FCCEEFOGOLM(PHLIBECGKMO);
				break;
			case EMLINOGEEFM.RopeEndMove:
				DJFKCLDFFKM(PHLIBECGKMO);
				OHHBNBHFPFI(PHLIBECGKMO);
				break;
			}
		}
	}

	private void OHHBNBHFPFI(float PHLIBECGKMO)
	{
		if (!HGKHEOMAGAI)
		{
			float gNAFBGLLOMD = BACABDKMDBB.GNAFBGLLOMD;
			DKCLDPMIINM += PHLIBECGKMO;
			float num = ((gNAFBGLLOMD > 0f) ? Mathf.Clamp01(DKCLDPMIINM / gNAFBGLLOMD) : 1f);
			Vector3 pLBJLNMMDCI = Vector3.Lerp(LPDPMELFGHI, JFMINJNFNLO, num);
			JKNJPNHNFMA.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(pLBJLNMMDCI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
			if (num >= 1f)
			{
				HGKHEOMAGAI = true;
				IDKLPGKLGKI();
			}
		}
	}

	private float LAMKBKKGDIG()
	{
		if (!(BACABDKMDBB.EGKDHNDCKCH != null))
		{
			return BACABDKMDBB.GPGGJDEEPOD;
		}
		return BACABDKMDBB.EGKDHNDCKCH.position.y;
	}

	[CompilerGenerated]
	private void CCPAMDEEGJP()
	{
		DDHMPJMPIPE = true;
		IDKLPGKLGKI();
	}

	private void DJFKCLDFFKM(float PHLIBECGKMO)
	{
		if (!(BACABDKMDBB.EGKDHNDCKCH == null))
		{
			CAEMNKBFGCG += PHLIBECGKMO;
			float t = Mathf.Clamp01(CAEMNKBFGCG / IEAPDGBNINK);
			CPANHNEBCHI(Mathf.Lerp(PJLOHKABJCA, BACABDKMDBB.GPGGJDEEPOD, t));
		}
	}
}
