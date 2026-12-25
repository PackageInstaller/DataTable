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

	public void ShowProp(PropertiesId p1, int p2, int p3)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_title.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, p1);
		m_sucValuePre.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
		m_sucValueNext.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p3);
		if (p3 == p2)
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Add");
		}
	}

	public void ShowRandomProp(PropertiesId p1, int p2, int p3, bool p4, int p5 = -1, int p6 = -1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		m_title.text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		UIUtility.SetCharacterPropImg(m_imgProp, p1);
		if (p4)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock);
			m_sucValuePre.text = string.Format(format, p3);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnLock);
			if (p5 > 0)
			{
				m_sucValueNext.text = $"[{p5 / 100}-{p6 / 100}]%";
			}
			else
			{
				m_sucValueNext.text = text;
			}
			m_uiState.SetToUIStateExtra("LockAdd");
		}
		else if (p3 >= 0)
		{
			string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPropUnLock);
			m_sucValuePre.text = string.Format(format2, p3);
			m_uiState.SetToUIStateExtra("Lock");
		}
		else
		{
			m_sucValuePre.text = "+" + CharacterUtil.GetPropertyValueById((int)p1, p2);
			m_uiState.SetToUIStateExtra("Normal");
		}
	}
}
