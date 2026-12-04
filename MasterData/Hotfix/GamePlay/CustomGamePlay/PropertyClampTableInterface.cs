using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class PropertyClampTableInterface : IConfig
{
	private World _world;

	private TbPropertyClamp tbPropertyClamp;

	private IPbConfigService PbConfigService;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		tbPropertyClamp = PbConfigService.GetTables().TbPropertyClamp;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		tbPropertyClamp = null;
	}

	public PropertyClampConfig GetPropertyClampConfig(int id)
	{
		if (tbPropertyClamp == null)
		{
			return null;
		}
		return tbPropertyClamp.Get(id);
	}
}
