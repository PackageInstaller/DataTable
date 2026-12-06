using UnityEngine;

public class PoisonCloud : MonoBehaviour
{
	public float timeDuration = 3f;

	public float curDuration;

	public float freTime;

	public FIOBGBFIHDB elementProperty;

	public bool IsDestory;

	private void OnEnable()
	{
		curDuration = 0f;
		freTime = 10f;
		IsDestory = false;
	}

	private void Update()
	{
		curDuration += Time.deltaTime;
		if (curDuration >= timeDuration && !IsDestory)
		{
			IsDestory = true;
			PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
		}
	}

	private void OnTriggerStay2D(Collider2D BMALJDGNHOM)
	{
		if (!IsDestory)
		{
			freTime += Time.deltaTime;
			if (BMALJDGNHOM.CompareTag(IKALDPNAOPP.AHKOPNPDABI) && freTime > 1f / elementProperty.CAGJLCGHNGI)
			{
				freTime = 0f;
				BMALJDGNHOM.GetComponent<MonsterBase>().INAFBJKNNGD(new FDFAAEKJIHN(elementProperty));
			}
		}
	}
}
