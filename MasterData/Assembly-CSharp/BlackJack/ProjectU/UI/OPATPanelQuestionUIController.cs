using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATPanelQuestionUIController : OPATPanelBaseUIController
{
	public Transform[] m_questionItems;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 == null)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
		for (int i = 0; i < m_questionItems.Length; i++)
		{
			ActivityParam activityParam = ((i < operationalActivityParms.Count) ? operationalActivityParms.get_Item(i) : null);
			OPATItemQuestionUIController component = m_questionItems[i].GetComponent<OPATItemQuestionUIController>();
			if (activityParam != null)
			{
				component.SetActiveSafely(_1: true);
				component.SetInfo(_1, activityParam, m_onPanelItemClickCb);
			}
			else
			{
				component.SetActiveSafely(_1: false);
			}
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		Transform transform = base.transform.Find("1Group");
		Transform transform2 = base.transform.Find("2Group");
		Transform transform3 = base.transform.Find("3Group");
		m_questionItems = new Transform[3] { transform, transform2, transform3 };
		for (int i = 0; i < m_questionItems.Length; i++)
		{
			m_questionItems[i].gameObject.AddComponent<OPATItemQuestionUIController>();
		}
	}
}
