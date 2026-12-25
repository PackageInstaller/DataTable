using System.Collections;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU;

public class SkillTestLauncher : MonoBehaviour
{
	private GameManager m_gameManager;

	private IEnumerator Start()
	{
		m_gameManager = GameManager.CreateAndInitGameManager<SkillTestManager>();
		if (m_gameManager == null)
		{
			Debug.LogError("CreateAndInitGameManager start fail");
			yield break;
		}
		yield return null;
		UIManager.Instance.RegisterUITaskWithGroup(typeof(SkillTestGameEntryUITask).Name, new TypeDNName(typeof(SkillTestGameEntryUITask).FullName), 0);
		if (!(UIManager.Instance.StartUITask(new UIIntent(typeof(SkillTestGameEntryUITask).Name)) is SkillTestGameEntryUITask))
		{
			Debug.LogError("SampleGameEntryUITask start fail");
		}
	}

	private void Update()
	{
		if (m_gameManager != null)
		{
			m_gameManager.Tick();
		}
	}

	private void OnApplicationQuit()
	{
		m_gameManager.OnApplicationQuit();
	}
}
