using XLua;

namespace Gameplay.UI.Manager.Reward;

public class InteractType
{
	public bool interactLimitFlag;

	public int interactSourcetype;

	public int interactSourceToolType;

	public bool fromShop;

	public static InteractType CreateFromLua(LuaTable lua)
	{
		if (lua == null)
		{
			return null;
		}
		InteractType interactType = new InteractType();
		if (lua.ContainsKey("limitFlag"))
		{
			interactType.interactLimitFlag = lua.Get<bool>("limitFlag");
		}
		if (lua.ContainsKey("sourcetype"))
		{
			interactType.interactSourcetype = lua.Get<int>("sourcetype");
		}
		if (lua.ContainsKey("sourceToolType"))
		{
			interactType.interactSourceToolType = lua.Get<int>("sourceToolType");
		}
		return interactType;
	}
}
