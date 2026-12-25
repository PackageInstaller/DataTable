using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveMoveByMoveDistanceAfterCastSkill : ActorBufPassiveMoveBase
{
	public ActorBufPassiveMoveByMoveDistanceAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024BnC()
	{
		int val = _0024Jq() / _0024Kq();
		return _0024kq() + Math.Min(val, _0024lq());
	}

	private int _0024Jq()
	{
		return m_owner._0024YJC();
	}

	protected override PassiveMoveType _0024RLC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int? _0024sLC()
	{
		return _0024fq(2);
	}

	protected override int? _0024EnC()
	{
		return _0024fq(5);
	}

	protected override PositveMoveType _0024cnC()
	{
		return PositveMoveType.PositveMoveType_None;
	}

	protected override int _0024CnC()
	{
		return 0;
	}

	protected override bool _0024dnC()
	{
		return false;
	}

	protected int _0024kq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Kq()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024lq()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
