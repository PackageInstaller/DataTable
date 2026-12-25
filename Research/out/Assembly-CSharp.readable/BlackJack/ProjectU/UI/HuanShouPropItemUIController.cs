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

	public void ShowProp(PropertiesId p1, SBSectHuanShouPrefabInstance p2)
	{
		m_propId = p1;
		m_info = p2;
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
			text = ((int)(long)m_info._0024JNe()).ToString();
			num = (int)(long)(m_info._0024kNe() - m_info._0024JNe());
		}
		else if (m_propId == PropertiesId.PropertiesId_Attack_F)
		{
			text = ((int)(long)m_info._0024KNe()).ToString();
			num = (int)(long)(m_info._0024lNe() - m_info._0024KNe());
		}
		else if (m_propId == PropertiesId.PropertiesId_PhysicDefend_F)
		{
			text = ((int)(long)m_info._0024LNe()).ToString();
			num = (int)(long)(m_info._0024mNe() - m_info._0024LNe());
		}
		else if (m_propId == PropertiesId.PropertiesId_Spirit_F)
		{
			text = ((int)(long)m_info._0024MNe()).ToString();
			num = (int)(long)(m_info._0024nNe() - m_info._0024MNe());
		}
		else if (m_propId == PropertiesId.PropertiesId_MagicDefend_F)
		{
			text = ((int)(long)m_info._0024NNe()).ToString();
			num = (int)(long)(m_info._0024oNe() - m_info._0024NNe());
		}
		else if (m_propId == PropertiesId.PropertiesId_CriticalRate_F)
		{
			int num2 = Mathf.RoundToInt((float)m_info._0024ONe() / 10f);
			int num3 = Mathf.RoundToInt((float)(m_info._0024pNe() - m_info._0024ONe()) / 10f);
			text = $"{num2}";
			num = num3;
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}
}
