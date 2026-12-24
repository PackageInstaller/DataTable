namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class AnchorLineComponent : Entity, IAwake, IDestroy
	{
		public bool bSetAnchorLineMaxDis;

		public float AnchorLineMaxDis;
	}
}
