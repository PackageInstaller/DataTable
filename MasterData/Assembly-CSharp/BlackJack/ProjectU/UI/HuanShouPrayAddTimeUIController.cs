using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPrayAddTimeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/Detail/TimeLeftText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCountText;

	[AutoBind("./Root/Detail/CenterInfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addCountText;

	[AutoBind("./Root/Detail/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Root/Detail/BuyButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataItemInfo _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityRemainTime), string.Empty);
		stringBuilder.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TimeTip), _1.ToString());
		m_leftCountText.text = stringBuilder.ToString();
		if (_1 != null)
		{
			RepeatedField<int> funParams = _1.FunParams;
			int num = 1;
			if (funParams.Count > 1)
			{
				num = funParams.get_Item(1);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouPrayAddTimeTip), num.ToString());
			m_addCountText.text = stringBuilder2.ToString();
			UIUtility.SetItemIcon(m_itemImage, _1.ID, _1.ItemType);
		}
	}
}
