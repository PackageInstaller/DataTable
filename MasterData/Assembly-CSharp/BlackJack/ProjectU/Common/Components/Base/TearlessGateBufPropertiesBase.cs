using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufPropertiesBase : TearlessGateBufBase
{
	protected TearlessGateBufPropertiesBase(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024uqe()
	{
		return true;
	}

	protected override bool _0024Wqe(PropertiesId p1)
	{
		return _0024eQe() == p1;
	}

	protected override void _0024DQe()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024rw(_0024eQe());
	}

	protected abstract PropertiesId _0024eQe();
}
