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

	public void ShowProperty(ConfigDataPropertiesInfo _1, int _1, string _1)
	{
		if (_1 != null)
		{
			m_propname.text = ((_1 != null) ? _1 : ConfigDataUtils._0024kGb(_1.NameStrKey));
			m_propvalue.text = "+" + CharacterUtil.GetPropertyValueById(_1.ID, _1);
			m_propvalue.SetActiveSafely(_1: true);
		}
	}
}
