namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class DefaultHurtEffectEvent : AEvent<Evt_DefaultHurtEffect>
	{
		private static AT_PlayEffect PlayMaterial = new AT_PlayEffect
		{
			mode = (AT_PlayEffect.EEffectPosMode)3,
			pos = TSVector.zero,
			rot = TSVector.zero,
			follow = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
			ignorePause = ((byte)(0) != 0)
		};

		private static AT_PlayEffect PlayEffect = new AT_PlayEffect
		{
			mode = (AT_PlayEffect.EEffectPosMode)(1),
			pointID = (1),
			pos = TSVector.zero,
			rot = TSVector.zero,
			follow = ((byte)(1) != 0),
			ignorePause = ((byte)(0) != 0)
		};

		protected override void Run(Scene scene, Evt_DefaultHurtEffect evt)
		{
			PlayMaterial.res = evt.material;
			AT_PlayEffectHandler.Play((AT_PlayEffect)(PlayMaterial), (evt.UnitId));
			PlayEffect.res = evt.effect;
			AT_PlayEffectHandler.Play((AT_PlayEffect)(PlayEffect), (evt.UnitId));
		}
	}
}
