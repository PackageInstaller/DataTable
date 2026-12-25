using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcHpLoss : ActorBufPropertiesModifyCombatSingle
{
	private int _0024VI;

	private int _0024wI;

	private Fix64 _0024WI;

	public ActorBufPropertiesModifyCombatBySrcHpLoss(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024VI = m_confInfo.FuncParams.get_Item(0);
		_0024wI = m_confInfo.FuncParams.get_Item(1);
		_0024WI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatBySrcHpLoss bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024BMC()
	{
		if (m_srcActorChar.GetHpPercent() >= _0024VI)
		{
			return Fix64.Zero;
		}
		if (m_srcActorChar.GetHpPercent() <= _0024wI)
		{
			return _0024WI;
		}
		return _0024WI * (new Fix64(_0024VI - m_srcActorChar.GetHpPercent()) / new Fix64(_0024VI - _0024wI));
	}
}
