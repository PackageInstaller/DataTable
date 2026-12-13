using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPropertiesModifyCombatSingle : ActorBufTriggerable
{
	protected ActorBufPropertiesModifyCombatSingle(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024sgC()
	{
		return true;
	}

	protected override void _0024fgC()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024qw(_0024hhC());
	}

	protected override void _0024FgC()
	{
		m_propertiesGroupIdMin = PropertiesCalculater._0024Qw(_0024hhC());
	}

	protected override bool _0024MgC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024sgC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024CgC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_1 == _0024hhC())
		{
			_1 = _0024HhC();
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected override void _0024LFC()
	{
	}

	protected virtual PropertiesId _0024hhC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(0);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024Pdb("ActorBufPropertiesModifyCombat bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual Fix64 _0024HhC()
	{
		return new Fix64(m_confInfo.FuncParams.get_Item(1));
	}
}
