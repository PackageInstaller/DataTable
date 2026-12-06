using CommonFrameWork;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class IPBGIBFCFKC : ADGOOKJEIPP
{
	private KGMCKCGNLHH IFBLHGKEHJJ;

	public IPBGIBFCFKC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public void MPCNKJNKGOL(KGMCKCGNLHH IFBLHGKEHJJ, Vector3 HIBJHKBGELE)
	{
		GameObject gameObject = GameObject.Find("[LobbyPartyPlotTopRoot]");
		if (gameObject == null)
		{
			gameObject = new GameObject("[LobbyPartyPlotTopRoot]");
		}
		Transform transform = new GameObject($"[nodeId = {IFBLHGKEHJJ.OMLLHNECHED}]").transform;
		if (transform == null)
		{
			LoggerHelper.Error("LobbyPartyPlotTopIcon transform == null.");
			return;
		}
		transform.position += new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y + 2f, HIBJHKBGELE.z);
		transform.SetParent(gameObject.transform, worldPositionStays: true);
		KPMGEOGIKLJ("Assets/_UI/Lobby/LobbyEventTipItem.prefab", transform, Vector3.zero).transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.NJJPFLNOOFC.transform);
		SpriteRenderer componentInChildren = HLMOFAMOPEF.GetComponentInChildren<SpriteRenderer>();
		if (componentInChildren == null)
		{
			return;
		}
		string text = "";
		string arg = "Party1";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			text = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(521L).LPMCEFCPOFN;
		}
		else
		{
			FCHBBIOKNLE dataById = LKPKEOCIFAI.LPIFMKDHAAG.GetDataById(IFBLHGKEHJJ.HLONONMPEDJ);
			PGHHLLCJJJH dataById2 = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(dataById.HBAMABIFEIL);
			if (dataById2 != null)
			{
				arg = dataById2.DJHKCIMONGH;
			}
			text = ((IFBLHGKEHJJ.IHAAMANEKNM != KGMCKCGNLHH.BMBABILIBMH.Dialogue) ? string.Format(LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(512L).LPMCEFCPOFN, arg) : string.Format(LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(511L).LPMCEFCPOFN, arg));
		}
		componentInChildren.sprite = APCFNMEIDEM.PLFANNNABBO(text);
		PHGOAMJKHEP(JMIBAFKJDJF: true);
	}
}
