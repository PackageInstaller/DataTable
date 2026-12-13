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
			text = ((int)(long)_1._0024Ume()).ToString();
			num = (int)(long)(_1._0024vme() - _1._0024Ume());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)_1._0024Vme()).ToString();
			num = (int)(long)(_1._0024wme() - _1._0024Vme());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)_1._0024Wme()).ToString();
			num = (int)(long)(_1._0024xme() - _1._0024Wme());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)_1._0024Xme()).ToString();
			num = (int)(long)(_1._0024yme() - _1._0024Xme());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)_1._0024Yme()).ToString();
			num = (int)(long)(_1._0024zme() - _1._0024Yme());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)_1._0024Zme() / 10f);
			int num3 = Mathf.RoundToInt((float)(_1._0024aMe() - _1._0024Zme()) / 10f);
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
			text = ((int)(long)_1._0024FMe()).ToString();
			num = (int)(long)(_1._0024gMe() - _1._0024FMe());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)_1._0024GMe()).ToString();
			num = (int)(long)(_1._0024hMe() - _1._0024GMe());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)_1._0024HMe()).ToString();
			num = (int)(long)(_1._0024iMe() - _1._0024HMe());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)_1._0024IMe()).ToString();
			num = (int)(long)(_1._0024jMe() - _1._0024IMe());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)_1._0024JMe()).ToString();
			num = (int)(long)(_1._0024kMe() - _1._0024JMe());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)_1._0024KMe() / 10f);
			int num3 = Mathf.RoundToInt((float)(_1._0024lMe() - _1._0024KMe()) / 10f);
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
