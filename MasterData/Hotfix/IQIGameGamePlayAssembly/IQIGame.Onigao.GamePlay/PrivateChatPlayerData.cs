using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class PrivateChatPlayerData : IReusableClass
{
	public PlayerSimplePOD player;

	public bool haveNewMessage;

	public uint MaxStore => 8u;

	public static PrivateChatPlayerData Create(PlayerSimplePOD player)
	{
		PrivateChatPlayerData privateChatPlayerData = ClassPool<PrivateChatPlayerData>.Get();
		privateChatPlayerData.player = player;
		privateChatPlayerData.haveNewMessage = false;
		return privateChatPlayerData;
	}

	public void OnReset()
	{
		PODPool<PlayerSimplePOD>.Put(player);
		player = null;
		haveNewMessage = false;
	}
}
