using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorTopLevelPropsFix : ActorCompPropertiesProvider, ICommonActorCompTopLevelPropsFix, ICommonActorComp
{
	private int _0024Kk;

	private ICommonActorCompExtraProperties _0024lk;

	public CommonActorTopLevelPropsFix(ICommonActorCompOwner p1, int p2)
		: base(p1)
	{
		_0024Kk = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(_0024Kk);
		if (configDataCharPropertiesTemplate == null)
		{
			return false;
		}
		_0024lk = m_owner._0024lgC();
		_0024lk._0024DpC(configDataCharPropertiesTemplate.PropertiesList);
		return true;
	}
}
