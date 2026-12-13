using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFPanelSignUIController : BFPanelBaseUIController
{
	private ConfigDataBackFlowActivity m_tempActivityInfo;

	private List<ActivityParam> m_tempList = new List<ActivityParam>();

	public Text m_timeText;

	public GameObject m_item;

	public GameObject m_itemGroup;

	protected override void OnInit()
	{
		base.OnInit();
		m_itemGroup = transform.Find("ListScrollView/Viewport/Content").gameObject;
		m_item = m_itemGroup.transform.GetChild(0).gameObject;
		m_timeText = transform.Find("TimeGroup/Text").GetComponent<Text>();
	}

	public override void UpdateInfo(ConfigDataBackFlowActivity _1)
	{
		base.UpdateInfo(_1);
		m_timeText.text = OperateBackFlowUtil.GetTimeStr();
		if (_1 != null && _1.OperationalActivityParms != null)
		{
			SetMissionCtrlInfo<BFItemSignUIController>(ActivityInfo, m_itemGroup, m_item, m_onPanelItemClickCb);
		}
	}

	private void SetMissionCtrlInfo<T>(ConfigDataBackFlowActivity _1, GameObject _1, GameObject _1, Action<ConfigDataBackFlowActivity, ActivityParam> _1) where T : Component, IBFItemMissionUIController
	{
		if (_1 == null || null == _1)
		{
			return;
		}
		m_tempActivityInfo = _1;
		m_tempList.Clear();
		m_tempList.AddRange(m_tempActivityInfo.OperationalActivityParms);
		m_tempList.Sort(SortMissionItem);
		GameObjectUtility.SetGameObjectChildrenActiveCount(_1.gameObject, m_tempList.Count);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			T itemCtrl = GetItemCtrl<T>(i, _1.transform, _1);
			if (null != itemCtrl)
			{
				itemCtrl.SetInfo(_1, m_tempList.get_Item(i), _1);
			}
		}
	}

	private int SortMissionItem(ActivityParam _1, ActivityParam _1)
	{
		int num = (OperateBackFlowUtil.HaveSignGotReward(m_tempActivityInfo, _1) ? 1 : 0);
		int num2 = (OperateBackFlowUtil.HaveSignGotReward(m_tempActivityInfo, _1) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_tempActivityInfo.OperationalActivityParms.IndexOf(_1) - m_tempActivityInfo.OperationalActivityParms.IndexOf(_1);
	}

	private T GetItemCtrl<T>(int _1, Transform _1, GameObject _1) where T : Component
	{
		if (_1.childCount > _1)
		{
			return _1.GetChild(_1).gameObject.GetOrAddComponent<T>();
		}
		return GameObjectInstanteUtil.Instantiate(_1, _1).GetOrAddComponent<T>();
	}
}
