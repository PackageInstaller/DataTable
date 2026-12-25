using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompForge : FaBaoActorCompBase, IFaBaoActorCompForge, ICommonActorComp, IFaBaoActorForge
{
	private readonly IFaBaoActorForgeDataContainer _0024bab;

	private IFaBaoActorCompBasic _0024Bab;

	private ICommonActorCompFaBao _0024cab;

	public FaBaoActorCompForge(IFaBaoActorCompOwner p1, IFaBaoActorForgeDataContainer p2)
		: base(p1)
	{
		_0024bab = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024cab = m_owner._0024KgC();
		_0024Bab = m_owner._0024MQd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Lqd(int p1)
	{
		if (!_0024bab._0024zqd(p1))
		{
			return false;
		}
		_0024cab._0024MOC(p1);
		return true;
	}

	public bool _0024mqd(out int p1)
	{
		p1 = 0;
		if (_0024cab._0024LOC().GetLevelMax() == _0024cab._0024QOC())
		{
			p1 = 13008;
			return false;
		}
		if (!_0024nqd())
		{
			p1 = 13007;
			return false;
		}
		return true;
	}

	public bool _0024Mqd(out int p1)
	{
		p1 = 0;
		if (!_0024bab._0024Yqd(out var p2))
		{
			p1 = 13025;
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024cab._0024LOC().GetLevelInfo(p2);
		if (levelInfo.SkillPointByForge > 0)
		{
			_0024Bab._0024iqd(levelInfo.SkillPointByForge);
		}
		_0024cab._0024nOC(p2);
		return true;
	}

	public bool _0024nqd()
	{
		ConfigDataFaBaoLevelInfo levelInfo = _0024Bab._0024Fqd().GetLevelInfo(_0024cab._0024QOC());
		if (levelInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
		{
			if (!_0024cab._0024ROC(forgeSlotInfo.ID))
			{
				return false;
			}
		}
		return true;
	}
}
