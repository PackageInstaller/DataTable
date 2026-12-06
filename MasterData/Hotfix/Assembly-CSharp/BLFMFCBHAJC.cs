using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class BLFMFCBHAJC : NNPGLAJLNAD, LNCHMBEDHHA
{
	private List<Vector3> IFJJCFMFHBH;

	private float NNGMBEAHCCB;

	private float NHOFLEHCDFH;

	private bool IHHLOHOLPHP;

	private bool DINFIHNDIKB;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public override OHMBIBHOBLB OGLOHJOHBKH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override AKBPLIGLCEA EEMMADAENDL => AKBPLIGLCEA.RejectDeath;

	public string FLBFKNJAJHJ => "KnockBack";

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (!IHHLOHOLPHP)
		{
			JIKIHHHJCIE(PHLIBECGKMO);
		}
		else if (DINFIHNDIKB && JKNJPNHNFMA.HPMHAMDGPII.EOCNMDCIAOH)
		{
			FKOKFJGGJDN();
		}
	}

	public void ECJLBFGJFAI()
	{
		JMPFMEIHELG.HOFNHGOGACB("IsKnockBack", IMBDBDFDNLH: false);
		JMPFMEIHELG.EOOMCHGMCGI("KnockUpPath");
		JMPFMEIHELG.MGHDDJJGMBG("KnockUpDuration", 0f);
		OFCHJEBIIKP(FNMMBOGECDA: true);
	}

	private void APHHHMLLLDA()
	{
		if (!IHHLOHOLPHP)
		{
			IHHLOHOLPHP = true;
			Vector3 mJKKFAGFKPA = JKNJPNHNFMA.COAJIAIFHLN.NNIKPDKALCI;
			JKNJPNHNFMA.DIMLPEDMIBI?.KCIBLBOIOAI?.HCJLOIEOMLM(mJKKFAGFKPA);
			JKNJPNHNFMA.DIMLPEDMIBI?.KCIBLBOIOAI?.MFOBBBPJCLH();
			if (!JKNJPNHNFMA.HPMHAMDGPII.EOCNMDCIAOH)
			{
				DINFIHNDIKB = true;
				PADJHECFOCO("FlyStop", 0, 0f, FKOKFJGGJDN);
			}
			else
			{
				FKOKFJGGJDN();
			}
		}
	}

	protected override void HEDCNIKFCDC()
	{
		NGOEMNHHCHE();
		JKNJPNHNFMA.LJLGPNJMHOH.IBNNNEKFGEB(MBEJKDHHKPO.ForbiddenMove);
		JKNJPNHNFMA.LJLGPNJMHOH.IBNNNEKFGEB(MBEJKDHHKPO.ForbiddenAttack);
		JMPFMEIHELG.JLMFMPLFJFL("FormState", 3);
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.KnockBack);
		PADJHECFOCO("FlyStart", 0, 0f, JHKMDAECICF);
	}

	private void JHKMDAECICF()
	{
		PADJHECFOCO("FlyLoop");
	}

	private void COECAJPODPG(Vector3 OPADFCOKLIM)
	{
		JKNJPNHNFMA.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(OPADFCOKLIM.NMDAOPHMADH(), JDOHLMPODPI.HHFMPOOCNNB), IDPCGPNFNAE.Client);
	}

	private void FKOKFJGGJDN()
	{
		if (JKNJPNHNFMA.HPMHAMDGPII.EOCNMDCIAOH)
		{
			OFCHJEBIIKP();
		}
		JMPFMEIHELG.HOFNHGOGACB("IsKnockBack", IMBDBDFDNLH: false);
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		JKNJPNHNFMA.LJLGPNJMHOH.MEPGPMCLDPI(MBEJKDHHKPO.ForbiddenMove);
		JKNJPNHNFMA.LJLGPNJMHOH.MEPGPMCLDPI(MBEJKDHHKPO.ForbiddenAttack);
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.KnockBack);
		IHHLOHOLPHP = false;
		DINFIHNDIKB = false;
		IFJJCFMFHBH = null;
		NNGMBEAHCCB = 0f;
		JKNJPNHNFMA.HPMHAMDGPII.FLFNHADCIIH?.IDLBIJPGCDD<KEGDNPLBFDM>()?.LIHKILIPDPI();
	}

	private void NGOEMNHHCHE()
	{
		IHHLOHOLPHP = false;
		DINFIHNDIKB = false;
		NHOFLEHCDFH = 0f;
		IFJJCFMFHBH = JMPFMEIHELG.FFIDBACBGBP<List<Vector3>>("KnockUpPath");
		NNGMBEAHCCB = JMPFMEIHELG.EMNDFIBKDBE("KnockUpDuration");
	}

	public BLFMFCBHAJC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public bool IPDCKAPCDLO()
	{
		if (!DEKFDKHELHK)
		{
			return false;
		}
		NGOEMNHHCHE();
		PADJHECFOCO("FlyStart", 0, 0f, JHKMDAECICF);
		return true;
	}

	private void JIKIHHHJCIE(float PHLIBECGKMO)
	{
		if (IFJJCFMFHBH == null || IFJJCFMFHBH.Count == 0 || NNGMBEAHCCB <= 0f)
		{
			if (IFJJCFMFHBH != null && IFJJCFMFHBH.Count > 0)
			{
				COECAJPODPG(IFJJCFMFHBH.get_Item(IFJJCFMFHBH.Count - 1));
			}
			APHHHMLLLDA();
			return;
		}
		NHOFLEHCDFH += PHLIBECGKMO;
		float num = NHOFLEHCDFH / NNGMBEAHCCB;
		if (num >= 1f)
		{
			COECAJPODPG(IFJJCFMFHBH.get_Item(IFJJCFMFHBH.Count - 1));
			APHHHMLLLDA();
		}
		else
		{
			int index = Mathf.Clamp(Mathf.RoundToInt(num * (float)(IFJJCFMFHBH.Count - 1)), 0, IFJJCFMFHBH.Count - 1);
			COECAJPODPG(IFJJCFMFHBH.get_Item(index));
		}
	}
}
