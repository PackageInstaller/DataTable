using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HeroAvatarBlock : MonoBehaviour, IBlock
{
	public HeroAvatar[] heroAvatars;

	public float popupScaler = 1.2f;

	public float normalScaler = 1.2f;

	private int current;

	private int heroCount;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
		for (int i = 0; i < heroAvatars.Length; i++)
		{
			heroAvatars[i].RegisterAvatarClickEvent(() =>
			{
			});
			heroAvatars[i].RegisterSkillButonClickEvent(() =>
			{
			});
		}
		current = 0;
		heroCount = -1;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		for (int i = 0; i < heroAvatars.Length; i++)
		{
			heroAvatars[i].OnReset();
		}
	}

	void IBlock.Dispose()
	{
	}

	private void OnHeroSwitched(int index)
	{
		if (index != current)
		{
			scaleAvatar(heroAvatars[current], active: false);
			scaleAvatar(heroAvatars[index], active: true);
			current = index;
		}
	}

	private void scaleAvatar(HeroAvatar item, bool active)
	{
		item.OnSelect(active);
	}
}
