namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SceneChangeLoadBattle
	{
		public BattleSetupData PreviewSetup;

		public EBattleResStage Stage;

		public bool bOutsideBattle;

		public bool PreloadBackupPresentation;

		public bool bSkipMainScene;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<int> CharacterIdList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<FSMLoadingData> FsmList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<int> PSkillList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<int> MacroList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> RefTimelineList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<int> SkillList;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> AnimDatas;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> AnimBlends;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> AnimMetas;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> EffectJsons;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<RMDependency> Dependencies;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public HashSet<string> ListRes;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public HashSet<string> ListDependencyRes;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<string> HurtEffects;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public HashSet<string> Cutscenes;

		[PoolManualRelease("由 SceneChangeLoadBattleEvent 统一 ListPool/HashSetPool.Release 归还")]
		public List<int> RealCharacterIdList;
	}
}
