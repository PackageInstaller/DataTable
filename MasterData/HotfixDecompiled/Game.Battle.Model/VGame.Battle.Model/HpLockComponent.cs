namespace VGame.Battle.Model
{
	public class HpLockComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public readonly List<HpLockEffect> Effects = new List<HpLockEffect>();

		public int NextId;
	}
}
