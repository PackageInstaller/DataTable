using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_SoulStory : UIBaseData
{
	public SoulData soul;

	public int defaultLeftFavor;

	public int selectGroupId;

	public int selectChapterId;

	public bool showDetail;

	public static UD_SoulStory Create(SoulData soul, int defaultLeftFavor = 0, int selectGroupId = 0, int selectChapterId = 0, bool showDetail = false)
	{
		UD_SoulStory uD_SoulStory = ClassPool<UD_SoulStory>.Get();
		uD_SoulStory.soul = soul;
		uD_SoulStory.defaultLeftFavor = defaultLeftFavor;
		uD_SoulStory.selectGroupId = selectGroupId;
		uD_SoulStory.selectChapterId = selectChapterId;
		uD_SoulStory.showDetail = showDetail;
		return uD_SoulStory;
	}

	public override void OnPoolReset()
	{
		soul = null;
		defaultLeftFavor = 0;
		selectGroupId = 0;
		selectChapterId = 0;
		showDetail = false;
	}
}
