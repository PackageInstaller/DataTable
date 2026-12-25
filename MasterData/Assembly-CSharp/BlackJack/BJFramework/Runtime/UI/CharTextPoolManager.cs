using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

public class CharTextPoolManager
{
	private static readonly CharTextPool m_charPool = new CharTextPool();

	public static GameObject m_charPoolRoot;

	public static Transform m_charPoolRootTrans;

	public static Text Request()
	{
		return m_charPool.Request();
	}

	public static void Recycle(Text p1)
	{
		SetRootTrans();
		p1.transform.SetParent(m_charPoolRootTrans, worldPositionStays: true);
		m_charPool.Recycle(p1.gameObject);
	}

	private static void SetRootTrans()
	{
		if (!(null == m_charPoolRoot))
		{
			return;
		}
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject.name == "CharPoolRoot")
			{
				Object.Destroy(gameObject);
			}
		}
		m_charPoolRoot = new GameObject("CharPoolRoot");
		m_charPoolRootTrans = m_charPoolRoot.transform;
		m_charPoolRoot.SetActive(value: false);
		Object.DontDestroyOnLoad(m_charPoolRoot);
	}
}
