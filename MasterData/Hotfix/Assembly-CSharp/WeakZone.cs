using UnityEngine;

public class WeakZone : MonoBehaviour
{
	public float timeDuration = 3f;

	public float curDuration;

	public FIOBGBFIHDB elementProperty;

	private bool JIODIBCJCHD;

	private void OnEnable()
	{
		curDuration = 0f;
		JIODIBCJCHD = false;
	}

	private void Update()
	{
		curDuration += Time.deltaTime;
		if (curDuration >= timeDuration && !JIODIBCJCHD)
		{
			JIODIBCJCHD = true;
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
	}

	private void OnTriggerStay2D(Collider2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.CompareTag(IKALDPNAOPP.AHKOPNPDABI))
		{
			MonsterBase component = BMALJDGNHOM.GetComponent<MonsterBase>();
			component.INAFBJKNNGD(new KBOAENIGFPA(elementProperty, component));
		}
	}
}
