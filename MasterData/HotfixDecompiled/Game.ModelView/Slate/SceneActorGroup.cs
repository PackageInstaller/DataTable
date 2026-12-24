namespace Slate
{
	public class SceneActorGroup : ActorGroup, ICutscenePreload
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBasesScene, ValueDropdownItem> <>9__3_0;

			internal ValueDropdownItem <TargetCharacterIDConfig>b__3_0(CBasesScene x)
			{
				return new ValueDropdownItem($"{((CBasesScene)(x)).Id}|{((CBasesScene)(x)).SceneReskey}", ((CBasesScene)(x)).Id);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadScene>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader loader;

			public SceneActorGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneActorGroup sceneActorGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<GameObject> eTTask = default;
					SceneLoaderComponent sceneLoaderComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((38660008));
							SceneLoaderComponent sceneLoaderComponent2 = ((Entity)(clientScene)).GetOrAddComponent<SceneLoaderComponent>();
							TraceRt.ViewExit();
							sceneLoaderComponent = sceneLoaderComponent2;
							if (sceneLoaderComponent == null)
							{
								break;
							}
							num2 = 0;
							continue;
						}
						case 0:
							eTTask = ((ETTask<GameObject>)(((SceneLoaderComponent)(sceneLoaderComponent)).LoadScene((ALoader)(loader), (sceneActorGroup.SceneId), (string)(""), (Action<float>)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (StoryResourceScopeComponent)(null)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0163;
						case 3:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0163;
						case 4:
							{
								((CutsceneGroup)(sceneActorGroup)).actor = (GameObject)(sceneActorGroup.refDuplicateActor = ((ETTask<GameObject>)(eTTask)).GetResult());
								CutsceneFaceBlendShapePreload.PreloadAllFaceShapesForGroup((Slate.ActorGroup)(sceneActorGroup));
								break;
							}
							IL_0163:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public int SceneId;

		private SceneActorGroup()
		{
			((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(1);
			((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(1);
		}

		private void OnValidate()
		{
			int num = 1;
			CBasesScene cBasesScene = default;
			while (true)
			{
				switch (num)
				{
				default:
					cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((SceneId));
					if (cBasesScene == null)
					{
						return;
					}
					break;
				case 0:
					((CutsceneGroup)(this)).name = (string)(((CBasesScene)(cBasesScene)).SceneReskey);
					return;
				}
				num = 0;
			}
		}

		private IEnumerable TargetCharacterIDConfig()
		{
			int num = 1;
			Func<CBasesScene, ValueDropdownItem> func = default;
			List<CBasesScene> list = default;
			while (true)
			{
				List<CBasesScene> list2;
				Func<CBasesScene, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).DataList;
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_006f;
				case 0:
					list2 = list;
					func2 = (<>c.<>9__3_0 = (CBasesScene x) => new ValueDropdownItem($"{((CBasesScene)(x)).Id}|{((CBasesScene)(x)).SceneReskey}", ((CBasesScene)(x)).Id));
					goto IL_006f;
				case 2:
					{
						return ((IEnumerable<CBasesScene>)(list)).Select((Func<CBasesScene, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override void TryInstantiateLocalActor()
		{
			int num = 1;
			ALoader aLoader2 = default;
			CBasesScene cBasesScene = default;
			while (true)
			{
				ALoader aLoader;
				switch (num)
				{
				case 0:
				{
					ALoader aLoader3 = aLoader2;
					((ETTask)(((SceneActorGroup)(this)).LoadScene((ALoader)(aLoader3), (string)(""), (Action<float>)(null)))).Coroutine();
					return;
				}
				case 4:
					aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("dialogue"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					goto IL_01a5;
				case 3:
					((CBasesScene)(cBasesScene)).SceneReskey;
					if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					aLoader = SceneActorGroup.TryGetStoryOwnedLoader();
					if (aLoader == null)
					{
						aLoader2 = aLoader;
						num = 4;
						continue;
					}
					goto IL_01a5;
				case 6:
					((CutsceneGroup)(this)).actor = (GameObject)(((ETTask<GameObject>)(DialogueUtil.LoadPrefab((string)(((CBasesScene)(cBasesScene)).SceneReskey)))).GetResult());
					((CutsceneGroup)(this)).TryInstantiateLocalActor();
					CutsceneFaceBlendShapePreload.PreloadAllFaceShapesForGroup((Slate.ActorGroup)(this));
					return;
				case 2:
					{
						num = (Application.isPlaying ? 5 : 6);
						continue;
					}
					IL_01a5:
					aLoader2 = aLoader;
					num = 0;
					continue;
				}
				((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(1);
				((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(1);
				cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((SceneId));
				if (cBasesScene == null)
				{
					return;
				}
				num = 3;
			}
		}

		[AsyncStateMachine(typeof(<LoadScene>d__5))]
		public unsafe ETTask LoadScene(ALoader loader, string reason, Action<float> onProgress = null)
		{
			<LoadScene>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.loader = loader;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneActorGroup.<LoadScene>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void ReleaseLocalActorInstance()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					DialogueUtil.UnloadScene((ET.Scene)(YIUIComponent.ClientScene), (GameObject)(refDuplicateActor), (List<GameObject>)(null), (string)("SceneActorGroup.ReleaseLocalActorInstance"), (Dictionary<GameObject, ActorStateInfo>)(null));
					goto IL_0036;
				default:
					if ((UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_002e;
				case 4:
					num = ((!Application.isPlaying) ? 1 : 5);
					break;
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(refDuplicateActor));
					goto IL_0036;
				case 0:
					refDuplicateActor = null;
					goto IL_002e;
				case 2:
					{
						((CutsceneGroup)(this)).actor = (GameObject)(null);
						return;
					}
					IL_002e:
					num = 2;
					break;
					IL_0036:
					num = 0;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			string text = default;
			CBasesScene cBasesScene = default;
						goto __obf_state_305_default;
			__obf_state_305_2:
				if (!lstRes.Contains(text))
				{
					goto __obf_state_305_0;
				}
				return;
			__obf_state_305_0:
				lstRes.Add(text);
				return;
			__obf_state_305_default:
				cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((SceneId));
				if (cBasesScene != null)
				{
					goto __obf_state_305_1;
				}
				return;
			__obf_state_305_1:
				text = ((CBasesScene)(cBasesScene)).SceneReskey;
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_305_2;
				}
				return;


		}

		private static ALoader TryGetStoryOwnedLoader()
		{
			try
			{
				int num = 3;
				ET.Scene scene = default;
				StoryComponent storyComponent = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 5:
						obj2 = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_007c;
					case 2:
						obj2 = null;
						goto IL_007c;
					case 0:
						storyComponent = (StoryComponent)obj;
						num = ((storyComponent != null) ? 1 : 4);
						continue;
					case 4:
						return null;
					case 1:
						{
							return ((StoryComponent)(storyComponent)).GetCurrentStoryOwnedLoader();
						}
						IL_007c:
						obj = obj2;
						num = 0;
						continue;
					}
					ET.Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception arg = ex;
					Log.LogWarning((string)($"[SceneActorGroup] TryGetStoryOwnedLoader 异常: {arg}"));
					return null;
				}
				}
			}
		}
	}
}
