[CreateAssetMenu(menuName = "ShaderKit/Create Shader Config")]
public class ShaderConfigSetting : ScriptableObject
{
	[Space]
	[Header("要扫描材质球的文件夹")]
	public List<string> sceneFolder;

	public List<string> characterFolder;

	public List<string> effectFolder;

	public List<string> uiFolder;

	public List<string> dynamicMatFolder;

	[Space]
	[Header("预加载 Shader 列表")]
	public List<Shader> uiShaders;

	public List<Shader> effectShaders;

	public List<Shader> characterShaders;

	public List<Shader> sceneShaders;

	public List<Shader> collectShadersWithoutMaterial;

	[Space]
	[Header("额外补充的 svc")]
	public List<ShaderVariantCollection> svcList_xuzhang;

	public List<ShaderVariantCollection> svcList_extends;

	[Space]
	[Space]
	[Header("要扫描的Prefab路径（用于收集 以prefab 为单位的预热数据）")]
	public List<string> prefabFolder;

	[Space]
	[Header("Shader 变体剔除规则 ： 只有在合规目录下的prefab 引用的材质才会被收集")]
	public List<string> prefabScanRoots = new List<string> { "Assets/Bundles", "Assets/Resources" };

	[Space]
	[Header("Build-Time Shader Variant Collector")]
	public bool enableBuildTimeSVC = true;
}
