namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class MacroShowEffectEvent : AEvent<Evt_MacroShowEffect>
	{
		protected override void Run(Scene scene, Evt_MacroShowEffect evt)
		{
			AT_PlayEffectHandler.Play((AT_PlayEffect)(new AT_PlayEffect
			{
				res = evt.res,
				mode = (AT_PlayEffect.EEffectPosMode)evt.mode,
				pointID = evt.pointID,
				follow = evt.follow
			}), (evt.UnitId));
		}
	}
}
