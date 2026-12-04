using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class AiGameModeTableInterface : IConfig
{
	private World _world;

	private IPbConfigService PbConfigService;

	private TbAIGameMode _aiGameModeXlsl;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		_aiGameModeXlsl = PbConfigService.GetTables().TbAIGameMode;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		_world = null;
		PbConfigService = null;
	}

	public AIGameMode GetAIGameModeConfig(int uniqueID)
	{
		return _aiGameModeXlsl.Get(uniqueID);
	}
}
