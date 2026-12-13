using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatByHpLoss : ActorBufPropertiesModifyCombatSingle
{
	private int _0024TI;

	private int _0024uI;

	private Fix64 _0024UI;

	public ActorBufPropertiesModifyCombatByHpLoss(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024TI = m_confInfo.FuncParams.get_Item(0);
		_0024uI = m_confInfo.FuncParams.get_Item(1);
		_0024UI = new Fix64(m_confInfo.FuncParams.get_Item(3));
	}

	protected override PropertiesId _0024hhC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(2);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024Pdb("ActorBufPropertiesModifyCombatByHpLoss bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return (PropertiesId)m_confInfo.FuncParams.get_Item(2);
	}

	protected override Fix64 _0024HhC()
	{
		if (m_owner.GetHpPercent() >= _0024TI)
		{
			return Fix64.Zero;
		}
		if (m_owner.GetHpPercent() <= _0024uI)
		{
			return _0024UI;
		}
		return _0024UI * (new Fix64(_0024TI - m_owner.GetHpPercent()) / new Fix64(_0024TI - _0024uI));
	}
}
