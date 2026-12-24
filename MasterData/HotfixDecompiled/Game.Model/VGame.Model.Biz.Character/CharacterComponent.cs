namespace VGame.Model.Biz.Character
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Character)]
	public class CharacterComponent : Entity, IAwake, IReset
	{
		public const string Module = "Character";

		public List<IPCharacterData> IPCharacters;

		public int LastUnlockPeriodCycle;
	}
}
