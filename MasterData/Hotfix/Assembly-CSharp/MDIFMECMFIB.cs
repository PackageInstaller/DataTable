using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MDIFMECMFIB : BOKNLBMHDEO, MLOCLDHOPAO
{
	private class PCCCAADNOPP
	{
		public GameObject MLLNNPOCEDM;

		public SceneParticleChainPlacer[] HKINPLFLODO;

		public NOIBENINIII GKAJGGPDEPI;

		public NOIBENINIII CIHOBLAFLGL;

		public uint DLDAGDLLGNM;

		public uint OGJFDIINAHI;

		public Vector3 PKILCFJLIDB;

		public Vector3 BNPMADONBLI;

		public float FHDHKCANPLA;

		public PCCCAADNOPP()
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

	private List<PCCCAADNOPP> PEHHBBELALE;

	private AEOOMDFCNJA PNEKJOCHGFB;

	private string PKLENEOPMCN;

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		PNEKJOCHGFB = DNCPDCJEAIG.MAOHHLJACDI.PHLLINGPAIJ;
		PKLENEOPMCN = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(DNCPDCJEAIG.MAOHHLJACDI.PGPGMJEKCPC.GHGOFCGKAOM);
		PNEKJOCHGFB.LMKPFOCIDJM.BKLNOBHICGJ(LLHNKEFIEOP);
		PEHHBBELALE = new List<PCCCAADNOPP>((int)(DNCPDCJEAIG.MAOHHLJACDI.PGPGMJEKCPC.BLJIOGBOKNK - 1));
	}

	public override void GCOIBHGFMOC()
	{
		if (PNEKJOCHGFB != null)
		{
			PNEKJOCHGFB.LMKPFOCIDJM.MODICEEOPPK(LLHNKEFIEOP);
		}
		foreach (PCCCAADNOPP item in PEHHBBELALE)
		{
			GAJLEEMFKKJ(item);
		}
		PEHHBBELALE.Clear();
		PNEKJOCHGFB = null;
		PKLENEOPMCN = null;
		base.GCOIBHGFMOC();
	}

	public void HIIHJLINEFP()
	{
		for (int num = PEHHBBELALE.Count - 1; num >= 0; num--)
		{
			PCCCAADNOPP pCCCAADNOPP = PEHHBBELALE.get_Item(num);
			if (pCCCAADNOPP.MLLNNPOCEDM == null || PNEKJOCHGFB.IEFDKAJHLFM >= pCCCAADNOPP.FHDHKCANPLA)
			{
				GAJLEEMFKKJ(pCCCAADNOPP);
				PEHHBBELALE.RemoveAt(num);
			}
			else
			{
				KPONFOPDDAL(pCCCAADNOPP);
			}
		}
	}

	private void LLHNKEFIEOP(NOIBENINIII CONEILLICCH, NOIBENINIII JCECOLIPJCB)
	{
		FKKJMPBKBCB pGPGMJEKCPC = DNCPDCJEAIG.MAOHHLJACDI.PGPGMJEKCPC;
		if (string.IsNullOrEmpty(PKLENEOPMCN) || pGPGMJEKCPC.JBAFEFIEKIC <= 0f)
		{
			return;
		}
		PCCCAADNOPP pCCCAADNOPP = new PCCCAADNOPP
		{
			GKAJGGPDEPI = CONEILLICCH,
			CIHOBLAFLGL = JCECOLIPJCB,
			DLDAGDLLGNM = PNEKJOCHGFB.KBMHAGEEJDL,
			OGJFDIINAHI = JCECOLIPJCB.DECAHODEMEC,
			PKILCFJLIDB = PNEKJOCHGFB.MICOJKOEJPG,
			BNPMADONBLI = JCECOLIPJCB.COAJIAIFHLN.NNIKPDKALCI,
			FHDHKCANPLA = PNEKJOCHGFB.IEFDKAJHLFM + pGPGMJEKCPC.JBAFEFIEKIC
		};
		try
		{
			pCCCAADNOPP.MLLNNPOCEDM = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC(PKLENEOPMCN, DNCPDCJEAIG.FMFKPIGFEJD);
			if (pCCCAADNOPP.MLLNNPOCEDM == null)
			{
				Debug.LogWarning("[DarKovChain] Chain effect load failed, path=" + PKLENEOPMCN);
				return;
			}
			pCCCAADNOPP.MLLNNPOCEDM.SetActive(value: false);
			pCCCAADNOPP.HKINPLFLODO = pCCCAADNOPP.MLLNNPOCEDM.GetComponentsInChildren<SceneParticleChainPlacer>(includeInactive: true);
			if (pCCCAADNOPP.HKINPLFLODO.Length == 0)
			{
				Debug.LogWarning("[DarKovChain] Chain effect has no SceneParticleChainPlacer, path=" + PKLENEOPMCN);
				GAJLEEMFKKJ(pCCCAADNOPP);
			}
			else
			{
				KPONFOPDDAL(pCCCAADNOPP);
				pCCCAADNOPP.MLLNNPOCEDM.SetActive(value: true);
				PEHHBBELALE.Add(pCCCAADNOPP);
			}
		}
		catch (Exception ex)
		{
			GAJLEEMFKKJ(pCCCAADNOPP);
			Debug.LogWarning("[DarKovChain] Chain effect setup failed, path=" + PKLENEOPMCN + ", error=" + ex.Message);
		}
	}

	private static Vector3 DIGBPALPCIE(ref NOIBENINIII DKCCIKDMMLJ, uint BELEJMIPJMO, Vector3 HOIOOMJHBJL)
	{
		if (DKCCIKDMMLJ != null && DKCCIKDMMLJ.DECAHODEMEC == BELEJMIPJMO && !DKCCIKDMMLJ.PCEENLDJAOB)
		{
			if (DKCCIKDMMLJ.MNBPAODDDJG?.AEDJMLFFOEH != null)
			{
				return DKCCIKDMMLJ.MNBPAODDDJG.AEDJMLFFOEH.position;
			}
			return DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
		}
		DKCCIKDMMLJ = null;
		return HOIOOMJHBJL;
	}

	private void GAJLEEMFKKJ(PCCCAADNOPP HDJGHIGNODI)
	{
		if (!(HDJGHIGNODI.MLLNNPOCEDM == null))
		{
			HDJGHIGNODI.MLLNNPOCEDM.SetActive(value: false);
			DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(HDJGHIGNODI.MLLNNPOCEDM, PKLENEOPMCN);
			HDJGHIGNODI.MLLNNPOCEDM = null;
		}
	}

	private void KPONFOPDDAL(PCCCAADNOPP HDJGHIGNODI)
	{
		HDJGHIGNODI.PKILCFJLIDB = DIGBPALPCIE(ref HDJGHIGNODI.GKAJGGPDEPI, HDJGHIGNODI.DLDAGDLLGNM, HDJGHIGNODI.PKILCFJLIDB);
		HDJGHIGNODI.BNPMADONBLI = DIGBPALPCIE(ref HDJGHIGNODI.CIHOBLAFLGL, HDJGHIGNODI.OGJFDIINAHI, HDJGHIGNODI.BNPMADONBLI);
		HDJGHIGNODI.MLLNNPOCEDM.transform.position = HDJGHIGNODI.PKILCFJLIDB;
		SceneParticleChainPlacer[] hKINPLFLODO = HDJGHIGNODI.HKINPLFLODO;
		foreach (SceneParticleChainPlacer sceneParticleChainPlacer in hKINPLFLODO)
		{
			if (sceneParticleChainPlacer != null)
			{
				sceneParticleChainPlacer.JMBFLGFDHDE(HDJGHIGNODI.PKILCFJLIDB, HDJGHIGNODI.BNPMADONBLI);
			}
		}
	}
}
