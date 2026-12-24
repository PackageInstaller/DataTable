namespace VGame.Mono.Graphics
{
	[RequireComponent(typeof(Renderer))]
	public class EffectLayerController : MonoBehaviour
	{
		[Header("渲染层级设置")]
		[Tooltip("指定排序层名称（需在Project Settings中提前创建）")]
		public string sortingLayerName = "Default";

		[Tooltip("排序层内的优先级（值越大越在前面）")]
		public int sortingOrder;

		private Renderer targetRenderer;

		private Material[] sourceSharedMaterials;

		private Material[] runtimeMaterialInstances;

		private unsafe bool IsPlayingSceneInstance
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Application.IsPlaying((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					case 1:
						return (byte)(0) != 0;
					}
					UnityEngine.SceneManagement.Scene scene = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).scene;
					num = (((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->IsValid() ? 2 : 1);
				}
			}
		}

		private void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.LogError(("物体 " + ((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name + " 上没有Renderer组件，无法控制渲染层级！"), (UnityEngine.Object)(this));
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				}
				targetRenderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			((EffectLayerController)(this)).ApplySortingSettings();
		}

		private void OnValidate()
		{
						goto __obf_state_253_default;
			__obf_state_253_default:
				if (!((EffectLayerController)(this)).IsPlayingSceneInstance)
				{
					return;
				}
				goto __obf_state_253_2;
			__obf_state_253_2:
				if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_253_0;
				}
				goto IL_0066;
			__obf_state_253_0:
				targetRenderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				goto IL_0066;
			__obf_state_253_1:
				{
					((EffectLayerController)(this)).ApplySortingSettings();
					return;
				}
			IL_0066:
				goto __obf_state_253_1;


		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EffectLayerController)(this)).ReleaseRuntimeMaterialInstances();
					return;
				}
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					((EffectLayerController)(this)).ReleaseRuntimeMaterialInstances();
					return;
				}
				num = 1;
			}
		}

		public void ApplySortingSettings()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((EffectLayerController)(this)).IsPlayingSceneInstance)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					UnityEngine.Debug.LogWarning(("排序层 '" + sortingLayerName + "' 不存在，请在Project Settings > Tags and Layers中创建！"), (UnityEngine.Object)(this));
					return;
				case 3:
					num = ((!((EffectLayerController)(this)).IsSortingLayerExist((string)(sortingLayerName))) ? 4 : 2);
					break;
				case 2:
					((Renderer)(targetRenderer)).sortingLayerName = (string)(sortingLayerName);
					((Renderer)(targetRenderer)).sortingOrder = (sortingOrder);
					((EffectLayerController)(this)).ApplyRuntimeQueueOffset();
					return;
				}
			}
		}

		private void ApplyRuntimeQueueOffset()
		{
			int num = 15;
			int num4 = default;
			int num3 = default;
			Material material4 = default;
			Material material3 = default;
			Material material2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((sortingOrder != 0) ? 10 : 4);
					break;
				case 6:
					num4 += 1;
					goto IL_01bf;
				case 8:
					((EffectLayerController)(this)).ReleaseRuntimeMaterialInstances();
					goto IL_0115;
				case 9:
					if (num4 >= runtimeMaterialInstances.Length)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					num3 += 1;
					goto IL_00b7;
				case 13:
					num = ((num3 < sourceSharedMaterials.Length) ? 16 : 12);
					break;
				case 0:
					if (!((EffectLayerController)(this)).RendererUsesRuntimeMaterialInstances())
					{
						num = 8;
						break;
					}
					goto IL_0115;
				case 11:
					num4 = 0;
					goto IL_01bf;
				case 4:
					((EffectLayerController)(this)).ReleaseRuntimeMaterialInstances();
					return;
				case 1:
					material4 = sourceSharedMaterials[num4];
					material3 = runtimeMaterialInstances[num4];
					if ((UnityEngine.Object)(material4) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_01e6;
				case 7:
					sourceSharedMaterials = ((Renderer)(targetRenderer)).sharedMaterials;
					runtimeMaterialInstances = new Material[sourceSharedMaterials.Length];
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b7;
				case 12:
					((Renderer)(targetRenderer)).sharedMaterials = (runtimeMaterialInstances);
					goto IL_007b;
				case 14:
					if ((UnityEngine.Object)(material3) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01e6;
				case 16:
					material2 = sourceSharedMaterials[num3];
					if ((UnityEngine.Object)(material2) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0273;
				case 3:
					((Material)(material3)).renderQueue = (((Material)(material4)).renderQueue + sortingOrder);
					goto IL_01e6;
				case 10:
					if (runtimeMaterialInstances != null)
					{
						num = 0;
						break;
					}
					goto IL_0115;
				case 17:
					if (runtimeMaterialInstances == null)
					{
						num = 7;
						break;
					}
					goto IL_007b;
				case 2:
					{
						Material[] array = runtimeMaterialInstances;
						int num2 = num3;
						Material material = new Material(material2);
						((UnityEngine.Object)(material)).hideFlags = (HideFlags)(52);
						array[num2] = material;
						goto IL_0273;
					}
					IL_00b7:
					num = 13;
					break;
					IL_0273:
					num = 5;
					break;
					IL_007b:
					num = 11;
					break;
					IL_01e6:
					num = 6;
					break;
					IL_0115:
					num = 17;
					break;
					IL_01bf:
					num = 9;
					break;
				}
			}
		}

		private bool RendererUsesRuntimeMaterialInstances()
		{
			int num = 8;
			int num2 = default;
			Material[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= array.Length) ? 3 : 6);
					break;
				case 2:
					num2 += 1;
					goto IL_00b7;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					array = ((Renderer)(targetRenderer)).sharedMaterials;
					num = ((array.Length == runtimeMaterialInstances.Length) ? 10 : 5);
					break;
				default:
					if (!(UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_011b;
				case 10:
					num2 = 0;
					goto IL_00b7;
				case 1:
					if (runtimeMaterialInstances != null)
					{
						num = 9;
						break;
					}
					goto IL_011b;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((!(UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(runtimeMaterialInstances[num2])) ? 2 : 0);
					break;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_011b:
					num = 7;
					break;
					IL_00b7:
					num = 4;
					break;
				}
			}
		}

		private void ReleaseRuntimeMaterialInstances()
		{
			int num = 3;
			int num3 = default;
			Material[] array = default;
			int num2 = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00e1;
				case 13:
					if ((UnityEngine.Object)(runtimeMaterialInstances[num3]) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01b8;
				case 4:
					if ((UnityEngine.Object)(targetRenderer) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0222;
				case 10:
					num = ((num3 >= runtimeMaterialInstances.Length) ? 11 : 13);
					break;
				case 9:
					array[num2] = sourceSharedMaterials[num2];
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_022e;
				case 0:
					if ((UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(runtimeMaterialInstances[num2]))
					{
						num = 9;
						break;
					}
					goto IL_022e;
				case 8:
					if (num2 < num4)
					{
						num = 0;
						break;
					}
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_0222;
				default:
					if (runtimeMaterialInstances == null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					array = ((Renderer)(targetRenderer)).sharedMaterials;
					flag = (byte)(0) != 0;
					num4 = Mathf.Min((array.Length), (runtimeMaterialInstances.Length));
					num2 = 0;
					goto IL_0187;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(runtimeMaterialInstances[num3]));
					goto IL_01b8;
				case 7:
					num3 = 0;
					goto IL_00e1;
				case 6:
					((Renderer)(targetRenderer)).sharedMaterials = (array);
					goto IL_0222;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0187;
				case 11:
					{
						sourceSharedMaterials = null;
						runtimeMaterialInstances = null;
						return;
					}
					IL_0187:
					num = 8;
					break;
					IL_01b8:
					num = 12;
					break;
					IL_0222:
					num = 7;
					break;
					IL_022e:
					num = 1;
					break;
					IL_00e1:
					num = 10;
					break;
				}
			}
		}

		private unsafe bool IsSortingLayerExist(string layerName)
		{
			int num = 2;
			int num2 = default;
			SortingLayer[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a6;
				case 5:
				{
					SortingLayer sortingLayer = array[num2];
					num = ((((SortingLayer*)((nint)(&sortingLayer)))->name == layerName) ? 0 : 1);
					break;
				}
				default:
					array = SortingLayer.layers;
					num2 = 0;
					goto IL_00a6;
				case 3:
					num = ((num2 >= array.Length) ? 4 : 5);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00a6:
					num = 3;
					break;
				}
			}
		}
	}
}
