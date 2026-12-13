using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulPropItemRes : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgProp;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucValuePre;

	[AutoBind("./AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucValueNext;

	public void ShowProp(PropertiesId _1, int _1, int _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_title.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, _1);
		m_sucValuePre.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		m_sucValueNext.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
		if (_1 == _1)
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Add");
		}
	}

	public void ShowRandomProp(PropertiesId _1, int _1, int _1, bool _1, int _1 = -1, int _1 = -1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		m_title.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, _1);
		if (_1)
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock);
			m_sucValuePre.text = string.Format(format, _1);
			string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnLock);
			if (_1 > 0)
			{
				m_sucValueNext.text = $"[{_1 / 100}-{_1 / 100}]%";
			}
			else
			{
				m_sucValueNext.text = text;
			}
			m_uiState.SetToUIStateExtra("LockAdd");
		}
		else if (_1 >= 0)
		{
			string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulPropUnLock);
			m_sucValuePre.text = string.Format(format2, _1);
			m_uiState.SetToUIStateExtra("Lock");
		}
		else
		{
			m_sucValuePre.text = "+" + CharacterUtil.GetPropertyValueById((int)_1, _1);
			m_uiState.SetToUIStateExtra("Normal");
		}
	}
}
