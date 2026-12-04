using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_QuickPlayerInfo : UIBaseData
{
	public SChatPOD chatPod;

	public static UD_QuickPlayerInfo Create(SChatPOD pod)
	{
		UD_QuickPlayerInfo uD_QuickPlayerInfo = ClassPool<UD_QuickPlayerInfo>.Get();
		uD_QuickPlayerInfo.chatPod = pod;
		return uD_QuickPlayerInfo;
	}

	public override void OnPoolReset()
	{
		chatPod = null;
	}
}
