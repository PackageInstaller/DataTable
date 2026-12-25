using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StarCrystalBoxItemTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useBtn;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ValueGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bagCountText;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public UIProcess CreateProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateView(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			CommonItemIconUIController commonItemIconUIController = ((m_itemDummy.childCount > 0) ? m_itemDummy.GetChild(0).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(m_itemDummy, p2: true, p3: false));
			if (null != commonItemIconUIController)
			{
				commonItemIconUIController.SetItemInfo(configDataItemInfo);
			}
			int num = projectUPlayerContext.GamePlayer._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID)?.m_count ?? 0;
			m_bagCountText.text = num.ToString();
			m_nameText.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
			m_descText.text = ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey);
		}
	}
}
