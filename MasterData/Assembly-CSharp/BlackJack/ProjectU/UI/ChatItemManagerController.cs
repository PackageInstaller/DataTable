using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ChatItemManagerController : UIControllerBase
{
	public string m_childPrefabPoolName = string.Empty;

	public GameObject m_childPrefab;

	public bool IsHasNeedChatItemPrefab(string p1)
	{
		if (!string.IsNullOrEmpty(m_childPrefabPoolName) && p1 == m_childPrefabPoolName)
		{
			return true;
		}
		return false;
	}
}
