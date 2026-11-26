using Azur.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class PhotoPointAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		string[] array = Data.overrideParam.Split("**");
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("params", Data.overrideParam);
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				luaOptions2.table.Set(i + 1, result);
			}
		}
		luaOptions.table.Set("npcList", luaOptions2);
		luaOptions.table.Set("isPhotoTask", value: true);
		UIManager.Open("pagePhoto", luaOptions);
	}
}
