using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByHpLoss : ActorBufPropertiesModifyCombatSingle
{
	private int _0024uI;

	private int _0024UI;

	private Fix64 _0024vI;

	public ActorBufPropertiesModifyCombatByHpLoss(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024uI = m_confInfo.FuncParams.get_Item(0);
		_0024UI = m_confInfo.FuncParams.get_Item(1);
		_0024vI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatByHpLoss bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024BMC()
	{
		if (m_owner.GetHpPercent() >= _0024uI)
		{
			return Fix64.Zero;
		}
		if (m_owner.GetHpPercent() <= _0024UI)
		{
			return _0024vI;
		}
		return _0024vI * (new Fix64(_0024uI - m_owner.GetHpPercent()) / new Fix64(_0024uI - _0024UI));
	}
}
