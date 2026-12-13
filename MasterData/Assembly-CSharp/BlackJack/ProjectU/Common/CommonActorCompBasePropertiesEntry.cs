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

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024IJ = m_owner._0024QGd();
		return true;
	}

	public Fix64 _0024zNC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024ZNC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024aoC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024AoC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024boC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024BoC()
	{
		return _0024IJ._0024qFC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}
}
