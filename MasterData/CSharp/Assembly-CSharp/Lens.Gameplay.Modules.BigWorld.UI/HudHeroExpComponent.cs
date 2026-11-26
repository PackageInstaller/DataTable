using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudHeroExpComponent : HudSubBaseComponent
{
	public Animation anim;

	public GameObject animRoot;

	public LTextMeshProUGUI txtExp;

	public void OnDisable()
	{
		HideExp();
	}

	public void ShowExp(int exp)
	{
		animRoot.SetActive(value: true);
		txtExp.text = $"EXP+{exp}";
		anim.Play("anim_battlereward_hero_expget");
	}

	public void HideExp()
	{
		if (animRoot != null)
		{
			animRoot.SetActive(value: false);
		}
	}
}
