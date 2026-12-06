using CommonFrameWork;
using Lobby.World;
using Lobby.World.Interact;
using UnityEngine;

public class GPEKGKGNCMH : ADGOOKJEIPP
{
	public HandmadeInteractBinding ODALENAGAFL;

	private Transform AKFDILDLIAA;

	public GPEKGKGNCMH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public void LPGHBBNLIFA(HandmadeInteractBinding ODALENAGAFL)
	{
		this.ODALENAGAFL = ODALENAGAFL;
		Transform transform = ODALENAGAFL.transform.Find("InteractPoint");
		if (transform == null)
		{
			return;
		}
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(ODALENAGAFL._interactType);
		if (dataById == null || dataById.IEPJMIFCGBD == 0)
		{
			return;
		}
		if (dataById.IEPJMIFCGBD == 1)
		{
			GameObject gameObject = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterSItem.prefab", transform, Vector3.zero);
			gameObject.name = $"LobbyHandmadeInteractTip_{ODALENAGAFL._handmadeItemData.OEEJMMKLOLE}";
			PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
			Transform transform2 = gameObject.transform.Find("GrpNormal");
			Transform transform3 = gameObject.transform.Find("GrpCp");
			bool flag = dataById.ELICMKOKKFL == 601;
			transform2.KJKHOEOBEPE(!flag);
			transform3.KJKHOEOBEPE(flag);
			if (flag)
			{
				AKFDILDLIAA = transform3.transform.Find("RedPoint");
			}
			else
			{
				AKFDILDLIAA = transform2.transform.Find("RedPoint");
			}
			if (!(AKFDILDLIAA != null))
			{
				return;
			}
			UICommonContainer component = AKFDILDLIAA.GetComponent<UICommonContainer>();
			if (component != null)
			{
				GameObject gameObject2 = component.HFMJBAMEBMN();
				if (gameObject2 != null)
				{
					KBEBLHEANKM.CKHENGIOEJI(gameObject2.transform, KBEBLHEANKM.FPNKAKCJJOI);
				}
			}
			AKFDILDLIAA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (dataById.IEPJMIFCGBD == 2)
		{
			GameObject gameObject3 = KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyFurnitureInterItem.prefab", transform, Vector3.zero);
			gameObject3.name = $"LobbyHandmadeInteractTip_{ODALENAGAFL._handmadeItemData.OEEJMMKLOLE}";
			PNHNJFFIMLP(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC);
			Transform transform4 = gameObject3.transform.Find("Root/Img_Icon");
			if (transform4 != null)
			{
				transform4.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
			Transform transform5 = gameObject3.transform.Find("Root/Img_Icon/Img_IconLine");
			if (transform5 != null)
			{
				transform5.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
			Transform transform6 = gameObject3.transform.Find("Root/Img_IconShadow");
			if (transform6 != null)
			{
				transform6.GetComponent<SpriteRenderer>().sprite = APCFNMEIDEM.PLFANNNABBO(dataById.LPMCEFCPOFN);
			}
		}
	}
}
