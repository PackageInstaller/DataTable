using System.Collections.Generic;
using UnityEngine;

public class KIEPBCEDBIC : BOJFGPGNBNC, FKIJHJBGOOL
{
	private HCHPLKAFICM JMEKFDBFBDE;

	private uint OCNCJNEFHEB;

	protected List<OMHLKPAOINB> CBLEMEMIFNI;

	public uint LPPNHNIELOA => OCNCJNEFHEB;

	public IReadOnlyList<OMHLKPAOINB> JKJKJEOGMCO => CBLEMEMIFNI;

	public override Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_0008: Unknown opcode: 0xC1*/;
		}
		set
		{
		}
	}

	public override Vector3 KEDKDBNFCJF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCB*/;
		}
		set
		{
		}
	}

	public void DNOKEFJFPGD(JHMIMLKHPKI FMMAKAFCODO, GameObject FPGEFLMBLHH, KLFLCLAAAAC PAPJDGEPNMB)
	{
		FPGEFLMBLHH?.SetActive(value: true);
		DNOKEFJFPGD(FMMAKAFCODO, PAPJDGEPNMB, FPGEFLMBLHH);
	}

	public void GKAKGENMOGH(OMHLKPAOINB OHHHABIEANC)
	{
		if (OHHHABIEANC != null)
		{
			CBLEMEMIFNI.Add(OHHHABIEANC);
		}
	}

	public void PDNFCHDDDBL(OMHLKPAOINB OHHHABIEANC)
	{
		if (OHHHABIEANC != null)
		{
			CBLEMEMIFNI.Remove(OHHHABIEANC);
		}
	}

	protected override void IKOCNDLCPEB(Transform BBLMDLANAKJ, bool EHPOKFBPGMB, out KIOINEHAAON IINKOPCEIEO)
	{
		if (JMEKFDBFBDE.MJFFCHJMBKF == HCHPLKAFICM.GAMKLEMCMBG.Assembly)
		{
			BFOBKPPLMGO(BBLMDLANAKJ, out IINKOPCEIEO, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
		}
		else if (JMEKFDBFBDE.MJFFCHJMBKF == HCHPLKAFICM.GAMKLEMCMBG.Whole)
		{
			if (BBLMDLANAKJ.GetComponent<BodyPartSingleLink>() == null)
			{
				Debug.LogError("BodyPartModel " + JMEKFDBFBDE.MJFFCHJMBKF.ToString() + " BodyPartSingleLink missing");
				IINKOPCEIEO = null;
			}
			else
			{
				BFOBKPPLMGO(BBLMDLANAKJ, out IINKOPCEIEO, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
			}
		}
		else
		{
			IINKOPCEIEO = null;
		}
	}

	public KIEPBCEDBIC(HCHPLKAFICM NMMILDIJDLE, long IHCHOJFOAAJ, uint PNNMKIICJPD)
		: base(IHCHOJFOAAJ)
	{
		JMEKFDBFBDE = NMMILDIJDLE;
		OCNCJNEFHEB = PNNMKIICJPD;
		CBLEMEMIFNI = new List<OMHLKPAOINB>();
	}

	private void BFOBKPPLMGO(Transform BBLMDLANAKJ, out KIOINEHAAON IINKOPCEIEO, MultiMeshMaterialSwitcher.AMIAAFKDOOL DCNCKLOKFJM)
	{
		JPEBBLBBPFD jPEBBLBBPFD = JPEBBLBBPFD.HKLKNDGMIDF(BBLMDLANAKJ.gameObject, KLFLCLAAAAC, JMEKFDBFBDE.FGHIOHCPJCF.HPMLIOLJFFH, DCNCKLOKFJM);
		jPEBBLBBPFD.JDILFIPPPDL(JMEKFDBFBDE.FGHIOHCPJCF);
		IINKOPCEIEO = KIOINEHAAON.MPENGAFKFIL(jPEBBLBBPFD);
	}

	public override void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		base.GCOIBHGFMOC(MNNGPDJEIKF);
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.GCOIBHGFMOC(MNNGPDJEIKF);
		}
	}

	public override void ACCGEHLMDBC()
	{
		base.ACCGEHLMDBC();
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.ACCGEHLMDBC();
		}
	}

	public override void Update()
	{
		base.Update();
		foreach (OMHLKPAOINB item in CBLEMEMIFNI)
		{
			item.Update();
		}
	}

	protected override bool KLJBGIBCMDM()
	{
		if (JMEKFDBFBDE.MJFFCHJMBKF == HCHPLKAFICM.GAMKLEMCMBG.Assembly)
		{
			return base.KLJBGIBCMDM();
		}
		return false;
	}
}
