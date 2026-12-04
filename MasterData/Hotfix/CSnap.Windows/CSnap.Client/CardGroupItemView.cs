using UnityEngine;

namespace CSnap.Client;

public class CardGroupItemView : MonoBehaviour
{
	public MonoCardGroupItem monoData;

	public void Init()
	{
		monoData = GetComponent<MonoCardGroupItem>();
	}

	public void OnSpawn()
	{
		Init();
	}

	public void OnDespawn()
	{
	}
}
