using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSBSectOrgan : BattleActorCompBase, IBattleActorCompSBSectOrgan, IBattleActorComp, ICommonActorComp, IBattleActorSBSectOrgan
{
	private bool _0024sk;

	private int _0024Sk;

	private int _0024tk;

	public BattleActorCompSBSectOrgan(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public void _0024WKC(int p1, int p2)
	{
		_0024sk = true;
		_0024Sk = p1;
		_0024tk = p2;
	}

	public bool _0024xKC()
	{
		return _0024sk;
	}

	public int _0024XKC()
	{
		return _0024Sk;
	}

	public int _0024yKC()
	{
		return _0024tk;
	}

	public SBSectOrganType _0024YKC()
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_0024XKC())?.Type ?? SBSectOrganType.SBSectOrganType_None;
	}
}
