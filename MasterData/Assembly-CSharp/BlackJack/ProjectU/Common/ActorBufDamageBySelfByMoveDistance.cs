using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfByMoveDistance : ActorBufDamageBySelfBase
{
	public ActorBufDamageBySelfByMoveDistance(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	private int _0024An()
	{
		return m_owner._0024YJC();
	}

	private int _0024bn()
	{
		return m_confInfo.FuncParams.get_Item(15);
	}

	private int _0024Bn()
	{
		return m_confInfo.FuncParams.get_Item(16);
	}

	private int _0024cn()
	{
		return m_confInfo.FuncParams.get_Item(17);
	}

	private int _0024Cn()
	{
		return m_confInfo.FuncParams.get_Item(18);
	}

	protected override bool _0024ZLC()
	{
		return false;
	}

	protected override Fix64 _0024amC()
	{
		int num = ((_0024An() >= _0024bn()) ? _0024bn() : _0024An());
		if (num < _0024Bn())
		{
			return new Fix64(_0024Cn()) / Formula.Fix64_10000;
		}
		return new Fix64(_0024Cn() + (num - _0024Bn() + 1) * _0024cn()) / Formula.Fix64_10000;
	}
}
