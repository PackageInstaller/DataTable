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

	public void Show(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void UpdateInfo(ConfigDataSBSectHuanShouCrystalPlateInfo p1)
	{
		string seasonLvName = HuanShouUtils.GetSeasonLvName(p1.UnlockSectLevel);
		m_unlockText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg9), seasonLvName);
	}
}
