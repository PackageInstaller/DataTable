using LobbyEventManager;
using LogEngine;
using UnityEngine;

public class KKKGPEABIBJ : ADGOOKJEIPP
{
	private BaseLobbyEvent ENHGJBPOMIE;

	public void AMHGBJMOHKE(BaseLobbyEvent ENHGJBPOMIE, GameObject KHEDEJIDDEN)
	{
		if (KHEDEJIDDEN == null)
		{
			LoggerHelper.Error("LobbyEventTipItem eventTriggerPlace == null.");
			return;
		}
		Transform transform = KHEDEJIDDEN.transform;
		if (transform == null)
		{
			LoggerHelper.Error("LobbyEventTipItem eventTriggerPlace.transform == null.");
			return;
		}
		transform.position += new Vector3(0f, 2f, 0f);
		KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyEventTipItem.prefab", transform, Vector3.zero);
		SpriteRenderer componentInChildren = HLMOFAMOPEF.GetComponentInChildren<SpriteRenderer>();
		if (!(componentInChildren == null))
		{
			string pPLJJKBFGDO = "";
			if (ENHGJBPOMIE.Priority == LDLFGDNEKJI.Core)
			{
				pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(501L).LPMCEFCPOFN;
			}
			else if (ENHGJBPOMIE.Priority == LDLFGDNEKJI.Important)
			{
				pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(502L).LPMCEFCPOFN;
			}
			else if (ENHGJBPOMIE.Priority == LDLFGDNEKJI.Normal)
			{
				pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(503L).LPMCEFCPOFN;
			}
			else if (ENHGJBPOMIE.Priority == LDLFGDNEKJI.Random)
			{
				pPLJJKBFGDO = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(504L).LPMCEFCPOFN;
			}
			componentInChildren.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
			PHGOAMJKHEP(JMIBAFKJDJF: true);
		}
	}

	public KKKGPEABIBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}
}
