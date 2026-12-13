using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveMoveByMoveDistanceAfterCastSkill : ActorBufPassiveMoveBase
{
	public ActorBufPassiveMoveByMoveDistanceAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override int _0024emC()
	{
		int val = _0024jq() / _0024kq();
		return _0024Jq() + Math.Min(val, _0024Kq());
	}

	private int _0024jq()
	{
		return m_owner._0024CjC();
	}

	protected override PassiveMoveType _0024uKC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int? _0024UKC()
	{
		return _0024Eq(2);
	}

	protected override int? _0024hmC()
	{
		return _0024Eq(5);
	}

	protected override PositveMoveType _0024EmC()
	{
		return PositveMoveType.PositveMoveType_None;
	}

	protected override int _0024fmC()
	{
		return 0;
	}

	protected override bool _0024FmC()
	{
		return false;
	}

	protected int _0024Jq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024kq()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Kq()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
