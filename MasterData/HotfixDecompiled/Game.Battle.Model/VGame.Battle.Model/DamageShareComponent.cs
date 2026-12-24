namespace VGame.Battle.Model
{
	public class DamageShareComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public readonly List<DamageShareEffect> Effects = new List<DamageShareEffect>();

		public int NextId;

		public int SettlingDepth;
	}
}
