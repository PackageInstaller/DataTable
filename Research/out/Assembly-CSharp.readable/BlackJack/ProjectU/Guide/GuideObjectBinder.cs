using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

public class GuideObjectBinder : MonoBehaviour
{
	[SerializeField]
	private string m_name;

	[SerializeField]
	private string m_desc;

	public new string name => m_name;

	private void Awake()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideObjectRegister, m_name, this);
	}

	private void OnDestroy()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideObjectUnregister, m_name);
	}

	private void OnEnable()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideObjectActiveChanged, m_name, p3: true);
	}

	private void OnDisable()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.GuideObjectActiveChanged, m_name, p3: false);
	}
}
