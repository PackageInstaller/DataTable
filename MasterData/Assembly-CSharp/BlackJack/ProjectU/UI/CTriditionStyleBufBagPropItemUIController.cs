using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionStyleBufBagPropItemUIController : UIControllerBase
{
	[AutoBind("./Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propValue;

	public void UpdateItem(PropertiesId _1, int _1)
	{
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)_1, _1);
		m_propValue.text = ((_1 >= 0) ? ("+ " + propertyValueById) : propertyValueById);
	}
}
