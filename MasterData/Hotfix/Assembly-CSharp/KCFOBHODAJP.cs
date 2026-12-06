using CommonFrameWork;
using UnityEngine;

public class KCFOBHODAJP
{
	private GameObject HKHNLOMKDMN;

	public NCNLJOAEJGK LLMDEDJFAED;

	public KKBEGBNPCPP DKGFNKMGOME;

	public GEDOJPFMCMG KBMONOHFAIG;

	public GEDOJPFMCMG EBFAGBDLGDJ;

	public Vector3 MCPKBJGHOOL;

	private BattleAttackArrow CILGLFHCBIJ;

	public void LPGHBBNLIFA(GLKMFDJKPKJ CBJNHMPKKCN)
	{
		LLMDEDJFAED = CBJNHMPKKCN.BHHDFGNPJGE;
		DKGFNKMGOME = CBJNHMPKKCN.DKGFNKMGOME;
		KBMONOHFAIG = CBJNHMPKKCN.HLONCDAPKEE;
		MCPKBJGHOOL = CBJNHMPKKCN.MCPKBJGHOOL;
		EBFAGBDLGDJ = CBJNHMPKKCN.EBFAGBDLGDJ;
	}

	public void NALMLFBHNBK()
	{
		if (HKHNLOMKDMN != null)
		{
			HKHNLOMKDMN.SetActive(value: false);
		}
		LLMDEDJFAED = null;
	}

	public void GHHMGPGKEBD(Transform IIHMKDNGOAA, bool DMFOAMPAFJL = false)
	{
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = new GameObject("ArrowObj");
			HKHNLOMKDMN.transform.SetParent(IIHMKDNGOAA);
			CILGLFHCBIJ = HKHNLOMKDMN.AddComponent<BattleAttackArrow>();
		}
		else
		{
			HKHNLOMKDMN.SetActive(value: true);
			CILGLFHCBIJ = HKHNLOMKDMN.GetComponent<BattleAttackArrow>();
		}
		GEDOJPFMCMG gEDOJPFMCMG = EBFAGBDLGDJ ?? Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		if (gEDOJPFMCMG == null || KBMONOHFAIG == gEDOJPFMCMG)
		{
			HKHNLOMKDMN.SetActive(value: false);
			return;
		}
		HKHNLOMKDMN.transform.position = gEDOJPFMCMG.AMPNKEIAONA;
		GEDOJPFMCMG gEDOJPFMCMG2;
		if (EBFAGBDLGDJ != null && (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE == null || EBFAGBDLGDJ.GPNEDNDNELJ != Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.GPNEDNDNELJ))
		{
			gEDOJPFMCMG2 = EBFAGBDLGDJ;
		}
		else
		{
			gEDOJPFMCMG2 = ((Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null) ? Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD : Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
		}
		GEDOJPFMCMG gEDOJPFMCMG3;
		if (KBMONOHFAIG != null && (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE == null || KBMONOHFAIG.GPNEDNDNELJ != Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.GPNEDNDNELJ))
		{
			gEDOJPFMCMG3 = KBMONOHFAIG;
		}
		else
		{
			gEDOJPFMCMG3 = ((Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null) ? Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD : Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
		}
		if (gEDOJPFMCMG2 == null || gEDOJPFMCMG3 == null || gEDOJPFMCMG2.NLCEOGLCJCH == FEEBKCEFLHH.eSupport || gEDOJPFMCMG3.NLCEOGLCJCH == FEEBKCEFLHH.eSupport)
		{
			HKHNLOMKDMN.SetActive(value: false);
			return;
		}
		AEMIODFJKKJ aEMIODFJKKJ = gEDOJPFMCMG2.AEMIODFJKKJ;
		AEMIODFJKKJ aEMIODFJKKJ2 = gEDOJPFMCMG3.AEMIODFJKKJ;
		if (aEMIODFJKKJ == null || aEMIODFJKKJ2 == null)
		{
			HKHNLOMKDMN.SetActive(value: false);
			return;
		}
		PNKNHPBGGFG pNKNHPBGGFG = (aEMIODFJKKJ as BOJFGPGNBNC)?.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
		PNKNHPBGGFG pNKNHPBGGFG2 = (aEMIODFJKKJ2 as BOJFGPGNBNC)?.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
		if (pNKNHPBGGFG == null)
		{
			HKHNLOMKDMN.SetActive(value: false);
			NKPCJIMOOLG.HCACLDKOOCC(aEMIODFJKKJ.MOLMKCBPIAH + " ChestNode not found. Try reimporting the model.");
		}
		else if (pNKNHPBGGFG2 == null)
		{
			HKHNLOMKDMN.SetActive(value: false);
			NKPCJIMOOLG.HCACLDKOOCC(aEMIODFJKKJ2.MOLMKCBPIAH + " ChestNode not found. Try reimporting the model.");
		}
		else
		{
			Vector3 fEJNILNCPEL = pNKNHPBGGFG.OPADFCOKLIM;
			Vector3 bHPNAHLMIHE = pNKNHPBGGFG2.OPADFCOKLIM;
			CILGLFHCBIJ.LPGHBBNLIFA(fEJNILNCPEL, bHPNAHLMIHE, HKHNLOMKDMN, DKGFNKMGOME, DMFOAMPAFJL);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (HKHNLOMKDMN != null)
		{
			Object.Destroy(HKHNLOMKDMN);
			HKHNLOMKDMN = null;
		}
		LLMDEDJFAED = null;
		KBMONOHFAIG = null;
	}

	public void JACPEEOFFFP(HCMEGELGGDA MJCGECFOFLP, NCNLJOAEJGK FOLIMFHAPKK)
	{
		LLMDEDJFAED = FOLIMFHAPKK;
		DKGFNKMGOME = KKBEGBNPCPP.SuppressTo;
		KBMONOHFAIG = MJCGECFOFLP;
		MCPKBJGHOOL = Vector3.one;
	}

	public void AIAKCNADNJN(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, Transform IIHMKDNGOAA)
	{
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = new GameObject("ArrowObj");
			HKHNLOMKDMN.transform.SetParent(IIHMKDNGOAA);
			CILGLFHCBIJ = HKHNLOMKDMN.AddComponent<BattleAttackArrow>();
		}
		else
		{
			HKHNLOMKDMN.SetActive(value: true);
			CILGLFHCBIJ = HKHNLOMKDMN.GetComponent<BattleAttackArrow>();
		}
		HKHNLOMKDMN.transform.position = KBMONOHFAIG.AMPNKEIAONA;
		CILGLFHCBIJ.LPGHBBNLIFA(FEJNILNCPEL, BHPNAHLMIHE, HKHNLOMKDMN, DKGFNKMGOME);
	}

	public KCFOBHODAJP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
