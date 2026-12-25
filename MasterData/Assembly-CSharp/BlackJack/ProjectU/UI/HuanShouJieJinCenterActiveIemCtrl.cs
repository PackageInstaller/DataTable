using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinCenterActiveIemCtrl : UIControllerBase
{
	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./MaterialChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_materialChangeState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	public void ShowItem(ActiveCondition p1, SBSectHuanShouCrystalPlanInfo p2)
	{
		m_text.text = p1.P2.ToString();
		bool flag = HuanShouUtils.IsActiveCondMatch(p1, p2);
		m_materialChangeState.SetToUIStateExtra(flag ? "Normal" : "Gray", p2: true);
		m_ctrl.SetToUIStateExtra("OneItem", p2: true);
		if (p1.Type == SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_CrystalTypeAmount)
		{
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalInfo().Values.FirstOrDefault((ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo2) => configDataSBSectHuanShouCrystalInfo2.Type == (SBSectHuanShouCrystalType)p1.P1);
			if (configDataSBSectHuanShouCrystalInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSBSectHuanShouCrystalInfo.ID);
				m_icon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
		}
		else if (p1.Type == SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_TotalElementAmount)
		{
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(p1.P1);
			m_icon.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
		}
	}
}
