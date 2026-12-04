using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

public class BodyPartTableInterface : IConfig
{
	private World _world;

	private IPbConfigService PbConfigService;

	private TbBodyPartData _BodyPartXlsl;

	public void Init(World world)
	{
		_world = world;
		PbConfigService = _world.GetService<IPbConfigService>(EServiceType.PbConfig);
		_BodyPartXlsl = PbConfigService.GetTables().TbBodyPartData;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
		_world = null;
		PbConfigService = null;
	}

	public BodyPartData GetBodyPartConfig(int uniqueID)
	{
		return _BodyPartXlsl.Get(uniqueID);
	}

	public bool GetBodyPartConfig(int uniqueID, string colliderName)
	{
		BodyPartData bodyPartConfig = GetBodyPartConfig(uniqueID);
		if (bodyPartConfig != null && !string.IsNullOrEmpty(bodyPartConfig.ColliderName) && bodyPartConfig.ColliderName.Contains(colliderName))
		{
			return true;
		}
		return false;
	}
}
