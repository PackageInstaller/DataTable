using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcHpRemain : ActorBufPropertiesModifyCombatSingle
{
	private int _0024WI;

	private int _0024xI;

	private Fix64 _0024XI;

	public ActorBufPropertiesModifyCombatBySrcHpRemain(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024WI = m_confInfo.FuncParams.get_Item(0);
		_0024xI = m_confInfo.FuncParams.get_Item(1);
		_0024XI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024hhC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024Pdb("ActorBufPropertiesModifyCombatBySrcHpRemain bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024HhC()
	{
		if (m_srcActorChar.GetHpPercent() <= _0024WI)
		{
			return Fix64.Zero;
		}
		if (m_srcActorChar.GetHpPercent() >= _0024xI)
		{
			return _0024XI;
		}
		return _0024XI * (new Fix64(m_srcActorChar.GetHpPercent() - _0024WI) / new Fix64(_0024xI - _0024WI));
	}
}
