using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SingleEffectNumberInfoComponent : MonoBehaviour
{
	public RectTransform[] goList;

	public LImage[] numberList;

	public LImage[] numberOutlineList;

	public StackNumberLayoutData bakedLayout;

	public void ApplyBakedLayout()
	{
		if (bakedLayout != null && bakedLayout.enabled)
		{
			bakedLayout.Apply(transform as RectTransform);
		}
	}
}
