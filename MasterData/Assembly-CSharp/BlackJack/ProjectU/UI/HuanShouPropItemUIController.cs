using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPropItemUIController : UIControllerBase
{
	private PropertiesId m_propId;

	private SBSectHuanShouPrefabInstance m_info;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./InfoGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText1;

	public void ShowProp(PropertiesId _1, SBSectHuanShouPrefabInstance _1)
	{
		m_propId = _1;
		m_info = _1;
		ShowInternal();
	}

	private void ShowInternal()
	{
		if (ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)m_propId) == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		string text = "0";
		int num = 0;
		if (m_propId == PropertiesId.PropertiesId_HpMax_F)
		{
			text = ((int)(long)m_info._0024Ume()).ToString();
			num = (int)(long)(m_info._0024vme() - m_info._0024Ume());
		}
		else if (m_propId == PropertiesId.PropertiesId_Attack_F)
		{
			text = ((int)(long)m_info._0024Vme()).ToString();
			num = (int)(long)(m_info._0024wme() - m_info._0024Vme());
		}
		else if (m_propId == PropertiesId.PropertiesId_PhysicDefend_F)
		{
			text = ((int)(long)m_info._0024Wme()).ToString();
			num = (int)(long)(m_info._0024xme() - m_info._0024Wme());
		}
		else if (m_propId == PropertiesId.PropertiesId_Spirit_F)
		{
			text = ((int)(long)m_info._0024Xme()).ToString();
			num = (int)(long)(m_info._0024yme() - m_info._0024Xme());
		}
		else if (m_propId == PropertiesId.PropertiesId_MagicDefend_F)
		{
			text = ((int)(long)m_info._0024Yme()).ToString();
			num = (int)(long)(m_info._0024zme() - m_info._0024Yme());
		}
		else if (m_propId == PropertiesId.PropertiesId_CriticalRate_F)
		{
			int num2 = Mathf.RoundToInt((float)m_info._0024Zme() / 10f);
			int num3 = Mathf.RoundToInt((float)(m_info._0024aMe() - m_info._0024Zme()) / 10f);
			text = $"{num2}";
			num = num3;
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}
}
