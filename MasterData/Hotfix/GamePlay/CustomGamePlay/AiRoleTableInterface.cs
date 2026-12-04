using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class AiRoleTableInterface : IConfig
{
	private World _world;

	private IPbConfigService PbConfigService;

	private TbAIRoleConfig _aiRoleXlsl;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		_aiRoleXlsl = PbConfigService.GetTables().TbAIRoleConfig;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		_world = null;
		PbConfigService = null;
	}

	public AIRoleConfig GetAIRoleConfig(int uniqueID)
	{
		return _aiRoleXlsl.Get(uniqueID);
	}

	public int GetAIRoleAttrId(int uniqueID)
	{
		return GetAIRoleConfig(uniqueID)?.AttrId ?? 0;
	}
}
