using System.Runtime.CompilerServices;
using UnityEngine;

public class EMIMGNDHDDB : EDODLFHKHPG
{
	private readonly LHKHIPOIJKD JFHODMIFPNM;

	private GGMHBFHEOCJ HDDODMBFOFL;

	[CompilerGenerated]
	private readonly Collider[] AIAHEFLPDGE__BackingField;

	public Collider[] HCGOICAFHMJ
	{
		[CompilerGenerated]
		get
		{
			return AIAHEFLPDGE__BackingField;
		}
	}

	public bool AFFJPPPMDLD => JFHODMIFPNM != null;

	public void KCCFLHAEGFG()
	{
		HDDODMBFOFL = null;
		JFHODMIFPNM?.DGGKOILCEBJ(1f);
	}

	public void Update()
	{
		if (HDDODMBFOFL != null)
		{
			JFHODMIFPNM?.CEDMHAJBHOE(HDDODMBFOFL.DNKINNAGKKE, HDDODMBFOFL.NBMFDFHHIIC);
			HDDODMBFOFL = null;
		}
	}

	protected override void GHKOIIKCDEG()
	{
		if (JFHODMIFPNM != null)
		{
			HDDODMBFOFL = new GGMHBFHEOCJ
			{
				DNKINNAGKKE = PDCNHACENNP.OGNFGOJPIJF,
				NBMFDFHHIIC = PDCNHACENNP.PHMDMOIPDJC
			};
		}
	}

	protected override void FIGCDKOJIOO()
	{
		if (JFHODMIFPNM != null)
		{
			HDDODMBFOFL = new GGMHBFHEOCJ
			{
				DNKINNAGKKE = 1f,
				NBMFDFHHIIC = PDCNHACENNP.LPGNMNGKJHA
			};
		}
	}

	public EMIMGNDHDDB(GameObject FPGEFLMBLHH, Collider[] HCPEGCJLEOB, KGBHAHGCDBB FABFKGGONJL)
		: base(FPGEFLMBLHH, FABFKGGONJL)
	{
		AIAHEFLPDGE__BackingField = HCPEGCJLEOB;
		KIOINEHAAON kIOINEHAAON = KIOINEHAAON.HDPFFPLFGCA(FPGEFLMBLHH, JKFPMJLPPCG: false, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
		if (kIOINEHAAON == null)
		{
			kIOINEHAAON = KIOINEHAAON.MPENGAFKFIL(JPEBBLBBPFD.HKLKNDGMIDF(FPGEFLMBLHH, KLFLCLAAAAC.eGun, StageSide.Player1, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat));
		}
		JFHODMIFPNM = kIOINEHAAON;
	}
}
