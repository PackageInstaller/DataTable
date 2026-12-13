using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class StaticCombineComponent : MonoBehaviour
{
	private void Awake()
	{
		StaticBatchingUtility.Combine(gameObject);
	}
}
