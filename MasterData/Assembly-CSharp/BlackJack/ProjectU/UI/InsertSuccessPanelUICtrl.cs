using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InsertSuccessPanelUICtrl : UIControllerBase
{
	private List<Turple<PropertiesId, int, int>> m_propList = new List<Turple<PropertiesId, int, int>>();

	private UIItemList<SoulPropItemMod> m_resultItem = new UIItemList<SoulPropItemMod>();

	[AutoBind("./DescGroup/PropretyGroup/Group/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_modPropItemProType;

	[AutoBind("./DescGroup/PropretyGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propRoot;

	[AutoBind("./DescGroup/DescGroup/Group/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem1;

	[AutoBind("./DescGroup/DescGroup/Group/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit1Txt;

	[AutoBind("./DescGroup/DescGroup/Group/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem2;

	[AutoBind("./DescGroup/DescGroup/Group/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suit2Txt;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./DescGroup/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitState;

	[AutoBind("./DescGroup/PropretyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_resultItem.Create(m_propRoot.gameObject, m_propRoot, m_modPropItemProType, 8);
		m_btnClose.onClick.AddListener(OnClose);
	}

	private void OnClose()
	{
		m_panelState.SetToUIStateExtra("Close");
		m_btnClose.SetActiveSafely(_1: false);
	}

	public void ShowPropMod(Dictionary<PropertiesId, Fix64> _1, Dictionary<PropertiesId, Fix64> _1, int _1, string _1, string _1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_btnClose.SetActiveSafely(_1: true);
		m_resultItem.ClearItem();
		m_propList.Clear();
		foreach (KeyValuePair<PropertiesId, Fix64> item in _1)
		{
			if (_1.ContainsKey(item.Key))
			{
				if (item.Value != _1.get_Item(item.Key))
				{
					m_propList.Add(new Turple<PropertiesId, int, int>(item.Key, (int)(long)item.Value, (int)(long)_1.get_Item(item.Key)));
				}
			}
			else
			{
				m_propList.Add(new Turple<PropertiesId, int, int>(item.Key, (int)(long)item.Value, 0));
			}
		}
		foreach (KeyValuePair<PropertiesId, Fix64> item2 in _1)
		{
			if (!_1.ContainsKey(item2.Key))
			{
				m_propList.Add(new Turple<PropertiesId, int, int>(item2.Key, 0, (int)(long)item2.Value));
			}
		}
		if (m_propList.Count > 0)
		{
			m_propState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_propState.SetToUIStateExtra("None");
		}
		foreach (Turple<PropertiesId, int, int> prop in m_propList)
		{
			m_resultItem.CreateItem().ShowProp(prop.Elem1, prop.Elem2, prop.Elem3);
		}
		ShowSuit(_1, _1, _1);
	}

	public void ShowPropModCompare(Dictionary<PropertiesId, SoulPackSetUIController.PropValueCompare> _1, int _1, string _1, string _1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_btnClose.SetActiveSafely(_1: true);
		m_resultItem.ClearItem();
		m_propList.Clear();
		foreach (KeyValuePair<PropertiesId, SoulPackSetUIController.PropValueCompare> item in _1)
		{
			if ((int)(long)item.Value.cur != (int)(long)item.Value.next)
			{
				m_propList.Add(new Turple<PropertiesId, int, int>(item.Key, (int)(long)item.Value.cur, (int)(long)item.Value.next));
			}
		}
		if (m_propList.Count > 0)
		{
			m_propState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_propState.SetToUIStateExtra("None");
		}
		foreach (Turple<PropertiesId, int, int> prop in m_propList)
		{
			m_resultItem.CreateItem().ShowProp(prop.Elem1, prop.Elem2, prop.Elem3);
		}
		ShowSuit(_1, _1, _1);
	}

	public void ShowSuit(int _1, string _1, string _1)
	{
		if (_1 > 1)
		{
			m_suitState.SetToUIStateExtra("Normal");
			m_suitItem1.SetToUIStateExtra("Normal");
			if (string.IsNullOrEmpty(_1))
			{
				m_suitItem2.SetActiveSafely(_1: false);
			}
			else if (_1 < 3)
			{
				m_suitItem2.SetToUIStateExtra("Grey");
			}
			else
			{
				m_suitItem2.SetToUIStateExtra("Normal");
			}
			m_suit1Txt.text = _1;
			m_suit2Txt.text = _1;
		}
		else
		{
			m_suitState.SetToUIStateExtra("None");
		}
	}
}
