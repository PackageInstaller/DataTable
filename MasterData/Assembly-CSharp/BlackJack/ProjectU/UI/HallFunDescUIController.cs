using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallFunDescUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qipao;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part2/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText1;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part3/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText2;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part4/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText3;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part5/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText4;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Part6/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText5;

	public void Show()
	{
		m_qipao.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
		{
		});
		ConfigDataSouShenConstInfo constConf = HallUtils.GetConstConf();
		m_descText1.text = constConf.TimeDesc;
		m_descText2.text = constConf.RefreshDesc;
		m_descText3.text = constConf.FuZhuanDesc;
		m_descText4.text = constConf.BossDesc;
		m_descText5.text = constConf.AchDesc;
	}

	public void Hide()
	{
		m_qipao.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(OnClose);
	}

	protected void OnClose()
	{
		Hide();
	}
}
