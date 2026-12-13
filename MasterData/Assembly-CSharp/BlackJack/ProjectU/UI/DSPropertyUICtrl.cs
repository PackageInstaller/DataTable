using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DSPropertyUICtrl : UIControllerBase
{
	public List<DSPropertyItemUICtrl> m_props = new List<DSPropertyItemUICtrl>();

	public string stringUnActivated;

	[AutoBind("./Nonactivated", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activate;

	[AutoBind("./Nonactivated/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivateTip;

	[AutoBind("./Property1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activateprop1;

	[AutoBind("./Property2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activateprop2;

	[AutoBind("./Property3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activateprop3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_props.Clear();
		m_props.Add(GameObjectUtility.AddControllerToGameObject<DSPropertyItemUICtrl>(m_activateprop1));
		m_props.Add(GameObjectUtility.AddControllerToGameObject<DSPropertyItemUICtrl>(m_activateprop2));
		m_props.Add(GameObjectUtility.AddControllerToGameObject<DSPropertyItemUICtrl>(m_activateprop3));
		stringUnActivated = ConfigDataUtils._0024nGb(StringTableId.StringTableId_NoActive);
	}

	public void ShowProperty(ConfigDataCharacterStargazingLevelInfo _1, bool _1 = false)
	{
		if (_1 == null)
		{
			SetPropActive(false);
			return;
		}
		SetPropActive(true);
		string[] array = ConfigDataUtils._0024MGb(_1.Descript2StrKey).Split('/');
		if (!_1)
		{
			for (int i = 0; i < m_props.Count; i++)
			{
				if (i >= array.Length)
				{
					m_props.get_Item(i).SetActiveSafely(_1: false);
					continue;
				}
				m_props.get_Item(i).SetActiveSafely(_1: true);
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.Properties.get_Item(i).Id);
				m_props.get_Item(i).ShowProperty(configDataPropertiesInfo, _1.Properties.get_Item(i).Value, (i < array.Length) ? array[i] : null);
			}
			return;
		}
		for (int j = 0; j < m_props.Count; j++)
		{
			if (j >= array.Length)
			{
				m_props.get_Item(j).SetActiveSafely(_1: false);
				continue;
			}
			m_props.get_Item(j).SetActiveSafely(_1: true);
			m_props.get_Item(j).m_propname.SetTextSafely(array[j]);
			m_props.get_Item(j).m_propvalue.SetActiveSafely(_1: false);
		}
	}

	public void SetPropActive(bool _1, int _1 = 0)
	{
		m_activate.SetActiveSafely(!_1);
		m_activateprop1.SetActiveSafely(_1);
		m_activateprop2.SetActiveSafely(_1);
		m_activateprop3.SetActiveSafely(_1);
		if (!_1)
		{
			if (_1 == 0)
			{
				m_txtActivateTip.text = stringUnActivated;
			}
			else
			{
				m_txtActivateTip.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnLockFetter), _1);
			}
		}
	}
}
