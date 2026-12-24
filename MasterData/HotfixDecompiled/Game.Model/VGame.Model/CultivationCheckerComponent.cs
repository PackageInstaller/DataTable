namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationCheckerComponent : Entity, IAwake, IReset
	{
		public Dictionary<int, ICultivationCharacterPropertyChecker> CharacterCheckers;

		public Dictionary<int, ICultivationTeamPropertyChecker> TeamCheckers;
	}
}
