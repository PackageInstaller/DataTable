using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufPropertiesBase : TearlessGateBufBase
{
	protected TearlessGateBufPropertiesBase(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024fpe()
	{
		return true;
	}

	protected override bool _0024Hpe(PropertiesId _1)
	{
		return _0024ppe() == _1;
	}

	protected override void _0024Ope()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024Pw(_0024ppe());
	}

	protected abstract PropertiesId _0024ppe();
}
