namespace VGame.Mono
{
	public class CharMateialTransfer : MonoBehaviour
	{
		private struct PendingMatGenTask
		{
			public int rendererIndex;

			public int matIndex;

			public Material originalMat;

			public Func<Material, Shader> shaderFunc;

			public List<Material[]> targetList;

			public Dictionary<Material, Material> generatedCache;
		}

		private struct PrepareResult
		{
			public List<Material[]> matList;

			public List<PendingMatGenTask> pendingTasks;
		}

		[CompilerGenerated]
		private sealed class <GenerateMaterialsOverFrames>d__35 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public List<PendingMatGenTask> pendingTasks;

			public CharMateialTransfer <>4__this;

			public Action onComplete;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GenerateMaterialsOverFrames>d__35(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 7;
				Action action = default;
				int num2 = default;
				CharMateialTransfer charMateialTransfer = default;
				while (true)
				{
					switch (num)
					{
					case 10:
						<>1__state = -1;
						goto IL_0062;
					case 5:
						num = 8;
						break;
					case 9:
						num = ((pendingTasks.Count > 0) ? 3 : 2);
						break;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 6:
						action();
						goto case 5;
					case 0:
						<>1__state = -1;
						goto IL_0062;
					case 2:
					{
						Action action2 = onComplete;
						if (action2 == null)
						{
							action = action2;
							num = 5;
						}
						else
						{
							action = action2;
							num = 6;
						}
						break;
					}
					default:
						num2 = <>1__state;
						charMateialTransfer = <>4__this;
						num = ((num2 == 0) ? 0 : 4);
						break;
					case 3:
					{
						PendingMatGenTask pendingMatGenTask = pendingTasks[0];
						pendingTasks.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
						((CharMateialTransfer)(charMateialTransfer)).GenerateOneMaterial((pendingMatGenTask));
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					}
					case 4:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 1);
						break;
					case 8:
						{
							return (byte)(0) != 0;
						}
						IL_0062:
						num = 9;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private List<Renderer> RendererList = new List<Renderer>();

		private Renderer[] FaceRenderers = Array.Empty<Renderer>();

		private Dictionary<int, List<Material[]>> OrignalMatList = new Dictionary<int, List<Material[]>>();

		private Dictionary<int, List<Material[]>> GenerateMalfunctionMatList = new Dictionary<int, List<Material[]>>();

		private static string GenMFMatPath = "{0}/GenerateMFMats/{1}_malfunction.mat";

		private static string GenMFMatShaderName = "VGame/Character/Malfunction";

		private static string matPath_malfunction = "Mat/Malfunction.mat";

		private Shader malFuncShader;

		private CharMaterialController matController;

		private ECharMaterialType CurrMaterialType;

		private bool HasInit;

		private static string CopySuffix = "_Copy";

		private Coroutine OnGenMalfunctionMatCoroutine;

		private List<PendingMatGenTask> PendingMalfunctionTasks = new List<PendingMatGenTask>();

		private int CurrLodLevel;

		private Dictionary<Material, Material> CharMat2PDict = new Dictionary<Material, Material>();

		private Dictionary<string, Material> CharMat2PByNameDict = new Dictionary<string, Material>();

		private static readonly Dictionary<Material, Material> ObjectMat2PMap = new Dictionary<Material, Material>();

		public static CharMateialTransfer GetMatTransferComponent(GameObject go)
		{
			int num = 0;
			CharMateialTransfer charMateialTransfer = default;
			while (true)
			{
				switch (num)
				{
				default:
					charMateialTransfer = ((GameObject)(go)).GetComponentInChildren<CharMateialTransfer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(charMateialTransfer) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					((CharMateialTransfer)(charMateialTransfer)).Init();
					return charMateialTransfer;
				}
				num = 1;
			}
		}

		private void Awake()
		{
			((CharMateialTransfer)(this)).InitShader();
		}

		public void Init()
		{
			int num = 4;
			CharMateialTransfer charMateialTransfer = default;
			CharLodController charLodController = default;
			CharMateialTransfer charMateialTransfer5 = default;
			CharMateialTransfer charMateialTransfer3 = default;
			object obj2 = default;
			object faceRenderers = default;
			Renderer[] array = default;
			while (true)
			{
				CharMateialTransfer charMateialTransfer2;
				object obj;
				CharMateialTransfer charMateialTransfer4;
				object obj3;
				switch (num)
				{
				case 7:
					charMateialTransfer2 = charMateialTransfer;
					obj = Array.Empty<Renderer>();
					goto IL_0102;
				case 5:
				{
					CharLodController charLodController2 = ((UnityEngine.Component)(this)).GetComponent<CharLodController>();
					if ((object)charLodController2 == null)
					{
						charLodController = charLodController2;
						charMateialTransfer5 = this;
						num = 1;
					}
					else
					{
						charLodController = charLodController2;
						charMateialTransfer5 = this;
						num = 6;
					}
					continue;
				}
				default:
					if (HasInit)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					matController = ((UnityEngine.Component)(this)).GetComponent<CharMaterialController>();
					if ((UnityEngine.Object)(matController))
					{
						num = 5;
						continue;
					}
					num = 0;
					break;
				case 6:
					charMateialTransfer4 = charMateialTransfer5;
					obj3 = ((CharLodController)(charLodController)).GetAllBoundRenderers();
					goto IL_00e4;
				case 1:
					charMateialTransfer4 = charMateialTransfer5;
					obj3 = null;
					goto IL_00e4;
				case 2:
					charMateialTransfer2 = charMateialTransfer3;
					obj = obj2;
					if (obj == null)
					{
						faceRenderers = obj;
						charMateialTransfer = charMateialTransfer2;
						num = 7;
						continue;
					}
					goto IL_0102;
				case 3:
					{
						charMateialTransfer.FaceRenderers = (Renderer[])faceRenderers;
						CurrLodLevel = ((CharMaterialController)(matController)).GetCurrentLodIndex();
						array = ((CharMaterialController)(matController)).GetCurrLodRenders();
						((CharMateialTransfer)(this)).InitOrginalRenderers((array));
						Dictionary<int, Renderer[]>.Enumerator enumerator = ((CharMaterialController)(matController)).GetLodRenderers().GetEnumerator();
						try
						{
							while (true)
							{
								IL_01b1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_016b;
									}
									KeyValuePair<int, Renderer[]> current = enumerator.Current;
									((CharMateialTransfer)(this)).CollectTransferRenderers((current.Value));
									((CharMateialTransfer)(this)).SnapshotOriginalMaterials((current.Key), (List<Renderer>)(RendererList));
									goto IL_01b1;
									continue;
									end_IL_016b:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						break;
					}
					IL_0102:
					faceRenderers = obj;
					charMateialTransfer = charMateialTransfer2;
					num = 3;
					continue;
					IL_00e4:
					obj2 = obj3;
					charMateialTransfer3 = charMateialTransfer4;
					num = 2;
					continue;
				}
				break;
			}
			while (true)
			{
				switch (num)
				{
				default:
					((CharMateialTransfer)(this)).CollectTransferRenderers((array));
					((CharMateialTransfer)(this)).InitShader();
					((CharMateialTransfer)(this)).GenMalfunctionMatLists((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					break;
				case 0:
					UnityEngine.Debug.LogError(("CharMaterialController not found."));
					break;
				case 1:
					HasInit = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void InitShader()
		{
			Material material = ((CharMateialTransfer)(this)).LoadMaterial((string)(matPath_malfunction));
			malFuncShader = ((Material)(material)).shader;
		}

		private Material LoadMaterial(string matPath)
		{
			return ResManager.Load<Material>((string)(matPath));
		}

		public void InitOrginalRenderers(Renderer[] renderers)
		{
			if (renderers != null)
			{
				switch (0)
				{
				}
				((CharMateialTransfer)(this)).CollectTransferRenderers((renderers));
				((CharMateialTransfer)(this)).SnapshotOriginalMaterials((CurrLodLevel), (List<Renderer>)(RendererList));
			}
		}

		private void CollectTransferRenderers(Renderer[] renderers)
		{
			int num = 1;
			int num2 = default;
			Renderer renderer2 = default;
			Renderer[] array = default;
			Renderer[] array3 = default;
			Renderer renderer = default;
			while (true)
			{
				Renderer[] array2;
				switch (num)
				{
				case 6:
					num2 += 1;
					goto IL_005b;
				case 11:
					RendererList.Add(renderer2);
					goto IL_019b;
				case 4:
					num = ((num2 < array.Length) ? 5 : 7);
					continue;
				case 8:
					if (!RendererList.Contains(renderer2))
					{
						num = 11;
						continue;
					}
					goto IL_019b;
				case 9:
					array2 = Array.Empty<Renderer>();
					break;
				case 0:
					array = array3;
					num2 = 0;
					goto IL_00b5;
				case 3:
					renderer2 = array[num2];
					if ((UnityEngine.Object)(renderer2) != (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_019b;
				case 13:
					if (Array.IndexOf(FaceRenderers, renderer) < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						continue;
					}
					goto IL_00c1;
				case 5:
					renderer = array[num2];
					if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					goto IL_00c1;
				case 7:
					array = FaceRenderers;
					num2 = 0;
					goto IL_005b;
				case 12:
					RendererList.Add(renderer);
					goto IL_00c1;
				default:
					RendererList.Clear();
					array2 = renderers;
					if (array2 == null)
					{
						array3 = array2;
						num = 9;
						continue;
					}
					break;
				case 10:
					if (num2 < array.Length)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00b5;
					}
					IL_019b:
					num = 6;
					continue;
					IL_005b:
					num = 10;
					continue;
					IL_00c1:
					num = 2;
					continue;
					IL_00b5:
					num = 4;
					continue;
				}
				array3 = array2;
				num = 0;
			}
		}

		private void SnapshotOriginalMaterials(int lod, List<Renderer> renderers)
		{
			if (renderers == null)
			{
				return;
			}
			int num = 2;
			Renderer current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!OrignalMatList.ContainsKey(lod)) ? 1 : 3);
					break;
				case 3:
					if (OrignalMatList[lod].Count > 0)
					{
						return;
					}
					goto IL_0021;
				case 1:
					OrignalMatList.Add(lod, new List<Material[]>());
					goto IL_0021;
				case 0:
					{
						List<Renderer>.Enumerator enumerator = renderers.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										num = ((!(UnityEngine.Object)(current) == (UnityEngine.Object)(null)) ? 0 : 2);
										continue;
									case 2:
										UnityEngine.Debug.LogError(($"renderer == null, lod:{lod}, object:{((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name}"));
										break;
									case 0:
										OrignalMatList[lod].Add(((Renderer)(current)).sharedMaterials);
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0021:
					num = 0;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			((CharMateialTransfer)(this)).StopGenMalfunctionMatCoroutine();
			PendingMalfunctionTasks.Clear();
			OrignalMatList.Clear();
			((CharMateialTransfer)(this)).ClearMaterialDict((Dictionary<int, List<Material[]>>)(GenerateMalfunctionMatList));
			((CharMateialTransfer)(this)).ClearCharMat2PDict();
		}

		private void ClearMaterialDict(Dictionary<int, List<Material[]>> matDict)
		{
			switch (0)
			{
			}
			Dictionary<int, List<Material[]>>.Enumerator enumerator = matDict.GetEnumerator();
			try
			{
				while (true)
				{
					IL_005d:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0029;
						}
						((CharMateialTransfer)(this)).ClearMaterials((List<Material[]>)(enumerator.Current.Value));
						goto IL_005d;
						continue;
						end_IL_0029:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			matDict.Clear();
		}

		private void ClearCharMat2PDict()
		{
			switch (0)
			{
			}
			HashSet<Material> hashSet = null;
			Dictionary<Material, Material>.Enumerator enumerator = CharMat2PDict.GetEnumerator();
			try
			{
				KeyValuePair<Material, Material> current = default;
				while (true)
				{
					IL_00af:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current.Value) != (UnityEngine.Object)(null))
							{
								if (hashSet == null)
								{
									hashSet = new HashSet<Material>();
								}
								num = 3;
								continue;
							}
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 0;
							continue;
						case 3:
							if (((HashSet<Material>)(hashSet)).Add((Material)(current.Value)))
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							CharMateialTransfer.DestroyMaterialSafe((Material)(current.Value));
							break;
						}
						goto IL_00af;
						continue;
						end_IL_0033:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			CharMat2PDict.Clear();
			CharMat2PByNameDict.Clear();
		}

		private static void DestroyMaterialSafe(Material mat)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(mat));
					return;
				}
				num = 1;
			}
		}

		public void GenMalfunctionMatLists(bool bForce = false, bool bImmediate = false)
		{
			int num;
			if (bForce)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					GenerateMalfunctionMatList.Add(CurrLodLevel, new List<Material[]>());
					num = (bImmediate ? 5 : 2);
					continue;
				case 5:
					GenerateMalfunctionMatList[CurrLodLevel] = ((CharMateialTransfer)(this)).OnGenerateMaterials((Func<Material, Shader>)(new Func<Material, Shader>(GetMalfunctionShader)));
					return;
				case 4:
					if (GenerateMalfunctionMatList.ContainsKey(CurrLodLevel))
					{
						if (!bImmediate)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 1;
					}
					continue;
				case 3:
					((CharMateialTransfer)(this)).ForceCompleteMalfunctionGen();
					return;
				case 2:
				{
					PrepareResult prepareResult = ((CharMateialTransfer)(this)).PrepareMatSlots((Func<Material, Shader>)(new Func<Material, Shader>(GetMalfunctionShader)));
					GenerateMalfunctionMatList[CurrLodLevel] = prepareResult.matList;
					PendingMalfunctionTasks.Clear();
					PendingMalfunctionTasks.AddRange(prepareResult.pendingTasks);
					((CharMateialTransfer)(this)).StopGenMalfunctionMatCoroutine();
					OnGenMalfunctionMatCoroutine = ((CoroutineRunner)(CoroutineRunner.Instance)).Run((IEnumerator)(((CharMateialTransfer)(this)).GenerateMaterialsOverFrames((List<CharMateialTransfer.PendingMatGenTask>)(PendingMalfunctionTasks), (Action)((Action)(() =>
					{
						OnGenMalfunctionMatCoroutine = null;
					})))));
					return;
				}
				}
				break;
			}
			((CharMateialTransfer)(this)).StopGenMalfunctionMatCoroutine();
			PendingMalfunctionTasks.Clear();
			((CharMateialTransfer)(this)).ClearMaterialDict((Dictionary<int, List<Material[]>>)(GenerateMalfunctionMatList));
			goto IL_004e;
		}

		private void StopGenMalfunctionMatCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CoroutineRunner)(CoroutineRunner.Instance)).Stop((Coroutine)(OnGenMalfunctionMatCoroutine));
					OnGenMalfunctionMatCoroutine = null;
					return;
				}
				if (OnGenMalfunctionMatCoroutine != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void ForceCompleteMalfunctionGen()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CoroutineRunner)(CoroutineRunner.Instance)).Stop((Coroutine)(OnGenMalfunctionMatCoroutine));
					OnGenMalfunctionMatCoroutine = null;
					((CharMateialTransfer)(this)).CompletePendingTasks((List<CharMateialTransfer.PendingMatGenTask>)(PendingMalfunctionTasks));
					return;
				}
				if (OnGenMalfunctionMatCoroutine != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public Shader GetMalfunctionShader(Material mat)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return malFuncShader;
				}
				if (((UnityEngine.Object)(((Material)(mat)).shader)).name.EndsWith("Base", (StringComparison)5))
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		private void ClearMaterials(List<Material[]> matList)
		{
			switch (0)
			{
			}
			HashSet<Material> hashSet = null;
			List<Material[]>.Enumerator enumerator = matList.GetEnumerator();
			try
			{
				Material material = default;
				Material[] current = default;
				int num2 = default;
				while (true)
				{
					IL_0063:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 7:
							if (((HashSet<Material>)(hashSet)).Add((Material)(material)))
							{
								num = 6;
								continue;
							}
							goto IL_0086;
						case 6:
							CharMateialTransfer.DestroyMaterialSafe((Material)(material));
							goto IL_0086;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_002f;
						default:
							current = enumerator.Current;
							if (current != null)
							{
								num = 3;
								continue;
							}
							break;
						case 2:
							if (((UnityEngine.Object)(material)).name.Contains(CopySuffix))
							{
								if (hashSet == null)
								{
									hashSet = new HashSet<Material>();
								}
								num = 7;
								continue;
							}
							goto IL_0086;
						case 8:
							material = current[num2];
							if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_0086;
						case 3:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_013a;
						case 5:
							num2 += 1;
							goto IL_013a;
						case 4:
							{
								if (num2 < current.Length)
								{
									num = 8;
									continue;
								}
								break;
							}
							IL_013a:
							num = 4;
							continue;
							IL_0086:
							num = 5;
							continue;
						}
						goto IL_0063;
						continue;
						end_IL_002f:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			matList.Clear();
		}

		private List<Material[]> OnGenerateMaterials(Func<Material, Shader> GenerateMatFunc)
		{
			int num = 9;
			Material value = default;
			Shader shader = default;
			Material material = default;
			Dictionary<Material, Material> dictionary = default;
			Renderer renderer = default;
			List<Renderer> rendererList = default;
			int num3 = default;
			List<Material[]> list = default;
			Material[] array = default;
			int num2 = default;
			Material[] array2 = default;
			int num4 = default;
			Material[] array3 = default;
			while (true)
			{
				Material[] array4;
				switch (num)
				{
				case 6:
					value = new Material(shader);
					((Material)(value)).CopyPropertiesFromMaterial((Material)(material));
					((UnityEngine.Object)(value)).name = (string)(((UnityEngine.Object)(material)).name + CopySuffix);
					dictionary.Add(material, value);
					goto IL_0053;
				case 0:
					renderer = rendererList[num3];
					num = ((Array.IndexOf(FaceRenderers, renderer) >= 0) ? 15 : 13);
					break;
				case 15:
					array4 = OrignalMatList[CurrLodLevel][num3];
					goto IL_02a2;
				case 11:
					if (!dictionary.TryGetValue(material, out value))
					{
						num = 6;
						break;
					}
					goto IL_0053;
				case 12:
					if (num3 < rendererList.Count)
					{
						num = 0;
						break;
					}
					return list;
				case 14:
					array[num2] = value;
					goto IL_0065;
				default:
					list = new List<Material[]>();
					dictionary = new Dictionary<Material, Material>();
					rendererList = RendererList;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005c;
				case 5:
					num = ((!(UnityEngine.Object)(array2[num2]) == (UnityEngine.Object)(null)) ? 1 : 7);
					break;
				case 1:
					material = array2[num2];
					shader = GenerateMatFunc(material);
					num = ((!(UnityEngine.Object)(shader) != (UnityEngine.Object)(null)) ? 10 : 11);
					break;
				case 4:
					num = ((num2 < num4) ? 5 : 3);
					break;
				case 13:
					array4 = ((Renderer)(renderer)).sharedMaterials;
					goto IL_02a2;
				case 2:
					array2 = array3;
					array = new Material[array2.Length];
					num2 = 0;
					num4 = array2.Length;
					goto IL_016a;
				case 8:
					num2 += 1;
					goto IL_016a;
				case 10:
					array[num2] = material;
					goto IL_0065;
				case 3:
					list.Add(array);
					num3 += 1;
					goto IL_005c;
				case 7:
					{
						array[num2] = null;
						goto IL_0065;
					}
					IL_016a:
					num = 4;
					break;
					IL_0053:
					num = 14;
					break;
					IL_02a2:
					array3 = array4;
					num = 2;
					break;
					IL_005c:
					num = 12;
					break;
					IL_0065:
					num = 8;
					break;
				}
			}
		}

		private PrepareResult PrepareMatSlots(Func<Material, Shader> generateMatFunc)
		{
			int num = 9;
			Material[] array4 = default;
			int num2 = default;
			Material material = default;
			PrepareResult result = default;
			int num3 = default;
			Dictionary<Material, Material> generatedCache = default;
			List<Renderer> rendererList = default;
			List<Material[]> value = default;
			Renderer renderer = default;
			Material[] array = default;
			Material[] array2 = default;
			while (true)
			{
				Material[] array3;
				switch (num)
				{
				case 12:
					array4[num2] = material;
					goto IL_0053;
				case 14:
					array4[num2] = material;
					result.pendingTasks.Add(new PendingMatGenTask
					{
						rendererIndex = num3,
						matIndex = num2,
						originalMat = material,
						shaderFunc = generateMatFunc,
						targetList = result.matList,
						generatedCache = generatedCache
					});
					goto IL_0053;
				default:
					result = new PrepareResult
					{
						matList = new List<Material[]>(),
						pendingTasks = new List<PendingMatGenTask>()
					};
					generatedCache = new Dictionary<Material, Material>();
					rendererList = RendererList;
					num3 = 0;
					goto IL_0077;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02d6;
				case 0:
					if (num3 < value.Count)
					{
						num = 5;
						break;
					}
					goto IL_02ca;
				case 5:
					array3 = value[num3];
					goto IL_02e2;
				case 7:
					array3 = ((Renderer)(renderer)).sharedMaterials;
					goto IL_02e2;
				case 11:
					result.matList.Add(array4);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0077;
				case 10:
					if (num3 < rendererList.Count)
					{
						num = 3;
						break;
					}
					return result;
				case 1:
					array = array2;
					array4 = new Material[array.Length];
					num2 = 0;
					goto IL_02d6;
				case 4:
					num = ((!(UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(null)) ? 15 : 13);
					break;
				case 3:
					renderer = rendererList[num3];
					if (Array.IndexOf(FaceRenderers, renderer) >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_02ca;
				case 13:
					array4[num2] = null;
					goto IL_0053;
				case 8:
					if (OrignalMatList.TryGetValue(CurrLodLevel, out value))
					{
						num = 0;
						break;
					}
					goto IL_02ca;
				case 2:
					num = ((num2 < array.Length) ? 4 : 11);
					break;
				case 15:
					{
						material = array[num2];
						num = ((UnityEngine.Object)(generateMatFunc(material)) != (UnityEngine.Object)(null) ? 14 : 12);
						break;
					}
					IL_02e2:
					array2 = array3;
					num = 1;
					break;
					IL_02ca:
					num = 7;
					break;
					IL_0053:
					num = 6;
					break;
					IL_02d6:
					num = 2;
					break;
					IL_0077:
					num = 10;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<GenerateMaterialsOverFrames>d__35))]
		private IEnumerator GenerateMaterialsOverFrames(List<PendingMatGenTask> pendingTasks, Action onComplete)
		{
			return new <GenerateMaterialsOverFrames>d__35(0)
			{
				<>4__this = this,
				pendingTasks = pendingTasks,
				onComplete = onComplete
			};
		}

		private void CompletePendingTasks(List<PendingMatGenTask> pendingTasks)
		{
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (pendingTasks.Count > 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
				PendingMatGenTask pendingMatGenTask = pendingTasks[ExprUtility.Multiply((-1691519837), (0))];
				pendingTasks.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
				((CharMateialTransfer)(this)).GenerateOneMaterial((pendingMatGenTask));
			}
		}

		private void GenerateOneMaterial(PendingMatGenTask task)
		{
			int num = 6;
			Shader shader = default;
			Material originalMat = default;
			Material value = default;
			Material material = default;
			Dictionary<Material, Material> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					shader = task.shaderFunc(originalMat);
					if ((UnityEngine.Object)(shader) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 3:
					num = 1;
					break;
				case 4:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00a4;
				case 0:
					if (task.generatedCache != null)
					{
						num = 5;
						break;
					}
					goto IL_00a4;
				default:
					originalMat = task.originalMat;
					if (!(UnityEngine.Object)(originalMat) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 9:
				{
					material = new Material(shader);
					((Material)(material)).CopyPropertiesFromMaterial((Material)(originalMat));
					((UnityEngine.Object)(material)).name = (string)(((UnityEngine.Object)(originalMat)).name + CopySuffix);
					Dictionary<Material, Material> generatedCache = task.generatedCache;
					if (generatedCache == null)
					{
						dictionary = generatedCache;
						num = 3;
					}
					else
					{
						dictionary = generatedCache;
						num = 7;
					}
					break;
				}
				case 7:
					dictionary.Add(originalMat, material);
					goto case 3;
				case 2:
					task.targetList[task.rendererIndex][task.matIndex] = value;
					return;
				case 5:
					if (task.generatedCache.TryGetValue(originalMat, out value))
					{
						num = 4;
						break;
					}
					goto IL_00a4;
				case 1:
					{
						task.targetList[task.rendererIndex][task.matIndex] = material;
						return;
					}
					IL_00a4:
					num = 8;
					break;
				}
			}
		}

		public void ApplyMalfunctionMats(bool useMalfuncion)
		{
			int num = ((!useMalfuncion) ? 0 : 2);
			ECharMaterialType eCharMaterialType = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (GenerateMalfunctionMatList[CurrLodLevel].Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_003e;
				case 2:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0122;
				case 4:
					((CharMateialTransfer)(this)).GenMalfunctionMatLists((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0081;
				case 1:
					((CharMateialTransfer)(this)).ForceCompleteMalfunctionGen();
					goto IL_0081;
				case 5:
					eCharMaterialType = (ECharMaterialType)num3;
					if (eCharMaterialType == CurrMaterialType)
					{
						return;
					}
					num = 7;
					break;
				default:
					num2 = 0;
					goto IL_0122;
				case 7:
					CurrMaterialType = eCharMaterialType;
					if (GenerateMalfunctionMatList.ContainsKey(CurrLodLevel))
					{
						num = 6;
						break;
					}
					goto IL_003e;
				case 3:
					{
						((CharMateialTransfer)(this)).ApplyRendererMaterials();
						return;
					}
					IL_003e:
					num = 4;
					break;
					IL_0081:
					num = 3;
					break;
					IL_0122:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}

		private void ApplyRendererMaterials()
		{
			int num = 9;
			List<Material[]> list = default;
			CharMaterialController charMaterialController = default;
			ECharMaterialType currMaterialType = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					list = OrignalMatList[CurrLodLevel];
					goto IL_00d4;
				case 2:
				{
					CharMaterialController charMaterialController2 = matController;
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 8;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 7;
					}
					break;
				}
				case 4:
					if (currMaterialType != (ECharMaterialType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_00d4;
					}
					num = 6;
					break;
				case 10:
					if (num2 < RendererList.Count)
					{
						num = 1;
						break;
					}
					goto IL_0054;
				case 8:
					return;
				case 1:
					if (num2 >= list.Count)
					{
						goto IL_0054;
					}
					num = 0;
					break;
				case 0:
					((Renderer)(RendererList[num2])).sharedMaterials = (list[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00be;
				default:
					list = null;
					currMaterialType = CurrMaterialType;
					num = ((currMaterialType == ECharMaterialType.Normal) ? 5 : 4);
					break;
				case 6:
					list = GenerateMalfunctionMatList[CurrLodLevel];
					goto IL_00d4;
				case 3:
					num2 = 0;
					goto IL_00be;
				case 7:
					{
						((CharMaterialController)(charMaterialController)).ResetHasApplyParams();
						return;
					}
					IL_00d4:
					if (list != null)
					{
						num = 3;
						break;
					}
					return;
					IL_00be:
					num = 10;
					break;
					IL_0054:
					num = 2;
					break;
				}
			}
		}

		public List<Renderer> GetMaterialTypeRenderer(CharMaterialController.MaterialType matType, bool onlyCurrentLod = false)
		{
			int num2 = default;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			CharMaterialController.CharacterRendererData[] array = default;
			List<Renderer> list = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			Renderer[] array2 = default;
						goto __obf_state_86_default;
			__obf_state_86_7:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005b;
			__obf_state_86_2:
				if ((UnityEngine.Object)(matController) == (UnityEngine.Object)(null))
				{
					return new List<Renderer>();
				}
				goto __obf_state_86_8;
			__obf_state_86_10:
				matController = ((UnityEngine.Component)(this)).GetComponent<CharMaterialController>();
				goto IL_0052;
			__obf_state_86_11:
				if (!(UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_86_1;
				}
				goto IL_01d8;
			__obf_state_86_9:
				if (num2 < array.Length)
				{
					goto __obf_state_86_3;
				}
				return list;
			__obf_state_86_6:
				list.Add(characterRendererData.renderer);
				goto IL_01d8;
			__obf_state_86_0:
				array = characterRenderers;
				num2 = 0;
				goto IL_005b;
			__obf_state_86_8:
				array2 = ((CharMaterialController)(matController)).GetCurrLodRenders();
				characterRenderers = matController.CharacterRenderers;
				list = new List<Renderer>();
				if (characterRenderers != null)
				{
					goto __obf_state_86_0;
				}
				return list;
			__obf_state_86_4:
				if (Array.IndexOf(array2, characterRendererData.renderer) >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto IL_010d;
				}
				goto IL_01d8;
			__obf_state_86_default:
				if ((UnityEngine.Object)(matController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_86_10;
				}
				goto IL_0052;
			__obf_state_86_1:
				if (characterRendererData.materialType == matType)
				{
					if (!onlyCurrentLod)
					{
						goto IL_010d;
					}
					if (array2 != null)
					{
						goto __obf_state_86_4;
					}
				}
				goto IL_01d8;
			__obf_state_86_3:
				{
					characterRendererData = array[num2];
					if (characterRendererData != null)
					{
						goto __obf_state_86_11;
					}
					goto IL_01d8;
				}
			IL_005b:
				goto __obf_state_86_9;
			IL_01d8:
				goto __obf_state_86_7;
			IL_010d:
				goto __obf_state_86_6;
			IL_0052:
				goto __obf_state_86_2;


		}

		internal bool IsMaterialRetained(Material material)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (CharMat2PDict.ContainsValue(material))
					{
						goto IL_002e;
					}
					num = 3;
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					if (!CharMat2PDict.ContainsKey(material))
					{
						num = 0;
						break;
					}
					goto IL_002e;
				case 3:
					{
						List<PendingMatGenTask>.Enumerator enumerator = PendingMalfunctionTasks.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c0:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_007e;
									}
									if ((UnityEngine.Object)(enumerator.Current.originalMat) == (UnityEngine.Object)(material))
									{
										num = 1;
										continue;
									}
									goto IL_00c0;
									continue;
									end_IL_007e:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)(1) != 0;
							case 0:
								return CharMateialTransfer.ContainsMaterial((Dictionary<int, List<Material[]>>)(GenerateMalfunctionMatList), (Material)(material));
							}
							num = ((!CharMateialTransfer.ContainsMaterial((Dictionary<int, List<Material[]>>)(OrignalMatList), (Material)(material))) ? 0 : 2);
						}
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		private static bool ContainsMaterial(Dictionary<int, List<Material[]>> lodMaterials, Material material)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<Material[]>>.ValueCollection.Enumerator enumerator = lodMaterials.Values.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							List<Material[]>.Enumerator enumerator2 = enumerator.Current.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00b6:
									int num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											return (byte)(1) != 0;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_005c;
										}
										if (Array.IndexOf(enumerator2.Current, material) >= ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 0;
											continue;
										}
										goto IL_00b6;
										continue;
										end_IL_005c:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							continue;
						}
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public bool ChangeMaterialByRenderer(Renderer renderer, string[] materialPaths)
		{
			int num = 6;
			int num2 = default;
			CharMaterialController charMaterialController2 = default;
			Material[] array = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018d;
				case 12:
					((CharMaterialController)(charMaterialController2)).ResetHasApplyParams();
					goto case 11;
				case 11:
					num = 7;
					break;
				case 1:
				{
					CharMaterialController charMaterialController = matController;
					if ((object)charMaterialController == null)
					{
						charMaterialController2 = charMaterialController;
						num = 11;
					}
					else
					{
						charMaterialController2 = charMaterialController;
						num = 12;
					}
					break;
				}
				case 4:
					array[num2] = ResManager.Load<Material>((string)(materialPaths[num2]));
					if ((UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_00e1;
				case 10:
					return (byte)(0) != 0;
				case 2:
					num = ((num2 < materialPaths.Length) ? 4 : 0);
					break;
				case 3:
					array = new Material[materialPaths.Length];
					num2 = 0;
					goto IL_018d;
				case 9:
					Log.Error((string)(ZString.Format((string)("加载材质失败: {0}"), (string)(materialPaths[num2]))));
					goto IL_00e1;
				default:
					num = ((!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) && materialPaths != null) ? 3 : 10);
					break;
				case 8:
					matController = ((UnityEngine.Component)(this)).GetComponent<CharMaterialController>();
					goto IL_0103;
				case 0:
					((Renderer)(renderer)).sharedMaterials = (array);
					if ((UnityEngine.Object)(matController) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0103;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_0103:
					num = 1;
					break;
					IL_00e1:
					num = 5;
					break;
					IL_018d:
					num = 2;
					break;
				}
			}
		}

		public bool ChangeMaterialByRenderer(Renderer renderer, string materialPath, int index)
		{
			int num = 6;
			Material material = default;
			Material[] array = default;
			CharMaterialController charMaterialController2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = 5;
					break;
				case 7:
					material = ResManager.Load<Material>((string)(materialPath));
					num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 12 : 2);
					break;
				case 13:
					if (index >= array.Length)
					{
						goto IL_00ac;
					}
					num = 11;
					break;
				case 12:
					array = ((Renderer)(renderer)).sharedMaterials;
					if (index >= 0)
					{
						num = 13;
						break;
					}
					goto IL_00ac;
				case 9:
					((CharMaterialController)(charMaterialController2)).ResetHasApplyParams();
					goto case 1;
				default:
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_018b;
				case 2:
					Log.Error((string)(ZString.Format((string)("加载材质失败: {0}"), (string)(materialPath))));
					return (byte)(0) != 0;
				case 11:
					array[index] = material;
					((Renderer)(renderer)).sharedMaterials = (array);
					if ((UnityEngine.Object)(matController) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_016d;
				case 10:
				{
					CharMaterialController charMaterialController = matController;
					if ((object)charMaterialController == null)
					{
						charMaterialController2 = charMaterialController;
						num = 1;
					}
					else
					{
						charMaterialController2 = charMaterialController;
						num = 9;
					}
					break;
				}
				case 3:
					matController = ((UnityEngine.Component)(this)).GetComponent<CharMaterialController>();
					goto IL_016d;
				case 8:
					Log.Error((string)(ZString.Format((string)("材质槽位越界: index={0}, 长度={1}"), (index), (array.Length))));
					return (byte)(0) != 0;
				case 0:
					if (!string.IsNullOrEmpty(materialPath))
					{
						num = 7;
						break;
					}
					goto IL_018b;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00ac:
					num = 8;
					break;
					IL_016d:
					num = 10;
					break;
					IL_018b:
					num = 4;
					break;
				}
			}
		}

		public unsafe void ChangeCharMaterial(bool is2P)
		{
			int num = 1;
			CharMaterialController charMaterialController3 = default;
			ECharMaterialType currMaterialType = default;
			Dictionary<int, Renderer[]> dictionary = default;
			int num2 = default;
			KeyValuePair<int, Renderer[]> current = default;
			Material[] array = default;
			int num3 = default;
			Material material = default;
			bool flag2 = default;
			Renderer current2 = default;
			CharMatIDParamsMono charMatIDParamsMono = default;
			Material material2 = default;
			CharMateialTransfer charMateialTransfer5 = default;
			object obj4 = default;
			object obj3 = default;
			CharMateialTransfer charMateialTransfer4 = default;
			CharMateialTransfer charMateialTransfer2 = default;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 10:
					num4 = (MatIDParamsMonoManager.isActive ? 1 : 0);
					goto IL_01f6;
				case 4:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f6;
				case 7:
					((CharMaterialController)(charMaterialController3)).ResetHasApplyParams();
					goto case 2;
				default:
					UnityEngine.Debug.Log(($"CharMaterialTransfer.ChangeCharMaterial {((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name}, is2P = {is2P}"));
					currMaterialType = CurrMaterialType;
					if (currMaterialType != ECharMaterialType.Normal)
					{
						num = 6;
						break;
					}
					goto IL_012f;
				case 2:
					num = 3;
					break;
				case 9:
					((CharMateialTransfer)(this)).ApplyRendererMaterials();
					goto IL_012f;
				case 12:
					dictionary.Add(CurrLodLevel, RendererList.ToArray());
					goto IL_01ce;
				case 5:
					dictionary = new Dictionary<int, Renderer[]>();
					if ((UnityEngine.Object)(matController) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto case 2;
				case 11:
				{
					dictionary = ((CharMaterialController)(matController)).GetLodRenderers();
					CharMaterialController charMaterialController4 = matController;
					if ((object)charMaterialController4 == null)
					{
						charMaterialController3 = charMaterialController4;
						num = 2;
					}
					else
					{
						charMaterialController3 = charMaterialController4;
						num = 7;
					}
					break;
				}
				case 6:
					CurrMaterialType = (ECharMaterialType)(0);
					if (OrignalMatList.ContainsKey(CurrLodLevel))
					{
						num = 9;
						break;
					}
					goto IL_012f;
				case 3:
					if (dictionary.Count == 0)
					{
						num = 12;
						break;
					}
					goto IL_01ce;
				case 8:
					num = ((!Application.isPlaying) ? 4 : 10);
					break;
				case 0:
					{
						bool flag = (byte)num2 != 0;
						Dictionary<int, Renderer[]>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0482:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_0463;
										}
										switch (0)
										{
										}
										current = enumerator.Current;
										((CharMateialTransfer)(this)).CollectTransferRenderers((current.Value));
										List<Renderer>.Enumerator enumerator2 = RendererList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0318:
												num = 5;
												while (true)
												{
													switch (num)
													{
													case 1:
														array[num3] = material;
														flag2 = (byte)(1) != 0;
														if (flag)
														{
															num = 0;
															continue;
														}
														goto IL_02d5;
													case 0:
														if (((UnityEngine.Component)(current2)).TryGetComponent(out *(CharMatIDParamsMono*)((UIntPtr)(&charMatIDParamsMono))))
														{
															num = 9;
															continue;
														}
														goto IL_02d5;
													case 7:
														((Renderer)(current2)).sharedMaterials = (array);
														break;
													case 9:
														((CharMatIDParamsMono)(charMatIDParamsMono)).RefreshShadowColorsFromMaterial((num3), (Material)(material));
														goto IL_02d5;
													default:
														current2 = enumerator2.Current;
														array = ((Renderer)(current2)).sharedMaterials;
														if (array != null)
														{
															num = 4;
															continue;
														}
														break;
													case 4:
														flag2 = (byte)(0) != 0;
														num3 = 0;
														goto IL_038a;
													case 2:
														num3 = ExprUtility.Add((num3), (1));
														goto IL_038a;
													case 6:
														if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(material2))
														{
															num = 1;
															continue;
														}
														goto IL_02d5;
													case 5:
														if (enumerator2.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_0266;
													case 8:
														material2 = array[num3];
														material = ((CharMateialTransfer)(this)).GetReplaceMatName((Material)(material2), ((is2P ? ((byte)1) : ((byte)0))) != 0);
														if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
														{
															num = 6;
															continue;
														}
														goto IL_02d5;
													case 10:
														{
															if (num3 >= array.Length)
															{
																if (flag2)
																{
																	num = 7;
																	continue;
																}
																break;
															}
															num = 8;
															continue;
														}
														IL_02d5:
														num = 2;
														continue;
														IL_038a:
														num = 10;
														continue;
													}
													goto IL_0318;
													continue;
													end_IL_0266:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										num = 1;
										continue;
									}
									}
									((CharMateialTransfer)(this)).ReCollectGeneratMaterials((current.Key), (List<Renderer>)(RendererList));
									goto IL_0482;
									continue;
									end_IL_0463:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 2;
						while (true)
						{
							CharMateialTransfer charMateialTransfer3;
							object obj2;
							CharMateialTransfer charMateialTransfer;
							object obj;
							switch (num)
							{
							case 4:
								charMateialTransfer3 = charMateialTransfer5;
								obj2 = obj4;
								if (obj2 == null)
								{
									obj3 = obj2;
									charMateialTransfer4 = charMateialTransfer3;
									num = 6;
									break;
								}
								goto IL_060a;
							case 6:
								charMateialTransfer3 = charMateialTransfer4;
								obj2 = dictionary[CurrLodLevel];
								goto IL_060a;
							case 3:
								((CharMateialTransfer)(this)).GenMalfunctionMatLists((((byte)(1))) != 0, (((byte)(1))) != 0);
								CurrMaterialType = currMaterialType;
								((CharMateialTransfer)(this)).ApplyRendererMaterials();
								return;
							case 0:
								charMateialTransfer = charMateialTransfer2;
								obj = null;
								goto IL_05ea;
							case 1:
								((CharMateialTransfer)(charMateialTransfer4)).CollectTransferRenderers(((Renderer[])obj3));
								num = ((currMaterialType == (ECharMaterialType)(1)) ? 3 : 7);
								break;
							default:
							{
								CharMaterialController charMaterialController2 = matController;
								if ((object)charMaterialController2 == null)
								{
									charMaterialController = charMaterialController2;
									charMateialTransfer2 = this;
									num = 0;
								}
								else
								{
									charMaterialController = charMaterialController2;
									charMateialTransfer2 = this;
									num = 5;
								}
								break;
							}
							case 5:
								charMateialTransfer = charMateialTransfer2;
								obj = ((CharMaterialController)(charMaterialController)).GetCurrLodRenders();
								goto IL_05ea;
							case 7:
								{
									((CharMateialTransfer)(this)).GenMalfunctionMatLists((((byte)(1))) != 0, (((byte)(0))) != 0);
									return;
								}
								IL_060a:
								obj3 = obj2;
								charMateialTransfer4 = charMateialTransfer3;
								num = 1;
								break;
								IL_05ea:
								obj4 = obj;
								charMateialTransfer5 = charMateialTransfer;
								num = 4;
								break;
							}
						}
					}
					IL_01ce:
					num = 8;
					break;
					IL_01f6:
					num2 = num4;
					num = 0;
					break;
					IL_012f:
					num = 5;
					break;
				}
			}
		}

		private Material GetReplaceMatName(Material currMat, bool to2P)
		{
			int num = 1;
			string text = default;
			Material value = default;
			string text4 = default;
			string text3 = default;
			Material value2 = default;
			KeyValuePair<Material, Material> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(currMat) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 0;
					break;
				case 0:
				{
					string text2 = "_2P";
					text = ((UnityEngine.Object)(currMat)).name.Replace("(Clone)", "").Replace("(Instance)", "")
						.Replace(" ", "");
					bool flag = text.Contains(text2);
					if (ExprUtility.And((flag ? 1 : 0), (to2P ? 1 : 0)) != 0 || (!flag && !to2P))
					{
						return null;
					}
					if (!to2P)
					{
						num = 2;
						break;
					}
					num = 8;
					while (true)
					{
						switch (num)
						{
						case 14:
						{
							Material material = new Material(value);
							((UnityEngine.Object)(material)).name = (string)(text4);
							CharMat2PByNameDict[text4] = material;
							value = material;
							goto IL_03e7;
						}
						case 9:
							CharMat2PDict.Add(currMat, null);
							return null;
						default:
							num = ((!CharMat2PDict.TryGetValue(currMat, out value)) ? 6 : 0);
							continue;
						case 12:
							UnityEngine.Debug.Log(("CharMaterialTransfer.GetReplaceMatName " + text3 + " no exist."));
							break;
						case 6:
							text3 = ZString.Format((string)("Mat/{0}{1}.mat"), (string)(text), (string)(text2));
							num = ((!ResManager.AssetExist((string)(text3))) ? 4 : 10);
							continue;
						case 1:
							value = value2;
							goto IL_03e7;
						case 5:
							if ((UnityEngine.Object)(value2) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							goto IL_03f3;
						case 0:
							if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
							{
								return currMat;
							}
							return value;
						case 10:
							value = ResManager.Load<Material>((string)(text3), (UnityEngine.Component)(this));
							if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
							{
								num = 11;
								continue;
							}
							goto IL_02dd;
						case 3:
							if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
							{
								num = 7;
								continue;
							}
							goto IL_0316;
						case 4:
							if (text3.Contains("Body"))
							{
								num = 12;
								continue;
							}
							break;
						case 7:
							if (Application.isPlaying)
							{
								num = 13;
								continue;
							}
							goto IL_03e7;
						case 13:
							text4 = ((UnityEngine.Object)(value)).name;
							if (CharMat2PByNameDict.TryGetValue(text4, out value2))
							{
								num = 5;
								continue;
							}
							goto IL_03f3;
						case 11:
							UnityEngine.Debug.LogError(("targetMat == null, " + text3));
							goto IL_02dd;
						case 2:
							{
								CharMat2PDict.Add(currMat, value);
								goto IL_0316;
							}
							IL_03f3:
							num = 14;
							continue;
							IL_03e7:
							num = 2;
							continue;
							IL_0316:
							return value;
							IL_02dd:
							num = 3;
							continue;
						}
						num = 9;
					}
				}
				case 2:
				{
					Dictionary<Material, Material>.Enumerator enumerator = CharMat2PDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0132:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Value) != (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									return current.Key;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00cf;
								case 0:
									if (((UnityEngine.Object)(current.Value)).name == text)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_0132;
								continue;
								end_IL_00cf:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return null;
				}
				}
			}
		}

		private void ReCollectGeneratMaterials(int lodLevel, List<Renderer> lodRenderers)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!OrignalMatList.ContainsKey(lodLevel))
					{
						return;
					}
					break;
				case 0:
				{
					OrignalMatList[lodLevel].Clear();
					List<Renderer>.Enumerator enumerator = lodRenderers.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							Material[] item = ((Renderer)(enumerator.Current)).sharedMaterials;
							OrignalMatList[lodLevel].Add(item);
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void OnLodRendererChange(Renderer[] renderers, int currLod)
		{
						goto __obf_state_87_default;
			__obf_state_87_4:
				CurrLodLevel = currLod;
				((CharMateialTransfer)(this)).InitOrginalRenderers((renderers));
				if (CurrMaterialType != ECharMaterialType.Normal)
				{
					goto __obf_state_87_5;
				}
				goto IL_002e;
			__obf_state_87_0:
				if (HasInit)
				{
					return;
				}
				goto IL_00e0;
			__obf_state_87_5:
				if (CurrMaterialType == (ECharMaterialType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_87_2;
				}
				goto IL_002e;
			__obf_state_87_default:
				if (CurrLodLevel == currLod)
				{
					goto __obf_state_87_0;
				}
				goto IL_00e0;
			__obf_state_87_2:
				((CharMateialTransfer)(this)).GenMalfunctionMatLists((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((((nuint)FaceRenderers.LongLength > (nuint)(0)) ? ((byte)1) : ((byte)0))) != 0);
				goto IL_002e;
			__obf_state_87_1:
				{
					((CharMateialTransfer)(this)).ApplyRendererMaterials();
					return;
				}
			IL_002e:
				goto __obf_state_87_1;
			IL_00e0:
				goto __obf_state_87_4;


		}

		public static void TryChangeObjectColor2P(GameObject go, bool is2P)
		{
			Material[] array2 = default;
			int num3 = default;
			Material material = default;
			Renderer[] array = default;
			int num2 = default;
			Material[] array3 = default;
						goto __obf_state_88_default;
			__obf_state_88_11:
				array2[num3] = material;
				goto IL_00b5;
			__obf_state_88_4:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_0082;
			__obf_state_88_7:
				if (!(array[num2] is SkinnedMeshRenderer))
				{
					goto IL_008e;
				}
				goto IL_01a4;
			__obf_state_88_2:
				if (num3 < array3.Length)
				{
					goto __obf_state_88_0;
				}
				if (array2 != null)
				{
					goto __obf_state_88_10;
				}
				goto IL_008e;
			__obf_state_88_6:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_88_8;
			__obf_state_88_default:
				if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					goto __obf_state_88_5;
				}
				return;
			__obf_state_88_5:
				array = ((GameObject)(go)).GetComponentsInChildren<Renderer>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01ea;
			__obf_state_88_8:
				if (!(array[num2] is MeshRenderer))
				{
					goto __obf_state_88_7;
				}
				goto IL_01a4;
			__obf_state_88_0:
				material = CharMateialTransfer.GetObjectReplaceMat((Material)(array3[num3]), ((is2P ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto IL_00b5;
				}
				if (array2 == null)
				{
					goto __obf_state_88_9;
				}
				goto IL_00c6;
			__obf_state_88_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_01ea;
			__obf_state_88_9:
				array2 = (Material[])array3.Clone();
				goto IL_00c6;
			__obf_state_88_12:
				array3 = ((Renderer)(array[num2])).sharedMaterials;
				array2 = null;
				num3 = 0;
				goto IL_0082;
			__obf_state_88_10:
				{
					((Renderer)(array[num2])).sharedMaterials = (array2);
					goto IL_008e;
				}
			IL_00c6:
				goto __obf_state_88_11;
			IL_01a4:
				goto __obf_state_88_12;
			IL_01ea:
				goto __obf_state_88_6;
			IL_008e:
				goto __obf_state_88_1;
			IL_0082:
				goto __obf_state_88_2;
			IL_00b5:
				goto __obf_state_88_4;


		}

		private static Material GetObjectReplaceMat(Material currMat, bool to2P)
		{
			string text = default;
			object obj2 = default;
			string text2 = default;
			KeyValuePair<Material, Material> current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = CharMateialTransfer.GetObjectMatName((Material)(currMat));
					if (text.Contains("_2P") != to2P)
					{
						if (!to2P)
						{
							num = 2;
							break;
						}
						num = 0;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 2:
							{
								Material value = (Material)obj2;
								ObjectMat2PMap[currMat] = value;
								return value;
							}
							case 3:
								obj = ResManager.Load<Material>((string)(text2));
								break;
							case 1:
								text2 = ZString.Format((string)("Mat/{0}_2P.mat"), (string)(text));
								if (!ResManager.AssetExist((string)(text2)))
								{
									obj = null;
									break;
								}
								num = 3;
								continue;
							default:
							{
								if (!ObjectMat2PMap.TryGetValue(currMat, out var value))
								{
									num = 1;
									continue;
								}
								return value;
							}
							}
							obj2 = obj;
							num = 2;
						}
					}
					return null;
				default:
					if (!(UnityEngine.Object)(currMat) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return null;
				case 2:
				{
					Dictionary<Material, Material>.Enumerator enumerator = ObjectMat2PMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010f:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									return current.Key;
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Value) != (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0086;
								case 3:
									if (CharMateialTransfer.GetObjectMatName((Material)(current.Value)) == text)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_010f;
								continue;
								end_IL_0086:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return null;
				}
				}
			}
		}

		private static string GetObjectMatName(Material mat)
		{
			return ((UnityEngine.Object)(mat)).name.Replace("(Clone)", "").Replace("(Instance)", "")
				.Replace(" ", "");
		}
	}
}
