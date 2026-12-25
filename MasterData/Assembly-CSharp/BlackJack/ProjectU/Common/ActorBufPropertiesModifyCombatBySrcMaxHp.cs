using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcMaxHp : ActorBufPropertiesModifyCombatSingle
{
	private Fix64 _0024YI;

	private Fix64 _0024zI;

	public ActorBufPropertiesModifyCombatBySrcMaxHp(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024YI = new Fix64(m_confInfo.FuncParams.get_Item(0));
		_0024zI = new Fix64(m_confInfo.FuncParams.get_Item(2));
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(1);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombatBySrcMaxHp bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected override Fix64 _0024BMC()
	{
		Fix64 fix = (Fix64)m_srcActorChar._0024UGC() / _0024YI;
		if (fix > _0024zI)
		{
			return _0024zI;
		}
		return fix;
	}
}
