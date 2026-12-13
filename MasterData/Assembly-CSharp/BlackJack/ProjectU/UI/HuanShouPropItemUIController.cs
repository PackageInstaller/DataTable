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
			text = ((int)(long)m_info._0024Ige()).ToString();
			num = (int)(long)(m_info._0024jge() - m_info._0024Ige());
		}
		else if (m_propId == PropertiesId.PropertiesId_Attack_F)
		{
			text = ((int)(long)m_info._0024Jge()).ToString();
			num = (int)(long)(m_info._0024kge() - m_info._0024Jge());
		}
		else if (m_propId == PropertiesId.PropertiesId_PhysicDefend_F)
		{
			text = ((int)(long)m_info._0024Kge()).ToString();
			num = (int)(long)(m_info._0024lge() - m_info._0024Kge());
		}
		else if (m_propId == PropertiesId.PropertiesId_Spirit_F)
		{
			text = ((int)(long)m_info._0024Lge()).ToString();
			num = (int)(long)(m_info._0024mge() - m_info._0024Lge());
		}
		else if (m_propId == PropertiesId.PropertiesId_MagicDefend_F)
		{
			text = ((int)(long)m_info._0024Mge()).ToString();
			num = (int)(long)(m_info._0024nge() - m_info._0024Mge());
		}
		else if (m_propId == PropertiesId.PropertiesId_CriticalRate_F)
		{
			int num2 = Mathf.RoundToInt((float)m_info._0024Nge() / 10f);
			int num3 = Mathf.RoundToInt((float)(m_info._0024oge() - m_info._0024Nge()) / 10f);
			text = $"{num2}";
			num = num3;
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}
}
