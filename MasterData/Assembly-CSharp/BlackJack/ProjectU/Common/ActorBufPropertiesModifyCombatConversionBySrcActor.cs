using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufPropertiesModifyCombatConversionBySrcActor : ActorBufPropertiesModifyCombatSingle
{
	public ActorBufPropertiesModifyCombatConversionBySrcActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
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
			_1 = _0024QQ() * (Fix64)_0024rQ() / new Fix64(10000);
			return true;
		}
		_1 = Fix64.Zero;
		return false;
	}

	protected int _0024qQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected Fix64 _0024QQ()
	{
		Fix64 result = Fix64.Zero;
		if (m_srcActorChar == null)
		{
			return result;
		}
		if (_0024qQ() == 1)
		{
			result = m_srcActorChar._0024SfC();
		}
		else if (_0024qQ() == 2)
		{
			result = m_srcActorChar._0024TfC();
		}
		else if (_0024qQ() == 3)
		{
			result = m_srcActorChar._0024qFC(PropertiesId.PropertiesId_Attack_F);
		}
		else if (_0024qQ() == 4)
		{
			result = m_srcActorChar._0024qFC(PropertiesId.PropertiesId_Spirit_F);
		}
		return result;
	}

	protected override PropertiesId _0024DLC()
	{
		PropertiesId propertiesId = (PropertiesId)m_confInfo.FuncParams.get_Item(1);
		if (PropertiesHelper.Instance.GetPropertiesInfoById(propertiesId).Algorithm != PropertiesALG.PropertiesALG_Add)
		{
			DebugUtility._0024rdb("ActorBufPropertiesModifyCombat bufId:{0} propId {1} is not match PropertiesALG.PropertiesALG_Add", _0024wK(), propertiesId);
		}
		return propertiesId;
	}

	protected int _0024rQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
