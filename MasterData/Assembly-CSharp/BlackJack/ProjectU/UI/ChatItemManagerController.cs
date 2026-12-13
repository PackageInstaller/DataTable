using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ChatItemManagerController : UIControllerBase
{
	public string m_childPrefabPoolName = string.Empty;

	public GameObject m_childPrefab;

	public bool IsHasNeedChatItemPrefab(string _1)
	{
		if (!string.IsNullOrEmpty(m_childPrefabPoolName) && _1 == m_childPrefabPoolName)
		{
			return true;
		}
		return false;
	}
}
