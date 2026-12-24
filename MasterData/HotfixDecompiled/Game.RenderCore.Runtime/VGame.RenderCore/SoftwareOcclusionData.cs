namespace VGame.RenderCore
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(VGameScene))]
	public sealed class SoftwareOcclusionData : MonoBehaviour
	{
		[SerializeField]
		[FormerlySerializedAs("_data")]
		private SoftwareOcclusionOccluderDataAsset _occluderDataAsset;

		[SerializeField]
		private GameObject[] _occluderObjects = Array.Empty<GameObject>();

		[SerializeField]
		[FormerlySerializedAs("_rendererTargets")]
		private SoftwareOcclusionRendererOccludeeRecord[] _rendererOccludees = Array.Empty<SoftwareOcclusionRendererOccludeeRecord>();

		[SerializeField]
		private bool _enableOcclusionCulling = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		private bool _cullOrdinaryRenderers = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		[Min(1f)]
		private int _maxOccluders = 150;

		[SerializeField]
		[Min(1f)]
		private int _maxOccluderTriangles = 0x653AC683 ^ 1698359395;

		[SerializeField]
		[Min(0f)]
		private float _maxOccluderDistance = 1376606268;

		[SerializeField]
		[Min(0f)]
		private float _minOccluderScreenRadius = 755033775;

		[SerializeField]
		[Tooltip("Occludee 查询形状。Screen Rectangle 保留原算法；Convex Hull 使用世界 AABB 八角投影的精确二维凸包。")]
		private SoftwareOcclusionOccludeeQueryMode _occludeeQueryMode;

		[SerializeField]
		[Range(0f, 4f)]
		[FormerlySerializedAs("_boundsExpandPixels")]
		private int _occludeeBoundsExpandPixels;

		[SerializeField]
		[Tooltip("历史失效时同步完成当前帧任务，保证相机移动时仍有正确遮挡结果。")]
		private bool _synchronousFallbackWhenHistoryInvalid = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private VGameScene _vGameScene;

		private bool _isOccluderDataValid;

		[SerializeField]
		[HideInInspector]
		private int _bakedContentRevision;

		public SoftwareOcclusionOccluderDataAsset OccluderDataAsset => _occluderDataAsset;

		public GameObject[] OccluderObjects => _occluderObjects;

		public SoftwareOcclusionRendererOccludeeRecord[] RendererOccludees => _rendererOccludees;

		public int BakedContentRevision => _bakedContentRevision;

		public bool CullOrdinaryRenderers => _cullOrdinaryRenderers;

		public int MaxOccluders => _maxOccluders;

		public int MaxOccluderTriangles => _maxOccluderTriangles;

		public float MaxOccluderDistance => _maxOccluderDistance;

		public float MinOccluderScreenRadius => _minOccluderScreenRadius;

		public SoftwareOcclusionOccludeeQueryMode OccludeeQueryMode
		{
			get
			{
				return _occludeeQueryMode;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (_occludeeQueryMode == value)
						{
							return;
						}
						break;
					case 1:
						_occludeeQueryMode = value;
						if (Application.isPlaying)
						{
							SoftwareOcclusionManager.Invalidate();
						}
						return;
					}
					num = 1;
				}
			}
		}

		public int OccludeeBoundsExpandPixels => _occludeeBoundsExpandPixels;

		public bool SynchronousFallbackWhenHistoryInvalid
		{
			get
			{
				return _synchronousFallbackWhenHistoryInvalid;
			}
			set
			{
				_synchronousFallbackWhenHistoryInvalid = value;
			}
		}

		public bool IsReady
		{
			get
			{
								goto __obf_state_80_default;
				__obf_state_80_2:
					if (_enableOcclusionCulling)
					{
						goto __obf_state_80_1;
					}
					goto IL_0077;
				__obf_state_80_default:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						goto __obf_state_80_2;
					}
					goto IL_0077;
				__obf_state_80_1:
					if ((UnityEngine.Object)(_occluderDataAsset) != (UnityEngine.Object)(null))
					{
						goto __obf_state_80_0;
					}
					goto IL_0077;
				__obf_state_80_0:
					return _isOccluderDataValid;
				__obf_state_80_3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0077:
					goto __obf_state_80_3;


			}
		}

		internal StaticInstanceManager GetStaticInstanceManager()
		{
						goto __obf_state_81_default;
			__obf_state_81_2:
				if ((UnityEngine.Object)(_vGameScene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_81_3;
				}
				return null;
			__obf_state_81_default:
				if ((UnityEngine.Object)(_vGameScene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_81_1;
				}
				goto IL_001e;
			__obf_state_81_1:
				_vGameScene = ((UnityEngine.Component)(this)).GetComponent<VGameScene>();
				goto IL_001e;
			__obf_state_81_3:
				{
					return ((VGameScene)(_vGameScene)).GetStaticInstanceManager();
				}
			IL_001e:
				goto __obf_state_81_2;


		}

		internal void RefreshRuntimeState()
		{
			int num = 1;
			SoftwareOcclusionData softwareOcclusionData3 = default;
			SoftwareOcclusionData softwareOcclusionData = default;
			int isOccluderDataValid = default;
			while (true)
			{
				SoftwareOcclusionData softwareOcclusionData2;
				int num2;
				switch (num)
				{
				case 3:
					softwareOcclusionData2 = softwareOcclusionData3;
					num2 = (((SoftwareOcclusionOccluderDataAsset)(_occluderDataAsset)).IsValid ? 1 : 0);
					goto IL_007f;
				case 0:
					softwareOcclusionData2 = softwareOcclusionData3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007f;
				case 2:
					{
						softwareOcclusionData._isOccluderDataValid = (byte)isOccluderDataValid != 0;
						return;
					}
					IL_007f:
					isOccluderDataValid = num2;
					softwareOcclusionData = softwareOcclusionData2;
					num = 2;
					continue;
				}
				_vGameScene = null;
				if ((UnityEngine.Object)(_occluderDataAsset) != (UnityEngine.Object)(null))
				{
					softwareOcclusionData3 = this;
					num = 3;
				}
				else
				{
					softwareOcclusionData3 = this;
					num = 0;
				}
			}
		}

		private void OnEnable()
		{
			((SoftwareOcclusionData)(this)).RefreshRuntimeState();
			((SoftwareOcclusionData)(this)).UpdateManagerRegistration();
		}

		private void OnDisable()
		{
			SoftwareOcclusionManager.Unregister((SoftwareOcclusionData)(this));
		}

		private void UpdateManagerRegistration()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					SoftwareOcclusionManager.Register((SoftwareOcclusionData)(this));
					return;
				case 3:
					num = ((!((SoftwareOcclusionData)(this)).IsReady) ? 1 : 2);
					continue;
				case 1:
					SoftwareOcclusionManager.Unregister((SoftwareOcclusionData)(this));
					return;
				}
				if (Application.isPlaying)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
