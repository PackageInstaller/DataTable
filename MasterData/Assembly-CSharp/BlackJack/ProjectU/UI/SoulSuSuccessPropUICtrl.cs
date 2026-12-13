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

	public void ShowProp(PropertiesId _1, bool _1, int _1 = 0)
	{
		PropId = _1;
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		UIUtility.SetCharacterPropImg(m_iconImage, _1);
		m_titleText.text = configDataPropertiesInfo.Name;
		m_text.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulPropUnLock), _1);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Locked" : "UnLocked");
	}

	public void ShowUnLockEff()
	{
		m_stateCtrl.SetToUIStateExtra("ShowUnLocked");
	}
}
