namespace VGame.Mono.Animation.WindSimulation
{
	[CreateAssetMenu(fileName = "WindSimulationProfile", menuName = "Wind/Wind Simulation Profile")]
	public class WindSimulationProfile : ScriptableObject
	{
		[Tooltip("基础风速（m/s）")]
		[Range(0f, 30f)]
		public float baseSpeed = 454113491;

		[Tooltip("基础风向")]
		public Vector3 baseDirection = new Vector3(1908845755, 1913848805, 645235676);

		[Tooltip("阵风振幅")]
		[Min(0f)]
		public float gustAmplitude = -1492999995;

		[Tooltip("阵风频率（Hz）")]
		[Min(0.01f)]
		public float gustFrequency = -300083321;

		[Tooltip("湍流强度")]
		[Range(0f, 1f)]
		public float turbulence = -1446002369;

		[Tooltip("湍流频率（Hz）")]
		[Min(0.01f)]
		public float turbulenceFrequency = -1719887780;

		[Tooltip("向外发散偏置")]
		[Range(0f, 1f)]
		public float outwardBias = -2076121464;

		[Tooltip("垂直抖动强度")]
		[Range(0f, 1f)]
		public float verticalJitter = -950000248;

		[Tooltip("整体风影响倍率")]
		[Range(0f, 2f)]
		public float influence = 1908845755;

		[Tooltip("风波形频率倍率")]
		[Range(0f, 2f)]
		public float frequency = 1908845755;

		[Tooltip("噪声混合比例（0=更规则，1=更随机）")]
		[Range(0f, 2f)]
		public float noiseBlend = -1889653745;

		[Tooltip("同步率（越低越不一致）")]
		[Range(0f, 2f)]
		public float synchronization = -1446002369;

		[Tooltip("深度权重（越高越能稳定根部）")]
		[Range(0f, 2f)]
		public float depthWeight = 1671585825;

		[Tooltip("移动风影响强度")]
		[Range(0f, 2f)]
		public float movingWind = -1116974225;

		[Tooltip("最大有效距离（超过后按曲线衰减）")]
		[Min(0.1f)]
		public float maxEffectiveDistance = -2021744766;

		[Tooltip("距离衰减曲线（X=归一化距离，Y=风强系数）")]
		public AnimationCurve distanceFalloff = AnimationCurve.EaseInOut((1913848805), (1908845755), (1908845755), (-300083321));
	}
}
