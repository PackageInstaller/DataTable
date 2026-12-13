using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringFavorabilityHeartUI : UIControllerBase
{
	public int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./Root/ProgressImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImage;

	[AutoBind("./Root/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public void RefreshUI(int _1, int _1)
	{
		m_charId = _1;
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024tce();
		if (configDataHotSpringGameInfo == null)
		{
			Debug.LogError("没有找到当前活动对应的游戏配置数据");
			return;
		}
		int maxFeeling = configDataHotSpringGameInfo.MaxFeeling;
		m_numText.text = _1.ToString();
		m_progressImage.fillAmount = 1f * (float)_1 / (float)maxFeeling;
	}
}
