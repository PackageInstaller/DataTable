using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerRedPointSettingComponent : MonoBehaviour
{
	public RedPointType m_redPointType;

	public Transform m_redMark;

	private static PlayerBasicRedPointInfo m_playerRedPointInfo;

	public static HashSet<PlayerRedPointSettingComponent> m_redPointComponents = new HashSet<PlayerRedPointSettingComponent>();

	private void Awake()
	{
		m_playerRedPointInfo = GameStaticVar.gamePlayer._0024WkD();
		if (m_redMark == null)
		{
			m_redMark = gameObject.transform.Find("RedMark");
		}
		if (m_redMark == null)
		{
			m_redMark = gameObject.transform.Find("redpoint");
		}
		if (m_redMark == null)
		{
			m_redMark = gameObject.transform.Find("RedPoint");
		}
		if (m_redMark == null)
		{
			m_redMark = gameObject.transform.Find("RedPontGroup");
		}
		if (m_redPointComponents == null)
		{
			m_redPointComponents = new HashSet<PlayerRedPointSettingComponent>();
		}
		if (!m_redPointComponents.Contains(this))
		{
			m_redPointComponents.Add(this);
		}
	}

	private void OnDestroy()
	{
		m_redPointComponents.Remove(this);
	}

	public static void RefreashSettingRedPoint()
	{
		if (m_redPointComponents == null || m_redPointComponents.Count == 0)
		{
			return;
		}
		foreach (PlayerRedPointSettingComponent redPointComponent in m_redPointComponents)
		{
			if (redPointComponent.m_redPointType == RedPointType.RedPointType_Society || redPointComponent.m_redPointType == RedPointType.RedPointType_SocietyReward)
			{
				if (!IsJiangHuRedPointActive())
				{
					redPointComponent.m_redMark.SetActiveSafely(p2: false);
				}
			}
			else if (!m_playerRedPointInfo._0024yKb(redPointComponent.m_redPointType))
			{
				redPointComponent.m_redMark.SetActiveSafely(p2: false);
			}
		}
	}

	public static bool IsJiangHuRedPointActive()
	{
		if (m_playerRedPointInfo._0024yKb(RedPointType.RedPointType_Society))
		{
			return true;
		}
		if (m_playerRedPointInfo._0024yKb(RedPointType.RedPointType_SocietyReward))
		{
			return Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_SWEEP) + Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_COLLECT) > 0;
		}
		return false;
	}
}
