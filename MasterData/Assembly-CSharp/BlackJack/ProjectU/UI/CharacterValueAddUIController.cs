using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterValueAddUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./TipsGroup/TipsWindow1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipsWindow1;

	[AutoBind("./TipsGroup/TipsWindow1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TipsGroup/TipsWindow1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TipsGroup/TipsWindowNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipsWindowNum;

	[AutoBind("./TipsGroup/TipsWindow1/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	public void ShowInnerPower(ConfigDataCharacterInfo p1, int p2)
	{
		m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_panelState.SetActiveSafely(p2: false);
		});
		m_tipsWindow1.SetToUIStateExtra("Icon");
		string arg = ConfigDataUtils._0024Shb(p1.NameStrKey);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_BuyEnergyTip2);
		m_titleText.text = string.Format(format, arg);
		m_tipsWindowNum.SetActiveSafely(p2: true);
		m_tipsWindowNum.text = p2.ToString() ?? "";
	}

	protected override void OnBindFiledsCompleted()
	{
		m_panelState.SetActiveSafely(p2: false);
	}
}
