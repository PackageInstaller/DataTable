using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_StoryOpening : UIBaseData
{
	public int storyCid;

	public static UD_StoryOpening Create(int cid)
	{
		UD_StoryOpening uD_StoryOpening = ClassPool.Get<UD_StoryOpening>();
		uD_StoryOpening.storyCid = cid;
		return uD_StoryOpening;
	}

	public override void OnPoolReset()
	{
		storyCid = 0;
	}
}
