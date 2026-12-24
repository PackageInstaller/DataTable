namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class ActivationNodeMarker : Marker, INotification
	{
		[Tooltip("激活的Renderer路径列表（相对于Mesh_lod0的路径）")]
		public List<string> rendererPaths = new List<string>();

		[Tooltip("是否在该时间点失活其他未选中的节点")]
		public bool deactivateOtherNodes = (byte)(1) != 0;

		[NonSerialized]
		public List<Renderer> activeRenderers = new List<Renderer>();

		public PropertyName id => new PropertyName("ActivationNodeMarker");
	}
}
