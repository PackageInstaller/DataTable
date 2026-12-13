using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompForge : FaBaoActorCompBase, IFaBaoActorCompForge, ICommonActorComp, IFaBaoActorForge
{
	private readonly IFaBaoActorForgeDataContainer _0024DZA;

	private IFaBaoActorCompBasic _0024eZA;

	private ICommonActorCompFaBao _0024EZA;

	public FaBaoActorCompForge(IFaBaoActorCompOwner _1, IFaBaoActorForgeDataContainer _1)
		: base(_1)
	{
		_0024DZA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024EZA = m_owner._0024pfC();
		_0024eZA = m_owner._0024KPd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Jpd(int _1)
	{
		if (!_0024DZA._0024xpd(_1))
		{
			return false;
		}
		_0024EZA._0024oNC(_1);
		return true;
	}

	public bool _0024kpd(out int _1)
	{
		_1 = 0;
		if (_0024EZA._0024nNC().GetLevelMax() == _0024EZA._0024sNC())
		{
			_1 = 13008;
			return false;
		}
		if (!_0024lpd())
		{
			_1 = 13007;
			return false;
		}
		return true;
	}

	public bool _0024Kpd(out int _1)
	{
		_1 = 0;
		if (!_0024DZA._0024Wpd(out var _2))
		{
			_1 = 13025;
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024EZA._0024nNC().GetLevelInfo(_2);
		if (levelInfo.SkillPointByForge > 0)
		{
			_0024eZA._0024gpd(levelInfo.SkillPointByForge);
		}
		_0024EZA._0024ONC(_2);
		return true;
	}

	public bool _0024lpd()
	{
		ConfigDataFaBaoLevelInfo levelInfo = _0024eZA._0024Dpd().GetLevelInfo(_0024EZA._0024sNC());
		if (levelInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			if (!_0024EZA._0024tNC(forgeSlotInfo.ID))
			{
				return false;
			}
		}
		return true;
	}
}
