using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class DLEOGHBDLKE : ADGOOKJEIPP
{
	public DLEOGHBDLKE()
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

	public void LPGHBBNLIFA(GameObject PJIBLJBPEAO, uint LCOENBNFJBE, uint KOKKEMABOMA, uint PEHAAICBIDH)
	{
		Transform transform = PJIBLJBPEAO.transform.Find("InteractPoint");
		if (transform == null)
		{
			LoggerHelper.Error("partyitem没有找到topicon的节点");
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			PEHAAICBIDH = 521u;
		}
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(PEHAAICBIDH);
		if (dataById == null)
		{
			return;
		}
		string aIAFJJENNMK = "Assets/_UI/Lobby/LobbyEventTipItem.prefab";
		Transform transform2 = KPMGEOGIKLJ(aIAFJJENNMK, transform, Vector3.zero).transform.Find("Img_Icon");
		if (transform2 != null)
		{
			SpriteRenderer component = transform2.GetComponent<SpriteRenderer>();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal)
			{
				component.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_Durability_01_M");
				return;
			}
			string empty = string.Empty;
			component.sprite = APCFNMEIDEM.PLFANNNABBO(string.Format(arg0: (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.AmoParty) ? MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.NAHEPDAHGII.DJHKCIMONGH : MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.OGNKAADGDPK.DJHKCIMONGH, format: dataById.LPMCEFCPOFN));
		}
	}
}
