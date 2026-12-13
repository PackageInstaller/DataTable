using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemainMovepointTransfer2MovepointMax : ActorBufTriggerable
{
	private Fix64 _0024zI;

	private Fix64 _0024ZI;

	public ActorBufRemainMovepointTransfer2MovepointMax(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024zI = Fix64.Zero;
		_0024ZI = new Fix64(m_confInfo.FuncParams.get_Item(0));
	}

	protected override void _0024LFC()
	{
		_0024zI = new Fix64(m_owner._0024dEC());
	}

	protected override void _0024FgC()
	{
		m_propertiesGroupIdMin = PropertiesCalculater._0024Qw(PropertiesId.PropertiesId_MovePointBonus_D);
	}

	protected override bool _0024kgC(PropertiesId _1)
	{
		return _1 == PropertiesId.PropertiesId_MovePointBonus_D;
	}

	protected override int _0024lgC()
	{
		return PropertiesCalculater._0024qw(PropertiesId.PropertiesId_MovePointBonus_D);
	}

	protected override bool _0024OgC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		if (_1 != PropertiesId.PropertiesId_MovePointBonus_D)
		{
			return false;
		}
		Fix64 fix = new Fix64(m_owner._0024nI());
		if (fix >= _0024ZI)
		{
			return true;
		}
		Fix64 fix2 = _0024ZI - fix;
		_1 = ((_0024zI <= fix2) ? _0024zI : fix2);
		return true;
	}
}
