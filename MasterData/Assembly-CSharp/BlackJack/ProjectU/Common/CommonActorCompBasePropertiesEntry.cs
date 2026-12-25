using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasePropertiesEntry : CommonActorCompBase, ICommonActorCompBasePropertiesEntry, ICommonActorComp, ICommonActorBasePropertiesEntry
{
	private IActorCompPropertiesCalc _0024jJ;

	public CommonActorCompBasePropertiesEntry(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024jJ = m_owner._0024SHd();
		return true;
	}

	public Fix64 _0024XOC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_HpMaxWhite_F);
	}

	public Fix64 _0024yOC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_AttackWhite_F);
	}

	public Fix64 _0024YOC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_PhysicDefendWhite_F);
	}

	public Fix64 _0024zOC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_SpiritWhite_F);
	}

	public Fix64 _0024ZOC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_MagicDefendWhite_F);
	}

	public Fix64 _0024apC()
	{
		return _0024jJ._0024LGC(PropertiesId.PropertiesId_CriticalRateWhite_F);
	}
}
