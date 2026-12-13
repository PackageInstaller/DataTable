using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinPanUnlockCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/ConditionLayout/Condition1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void UpdateInfo(ConfigDataSBSectHuanShouCrystalPlateInfo _1)
	{
		string seasonLvName = HuanShouUtils.GetSeasonLvName(_1.UnlockSectLevel);
		m_unlockText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectMsg9), seasonLvName);
	}
}
