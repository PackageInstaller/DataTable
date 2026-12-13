using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyOneGradePropItemUIController : UIControllerBase
{
	[AutoBind("./Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curItem;

	[AutoBind("./Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curItemText;

	[AutoBind("./Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curItemTextNum;

	[AutoBind("./Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nextItem;

	[AutoBind("./Item2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextItemText;

	[AutoBind("./Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextItemTextNum;

	public void ShowProperty(ConfigDataPropertiesInfo _1, int _1, int _1, string _1, string _1)
	{
		gameObject.SetActiveSafely(_1: true);
		string text = ((_1 != null) ? _1 : ConfigDataUtils._0024kGb(_1.NameStrKey));
		string text2;
		if (_1 != null)
		{
			text2 = _1;
		}
		else
		{
			text2 = ((_1 > 0) ? ConfigDataUtils._0024kGb(_1.NameStrKey) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotUnlocked));
		}
		m_curItemText.text = text2;
		m_nextItemText.text = text;
		m_curItemTextNum.SetActiveSafely(_1: false);
		m_nextItemTextNum.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			m_curItemTextNum.text = "+" + CharacterUtil.GetPropertyValueById(_1.ID, _1);
			m_nextItemTextNum.text = "+" + CharacterUtil.GetPropertyValueById(_1.ID, _1);
			if (_1 > 0)
			{
				m_curItemTextNum.SetActiveSafely(_1: true);
			}
			m_nextItemTextNum.SetActiveSafely(_1: true);
		}
	}
}
