using cfg.common;

namespace CSnap.Client;

public class MatchSwitcMapData
{
	public E_MatchSwitc_Type type;

	public SceneGameModeConfig mapConfig;

	public TowerFloor floorConfig;

	public MatchSwitcMapData(SceneGameModeConfig config)
	{
		mapConfig = config;
		type = E_MatchSwitc_Type.Match;
	}

	public MatchSwitcMapData(TowerFloor tower)
	{
		floorConfig = tower;
		type = E_MatchSwitc_Type.Tower;
	}
}
