namespace VGame.Battle.Model
{
	[OutsideBattleWorld]
	public class SceneComponent : Entity, IAwake, ILoad
	{
		public int? CurrentSceneID;

		public cfg.common.ESceneType CurrentSceneType;

		public bool IsLoading;

		public readonly List<int> BeforeLoadingEndHandlers = new List<int>();

		public ETTask BeforeLoadingTask;

		public bool bCollecting;

		public int MaxHandler;
	}
}
