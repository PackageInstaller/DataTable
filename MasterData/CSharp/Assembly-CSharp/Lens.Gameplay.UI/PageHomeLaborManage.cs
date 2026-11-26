using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeLaborManage")]
public class PageHomeLaborManage : PagePetStationedManage
{
	private HomePetMgrOption _option = new HomePetMgrOption
	{
		OpenSource = HomePetMgrOpenSource.BUILD_STATIONED
	};

	public override HomePetMgrOption Option
	{
		get
		{
			if (options is HomePetMgrOption result)
			{
				return result;
			}
			if (options is LuaUIOptions luaUIOptions)
			{
				_option.FilterLabor = luaUIOptions.Get<int>("FilterLabor");
			}
			return _option;
		}
	}
}
