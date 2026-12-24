namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class CharacterMaterialComponent : Entity, IAwake, IDestroy
	{
		public bool b2PColor;
	}
}
