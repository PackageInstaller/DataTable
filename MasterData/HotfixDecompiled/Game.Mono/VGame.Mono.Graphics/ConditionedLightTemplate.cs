namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class ConditionedLightTemplate
	{
		public EWeatherType WeatherType = (EWeatherType)ExprUtility.Xor((-2097817526), (-2097817525));

		public EScheduleMomentType ScheduleMomentType;

		public int LightTemplateID;

		[Tooltip("角色光照模板资产。运行时直接读取该引用，确保依赖跟随站位模板打包。")]
		public CharacterLightData CharacterLightData;
	}
}
