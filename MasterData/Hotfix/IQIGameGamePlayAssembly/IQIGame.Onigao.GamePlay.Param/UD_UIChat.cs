using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_UIChat : UIBaseData
{
	public long targetPid;

	public static UD_UIChat Create(long pid)
	{
		UD_UIChat uD_UIChat = ClassPool<UD_UIChat>.Get();
		uD_UIChat.targetPid = pid;
		return uD_UIChat;
	}

	public override void OnPoolReset()
	{
		targetPid = 0L;
	}
}
