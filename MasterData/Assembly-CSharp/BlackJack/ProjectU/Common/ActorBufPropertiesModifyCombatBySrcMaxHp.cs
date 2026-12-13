using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcMaxHp : ActorBufPropertiesModifyCombatSingle
{
	private Fix64 _0024yI;

	private Fix64 _0024YI;

	public ActorBufPropertiesModifyCombatBySrcMaxHp(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024yI = new Fix64(m_confInfo.FuncParams.get_Item(0));
		_0024YI = new Fix64(m_confInfo.FuncParams.get_Item(2));
	}

	protected override PropertiesId _0024hhC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(1);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024Pdb("ActorBufPropertiesModifyCombatBySrcMaxHp bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected override Fix64 _0024HhC()
	{
		Fix64 fix = (Fix64)m_srcActorChar._0024dBC() / _0024yI;
		if (fix > _0024YI)
		{
			return _0024YI;
		}
		return fix;
	}
}
