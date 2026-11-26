using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class HomeObjectEntityData : AliveData
{
	public TDHomeObject homeObjectConfig { get; private set; }

	public uint buildGuid { get; private set; }

	public void SetHomeObjectConfig(TDHomeObject homeObjectConfig)
	{
		this.homeObjectConfig = homeObjectConfig;
	}

	public void SetHomeBuildGuid(uint buildGuid)
	{
		this.buildGuid = buildGuid;
	}
}
