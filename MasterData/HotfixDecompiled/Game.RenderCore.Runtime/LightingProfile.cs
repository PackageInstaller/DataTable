[CreateAssetMenu(fileName = "NewLightingProfile", menuName = "Lighting/LightingProfile")]
public class LightingProfile : ScriptableObject
{
	[SerializeField]
	public VGameSceneLightmapData m_LightmapData;

	[Tooltip("反射探针数据")]
	[SerializeField]
	public List<StoragedReflectProbeInfo> m_ReflectProbeInfo = new List<StoragedReflectProbeInfo>();

	[Tooltip("光照探针数据")]
	[SerializeField]
	public StoragedLightProbeInfo m_StoragedLightProbes;

	[Tooltip("灯光烘焙输出数据")]
	[SerializeField]
	public List<StoragedLightBakingOutputInfo> m_LightBakingOutputInfo = new List<StoragedLightBakingOutputInfo>();

	[Tooltip("该变体需要激活的节点路径")]
	public List<string> ActiveObjects = new List<string>();

	[Tooltip("该变体需要关闭的节点路径")]
	public List<string> InactiveObjects = new List<string>();
}
