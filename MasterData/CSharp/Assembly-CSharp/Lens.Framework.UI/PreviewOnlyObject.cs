using UnityEngine;

namespace Lens.Framework.UI;

public class PreviewOnlyObject : MonoBehaviour
{
	private void Awake()
	{
		gameObject.SetActive(value: false);
	}
}
