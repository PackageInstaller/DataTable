using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionStyleBufBagPropItemUIController : UIControllerBase
{
	[AutoBind("./Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propValue;

	public void UpdateItem(PropertiesId p1, int p2)
	{
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)p1, p2);
		m_propValue.text = ((p2 >= 0) ? ("+ " + propertyValueById) : propertyValueById);
	}
}
