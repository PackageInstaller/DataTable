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

	public void UpdateView(ConfigDataYunShanQuestInfo p1, int p2)
	{
		m_titleText.text = ((p1.DisapperEventList.Count > 1) ? $"{p1.Words}({p2}/{p1.DisapperEventList.Count})" : p1.Words);
		m_typeStateCtrl.SetToUIStateExtra(p1.IsMaster ? "Main" : "Side", p2: false, p3: false);
	}
}
