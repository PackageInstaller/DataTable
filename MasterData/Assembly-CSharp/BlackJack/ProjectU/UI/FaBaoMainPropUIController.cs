using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoMainPropUIController : UIControllerBase
{
	private PropertiesId m_propId;

	private Fix64 m_val;

	private int m_faBaoId;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./Name/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ImageIcon/ImageIconFilled", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIconFilled;

	public void ShowProp(int p1, PropertiesId p2, Fix64 p3)
	{
		m_faBaoId = p1;
		m_propId = p2;
		m_val = p3;
		ShowInternal();
	}

	private void ShowInternal()
	{
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)m_propId, (int)(long)m_val);
		m_textNum.text = propertyValueById;
		ConfigDataFaBaoPropertyVal configDataFaBaoPropertyVal = ConfigDataLoader.Instance.GetConfigDataFaBaoPropertyVal(m_faBaoId);
		if (configDataFaBaoPropertyVal != null)
		{
			int num = 1;
			if (m_propId == PropertiesId.PropertiesId_HpMax_F)
			{
				num = configDataFaBaoPropertyVal.HpMaxValue;
			}
			else if (m_propId == PropertiesId.PropertiesId_Attack_F)
			{
				num = configDataFaBaoPropertyVal.AttackValue;
			}
			else if (m_propId == PropertiesId.PropertiesId_Spirit_F)
			{
				num = configDataFaBaoPropertyVal.SpiritValue;
			}
			else if (m_propId == PropertiesId.PropertiesId_PhysicDefend_F)
			{
				num = configDataFaBaoPropertyVal.PhysicDefendValue;
			}
			else if (m_propId == PropertiesId.PropertiesId_MagicDefend_F)
			{
				num = configDataFaBaoPropertyVal.MagicDefendValue;
			}
			float value = (float)m_val / (float)num;
			m_imageIconFilled.fillAmount = Mathf.Clamp(value, 0f, 1f);
		}
		else
		{
			m_imageIconFilled.fillAmount = 1f;
		}
	}
}
