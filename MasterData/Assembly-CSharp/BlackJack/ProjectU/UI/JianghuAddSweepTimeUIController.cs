using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuAddSweepTimeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/TextGroup/LimitGroup/TextNum02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCountText;

	[AutoBind("./Detail/TextGroup/LimitGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addCountText;

	[AutoBind("./Detail/ButtonGroup/TimesButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Detail/ButtonGroup/TimesButton/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameStateCtrl;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataItemInfo _1, int _1)
	{
		m_leftCountText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TimeTip), _1.ToString());
		if (_1 != null)
		{
			RepeatedField<int> funParams = _1.FunParams;
			int num = 1;
			if (funParams.Count > 1)
			{
				num = funParams.get_Item(1);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<size=40>+</size>");
			stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TimeTip), num.ToString());
			m_addCountText.text = stringBuilder.ToString();
			UIUtility.SetItemIcon(m_itemImage, _1.ID, _1.ItemType);
		}
	}
}
