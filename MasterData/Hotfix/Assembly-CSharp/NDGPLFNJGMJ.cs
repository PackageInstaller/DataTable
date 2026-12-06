using LogEngine;
using UnityEngine;

public class NDGPLFNJGMJ : ADGOOKJEIPP
{
	public NDGPLFNJGMJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public override void Update()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	public void LPGHBBNLIFA(GameObject PJIBLJBPEAO, EECCAIEJDDD IPBPGCGEHKI, uint PEHAAICBIDH)
	{
		Transform transform = PJIBLJBPEAO.transform.Find("TracePoint");
		if (transform == null)
		{
			LoggerHelper.Error("partyitem没有找到topicon的节点");
			return;
		}
		string aIAFJJENNMK = "Assets/_UI/Lobby/LobbyEventTipItem.prefab";
		SpriteRenderer component = KPMGEOGIKLJ(aIAFJJENNMK, transform, Vector3.zero).transform.Find("Img_Icon").GetComponent<SpriteRenderer>();
		switch (IPBPGCGEHKI)
		{
		case EECCAIEJDDD.Cleanliness:
			component.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_Durability_01_M");
			break;
		case EECCAIEJDDD.Vitality:
			component.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_DailyHeatTrace_M");
			break;
		}
	}
}
