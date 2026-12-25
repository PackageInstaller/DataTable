using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraFogVisualFieldRange : ActorBufBase
{
	public ActorBufExtraFogVisualFieldRange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public SkillFormType _0024qO()
	{
		return (SkillFormType)m_confInfo.FuncParams.get_Item(0);
	}
}
