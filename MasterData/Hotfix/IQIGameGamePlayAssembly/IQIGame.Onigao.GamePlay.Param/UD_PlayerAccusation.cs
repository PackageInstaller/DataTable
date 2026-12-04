using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_PlayerAccusation : UIBaseData
{
	public SChatPOD ChatPod;

	public static UD_PlayerAccusation Create(SChatPOD chatPod)
	{
		UD_PlayerAccusation uD_PlayerAccusation = ClassPool<UD_PlayerAccusation>.Get();
		uD_PlayerAccusation.ChatPod = chatPod;
		return uD_PlayerAccusation;
	}

	public override void OnPoolReset()
	{
		ChatPod = null;
	}
}
