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
		Singleton<EventManager>.Instance._0024wNb(EventID.GuideObjectRegister, m_name, this);
	}

	private void OnDestroy()
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.GuideObjectUnregister, m_name);
	}

	private void OnEnable()
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.GuideObjectActiveChanged, m_name, _1: true);
	}

	private void OnDisable()
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.GuideObjectActiveChanged, m_name, _1: false);
	}
}
