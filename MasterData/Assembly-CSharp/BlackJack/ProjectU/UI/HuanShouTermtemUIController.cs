using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouTermtemUIController : UIControllerBase
{
	private int m_termId;

	private int m_val;

	private SBSectHuanShouCrystalPlanInfo m_planInfo;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public void ShowItem(int p1, int p2, SBSectHuanShouCrystalPlanInfo p3)
	{
		m_termId = p1;
		m_val = p2;
		m_planInfo = p3;
		ShowInternal();
	}

	private void ShowInternal()
	{
		ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(m_termId);
		PropertiesId value = PropertiesId.PropertiesId_Level;
		SelfBuildHelper4HuanShou.s_TermFuncType2Property.TryGetValue(configDataSBSectHuanShouCrystalTermInfo.TermFuncType, out value);
		string text = ConfigDataUtils._0024Shb(configDataSBSectHuanShouCrystalTermInfo.DescForNumStrKey);
		if (configDataSBSectHuanShouCrystalTermInfo.TermGroup == SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Top)
		{
			if (configDataSBSectHuanShouCrystalTermInfo.m_rarity2EffectDict.TryGetValue((SBSectHuanShouCrystalTermRarity)m_val, out var value2))
			{
				text = ConfigDataUtils._0024Shb(value2.DescStrKey);
			}
		}
		else
		{
			string propertyValueById = CharacterUtil.GetPropertyValueById((int)value, m_val);
			text = string.Format(text, propertyValueById);
		}
		m_text.text = text;
	}
}
