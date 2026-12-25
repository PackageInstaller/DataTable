using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulSuSuccessPropUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Locked/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Locked/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Locked/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public PropertiesId PropId { get; private set; }

	public void ShowProp(PropertiesId p1, bool p2, int p3 = 0)
	{
		PropId = p1;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		UIUtility.SetCharacterPropImg(m_iconImage, p1);
		m_titleText.text = configDataPropertiesInfo.Name;
		m_text.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock), p3);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Locked" : "UnLocked");
	}

	public void ShowUnLockEff()
	{
		m_stateCtrl.SetToUIStateExtra("ShowUnLocked");
	}
}
