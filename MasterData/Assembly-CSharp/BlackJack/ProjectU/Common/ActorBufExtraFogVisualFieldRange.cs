using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraFogVisualFieldRange : ActorBufBase
{
	public ActorBufExtraFogVisualFieldRange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public SkillFormType _0024qO()
	{
		return (SkillFormType)m_confInfo.FuncParams.get_Item(0);
	}
}
