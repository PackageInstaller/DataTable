using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATBtnTypeUIController : MonoBehaviour
{
	public Action<OPATBtnTypeUIController> EventTypeBtnClickCb;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_typeCtrl;

	public CommonUIStateController m_typeBGCtrl;

	public ButtonEx m_btn;

	public Text m_title;

	public GameObject m_redMark;

	public List<ulong> m_activityInstanceIds;

	public OperationalActivityBigType m_type;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_typeCtrl = transform.Find("SelectImage").GetComponent<CommonUIStateController>();
		m_typeBGCtrl = transform.Find("UnselectImage").GetComponent<CommonUIStateController>();
		m_btn = GetComponent<ButtonEx>();
		m_btn.OnClick.AddListener(OnBtnClick);
		m_title = transform.Find("Text").GetComponent<Text>();
		m_redMark = transform.Find("RedMark").gameObject;
	}

	public void UpdateInfo(List<ulong> _1)
	{
		m_activityInstanceIds = _1;
		RefreshRedPoint();
		string text = string.Empty;
		switch (m_type)
		{
		case OperationalActivityBigType.OperationalActivityBigType_Benefits:
			m_typeCtrl.SetToUIStateExtra("welfare");
			m_typeBGCtrl.SetToUIStateExtra("welfare");
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityBigTypeBenefit);
			break;
		case OperationalActivityBigType.OperationalActivityBigType_Hot:
			m_typeCtrl.SetToUIStateExtra("hot");
			m_typeBGCtrl.SetToUIStateExtra("hot");
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityBigTypeHot);
			break;
		case OperationalActivityBigType.OperationalActivityBigType_Limit:
			m_typeCtrl.SetToUIStateExtra("limit");
			m_typeBGCtrl.SetToUIStateExtra("limit");
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityBigTypeLimit);
			break;
		case OperationalActivityBigType.OperationalActivityBigType_HotSale:
			m_typeCtrl.SetToUIStateExtra("hotsale");
			m_typeBGCtrl.SetToUIStateExtra("hotsale");
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_OperationalActivityBigTypeHotSale);
			break;
		}
		m_title.text = text;
	}

	public void RefreshRedPoint()
	{
		int num = ((m_activityInstanceIds != null) ? m_activityInstanceIds.Count : 0);
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityInstanceIds.get_Item(i));
			m_type = ((activityInfo != null && activityInfo._0024ECe() != null) ? activityInfo._0024ECe().ActivityBigType : m_type);
			flag |= OperateActivityUIUtil.HaveRedPoint(activityInfo);
			if (flag)
			{
				break;
			}
		}
		m_redMark.SetActiveSafely(flag);
	}

	public void UpdateSelect(OperationalActivityBigType _1)
	{
		m_stateCtrl.SetToUIStateExtra((m_type == _1) ? "Select" : "Unselect");
	}

	private void OnBtnClick()
	{
		if (EventTypeBtnClickCb != null)
		{
			EventTypeBtnClickCb(this);
		}
	}
}
