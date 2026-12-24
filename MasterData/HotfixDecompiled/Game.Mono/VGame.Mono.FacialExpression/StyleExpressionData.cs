namespace VGame.Mono.FacialExpression
{
	[Serializable]
	public class StyleExpressionData
	{
		public bool enableDecal;

		public DecalSettings decal = new DecalSettings();

		public bool enableMaterial;

		public MaterialSettings material = new MaterialSettings();

		public bool enableEyeExpression;

		public EyeExpressionSettings eyeExpression = new EyeExpressionSettings();

		public bool enableEffect;

		public EffectSettings effect = new EffectSettings();
	}
}
