using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSBSectOrgan : BattleActorCompBase, IBattleActorCompSBSectOrgan, IBattleActorComp, ICommonActorComp, IBattleActorSBSectOrgan
{
	private bool _0024Rk;

	private int _0024sk;

	private int _0024Sk;

	public BattleActorCompSBSectOrgan(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public void _0024CFC(int _1, int _1)
	{
		_0024Rk = true;
		_0024sk = _1;
		_0024Sk = _1;
	}

	public bool _0024dFC()
	{
		return _0024Rk;
	}

	public int _0024DFC()
	{
		return _0024sk;
	}

	public int _0024eFC()
	{
		return _0024Sk;
	}

	public SBSectOrganType _0024EFC()
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_0024DFC())?.Type ?? SBSectOrganType.SBSectOrganType_None;
	}
}
