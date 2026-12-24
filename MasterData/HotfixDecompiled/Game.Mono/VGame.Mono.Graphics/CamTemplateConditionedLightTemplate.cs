namespace VGame.Mono.Graphics
{
	[Serializable]
	public sealed class CamTemplateConditionedLightTemplate
	{
		public int CamTemplateID;

		public int LightTemplateID;

		[Tooltip("默认角色光照模板资产。运行时直接读取该引用，确保依赖跟随站位模板打包。")]
		public CharacterLightData CharacterLightData;

		public List<ConditionedLightTemplate> ConditionedLightTemplates = new List<ConditionedLightTemplate>();
	}
}
