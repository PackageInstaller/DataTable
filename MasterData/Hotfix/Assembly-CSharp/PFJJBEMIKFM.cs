using System;
using System.Collections.Generic;
using UnityEngine.Playables;

public class PFJJBEMIKFM
{
	private List<KCLELKKEMOH> CAPBONICFCP;

	private Action MKJIIDEDGIF;

	private bool KJKJPJPOIEB;

	private KGHFHDLAKGI CEKDJPHNLFO;

	private PlayableDirector EGDAIDPAHEE;

	public void GCOIBHGFMOC()
	{
		if (CAPBONICFCP != null)
		{
			global::CBJBMMNFNCJ<List<KCLELKKEMOH>>.ReleaseGlobal(CAPBONICFCP);
			CAPBONICFCP = null;
		}
		EGDAIDPAHEE = null;
	}

	private void MDIFCBAMPHD(KCLELKKEMOH CALAGKJPPDG)
	{
		CAPBONICFCP.Remove(CALAGKJPPDG);
		if (CAPBONICFCP.Count == 0)
		{
			EGDAIDPAHEE.RebuildGraph();
			MKJIIDEDGIF?.Invoke();
			GCOIBHGFMOC();
		}
	}

	public void HCNACLAIJAB()
	{
		if (CAPBONICFCP.Count > 0)
		{
			foreach (KCLELKKEMOH item in CAPBONICFCP)
			{
				item.KBGMEINNGHJ(MDIFCBAMPHD, KJKJPJPOIEB, CEKDJPHNLFO);
			}
			return;
		}
		MKJIIDEDGIF?.Invoke();
	}

	public PFJJBEMIKFM(PlayableDirector GJLMNAGABCP, Action JJKNCOLEFOO, bool NPFLLFEBMEJ, KGHFHDLAKGI HBPIDIGCCAA = null)
	{
		EGDAIDPAHEE = GJLMNAGABCP;
		MKJIIDEDGIF = JJKNCOLEFOO;
		KJKJPJPOIEB = NPFLLFEBMEJ;
		CEKDJPHNLFO = HBPIDIGCCAA;
		CAPBONICFCP = global::CBJBMMNFNCJ<List<KCLELKKEMOH>>.BPNNBLKPKGL();
	}

	public void LDLOOKIHCMO(KCLELKKEMOH CALAGKJPPDG)
	{
		CAPBONICFCP.Add(CALAGKJPPDG);
	}
}
