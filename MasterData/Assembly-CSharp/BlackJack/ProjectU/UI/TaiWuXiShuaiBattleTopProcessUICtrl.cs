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

	public void Refresh(int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		m_hpSlider.value = ((_1 <= 0) ? 0f : ((float)_1 / (float)_1));
		m_spSlider.value = ((_1 <= 0) ? 0f : ((float)_1 / (float)_1));
		m_hpText.SetTextSafely(_1);
		m_spText.SetTextSafely(_1);
		m_vigorText.text = _1.ToString();
		m_strengthText.text = _1.ToString();
		m_biteText.text = _1.ToString();
	}
}
