using System.Collections.Generic;

namespace CustomGamePlay;

public class GameConfig_VehicleConfig : IGameCfgScene
{
	public List<SingleVehicleConfig> m_VehicleConfig = new List<SingleVehicleConfig>();

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Vehicle;
}
