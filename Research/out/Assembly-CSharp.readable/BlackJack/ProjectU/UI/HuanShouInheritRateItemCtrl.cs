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

	public void ShowProp(PropertiesId p1, int p2)
	{
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)p1, p2);
		m_numText.text = propertyValueById;
		m_numText1.text = "";
	}

	public void ShowProp(PropertiesId p1, SBSectHuanShouPrefabInstance p2)
	{
		string text = "0";
		int num = 0;
		switch (p1)
		{
		case PropertiesId.PropertiesId_HpBaseMax:
			text = ((int)(long)p2._0024JNe()).ToString();
			num = (int)(long)(p2._0024kNe() - p2._0024JNe());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)p2._0024KNe()).ToString();
			num = (int)(long)(p2._0024lNe() - p2._0024KNe());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)p2._0024LNe()).ToString();
			num = (int)(long)(p2._0024mNe() - p2._0024LNe());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)p2._0024MNe()).ToString();
			num = (int)(long)(p2._0024nNe() - p2._0024MNe());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)p2._0024NNe()).ToString();
			num = (int)(long)(p2._0024oNe() - p2._0024NNe());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)p2._0024ONe() / 10f);
			int num3 = Mathf.RoundToInt((float)(p2._0024pNe() - p2._0024ONe()) / 10f);
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}

	public void ShowProp(PropertiesId p1, SBSectHuanShouSnapshotInstanceInfo p2)
	{
		string text = "0";
		int num = 0;
		switch (p1)
		{
		case PropertiesId.PropertiesId_HpBaseMax:
			text = ((int)(long)p2._0024UNe()).ToString();
			num = (int)(long)(p2._0024vNe() - p2._0024UNe());
			break;
		case PropertiesId.PropertiesId_AttackBase:
			text = ((int)(long)p2._0024VNe()).ToString();
			num = (int)(long)(p2._0024wNe() - p2._0024VNe());
			break;
		case PropertiesId.PropertiesId_PhysicDefendBase:
			text = ((int)(long)p2._0024WNe()).ToString();
			num = (int)(long)(p2._0024xNe() - p2._0024WNe());
			break;
		case PropertiesId.PropertiesId_SpiritBase:
			text = ((int)(long)p2._0024XNe()).ToString();
			num = (int)(long)(p2._0024yNe() - p2._0024XNe());
			break;
		case PropertiesId.PropertiesId_MagicDefendBase:
			text = ((int)(long)p2._0024YNe()).ToString();
			num = (int)(long)(p2._0024zNe() - p2._0024YNe());
			break;
		case PropertiesId.PropertiesId_CriticalRateBase_S:
		{
			int num2 = Mathf.RoundToInt((float)p2._0024ZNe() / 10f);
			int num3 = Mathf.RoundToInt((float)(p2._0024aoe() - p2._0024ZNe()) / 10f);
			text = $"{num2}";
			num = num3;
			break;
		}
		}
		m_numText.text = text;
		m_numText1.text = "+" + num;
	}

	public void ShowRate(int p1)
	{
		gameObject.SetActiveSafely(p2: true);
		m_numText.text = p1 + "%";
		m_numText1.text = "";
	}
}
