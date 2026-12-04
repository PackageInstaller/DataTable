using cfg.common;

namespace CSnap.Client;

public class MatchSwitcModeData
{
	public E_MatchSwitc_Type type;

	public ModeSceneConfig modeConfig;

	public TowerMain towerInfo;

	public MatchSwitcModeData(ModeSceneConfig config)
	{
		modeConfig = config;
		type = E_MatchSwitc_Type.Match;
	}

	public MatchSwitcModeData(TowerMain tower)
	{
		towerInfo = tower;
		type = E_MatchSwitc_Type.Tower;
	}
}
