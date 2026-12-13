using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufPropertiesBase : TearlessGateBufBase
{
	protected TearlessGateBufPropertiesBase(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024tIe()
	{
		return true;
	}

	protected override bool _0024VIe(PropertiesId _1)
	{
		return _0024dje() == _1;
	}

	protected override void _0024Cje()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024qw(_0024dje());
	}

	protected abstract PropertiesId _0024dje();
}
