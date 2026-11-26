using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Internal;

public class PipelineVariantUtil : MonoBehaviour
{
	public GameObject pipeline;

	public List<GameObject> variants = new List<GameObject>();

	public List<string> names = new List<string>();

	private void Awake()
	{
		if (variants.get_Item(0).activeSelf)
		{
			pipeline.SetActive(value: false);
		}
	}
}
