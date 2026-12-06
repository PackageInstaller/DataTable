using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BADGGBFHGKP
{
	[CompilerGenerated]
	private static readonly BADGGBFHGKP DHBKPJJECND__BackingField = new BADGGBFHGKP();

	private List<GBNFMENIKEB> EPGLPEMPNMK = new List<GBNFMENIKEB>();

	private List<GBNFMENIKEB> BLLKGFGGGMD = new List<GBNFMENIKEB>();

	public static BADGGBFHGKP IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
	}

	public void LIKDJPIGFAF(MDOOOEFIHNC DKCCIKDMMLJ, string FCMKJABEDAA, OLCOOAIMEIK DIFLCPNCKEC)
	{
		GBNFMENIKEB gBNFMENIKEB;
		if (EPGLPEMPNMK.Count <= 0)
		{
			ADOBOCBBBHF aDOBOCBBBHF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<ADOBOCBBBHF>(LODPNJFOIBN.UIChessCombatMainPanel);
			if (aDOBOCBBBHF == null)
			{
				return;
			}
			gBNFMENIKEB = aDOBOCBBBHF.CEOELKIDHLI();
		}
		else
		{
			gBNFMENIKEB = EPGLPEMPNMK.get_Item(EPGLPEMPNMK.Count - 1);
			EPGLPEMPNMK.RemoveAt(EPGLPEMPNMK.Count - 1);
		}
		if (!(gBNFMENIKEB.IIOABMACGMK == null))
		{
			gBNFMENIKEB.LIKDJPIGFAF(DKCCIKDMMLJ, FCMKJABEDAA, DIFLCPNCKEC);
			BLLKGFGGGMD.Add(gBNFMENIKEB);
		}
	}

	public void MHEEICBDOEE()
	{
		EPGLPEMPNMK.Clear();
		BLLKGFGGGMD.Clear();
	}

	public void Update(float PHLIBECGKMO)
	{
		Camera main = Camera.main;
		for (int num = BLLKGFGGGMD.Count - 1; num >= 0; num--)
		{
			GBNFMENIKEB gBNFMENIKEB = BLLKGFGGGMD.get_Item(num);
			if (gBNFMENIKEB.PKCIKMMAODB(PHLIBECGKMO, main))
			{
				gBNFMENIKEB.ILLIIPANEOH();
				BLLKGFGGGMD.RemoveAt(num);
				EPGLPEMPNMK.Add(gBNFMENIKEB);
			}
		}
	}
}
