using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompForge : FaBaoActorCompBase, IFaBaoActorCompForge, ICommonActorComp, IFaBaoActorForge
{
	private readonly IFaBaoActorForgeDataContainer _0024MXA;

	private IFaBaoActorCompBasic _0024nXA;

	private ICommonActorCompFaBao _0024NXA;

	public FaBaoActorCompForge(IFaBaoActorCompOwner _1, IFaBaoActorForgeDataContainer _1)
		: base(_1)
	{
		_0024MXA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024NXA = m_owner._0024tAC();
		_0024nXA = m_owner._0024Hld();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024GKd(int _1)
	{
		if (!_0024MXA._0024uKd(_1))
		{
			return false;
		}
		_0024NXA._0024RjC(_1);
		return true;
	}

	public bool _0024hKd(out int _1)
	{
		_1 = 0;
		if (_0024NXA._0024QjC().GetLevelMax() == _0024NXA._0024VjC())
		{
			_1 = 13008;
			return false;
		}
		if (!_0024iKd())
		{
			_1 = 13007;
			return false;
		}
		return true;
	}

	public bool _0024HKd(out int _1)
	{
		_1 = 0;
		if (!_0024MXA._0024TKd(out var _2))
		{
			_1 = 13025;
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024NXA._0024QjC().GetLevelInfo(_2);
		if (levelInfo.SkillPointByForge > 0)
		{
			_0024nXA._0024dKd(levelInfo.SkillPointByForge);
		}
		_0024NXA._0024sjC(_2);
		return true;
	}

	public bool _0024iKd()
	{
		ConfigDataFaBaoLevelInfo levelInfo = _0024nXA._0024AKd().GetLevelInfo(_0024NXA._0024VjC());
		if (levelInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			if (!_0024NXA._0024WjC(forgeSlotInfo.ID))
			{
				return false;
			}
		}
		return true;
	}
}
