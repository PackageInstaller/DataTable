namespace VGame.ModelView
{
	[FriendOf(typeof(SceneLoaderComponent))]
	public static class SceneLoaderComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_SceneLoaderComponent_DestroySystem : DestroySystem<SceneLoaderComponent>
		{
			protected override void Destroy(SceneLoaderComponent self)
			{
				SceneLoaderComponentSystem.Destroy((SceneLoaderComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadScene>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public SceneLoaderComponent self;

			public int sceneId;

			public ALoader loader;

			public Action<float> onProgress;

			public bool checkReason;

			public string reason;

			public StoryResourceScopeComponent storyScope;

			private string <assetsName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject2;
				try
				{
					int num2 = ((num == 0) ? 3 : 19);
					SceneInfo sceneInfo = default;
					GameObject gameObject = default;
					ETTask eTTask = default;
					GameObject gameObject4 = default;
					CBasesScene cBasesScene = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 16:
							sceneInfo = ((SceneLoaderComponent)(self)).AddSceneRef((string)(<assetsName>5__2), (GameObject)(gameObject), (string)(reason), (((byte)(0))) != 0, (sceneId));
							goto IL_04d9;
						case 12:
							((ETTask)(eTTask)).GetResult();
							if (((Entity)(self)).IsDisposed)
							{
								num2 = 22;
								continue;
							}
							goto IL_0139;
						case 15:
							if (!(UnityEngine.Object)(gameObject4) == (UnityEngine.Object)(null))
							{
								goto IL_0139;
							}
							goto IL_0468;
						case 4:
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_051e;
						case 6:
							gameObject2 = gameObject;
							break;
						case 20:
							((SceneLoaderComponent)(self)).CurrentScene = (GameObject)(gameObject);
							((SceneLoaderComponent)(self)).UpdateCurPrefabLightMap((GameObject)(gameObject));
							gameObject2 = gameObject;
							break;
						case 10:
							num4 = (((((SceneLoaderComponent)(self)).GetHadSceneReason((string)(<assetsName>5__2), (string)(reason)) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_051e;
						case 18:
							gameObject = ((SceneInfo)(sceneInfo)).SceneGo;
							if ((UnityEngine.Object)(((SceneLoaderComponent)(self)).CurrentScene) != (UnityEngine.Object)(gameObject))
							{
								MirrorReflectionRenderFeature.RuntimePlaneOffsetAddOverride = null;
							}
							num2 = 20;
							continue;
						case 7:
							cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((sceneId));
							num2 = ((cBasesScene != null) ? 1 : 6);
							continue;
						case 8:
							if ((UnityEngine.Object)(AssetCache.GetCachedAsset<GameObject>((string)(<assetsName>5__2))) == (UnityEngine.Object)(null))
							{
								num2 = 13;
								continue;
							}
							goto IL_0139;
						case 13:
							((ALoader)(loader)).AddLoadTask((string)(<assetsName>5__2));
							eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_015e;
						case 5:
							num2 = (checkReason ? 10 : 4);
							continue;
						case 9:
							((SceneInfo)(sceneInfo)).SceneGo = (GameObject)(gameObject);
							goto IL_04d9;
						case 1:
							<assetsName>5__2 = ((CBasesScene)(cBasesScene)).SceneReskey;
							if (((SceneLoaderComponent)(self)).TryGetValue((string)(<assetsName>5__2), out *(GameObject*)((UIntPtr)(&gameObject4))))
							{
								num2 = 15;
								continue;
							}
							goto IL_0468;
						default:
							gameObject = ((UnityEngine.Component)(((GlobalComponent)(GlobalComponent.Instance)).Scene)).gameObject;
							num2 = ((((SceneLoaderComponent)(self)).scenes != null) ? 7 : 14);
							continue;
						case 14:
							throw new Exception("SceneLoaderComponent disposed");
						case 17:
						{
							bool flag = (byte)num3 != 0;
							sceneInfo = ((SceneLoaderComponent)(self)).AddSceneRef((string)(<assetsName>5__2), (string)(reason), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							if (sceneInfo != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0110;
						}
						case 11:
							if ((UnityEngine.Object)(((SceneInfo)(sceneInfo)).SceneGo) != (UnityEngine.Object)(null))
							{
								num2 = 18;
								continue;
							}
							goto IL_0110;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 21:
						{
							GameObject gameObject3 = AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(<assetsName>5__2));
							gameObject = SceneLoaderComponentSystem.TakeOrInstantiateScene((string)(<assetsName>5__2), (GameObject)(gameObject3), (StoryResourceScopeComponent)(storyScope));
							((SceneLoaderComponent)(self)).UpdateCurPrefabLightMap((GameObject)(gameObject));
							SceneLoaderComponentSystem.BindSceneResourceScope((string)(<assetsName>5__2), (GameObject)(gameObject));
							num2 = ((sceneInfo == null) ? 16 : 9);
							continue;
						}
						case 22:
							gameObject2 = null;
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015e;
						case 2:
							{
								SceneLoaderComponentSystem.SpawnTerrainAudio((SceneLoaderComponent)(self), (SceneInfo)(sceneInfo), (sceneId));
								MirrorReflectionRenderFeature.RuntimePlaneOffsetAddOverride = null;
								((SceneLoaderComponent)(self)).CurrentScene = (GameObject)(gameObject);
								gameObject2 = gameObject;
								break;
							}
							IL_04d9:
							num2 = 2;
							continue;
							IL_0139:
							num2 = 5;
							continue;
							IL_0110:
							num2 = 21;
							continue;
							IL_051e:
							num3 = num4;
							num2 = 17;
							continue;
							IL_015e:
							num2 = 12;
							continue;
							IL_0468:
							num2 = 8;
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
					<assetsName>5__2 = null;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<assetsName>5__2 = null;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSceneAddition>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<GameObject>> <>t__builder;

			public SceneLoaderComponent self;

			public int sceneId;

			public string reason;

			public ALoader loader;

			public Action<float> onProgress;

			public bool checkReason;

			public StoryResourceScopeComponent storyScope;

			private List<GameObject> <goList>5__2;

			private string[] <assetsNames>5__3;

			private int <i>5__4;

			private string <assetsName>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<GameObject> list;
				try
				{
					int num2 = ((num != 0) ? 15 : 12);
					ETTask eTTask = default;
					CBasesScene cBasesScene = default;
					SceneInfo sceneInfo = default;
					GameObject gameObject = default;
					GameObject gameObject2 = default;
					GameObject gameObject3 = default;
					int num5 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 18:
							SceneLoaderComponentSystem.LogSceneFallback((string)(<assetsName>5__5), (string)(reason), (((byte)(1))) != 0);
							((ALoader)(loader)).AddLoadTask((string)(<assetsName>5__5));
							eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0410;
						case 5:
							cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((sceneId));
							num2 = ((cBasesScene == null) ? 13 : 16);
							continue;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							list = <goList>5__2;
							break;
						case 31:
							num3 = (((((SceneLoaderComponent)(self)).GetHadSceneReason((string)(<assetsName>5__5), (string)(reason)) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_06cb;
						case 21:
							((SceneInfo)(sceneInfo)).SceneGo = (GameObject)(gameObject);
							goto IL_021b;
						case 2:
							((SceneLoaderComponent)(self)).AddSceneRef((string)(<assetsName>5__5), (GameObject)(gameObject), (string)(reason), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (sceneId));
							goto IL_021b;
						case 7:
							<goList>5__2.Add(((SceneInfo)(sceneInfo)).SceneGo);
							goto IL_020f;
						case 16:
							<assetsNames>5__3 = ((CBasesScene)(cBasesScene)).AdditiveSceneReskeys;
							<i>5__4 = 0;
							goto IL_02fb;
						case 17:
							eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_01df;
						case 26:
						{
							int num4 = <i>5__4;
							<i>5__4 = ExprUtility.Add((num4), (1));
							goto IL_02fb;
						}
						case 9:
							SceneLoaderComponentSystem.LogSceneFallbackFailure((string)(<assetsName>5__5), (string)(reason), (((byte)(1))) != 0);
							goto IL_020f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01df;
						case 6:
							if ((UnityEngine.Object)(AssetCache.GetCachedAsset<GameObject>((string)(<assetsName>5__5))) == (UnityEngine.Object)(null))
							{
								num2 = 18;
								continue;
							}
							goto IL_01d3;
						case 14:
							gameObject2 = AssetCache.GetCachedAsset<GameObject>((string)(<assetsName>5__5));
							num2 = ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null) ? 9 : 3);
							continue;
						case 10:
							<assetsName>5__5 = <assetsNames>5__3[<i>5__4];
							if (((SceneLoaderComponent)(self)).TryGetValue((string)(<assetsName>5__5), out *(GameObject*)((UIntPtr)(&gameObject3))))
							{
								num2 = 11;
								continue;
							}
							goto IL_0505;
						case 4:
							if ((UnityEngine.Object)(((SceneInfo)(sceneInfo)).SceneGo) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_0255;
						case 20:
							list = <goList>5__2;
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0410;
						case 27:
							throw new Exception("SceneLoaderComponent disposed");
						case 11:
							if (!(UnityEngine.Object)(gameObject3) == (UnityEngine.Object)(null))
							{
								goto IL_01d3;
							}
							goto IL_0505;
						case 30:
							num2 = ((<i>5__4 >= <assetsNames>5__3.Length) ? 17 : 10);
							continue;
						case 1:
							<goList>5__2 = new List<GameObject>();
							num2 = ((((SceneLoaderComponent)(self)).scenes != null) ? 5 : 27);
							continue;
						case 8:
						{
							bool flag = (byte)num5 != 0;
							sceneInfo = ((SceneLoaderComponent)(self)).AddSceneRef((string)(<assetsName>5__5), (string)(reason), ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							if (sceneInfo != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0255;
						}
						default:
							num2 = ((num == (1)) ? 0 : 1);
							continue;
						case 22:
							((ETTask)(eTTask)).GetResult();
							if (((Entity)(self)).IsDisposed)
							{
								num2 = 20;
								continue;
							}
							goto IL_01d3;
						case 24:
							num2 = ((!checkReason) ? 25 : 31);
							continue;
						case 29:
							<goList>5__2.Add(gameObject);
							<assetsName>5__5 = null;
							goto IL_020f;
						case 28:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							gameObject = SceneLoaderComponentSystem.TakeOrInstantiateScene((string)(<assetsName>5__5), (GameObject)(gameObject2), (StoryResourceScopeComponent)(storyScope));
							((SceneLoaderComponent)(self)).UpdateCurPrefabLightMap((GameObject)(gameObject));
							SceneLoaderComponentSystem.BindSceneResourceScope((string)(<assetsName>5__5), (GameObject)(gameObject));
							num2 = ((sceneInfo != null) ? 21 : 2);
							continue;
						case 25:
							num3 = 1;
							goto IL_06cb;
						case 23:
							{
								((ETTask)(eTTask)).GetResult();
								list = <goList>5__2;
								break;
							}
							IL_0410:
							num2 = 22;
							continue;
							IL_01df:
							num2 = 23;
							continue;
							IL_02fb:
							num2 = 30;
							continue;
							IL_020f:
							num2 = 26;
							continue;
							IL_021b:
							num2 = 29;
							continue;
							IL_06cb:
							num5 = num3;
							num2 = 8;
							continue;
							IL_0255:
							num2 = 14;
							continue;
							IL_0505:
							num2 = 6;
							continue;
							IL_01d3:
							num2 = 24;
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
					<goList>5__2 = null;
					<assetsNames>5__3 = null;
					((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<goList>5__2 = null;
				<assetsNames>5__3 = null;
				((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<GameObject>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UnloadAllScenesAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneLoaderComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((((SceneLoaderComponent)(self)).scenes == null) ? 0 : 1);
								continue;
							case 0:
								throw new Exception("SceneLoaderComponent disposed");
							case 1:
								break;
							}
							break;
						}
						Dictionary<string, SceneInfo>.Enumerator enumerator = ((SceneLoaderComponent)(self)).scenes.GetEnumerator();
						try
						{
							SceneInfo sceneInfo2 = default;
							while (true)
							{
								IL_0130:
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a3;
										}
										num2 = 3;
										continue;
									case 0:
										break;
									default:
										(_, sceneInfo2) = enumerator.Current;
										if ((UnityEngine.Object)(((SceneLoaderComponent)(self)).CurrentScene) == (UnityEngine.Object)(((SceneInfo)(sceneInfo2)).SceneGo))
										{
											num2 = 1;
											continue;
										}
										goto IL_014f;
									case 1:
										{
											((SceneLoaderComponent)(self)).CurrentScene = (GameObject)(null);
											goto IL_014f;
										}
										IL_014f:
										num2 = 0;
										continue;
									}
									SceneLoaderComponentSystem.DestroyTerrainAudio((SceneInfo)(sceneInfo2));
									UnityEngine.Object.Destroy((UnityEngine.Object)(((SceneInfo)(sceneInfo2)).SceneGo));
									goto IL_0130;
									continue;
									end_IL_00a3:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_01a6;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_01a6:
								num2 = 0;
							}
						}
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f1;
						default:
							((SceneLoaderComponent)(self)).scenes.Clear();
							MirrorReflectionRenderFeature.RuntimePlaneOffsetAddOverride = null;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01f1;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f1:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UnloadSceneAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneLoaderComponent self;

			public string assetsName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 4);
					SceneInfo value = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((((SceneLoaderComponent)(self)).scenes != null) ? 8 : 2);
							continue;
						case 3:
							((SceneLoaderComponent)(self)).CurrentScene = (GameObject)(null);
							MirrorReflectionRenderFeature.RuntimePlaneOffsetAddOverride = null;
							goto IL_00ae;
						case 8:
							if (((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value))
							{
								num2 = 9;
								continue;
							}
							goto IL_00db;
						case 0:
							SceneLoaderComponentSystem.DestroyTerrainAudio((SceneInfo)(value));
							UnityEngine.Object.Destroy((UnityEngine.Object)(((SceneInfo)(value)).SceneGo));
							((SceneLoaderComponent)(self)).scenes.Remove(assetsName);
							goto IL_00db;
						case 1:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01f3;
						case 2:
							throw new Exception("SceneLoaderComponent disposed, load scene fail: " + assetsName);
						case 9:
							if ((UnityEngine.Object)(((SceneLoaderComponent)(self)).CurrentScene) == (UnityEngine.Object)(((SceneInfo)(value)).SceneGo))
							{
								num2 = 3;
								continue;
							}
							goto IL_00ae;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f3;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ae:
							num2 = 0;
							continue;
							IL_01f3:
							num2 = 6;
							continue;
							IL_00db:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[EntitySystem]
		private static void Destroy(this SceneLoaderComponent self)
		{
			((SceneLoaderComponent)(self)).scenes = (Dictionary<string, SceneInfo>)(null);
		}

		private static bool ShouldEscalateSceneFallback(string reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (string.IsNullOrEmpty(reason) ? 1 : 0) == 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (Application.isPlaying ? 1 : 2);
			}
		}

		private static void LogSceneFallback(string assetsName, string reason, bool isAdditive = false)
		{
			int num = 3;
			int num10 = default;
			int num11 = default;
			string text5 = default;
			object obj3 = default;
			int num3 = default;
			int num7 = default;
			string text4 = default;
			object obj2 = default;
			int num8 = default;
			string text = default;
			int num5 = default;
			object obj = default;
			while (true)
			{
				int num9;
				string text6;
				int num2;
				string text2;
				int num13;
				string text7;
				switch (num)
				{
				case 9:
					num9 = num10;
					text6 = "runtime-story";
					goto IL_0119;
				case 0:
				{
					int num12 = num11;
					text5 = (string)obj3;
					if (!string.IsNullOrEmpty(reason))
					{
						num3 = num12;
						num = 5;
					}
					else
					{
						num3 = num12;
						num = 6;
					}
					break;
				}
				case 4:
				{
					int num6 = num7;
					text4 = (string)obj2;
					if (!isAdditive)
					{
						num8 = num6;
						num = 7;
					}
					else
					{
						num8 = num6;
						num = 8;
					}
					break;
				}
				case 11:
					Log.Error((string)(text));
					return;
				case 6:
					num2 = num3;
					text2 = "None";
					goto IL_0145;
				case 8:
					num13 = num8;
					text7 = "附加场景";
					goto IL_0171;
				case 7:
					num13 = num8;
					text7 = "主场景";
					goto IL_0171;
				case 2:
					num9 = num10;
					text6 = "no-story-context-or-system-scene";
					goto IL_0119;
				default:
				{
					bool flag = SceneLoaderComponentSystem.ShouldEscalateSceneFallback((string)(reason));
					if (!flag)
					{
						num10 = (flag ? 1 : 0);
						num = 2;
					}
					else
					{
						num10 = (flag ? 1 : 0);
						num = 9;
					}
					break;
				}
				case 10:
				{
					int num4 = num5;
					string text3 = (string)obj;
					text = ZString.Format((string)("[SceneLoader] 预加载未命中，走{0}兜底加载。resKey={1} reason={2} scope={3}"), (string)(text3), (string)(assetsName), (string)(text4), (string)(text5));
					num = ((num4 != 0) ? 11 : 1);
					break;
				}
				case 5:
					num2 = num3;
					text2 = reason;
					goto IL_0145;
				case 1:
					{
						Log.Warning((string)(text));
						return;
					}
					IL_0119:
					obj3 = text6;
					num11 = num9;
					num = 0;
					break;
					IL_0171:
					obj = text7;
					num5 = num13;
					num = 10;
					break;
					IL_0145:
					obj2 = text2;
					num7 = num2;
					num = 4;
					break;
				}
			}
		}

		private static void LogSceneFallbackFailure(string assetsName, string reason, bool isAdditive = false)
		{
			string text3 = default;
			object obj3 = default;
			object obj = default;
			string text2 = default;
			object obj2 = default;
						goto __obf_state_1043_default;
			__obf_state_1043_2:
				text3 = (string)obj3;
				obj = (isAdditive ? "附加场景" : "主场景");
				goto __obf_state_1043_0;
			__obf_state_1043_1:
				text2 = (string)obj2;
				obj3 = ((!SceneLoaderComponentSystem.ShouldEscalateSceneFallback((string)(reason))) ? "no-story-context-or-system-scene" : "runtime-story");
				goto __obf_state_1043_2;
			__obf_state_1043_default:
				obj2 = (string.IsNullOrEmpty(reason) ? "None" : reason);
				goto __obf_state_1043_1;
			__obf_state_1043_0:
				{
					string text = (string)obj;
					Log.Error((string)(ZString.Format((string)("[SceneLoader] {0}兜底加载后仍未命中资源。resKey={1} reason={2} scope={3}"), (string)(text), (string)(assetsName), (string)(text2), (string)(text3))));
					return;
				}


		}

		public static bool TryGetValue(this SceneLoaderComponent self, string assetsName, out GameObject o)
		{
			int num = 1;
			ref GameObject reference3 = default;
			SceneInfo value = default;
			ref GameObject reference = default;
			object obj = default;
			bool flag = default;
			while (true)
			{
				ref GameObject reference2;
				object obj2;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					obj2 = null;
					goto IL_0064;
				case 0:
					reference2 = ref reference3;
					obj2 = ((SceneInfo)(value)).SceneGo;
					goto IL_0064;
				case 3:
					{
						reference = (GameObject)obj;
						return flag;
					}
					IL_0064:
					obj = obj2;
					reference = ref reference2;
					num = 3;
					continue;
				}
				flag = ((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value);
				if (!flag)
				{
					reference3 = ref o;
					num = 2;
				}
				else
				{
					reference3 = ref o;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<UnloadSceneAsync>d__5))]
		public unsafe static ETTask UnloadSceneAsync(this SceneLoaderComponent self, string assetsName)
		{
			<UnloadSceneAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.assetsName = assetsName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneLoaderComponentSystem.<UnloadSceneAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UnloadAllScenesAsync>d__6))]
		public unsafe static ETTask UnloadAllScenesAsync(this SceneLoaderComponent self)
		{
			<UnloadAllScenesAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneLoaderComponentSystem.<UnloadAllScenesAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static GameObject TakeOrInstantiateScene(string path, GameObject prefab, StoryResourceScopeComponent scope)
		{
			int num = 2;
			GameObject gameObject = default;
			object obj2 = default;
			Transform transform = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					gameObject = (GameObject)obj2;
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 4 : 3);
					break;
				case 4:
					return UnityEngine.Object.Instantiate((GameObject)(prefab), (Transform)(transform));
				default:
					transform = ((GlobalComponent)(GlobalComponent.Instance)).Scene;
					if (scope == null)
					{
						obj = null;
						goto IL_008a;
					}
					num = 0;
					break;
				case 0:
					obj = ((StoryResourceScopeComponent)(scope)).TakePrewarmedScene((string)(path));
					goto IL_008a;
				case 3:
					{
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(transform), (((byte)(0))) != 0);
						return gameObject;
					}
					IL_008a:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadScene>d__8))]
		public unsafe static ETTask<GameObject> LoadScene(this SceneLoaderComponent self, ALoader loader, int sceneId, string reason, Action<float> onProgress = null, bool checkReason = false, StoryResourceScopeComponent storyScope = null)
		{
			<LoadScene>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.self = self;
			obj.loader = loader;
			obj.sceneId = sceneId;
			obj.reason = reason;
			obj.onProgress = onProgress;
			obj.checkReason = checkReason;
			obj.storyScope = storyScope;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneLoaderComponentSystem.<LoadScene>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadSceneAddition>d__9))]
		public unsafe static ETTask<List<GameObject>> LoadSceneAddition(this SceneLoaderComponent self, ALoader loader, int sceneId, string reason, Action<float> onProgress = null, bool checkReason = false, StoryResourceScopeComponent storyScope = null)
		{
			<LoadSceneAddition>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<GameObject>>.Create();
			obj.self = self;
			obj.loader = loader;
			obj.sceneId = sceneId;
			obj.reason = reason;
			obj.onProgress = onProgress;
			obj.checkReason = checkReason;
			obj.storyScope = storyScope;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneLoaderComponentSystem.<LoadSceneAddition>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<GameObject>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static SceneInfo AddSceneRef(this SceneLoaderComponent self, string assetsName, GameObject go, string reason, bool preloading = false, int sceneId = -1)
		{
			int num = 7;
			object obj5 = default;
			object obj7 = default;
			int num5 = default;
			SceneInfo value = default;
			int num8 = default;
			object obj14 = default;
			object obj12 = default;
			object obj8 = default;
			object obj9 = default;
			int num6 = default;
			object obj10 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				int num4;
				string text;
				object obj11;
				object obj13;
				int num7;
				string text2;
				switch (num)
				{
				case 17:
					obj4 = obj5;
					obj6 = obj7;
					num4 = num5;
					text = "None";
					goto IL_03ec;
				case 14:
				{
					string resKey2 = value.ResKey;
					int num10 = ((SceneInfo)(value)).ReferenceCount;
					if (!string.IsNullOrEmpty(reason))
					{
						num8 = num10;
						obj14 = resKey2;
						obj12 = "preloading SceneRef resKey={0} refCount={1} reason={2}";
						num = 12;
					}
					else
					{
						num8 = num10;
						obj14 = resKey2;
						obj12 = "preloading SceneRef resKey={0} refCount={1} reason={2}";
						num = 0;
					}
					break;
				}
				case 13:
					if ((UnityEngine.Object)(((SceneInfo)(value)).SceneGo) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0334;
				case 19:
					if ((UnityEngine.Object)(go) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0334;
				case 15:
					value = new SceneInfo(assetsName, go, sceneId);
					((SceneLoaderComponent)(self)).scenes.Add(assetsName, value);
					goto IL_0334;
				case 16:
					((GameObject)(((SceneInfo)(value)).AudioRootGo)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01b9;
				case 9:
					if ((UnityEngine.Object)(((SceneInfo)(value)).SceneGo) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01b9;
				case 10:
					((GameObject)(((SceneInfo)(value)).SceneGo)).Active((((byte)(1))) != 0);
					if ((UnityEngine.Object)(((SceneInfo)(value)).AudioRootGo) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_01b9;
				case 2:
					((SceneInfo)(value)).SceneGo = (GameObject)(go);
					goto IL_0334;
				case 20:
				{
					string resKey = value.ResKey;
					int num9 = ((SceneInfo)(value)).ReferenceCount;
					if (!string.IsNullOrEmpty(reason))
					{
						num5 = num9;
						obj7 = resKey;
						obj5 = "AddSceneRef resKey={0} refCount={1} reason={2}";
						num = 4;
					}
					else
					{
						num5 = num9;
						obj7 = resKey;
						obj5 = "AddSceneRef resKey={0} refCount={1} reason={2}";
						num = 17;
					}
					break;
				}
				case 6:
					num = ((!((SceneInfo)(value)).Reasons.ContainsKey(reason)) ? 11 : 3);
					break;
				case 3:
				{
					UnityEngine.Debug.LogWarning((ZString.Format((string)("duplicate add reason, scene={0}, reason={1}"), (string)(assetsName), (string)(reason))));
					Dictionary<string, int> dictionary = ((SceneInfo)(value)).Reasons;
					int num3 = dictionary[reason];
					dictionary[reason] = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_038a;
				}
				case 11:
					((SceneInfo)(value)).Reasons.Add(reason, 1);
					goto IL_038a;
				case 0:
					obj11 = obj12;
					obj13 = obj14;
					num7 = num8;
					text2 = "None";
					goto IL_03b7;
				case 12:
					obj11 = obj12;
					obj13 = obj14;
					num7 = num8;
					text2 = reason;
					goto IL_03b7;
				case 4:
					obj4 = obj5;
					obj6 = obj7;
					num4 = num5;
					text = reason;
					goto IL_03ec;
				case 5:
					Log.LogInfo((string)(obj8), (string)(obj9), (num6), (string)(obj10));
					return value;
				case 8:
					if (!string.IsNullOrEmpty(reason))
					{
						num = 6;
						break;
					}
					goto IL_038a;
				default:
					value = null;
					num = (((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value) ? 19 : 15);
					break;
				case 1:
				{
					SceneInfo sceneInfo = value;
					int num3 = ((SceneInfo)(sceneInfo)).ReferenceCount;
					((SceneInfo)(sceneInfo)).ReferenceCount = (num3 + (1));
					if (((SceneInfo)(value)).ReferenceCount >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_01b9;
				}
				case 18:
					{
						Log.LogInfo((string)(obj), (string)(obj2), (num2), (string)(obj3));
						return value;
					}
					IL_01b9:
					num = 20;
					break;
					IL_03b7:
					obj10 = text2;
					num6 = num7;
					obj9 = obj13;
					obj8 = obj11;
					num = 5;
					break;
					IL_038a:
					num = 1;
					break;
					IL_03ec:
					obj3 = text;
					num2 = num4;
					obj2 = obj6;
					obj = obj4;
					num = 18;
					break;
					IL_0334:
					num = (preloading ? 14 : 8);
					break;
				}
			}
		}

		public static SceneInfo AddSceneRef(this SceneLoaderComponent self, string assetsName, string reason, bool preloading = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					SceneInfo value = null;
					if (!((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value) || value == null)
					{
						return null;
					}
					break;
				}
				case 0:
					return ((SceneLoaderComponent)(self)).AddSceneRef((string)(assetsName), (GameObject)(null), (string)(reason), ((preloading ? ((byte)1) : ((byte)0))) != 0, (-1));
				}
				num = 0;
			}
		}

		public static SceneInfo GetSceneInfo(this SceneLoaderComponent self, string assetsName)
		{
			switch (0)
			{
			default:
			{
				SceneInfo value = null;
				if (!((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static SceneInfo ReleaseSceneRef(this SceneLoaderComponent self, string assetsName, string reason)
		{
			int num = 11;
			object obj5 = default;
			object obj7 = default;
			int num5 = default;
			SceneInfo value = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				int num4;
				string text;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					num4 = num5;
					text = "None";
					goto IL_02e9;
				case 10:
					if (((SceneInfo)(value)).ReferenceCount <= 0)
					{
						num = 8;
						break;
					}
					goto IL_01e0;
				case 0:
					((SceneInfo)(value)).Reasons.Remove(reason);
					goto IL_016c;
				case 9:
					num = ((!((SceneInfo)(value)).Reasons.ContainsKey(reason)) ? 12 : 7);
					break;
				case 14:
					obj4 = obj5;
					obj6 = obj7;
					num4 = num5;
					text = reason;
					goto IL_02e9;
				case 13:
					Log.LogError((string)("ReleaseSceneRef SceneInfo is null， assetsName={0}"), (string)(assetsName));
					return null;
				case 5:
					if (!string.IsNullOrEmpty(reason))
					{
						num = 9;
						break;
					}
					goto IL_016c;
				case 7:
				{
					Dictionary<string, int> dictionary = ((SceneInfo)(value)).Reasons;
					int num3 = dictionary[reason];
					dictionary[reason] = num3 - (1);
					if (((SceneInfo)(value)).Reasons[reason] <= 0)
					{
						num = 0;
						break;
					}
					goto IL_016c;
				}
				case 12:
					Log.LogWarning((string)(ZString.Format((string)("duplicate release reason, scene={0}, reason={1}"), (string)(assetsName), (string)(reason))));
					return value;
				case 3:
					((UnityEngine.Object)(((SceneInfo)(value)).SceneGo)).SafeDestroySelf();
					((SceneInfo)(value)).SceneGo = (GameObject)(null);
					goto IL_0071;
				case 6:
				{
					string resKey = value.ResKey;
					int num6 = ((SceneInfo)(value)).ReferenceCount;
					if (!string.IsNullOrEmpty(reason))
					{
						num5 = num6;
						obj7 = resKey;
						obj5 = "ReleaseSceneRef resKey={0} refCount={1} reason={2}";
						num = 14;
					}
					else
					{
						num5 = num6;
						obj7 = resKey;
						obj5 = "ReleaseSceneRef resKey={0} refCount={1} reason={2}";
						num = 1;
					}
					break;
				}
				default:
					value = null;
					num = ((!((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value)) ? 13 : 5);
					break;
				case 8:
					Log.LogWarning((string)("ReleaseSceneRef reference count is non-positive before release"));
					goto IL_01e0;
				case 4:
					((SceneInfo)(value)).ReferenceCount = (ExprUtility.Multiply((-1691519837), (0)));
					SceneLoaderComponentSystem.DestroyTerrainAudio((SceneInfo)(value));
					if ((UnityEngine.Object)(((SceneInfo)(value)).SceneGo) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0071;
				case 2:
				{
					SceneInfo sceneInfo = value;
					int num3 = ((SceneInfo)(sceneInfo)).ReferenceCount;
					((SceneInfo)(sceneInfo)).ReferenceCount = (num3 - (1));
					if (((SceneInfo)(value)).ReferenceCount <= 0)
					{
						num = 4;
						break;
					}
					goto IL_0071;
				}
				case 15:
					{
						Log.LogInfo((string)(obj), (string)(obj2), (num2), (string)(obj3));
						return value;
					}
					IL_01e0:
					num = 2;
					break;
					IL_016c:
					num = 10;
					break;
					IL_0071:
					num = 6;
					break;
					IL_02e9:
					obj3 = text;
					num2 = num4;
					obj2 = obj6;
					obj = obj4;
					num = 15;
					break;
				}
			}
		}

		public static SceneInfo ReleaseSceneRef(this SceneLoaderComponent self, GameObject sceneGo, string reason)
		{
			switch (0)
			{
			default:
			{
				SceneInfo sceneInfo = null;
				Dictionary<string, SceneInfo>.Enumerator enumerator = ((SceneLoaderComponent)(self)).scenes.GetEnumerator();
				try
				{
					SceneInfo sceneInfo2 = default;
					while (true)
					{
						IL_004e:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								sceneInfo = sceneInfo2;
								goto end_IL_0039;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0039;
							}
							(_, sceneInfo2) = enumerator.Current;
							if ((UnityEngine.Object)(((SceneInfo)(sceneInfo2)).SceneGo) == (UnityEngine.Object)(sceneGo))
							{
								num = 1;
								continue;
							}
							goto IL_004e;
							continue;
							end_IL_0039:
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
				if (sceneInfo != null)
				{
					return 0 switch
					{
						_ => ((SceneLoaderComponent)(self)).ReleaseSceneRef((string)(sceneInfo.ResKey), (string)(reason)), 
					};
				}
				return null;
			}
			}
		}

		public static bool GetHadSceneReason(this SceneLoaderComponent self, string assetsName, string reason)
		{
			int num = 1;
			object obj2 = default;
			object obj = default;
			int num3 = default;
			SceneInfo value = default;
			object obj5 = default;
			object obj6 = default;
			int num5 = default;
			object obj7 = default;
			while (true)
			{
				object obj3;
				object obj4;
				int num4;
				string text;
				switch (num)
				{
				case 9:
					obj3 = obj2;
					obj4 = obj;
					num4 = num3;
					text = "None";
					goto IL_0156;
				default:
					value = null;
					num = ((!((SceneLoaderComponent)(self)).scenes.TryGetValue(assetsName, out value)) ? 3 : 8);
					break;
				case 6:
				{
					string resKey = value.ResKey;
					int num2 = ((SceneInfo)(value)).ReferenceCount;
					if (!string.IsNullOrEmpty(reason))
					{
						num3 = num2;
						obj = resKey;
						obj2 = "GetHadSceneReason false resKey={0} refCount={1} reason={2}";
						num = 0;
					}
					else
					{
						num3 = num2;
						obj = resKey;
						obj2 = "GetHadSceneReason false resKey={0} refCount={1} reason={2}";
						num = 9;
					}
					break;
				}
				case 8:
					num = (string.IsNullOrEmpty(reason) ? 5 : 4);
					break;
				case 7:
					Log.LogInfo((string)(obj5), (string)(obj6), (num5), (string)(obj7));
					return (byte)(1) != 0;
				case 0:
					obj3 = obj2;
					obj4 = obj;
					num4 = num3;
					text = reason;
					goto IL_0156;
				case 4:
					num = (((SceneInfo)(value)).Reasons.ContainsKey(reason) ? 6 : 2);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0156:
					obj7 = text;
					num5 = num4;
					obj6 = obj4;
					obj5 = obj3;
					num = 7;
					break;
				}
			}
		}

		public unsafe static void UpdateCurPrefabLightMap(this SceneLoaderComponent self, GameObject sceneGo)
		{
			int num = 0;
			PrefabLightmapData prefabLightmapData = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((GameObject)(sceneGo)).TryGetComponent(out *(PrefabLightmapData*)((UIntPtr)(&prefabLightmapData))))
					{
						break;
					}
					return;
				case 1:
					((SceneLoaderComponent)(self)).PrefabLightmapData = (PrefabLightmapData)(prefabLightmapData);
					return;
				}
				num = 1;
			}
		}

		private unsafe static void BindSceneResourceScope(string assetsName, GameObject sceneGo)
		{
			AssetScopeBinder.LoaderLease loaderLease = default;
						goto __obf_state_1044_default;
			__obf_state_1044_4:
				if (!(UnityEngine.Object)(sceneGo) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1044_2;
				}
				return;
			__obf_state_1044_2:
				if (!string.IsNullOrEmpty(assetsName))
				{
					goto __obf_state_1044_3;
				}
				return;
			__obf_state_1044_0:
				loaderLease = AssetScopeBinder.GetOrBindLoader((UnityEngine.Component)(((GameObject)(sceneGo)).transform), (string)("scene"));
				if (((AssetScopeBinder.LoaderLease*)((nint)(&loaderLease)))->IsValid)
				{
					goto __obf_state_1044_5;
				}
				return;
			__obf_state_1044_default:
				if (Application.isPlaying)
				{
					goto __obf_state_1044_4;
				}
				return;
			__obf_state_1044_3:
				if (AssetCache.GetCacheObject((string)(assetsName)) != null)
				{
					goto __obf_state_1044_0;
				}
				return;
			__obf_state_1044_5:
				((ALoader)(loaderLease.Loader)).Load<object>((string)(assetsName));
				return;


		}

		private static void SpawnTerrainAudio(this SceneLoaderComponent self, SceneInfo sceneInfo, int sceneId)
		{
			int num = 1;
			GameObject gameObject4 = default;
			GameObject gameObject2 = default;
			GameObject gameObject = default;
			int num3 = default;
			AudioSetting current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((SceneInfo)(sceneInfo)).AudioRootGo) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 3:
				{
					string text = PathUtil.GetTerrainAudioPath((sceneId));
					if (!SceneLoaderComponentSystem.TerrainAudioExists((string)(text)))
					{
						return;
					}
					TerrainAudioInfo terrainAudioInfo2;
					try
					{
						switch (0)
						{
						default:
						{
							int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
							TraceRt.ViewEnter((ExprUtility.Xor((-2058642999), (-1710531969))));
							TerrainAudioInfo terrainAudioInfo = SerializeHelper.Deserialize<TerrainAudioInfo>((string)(text), (((byte)num2)) != 0);
							TraceRt.ViewExit();
							terrainAudioInfo2 = terrainAudioInfo;
							break;
						}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.Error((string)(ZString.Format((string)("[SceneLoader] 读取地形音频失败 terrainId={0} path={1}\n{2}"), (sceneId), (string)(text), (Exception)(ex2))));
						return;
					}
					object obj = terrainAudioInfo2?.audios;
					num = 1;
					while (true)
					{
						GameObject gameObject3;
						int num4;
						switch (num)
						{
						case 5:
							if (terrainAudioInfo2.audios.Count != 0)
							{
								num = 2;
								break;
							}
							return;
						case 3:
							gameObject3 = gameObject4;
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0297;
						case 4:
							gameObject3 = gameObject4;
							num4 = (((GameObject)(((SceneInfo)(sceneInfo)).SceneGo)).activeSelf ? 1 : 0);
							goto IL_0297;
						case 2:
						{
							gameObject2 = new GameObject(ZString.Format((string)("TerrainAudioRoot_{0}"), (sceneId)));
							((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Scene), (((byte)(0))) != 0);
							GameObject gameObject5 = gameObject2;
							if (!(UnityEngine.Object)(((SceneInfo)(sceneInfo)).SceneGo) == (UnityEngine.Object)(null))
							{
								gameObject4 = gameObject5;
								num = 4;
							}
							else
							{
								gameObject4 = gameObject5;
								num = 3;
							}
							break;
						}
						default:
							if (obj != null)
							{
								num = 5;
								break;
							}
							return;
						case 0:
							{
								((GameObject)(gameObject)).Active((((byte)num3)) != 0);
								List<AudioSetting>.Enumerator enumerator = terrainAudioInfo2.audios.GetEnumerator();
								try
								{
									while (true)
									{
										IL_032d:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_02cb;
												}
												num = 0;
												continue;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												((AudioSetting)(current)).CreateAudioGameObject((Transform)(((GameObject)(gameObject2)).transform), (string)("WwiseAudioPrefab"));
												break;
											}
											goto IL_032d;
											continue;
											end_IL_02cb:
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
								((SceneInfo)(sceneInfo)).AudioRootGo = (GameObject)(gameObject2);
								return;
							}
							IL_0297:
							num3 = num4;
							gameObject = gameObject3;
							num = 0;
							break;
						}
					}
				}
				default:
					if (!Application.isPlaying || sceneInfo == null)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					if (((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((sceneId)) == null)
					{
						return;
					}
					num = 3;
					break;
				}
			}
		}

		private static bool TerrainAudioExists(string path)
		{
			int num;
			if (SerializeHelper.UseBinary)
			{
				num = ((!SerializeHelper.UseRelease) ? 3 : 1);
			}
			else
			{
				num = 0;
			}
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 3:
					text = GameCfgPath.DebugBytesPath((string)(path));
					break;
				default:
					text = GameCfgPath.JsonPath((string)(path));
					break;
				case 1:
					text = GameCfgPath.ReleaseBytesPath((string)(path));
					break;
				case 2:
					return PatchPathLayout.FileExists((string)(GameCfgPath.Key((string)(obj))));
				}
				obj = text;
				num = 2;
			}
		}

		private static void DestroyTerrainAudio(SceneInfo sceneInfo)
		{
			object obj;
			if (sceneInfo == null)
			{
				obj = null;
				goto IL_0074;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null))
					{
						goto IL_0034;
					}
					return;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((SceneInfo)(sceneInfo)).AudioRootGo));
					((SceneInfo)(sceneInfo)).AudioRootGo = (GameObject)(null);
					return;
				}
				break;
				IL_0034:
				num = 0;
			}
			obj = ((SceneInfo)(sceneInfo)).AudioRootGo;
			goto IL_0074;
			IL_0074:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}
	}
}
