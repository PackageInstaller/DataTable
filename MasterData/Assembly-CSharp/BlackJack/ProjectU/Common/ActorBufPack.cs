using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPack(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4)
{
	private readonly List<ActorBufBase> _0024PI = new List<ActorBufBase>();

	protected override void _0024XlC(int p1)
	{
		foreach (ActorBufBase item in _0024PI)
		{
			item._0024ylC(p1);
		}
	}

	public override void _0024ylC(int p1)
	{
		base._0024ylC(p1);
		foreach (ActorBufBase item in _0024PI)
		{
			item._0024ylC(p1);
		}
	}

	public override bool _0024ALC()
	{
		if (!base._0024ALC())
		{
			return false;
		}
		foreach (ActorBufBase item in _0024PI)
		{
			if (!item._0024ALC())
			{
				return false;
			}
		}
		return true;
	}

	public void _0024oP(ActorBufBase p1)
	{
		p1._0024ZK(this);
		_0024PI.Add(p1);
	}

	public IEnumerable<int> _0024OP()
	{
		return Config.FuncParams;
	}

	public IEnumerable<ActorBufBase> _0024pP()
	{
		return _0024PI;
	}
}
