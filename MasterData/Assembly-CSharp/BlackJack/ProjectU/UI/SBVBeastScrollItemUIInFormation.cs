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

	public void RefreshUI(SBSectHuanShouPrefabInstance _1)
	{
		m_huanShouPrefabInstance = _1;
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_huanShouPrefabInstance._0024qme());
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		m_beastImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
		int num = _1._0024rme();
		if (num == 0)
		{
			m_panImage.SetActiveSafely(_1: false);
			return;
		}
		m_panImage.SetActiveSafely(_1: true);
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num);
		m_panImage.sprite = AssetUtility.GetSprite(configDataSBSectHuanShouCrystalPlateInfo.Icon);
	}

	public void SetSelect(bool _1)
	{
		m_mainUIState.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		m_isSelected = _1;
	}
}
