using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelReinfroceSkillUICtrl : OPATPanelBaseUIController
{
	private OPATPanelReinfroceSkillItemUICtrl[] m_itemCtrls;

	private List<GameObject> m_itemPrefabs;

	private Text m_nameTxt;

	protected override void OnInit()
	{
		base.OnInit();
		GameObject item = transform.Find("Content/ListItem1").gameObject;
		GameObject item2 = transform.Find("Content/ListItem2").gameObject;
		GameObject item3 = transform.Find("Content/ListItem3").gameObject;
		m_nameTxt = transform.Find("TextGroup/Text1").gameObject.GetComponent<Text>();
		m_itemPrefabs = new List<GameObject> { item, item2, item3 };
		m_itemCtrls = new OPATPanelReinfroceSkillItemUICtrl[3];
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
			StringBuilder stringBuilder = new StringBuilder();
			if (!operationalActivityParms.IsNullOrEmpty())
			{
				ActivityParam activityParam = operationalActivityParms.get_Item(0);
				UpdateItemInfo(activityParam.P1, 0, stringBuilder);
				UpdateItemInfo(activityParam.P2, 1, stringBuilder);
				UpdateItemInfo(activityParam.P3, 2, stringBuilder);
			}
			m_nameTxt.SetTextSafely(stringBuilder.ToString());
		}
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		CommonReinforceSkillDescUITask.StopUITask();
	}

	private void UpdateItemInfo(int _1, int _1, StringBuilder _1)
	{
		if (_1 == 0 || _1 > ConstDefine.ReinforceHeroNum)
		{
			return;
		}
		if (m_itemCtrls[_1] == null)
		{
			GameObject gameObject = m_itemPrefabs.get_Item(_1);
			m_itemCtrls[_1] = gameObject.AddPrefabController<OPATPanelReinfroceSkillItemUICtrl>();
		}
		string value = m_itemCtrls[_1].UpdateInfo(_1);
		if (!string.IsNullOrEmpty(value))
		{
			if (_1.Length > 0)
			{
				_1.Append("、");
			}
			_1.Append(value);
		}
	}
}
