using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_NewStoryChapter : UIBaseData
{
	public SoulData soul;

	public int groupId;

	public int selectChapterId;

	public static UD_NewStoryChapter Create(SoulData soul, int groupId, int selectChapterId = 0)
	{
		UD_NewStoryChapter uD_NewStoryChapter = ClassPool<UD_NewStoryChapter>.Get();
		uD_NewStoryChapter.soul = soul;
		uD_NewStoryChapter.groupId = groupId;
		uD_NewStoryChapter.selectChapterId = selectChapterId;
		return uD_NewStoryChapter;
	}

	public override void OnPoolReset()
	{
		soul = null;
		groupId = 0;
		selectChapterId = 0;
	}
}
