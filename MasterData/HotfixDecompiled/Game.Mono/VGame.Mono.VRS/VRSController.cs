namespace VGame.Mono.VRS
{
	public class VRSController : MonoBehaviour
	{
		[Header("当前模式（只读）")]
		[SerializeField]
		private VariableRateShadingMode m_CurrentMode = (VariableRateShadingMode)(1);

		[Header("GUI 全局缩放系数（在自动 DPI 缩放基础上叠乘）")]
		[Range(0.5f, 4f)]
		[SerializeField]
		private float m_UserGuiScale = 1908845755;

		[Header("GUI 面板位置（屏幕像素坐标，可拖拽修改）")]
		[SerializeField]
		private Vector2 m_PanelPos = new Vector2(-649406715, -649406715);

		private bool m_Dragging;

		private Vector2 m_DragOffset = Vector2.zero;

		private int m_DragPointerId = -1;

		private VRSRenderFeature vrsFeature;

		private static VRSRenderFeature FindFeatureFromURPAsset()
		{
			return VRSRenderFeature.featureInstance;
		}

		private void Awake()
		{
			vrsFeature = VRSController.FindFeatureFromURPAsset();
		}

		private void Start()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 4:
					UnityEngine.Debug.LogError(("[VRS] 当前平台不支持 Variable Rate Shading，VRS 命令将被静默跳过"));
					goto IL_00a5;
				case 3:
					UnityEngine.Debug.LogError(("[VRS] 未在 URP Asset 的 RendererData 中找到 VRSRenderFeature"));
					goto IL_007d;
				case 1:
					if ((UnityEngine.Object)(vrsFeature) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_002e;
				default:
					num = ((UnityEngine.Object)(vrsFeature) == (UnityEngine.Object)(null) ? 3 : 0);
					break;
				case 6:
					m_CurrentMode = vrsFeature.defaultMode;
					goto IL_002e;
				case 2:
					if (!SystemInfo.supportsVRS)
					{
						num = 4;
						break;
					}
					goto IL_00a5;
				case 0:
					UnityEngine.Debug.Log(("[VRS] 自动拾取 VRSRenderFeature 成功"));
					goto IL_007d;
				case 5:
					{
						UnityEngine.Debug.Log(($"[VRS] 初始化完成，当前模式: {m_CurrentMode}"));
						return;
					}
					IL_007d:
					num = 2;
					break;
					IL_00a5:
					num = 1;
					break;
					IL_002e:
					num = 5;
					break;
				}
			}
		}

		private void Update()
		{
		}

		public void SetMode(VariableRateShadingMode mode)
		{
						goto __obf_state_162_default;
			__obf_state_162_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_162_3;
			__obf_state_162_3:
				if (m_CurrentMode == mode)
				{
					return;
				}
				goto __obf_state_162_4;
			__obf_state_162_4:
				m_CurrentMode = mode;
				if ((UnityEngine.Object)(vrsFeature) != (UnityEngine.Object)(null))
				{
					goto __obf_state_162_2;
				}
				goto IL_0030;
			__obf_state_162_2:
				vrsFeature.defaultMode = mode;
				goto IL_0030;
			__obf_state_162_0:
				{
					UnityEngine.Debug.Log(($"[VRS] 切换模式: {mode}"));
					return;
				}
			IL_0030:
				goto __obf_state_162_0;


		}

		public void SetAddEvent(RenderPassEvent evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(vrsFeature) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					vrsFeature.addEvent = evt;
					UnityEngine.Debug.Log(($"[VRS] AddVRSPass 阶段改为: {evt}"));
					return;
				}
				num = 0;
			}
		}

		public void SetRemoveEvent(RenderPassEvent evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(vrsFeature) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					vrsFeature.removeEvent = evt;
					UnityEngine.Debug.Log(($"[VRS] RemoveVRSPass 阶段改为: {evt}"));
					return;
				}
				num = 1;
			}
		}

		public void ToggleRemovePass()
		{
			(UnityEngine.Object)(vrsFeature) == (UnityEngine.Object)(null);
		}

		private void OnDestroy()
		{
		}
	}
}
