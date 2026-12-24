namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class EffectComponent : Entity, IAwake
	{
		public EffectInfo EffectInfo { get; set; }
	}
}
