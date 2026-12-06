using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OMCFKIBPBKP : global::NPKGDBFGJDL<BFLMAKGPPHL>
{
	protected override void CINCEPAENNM()
	{
		if (KKNCJOINMJC.CHOJAILHNIJ is GEDOJPFMCMG { KHJNDMJFLDB: not false })
		{
			KKNCJOINMJC.BAKFHMJIJCA(new AOFABMIFBMC(KKNCJOINMJC.CHOJAILHNIJ, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0007: Unknown opcode: 0xF1*/;
				}
				/*Error near IL_004f: Unknown opcode: 0xED*/;
			}));
			return;
		}
		List<NCNLJOAEJGK> cJGGMGEDAPJ = KKNCJOINMJC.CJGGMGEDAPJ;
		if (cJGGMGEDAPJ.Count < 2)
		{
			return;
		}
		Vector3 normalized = (cJGGMGEDAPJ.get_Item(1).FIKBKOKEOIB - cJGGMGEDAPJ.get_Item(0).FIKBKOKEOIB).normalized;
		if (!CGEMHMDNGBH.GCCFHCIBJNK(GLOHNDDICHG.OEOEOIIONHD(KKNCJOINMJC.CHOJAILHNIJ.JILALONNJLE.KEDKDBNFCJF, normalized), 0f))
		{
			KKNCJOINMJC.BAKFHMJIJCA(new FCGCDNCLNIA(KKNCJOINMJC.CHOJAILHNIJ, normalized));
		}
		List<Vector3> list = new List<Vector3>();
		for (int num = 0; num < cJGGMGEDAPJ.Count; num++)
		{
			list.Add(cJGGMGEDAPJ.get_Item(num).DNDDFBCEICN);
		}
		if (KKNCJOINMJC.MIHOMJODFHP)
		{
			float num2 = float.MaxValue;
			int num3 = 0;
			for (int num4 = 1; num4 <= list.Count - 1; num4++)
			{
				float num5 = GLOHNDDICHG.LCLNHDBBCJM(KKNCJOINMJC.HMNFENNLNFM.DNDDFBCEICN.x, KKNCJOINMJC.HMNFENNLNFM.DNDDFBCEICN.z, list.get_Item(num4 - 1).x, list.get_Item(num4 - 1).z, list.get_Item(num4).x, list.get_Item(num4).z);
				if (num5 < num2)
				{
					num2 = num5;
					num3 = num4;
				}
			}
			Vector2 vector = GLOHNDDICHG.NLHPNPKBKCC(KKNCJOINMJC.HMNFENNLNFM.DNDDFBCEICN.x, KKNCJOINMJC.HMNFENNLNFM.DNDDFBCEICN.z, list.get_Item(num3 - 1).x, list.get_Item(num3 - 1).z, list.get_Item(num3).x, list.get_Item(num3).z);
			Vector3 item = new Vector3(vector.x, list.get_Item(num3).y, vector.y);
			list.RemoveRange(num3, list.Count - num3);
			list.Add(item);
		}
		DGFKBOADKAA dGFKBOADKAA = new DGFKBOADKAA();
		dGFKBOADKAA.ILELGOOFCFG = list.Count;
		dGFKBOADKAA.BFCPMDMEBKG = true;
		dGFKBOADKAA.IMOHMMPIBMN = cJGGMGEDAPJ.Count - 1;
		PJMCJFAEDFP mCFCFONAKIL = HCENDBGLEEH();
		AAONPFIMGLM aAONPFIMGLM = new AAONPFIMGLM(KKNCJOINMJC.CHOJAILHNIJ, KKNCJOINMJC.IMGJCKONECM.NAGCHEHLIDE, mCFCFONAKIL, KKNCJOINMJC.IMGJCKONECM.PHOLBPNDNGM)
		{
			DGFKBOADKAA = dGFKBOADKAA,
			DACBHGOMDHL = cJGGMGEDAPJ.get_Item(cJGGMGEDAPJ.Count - 1),
			IFNOJDHHMIP = MEAGPCLNDAH.eIdle,
			HODHNIDGMKD = list
		};
		if (KKNCJOINMJC.MIHOMJODFHP)
		{
			aAONPFIMGLM.NOKABCIEPAB = KKNCJOINMJC.HMNFENNLNFM;
			aAONPFIMGLM.DACBHGOMDHL = KKNCJOINMJC.HMNFENNLNFM;
			aAONPFIMGLM.MIHOMJODFHP = true;
			aAONPFIMGLM.CMADHANBGDG = KKNCJOINMJC.CMADHANBGDG;
		}
		KKNCJOINMJC.BAKFHMJIJCA(aAONPFIMGLM);
		if (ICIFKLCECDC.BDCJABPHONE<bool>(DMOOGPNJBGB.CanTurnToEnemy) && ODNEHKIEDOM.MMDNBGAFCCE(KKNCJOINMJC.FGHIOHCPJCF.HPMLIOLJFFH, cJGGMGEDAPJ.get_Item(cJGGMGEDAPJ.Count - 1), out var KJHBGFCCFCE) && KKNCJOINMJC.FHFLIDIOLII == null && !KKNCJOINMJC.MIHOMJODFHP)
		{
			aAONPFIMGLM.LOAMKFDBMPH = KJHBGFCCFCE;
			KKNCJOINMJC.BAKFHMJIJCA(new FCGCDNCLNIA(KKNCJOINMJC.FGHIOHCPJCF, KJHBGFCCFCE, 30f));
			return;
		}
		Vector3 vector2 = list.get_Item(list.Count - 1) - list.get_Item(list.Count - 2);
		vector2.y = 0f;
		vector2 = vector2.normalized;
		aAONPFIMGLM.LOAMKFDBMPH = vector2;
	}

	private PJMCJFAEDFP HCENDBGLEEH()
	{
		if (KKNCJOINMJC.FGHIOHCPJCF is GEDOJPFMCMG lHNLBNABPBD)
		{
			return KKNCJOINMJC.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(lHNLBNABPBD);
		}
		return KKNCJOINMJC.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL;
	}

	[CompilerGenerated]
	private void JGOOBFGBFGH()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xF1*/;
		}
		/*Error near IL_004f: Unknown opcode: 0xED*/;
	}
}
