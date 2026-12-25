using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe : ActorBufBase
{
	public ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
	}

	public int _0024jJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024JJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
