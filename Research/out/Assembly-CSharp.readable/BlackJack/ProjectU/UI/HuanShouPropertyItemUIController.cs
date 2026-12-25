using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouPropertyItemUIController : UIControllerBase
{
	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propNameText;

	[AutoBind("./InfoGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propIcon;

	[AutoBind("./InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propNumText;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addNumStateCtrl;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addNumText;

	public static HuanShouPropertyItemUIController AddComponent(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<HuanShouPropertyItemUIController>(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Refresh(PropertiesId p1, ISBSectHuanShouCrystalInstance p2)
	{
		SetPropName(p1);
		int num = 0;
		int num2 = 0;
		if (p2 != null)
		{
			switch (p1)
			{
			case PropertiesId.PropertiesId_HpMax_F:
				num = (int)(long)p2._0024ANe();
				break;
			case PropertiesId.PropertiesId_Attack_F:
				num = (int)(long)p2._0024bNe();
				break;
			case PropertiesId.PropertiesId_PhysicDefend_F:
				num = (int)(long)p2._0024BNe();
				break;
			case PropertiesId.PropertiesId_Spirit_F:
				num = (int)(long)p2._0024cNe();
				break;
			case PropertiesId.PropertiesId_MagicDefend_F:
				num = (int)(long)p2._0024CNe();
				break;
			case PropertiesId.PropertiesId_CriticalRate_F:
				num = Mathf.RoundToInt((float)p2._0024dNe() / 10f);
				break;
			}
		}
		m_propNumText.text = num.ToString();
		if (num2 > 0)
		{
			m_addNumStateCtrl.SetActiveSafely(p2: true);
			m_addNumText.text = "+" + num2;
		}
		else
		{
			m_addNumStateCtrl.SetActiveSafely(p2: false);
		}
	}

	public void SetPropName(PropertiesId p1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p1);
		if (configDataPropertiesInfo != null)
		{
			m_propNameText.text = configDataPropertiesInfo.Name;
			m_propIcon.SetSpriteSafely(configDataPropertiesInfo.SmallIconImage);
		}
	}
}
