using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasePropertiesEntry : CommonActorCompBase, ICommonActorCompBasePropertiesEntry, ICommonActorComp, ICommonActorBasePropertiesEntry
{
	private IActorCompPropertiesCalc _0024IJ;

	public CommonActorCompBasePropertiesEntry(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024IJ = m_owner._0024Ocd();
		return true;
	}

	public Fix64 _0024CJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024dJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024DJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024eJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024EJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024fJC()
	{
		return _0024IJ._0024ubC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}
}
