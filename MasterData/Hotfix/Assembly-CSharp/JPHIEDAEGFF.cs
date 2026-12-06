using CommonFrameWork;
using Lobby.World;
using Lobby.World.Interact;
using Lobby.World.Scenes;
using UnityEngine;

public class JPHIEDAEGFF : PAKFDMOIIFN
{
	public JFCJDAOEKNB IBABPPPKDJB;

	public EHHOIKPPCHM OJCCFPONFAC;

	public Vector3 OPADFCOKLIM;

	public uint MAPBNAFHLBB;

	public float DBNGLMKAAJJ;

	private HandmadeInteractBinding EIKKHMPKPNA;

	public uint AOCJKIDLGLN()
	{
		if (LLJMDMEOLKJ != null)
		{
			return (uint)Mathf.RoundToInt((BNBIEELLEML.GBAEPEIHKLE(LLJMDMEOLKJ.transform.localEulerAngles.y) + 180f) / 3f);
		}
		return (uint)Mathf.RoundToInt((BNBIEELLEML.GBAEPEIHKLE(DBNGLMKAAJJ) + 180f) / 3f);
	}

	public void PCMOOLMCOCH(EHHOIKPPCHM OJCCFPONFAC, float OOJNHKPINKA)
	{
		if (OJCCFPONFAC == null || OJCCFPONFAC.JDCOBDCNKLP == null)
		{
			return;
		}
		if (this.OJCCFPONFAC != null && this.OJCCFPONFAC.GCOIMLPPGIH == OJCCFPONFAC.GCOIMLPPGIH && this.OJCCFPONFAC.OEEJMMKLOLE == OJCCFPONFAC.OEEJMMKLOLE)
		{
			DBNGLMKAAJJ = OOJNHKPINKA;
			if (LLJMDMEOLKJ != null)
			{
				LLJMDMEOLKJ.transform.localEulerAngles = new Vector3(0f, DBNGLMKAAJJ, 0f);
			}
			return;
		}
		this.OJCCFPONFAC = OJCCFPONFAC;
		DBNGLMKAAJJ = OOJNHKPINKA;
		if (EIKKHMPKPNA != null)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(EIKKHMPKPNA);
			}
			EIKKHMPKPNA = null;
		}
		if (LLJMDMEOLKJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
		}
		AEDNCBPCEKB();
	}

	public JPHIEDAEGFF(JFCJDAOEKNB IBABPPPKDJB, uint MAPBNAFHLBB, EHHOIKPPCHM OJCCFPONFAC, Vector3 OPADFCOKLIM, float DBNGLMKAAJJ)
	{
		this.IBABPPPKDJB = IBABPPPKDJB;
		this.OJCCFPONFAC = OJCCFPONFAC;
		this.OPADFCOKLIM = OPADFCOKLIM;
		this.MAPBNAFHLBB = MAPBNAFHLBB;
		this.DBNGLMKAAJJ = DBNGLMKAAJJ;
	}

	private void JKBKEHFODIC()
	{
		if (OJCCFPONFAC != null && OJCCFPONFAC.JDCOBDCNKLP != null)
		{
			string cLPIBAHMDDP = OJCCFPONFAC.JDCOBDCNKLP.DMLMEKCKICG;
			if (OJCCFPONFAC.JDCOBDCNKLP.PAPJDGEPNMB == 1)
			{
				Singleton<JIHMNDGPNMF>.Instance.DACEMNPMOMI(cLPIBAHMDDP, KPFNHBDMCHK);
			}
			else if (OJCCFPONFAC.JDCOBDCNKLP.PAPJDGEPNMB == 2)
			{
				Singleton<JIHMNDGPNMF>.Instance.AMBJMMHHOBL(cLPIBAHMDDP, KPFNHBDMCHK);
			}
		}
	}

	private void KPFNHBDMCHK(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		if (OJCCFPONFAC == null || OJCCFPONFAC.JDCOBDCNKLP == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDHEOPJKOBH == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
			return;
		}
		LLJMDMEOLKJ.GGIKAPJFCNL<OrnamentBinding>().NNICGGNDHGK(MAPBNAFHLBB);
		if (OJCCFPONFAC.OEEJMMKLOLE != 0)
		{
			EIKKHMPKPNA = LLJMDMEOLKJ.GGIKAPJFCNL<HandmadeInteractBinding>();
			EIKKHMPKPNA.PKBKGFGNFBL(OJCCFPONFAC);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(EIKKHMPKPNA);
			}
			else
			{
				EIKKHMPKPNA = null;
			}
		}
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		LLJMDMEOLKJ.transform.position = OPADFCOKLIM;
		LLJMDMEOLKJ.transform.localEulerAngles = new Vector3(0f, DBNGLMKAAJJ, 0f);
		LLJMDMEOLKJ.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDHEOPJKOBH.transform);
		OCPKOJOMJJE.HFIJEBLDGEF(LLJMDMEOLKJ, KBEBLHEANKM.HFBHJCMDEBI, "Reflection");
		LODGroup component = LLJMDMEOLKJ.GetComponent<LODGroup>();
		if (component != null)
		{
			LOD[] lODs = component.GetLODs();
			if (lODs.Length >= 2)
			{
				lODs[0].screenRelativeTransitionHeight = 0.01f;
				lODs[1].screenRelativeTransitionHeight = 0f;
			}
			component.SetLODs(lODs);
			component.RecalculateBounds();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (EIKKHMPKPNA != null)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(EIKKHMPKPNA);
			}
			EIKKHMPKPNA = null;
		}
		if (LLJMDMEOLKJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
		}
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		if (IBABPPPKDJB == JFCJDAOEKNB.Handmade)
		{
			JKBKEHFODIC();
		}
	}

	private void AEDNCBPCEKB()
	{
		if (OJCCFPONFAC != null && OJCCFPONFAC.JDCOBDCNKLP != null)
		{
			string text = OJCCFPONFAC.JDCOBDCNKLP.DMLMEKCKICG;
			if (OJCCFPONFAC.JDCOBDCNKLP.PAPJDGEPNMB == 1)
			{
				LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.NHPFPPALJGE(text);
			}
			else if (OJCCFPONFAC.JDCOBDCNKLP.PAPJDGEPNMB == 2)
			{
				LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.MNIKJNGBCJJ(text);
			}
			KPFNHBDMCHK(text, LLJMDMEOLKJ, null);
		}
	}
}
