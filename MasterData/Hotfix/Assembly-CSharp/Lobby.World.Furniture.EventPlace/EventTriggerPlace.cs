using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LobbyEventManager;
using UniRx;
using UnityEngine;

namespace Lobby.World.Furniture.EventPlace;

public class EventTriggerPlace : MonoBehaviour, IHHBMCADHEK
{
	public BaseLobbyEvent lobbyEventData;

	[SerializeField]
	public uint eventId;

	public KIFAHDCJPML lobbySpotData;

	private IDisposable GHNNHHCNKNL;

	private IDisposable JPIJLBILEHA;

	public uint IJGFCLHOGPL()
	{
		return lobbySpotData?.ENJFAHGNLKK ?? 0;
	}

	public GameObject GCOOLHFBGDC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LLBMNNHHHAA()
	{
	}

	public virtual List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(500 + lobbyEventData.EventData.NLCEOGLCJCH, ignoreEmpty: true);
		if (!KODADNOCELN.DDJOICBAOMO(500 + lobbyEventData.EventData.NLCEOGLCJCH))
		{
			return new List<JJMMCMGCCEC>();
		}
		string fMEGPAFPPMG = null;
		if (dataById != null)
		{
			fMEGPAFPPMG = dataById.KGEGBMIBGFD;
		}
		return new List<JJMMCMGCCEC>
		{
			new JJMMCMGCCEC(this, JPKBLHJDOAI.MEKONCAOKFG(lobbyEventData.EventData.MOLMKCBPIAH), () =>
			{
				lobbyEventData.ICMNGAMEHMG();
			}, fMEGPAFPPMG, dataById.DGHHDPMHDAG, dataById.ELICMKOKKFL)
		};
	}

	public virtual void BLPDIPMOJAA()
	{
	}

	public uint ECPJNEDJIEA()
	{
		return 1u;
	}

	[CompilerGenerated]
	private void FCMDJJJOOMD(Unit LHNLBNABPBD)
	{
		if (!(this == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.CHICLJNEOAB(this);
		}
	}

	public void Awake()
	{
		GHNNHHCNKNL = Observable.NextFrame().DelayFrame(5).Subscribe((Unit LHNLBNABPBD) =>
		{
			if (!(this == null))
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.CHICLJNEOAB(this);
			}
		});
	}

	public void PKBKGFGNFBL(BaseLobbyEvent OPEDCGCEIGF)
	{
		lobbyEventData = OPEDCGCEIGF;
		eventId = OPEDCGCEIGF.EventId;
		FNMCIBMKENJ(OPEDCGCEIGF.EventSpotData);
	}

	[CompilerGenerated]
	private void LEBHBFNPEPK()
	{
		lobbyEventData.ICMNGAMEHMG();
	}

	public EventTriggerPlace()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool DLIJLAAOKHN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void PJGMCHGLMAD()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (null != gameObject)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.DHDENMAEPDJ(this);
		}
	}

	public virtual bool BGEKJGFPAPK()
	{
		if (lobbySpotData == null)
		{
			return false;
		}
		if (lobbyEventData.EventRoomId != MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH)
		{
			return false;
		}
		float MEEPBPJJGMN;
		return HJFIHDFHLNM.PDBKILLJELK(lobbySpotData, out MEEPBPJJGMN);
	}

	private void OnDestroy()
	{
		GHNNHHCNKNL?.Dispose();
		GHNNHHCNKNL = null;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.LLAFGECPEEC(this);
	}

	public virtual void DMHKKDLPIBK()
	{
	}

	public virtual bool FKFCDGLNJPK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void FNMCIBMKENJ(KIFAHDCJPML DKAFGABDJLJ)
	{
		lobbySpotData = DKAFGABDJLJ;
	}
}
