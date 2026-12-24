namespace VGame.Battle.Model
{
	public class SkillMgrComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public Dictionary<int, List<int>> SkillList = new Dictionary<int, List<int>>();

		public List<SkillLoadingInfo> LoadingSkillList = new List<SkillLoadingInfo>();
	}
}
