namespace Lens.Gameplay.Managers.CostumeChangeManager;

internal static class AvatarModelExtension
{
	public static void Enable(this IAvatarModel model)
	{
		if (model.isInit && !model.isEnable)
		{
			model.isEnable = true;
			model.OnEnable();
		}
	}

	public static void Disable(this IAvatarModel model)
	{
		if (model.isInit && model.isEnable)
		{
			model.isEnable = false;
			model.OnDisable();
		}
	}

	public static void Initialize(this IAvatarModel model, bool isEnable)
	{
		if (!model.isInit)
		{
			model.isInit = true;
			model.OnInitialize();
			if (isEnable)
			{
				model.Enable();
			}
		}
	}

	public static void Destroy(this IAvatarModel model)
	{
		if (model.isInit)
		{
			model.Disable();
			model.OnDestroy();
		}
	}

	public static void ResponseMessage(this IAvatarModel model, EAvatarEvent eve, AvatarMessage message)
	{
		if (model.isInit)
		{
			model.OnMessage(eve, message);
		}
	}
}
