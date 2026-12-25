using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatConversionBySrcActor : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatConversionBySrcActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GLC(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024mLC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024WlC())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (p1 == _0024bMC())
		{
			p2 = _0024RQ() * (Fix64)_0024sQ() / new Fix64(10000);
			return true;
		}
		p2 = Fix64.Zero;
		return false;
	}

	protected int _0024rQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected Fix64 _0024RQ()
	{
		Fix64 result = Fix64.Zero;
		if (m_srcActorChar == null)
		{
			return result;
		}
		if (_0024rQ() == 1)
		{
			result = m_srcActorChar._0024ogC();
		}
		else if (_0024rQ() == 2)
		{
			result = m_srcActorChar._0024pgC();
		}
		else if (_0024rQ() == 3)
		{
			result = m_srcActorChar._0024LGC(PropertiesId.PropertiesId_Attack_F);
		}
		else if (_0024rQ() == 4)
		{
			result = m_srcActorChar._0024LGC(PropertiesId.PropertiesId_Spirit_F);
		}
		return result;
	}

	protected override PropertiesId _0024bMC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(1);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024WDb("ActorBufPropertiesModifyCombat bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected int _0024sQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
