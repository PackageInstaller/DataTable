using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPropertiesModifyCombatSingle : ActorBufTriggerable
{
	protected ActorBufPropertiesModifyCombatSingle(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024mLC()
	{
		return true;
	}

	protected override void _0024zlC()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024rw(_0024bMC());
	}

	protected override void _0024ZlC()
	{
		m_propertiesGroupIdMin = PropertiesCalculater._0024Rw(_0024bMC());
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024WlC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (p1 == _0024bMC())
		{
			p2 = _0024BMC();
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	protected override void _0024FlC()
	{
	}

	protected virtual PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(0);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombat bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual Fix64 _0024BMC()
	{
		return new Fix64(m_confInfo.FuncParams.get_Item(1));
	}
}
