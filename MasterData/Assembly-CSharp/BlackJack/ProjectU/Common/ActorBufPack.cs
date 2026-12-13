using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPack(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1)
{
	private readonly List<ActorBufBase> _0024pI = new List<ActorBufBase>();

	protected override void _0024DgC(int _1)
	{
		foreach (ActorBufBase item in _0024pI)
		{
			item._0024egC(_1);
		}
	}

	public override void _0024egC(int _1)
	{
		base._0024egC(_1);
		foreach (ActorBufBase item in _0024pI)
		{
			item._0024egC(_1);
		}
	}

	public override bool _0024GgC()
	{
		if (!base._0024GgC())
		{
			return false;
		}
		foreach (ActorBufBase item in _0024pI)
		{
			if (!item._0024GgC())
			{
				return false;
			}
		}
		return true;
	}

	public void _0024oP(ActorBufBase _1)
	{
		_1._0024ZK(this);
		_0024pI.Add(_1);
	}

	public IEnumerable<int> _0024OP()
	{
		return Config.FuncParams;
	}

	public IEnumerable<ActorBufBase> _0024pP()
	{
		return _0024pI;
	}
}
