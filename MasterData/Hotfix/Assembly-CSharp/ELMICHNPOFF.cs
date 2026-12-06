using GF2.FixedMath;
using UnityEngine;

public class ELMICHNPOFF : FMABEJIKOKB, KJKCOMAABEA, DAOMBDEIFKC, PLMCIBMJPLP
{
	private BDMBBEEBBJP IEELGIJIDAL;

	private PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI MKINGFAOGHF;

	private BDMBBEEBBJP IGHOKCLHMJE;

	private Quaternion GOKLEPHMCJB = Quaternion.identity;

	private float JPCBOAICAMC;

	private bool PFMFMDMKEED;

	private Quaternion CAFPODKAGLF;

	private Quaternion DNEGFMIBEJH;

	private bool JMEFBPLGFFJ;

	private float MFOGEHAIFFH;

	private void BDMKLCKEHDH(BDMBBEEBBJP FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC != null)
		{
			FOKCCMBPPMC.HJDKIFCBDPH?.NDDAKDBONJE(IGHOKCLHMJE);
			Vector3 vector = FOKCCMBPPMC.COAJIAIFHLN.NNIKPDKALCI - IGHOKCLHMJE.COAJIAIFHLN.NNIKPDKALCI;
			vector = new Vector3(vector.x, 0f, vector.z).normalized;
			IGHOKCLHMJE.ILGJJCCMJOB?.NMEMPNFCFNJ(vector, GDPBKBOIBCL.LockAt);
		}
	}

	public void ANKPFNPGEMI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ == /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		_ = 2;
		/*Error near IL_0019: Read out of bounds.*/;
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (MKINGFAOGHF == PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI.PlayerEnterMyVision)
		{
			BDMKLCKEHDH(IEELGIJIDAL);
		}
	}

	private void GNJOEHEMFAF(Quaternion POBNEHJCFBH)
	{
		GOKLEPHMCJB = POBNEHJCFBH;
		GIHKAGKCKEL.DIMLPEDMIBI.EANIENBEPFF?.MHINFACHHFJ(POBNEHJCFBH);
	}

	public override void Destroy()
	{
	}

	public void CFDMBJGIENI(PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI PAPJDGEPNMB)
	{
		MKINGFAOGHF = PAPJDGEPNMB;
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
	}

	public override void Init()
	{
	}

	public void OCCKDGMAGNL(ulong IKINDMLGBGA)
	{
		if (DMAIBPDOCDD.BPPADJBBEHI.OPIMDFJHOPG(IKINDMLGBGA, out var DDFADAHHMOJ))
		{
			IEELGIJIDAL = DDFADAHHMOJ;
			IGHOKCLHMJE.FELEJCJLDEI.EEDKHGPBHPJ(IKINDMLGBGA);
		}
		else
		{
			IGHOKCLHMJE?.COAJIAIFHLN.FAFKBGMCHGH();
			IEELGIJIDAL = null;
		}
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
		KABHMAIKPLG mOMHFPHDGEO = IGHOKCLHMJE.MOMHFPHDGEO;
		if (mOMHFPHDGEO != null && mOMHFPHDGEO.PJCFKGGBMIJ())
		{
			return;
		}
		switch (MKINGFAOGHF)
		{
		case PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI.PlayerLeaveMyVision:
			JPCBOAICAMC = 0f;
			if (IGHOKCLHMJE.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Patrol))
			{
				MFOGEHAIFFH += Time.deltaTime;
				if (MFOGEHAIFFH >= 4f)
				{
					MKINGFAOGHF = PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI.InvalidPveVisionType;
				}
			}
			break;
		case PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI.InvalidPveVisionType:
			MFOGEHAIFFH = 0f;
			BKIGMEPOCCI();
			break;
		}
		if (MKINGFAOGHF != PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.KIAIPEFNFKI.InvalidPveVisionType)
		{
			GNJOEHEMFAF(Quaternion.Euler(0f, 0f, 0f));
			JMEFBPLGFFJ = false;
		}
	}

	public bool JOEDCGDJFPA()
	{
		if (!IGHOKCLHMJE.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Stare) && !IGHOKCLHMJE.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Trigger))
		{
			return IGHOKCLHMJE.LJLGPNJMHOH.EGGGHJBPPBC(NILBJKGAEKC.Battling);
		}
		return true;
	}

	public void DFOLBMNGCKI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ == /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		_ = 2;
		/*Error near IL_0019: Read out of bounds.*/;
	}

	public ELMICHNPOFF(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		IGHOKCLHMJE = AGFOOEIJDHF;
		JPCBOAICAMC = 0f;
		PFMFMDMKEED = false;
		CAFPODKAGLF = Quaternion.identity;
		DNEGFMIBEJH = Quaternion.identity;
		JMEFBPLGFFJ = false;
	}

	private void BKIGMEPOCCI()
	{
		Vector3 eulerAngles = GOKLEPHMCJB.eulerAngles;
		if (!JMEFBPLGFFJ)
		{
			CAFPODKAGLF = Quaternion.Euler(0f, eulerAngles.y, 0f);
			DNEGFMIBEJH = Quaternion.Euler(0f, eulerAngles.y + 5f, 0f);
			PFMFMDMKEED = false;
			JMEFBPLGFFJ = true;
		}
		if (JPCBOAICAMC >= 3f)
		{
			PFMFMDMKEED = !PFMFMDMKEED;
			JPCBOAICAMC = 0f;
			CAFPODKAGLF = Quaternion.Euler(0f, eulerAngles.y, 0f);
			DNEGFMIBEJH = Quaternion.Euler(0f, eulerAngles.y + (PFMFMDMKEED ? (-10f) : 10f), 0f);
		}
		float t = JPCBOAICAMC / 3f * 0.99f;
		GNJOEHEMFAF(Quaternion.Lerp(CAFPODKAGLF, DNEGFMIBEJH, t));
		JPCBOAICAMC += Time.deltaTime;
	}
}
