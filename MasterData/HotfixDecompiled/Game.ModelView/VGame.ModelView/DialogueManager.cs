namespace VGame.ModelView
{
	public static class DialogueManager
	{
		private const string SystemsNodeName = "Systems";

		private const string GameObjectsNodeName = "GameObjects";

		private const string CutscenesNodeName = "Cutscenes";

		private const string ActorsNodeName = "Actors";

		private const string StagesNodeName = "Stages";

		private static GameObject sFallbackRoot;

		private static Transform sSystems;

		private static Transform sGameObjects;

		private static Transform sCutscenes;

		private static Transform sActors;

		private static Transform sStages;

		public static Transform Systems
		{
			get
			{
				DialogueManager.EnsureInitialized();
				return sSystems;
			}
		}

		public static Transform GameObjects
		{
			get
			{
				DialogueManager.EnsureInitialized();
				return sGameObjects;
			}
		}

		public static Transform Cutscenes
		{
			get
			{
				DialogueManager.EnsureInitialized();
				return sCutscenes;
			}
		}

		public static Transform Actors
		{
			get
			{
				DialogueManager.EnsureInitialized();
				return sActors;
			}
		}

		public static Transform Stages
		{
			get
			{
				DialogueManager.EnsureInitialized();
				return sStages;
			}
		}

		public static bool HasInstance()
		{
			return (UnityEngine.Object)(sSystems) != (UnityEngine.Object)(null);
		}

		public static void DestroyInstance()
		{
						goto __obf_state_932_default;
			__obf_state_932_3:
				DialogueManager.UnregisterStoryFlowParents();
				DialogueManager.DestroyTransform((Transform)(sSystems));
				DialogueManager.DestroyTransform((Transform)(sGameObjects));
				DialogueManager.DestroyTransform((Transform)(sCutscenes));
				DialogueManager.DestroyTransform((Transform)(sActors));
				DialogueManager.DestroyTransform((Transform)(sStages));
				sSystems = null;
				sGameObjects = null;
				sCutscenes = null;
				sActors = null;
				sStages = null;
				if ((UnityEngine.Object)(sFallbackRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_932_1;
				}
				return;
			__obf_state_932_default:
				if ((UnityEngine.Object)(sSystems) == (UnityEngine.Object)(null))
				{
					goto __obf_state_932_2;
				}
				goto IL_00b3;
			__obf_state_932_2:
				if ((UnityEngine.Object)(sFallbackRoot) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto IL_00b3;
			__obf_state_932_1:
				{
					DialogueManager.DestroyGameObject((GameObject)(sFallbackRoot));
					sFallbackRoot = null;
					return;
				}
			IL_00b3:
				goto __obf_state_932_3;


		}

		private static void DestroyTransform(Transform node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(node) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					DialogueManager.DestroyGameObject((GameObject)(((UnityEngine.Component)(node)).gameObject));
					return;
				}
				num = 0;
			}
		}

		public static GameObject InstantiateGameObject(GameObject prefab, Transform parent = null)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(prefab), (Transform)(DialogueManager.GameObjects));
					goto IL_003a;
				case 3:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(prefab), (Transform)(parent));
					goto IL_003a;
				case 0:
					num = ((!(UnityEngine.Object)(parent) != (UnityEngine.Object)(null)) ? 4 : 3);
					continue;
				case 2:
					{
						((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(prefab)).name);
						return gameObject;
					}
					IL_003a:
					num = 2;
					continue;
				}
				if ((UnityEngine.Object)(prefab) == (UnityEngine.Object)(null))
				{
					return null;
				}
				num = 0;
			}
		}

		public static Cutscene InstantiateCutscene(GameObject cutscenePrefab, Transform parent = null)
		{
						goto __obf_state_933_default;
			__obf_state_933_4:
				if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_933_5;
				}
				goto IL_0095;
			__obf_state_933_5:
				parent = DialogueManager.Cutscenes;
				goto IL_0095;
			__obf_state_933_0:
				if (Application.isPlaying && YIUIComponent.ClientScene != null)
				{
					goto __obf_state_933_3;
				}
				goto IL_006b;
			__obf_state_933_default:
				if ((UnityEngine.Object)(cutscenePrefab) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_933_0;
			__obf_state_933_3:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_OnCutsceneInfoChange evt_OnCutsceneInfoChange = new Evt_OnCutsceneInfoChange
					{
						isAdd = ((byte)(1) != 0),
						cutsceneName = ((UnityEngine.Object)(cutscenePrefab)).name
					};
					TraceRt.ViewEnter((205395643));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_OnCutsceneInfoChange));
					TraceRt.ViewExit();
					goto IL_006b;
				}
			__obf_state_933_2:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(cutscenePrefab), (Transform)(parent));
					((UnityEngine.Object)(gameObject)).name = (string)(((UnityEngine.Object)(cutscenePrefab)).name);
					return ((GameObject)(gameObject)).GetComponent<Cutscene>();
				}
			IL_006b:
				goto __obf_state_933_4;
			IL_0095:
				goto __obf_state_933_2;


		}

		public static void DestroyGameObject(GameObject target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(target));
					return;
				case 3:
					num = (Application.isPlaying ? 1 : 2);
					continue;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(target));
					return;
				}
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		public static void DestroyCutscene(Cutscene cutscene)
		{
			int num = 0;
			Slate.IDirectable current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_OnCutsceneInfoChange evt_OnCutsceneInfoChange = new Evt_OnCutsceneInfoChange
					{
						isAdd = ((byte)(0) != 0),
						cutsceneName = ((UnityEngine.Object)(cutscene)).name
					};
					TraceRt.ViewEnter((140493239));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_OnCutsceneInfoChange));
					TraceRt.ViewExit();
					goto IL_0043;
				}
				case 2:
					if (Application.isPlaying && YIUIComponent.ClientScene != null)
					{
						num = 3;
						break;
					}
					goto IL_0043;
				case 1:
					{
						List<Slate.IDirectable>.Enumerator enumerator = ((Cutscene)(cutscene)).directables.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012e:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current is SubCutscene)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										((Slate.IDirectable)(current)).RootDestroyed();
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00e9;
									}
									goto IL_012e;
									continue;
									end_IL_00e9:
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
							case 0:
								UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject));
								return;
							default:
								num = ((!Application.isPlaying) ? 0 : 2);
								break;
							case 2:
								UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject));
								return;
							}
						}
					}
					IL_0043:
					num = 1;
					break;
				}
			}
		}

		private static void EnsureInitialized()
		{
			Transform transform = default;
						goto __obf_state_934_default;
			__obf_state_934_0:
				transform = DialogueManager.ResolveDialogueRoot();
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_934_2;
			__obf_state_934_default:
				if ((UnityEngine.Object)(sSystems) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_934_0;
			__obf_state_934_2:
				sSystems = DialogueManager.EnsureChild((Transform)(transform), (string)("Systems"));
				sGameObjects = DialogueManager.EnsureChild((Transform)(transform), (string)("GameObjects"));
				sCutscenes = DialogueManager.EnsureChild((Transform)(transform), (string)("Cutscenes"));
				sActors = DialogueManager.EnsureChild((Transform)(transform), (string)("Actors"));
				sStages = DialogueManager.EnsureChild((Transform)(transform), (string)("Stages"));
				DialogueManager.RegisterStoryFlowParents();
				return;


		}

		private static Transform ResolveDialogueRoot()
		{
						goto __obf_state_935_default;
			__obf_state_935_0:
				sFallbackRoot = new GameObject("Dialogue");
				((UnityEngine.Object)(sFallbackRoot)).hideFlags = (HideFlags)(ExprUtility.Add((582985239), (-582985187)));
				goto IL_00ce;
			__obf_state_935_default:
				if (Application.isPlaying && GlobalComponent.Instance != null)
				{
					goto __obf_state_935_4;
				}
				goto IL_00a6;
			__obf_state_935_3:
				return ((GlobalComponent)(GlobalComponent.Instance)).Dialogue;
			__obf_state_935_4:
				if ((UnityEngine.Object)(((GlobalComponent)(GlobalComponent.Instance)).Dialogue) != (UnityEngine.Object)(null))
				{
					goto __obf_state_935_3;
				}
				goto IL_00a6;
			__obf_state_935_1:
				if ((UnityEngine.Object)(sFallbackRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_935_0;
				}
				goto IL_00ce;
			__obf_state_935_5:
				{
					return ((GameObject)(sFallbackRoot)).transform;
				}
			IL_00ce:
				goto __obf_state_935_5;
			IL_00a6:
				goto __obf_state_935_1;


		}

		private static void RegisterStoryFlowParents()
		{
			StoryFlowParentManager.GetParentOverwrite = (Func<Transform>)(new Func<Transform>(ResolveStoryFlowSystemsRoot));
			StoryFlowParentManager.GetActorParentOverwrite = (Func<Transform>)(new Func<Transform>(ResolveStoryFlowActorsRoot));
		}

		private static void UnregisterStoryFlowParents()
		{
						goto __obf_state_936_default;
			__obf_state_936_default:
				if (StoryFlowParentManager.GetParentOverwrite == new Func<Transform>(ResolveStoryFlowSystemsRoot))
				{
					goto __obf_state_936_0;
				}
				goto IL_0045;
			__obf_state_936_1:
				if (StoryFlowParentManager.GetActorParentOverwrite == new Func<Transform>(ResolveStoryFlowActorsRoot))
				{
					goto __obf_state_936_2;
				}
				return;
			__obf_state_936_0:
				StoryFlowParentManager.GetParentOverwrite = (Func<Transform>)(null);
				goto IL_0045;
			__obf_state_936_2:
				{
					StoryFlowParentManager.GetActorParentOverwrite = (Func<Transform>)(null);
					return;
				}
			IL_0045:
				goto __obf_state_936_1;


		}

		private static Transform ResolveStoryFlowSystemsRoot()
		{
			return sSystems;
		}

		private static Transform ResolveStoryFlowActorsRoot()
		{
			return sActors;
		}

		private static Transform EnsureChild(Transform parent, string nodeName)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < ((Transform)(parent)).childCount) ? 0 : 2);
					break;
				case 3:
					num2 += 1;
					goto IL_0032;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0032;
				case 0:
				{
					Transform transform2 = ((Transform)(parent)).GetChild((num2));
					if (((UnityEngine.Object)(transform2)).name == nodeName)
					{
						return transform2;
					}
					num = 3;
					break;
				}
				case 2:
					{
						GameObject gameObject = new GameObject(nodeName);
						((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(52);
						Transform transform = ((GameObject)(gameObject)).transform;
						((Transform)(transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
						return transform;
					}
					IL_0032:
					num = 4;
					break;
				}
			}
		}
	}
}
