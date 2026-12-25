using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBVBeastScrollItemUIInFormation : UIControllerBase
{
	public bool m_isSelected;

	public SBSectHuanShouPrefabInstance m_huanShouPrefabInstance;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_beastImage;

	[AutoBind("./SkillItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_panImage;

	public void RefreshUI(SBSectHuanShouPrefabInstance p1)
	{
		m_huanShouPrefabInstance = p1;
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanShouPrefabInstance._0024fNe());
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		m_beastImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		int num = p1._0024gNe();
		if (num == 0)
		{
			m_panImage.SetActiveSafely(p2: false);
			return;
		}
		m_panImage.SetActiveSafely(p2: true);
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num);
		m_panImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
	}

	public void SetSelect(bool p1)
	{
		m_mainUIState.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2: true);
		m_isSelected = p1;
	}
}
