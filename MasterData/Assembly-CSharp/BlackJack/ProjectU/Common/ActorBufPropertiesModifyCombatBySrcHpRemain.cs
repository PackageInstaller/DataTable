using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcHpRemain : ActorBufPropertiesModifyCombatSingle
{
	private int _0024xI;

	private int _0024XI;

	private Fix64 _0024yI;

	public ActorBufPropertiesModifyCombatBySrcHpRemain(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024xI = m_confInfo.FuncParams.get_Item(0);
		_0024XI = m_confInfo.FuncParams.get_Item(1);
		_0024yI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatBySrcHpRemain bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024BMC()
	{
		if (m_srcActorChar.GetHpPercent() <= _0024xI)
		{
			return Fix64.Zero;
		}
		if (m_srcActorChar.GetHpPercent() >= _0024XI)
		{
			return _0024yI;
		}
		return _0024yI * (new Fix64(m_srcActorChar.GetHpPercent() - _0024xI) / new Fix64(_0024XI - _0024xI));
	}
}
