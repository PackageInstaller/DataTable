using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinYouLiOutputItemController : UIControllerBase
{
	public struct OutputInfo
	{
		public string m_cityName;

		public string m_cityLevelStr;

		public int m_outputEfficiency;

		public Sprite m_cityIcon;

		public Sprite m_productIcon;
	}

	[Header("城市名称")]
	[AutoBind("./CityGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cityNameText;

	[Header("城市图片")]
	[AutoBind("./CityGroup/BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cityImage;

	[Header("城市等级")]
	[AutoBind("./CityGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cityLevelText;

	[Header("箭头UI状态控制器")]
	[AutoBind("./ArrowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_arrowUIStateCtrl;

	[Header("城市产物Icon")]
	[AutoBind("./OutPutSpeed/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_productIcon;

	[Header("产出效率")]
	[AutoBind("./OutPutSpeed/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_outputText;

	public void UpdateInfo(OutputInfo p1)
	{
		m_cityNameText.text = p1.m_cityName;
		m_cityImage.sprite = p1.m_cityIcon;
		m_cityLevelText.text = p1.m_cityLevelStr;
		m_productIcon.sprite = p1.m_productIcon;
		m_outputText.text = "+" + p1.m_outputEfficiency + "/" + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
	}

	public void SetUIState(string p1)
	{
		m_arrowUIStateCtrl.SetToUIStateExtra(p1, p2: true);
	}
}
