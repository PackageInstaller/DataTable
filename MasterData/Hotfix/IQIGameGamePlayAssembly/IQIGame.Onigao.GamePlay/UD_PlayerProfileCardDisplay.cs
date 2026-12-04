using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_PlayerProfileCardDisplay : UIBaseData
{
	public PlayerProfilePOD playerProfileShow { get; set; }

	public SChatPOD chatPod { get; set; }

	public static UD_PlayerProfileCardDisplay Create(PlayerProfilePOD playerShow, SChatPOD chatPod = null)
	{
		UD_PlayerProfileCardDisplay uD_PlayerProfileCardDisplay = ClassPool<UD_PlayerProfileCardDisplay>.Get();
		uD_PlayerProfileCardDisplay.playerProfileShow = playerShow;
		uD_PlayerProfileCardDisplay.chatPod = chatPod;
		return uD_PlayerProfileCardDisplay;
	}

	public override void OnPoolReset()
	{
		playerProfileShow = null;
		chatPod = null;
	}
}
