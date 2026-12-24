namespace VGame.Mono.ModelFrameSequencePlayer
{
	[ExecuteInEditMode]
	public class ModelFrameSequencePlayer : MonoBehaviour
	{
		[Header("模型列表 (按播放顺序排列)")]
		public List<GameObject> models = new List<GameObject>();

		public List<GameObject> modelsLod1 = new List<GameObject>();

		[Header("播放参数")]
		public float frameInterval = -300083321;

		public int simultaneousCount = 2;

		public bool loop = (byte)(1) != 0;

		public bool pingPong;

		public bool playOnStart = (byte)(1) != 0;

		public bool hideOldestOnFirstFrame;

		[Header("材质配置 (按槽位顺序, [0]=最新出现, [1]=次新, 以此类推)")]
		public bool enableMaterialSwitch;

		public List<Material> slotMaterials = new List<Material>();

		public int materialIndex;

		[Header("调试信息 (只读)")]
		private int currentIndex;

		private bool isPlaying;

		private int direction = ExprUtility.Xor((-2097817526), (-2097817525));

		private float runtimeAccumulator;

		private int currentLod = -1;

		private List<GameObject> currentModels;

		private LODGroup lodGroup;

		private Renderer lod1ProbeRenderer;

		private bool lodProbeInited;

		private Renderer[][] modelRenderersLod0;

		private Renderer[][] modelRenderersLod1;

		private Material[][] originalMaterialsCacheLod0;

		private Material[][] originalMaterialsCacheLod1;

		private Renderer[][] modelRenderers;

		private Material[][] originalMaterialsCache;

		private int lastStartIndex = -1;

		private int lastWindowSize;

		private bool cacheBuilt;

		private bool lod1CacheBuilt;

		private Dictionary<Renderer, Material[]> matsBufCache;

		private Renderer[] currLodRenderersCache;

		private int lastModelsCount = -1;

		private int lastMaterialIndex = -1;

		private void Start()
		{
			((ModelFrameSequencePlayer)(this)).HideAll();
		}

		private void OnEnable()
		{
						goto __obf_state_163_default;
			__obf_state_163_default:
				((ModelFrameSequencePlayer)(this)).InitLodProbe();
				if (!cacheBuilt)
				{
					goto __obf_state_163_0;
				}
				goto IL_003b;
			__obf_state_163_1:
				currentLod = -1;
				((ModelFrameSequencePlayer)(this)).OnUpdateLod();
				if (playOnStart)
				{
					goto __obf_state_163_2;
				}
				return;
			__obf_state_163_0:
				((ModelFrameSequencePlayer)(this)).BuildCache();
				goto IL_003b;
			__obf_state_163_2:
				{
					((ModelFrameSequencePlayer)(this)).Play();
					return;
				}
			IL_003b:
				goto __obf_state_163_1;


		}

		private void OnDisable()
		{
			isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ModelFrameSequencePlayer)(this)).HideAll();
		}

		private void OnValidate()
		{
			int num = 2;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					num2 = num4;
					if (num2 == lastModelsCount)
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 0:
					if (materialIndex != lastMaterialIndex)
					{
						goto IL_0072;
					}
					return;
				case 3:
					num3 = 0;
					goto IL_00d8;
				default:
					num = ((models == null) ? 3 : 4);
					break;
				case 4:
					num3 = models.Count;
					goto IL_00d8;
				case 1:
					{
						cacheBuilt = (byte)(0) != 0;
						lod1CacheBuilt = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						lastModelsCount = num2;
						lastMaterialIndex = materialIndex;
						return;
					}
					IL_0072:
					num = 1;
					break;
					IL_00d8:
					num4 = num3;
					num = 5;
					break;
				}
			}
		}

		private void Update()
		{
			int num3 = default;
						goto __obf_state_164_default;
			__obf_state_164_2:
				((ModelFrameSequencePlayer)(this)).OnUpdateLod();
				runtimeAccumulator += Time.deltaTime;
				num3 = 8;
				goto IL_00a5;
			__obf_state_164_default:
				if (!isPlaying)
				{
					return;
				}
				goto __obf_state_164_0;
			__obf_state_164_3:
				if (runtimeAccumulator >= frameInterval)
				{
					goto __obf_state_164_5;
				}
				return;
			__obf_state_164_5:
				{
					int num2 = num3;
					num3 = num2 - ExprUtility.Xor((-2097817526), (-2097817525));
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_164_4;
				}
			__obf_state_164_0:
				if (Application.isPlaying)
				{
					goto __obf_state_164_2;
				}
				return;
			__obf_state_164_4:
				{
					runtimeAccumulator -= frameInterval;
					((ModelFrameSequencePlayer)(this)).AdvanceOneFrame();
					if (isPlaying)
					{
						goto IL_00a5;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_164_3;


		}

		public void Play()
		{
						goto __obf_state_165_default;
			__obf_state_165_0:
				runtimeAccumulator = 1913848805;
				return;
			__obf_state_165_3:
				if (!cacheBuilt)
				{
					goto __obf_state_165_2;
				}
				goto IL_005d;
			__obf_state_165_default:
				((ModelFrameSequencePlayer)(this)).Stop();
				if (!lodProbeInited)
				{
					goto __obf_state_165_5;
				}
				goto IL_0026;
			__obf_state_165_1:
				{
					int num2 = ((ModelFrameSequencePlayer)(this)).GetCurrentLodIndex();
					((ModelFrameSequencePlayer)(this)).ActivateLod((num2));
					((ModelFrameSequencePlayer)(this)).HideAll();
					currentIndex = 0;
					direction = 1;
					lastStartIndex = -1;
					lastWindowSize = 0;
					isPlaying = (byte)(1) != 0;
					((ModelFrameSequencePlayer)(this)).ApplyFrame((currentIndex));
					if (Application.isPlaying)
					{
						goto __obf_state_165_0;
					}
					return;
				}
			__obf_state_165_5:
				((ModelFrameSequencePlayer)(this)).InitLodProbe();
				goto IL_0026;
			__obf_state_165_2:
				{
					((ModelFrameSequencePlayer)(this)).BuildCache();
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_165_1;
			IL_0026:
				goto __obf_state_165_3;


		}

		public void Pause()
		{
			isPlaying = (byte)(0) != 0;
		}

		public void Stop()
		{
			isPlaying = (byte)(0) != 0;
			((ModelFrameSequencePlayer)(this)).ShowAll();
		}

		private void AdvanceOneFrame()
		{
			int num = 12;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num2 = num4;
					num = ((num2 != 0) ? 6 : 5);
					break;
				case 14:
					currentIndex = num2 - (1);
					((ModelFrameSequencePlayer)(this)).ApplyFrame((currentIndex));
					isPlaying = (byte)(0) != 0;
					return;
				case 13:
					num3 = currentModels.Count;
					goto IL_02c5;
				case 4:
					num = (pingPong ? 15 : 1);
					break;
				case 1:
					num = (loop ? 9 : 14);
					break;
				case 3:
					num = (loop ? 16 : 10);
					break;
				case 15:
					direction = -1;
					currentIndex = Mathf.Max((num2 - 2), (0));
					goto IL_00a9;
				case 10:
					isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				default:
					num = ((currentModels == null) ? 17 : 13);
					break;
				case 5:
					isPlaying = (byte)(0) != 0;
					return;
				case 11:
					direction = 1;
					currentIndex = Mathf.Min((1), (num2 - ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a9;
				case 0:
					if (currentIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_00a9;
				case 9:
					currentIndex = 0;
					goto IL_00a9;
				case 6:
					currentIndex += direction;
					num = ((currentIndex >= num2) ? 4 : 0);
					break;
				case 17:
					num3 = 0;
					goto IL_02c5;
				case 16:
					currentIndex = num2 - (1);
					goto IL_00a9;
				case 8:
					num = ((!pingPong) ? 3 : 11);
					break;
				case 7:
					{
						((ModelFrameSequencePlayer)(this)).ApplyFrame((currentIndex));
						return;
					}
					IL_02c5:
					num4 = num3;
					num = 2;
					break;
					IL_00a9:
					num = 7;
					break;
				}
			}
		}

		private void ApplyFrame(int startIndex)
		{
			int num = 20;
			int num6 = default;
			int num7 = default;
			int count = default;
			bool flag = default;
			GameObject gameObject2 = default;
			int num2 = default;
			GameObject gameObject = default;
			int num8 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					num4 = 1;
					goto IL_04c7;
				case 16:
					num6 = ((ModelFrameSequencePlayer)(this)).GetWindowIndex((startIndex), (num7), (count), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (num6 >= 0)
					{
						num = 14;
						break;
					}
					goto IL_04bb;
				case 1:
					if (((GameObject)(gameObject2)).activeSelf)
					{
						num = 25;
						break;
					}
					goto IL_037a;
				case 7:
					num2 = Mathf.Clamp((simultaneousCount), (ExprUtility.Xor((-2097817526), (-2097817525))), (count));
					if (hideOldestOnFirstFrame)
					{
						num = 9;
						break;
					}
					goto IL_0459;
				case 2:
					count = currentModels.Count;
					if (count == 0)
					{
						return;
					}
					num = 7;
					break;
				case 11:
					num4 = (pingPong ? 1 : 0);
					goto IL_04c7;
				case 26:
					if (!((GameObject)(gameObject)).activeSelf)
					{
						num = 29;
						break;
					}
					goto IL_02e4;
				case 30:
					num = ((!loop) ? 11 : 6);
					break;
				case 14:
					gameObject = currentModels[num6];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 26;
						break;
					}
					goto IL_04bb;
				case 5:
					flag = (byte)num8 != 0;
					if (lastStartIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						break;
					}
					goto IL_0223;
				case 25:
					((GameObject)(gameObject2)).SetActive((((byte)(0))) != 0);
					goto IL_037a;
				case 27:
					num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01fb;
				case 21:
					((ModelFrameSequencePlayer)(this)).ApplySlotMaterial((num6), (num7));
					goto IL_04bb;
				case 18:
					num7 = 0;
					goto IL_01fb;
				case 0:
					num = ((num7 < num2) ? 16 : 3);
					break;
				case 17:
					num2 = 1;
					goto IL_0459;
				case 29:
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_02e4;
				case 8:
					((ModelFrameSequencePlayer)(this)).RestoreMaterialFor((num5));
					goto IL_0386;
				case 19:
					if (currentModels == null)
					{
						return;
					}
					num = 2;
					break;
				case 13:
					gameObject2 = currentModels[num5];
					if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_037a;
				case 15:
					num5 = ((ModelFrameSequencePlayer)(this)).GetWindowIndex((lastStartIndex), (num3), (count), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 24;
						break;
					}
					goto IL_0386;
				case 22:
					if (enableMaterialSwitch)
					{
						num = 21;
						break;
					}
					goto IL_04bb;
				case 9:
					if (lastStartIndex < 0)
					{
						num = 17;
						break;
					}
					goto IL_0459;
				case 24:
					if (!((ModelFrameSequencePlayer)(this)).IsInWindow((num5), (startIndex), (num2), (count), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 13;
						break;
					}
					goto IL_0386;
				case 10:
					((ModelFrameSequencePlayer)(this)).BuildCache();
					goto IL_03f3;
				case 28:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0144;
				default:
					if (!cacheBuilt)
					{
						num = 10;
						break;
					}
					goto IL_03f3;
				case 23:
					if (num3 < lastWindowSize)
					{
						num = 15;
						break;
					}
					goto IL_0223;
				case 4:
					if (enableMaterialSwitch)
					{
						num = 8;
						break;
					}
					goto IL_0386;
				case 12:
					num3 = 0;
					goto IL_0144;
				case 3:
					{
						lastStartIndex = startIndex;
						lastWindowSize = num2;
						return;
					}
					IL_037a:
					num = 4;
					break;
					IL_0144:
					num = 23;
					break;
					IL_03f3:
					num = 19;
					break;
					IL_02e4:
					num = 22;
					break;
					IL_04c7:
					num8 = num4;
					num = 5;
					break;
					IL_0386:
					num = 28;
					break;
					IL_04bb:
					num = 27;
					break;
					IL_01fb:
					num = 0;
					break;
					IL_0459:
					num = 30;
					break;
					IL_0223:
					num = 18;
					break;
				}
			}
		}

		private int GetWindowIndex(int startIndex, int slot, int count, bool ringMode)
		{
			int num = (ringMode ? 0 : 2);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num3 = Mathf.Clamp((simultaneousCount), (1), (count));
					num2 = ExprUtility.Subtract((startIndex + num3), (1)) - slot;
					if (num2 >= 0)
					{
						break;
					}
					goto IL_0088;
				}
				default:
					return (startIndex - slot + count) % count;
				case 1:
					{
						if (num2 >= count)
						{
							goto IL_0088;
						}
						return num2;
					}
					IL_0088:
					return -1;
				}
				num = 1;
			}
		}

		private bool IsInWindow(int modelIdx, int startIndex, int show, int count, bool ringMode)
		{
			int num = (ringMode ? 1 : 2);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return num2 < show;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((modelIdx >= startIndex) ? 4 : 5);
					break;
				default:
					num2 = (ExprUtility.Subtract((startIndex), (modelIdx)) + count) % count;
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					break;
				case 4:
					return modelIdx < ExprUtility.Add((startIndex), (show));
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		private void ApplySlotMaterial(int modelIdx, int slot)
		{
			Renderer renderer = default;
			Material material = default;
			int num2 = default;
			Renderer[] array = default;
						goto __obf_state_166_default;
			__obf_state_166_6:
				((ModelFrameSequencePlayer)(this)).SetRendererMaterial((Renderer)(renderer), (Material)(material));
				goto IL_005b;
			__obf_state_166_8:
				if (modelIdx < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_166_2;
			__obf_state_166_7:
				if (num2 < array.Length)
				{
					goto __obf_state_166_5;
				}
				return;
			__obf_state_166_9:
				{
					int index = Mathf.Min((slot), (ExprUtility.Subtract((slotMaterials.Count), (1))));
					material = slotMaterials[index];
					if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_166_4;
				}
			__obf_state_166_0:
				num2 += 1;
				goto IL_0049;
			__obf_state_166_10:
				if (slotMaterials.Count == 0)
				{
					return;
				}
				goto __obf_state_166_8;
			__obf_state_166_5:
				renderer = array[num2];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_166_6;
				}
				goto IL_005b;
			__obf_state_166_default:
				if (slotMaterials == null)
				{
					return;
				}
				goto __obf_state_166_10;
			__obf_state_166_4:
				array = modelRenderers[modelIdx];
				if (array == null)
				{
					return;
				}
				goto __obf_state_166_3;
			__obf_state_166_3:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0049;
			__obf_state_166_2:
				{
					if (modelIdx < modelRenderers.Length)
					{
						goto __obf_state_166_9;
					}
					return;
				}
			IL_005b:
				goto __obf_state_166_0;
			IL_0049:
				goto __obf_state_166_7;


		}

		private void RestoreMaterialFor(int modelIdx)
		{
			int num2 = default;
			Renderer[] array = default;
			Renderer renderer = default;
			Material[] array2 = default;
						goto __obf_state_167_default;
			__obf_state_167_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00ba;
			__obf_state_167_0:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_167_7;
			__obf_state_167_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00ba;
			__obf_state_167_7:
				renderer = array[num2];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_167_5;
				}
				goto IL_00c6;
			__obf_state_167_default:
				if (modelIdx >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_167_6;
				}
				return;
			__obf_state_167_6:
				if (modelIdx < modelRenderers.Length)
				{
					goto __obf_state_167_3;
				}
				return;
			__obf_state_167_5:
				((ModelFrameSequencePlayer)(this)).SetRendererMaterial((Renderer)(renderer), (Material)(array2[num2]));
				goto IL_00c6;
			__obf_state_167_3:
				{
					array = modelRenderers[modelIdx];
					array2 = originalMaterialsCache[modelIdx];
					if (array == null || array2 == null)
					{
						return;
					}
					goto __obf_state_167_1;
				}
			IL_00c6:
				goto __obf_state_167_4;
			IL_00ba:
				goto __obf_state_167_0;


		}

		private void SetRendererMaterial(Renderer rend, Material target)
		{
			int num = 10;
			Material[] value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					matsBufCache = new Dictionary<Renderer, Material[]>(32);
					goto IL_01e5;
				case 9:
					value = ((Renderer)(rend)).sharedMaterials;
					if (value == null)
					{
						return;
					}
					num = 0;
					break;
				case 5:
					num = ((materialIndex == 0) ? 3 : 2);
					break;
				case 12:
					((Renderer)(rend)).sharedMaterial = (Material)(target);
					return;
				case 2:
					if (matsBufCache == null)
					{
						num = 1;
						break;
					}
					goto IL_01e5;
				case 13:
					num2 = Mathf.Clamp((materialIndex), (0), (ExprUtility.Subtract((value.Length), (1))));
					if ((UnityEngine.Object)(value[num2]) != (UnityEngine.Object)(target))
					{
						num = 7;
						break;
					}
					return;
				case 11:
					if (matsBufCache.TryGetValue(rend, out value) && value != null)
					{
						num = 6;
						break;
					}
					goto IL_0049;
				case 7:
					value[num2] = target;
					((Renderer)(rend)).sharedMaterials = (value);
					return;
				case 0:
					if (value.Length == 0)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					if (value.Length == 0)
					{
						goto IL_0049;
					}
					goto IL_00c3;
				case 8:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 3:
					if (!(UnityEngine.Object)(((Renderer)(rend)).sharedMaterial) != (UnityEngine.Object)(target))
					{
						return;
					}
					num = 12;
					break;
				case 4:
					matsBufCache[rend] = value;
					goto IL_00c3;
				default:
					{
						if ((UnityEngine.Object)(rend) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 8;
						break;
					}
					IL_00c3:
					num = 13;
					break;
					IL_01e5:
					num = 11;
					break;
					IL_0049:
					num = 9;
					break;
				}
			}
		}

		private unsafe void BuildCache()
		{
			((ModelFrameSequencePlayer)(this)).BuildCacheFor((List<GameObject>)(models), out modelRenderersLod0, out originalMaterialsCacheLod0);
			cacheBuilt = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private unsafe void EnsureLod1Cache()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (lod1CacheBuilt)
					{
						return;
					}
					break;
				case 1:
					((ModelFrameSequencePlayer)(this)).BuildCacheFor((List<GameObject>)(modelsLod1), out modelRenderersLod1, out originalMaterialsCacheLod1);
					lod1CacheBuilt = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void BuildCacheFor(List<GameObject> list, out Renderer[][] rendOut, out Material[][] matOut)
		{
			int num;
			if (list != null)
			{
				num = list.Count;
				goto IL_02e4;
			}
			int num2 = 13;
			goto IL_000c;
			IL_02e4:
			int num3 = num;
			num2 = 6;
			goto IL_000c;
			IL_000c:
			Renderer renderer = default;
			Renderer[] array = default;
			int num5 = default;
			Material[] array3 = default;
			GameObject gameObject = default;
			int num4 = default;
			Material[] array2 = default;
			int num6 = default;
			while (true)
			{
				switch (num2)
				{
				case 8:
					renderer = array[num5];
					num2 = ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) ? 4 : 9);
					continue;
				case 12:
					num2 = ((num5 >= array.Length) ? 10 : 8);
					continue;
				case 4:
					array3[num5] = null;
					goto IL_0135;
				case 0:
					gameObject = list[num4];
					num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 3 : 15);
					continue;
				case 1:
					array2 = ((Renderer)(renderer)).sharedMaterials;
					if (array2 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0135;
				case 6:
					num6 = num3;
					rendOut = new Renderer[num6][];
					matOut = new Material[num6][];
					num4 = 0;
					goto IL_01b5;
				case 2:
				{
					int num7 = Mathf.Clamp((materialIndex), (0), (array2.Length - (1)));
					array3[num5] = array2[num7];
					goto IL_0135;
				}
				case 14:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01b5;
				case 16:
					array3[num5] = ((Renderer)(renderer)).sharedMaterial;
					goto IL_0135;
				case 10:
					matOut[num4] = array3;
					goto IL_008a;
				case 5:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0277;
				case 7:
					if (num4 >= num6)
					{
						return;
					}
					num2 = 0;
					continue;
				case 3:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<Renderer>((((byte)(1))) != 0);
					rendOut[num4] = array;
					array3 = new Material[array.Length];
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0277;
				case 11:
					if (array2.Length != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0135;
				case 9:
					num2 = ((materialIndex == 0) ? 16 : 1);
					continue;
				case 15:
					{
						rendOut[num4] = Array.Empty<Renderer>();
						matOut[num4] = Array.Empty<Material>();
						goto IL_008a;
					}
					IL_0277:
					num2 = 12;
					continue;
					IL_008a:
					num2 = 14;
					continue;
					IL_01b5:
					num2 = 7;
					continue;
					IL_0135:
					num2 = 5;
					continue;
				}
				break;
			}
			num = ExprUtility.Multiply((-1691519837), (0));
			goto IL_02e4;
		}

		private void InitLodProbe()
		{
			int num = 2;
			int num3 = default;
			Renderer renderer = default;
			int num2 = default;
			Renderer[] renderers = default;
			LOD[] array = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 = 0;
					goto IL_02c2;
				case 7:
					if (((UnityEngine.Object)(renderer)).name.EndsWith("Mesh_Body"))
					{
						num = 1;
						break;
					}
					goto IL_0210;
				case 16:
					num = ((num2 < renderers.Length) ? 14 : 8);
					break;
				case 13:
					lodProbeInited = (byte)(1) != 0;
					if ((UnityEngine.Object)(lodGroup) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01f1;
				case 0:
					lod1ProbeRenderer = renderers[num3];
					return;
				case 4:
					array = ((LODGroup)(lodGroup)).GetLODs();
					if (array == null)
					{
						return;
					}
					num = 9;
					break;
				case 6:
					renderers = array[ExprUtility.Xor((-2097817526), (-2097817525))].renderers;
					if (renderers == null)
					{
						return;
					}
					num = 12;
					break;
				case 3:
					num = ((UnityEngine.Object)(renderers[num3]) != (UnityEngine.Object)(null) ? 0 : 10);
					break;
				case 17:
					if ((UnityEngine.Object)(lodGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 12:
					if (renderers.Length != 0)
					{
						num = 15;
						break;
					}
					return;
				case 9:
					if (array.Length < 2)
					{
						return;
					}
					num = 6;
					break;
				case 11:
					lodGroup = ((UnityEngine.Component)(this)).GetComponentInParent<LODGroup>();
					goto IL_01f1;
				default:
					if (lodProbeInited)
					{
						return;
					}
					num = 13;
					break;
				case 15:
					num2 = 0;
					goto IL_01a6;
				case 10:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02c2;
				case 18:
					num2 += 1;
					goto IL_01a6;
				case 5:
					if (num3 >= renderers.Length)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					lod1ProbeRenderer = renderer;
					return;
				case 14:
					{
						renderer = renderers[num2];
						if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0210;
					}
					IL_01a6:
					num = 16;
					break;
					IL_02c2:
					num = 5;
					break;
					IL_01f1:
					num = 17;
					break;
					IL_0210:
					num = 18;
					break;
				}
			}
		}

		public int GetCurrentLodIndex()
		{
			int num = 3;
			int val = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					((ModelFrameSequencePlayer)(this)).InitLodProbe();
					goto IL_0060;
				case 1:
					if (!((Renderer)(lod1ProbeRenderer)).isVisible)
					{
						goto IL_00a5;
					}
					num = 0;
					break;
				case 6:
					if ((UnityEngine.Object)(lod1ProbeRenderer) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00a5;
				default:
					if (!lodProbeInited)
					{
						num = 4;
						break;
					}
					goto IL_0060;
				case 2:
					num2 = 0;
					goto IL_00bd;
				case 0:
					num2 = 1;
					goto IL_00bd;
				case 5:
					{
						return Math.Max(val, QualitySettings.maximumLODLevel);
					}
					IL_00bd:
					val = num2;
					num = 5;
					break;
					IL_0060:
					num = 6;
					break;
					IL_00a5:
					num = 2;
					break;
				}
			}
		}

		private void OnUpdateLod()
		{
			int num2 = default;
						goto __obf_state_168_default;
			__obf_state_168_default:
				if (cacheBuilt)
				{
					goto __obf_state_168_1;
				}
				return;
			__obf_state_168_1:
				num2 = ((ModelFrameSequencePlayer)(this)).GetCurrentLodIndex();
				if (currentLod != num2)
				{
					goto __obf_state_168_2;
				}
				return;
			__obf_state_168_2:
				((ModelFrameSequencePlayer)(this)).OnLodChange((num2));
				return;


		}

		private void OnLodChange(int lod)
		{
			int num = 4;
			GameObject gameObject = default;
			bool flag = default;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int count = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (((GameObject)(gameObject)).activeSelf)
					{
						num = 18;
						break;
					}
					goto IL_0180;
				case 11:
					flag = (byte)num3 != 0;
					num5 = 0;
					goto IL_00e2;
				case 20:
					((ModelFrameSequencePlayer)(this)).RestoreMaterialFor((num4));
					goto IL_01ce;
				case 18:
					((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0180;
				case 6:
					if (lod == currentLod)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					if (num5 < lastWindowSize)
					{
						num = 8;
						break;
					}
					goto IL_02bb;
				case 19:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03da;
				case 21:
					num2 = (pingPong ? 1 : 0);
					goto IL_03da;
				case 9:
					((ModelFrameSequencePlayer)(this)).ApplyFrame((currentIndex));
					return;
				case 10:
					((ModelFrameSequencePlayer)(this)).ActivateLod((lod));
					lastStartIndex = -1;
					lastWindowSize = ExprUtility.Multiply((-1691519837), (0));
					if (isPlaying)
					{
						num = 16;
						break;
					}
					return;
				case 1:
					if (enableMaterialSwitch)
					{
						num = 20;
						break;
					}
					goto IL_01ce;
				case 12:
					currentIndex = Mathf.Clamp((currentIndex), (ExprUtility.Multiply((-1691519837), (0))), (currentModels.Count - (1)));
					goto IL_0150;
				case 16:
					if (currentModels != null)
					{
						num = 5;
						break;
					}
					return;
				case 15:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_00e2;
				case 22:
					gameObject = currentModels[num4];
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0180;
				case 14:
					count = currentModels.Count;
					num = (loop ? 19 : 21);
					break;
				case 17:
					if (currentIndex < currentModels.Count)
					{
						goto IL_0150;
					}
					goto IL_0249;
				case 7:
					if (currentIndex >= 0)
					{
						num = 17;
						break;
					}
					goto IL_0249;
				case 2:
					if (currentModels != null)
					{
						num = 13;
						break;
					}
					goto IL_02bb;
				case 13:
					if (lastStartIndex >= 0)
					{
						num = 14;
						break;
					}
					goto IL_02bb;
				case 8:
					num4 = ((ModelFrameSequencePlayer)(this)).GetWindowIndex((lastStartIndex), (num5), (count), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 22;
						break;
					}
					goto IL_01ce;
				default:
					if (!cacheBuilt)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					{
						if (currentModels.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 7;
							break;
						}
						return;
					}
					IL_03da:
					num3 = num2;
					num = 11;
					break;
					IL_02bb:
					num = 10;
					break;
					IL_0249:
					num = 12;
					break;
					IL_0180:
					num = 1;
					break;
					IL_01ce:
					num = 15;
					break;
					IL_0150:
					num = 9;
					break;
					IL_00e2:
					num = 3;
					break;
				}
			}
		}

		public Renderer[] GetCurrLodRenderers()
		{
			int num = 0;
			Renderer[] result = default;
			while (true)
			{
				Renderer[] array;
				switch (num)
				{
				default:
					if (!cacheBuilt)
					{
						return Array.Empty<Renderer>();
					}
					num = 3;
					break;
				case 1:
					array = Array.Empty<Renderer>();
					goto IL_0066;
				case 3:
					((ModelFrameSequencePlayer)(this)).OnUpdateLod();
					array = currLodRenderersCache;
					if (array == null)
					{
						result = array;
						num = 1;
						break;
					}
					goto IL_0066;
				case 2:
					{
						return result;
					}
					IL_0066:
					result = array;
					num = 2;
					break;
				}
			}
		}

		private void RebuildCurrLodRenderersCache()
		{
			int num = 8;
			int num6 = default;
			Renderer[][] array = default;
			int num2 = default;
			int num7 = default;
			int num4 = default;
			int num11 = default;
			Renderer[] array2 = default;
			int num8 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				int num3;
				int num5;
				switch (num)
				{
				case 13:
					if (currLodRenderersCache.Length == num6)
					{
						goto IL_0132;
					}
					goto IL_0256;
				default:
					array = modelRenderers;
					num = ((array != null) ? 10 : 12);
					continue;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00a1;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 11;
					continue;
				case 5:
				{
					int num13 = num6;
					if (array[num7] == null)
					{
						num4 = num13;
						num = 6;
					}
					else
					{
						num4 = num13;
						num = 4;
					}
					continue;
				}
				case 4:
					num3 = num4;
					num5 = array[num7].Length;
					break;
				case 9:
				{
					Renderer[] array3 = currLodRenderersCache;
					int num12 = num11;
					num11 = ExprUtility.Add((num12), (1));
					array3[num12] = array2[num8];
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0228;
				}
				case 16:
					currLodRenderersCache = new Renderer[num6];
					goto IL_0132;
				case 2:
					num11 = 0;
					num2 = 0;
					goto IL_00a1;
				case 14:
					num6 = num9 + num10;
					num7 += 1;
					goto IL_023e;
				case 1:
					num8 = 0;
					goto IL_0228;
				case 15:
					if (num8 >= array2.Length)
					{
						goto IL_0118;
					}
					num = 9;
					continue;
				case 17:
					num = ((num7 >= array.Length) ? 7 : 5);
					continue;
				case 10:
					num6 = 0;
					num7 = 0;
					goto IL_023e;
				case 11:
					array2 = array[num2];
					if (array2 != null)
					{
						num = 1;
						continue;
					}
					goto IL_0118;
				case 6:
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 7:
					if (currLodRenderersCache != null)
					{
						num = 13;
						continue;
					}
					goto IL_0256;
				case 12:
					{
						currLodRenderersCache = Array.Empty<Renderer>();
						return;
					}
					IL_00a1:
					num = 0;
					continue;
					IL_0118:
					num = 3;
					continue;
					IL_023e:
					num = 17;
					continue;
					IL_0228:
					num = 15;
					continue;
					IL_0256:
					num = 16;
					continue;
					IL_0132:
					num = 2;
					continue;
				}
				num10 = num5;
				num9 = num3;
				num = 14;
			}
		}

		private void ActivateLod(int lod)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ModelFrameSequencePlayer)(this)).EnsureLod1Cache();
					currentModels = modelsLod1;
					modelRenderers = modelRenderersLod1;
					originalMaterialsCache = originalMaterialsCacheLod1;
					goto IL_004f;
				case 0:
					currentModels = models;
					modelRenderers = modelRenderersLod0;
					originalMaterialsCache = originalMaterialsCacheLod0;
					goto IL_004f;
				default:
					currentLod = lod;
					num = ((lod == (1)) ? 3 : 0);
					break;
				case 2:
					{
						((ModelFrameSequencePlayer)(this)).RebuildCurrLodRenderersCache();
						return;
					}
					IL_004f:
					num = 2;
					break;
				}
			}
		}

		private void HideAll()
		{
						goto __obf_state_169_default;
			__obf_state_169_1:
				((ModelFrameSequencePlayer)(this)).RestoreAllMaterials();
				goto IL_001a;
			__obf_state_169_default:
				((ModelFrameSequencePlayer)(this)).HideList((List<GameObject>)(models));
				((ModelFrameSequencePlayer)(this)).HideList((List<GameObject>)(modelsLod1));
				if (enableMaterialSwitch)
				{
					goto __obf_state_169_1;
				}
				goto IL_001a;
			__obf_state_169_0:
				{
					lastStartIndex = -1;
					lastWindowSize = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_001a:
				goto __obf_state_169_0;


		}

		private void HideList(List<GameObject> list)
		{
			if (list == null)
			{
				return;
			}
			int num2 = default;
			GameObject gameObject = default;
						goto __obf_state_170_default;
			__obf_state_170_4:
				if (num2 >= list.Count)
				{
					return;
				}
				goto __obf_state_170_1;
			__obf_state_170_default:
				num2 = 0;
				goto IL_0038;
			__obf_state_170_1:
				gameObject = list[num2];
				if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_170_0;
				}
				goto IL_0030;
			__obf_state_170_0:
				if (((GameObject)(gameObject)).activeSelf)
				{
					goto __obf_state_170_2;
				}
				goto IL_0030;
			__obf_state_170_2:
				((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0030;
			__obf_state_170_3:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_170_4;
			IL_0030:
				goto __obf_state_170_3;


		}

		private void ShowAll()
		{
						goto __obf_state_171_default;
			__obf_state_171_2:
				((ModelFrameSequencePlayer)(this)).RestoreAllMaterials();
				goto IL_0022;
			__obf_state_171_default:
				((ModelFrameSequencePlayer)(this)).ShowList((List<GameObject>)(models));
				((ModelFrameSequencePlayer)(this)).ShowList((List<GameObject>)(modelsLod1));
				if (enableMaterialSwitch)
				{
					goto __obf_state_171_2;
				}
				goto IL_0022;
			__obf_state_171_0:
				{
					lastStartIndex = -1;
					lastWindowSize = 0;
					return;
				}
			IL_0022:
				goto __obf_state_171_0;


		}

		private void ShowList(List<GameObject> list)
		{
			if (list == null)
			{
				return;
			}
			int num = 4;
			int num2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 1:
					if (!((GameObject)(gameObject)).activeSelf)
					{
						num = 3;
						continue;
					}
					goto IL_002b;
				default:
					num2 = 0;
					break;
				case 0:
					gameObject = list[num2];
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_002b;
				case 5:
					if (num2 >= list.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						goto IL_002b;
					}
					IL_002b:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		private void RestoreAllMaterials()
		{
			((ModelFrameSequencePlayer)(this)).RestoreMaterialsFor((modelRenderersLod0), (originalMaterialsCacheLod0));
			((ModelFrameSequencePlayer)(this)).RestoreMaterialsFor((modelRenderersLod1), (originalMaterialsCacheLod1));
		}

		private void RestoreMaterialsFor(Renderer[][] rendArr, Material[][] origArr)
		{
			if (rendArr == null || origArr == null)
			{
				return;
			}
			int num = 7;
			Renderer renderer = default;
			Renderer[] array2 = default;
			int num2 = default;
			int num3 = default;
			Material[] array = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					renderer = array2[num2];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0123;
				case 2:
					if (num3 < rendArr.Length)
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					num2 = 0;
					goto IL_0069;
				case 1:
					obj = origArr[num3];
					break;
				case 4:
					array = (Material[])obj2;
					if (array2 != null && array != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b5;
				case 9:
					array2 = rendArr[num3];
					if (num3 < origArr.Length)
					{
						num = 1;
						continue;
					}
					obj = null;
					break;
				default:
					num3 = 0;
					goto IL_0072;
				case 5:
					if (num2 < array2.Length)
					{
						num = 6;
						continue;
					}
					goto IL_00b5;
				case 10:
					num3 += 1;
					goto IL_0072;
				case 0:
					((ModelFrameSequencePlayer)(this)).SetRendererMaterial((Renderer)(renderer), (Material)(array[num2]));
					goto IL_0123;
				case 8:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0069;
					}
					IL_0072:
					num = 2;
					continue;
					IL_0069:
					num = 5;
					continue;
					IL_0123:
					num = 8;
					continue;
					IL_00b5:
					num = 10;
					continue;
				}
				obj2 = obj;
				num = 4;
			}
		}
	}
}
