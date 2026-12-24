namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class CharacterCameraComponent : Entity, IAwake, IDestroy, ILateUpdate
	{
		public GameObject VCamsRoot;
	}
}
