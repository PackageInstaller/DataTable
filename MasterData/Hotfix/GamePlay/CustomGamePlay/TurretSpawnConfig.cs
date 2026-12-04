using System.Collections.Generic;

namespace CustomGamePlay;

public class TurretSpawnConfig : IGameCfgScene
{
	public List<TurretPointInfo> TurretPointList;

	public EModuleCfgType ModuleCfgType => EModuleCfgType.Turret;
}
