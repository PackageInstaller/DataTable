using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class PageTaskSubmitReference : MonoBehaviour
{
	[field: SerializeField]
	public LButton closeButton { get; private set; }

	[field: SerializeField]
	public GameObject moduleTaskSubmit { get; private set; }
}
