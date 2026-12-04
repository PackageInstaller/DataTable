using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_RemarkSet : UIBaseData
{
	public long friendId;

	public static UD_RemarkSet Create(long friendId)
	{
		UD_RemarkSet uD_RemarkSet = ClassPool<UD_RemarkSet>.Get();
		uD_RemarkSet.friendId = friendId;
		return uD_RemarkSet;
	}

	public override void OnPoolReset()
	{
		friendId = 0L;
	}
}
