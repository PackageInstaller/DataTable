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

	public void UpdateInfo(int p1, int p2, int p3, int p4)
	{
		int num = p1 + p2 + p3;
		if (p4 == 0)
		{
			p4 = ((num == 0) ? 1 : num);
		}
		m_val1 = p1;
		m_val2 = p2;
		m_val3 = p3;
		m_numText.text = num.ToString();
		m_firstProgressBar.fillAmount = (float)p1 * 1f / (float)p4;
		m_secondProgressBar.fillAmount = (float)(p1 + p2) * 1f / (float)p4;
		m_thirdProgressBar.fillAmount = (float)num * 1f / (float)p4;
		Debug.LogWarning(" vale1 is " + p1 + "  vale2 is " + p2 + " valeus3 is " + p3 + " currentValue is" + num + "  maxValue is" + p4);
		m_highLightProgessBar1.SetActiveSafely(p2: false);
		m_highLightProgessBar2.SetActiveSafely(p2: false);
		m_highLightProgessBar3.SetActiveSafely(p2: false);
		m_upIcon.SetActiveSafely(p2: false);
	}

	public void UpdateExtra(int p1, int p2, int p3, int p4, bool p5)
	{
		int num = p1 + p2 + p3;
		if (p4 == 0)
		{
			p4 = ((num == 0) ? 1 : num);
		}
		m_numText.text = num.ToString();
		m_highLightProgessBar1.fillAmount = (float)p1 * 1f / (float)p4;
		m_highLightProgessBar2.fillAmount = (float)(p1 + p2) * 1f / (float)p4;
		m_highLightProgessBar3.fillAmount = (float)num * 1f / (float)p4;
		m_secondProgressBar.fillAmount = (float)(p1 + m_val2) * 1f / (float)p4;
		m_thirdProgressBar.fillAmount = (float)(p1 + p2 + m_val3) * 1f / (float)p4;
		Debug.LogWarning("new   vale1 is " + p1 + "  vale2 is " + p2 + " valeus3 is " + p3 + " currentValue is" + num + "  maxValue val" + p4);
		m_highLightProgessBar1.SetActiveSafely(p1 > m_val1);
		m_highLightProgessBar2.SetActiveSafely(p2 > m_val2);
		m_highLightProgessBar3.SetActiveSafely(p3 > m_val3);
		m_upIcon.SetActiveSafely(p5);
		m_numText.text = num.ToString();
	}
}
