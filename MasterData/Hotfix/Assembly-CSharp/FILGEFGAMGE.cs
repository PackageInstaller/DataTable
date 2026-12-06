using CommonFrameWork;
using Lobby.World;
using Lobby.World.Model;
using RootMotion.FinalIK;
using UnityEngine;

public class FILGEFGAMGE
{
	private LobbyCharacterController LBMHMAJPAPD;

	private GrounderIK EEPIBPEKLGG;

	private CharacterController MNPPDNIIBBI;

	private BGOHOLAGDDL AEMDBAEHJHI;

	private bool JAJKDPCKKFN;

	private bool MJIJEBBDAOG;

	private bool DKCDILOEFKD;

	private readonly int HKLPODHLKDP = LayerMask.GetMask("DynamicEnvironment");

	public LegIK[] NMJOGEPLEAH;

	public LegIK MELABMMKCFB;

	public LegIK FLENAPBJMKJ;

	public bool MFDJADEIFIG;

	public void Update()
	{
		if (!JAJKDPCKKFN)
		{
			return;
		}
		bool flag = Physics.CheckSphere(MNPPDNIIBBI.transform.position, MNPPDNIIBBI.radius, HKLPODHLKDP, QueryTriggerInteraction.UseGlobal);
		if (!MJIJEBBDAOG && !flag && DKCDILOEFKD)
		{
			MJIJEBBDAOG = true;
		}
		if (LBMHMAJPAPD.PPCOCNBAIKE() || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ODNLJCLKNAI == HJFIHDFHLNM.MFGCJEJKJNM.Interacting)
		{
			NGBCNLLLAJF(NMBFAHLNFFF: false);
			MFDJADEIFIG = false;
			DKCDILOEFKD = true;
			return;
		}
		bool nMBFAHLNFFF = false;
		MFDJADEIFIG = false;
		if (flag && MJIJEBBDAOG)
		{
			nMBFAHLNFFF = true;
			MFDJADEIFIG = true;
		}
		NGBCNLLLAJF(nMBFAHLNFFF);
	}

	public void LPGHBBNLIFA(LobbyCharacterController OINGEAGOEFI, GrounderIK ANJBGEDOFFD, LegIK[] NMJOGEPLEAH, CharacterController KFHGEEPMDJF, BGOHOLAGDDL CJEJGALPPKL)
	{
		BJDOOBMGAJD();
		LBMHMAJPAPD = OINGEAGOEFI;
		EEPIBPEKLGG = ANJBGEDOFFD;
		if (EEPIBPEKLGG != null)
		{
			EEPIBPEKLGG.enabled = true;
		}
		this.NMJOGEPLEAH = NMJOGEPLEAH;
		MNPPDNIIBBI = KFHGEEPMDJF;
		AEMDBAEHJHI = CJEJGALPPKL;
		if (NMJOGEPLEAH != null)
		{
			foreach (LegIK legIK in NMJOGEPLEAH)
			{
				if (!(legIK == null) && !(legIK.solver.foot.transform == null))
				{
					if (legIK.solver.foot.transform.name.EndsWith("_L"))
					{
						MELABMMKCFB = legIK;
					}
					else if (legIK.solver.foot.transform.name.EndsWith("_R"))
					{
						FLENAPBJMKJ = legIK;
					}
				}
			}
		}
		JAJKDPCKKFN = true;
		MJIJEBBDAOG = false;
		DKCDILOEFKD = false;
	}

	private void NGBCNLLLAJF(bool NMBFAHLNFFF)
	{
		if (EEPIBPEKLGG != null)
		{
			EEPIBPEKLGG.weight = (NMBFAHLNFFF ? 1 : 0);
		}
		if (NMJOGEPLEAH != null)
		{
			LegIK[] nMJOGEPLEAH = NMJOGEPLEAH;
			foreach (LegIK legIK in nMJOGEPLEAH)
			{
				if (legIK != null)
				{
					legIK.enabled = (EEPIBPEKLGG != null) & NMBFAHLNFFF;
				}
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FHFKBELNMAI(!NMBFAHLNFFF);
	}

	internal void BJDOOBMGAJD()
	{
		if (JAJKDPCKKFN)
		{
			NGBCNLLLAJF(NMBFAHLNFFF: false);
		}
		if (EEPIBPEKLGG != null)
		{
			EEPIBPEKLGG.enabled = false;
		}
		LBMHMAJPAPD = null;
		EEPIBPEKLGG = null;
		MNPPDNIIBBI = null;
		AEMDBAEHJHI = null;
		NMJOGEPLEAH = null;
		MELABMMKCFB = null;
		FLENAPBJMKJ = null;
		JAJKDPCKKFN = false;
		MJIJEBBDAOG = false;
		DKCDILOEFKD = false;
		MFDJADEIFIG = false;
	}
}
