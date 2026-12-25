using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrystalPropertyItemCtrl : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public void ShowProp(CommonPropertyInfo p1)
	{
		PropertiesId id = p1.Id;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)id);
		m_txtTitle.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		m_txtValue.text = "+" + CharacterUtil.GetPropertyValueById((int)id, p1.Value);
		UIUtility.SetCharacterPropImg(m_imgIcon, id);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
