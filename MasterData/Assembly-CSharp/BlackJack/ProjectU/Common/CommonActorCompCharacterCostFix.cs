using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompCharacterCostFix : ActorCompPropertiesProvider
{
	private ICommonActorCompExtraProperties _0024jJ;

	public CommonActorCompCharacterCostFix(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024jJ = m_owner._0024PfC();
		return true;
	}

	public void _0024ov(int _1)
	{
		if (_1 == ConfigDataSouShenConstInfo.ConstValue.CostFixNum)
		{
			return;
		}
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(m_owner._0024SGd()._0024MIC());
		if (characterCardByCharId == null || characterCardByCharId.CostPropteriesFix == 0)
		{
			return;
		}
		ConfigDataSouShenCharCardPropertiesTemplate configDataSouShenCharCardPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataSouShenCharCardPropertiesTemplate(characterCardByCharId.CostPropteriesFix);
		if (configDataSouShenCharCardPropertiesTemplate == null)
		{
			return;
		}
		int num = (_1 - ConfigDataSouShenConstInfo.ConstValue.CostFixNum) * ConfigDataSouShenConstInfo.ConstValue.OneCostFixValue;
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (CommonPropertyInfo properties in configDataSouShenCharCardPropertiesTemplate.PropertiesList)
		{
			list.Add(new CommonPropertyInfo(properties.Id, properties.Value * num));
		}
		_0024jJ._0024foC(list);
	}
}
