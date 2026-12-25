using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatByMoveDistanceOnlyAttacker(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override PropertiesId _0024bMC()
	{
		return (PropertiesId)m_confInfo.FuncParams.get_Item(0);
	}

	protected override Fix64 _0024BMC()
	{
		int num = ((_0024cQ() > _0024BQ()) ? _0024BQ() : _0024cQ());
		return (Fix64)(m_confInfo.FuncParams.get_Item(1) * num);
	}

	private int _0024BQ()
	{
		return m_owner._0024YJC();
	}

	private int _0024cQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
