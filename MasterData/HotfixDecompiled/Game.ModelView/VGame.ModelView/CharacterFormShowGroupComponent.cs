namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class CharacterFormShowGroupComponent : Entity, IAwake, IDestroy
	{
		public CharacterFormShowGroup ShowGroup { get; set; }

		public int FormState { get; set; }
	}
}
