using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatBySrcHpLoss : ActorBufPropertiesModifyCombatSingle
{
	private int _0024vI;

	private int _0024VI;

	private Fix64 _0024wI;

	public ActorBufPropertiesModifyCombatBySrcHpLoss(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024vI = m_confInfo.FuncParams.get_Item(0);
		_0024VI = m_confInfo.FuncParams.get_Item(1);
		_0024wI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024hhC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024Pdb("ActorBufPropertiesModifyCombatBySrcHpLoss bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024HhC()
	{
		if (m_srcActorChar.GetHpPercent() >= _0024vI)
		{
			return Fix64.Zero;
		}
		if (m_srcActorChar.GetHpPercent() <= _0024VI)
		{
			return _0024wI;
		}
		return _0024wI * (new Fix64(_0024vI - m_srcActorChar.GetHpPercent()) / new Fix64(_0024vI - _0024VI));
	}
}
