namespace VGame.RenderCore
{
	[ExecuteAlways]
	[ExecuteInEditMode]
	public class VGameScene : MonoBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<IVGameSceneComponent> <>9__14_0;

			internal int <Regist>b__14_0(IVGameSceneComponent x, IVGameSceneComponent y)
			{
				return ((IVGameSceneComponent)(x)).ComponentType - ((IVGameSceneComponent)(y)).ComponentType;
			}
		}

		[SerializeField]
		private VGameSceneLightingData _lightingData = new VGameSceneLightingData();

		private List<IVGameSceneComponent> _sceneComponents = new List<IVGameSceneComponent>();

		private bool _dirty;

		private StaticInstanceManager _instanceManager;

		private SoftwareOcclusionData _softwareOcclusionData;

		private void Start()
		{
			_instanceManager = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInChildren<StaticInstanceManager>((((byte)(1))) != 0);
		}

		private void Update()
		{
			int num = 2;
			StaticInstanceManager staticInstanceManager = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					SoftwareOcclusionManager.Invalidate();
					goto IL_006e;
				case 1:
				{
					_dirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					VGameSceneLightingSettings.SetLightingSettings((VGameSceneLightingData)(_lightingData));
					((VGameScene)(this)).ApplyComponents();
					StaticInstanceManager instanceManager = _instanceManager;
					if ((object)instanceManager == null)
					{
						staticInstanceManager = instanceManager;
						num = 3;
					}
					else
					{
						staticInstanceManager = instanceManager;
						num = 0;
					}
					break;
				}
				default:
					if (_dirty)
					{
						num = 1;
						break;
					}
					goto IL_006e;
				case 0:
					((StaticInstanceManager)(staticInstanceManager)).InitGroup();
					goto case 3;
				case 4:
					{
						VGameSceneLightingSettings.Update();
						return;
					}
					IL_006e:
					num = 4;
					break;
				}
			}
		}

		private void OnEnable()
		{
			((VGameScene)(this)).CheckStaticInstance();
			((VGameSceneManager)(VGameSceneManager.Instance)).RegistScene((VGameScene)(this));
		}

		private void OnDisable()
		{
			((VGameSceneManager)(VGameSceneManager.Instance)).UnRegistScene((VGameScene)(this));
		}

		internal void Enable()
		{
						goto __obf_state_82_default;
			__obf_state_82_1:
				{
					ReadOnlySpan<VGameObjectLightmapData> readOnlySpan = ((VGameSceneLightmapData)(_lightingData.SceneLightmapData)).GetObjectLightmapDatas();
					((StaticInstanceManager)(_instanceManager)).UpdateLightmap((readOnlySpan));
					return;
				}
			__obf_state_82_3:
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_00c6;
			__obf_state_82_default:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
				{
					goto __obf_state_82_3;
				}
				goto IL_00c6;
			__obf_state_82_0:
				{
					VGameSceneLightingSettings.SetLightingSettings((VGameSceneLightingData)(_lightingData));
					if ((UnityEngine.Object)(_instanceManager) != (UnityEngine.Object)(null))
					{
						goto __obf_state_82_1;
					}
					return;
				}
			IL_00c6:
				goto __obf_state_82_0;


		}

		private void ApplyComponents()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 3:
					if (num2 < _sceneComponents.Count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num2 = 0;
					break;
				case 0:
					((IVGameSceneComponent)(_sceneComponents[num2])).Apply();
					goto IL_0043;
				case 2:
					{
						if (_sceneComponents[num2] != null)
						{
							num = 0;
							continue;
						}
						goto IL_0043;
					}
					IL_0043:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		internal void Disable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SwitchLightingSettings(LightingProfile lightingProfile = null, RenderEnvironmentProfile environmentProfile = null)
		{
			int num = 6;
			IVGameSceneComponent iVGameSceneComponent = default;
			IVGameSceneComponent iVGameSceneComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(environmentProfile) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					((PrefabLightmapData)(iVGameSceneComponent as PrefabLightmapData)).SetProfile((LightingProfile)(lightingProfile));
					if ((UnityEngine.Object)(_instanceManager) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0072;
				case 0:
					iVGameSceneComponent2 = ((VGameScene)(this)).GetComponent((EVGameSceneComponentType)(5));
					if (iVGameSceneComponent2 != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					_dirty = (byte)(1) != 0;
					break;
				case 3:
					((RenderEnvironmentManager)(iVGameSceneComponent2 as RenderEnvironmentManager)).SetProfile((RenderEnvironmentProfile)(environmentProfile), (((byte)(1))) != 0);
					_dirty = (byte)(1) != 0;
					return;
				default:
					if ((UnityEngine.Object)(lightingProfile) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					break;
				case 4:
				{
					ReadOnlySpan<VGameObjectLightmapData> readOnlySpan = ((VGameSceneLightmapData)(lightingProfile.m_LightmapData)).GetObjectLightmapDatas();
					((StaticInstanceManager)(_instanceManager)).UpdateLightmap((readOnlySpan));
					goto IL_0072;
				}
				case 7:
					{
						iVGameSceneComponent = ((VGameScene)(this)).GetComponent((EVGameSceneComponentType)(4));
						if (iVGameSceneComponent != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0072:
					num = 5;
					continue;
				}
				num = 1;
			}
		}

		public IVGameSceneComponent GetComponent(EVGameSceneComponentType type)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 < _sceneComponents.Count)
					{
						num = 2;
						break;
					}
					return null;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0070;
				case 3:
					return _sceneComponents[num2];
				case 2:
					num = ((((IVGameSceneComponent)(_sceneComponents[num2])).ComponentType != type) ? 0 : 3);
					break;
				default:
					{
						num2 = 0;
						goto IL_0070;
					}
					IL_0070:
					num = 1;
					break;
				}
			}
		}

		private bool Regist(IVGameSceneComponent component)
		{
			int num = 2;
			List<IVGameSceneComponent> list = default;
			Comparison<IVGameSceneComponent> comparison = default;
			while (true)
			{
				List<IVGameSceneComponent> list2;
				Comparison<IVGameSceneComponent> comparison2;
				switch (num)
				{
				case 1:
					list2 = list;
					comparison2 = (<>c.<>9__14_0 = (IVGameSceneComponent x, IVGameSceneComponent y) => ((IVGameSceneComponent)(x)).ComponentType - ((IVGameSceneComponent)(y)).ComponentType);
					goto IL_009d;
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((!_sceneComponents.Contains(component)) ? 3 : 0);
					break;
				case 3:
					_sceneComponents.Add(component);
					list2 = _sceneComponents;
					comparison2 = <>c.<>9__14_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_009d;
				case 4:
					{
						list.Sort(comparison);
						_dirty = (byte)(1) != 0;
						return (byte)(1) != 0;
					}
					IL_009d:
					comparison = comparison2;
					list = list2;
					num = 4;
					break;
				}
			}
		}

		private void UnRegist(IVGameSceneComponent component)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					_dirty = (byte)(1) != 0;
					return;
				}
				if (_sceneComponents.Remove(component))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static bool RegistComponent(IVGameSceneComponent component)
		{
			int num = 1;
			VGameScene vGameScene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					vGameScene = ((VGameSceneManager)(VGameSceneManager.Instance)).GetCurrentScene();
					num = ((UnityEngine.Object)(vGameScene) == (UnityEngine.Object)(null) ? 4 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((UnityEngine.Object)((MonoBehaviour)component) == (UnityEngine.Object)(null) ? 3 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return ((VGameScene)(vGameScene)).Regist((IVGameSceneComponent)(component));
				}
			}
		}

		public static void UnRegistComponent(IVGameSceneComponent component)
		{
			VGameScene vGameScene = default;
						goto __obf_state_83_default;
			__obf_state_83_0:
				vGameScene = ((VGameSceneManager)(VGameSceneManager.Instance)).GetCurrentScene();
				if ((UnityEngine.Object)(vGameScene) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_83_2;
			__obf_state_83_default:
				if ((UnityEngine.Object)((MonoBehaviour)component) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_83_0;
			__obf_state_83_2:
				((VGameScene)(vGameScene)).UnRegist((IVGameSceneComponent)(component));
				return;


		}

		internal StaticInstanceManager GetStaticInstanceManager()
		{
			((VGameScene)(this)).CheckStaticInstance();
			return _instanceManager;
		}

		internal SoftwareOcclusionData GetSoftwareOcclusionData()
		{
						goto __obf_state_84_default;
			__obf_state_84_default:
				if ((UnityEngine.Object)(_softwareOcclusionData) == (UnityEngine.Object)(null))
				{
					goto __obf_state_84_0;
				}
				goto IL_001a;
			__obf_state_84_0:
				_softwareOcclusionData = ((UnityEngine.Component)(this)).GetComponent<SoftwareOcclusionData>();
				goto IL_001a;
			__obf_state_84_1:
				{
					return _softwareOcclusionData;
				}
			IL_001a:
				goto __obf_state_84_1;


		}

		private void CheckStaticInstance()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_instanceManager) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					_instanceManager = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInChildren<StaticInstanceManager>((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
