using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BFLMAKGPPHL : OJGDKOKJOID
{
	public List<NCNLJOAEJGK> CJGGMGEDAPJ;

	public NCNLJOAEJGK HMNFENNLNFM;

	public BKLMDJGDAFC BCMNNMBJHIO;

	public NKHLABCOKNA FHFLIDIOLII;

	public bool MIHOMJODFHP;

	public bool CMADHANBGDG;

	public BIGJNAILOBD BIGJNAILOBD;

	[CompilerGenerated]
	private bool CHFJGMPFLKD__BackingField;

	public bool JMLIGPMPDFB
	{
		[CompilerGenerated]
		get
		{
			return CHFJGMPFLKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CHFJGMPFLKD__BackingField = value;
		}
	}

	public override void Update()
	{
		if (EJDNGDNKGOK())
		{
			return;
		}
		EMNJOFGBOFO();
		do
		{
			if (LEBCNGIAOLE == null)
			{
				if (CMAPIFBJIEB.Count <= 0)
				{
					if (JGEJMLAMDME.Count == 0)
					{
						HOBJOPKIAIN(JEOCDBIGPGD: true);
					}
					break;
				}
				LEBCNGIAOLE = CMAPIFBJIEB.Dequeue();
				FGHIOHCPJCF.KOPOLCBDIDH.MDMDDDJGCGH(LEBCNGIAOLE);
			}
			PILHBGJJDND(LEBCNGIAOLE);
			if (LEBCNGIAOLE.OGLKPEKPCIA)
			{
				LEBCNGIAOLE = null;
			}
			else if (LEBCNGIAOLE.NLMNBKMJKAG)
			{
				JGEJMLAMDME.Add(LEBCNGIAOLE);
				NPDAPGIODFL(LEBCNGIAOLE);
				LEBCNGIAOLE = null;
			}
		}
		while (LEBCNGIAOLE == null);
	}

	public BFLMAKGPPHL(FOLIEOFGDCF EHOLHANNPBI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void DGFCIHCNDKP()
	{
		if (CHOJAILHNIJ is HCMEGELGGDA { KHJNDMJFLDB: false } hCMEGELGGDA)
		{
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(9u, hCMEGELGGDA, FHFLIDIOLII);
			dNJBEJGCEKM.HPBNKJPDKIC("walkGrid", (object)CJGGMGEDAPJ);
			IMGJCKONECM.DBKDFKOEEIF.SendMessage(dNJBEJGCEKM);
		}
		base.DGFCIHCNDKP();
		CHOJAILHNIJ.JILALONNJLE.ACPDBHOHOEF?.JAGENCAIHDA(0f);
		if (CHOJAILHNIJ.JILALONNJLE.CIENNEBFEHB != null && CHOJAILHNIJ.JILALONNJLE.CIENNEBFEHB.BHGIFGCCKJL && CHOJAILHNIJ.JILALONNJLE.LHMFELNJBPH != null && CJGGMGEDAPJ.Count >= 2)
		{
			NCNLJOAEJGK nCNLJOAEJGK = CJGGMGEDAPJ.get_Item(CJGGMGEDAPJ.Count - 1);
			NCNLJOAEJGK nCNLJOAEJGK2 = CJGGMGEDAPJ.get_Item(CJGGMGEDAPJ.Count - 2);
			Vector3 vector = nCNLJOAEJGK.DNDDFBCEICN - nCNLJOAEJGK2.DNDDFBCEICN;
			vector.y = 0f;
			Vector3 mJKKFAGFKPA = nCNLJOAEJGK.DNDDFBCEICN + vector.normalized * 1.8f;
			CHOJAILHNIJ.JILALONNJLE.LHMFELNJBPH.PACHCJMNGDC(mJKKFAGFKPA);
			CHOJAILHNIJ.JILALONNJLE.LHMFELNJBPH.JLDODGDMNFG(1f);
		}
	}

	private void PILHBGJJDND(CCDCOAOOJIJ NFFIMFHFBHE)
	{
		if (MIHOMJODFHP && !JMLIGPMPDFB && NFFIMFHFBHE != null && NFFIMFHFBHE.EDIHDDEOMGA && (CMAPIFBJIEB.Count <= 0 || !(CMAPIFBJIEB.Peek() is IMGMOOIBFEE)))
		{
			JMLIGPMPDFB = true;
		}
	}

	public override void HOBJOPKIAIN(bool JEOCDBIGPGD)
	{
		base.HOBJOPKIAIN(JEOCDBIGPGD);
		if (MIHOMJODFHP)
		{
			CHOJAILHNIJ.BEPDNMEENHG(HMNFENNLNFM);
		}
		else
		{
			CHOJAILHNIJ.BEPDNMEENHG(CJGGMGEDAPJ.get_Item(CJGGMGEDAPJ.Count - 1));
		}
		if (CHOJAILHNIJ is HCMEGELGGDA { KHJNDMJFLDB: false } hCMEGELGGDA)
		{
			IMGJCKONECM.DBKDFKOEEIF.SendMessage(2u, hCMEGELGGDA);
		}
		if (CHOJAILHNIJ.JILALONNJLE != null)
		{
			CHOJAILHNIJ.JILALONNJLE.LHMFELNJBPH?.JAGENCAIHDA();
		}
	}
}
