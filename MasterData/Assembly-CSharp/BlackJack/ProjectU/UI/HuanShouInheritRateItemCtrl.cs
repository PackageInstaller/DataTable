using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouInheritRateItemCtrl : UIControllerBase
{
	[AutoBind("./TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup;

	[AutoBind("./InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_infoGroup;

	[AutoBind("./InfoGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText1;

	public void ShowProp(PropertiesId _1, int _1)
	{
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)_1, _1);
		m_numText.text = propertyValueById;
		m_numText1.text = "";
	}

	public void ShowProp(PropertiesId _1, SBSectHuanShouPrefabInstance _1)
	{
		string text = "0";
		int num = 0;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpBaseMax:
			text = ((int)(long)_1._0024Ige()).ToString();
			num = (int)(long)(_1._0024jge() - _1._0024Ige());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)_1._0024Jge()).ToString();
			num = (int)(long)(_1._0024kge() - _1._0024Jge());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)_1._0024Kge()).ToString();
			num = (int)(long)(_1._0024lge() - _1._0024Kge());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)_1._0024Lge()).ToString();
			num = (int)(long)(_1._0024mge() - _1._0024Lge());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)_1._0024Mge()).ToString();
			num = (int)(long)(_1._0024nge() - _1._0024Mge());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)_1._0024Nge() / 10f);
			int num3 = Mathf.RoundToInt((float)(_1._0024oge() - _1._0024Nge()) / 10f);
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}

	public void ShowProp(PropertiesId _1, SBSectHuanShouSnapshotInstanceInfo _1)
	{
		string text = "0";
		int num = 0;
		switch (_1)
		{
		case PropertiesId.PropertiesId_HpBaseMax:
			text = ((int)(long)_1._0024Tge()).ToString();
			num = (int)(long)(_1._0024uge() - _1._0024Tge());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)_1._0024Uge()).ToString();
			num = (int)(long)(_1._0024vge() - _1._0024Uge());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)_1._0024Vge()).ToString();
			num = (int)(long)(_1._0024wge() - _1._0024Vge());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)_1._0024Wge()).ToString();
			num = (int)(long)(_1._0024xge() - _1._0024Wge());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)_1._0024Xge()).ToString();
			num = (int)(long)(_1._0024yge() - _1._0024Xge());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)_1._0024Yge() / 10f);
			int num3 = Mathf.RoundToInt((float)(_1._0024zge() - _1._0024Yge()) / 10f);
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}

	public void ShowRate(int _1)
	{
		gameObject.SetActiveSafely(_1: true);
		m_numText.text = _1 + "%";
		m_numText1.text = "";
	}
}
