using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PaidActivityEntry : MonoBehaviour
{
	public bool m_showEntry = true;

	public OperationalActivityType m_activityType;

	public int m_turntableVersion = -1;

	public bool m_showRedPoint;

	public ButtonEx m_button;

	public Text m_timeText;

	public Text m_nameText;

	public GameObject m_redMark;

	[NonSerialized]
	public ulong m_instanceId;

	private Action<ulong> m_onClick;

	public void Initialize(ulong p1, Action<ulong> p2)
	{
		m_instanceId = p1;
		m_onClick = p2;
		m_button.OnClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		m_onClick?.Invoke(m_instanceId);
	}

	private void OnDestroy()
	{
		if (m_button != null)
		{
			m_button.OnClick.RemoveListener(OnClick);
		}
		m_onClick = null;
	}

	public bool Matches(ILBOperationalActivityBase p1)
	{
		if (!m_showEntry || p1._0024fke() != m_activityType)
		{
			return false;
		}
		if (m_activityType != OperationalActivityType.OperationalActivityType_FateTurntableActivity)
		{
			return true;
		}
		if (p1._0024Fke().OperationalActivityParms.Count == 0)
		{
			return false;
		}
		if (m_turntableVersion >= 0)
		{
			return m_turntableVersion == ((p1._0024Fke().OperationalActivityParms.get_Item(0).P2 == 1) ? 1 : 0);
		}
		return true;
	}

	public void RefreshView(ILBOperationalActivityBase p1, DateTime p2)
	{
		m_timeText.SetTextSafely(UIUtility.TimeSpanToString(p1._0024hke() - p2));
		m_nameText.SetTextSafely(ConfigDataUtils._0024Shb(p1._0024Fke().TitleStrKey));
		m_redMark.SetActiveSafely(m_showRedPoint && OperateActivityUIUtil.HaveRedPointForRedSetting(p1));
	}
}
