namespace Lens.Gameplay.Managers.Avatar;

public class DynamicAvatar : AvatarBase
{
	public bool loadOnStart;

	public override void Start()
	{
		base.Start();
		if (loadOnStart)
		{
			DynamicLoad();
		}
	}

	public void DynamicLoad()
	{
		if (additionalRecipes == null || additionalRecipes.Length == 0)
		{
			Load(recipe);
		}
		else
		{
			Load(recipe, additionalRecipes);
		}
	}
}
