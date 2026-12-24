namespace VGame.Mono.Graphics
{
	[Serializable]
	public class CharacterRimLightDirEntry
	{
		[Tooltip("Assets/Bundles/Characters 下的角色 prefab 名，按完整名称匹配。同一角色的文戏、主界面专用、皮肤模型是不同的 prefab，需要分别添加。")]
		public List<string> Characters = new List<string>();

		public CharacterLightVector3 RimLightDir;

		public CharacterLightVector3 HairRimLightDir;
	}
}
