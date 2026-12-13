using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override PropertiesId _0024DLC()
	{
		return (PropertiesId)m_confInfo.FuncParams.get_Item(0);
	}

	protected override Fix64 _0024eLC()
	{
		int num = ((_0024bQ() > _0024AQ()) ? _0024AQ() : _0024bQ());
		return (Fix64)(m_confInfo.FuncParams.get_Item(1) * num);
	}

	private int _0024AQ()
	{
		return m_owner._0024CjC();
	}

	private int _0024bQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
