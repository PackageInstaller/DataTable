using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPropertiesModifyCombatSingle : ActorBufTriggerable
{
	protected ActorBufPropertiesModifyCombatSingle(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024OKC()
	{
		return true;
	}

	protected override void _0024BKC()
	{
		m_propertiesGroupMask |= PropertiesCalculater._0024Pw(_0024DLC());
	}

	protected override void _0024cKC()
	{
		m_propertiesGroupIdMin = PropertiesCalculater._0024qw(_0024DLC());
	}

	protected override bool _0024jKC(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024OKC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024zkC())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_1 == _0024DLC())
		{
			_1 = _0024eLC();
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected override void _0024ikC()
	{
	}

	protected virtual PropertiesId _0024DLC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(0);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024rdb("ActorBufPropertiesModifyCombat bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual Fix64 _0024eLC()
	{
		return new Fix64(m_confInfo.FuncParams.get_Item(1));
	}
}
