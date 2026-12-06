using CommonFrameWork;
using Lobby.World;

public class NEHNHAKBBHB
{
	public static string MBELAKBIKOC = "Assets/Level/Lobby/_CameraNode.prefab";

	public static string LIKEBMPFJFC = "3D/Common/Timeline/BlendAsset/LobbyCameraBlends";

	public static string JGKEMBOIDEM = "_FurnitureNewKey_";

	public static string LJMHLMDDHMA = "_FurnitureOutfitNewKey_";

	public static string HJFBDKCEMMJ = "_FurnitureThemeNewKey_";

	public static string CBJDANDMGBJ = "_FurnitureOrnamentNewKey_";

	public static string GIGDDPMLGNN = "_CommanderClothesNewKey_";

	public static string[] CIMFDNIDILK = new string[3] { "Icon_LobbyOrnament_Figurine", "Icon_LobbyOrnament_Ornament", "Icon_LobbyOrnament_Weapon" };

	public static string FBJHJELNDKJ
	{
		get
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr != null)
			{
				AFLDDPJFLJD dataById = LKPKEOCIFAI.MINKPNHIEAA.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HDPGADLGMHH, ignoreEmpty: true);
				if (dataById != null)
				{
					if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() != CKAPHICAFCE.Male)
					{
						return dataById.JJFOMLMDIKM;
					}
					return dataById.KLDCPADPDLH;
				}
			}
			if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() != CKAPHICAFCE.Male)
			{
				return "CommanderFemale";
			}
			return "CommanderMale";
		}
	}

	public NEHNHAKBBHB()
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
