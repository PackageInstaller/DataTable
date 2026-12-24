namespace VGame.Mono.Graphics
{
	[Serializable]
	public class CharacterOutlineColorTemplateEntry : CharacterOutlineColorSlots
	{
		[Tooltip("拖入右侧 Renderer 框，保存相对角色根节点的路径，例如 Mesh_Lod0/Mesh_Body01。各 LOD 独立配置。")]
		public string meshName = string.Empty;
	}
}
