using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoPropertyUIController : UIControllerBase
{
	private int m_val1;

	private int m_val2;

	private int m_val3;

	[AutoBind("./NumGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_numText;

	[AutoBind("./ProgressGroup/ProgessBar3", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_firstProgressBar;

	[AutoBind("./ProgressGroup/ProgessBar2", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_secondProgressBar;

	[AutoBind("./ProgressGroup/ProgessBar1", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_thirdProgressBar;

	[AutoBind("./ProgressGroup/HighLightProgessBar3", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_highLightProgessBar1;

	[AutoBind("./ProgressGroup/HighLightProgessBar2", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_highLightProgessBar2;

	[AutoBind("./ProgressGroup/HighLightProgessBar1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_highLightProgessBar3;

	[AutoBind("./NumGroup/UpIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_upIcon;

	public void UpdateInfo(int _1, int _1, int _1, int _1)
	{
		int num = _1 + _1 + _1;
		if (_1 == 0)
		{
			_1 = ((num == 0) ? 1 : num);
		}
		m_val1 = _1;
		m_val2 = _1;
		m_val3 = _1;
		m_numText.text = num.ToString();
		m_firstProgressBar.fillAmount = (float)_1 * 1f / (float)_1;
		m_secondProgressBar.fillAmount = (float)(_1 + _1) * 1f / (float)_1;
		m_thirdProgressBar.fillAmount = (float)num * 1f / (float)_1;
		Debug.LogWarning(" vale1 is " + _1 + "  vale2 is " + _1 + " valeus3 is " + _1 + " currentValue is" + num + "  maxValue is" + _1);
		m_highLightProgessBar1.SetActiveSafely(_1: false);
		m_highLightProgessBar2.SetActiveSafely(_1: false);
		m_highLightProgessBar3.SetActiveSafely(_1: false);
		m_upIcon.SetActiveSafely(_1: false);
	}

	public void UpdateExtra(int _1, int _1, int _1, int _1, bool _1)
	{
		int num = _1 + _1 + _1;
		if (_1 == 0)
		{
			_1 = ((num == 0) ? 1 : num);
		}
		m_numText.text = num.ToString();
		m_highLightProgessBar1.fillAmount = (float)_1 * 1f / (float)_1;
		m_highLightProgessBar2.fillAmount = (float)(_1 + _1) * 1f / (float)_1;
		m_highLightProgessBar3.fillAmount = (float)num * 1f / (float)_1;
		m_secondProgressBar.fillAmount = (float)(_1 + m_val2) * 1f / (float)_1;
		m_thirdProgressBar.fillAmount = (float)(_1 + _1 + m_val3) * 1f / (float)_1;
		Debug.LogWarning("new   vale1 is " + _1 + "  vale2 is " + _1 + " valeus3 is " + _1 + " currentValue is" + num + "  maxValue val" + _1);
		m_highLightProgessBar1.SetActiveSafely(_1 > m_val1);
		m_highLightProgessBar2.SetActiveSafely(_1 > m_val2);
		m_highLightProgessBar3.SetActiveSafely(_1 > m_val3);
		m_upIcon.SetActiveSafely(_1);
		m_numText.text = num.ToString();
	}
}
