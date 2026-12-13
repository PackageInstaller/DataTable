using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapQuestItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public void UpdateView(ConfigDataYunShanQuestInfo _1, int _1)
	{
		m_titleText.text = ((_1.DisapperEventList.Count > 1) ? $"{_1.Words}({_1}/{_1.DisapperEventList.Count})" : _1.Words);
		m_typeStateCtrl.SetToUIStateExtra(_1.IsMaster ? "Main" : "Side", false, false);
	}
}
