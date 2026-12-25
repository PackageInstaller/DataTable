using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBBeasPlateSlotUI : UIControllerBase
{
	public SBSectHuanShouCrystalInstance m_crystalInstance;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./NumGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public void RefreshUI(SBSectHuanShouCrystalInstance p1)
	{
		m_crystalInstance = p1;
		if (m_crystalInstance == null)
		{
			m_mainUIState.SetToUIStateExtra("None", p2: true);
			m_iconImage.SetActiveSafely(p2: false);
			return;
		}
		m_mainUIState.SetToUIStateExtra("Show", p2: true);
		m_iconImage.SetActiveSafely(p2: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_crystalInstance._0024Une().ID);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_levelText.text = p1._0024Vne().ToString();
	}
}
