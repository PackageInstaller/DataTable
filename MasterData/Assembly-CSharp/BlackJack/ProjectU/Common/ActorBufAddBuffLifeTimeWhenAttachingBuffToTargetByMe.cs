using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe : ActorBufBase
{
	public ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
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
