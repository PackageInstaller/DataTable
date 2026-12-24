namespace StoryFlowSequencer
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public sealed class StoryFlowSceneManager : StoryFlowSingletonManagerBase<StoryFlowSceneManager>
	{
		[Serializable]
		public sealed class PostprocessTemplateInfo
		{
			public int templateID;

			public GameObject templateInstance;

			public readonly List<object> owners = new List<object>();

			public bool hasOwner(object owner)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = 0;
						goto IL_0045;
					case 0:
						num = ((owners[num2] == owner) ? 3 : 4);
						break;
					case 3:
						return (byte)(1) != 0;
					case 5:
						num = ((num2 >= owners.Count) ? 2 : 0);
						break;
					case 4:
						num2 += 1;
						goto IL_0045;
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_0045:
						num = 5;
						break;
					}
				}
			}

			public bool AddOwner(object owner)
			{
				int num;
				if (owner != null)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0028;
				IL_0028:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 1:
						owners.Add(owner);
						return (byte)(1) != 0;
					}
					if (!((StoryFlowSceneManager.PostprocessTemplateInfo)(this)).hasOwner((owner)))
					{
						num = 1;
						continue;
					}
					break;
				}
				goto IL_0028;
			}

			public int RemoveOwner(object owner)
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						owners.RemoveAt(num2);
						goto IL_0026;
					case 4:
						if (num2 < owners.Count)
						{
							num = 2;
							break;
						}
						goto IL_0026;
					default:
						num2 = 0;
						goto IL_0036;
					case 0:
						num2 += 1;
						goto IL_0036;
					case 2:
						num = ((owners[num2] != owner) ? 0 : 5);
						break;
					case 3:
						{
							return owners.Count;
						}
						IL_0026:
						num = 3;
						break;
						IL_0036:
						num = 4;
						break;
					}
				}
			}
		}

		private struct BorrowedSceneObjectSnapshot
		{
			public bool activeSelf;

			public Vector3 localPosition;

			public Quaternion localRotation;

			public Vector3 localScale;
		}

		public struct StoryFlowSceneAnchorEntry
		{
			public string name;

			public Transform transform;
		}

		private const string ManagerObjectName = "StoryFlowSceneManager";

		private List<PostprocessTemplateInfo> postprocessTemplates;

		private readonly Dictionary<GameObject, BorrowedSceneObjectSnapshot> _borrowedSceneObjects = new Dictionary<GameObject, BorrowedSceneObjectSnapshot>();

		private string _currentSceneAnchorName;

		private StoryFlowClipIdentity _currentSceneAnchorSource;

		private int _currentSceneAnchorScopeId = -2147483648;

		private Dictionary<string, Transform> _sceneAnchorCache;

		private int _sceneAnchorCacheScopeId = -2147483648;

		public int borrowedSceneObjectCount => _borrowedSceneObjects.Count;

		public static Func<IReadOnlyList<StoryFlowSceneAnchorEntry>> sceneAnchorProvider { get; set; }

		public string currentSceneAnchorName => _currentSceneAnchorName;

		public StoryFlowClipIdentity currentSceneAnchorSource => _currentSceneAnchorSource;

		public int sceneAnchorCacheCount
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 1:
						return _sceneAnchorCache.Count;
					}
					num = ((_sceneAnchorCache == null) ? 0 : 1);
				}
			}
		}

		public static StoryFlowSceneManager EnsureInstance()
		{
			return StoryFlowSingletonManagerBase<StoryFlowSceneManager>.EnsureManagerInstance((string)("StoryFlowSceneManager"));
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void RecoverInstanceAfterDomainReload()
		{
			StoryFlowSingletonManagerBase<StoryFlowSceneManager>.TryRecoverExisting(out var _);
		}

		private PostprocessTemplateInfo FindPostprocessTemplate(int templateID)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return postprocessTemplates[num2];
				case 2:
					if (num2 < postprocessTemplates.Count)
					{
						num = 4;
						break;
					}
					return null;
				case 3:
					num2 += 1;
					goto IL_003b;
				default:
					if (postprocessTemplates == null)
					{
						return null;
					}
					num = 0;
					break;
				case 4:
					num = ((postprocessTemplates[num2].templateID == templateID) ? 1 : 3);
					break;
				case 0:
					{
						num2 = 0;
						goto IL_003b;
					}
					IL_003b:
					num = 2;
					break;
				}
			}
		}

		public bool IsPostprocessTemplateRegistered(int templateID)
		{
			int num = 0;
			PostprocessTemplateInfo postprocessTemplateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null);
				case 1:
					return (byte)(0) != 0;
				}
				postprocessTemplateInfo = ((StoryFlowSceneManager)(this)).FindPostprocessTemplate((templateID));
				num = ((postprocessTemplateInfo == null) ? 1 : 2);
			}
		}

		public void ReusePostprocessTemplate(int templateID, object owner, bool normalize = true)
		{
			int num = 1;
			PostprocessTemplateInfo postprocessTemplateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(postprocessTemplateInfo.templateInstance) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((StoryFlowSceneManager.PostprocessTemplateInfo)(postprocessTemplateInfo)).AddOwner((owner));
					((StoryFlowSceneManager)(this)).ActivatePostprocessTemplate((GameObject)(postprocessTemplateInfo.templateInstance), ((normalize ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				postprocessTemplateInfo = ((StoryFlowSceneManager)(this)).FindPostprocessTemplate((templateID));
				if (postprocessTemplateInfo == null)
				{
					return;
				}
				num = 0;
			}
		}

		public void RegisterPostprocessTemplate(int templateID, object owner, GameObject templateInstance, bool normalize = true, bool onlyOne = false)
		{
			if (owner == null)
			{
				return;
			}
			int num = 10;
			int num2 = default;
			PostprocessTemplateInfo postprocessTemplateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				default:
					if ((UnityEngine.Object)(templateInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 5:
					postprocessTemplates = new List<PostprocessTemplateInfo>();
					goto IL_0212;
				case 7:
					if (postprocessTemplates == null)
					{
						num = 5;
						break;
					}
					goto IL_0212;
				case 9:
					postprocessTemplateInfo = ((StoryFlowSceneManager)(this)).FindPostprocessTemplate((templateID));
					if (onlyOne)
					{
						num = 11;
						break;
					}
					goto IL_00c5;
				case 4:
					num = ((num2 >= postprocessTemplates.Count) ? 1 : 8);
					break;
				case 0:
					if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01bd;
				case 13:
					postprocessTemplateInfo.templateInstance = templateInstance;
					postprocessTemplateInfo.owners.Clear();
					((StoryFlowSceneManager.PostprocessTemplateInfo)(postprocessTemplateInfo)).AddOwner((owner));
					goto IL_00e9;
				case 1:
					postprocessTemplates.Clear();
					postprocessTemplateInfo = null;
					goto IL_00c5;
				case 8:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(postprocessTemplates[num2].templateInstance));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				case 6:
					if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(templateInstance))
					{
						num = 12;
						break;
					}
					goto IL_01bd;
				case 3:
				{
					PostprocessTemplateInfo postprocessTemplateInfo2 = new PostprocessTemplateInfo
					{
						templateID = templateID,
						templateInstance = templateInstance
					};
					((StoryFlowSceneManager.PostprocessTemplateInfo)(postprocessTemplateInfo2)).AddOwner((owner));
					postprocessTemplates.Add(postprocessTemplateInfo2);
					goto IL_00e9;
				}
				case 12:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(postprocessTemplateInfo.templateInstance));
					goto IL_01bd;
				case 2:
					{
						((StoryFlowSceneManager)(this)).ActivatePostprocessTemplate((GameObject)(templateInstance), ((normalize ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_004b:
					num = 4;
					break;
					IL_00e9:
					num = 2;
					break;
					IL_01bd:
					num = 13;
					break;
					IL_0212:
					num = 9;
					break;
					IL_00c5:
					num = ((postprocessTemplateInfo != null) ? 0 : 3);
					break;
				}
			}
		}

		private void ActivatePostprocessTemplate(GameObject templateInstance, bool normalize = true)
		{
						goto __obf_state_181_default;
			__obf_state_181_1:
				((Transform)(((GameObject)(templateInstance)).transform)).position = (Vector3.zero);
				((Transform)(((GameObject)(templateInstance)).transform)).rotation = (Quaternion.identity);
				((Transform)(((GameObject)(templateInstance)).transform)).localScale = (Vector3.one);
				return;
			__obf_state_181_default:
				if ((UnityEngine.Object)(templateInstance) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_181_2;
			__obf_state_181_2:
				((Transform)(((GameObject)(templateInstance)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
				((GameObject)(templateInstance)).SetActive((((byte)(0))) != 0);
				((GameObject)(templateInstance)).SetActive((((byte)(1))) != 0);
				if (normalize)
				{
					goto __obf_state_181_1;
				}
				return;


		}

		public StoryFlowPostprocessTemplateDebugSnapshot[] GetPostprocessTemplateDebugSnapshot()
		{
			int num = 7;
			StoryFlowPostprocessTemplateDebugSnapshot[] array5 = default;
			int num9 = default;
			int num11 = default;
			StoryFlowPostprocessTemplateDebugSnapshot[] array8 = default;
			int num16 = default;
			int templateID = default;
			object instanceName = default;
			int isActive = default;
			PostprocessTemplateInfo postprocessTemplateInfo = default;
			int num12 = default;
			StoryFlowPostprocessTemplateDebugSnapshot[] array3 = default;
			int num7 = default;
			int num6 = default;
			object obj3 = default;
			GameObject templateInstance = default;
			StoryFlowPostprocessTemplateDebugSnapshot[] array6 = default;
			StoryFlowPostprocessTemplateDebugSnapshot[] array2 = default;
			int num3 = default;
			int num5 = default;
			object obj2 = default;
			while (true)
			{
				StoryFlowPostprocessTemplateDebugSnapshot[] array4;
				int num8;
				int num10;
				string text;
				StoryFlowPostprocessTemplateDebugSnapshot[] array7;
				int num13;
				int num14;
				object obj4;
				int num15;
				switch (num)
				{
				case 10:
					array4 = array5;
					num8 = num9;
					num10 = num11;
					text = string.Empty;
					goto IL_01ce;
				case 0:
					array8[num16] = new StoryFlowPostprocessTemplateDebugSnapshot(templateID, (string)instanceName, (byte)isActive != 0, postprocessTemplateInfo.owners.Count);
					num12 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009f;
				case 3:
					array7 = array3;
					num13 = num7;
					num14 = num6;
					obj4 = obj3;
					num15 = 0;
					goto IL_020a;
				case 6:
				{
					postprocessTemplateInfo = postprocessTemplates[num12];
					templateInstance = postprocessTemplateInfo.templateInstance;
					StoryFlowPostprocessTemplateDebugSnapshot[] array9 = array6;
					int num17 = num12;
					int templateID2 = postprocessTemplateInfo.templateID;
					if (!(UnityEngine.Object)(templateInstance) != (UnityEngine.Object)(null))
					{
						num11 = templateID2;
						num9 = num17;
						array5 = array9;
						num = 10;
					}
					else
					{
						num11 = templateID2;
						num9 = num17;
						array5 = array9;
						num = 9;
					}
					break;
				}
				default:
					if (postprocessTemplates != null)
					{
						num = 8;
						break;
					}
					goto IL_0102;
				case 5:
					array7 = array3;
					num13 = num7;
					num14 = num6;
					obj4 = obj3;
					num15 = (((GameObject)(templateInstance)).activeSelf ? 1 : 0);
					goto IL_020a;
				case 8:
					if (postprocessTemplates.Count != 0)
					{
						num = 4;
						break;
					}
					goto IL_0102;
				case 9:
					array4 = array5;
					num8 = num9;
					num10 = num11;
					text = ((UnityEngine.Object)(templateInstance)).name;
					goto IL_01ce;
				case 4:
					array6 = new StoryFlowPostprocessTemplateDebugSnapshot[postprocessTemplates.Count];
					num12 = 0;
					goto IL_009f;
				case 1:
					if (num12 < postprocessTemplates.Count)
					{
						num = 6;
						break;
					}
					return array6;
				case 2:
					{
						StoryFlowPostprocessTemplateDebugSnapshot[] array = array2;
						int num2 = num3;
						int num4 = num5;
						object obj = obj2;
						if ((UnityEngine.Object)(templateInstance) != (UnityEngine.Object)(null))
						{
							obj3 = obj;
							num6 = num4;
							num7 = num2;
							array3 = array;
							num = 5;
						}
						else
						{
							obj3 = obj;
							num6 = num4;
							num7 = num2;
							array3 = array;
							num = 3;
						}
						break;
					}
					IL_01ce:
					obj2 = text;
					num5 = num10;
					num3 = num8;
					array2 = array4;
					num = 2;
					break;
					IL_020a:
					isActive = num15;
					instanceName = obj4;
					templateID = num14;
					num16 = num13;
					array8 = array7;
					num = 0;
					break;
					IL_009f:
					num = 1;
					break;
					IL_0102:
					return StoryFlowPostprocessTemplateDebugSnapshot.Empty;
				}
			}
		}

		public bool UnregisterPostprocessTemplate(int templateID, object owner, bool destroy = false)
		{
			int num = 2;
			PostprocessTemplateInfo postprocessTemplateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 0:
					postprocessTemplates.Remove(postprocessTemplateInfo);
					goto IL_010a;
				case 9:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(postprocessTemplateInfo.templateInstance));
					goto IL_0152;
				case 4:
					if ((UnityEngine.Object)(postprocessTemplateInfo.templateInstance) != (UnityEngine.Object)(null))
					{
						num = ((!destroy) ? 7 : 9);
						break;
					}
					goto IL_0152;
				case 8:
					num = ((((StoryFlowSceneManager.PostprocessTemplateInfo)(postprocessTemplateInfo)).RemoveOwner((owner)) <= 0) ? 4 : 6);
					break;
				default:
					postprocessTemplateInfo = ((StoryFlowSceneManager)(this)).FindPostprocessTemplate((templateID));
					if (postprocessTemplateInfo != null)
					{
						num = 5;
						break;
					}
					goto IL_00aa;
				case 7:
					((GameObject)(postprocessTemplateInfo.templateInstance)).SetActive((((byte)(0))) != 0);
					goto IL_0152;
				case 5:
					if (!((StoryFlowSceneManager.PostprocessTemplateInfo)(postprocessTemplateInfo)).hasOwner((owner)))
					{
						goto IL_00aa;
					}
					num = 8;
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_010a:
					num = 3;
					break;
					IL_00aa:
					num = 1;
					break;
					IL_0152:
					if (destroy)
					{
						num = 0;
						break;
					}
					goto IL_010a;
				}
			}
		}

		public void BorrowSceneObject(GameObject sceneObject)
		{
						goto __obf_state_182_default;
			__obf_state_182_2:
				if (!_borrowedSceneObjects.ContainsKey(sceneObject))
				{
					goto __obf_state_182_1;
				}
				return;
			__obf_state_182_default:
				if (!(UnityEngine.Object)(sceneObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_182_2;
				}
				return;
			__obf_state_182_1:
				_borrowedSceneObjects[sceneObject] = new BorrowedSceneObjectSnapshot
				{
					activeSelf = ((GameObject)(sceneObject)).activeSelf,
					localPosition = ((Transform)(((GameObject)(sceneObject)).transform)).localPosition,
					localRotation = ((Transform)(((GameObject)(sceneObject)).transform)).localRotation,
					localScale = ((Transform)(((GameObject)(sceneObject)).transform)).localScale
				};
				return;


		}

		public void ReturnAllSceneObjects()
		{
			switch (0)
			{
			}
			Dictionary<GameObject, BorrowedSceneObjectSnapshot>.Enumerator enumerator = _borrowedSceneObjects.GetEnumerator();
			try
			{
				GameObject key = default;
				KeyValuePair<GameObject, BorrowedSceneObjectSnapshot> keyValuePair = default;
				while (true)
				{
					IL_0045:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							((GameObject)(key)).SetActive(((keyValuePair.Value.activeSelf ? ((byte)1) : ((byte)0))) != 0);
							((Transform)(((GameObject)(key)).transform)).localPosition = (keyValuePair.Value.localPosition);
							((Transform)(((GameObject)(key)).transform)).localRotation = (keyValuePair.Value.localRotation);
							((Transform)(((GameObject)(key)).transform)).localScale = (keyValuePair.Value.localScale);
							break;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_002e;
						default:
							keyValuePair = enumerator.Current;
							key = keyValuePair.Key;
							if (!(UnityEngine.Object)(key) == (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							break;
						}
						goto IL_0045;
						continue;
						end_IL_002e:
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
			_borrowedSceneObjects.Clear();
		}

		public unsafe void SubmitSceneAnchor(string anchorName, StoryFlowClipIdentity source)
		{
						goto __obf_state_183_default;
			__obf_state_183_default:
				if (string.Equals(anchorName, _currentSceneAnchorName, (StringComparison)(4)))
				{
					goto __obf_state_183_2;
				}
				goto IL_003e;
			__obf_state_183_2:
				if (((StoryFlowClipIdentity*)((nint)(&source)))->Equals((_currentSceneAnchorSource)))
				{
					return;
				}
				goto IL_003e;
			__obf_state_183_1:
				{
					_currentSceneAnchorName = anchorName;
					_currentSceneAnchorSource = source;
					_currentSceneAnchorScopeId = source.cutsceneScopeId;
					return;
				}
			IL_003e:
				goto __obf_state_183_1;


		}

		public void CollectSceneAnchorDebugEntries(List<StoryFlowSceneAnchorEntry> results)
		{
			if (results == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				((StoryFlowSceneManager)(this)).EnsureSceneAnchorCache();
				Dictionary<string, Transform>.Enumerator enumerator = _sceneAnchorCache.GetEnumerator();
				try
				{
					while (true)
					{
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
								return;
							}
							break;
						}
						KeyValuePair<string, Transform> keyValuePair = enumerator.Current;
						results.Add(new StoryFlowSceneAnchorEntry
						{
							name = keyValuePair.Key,
							transform = keyValuePair.Value
						});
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
		}

		public bool TryGetSceneAnchor(string anchorName, out Transform anchor)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(anchor) != (UnityEngine.Object)(null);
				case 0:
					((StoryFlowSceneManager)(this)).EnsureSceneAnchorCache();
					num = ((!_sceneAnchorCache.TryGetValue(anchorName, out anchor)) ? 3 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					anchor = null;
					num = (string.IsNullOrEmpty(anchorName) ? 1 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private void EnsureSceneAnchorCache()
		{
						goto __obf_state_184_default;
			__obf_state_184_0:
				if (_sceneAnchorCacheScopeId == _currentSceneAnchorScopeId)
				{
					return;
				}
				goto IL_001a;
			__obf_state_184_default:
				if (_sceneAnchorCache != null)
				{
					goto __obf_state_184_0;
				}
				goto IL_001a;
			__obf_state_184_1:
				{
					_sceneAnchorCache = ((StoryFlowSceneManager)(this)).BuildSceneAnchorCache();
					_sceneAnchorCacheScopeId = _currentSceneAnchorScopeId;
					return;
				}
			IL_001a:
				goto __obf_state_184_1;


		}

		public unsafe static bool TryTransformBySceneAnchor(string anchorName, Vector3 localPosition, Quaternion localRotation, out Vector3 worldPosition, out Quaternion worldRotation)
		{
			StoryFlowSceneManager storyFlowSceneManager = default;
			Transform transform = default;
						goto __obf_state_185_default;
			__obf_state_185_4:
				if (((StoryFlowSceneManager)(storyFlowSceneManager)).TryGetSceneAnchor((string)(anchorName), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto __obf_state_185_3;
				}
				goto IL_0044;
			__obf_state_185_2:
				worldPosition = ((Transform)(transform)).TransformPoint((localPosition));
				worldRotation = (((Transform)(transform)).rotation) * (localRotation);
				return (byte)(1) != 0;
			__obf_state_185_default:
				if (StoryFlowSingletonManagerBase<StoryFlowSceneManager>.TryGetExisting(out *(StoryFlowSceneManager*)((UIntPtr)(&storyFlowSceneManager))))
				{
					goto __obf_state_185_4;
				}
				goto IL_0044;
			__obf_state_185_3:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_185_2;
				}
				goto IL_0044;
			__obf_state_185_1:
				{
					worldPosition = localPosition;
					worldRotation = localRotation;
					return (byte)(0) != 0;
				}
			IL_0044:
				goto __obf_state_185_1;


		}

		public unsafe static bool TryTransformByCurrentSceneAnchor(Vector3 localPosition, Quaternion localRotation, out Vector3 worldPosition, out Quaternion worldRotation)
		{
			StoryFlowSceneManager storyFlowSceneManager = default;
			Transform transform = default;
						goto __obf_state_186_default;
			__obf_state_186_default:
				if (StoryFlowSingletonManagerBase<StoryFlowSceneManager>.TryGetExisting(out *(StoryFlowSceneManager*)((UIntPtr)(&storyFlowSceneManager))))
				{
					goto __obf_state_186_2;
				}
				goto IL_0065;
			__obf_state_186_2:
				if (!string.IsNullOrEmpty(((StoryFlowSceneManager)(storyFlowSceneManager)).currentSceneAnchorName))
				{
					goto __obf_state_186_5;
				}
				goto IL_0065;
			__obf_state_186_1:
				worldPosition = ((Transform)(transform)).TransformPoint((localPosition));
				worldRotation = (((Transform)(transform)).rotation) * (localRotation);
				return (byte)(1) != 0;
			__obf_state_186_5:
				if (((StoryFlowSceneManager)(storyFlowSceneManager)).TryGetSceneAnchor((string)(((StoryFlowSceneManager)(storyFlowSceneManager)).currentSceneAnchorName), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto __obf_state_186_0;
				}
				goto IL_0065;
			__obf_state_186_0:
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_186_1;
				}
				goto IL_0065;
			__obf_state_186_3:
				{
					worldPosition = localPosition;
					worldRotation = localRotation;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0065:
				goto __obf_state_186_3;


		}

		private Dictionary<string, Transform> BuildSceneAnchorCache()
		{
			int num = 6;
			StoryFlowSceneAnchorEntry storyFlowSceneAnchorEntry = default;
			IReadOnlyList<StoryFlowSceneAnchorEntry> readOnlyList = default;
			int num2 = default;
			Dictionary<string, Transform> dictionary = default;
			Func<IReadOnlyList<StoryFlowSceneAnchorEntry>> func = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					storyFlowSceneAnchorEntry = readOnlyList[num2];
					if (!(UnityEngine.Object)(storyFlowSceneAnchorEntry.transform) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0105;
				case 4:
					dictionary[storyFlowSceneAnchorEntry.name] = storyFlowSceneAnchorEntry.transform;
					goto IL_0105;
				case 1:
					if (num2 < readOnlyList.Count)
					{
						num = 0;
						continue;
					}
					return dictionary;
				case 7:
					readOnlyList = func();
					if (readOnlyList != null)
					{
						num = 5;
						continue;
					}
					return dictionary;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0085;
				case 5:
					num2 = 0;
					goto IL_0085;
				case 3:
					{
						if (!string.IsNullOrEmpty(storyFlowSceneAnchorEntry.name))
						{
							num = 4;
							continue;
						}
						goto IL_0105;
					}
					IL_0085:
					num = 1;
					continue;
					IL_0105:
					num = 2;
					continue;
				}
				dictionary = new Dictionary<string, Transform>(StringComparer.Ordinal);
				func = StoryFlowSceneManager.sceneAnchorProvider;
				if (func == null)
				{
					return dictionary;
				}
				num = 7;
			}
		}
	}
}
