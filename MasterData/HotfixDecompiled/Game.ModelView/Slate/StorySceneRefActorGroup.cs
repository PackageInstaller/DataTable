namespace Slate
{
	public class StorySceneRefActorGroup : ActorGroup
	{
		[NonSerialized]
		private GameObject _resolvedActor;

		[NonSerialized]
		private bool _hasResolved;

		[NonSerialized]
		private int _lastRuntimeRefreshFrame = -1;

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return (ActorInitialTransformation)(0);
			}
			set
			{
			}
		}

		public override GameObject actor
		{
			get
			{
				int num = 8;
				int num2 = default;
				GameObject gameObject = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						refDuplicateActor = ((StorySceneRefActorGroup)(this)).ResolveActor();
						goto IL_00b5;
					default:
						num = (Application.isPlaying ? 3 : 2);
						break;
					case 3:
						if (!_hasResolved)
						{
							num = 10;
							break;
						}
						goto IL_0089;
					case 1:
						num2 = Time.frameCount;
						if (_lastRuntimeRefreshFrame != num2)
						{
							num = 0;
							break;
						}
						goto IL_00b5;
					case 6:
						gameObject = ((StorySceneRefActorGroup)(this)).ResolveActor();
						if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0089;
					case 10:
						if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_0089;
					case 2:
						if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						goto IL_00b5;
					case 7:
						_resolvedActor = gameObject;
						_hasResolved = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						refDuplicateActor = gameObject;
						goto IL_0089;
					case 0:
						_lastRuntimeRefreshFrame = num2;
						((StorySceneRefActorGroup)(this)).ForceRefreshActorComponents();
						goto IL_00b5;
					case 4:
						if ((UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_00b5;
					case 5:
						{
							return ((Slate.ActorGroup)(this)).actor;
						}
						IL_00b5:
						num = 5;
						break;
						IL_0089:
						num = 4;
						break;
					}
				}
			}
		}

		public StorySceneRefActorGroup()
		{
			((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(1);
			((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(ExprUtility.Multiply((-1691519837), (0)));
		}

		public override void TryInstantiateLocalActor()
		{
			int num = 5;
			object obj7 = default;
			object obj8 = default;
			object obj4 = default;
			GameObject gameObject = default;
			object obj6 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				object obj5;
				string text2;
				object obj3;
				string text;
				switch (num)
				{
				case 8:
					UnityEngine.Debug.Log(((string)obj7 + (string)obj8));
					return;
				case 2:
					if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					return;
				case 3:
					obj5 = obj4;
					text2 = "NULL";
					break;
				case 11:
					refDuplicateActor = ((StorySceneRefActorGroup)(this)).ResolveActor();
					if (!(UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
					{
						obj4 = "[StorySceneRef] TryInstantiateLocalActor editor branch — ResolveActor returned: ";
						num = 4;
					}
					else
					{
						obj4 = "[StorySceneRef] TryInstantiateLocalActor editor branch — ResolveActor returned: ";
						num = 3;
					}
					continue;
				case 10:
					_resolvedActor = gameObject;
					_hasResolved = (byte)(1) != 0;
					goto IL_00a9;
				case 13:
					obj3 = obj6;
					text = ((UnityEngine.Object)(gameObject)).name;
					goto IL_01fe;
				case 9:
					obj3 = obj6;
					text = "NULL";
					goto IL_01fe;
				case 7:
					gameObject = ((StorySceneRefActorGroup)(this)).ResolveActor();
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						obj6 = "[StorySceneRef] TryInstantiateLocalActor playing branch — ResolveActor returned: ";
						num = 13;
					}
					else
					{
						obj6 = "[StorySceneRef] TryInstantiateLocalActor playing branch — ResolveActor returned: ";
						num = 9;
					}
					continue;
				case 1:
					if ((UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					obj5 = obj4;
					text2 = ((UnityEngine.Object)(refDuplicateActor)).name;
					break;
				case 0:
					UnityEngine.Debug.Log(((string)obj2 + (string)obj));
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					return;
				case 12:
					refDuplicateActor = _resolvedActor;
					return;
				default:
					num = (Application.isPlaying ? 1 : 2);
					continue;
				case 6:
					{
						if (!_hasResolved)
						{
							num = 7;
							continue;
						}
						goto IL_00a9;
					}
					IL_01fe:
					obj = text;
					obj2 = obj3;
					num = 0;
					continue;
					IL_00a9:
					num = 12;
					continue;
				}
				obj8 = text2;
				obj7 = obj5;
				num = 8;
			}
		}

		public override void ReleaseLocalActorInstance()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((StorySceneRefActorGroup)(this)).RestoreAllAnimatedParameters();
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					refDuplicateActor = null;
					_resolvedActor = null;
					_hasResolved = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				num = 1;
			}
		}

		protected override void OnRootDisabled()
		{
			((CutsceneGroup)(this)).OnRootDisabled();
		}

		private GameObject ResolveActor()
		{
			int num = ((YIUIComponent.ClientScene == null) ? 12 : 2);
			string[] array20 = default;
			string[] array22 = default;
			int num12 = default;
			SceneLoaderComponent sceneLoaderComponent = default;
			string[] array10 = default;
			string[] array12 = default;
			int num7 = default;
			string[] array2 = default;
			string[] array4 = default;
			int num3 = default;
			string[] array17 = default;
			string[] array18 = default;
			int num10 = default;
			object obj4 = default;
			string[] array14 = default;
			string[] array15 = default;
			int num8 = default;
			object obj3 = default;
			string[] array6 = default;
			string[] array8 = default;
			int num5 = default;
			object obj = default;
			while (true)
			{
				string[] array19;
				string[] array21;
				int num11;
				string text2;
				string[] array9;
				string[] array11;
				int num6;
				object obj2;
				string[] array;
				string[] array3;
				int num2;
				string text;
				switch (num)
				{
				case 9:
					array19 = array20;
					array21 = array22;
					num11 = num12;
					text2 = "NULL";
					goto IL_0235;
				default:
					sceneLoaderComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<SceneLoaderComponent>();
					if (sceneLoaderComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_0096;
				case 13:
					array9 = array10;
					array11 = array12;
					num6 = num7;
					obj2 = ((SceneLoaderComponent)(sceneLoaderComponent)).CurrentScene;
					goto IL_026a;
				case 5:
					return ((SceneLoaderComponent)(sceneLoaderComponent)).CurrentScene;
				case 3:
				{
					string[] array23 = new string[5];
					array23[0] = "[StorySceneRef] ResolveActor: ClientScene not null but loader=";
					int num13 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (sceneLoaderComponent != null)
					{
						num12 = num13;
						array22 = array23;
						array20 = array23;
						num = 7;
					}
					else
					{
						num12 = num13;
						array22 = array23;
						array20 = array23;
						num = 9;
					}
					break;
				}
				case 0:
					if ((UnityEngine.Object)(((SceneLoaderComponent)(sceneLoaderComponent)).CurrentScene) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0096;
				case 8:
					array = array2;
					array3 = array4;
					num2 = num3;
					text = "NULL";
					goto IL_029f;
				case 7:
					array19 = array20;
					array21 = array22;
					num11 = num12;
					text2 = "ok";
					goto IL_0235;
				case 4:
					array9 = array10;
					array11 = array12;
					num6 = num7;
					obj2 = null;
					goto IL_026a;
				case 14:
				{
					string[] array16 = array17;
					array18[num10] = (string)obj4;
					array16[ExprUtility.Add((2018297415), (-2018297411))] = " — falling back to interface scan";
					UnityEngine.Debug.Log((string.Concat(array16)));
					goto IL_00ad;
				}
				case 1:
				{
					string[] array13 = array14;
					array15[num8] = (string)obj3;
					array13[2] = ", loader.CurrentScene=";
					int num9 = 3;
					if (sceneLoaderComponent == null)
					{
						num7 = num9;
						array12 = array13;
						array10 = array13;
						num = 4;
					}
					else
					{
						num7 = num9;
						array12 = array13;
						array10 = array13;
						num = 13;
					}
					break;
				}
				case 11:
				{
					string[] array5 = array6;
					string[] array7 = array8;
					int num4 = num5;
					if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
					{
						num3 = num4;
						array4 = array7;
						array2 = array5;
						num = 6;
					}
					else
					{
						num3 = num4;
						array4 = array7;
						array2 = array5;
						num = 8;
					}
					break;
				}
				case 6:
					array = array2;
					array3 = array4;
					num2 = num3;
					text = ((UnityEngine.Object)(((SceneLoaderComponent)(sceneLoaderComponent)).CurrentScene)).name;
					goto IL_029f;
				case 12:
					UnityEngine.Debug.Log(("[StorySceneRef] ResolveActor: YIUIComponent.ClientScene is NULL — falling back to interface scan"));
					goto IL_00ad;
				case 10:
					{
						return StorySceneRefActorGroup.FindSceneRootByInterface();
					}
					IL_026a:
					obj = obj2;
					num5 = num6;
					array8 = array11;
					array6 = array9;
					num = 11;
					break;
					IL_00ad:
					num = 10;
					break;
					IL_029f:
					obj4 = text;
					num10 = num2;
					array18 = array3;
					array17 = array;
					num = 14;
					break;
					IL_0235:
					obj3 = text2;
					num8 = num11;
					array15 = array21;
					array14 = array19;
					num = 1;
					break;
					IL_0096:
					num = 3;
					break;
				}
			}
		}

		private unsafe static GameObject FindSceneRootByInterface()
		{
			int num = 12;
			List<GameObject> list2 = default;
			GameObject gameObject = default;
			List<GameObject> list = default;
			int num2 = default;
			int num3 = default;
			MonoBehaviour[] array = default;
			HashSet<GameObject> hashSet = default;
			while (true)
			{
				UnityEngine.SceneManagement.Scene scene;
				switch (num)
				{
				case 2:
					list2.Add(gameObject);
					goto IL_030a;
				case 3:
					list.Add(gameObject);
					goto IL_030a;
				case 4:
					num = ((list.Count > 0) ? 1 : 0);
					break;
				case 0:
					if (list2.Count > 0)
					{
						num = 6;
						break;
					}
					return null;
				case 9:
					scene = ((GameObject)(gameObject)).scene;
					num = ((((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->handle != num2) ? 2 : 3);
					break;
				case 7:
					num3 += 1;
					goto IL_01cf;
				case 1:
					if (list.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0098;
				case 13:
					scene = SceneManager.GetActiveScene();
					UnityEngine.Debug.LogWarning(($"[StorySceneRef] ActiveScene '{((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->name}' 下有 {list.Count} 个不同 GameObject 实现 IVGameSceneComponent，使用首个：'{((UnityEngine.Object)(list[0])).name}'。如非预期场景请联系 TA。"));
					goto IL_0098;
				case 11:
					gameObject = ((UnityEngine.Component)(array[num3])).gameObject;
					if (((HashSet<GameObject>)(hashSet)).Add((GameObject)(gameObject)))
					{
						num = 9;
						break;
					}
					goto IL_030a;
				case 5:
					num = ((num3 >= array.Length) ? 4 : 8);
					break;
				case 10:
					return list[0];
				case 6:
				{
					string[] array2 = new string[5];
					array2[0] = "[StorySceneRef] ActiveScene 内未找到 IVGameSceneComponent，退到其它已加载场景，使用首个：'";
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = ((UnityEngine.Object)(list2[ExprUtility.Multiply((-1691519837), (0))])).name;
					array2[2] = "' (scene='";
					int num4 = 3;
					scene = ((GameObject)(list2[ExprUtility.Multiply((-1691519837), (0))])).scene;
					array2[num4] = ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->name;
					array2[ExprUtility.Add((2018297415), (-2018297411))] = "')。如非预期场景请把目标场景设为 Active 或联系 TA。";
					UnityEngine.Debug.LogWarning((string.Concat(array2)));
					return list2[ExprUtility.Multiply((-1691519837), (0))];
				}
				case 8:
					if (array[num3] is IVGameSceneComponent)
					{
						num = 11;
						break;
					}
					goto IL_030a;
				default:
					{
						array = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>((((byte)(0))) != 0);
						hashSet = new HashSet<GameObject>();
						list = new List<GameObject>();
						list2 = new List<GameObject>();
						scene = SceneManager.GetActiveScene();
						num2 = ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->handle;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01cf;
					}
					IL_030a:
					num = 7;
					break;
					IL_0098:
					num = 10;
					break;
					IL_01cf:
					num = 5;
					break;
				}
			}
		}

		private void ForceRefreshActorComponents()
		{
			int num = 15;
			GameObject gameObject = default;
			GlobalLightingManager[] array3 = default;
			int num4 = default;
			int num2 = default;
			GlobalLightingManager globalLightingManager = default;
			FogManager fogManager = default;
			FogManager[] array2 = default;
			int num3 = default;
			CharMaterialGlobalController[] array = default;
			CharMaterialGlobalController charMaterialGlobalController = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = refDuplicateActor;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 9:
					array3 = ((GameObject)(gameObject)).GetComponentsInChildren<GlobalLightingManager>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num4 = 0;
					goto IL_01ff;
				case 5:
					num2 += 1;
					goto IL_01a8;
				case 2:
					((GlobalLightingManager)(globalLightingManager)).UpdateCharacter2Scene();
					((GlobalLightingManager)(globalLightingManager)).UpdateSkyBox();
					goto IL_01f3;
				case 3:
					if (num4 >= array3.Length)
					{
						return;
					}
					num = 13;
					break;
				case 12:
					fogManager = array2[num3];
					if ((UnityEngine.Object)(fogManager) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01db;
				case 4:
					array2 = ((GameObject)(gameObject)).GetComponentsInChildren<FogManager>((((byte)(1))) != 0);
					num3 = 0;
					goto IL_0162;
				case 13:
					globalLightingManager = array3[num4];
					if ((UnityEngine.Object)(globalLightingManager) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01f3;
				case 7:
					((FogManager)(fogManager)).UpdateShaderProperty((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01db;
				case 10:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0162;
				case 6:
					array = ((GameObject)(gameObject)).GetComponentsInChildren<CharMaterialGlobalController>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a8;
				case 8:
					num4 += 1;
					goto IL_01ff;
				case 0:
					num = ((num3 >= array2.Length) ? 6 : 12);
					break;
				case 1:
					num = ((num2 >= array.Length) ? 9 : 14);
					break;
				case 11:
					((CharMaterialGlobalController)(charMaterialGlobalController)).UpdateShaderValues((((byte)(1))) != 0);
					goto IL_0217;
				case 14:
					{
						charMaterialGlobalController = array[num2];
						if ((UnityEngine.Object)(charMaterialGlobalController) != (UnityEngine.Object)(null))
						{
							num = 11;
							break;
						}
						goto IL_0217;
					}
					IL_0217:
					num = 5;
					break;
					IL_01f3:
					num = 8;
					break;
					IL_01a8:
					num = 1;
					break;
					IL_0162:
					num = 0;
					break;
					IL_01ff:
					num = 3;
					break;
					IL_01db:
					num = 10;
					break;
				}
			}
		}

		private void RestoreAllAnimatedParameters()
		{
			PropertiesTrack propertiesTrack = default;
			int num3 = default;
			List<ActionClip> list = default;
			int num2 = default;
			ActionClip actionClip = default;
			CutsceneTrack cutsceneTrack = default;
						goto __obf_state_306_default;
			__obf_state_306_6:
				((Slate.AnimationDataCollection)(((PropertiesTrack)(propertiesTrack)).animationData)).RestoreSnapshot();
				goto IL_0270;
			__obf_state_306_4:
				if (num3 >= list.Count)
				{
					goto IL_01da;
				}
				goto __obf_state_306_1;
			__obf_state_306_default:
				if (((CutsceneGroup)(this)).tracks == null)
				{
					return;
				}
				goto __obf_state_306_5;
			__obf_state_306_7:
				num2 += 1;
				goto IL_00c1;
			__obf_state_306_1:
				actionClip = list[num3];
				if ((UnityEngine.Object)(actionClip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_306_15;
				}
				goto IL_010a;
			__obf_state_306_2:
				if (((Slate.ActionClip)(actionClip)).hasParameters)
				{
					goto __obf_state_306_16;
				}
				goto IL_010a;
			__obf_state_306_0:
				cutsceneTrack = ((CutsceneGroup)(this)).tracks[num2];
				if (!(UnityEngine.Object)(cutsceneTrack) == (UnityEngine.Object)(null))
				{
					goto __obf_state_306_11;
				}
				goto IL_01da;
			__obf_state_306_13:
				if (((Slate.AnimationDataCollection)(((PropertiesTrack)(propertiesTrack)).animationData)).isValid)
				{
					goto __obf_state_306_6;
				}
				goto IL_0270;
			__obf_state_306_16:
				((Slate.AnimationDataCollection)(((Slate.ActionClip)(actionClip)).animationData)).RestoreSnapshot();
				goto IL_010a;
			__obf_state_306_11:
				propertiesTrack = cutsceneTrack as PropertiesTrack;
				if ((object)propertiesTrack != null)
				{
					goto __obf_state_306_10;
				}
				goto IL_0270;
			__obf_state_306_12:
				list = ((CutsceneTrack)(cutsceneTrack)).clips;
				if (list != null)
				{
					goto __obf_state_306_9;
				}
				goto IL_01da;
			__obf_state_306_10:
				if (((PropertiesTrack)(propertiesTrack)).animationData != null)
				{
					goto __obf_state_306_13;
				}
				goto IL_0270;
			__obf_state_306_14:
				num3 += 1;
				goto IL_023b;
			__obf_state_306_9:
				num3 = 0;
				goto IL_023b;
			__obf_state_306_15:
				if (((Slate.ActionClip)(actionClip)).animationData != null)
				{
					goto __obf_state_306_2;
				}
				goto IL_010a;
			__obf_state_306_8:
				if (num2 < ((CutsceneGroup)(this)).tracks.Count)
				{
					goto __obf_state_306_0;
				}
				return;
			__obf_state_306_5:
				{
					num2 = 0;
					goto IL_00c1;
				}
			IL_0270:
				goto __obf_state_306_12;
			IL_010a:
				goto __obf_state_306_14;
			IL_023b:
				goto __obf_state_306_4;
			IL_00c1:
				goto __obf_state_306_8;
			IL_01da:
				goto __obf_state_306_7;


		}
	}
}
