namespace Extends.PerObjectShadow.Runtime.Scripts
{
	[ExecuteAlways]
	public class PerObjectShadow : MonoBehaviour
	{
		public bool showGizmos;

		[Header("PerObjectShadow")]
		[Tooltip("有角色控制器时由 CharMaterialController 覆盖；没有控制器的场景物体默认按小物体处理。")]
		public bool littleSceneItem = (byte)(1) != 0;

		[SerializeField]
		[Tooltip("开启后使用下方手动主光方向；关闭时使用 PerObjectShadowFeature 的默认/场景主光方向。")]
		public bool useMaterialLightShadow;

		[SerializeField]
		[Tooltip("手动主光方向的欧拉角，开启 useMaterialLightShadow 后生效。")]
		public Vector3 mainLightDir = new Vector3(-1668732347, 589906847, 1913848805);

		public Func<Renderer[]> GetRenderersCallback;

		private void OnEnable()
		{
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).AddPerObjectShadow((PerObjectShadow)(this));
		}

		private void OnDisable()
		{
			PerObjectShadowMgr.Unregister((PerObjectShadow)(this));
		}

		private void OnDestroy()
		{
			PerObjectShadowMgr.Unregister((PerObjectShadow)(this));
		}

		public static void SetRenderer(PerObjectShadow shadow, Renderer[] renderers)
		{
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).SetPerObjectShadow((PerObjectShadow)(shadow), (renderers));
		}

		public static void SetSceneShadowCasterEnabled(Material material, bool enabled)
		{
						goto __obf_state_79_default;
			__obf_state_79_3:
				if ((UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_79_2;
			__obf_state_79_default:
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_79_3;
			__obf_state_79_2:
				if (((Material)(material)).FindPass((string)("ShadowCaster")) < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_79_1;
			__obf_state_79_1:
				((Material)(material)).SetShaderPassEnabled((string)("ShadowCaster"), ((enabled ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void SetMainLightDirection(Vector3 direction)
		{
			useMaterialLightShadow = (byte)(1) != 0;
			mainLightDir = direction;
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).SetRoleLightSettings((PerObjectShadow)(this), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (direction));
		}

		public void UseSceneMainLightDirection()
		{
			useMaterialLightShadow = (byte)(0) != 0;
			((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).SetRoleLightSettings((PerObjectShadow)(this), (((byte)(0))) != 0, (mainLightDir));
		}

		private void OnValidate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						break;
					}
					return;
				case 0:
					((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).SetRoleLightSettings((PerObjectShadow)(this), ((useMaterialLightShadow ? ((byte)1) : ((byte)0))) != 0, (mainLightDir));
					return;
				}
				num = 0;
			}
		}
	}
}
