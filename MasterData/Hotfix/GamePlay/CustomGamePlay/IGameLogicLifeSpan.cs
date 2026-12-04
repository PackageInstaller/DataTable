namespace CustomGamePlay;

public interface IGameLogicLifeSpan
{
	BaseGameFace mGameFace { get; }

	void OnNewSceneLoadCompleted();

	void DoSceneLoadedCommon();

	void OnPreparePrepareEnter(uint idMS, uint extendModeID);

	void OnRoundPrepareEnter(uint idMS, uint extendModeID);

	void OnResetBeforeInitGameFace(uint idMS, uint extendModeID);

	void OnBattleMapIDOrExtendModeChange(uint idMS, uint extendModeID, uint oldIdMS, uint oldExtendModeID);

	void OnUnLoadAllLevelControllerSet(uint idMS, uint extendMode, uint levelIndex, bool isLaunchOnLoad = true);
}
