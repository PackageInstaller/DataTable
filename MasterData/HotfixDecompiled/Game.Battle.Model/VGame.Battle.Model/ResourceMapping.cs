namespace VGame.Battle.Model
{
	public static class ResourceMapping
	{
		public static CharacterResourceMapping characterRM;

		public static string CHARACTER_RESOURCE_MAPPING_PATH => PathUtil.GameCfgAppendExt((string)(GameCfgPath.Under((string)("ResourceMapping"), (string)("CharacterResourceMapping"))));
	}
}
