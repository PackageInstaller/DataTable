using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorTopLevelPropsFix : ActorCompPropertiesProvider, ICommonActorCompTopLevelPropsFix, ICommonActorComp
{
	private int _0024kk;

	private ICommonActorCompExtraProperties _0024Kk;

	public CommonActorTopLevelPropsFix(ICommonActorCompOwner _1, int _1)
		: base(_1)
	{
		_0024kk = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(_0024kk);
		if (configDataCharPropertiesTemplate == null)
		{
			return false;
		}
		_0024Kk = m_owner._0024TAC();
		_0024Kk._0024IJC(configDataCharPropertiesTemplate.PropertiesList);
		return true;
	}
}
