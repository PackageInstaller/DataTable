using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStorySceneLevelItemController : MonoBehaviour
{
	private int m_mapPointId;

	private Collider m_collider;

	private GameObject m_hudRoot;

	private GameObject m_characterRoot;

	private GameObject m_eventRoot;

	public int MapPointId => m_mapPointId;

	public GameObject HudRoot => m_hudRoot;

	public GameObject CharacterRoot => m_characterRoot;

	public GameObject EventRoot => m_eventRoot;

	public Collider Collider => m_collider;

	public void Init(int p1)
	{
		m_mapPointId = p1;
		m_collider = transform.Find("Cube").GetComponent<BoxCollider>();
		m_hudRoot = transform.Find("HudRoot").gameObject;
		m_characterRoot = transform.Find("CharacterRoot").gameObject;
		m_eventRoot = transform.Find("EventRoot").gameObject;
		if (m_collider != null)
		{
			m_collider.tag = "Player";
			m_collider.gameObject.layer = LayerMask.NameToLayer("3DUI");
			m_collider.enabled = true;
		}
	}
}
