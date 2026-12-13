using UnityEngine;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class SouShenMapAreaPlaceDesc : MonoBehaviour
{
	public int ConfigId;

	private BoxCollider m_boxCollider;

	public void Init()
	{
		m_boxCollider = GetComponent<BoxCollider>();
	}

	public bool CheckHeroIsInBox(Vector3 _1)
	{
		if (m_boxCollider == null)
		{
			return false;
		}
		return m_boxCollider.bounds.Contains(_1);
	}
}
