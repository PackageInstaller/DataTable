namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct CharacterLightVFXData
	{
		public CharacterLightBool UseDissolveEffect;

		public CharacterLightDissolveEffectParams DissolveParams;

		public CharacterLightBool UseDitherEffect;

		public CharacterLightDitherEffectParams DitherParams;

		public CharacterLightBool UseFlowLightEffect;

		public CharacterLightFlowLightEffectParams FlowLightParams;

		public CharacterLightBool UseFresnelEffect;

		public CharacterLightFresnelEffectParams FresnelParams;

		public CharacterLightBool UseRampColorEffect;

		public CharacterLightRampColorEffectParams RampColorParams;

		public CharacterLightDissolveOverrideList DissolveOverrides;

		public CharacterLightDitherOverrideList DitherOverrides;

		public CharacterLightFlowLightOverrideList FlowLightOverrides;

		public CharacterLightFresnelOverrideList FresnelOverrides;

		public CharacterLightRampColorOverrideList RampColorOverrides;
	}
}
