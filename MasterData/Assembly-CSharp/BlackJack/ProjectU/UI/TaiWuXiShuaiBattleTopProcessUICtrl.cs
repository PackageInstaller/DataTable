using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiBattleTopProcessUICtrl : UIControllerBase
{
	[AutoBind("./ProgressBar1", AutoBindAttribute.InitState.NotInit, false)]
	private Slider m_hpSlider;

	[AutoBind("./ProgressBar1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpText;

	[AutoBind("./ProgressBar2", AutoBindAttribute.InitState.NotInit, false)]
	private Slider m_spSlider;

	[AutoBind("./ProgressBar2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_spText;

	[AutoBind("./Property1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_vigorText;

	[AutoBind("./Property2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_strengthText;

	[AutoBind("./Property3/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_biteText;

	public void Reset()
	{
		Refresh(0, 0, 0, 0, 0, 0, 0);
	}

	public void Refresh(int p1, int p2, int p3, int p4, int p5, int p6, int p7)
	{
		m_hpSlider.value = ((p2 <= 0) ? 0f : ((float)p1 / (float)p2));
		m_spSlider.value = ((p4 <= 0) ? 0f : ((float)p3 / (float)p4));
		m_hpText.SetTextSafely(p1);
		m_spText.SetTextSafely(p3);
		m_vigorText.text = p5.ToString();
		m_strengthText.text = p6.ToString();
		m_biteText.text = p7.ToString();
	}
}
