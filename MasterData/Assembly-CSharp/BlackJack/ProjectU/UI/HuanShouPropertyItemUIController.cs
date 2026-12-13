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

	public static HuanShouPropertyItemUIController AddComponent(GameObject _1)
	{
		return GameObjectUtility.AddControllerToGameObject<HuanShouPropertyItemUIController>(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Refresh(PropertiesId _1, ISBSectHuanShouCrystalInstance _1)
	{
		SetPropName(_1);
		int num = 0;
		int num2 = 0;
		if (_1 != null)
		{
			switch (_1)
			{
			case PropertiesId.PropertiesId_HpMax_F:
				num = (int)(long)_1._0024ZFe();
				break;
			case PropertiesId.PropertiesId_Attack_F:
				num = (int)(long)_1._0024age();
				break;
			case PropertiesId.PropertiesId_PhysicDefend_F:
				num = (int)(long)_1._0024Age();
				break;
			case PropertiesId.PropertiesId_Spirit_F:
				num = (int)(long)_1._0024bge();
				break;
			case PropertiesId.PropertiesId_MagicDefend_F:
				num = (int)(long)_1._0024Bge();
				break;
			case PropertiesId.PropertiesId_CriticalRate_F:
				num = Mathf.RoundToInt((float)_1._0024cge() / 10f);
				break;
			}
		}
		m_propNumText.text = num.ToString();
		if (num2 > 0)
		{
			m_addNumStateCtrl.SetActiveSafely(_1: true);
			m_addNumText.text = "+" + num2;
		}
		else
		{
			m_addNumStateCtrl.SetActiveSafely(_1: false);
		}
	}

	public void SetPropName(PropertiesId _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo != null)
		{
			m_propNameText.text = configDataPropertiesInfo.Name;
			m_propIcon.SetSpriteSafely(configDataPropertiesInfo.SmallIconImage);
		}
	}
}
