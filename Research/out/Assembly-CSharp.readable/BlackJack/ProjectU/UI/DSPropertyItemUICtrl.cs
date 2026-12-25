using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DSPropertyItemUICtrl : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propname;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propvalue;

	public void ShowProperty(ConfigDataPropertiesInfo p1, int p2, string p3)
	{
		if (p1 != null)
		{
			m_propname.text = ((p3 != null) ? p3 : ConfigDataUtils._0024Shb(p1.NameStrKey));
			m_propvalue.text = "+" + CharacterUtil.GetPropertyValueById(p1.ID, p2);
			m_propvalue.SetActiveSafely(p2: true);
		}
	}
}
