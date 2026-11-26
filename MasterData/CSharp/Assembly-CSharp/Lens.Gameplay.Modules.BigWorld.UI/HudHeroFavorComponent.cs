using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHeroFavorComponent : HudSubBaseComponent
{
	public GameObject root;

	public void OnDisable()
	{
	}

	public void ShowFavor()
	{
		if (!root.activeSelf)
		{
			root.SetActive(value: true);
		}
	}

	public void HideFavor()
	{
		if (root.activeSelf)
		{
			root.SetActive(value: false);
		}
	}
}
