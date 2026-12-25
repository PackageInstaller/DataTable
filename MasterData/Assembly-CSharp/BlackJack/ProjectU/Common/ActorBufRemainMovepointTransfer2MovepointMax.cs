using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemainMovepointTransfer2MovepointMax : ActorBufTriggerable
{
	private Fix64 _0024ZI;

	private Fix64 _0024aj;

	public ActorBufRemainMovepointTransfer2MovepointMax(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024ZI = Fix64.Zero;
		_0024aj = new Fix64(m_confInfo.FuncParams.get_Item(0));
	}

	protected override void _0024FlC()
	{
		_0024ZI = new Fix64(m_owner._0024vJC());
	}

	protected override void _0024ZlC()
	{
		m_propertiesGroupIdMin = PropertiesCalculater._0024Rw(PropertiesId.PropertiesId_MovePointBonus_D);
	}

	protected override bool _0024eLC(PropertiesId p1)
	{
		return p1 == PropertiesId.PropertiesId_MovePointBonus_D;
	}

	protected override int _0024fLC()
	{
		return PropertiesCalculater._0024rw(PropertiesId.PropertiesId_MovePointBonus_D);
	}

	protected override bool _0024ILC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.Zero;
		if (p1 != PropertiesId.PropertiesId_MovePointBonus_D)
		{
			return false;
		}
		Fix64 fix = new Fix64(m_owner._0024nI());
		if (fix >= _0024aj)
		{
			return true;
		}
		Fix64 fix2 = _0024aj - fix;
		p2 = ((_0024ZI <= fix2) ? _0024ZI : fix2);
		return true;
	}
}
