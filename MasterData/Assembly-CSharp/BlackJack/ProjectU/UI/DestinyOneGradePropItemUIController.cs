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

	public void ShowProperty(ConfigDataPropertiesInfo p1, int p2, int p3, string p4, string p5)
	{
		gameObject.SetActiveSafely(p2: true);
		string text = ((p5 != null) ? p5 : ConfigDataUtils._0024Shb(p1.NameStrKey));
		string text2;
		if (p4 != null)
		{
			text2 = p4;
		}
		else
		{
			text2 = ((p2 > 0) ? ConfigDataUtils._0024Shb(p1.NameStrKey) : ConfigDataUtils._0024thb(StringTableId.StringTableId_NotUnlocked));
		}
		m_curItemText.text = text2;
		m_nextItemText.text = text;
		m_curItemTextNum.SetActiveSafely(p2: false);
		m_nextItemTextNum.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			m_curItemTextNum.text = "+" + CharacterUtil.GetPropertyValueById(p1.ID, p2);
			m_nextItemTextNum.text = "+" + CharacterUtil.GetPropertyValueById(p1.ID, p3);
			if (p2 > 0)
			{
				m_curItemTextNum.SetActiveSafely(p2: true);
			}
			m_nextItemTextNum.SetActiveSafely(p2: true);
		}
	}
}
