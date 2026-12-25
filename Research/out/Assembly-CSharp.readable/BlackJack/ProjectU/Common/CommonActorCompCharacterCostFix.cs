using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompCharacterCostFix : ActorCompPropertiesProvider
{
	private ICommonActorCompExtraProperties _0024JJ;

	public CommonActorCompCharacterCostFix(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024JJ = m_owner._0024lgC();
		return true;
	}

	public void _0024Pv(int p1)
	{
		if (p1 == ConfigDataSouShenConstInfo.ConstValue.CostFixNum)
		{
			return;
		}
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(m_owner._0024UHd()._0024IJC());
		if (characterCardByCharId == null || characterCardByCharId.CostPropteriesFix == 0)
		{
			return;
		}
		ConfigDataSouShenCharCardPropertiesTemplate configDataSouShenCharCardPropertiesTemplate = ConfigDataLoader.Instance.GetConfigDataSouShenCharCardPropertiesTemplate(characterCardByCharId.CostPropteriesFix);
		if (configDataSouShenCharCardPropertiesTemplate == null)
		{
			return;
		}
		int num = (p1 - ConfigDataSouShenConstInfo.ConstValue.CostFixNum) * ConfigDataSouShenConstInfo.ConstValue.OneCostFixValue;
		List<CommonPropertyInfo> list = new List<CommonPropertyInfo>();
		foreach (CommonPropertyInfo properties in configDataSouShenCharCardPropertiesTemplate.PropertiesList)
		{
			list.Add(new CommonPropertyInfo(properties.Id, properties.Value * num));
		}
		_0024JJ._0024DpC(list);
	}
}
