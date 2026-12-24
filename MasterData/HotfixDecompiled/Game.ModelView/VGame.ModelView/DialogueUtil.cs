namespace VGame.ModelView
{
	[FriendOf(typeof(StoryComponent))]
	public static class DialogueUtil
	{
		public sealed class PreloadResourceList : List<string>
		{
			public HashSet<string> SpritePaths { get; } = new HashSet<string>();

			public List<string> ScenePrefabPaths { get; } = new List<string>();
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseOtherDialogue>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0041;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0041:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Load>d__25<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					try
					{
						T cachedAssetAutoLoad = AssetCache.GetCachedAssetAutoLoad<T>(path);
						if (cachedAssetAutoLoad != null)
						{
							result = cachedAssetAutoLoad;
						}
						else
						{
							cachedAssetAutoLoad = DialogueUtil.Loader.Load<T>(path);
							result = cachedAssetAutoLoad;
						}
					}
					finally
					{
						_ = 0;
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__30<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b7;
					}
					T cachedAsset = AssetCache.GetCachedAsset<T>(path);
					if (cachedAsset == null)
					{
						DialogueUtil.Loader.AddLoadTask<T>(path);
						awaiter = ((ETTask)(((ALoader)(DialogueUtil.Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b7;
					}
					result = cachedAsset;
					goto end_IL_0007;
					IL_00b7:
					((ETTask)(awaiter)).GetResult();
					result = AssetCache.GetCachedAsset<T>(path);
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadPrefab>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string path;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject gameObject;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<GameObject> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GameObject>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						default:
							eTTask = ((ETTask<GameObject>)(DialogueUtil.Load<GameObject>((string)(path)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
						case 1:
							{
								gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
								break;
							}
							IL_008d:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GameObject)(gameObject));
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
		private struct <PreloadStory>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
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
		private struct <PrewarmScene>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int sceneID;

			private VGame.Core.Pool.PooledObject<HashSet<string>> <__pathSet>5__2;

			private VGame.Core.Pool.PooledObject<List<string>> <__scenePaths>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00c0;
					}
					int num2 = 1;
					HashSet<string> hashSet = default;
					StoryScene storyScene = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<__pathSet>5__2 = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
							break;
						case 2:
							storyScene = ((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((sceneID));
							if (storyScene == null)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						default:
							if (sceneID <= 0)
							{
								goto end_IL_002d;
							}
							num2 = 2;
							continue;
						}
						goto IL_00c0;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00c0:
					try
					{
						List<string> list = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__scenePaths>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
						}
						try
						{
							num2 = ((num != 0) ? 13 : 10);
							int num3 = default;
							string[] array = default;
							ETTask eTTask = default;
							string text = default;
							while (true)
							{
								switch (num2)
								{
								case 3:
									list.Add(((CBasesScene)(storyScene)).SceneReskey);
									goto IL_02ad;
								case 6:
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0152;
								case 5:
									array = ((CBasesScene)(storyScene)).AdditiveSceneReskeys;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0152;
								case 10:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0149;
								case 4:
									num2 = ((num3 < array.Length) ? 12 : 8);
									continue;
								case 11:
									list.Add(text);
									break;
								case 7:
									eTTask = ((ETTask)(DialogueUtil.PrewarmSceneShader((List<string>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0149;
								case 8:
									if (list.Count > 0)
									{
										num2 = 7;
										continue;
									}
									goto end_IL_0105;
								case 1:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0105;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 0:
									if (((HashSet<string>)(hashSet)).Add((string)(((CBasesScene)(storyScene)).SceneReskey)))
									{
										num2 = 3;
										continue;
									}
									goto IL_02ad;
								default:
									if (!string.IsNullOrEmpty(((CBasesScene)(storyScene)).SceneReskey))
									{
										num2 = 0;
										continue;
									}
									goto IL_02ad;
								case 9:
									if (((HashSet<string>)(hashSet)).Add((string)(text)))
									{
										num2 = 11;
										continue;
									}
									break;
								case 12:
									{
										text = array[num3];
										if (!string.IsNullOrEmpty(text))
										{
											num2 = 9;
											continue;
										}
										break;
									}
									IL_02ad:
									num2 = 5;
									continue;
									IL_0149:
									num2 = 1;
									continue;
									IL_0152:
									num2 = 4;
									continue;
								}
								num2 = 6;
								continue;
								end_IL_0105:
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
										goto IL_039c;
									}
									break;
								case 0:
									((IDisposable)<__scenePaths>5__3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_039c:
								num2 = 0;
							}
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0406;
								}
								break;
							case 1:
								((IDisposable)<__pathSet>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0406:
							num2 = 1;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__pathSet>5__2 = default;
					<__scenePaths>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__pathSet>5__2 = default;
				<__scenePaths>5__3 = default;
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
		private struct <PrewarmSceneShader>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007e;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007e:
							num2 = 2;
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
		private struct <StartLoadTaskAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d7;
						default:
							eTTask = ((ETTask)(((ALoader)(DialogueUtil.Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d7;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d7:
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
					<>1__state = -2;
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

		public static Dictionary<int, CharacterCacheInfo> CharacterCache = new Dictionary<int, CharacterCacheInfo>();

		private static List<cutscenePreExecution> _cutscenePreExecution = new List<cutscenePreExecution>();

		private static List<Action> _cutscenePreExecutionActions = new List<Action>();

		private static List<Action> _cutscenePostExecutionActions = new List<Action>();

		private static List<cutsceneDelayExecution> _cutsceneDelayExecution = new List<cutsceneDelayExecution>();

		private static List<CutToNodeExecution> _cutToNodeDelayExecution = new List<CutToNodeExecution>();

		private static ALoader _loader;

		private static long _loaderLeaseId;

		public static bool IsAutoPlay = (byte)(0) != 0;

		public static bool IsShowUI = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private static readonly Dictionary<string, HashSet<int>> PinsByOwner = new Dictionary<string, HashSet<int>>();

		private static readonly Dictionary<int, int> PinCounts = new Dictionary<int, int>();

		public static ALoader Loader
		{
			get
			{
				int num = 4;
				LoaderComponent loaderComponent = default;
				ALoader aLoader = default;
				long loaderLeaseId = default;
				while (true)
				{
					long num2;
					switch (num)
					{
					case 0:
						num2 = 0;
						goto IL_00cf;
					default:
						loaderComponent = ET.Singleton<LoaderComponent>.Instance;
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_loader), (_loaderLeaseId)))
						{
							num = 3;
							continue;
						}
						break;
					case 3:
					{
						_loader = ((LoaderComponent)(loaderComponent)).Get((string)("dialogue"), (((byte)(1))) != 0, (((byte)(0))) != 0);
						ALoader loader = _loader;
						if (loader == null)
						{
							aLoader = loader;
							num = 0;
						}
						else
						{
							aLoader = loader;
							num = 1;
						}
						continue;
					}
					case 1:
						num2 = aLoader.LeaseId;
						goto IL_00cf;
					case 2:
						{
							_loaderLeaseId = loaderLeaseId;
							break;
						}
						IL_00cf:
						loaderLeaseId = num2;
						num = 2;
						continue;
					}
					break;
				}
				return _loader;
			}
		}

		public static void ResetDialogueUIState()
		{
			IsAutoPlay = (byte)(0) != 0;
			IsShowUI = (byte)(1) != 0;
		}

		public static void SetCutscenePreExecutionCallback(Action<ET.Scene, ICutsceneNode, bool, ICutsceneNode> callback, ET.Scene scene, ICutsceneNode node, bool unloadScene)
		{
			switch (0)
			{
			}
			List<cutscenePreExecution>.Enumerator enumerator = _cutscenePreExecution.GetEnumerator();
			try
			{
				cutscenePreExecution current = default;
				while (true)
				{
					IL_0041:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002d;
							}
							num = 1;
							continue;
						case 0:
							current._cacheUnloadSceneFlag |= unloadScene;
							return;
						}
						current = enumerator.Current;
						if (current._cacheNode == node)
						{
							num = 0;
							continue;
						}
						goto IL_0041;
						continue;
						end_IL_002d:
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
			cutscenePreExecution item = new cutscenePreExecution
			{
				_cutscenePreExecutionCallback = callback,
				_cacheScene = scene,
				_cacheNode = node,
				_cacheUnloadSceneFlag = unloadScene
			};
			_cutscenePreExecution.Add(item);
		}

		public static void SetCutscenePreExecutionAction(Action callback)
		{
			_cutscenePreExecutionActions.Add(callback);
		}

		public static void SetCutscenePostExecutionAction(Action callback)
		{
			_cutscenePostExecutionActions.Add(callback);
		}

		public static void SetCutToNodeDelayExecutionCallback(Action<ICutToNodeBase, AGlobalScriptBase, int> callback, ICutToNodeBase node, int param = 0)
		{
			switch (0)
			{
			}
			List<CutToNodeExecution>.Enumerator enumerator = _cutToNodeDelayExecution.GetEnumerator();
			try
			{
				CutToNodeExecution current = default;
				while (true)
				{
					IL_007c:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							current._param |= param;
							return;
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002d;
							}
							num = 1;
							continue;
						}
						current = enumerator.Current;
						if (current._cacheNode == node)
						{
							num = 2;
							continue;
						}
						goto IL_007c;
						continue;
						end_IL_002d:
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
			CutToNodeExecution item = new CutToNodeExecution
			{
				_cutToNodeDelayCallback = callback,
				_cacheNode = node,
				_param = param
			};
			_cutToNodeDelayExecution.Add(item);
		}

		public static void SetCutsceneDelayExecutionCallback(Action<ET.Scene, AGlobalScriptBase> callback, ET.Scene scene, AGlobalScriptBase node)
		{
			switch (0)
			{
			}
			List<cutsceneDelayExecution>.Enumerator enumerator = _cutsceneDelayExecution.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0057:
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
							goto end_IL_002d;
						}
						if (enumerator.Current._cacheNode == node)
						{
							return;
						}
						goto IL_0057;
						continue;
						end_IL_002d:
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
			cutsceneDelayExecution item = new cutsceneDelayExecution
			{
				_cutsceneDelayCallback = callback,
				_cacheScene = scene,
				_cacheNode = node
			};
			_cutsceneDelayExecution.Add(item);
		}

		public static bool GetHasPreExecution()
		{
						goto __obf_state_943_default;
			__obf_state_943_1:
				if (_cutsceneDelayExecution.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_943_0;
				}
				goto IL_005c;
			__obf_state_943_0:
				if (_cutscenePreExecutionActions.Count <= 0)
				{
					goto __obf_state_943_4;
				}
				goto IL_005c;
			__obf_state_943_default:
				if (_cutscenePreExecution.Count <= 0)
				{
					goto __obf_state_943_1;
				}
				goto IL_005c;
			__obf_state_943_4:
				return _cutscenePostExecutionActions.Count > 0;
			__obf_state_943_2:
				{
					return (byte)(1) != 0;
				}
			IL_005c:
				goto __obf_state_943_2;


		}

		public static void TryCallPreExecution(ICutsceneNode callFromNode = null, bool skipCutToNode = false)
		{
			try
			{
				int num = 1;
				AGlobalScriptBase aGlobalScriptBase = default;
				cutscenePreExecution current = default;
				Action<ET.Scene, ICutsceneNode, bool, ICutsceneNode> action = default;
				cutsceneDelayExecution current2 = default;
				Action<ET.Scene, AGlobalScriptBase> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						aGlobalScriptBase = callFromNode as AGlobalScriptBase;
						if (!skipCutToNode)
						{
							num = 0;
							break;
						}
						goto IL_00d7;
					case 5:
						if (_cutscenePostExecutionActions.Count <= 0)
						{
							return;
						}
						goto IL_002c;
					case 2:
						if (_cutscenePreExecution.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							break;
						}
						goto IL_002c;
					case 0:
						DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(aGlobalScriptBase));
						goto IL_00d7;
					case 3:
						if (_cutsceneDelayExecution.Count <= 0)
						{
							num = 6;
							break;
						}
						goto IL_002c;
					case 6:
						if (_cutscenePreExecutionActions.Count <= 0)
						{
							num = 5;
							break;
						}
						goto IL_002c;
					case 4:
						{
							List<cutscenePreExecution> list = new List<cutscenePreExecution>(_cutscenePreExecution);
							List<cutsceneDelayExecution> list2 = new List<cutsceneDelayExecution>(_cutsceneDelayExecution);
							List<Action> list3 = new List<Action>(_cutscenePreExecutionActions);
							List<Action> list4 = new List<Action>(_cutscenePostExecutionActions);
							_cutscenePreExecutionActions.Clear();
							_cutscenePostExecutionActions.Clear();
							_cutscenePreExecution.Clear();
							_cutsceneDelayExecution.Clear();
							List<cutscenePreExecution>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01c2:
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
										{
											current = enumerator.Current;
											Action<ET.Scene, ICutsceneNode, bool, ICutsceneNode> cutscenePreExecutionCallback = current._cutscenePreExecutionCallback;
											if (cutscenePreExecutionCallback == null)
											{
												action = cutscenePreExecutionCallback;
												num = 1;
											}
											else
											{
												action = cutscenePreExecutionCallback;
												num = 2;
											}
											continue;
										}
										case 2:
											action(current._cacheScene, current._cacheNode, current._cacheUnloadSceneFlag, callFromNode);
											break;
										case 1:
											break;
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_016e;
											}
											num = 3;
											continue;
										}
										goto IL_01c2;
										continue;
										end_IL_016e:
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
							default:
							{
								List<cutsceneDelayExecution>.Enumerator enumerator2 = list2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0281:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
											{
												current2 = enumerator2.Current;
												Action<ET.Scene, AGlobalScriptBase> cutsceneDelayCallback = current2._cutsceneDelayCallback;
												if (cutsceneDelayCallback == null)
												{
													action2 = cutsceneDelayCallback;
													num = 0;
												}
												else
												{
													action2 = cutsceneDelayCallback;
													num = 3;
												}
												continue;
											}
											case 0:
												break;
											case 3:
												action2(current2._cacheScene, current2._cacheNode);
												break;
											case 2:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0253;
												}
												num = 1;
												continue;
											}
											goto IL_0281;
											continue;
											end_IL_0253:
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
								switch (0)
								{
								default:
								{
									List<Action>.Enumerator enumerator3 = list3.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0362:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator3.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_032d;
												}
												enumerator3.Current();
												goto IL_0362;
												continue;
												end_IL_032d:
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									default:
										enumerator3 = list4.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator3.MoveNext())
														{
															return;
														}
														num = 0;
														continue;
													}
													break;
												}
												enumerator3.Current();
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
								}
								}
							}
							}
						}
						IL_002c:
						num = 4;
						break;
						IL_00d7:
						num = 2;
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
				Log.Error((string)(ZString.Format((string)("[Story]TryCallPreExecution err. Msg:{0}"), (string)(ex2.Message))));
			}
		}

		public static void TryCallPreCutToNodeExecution(AGlobalScriptBase callFromNode = null)
		{
			try
			{
				int num = 0;
				Action<ICutToNodeBase, AGlobalScriptBase, int> action = default;
				CutToNodeExecution current = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (_cutToNodeDelayExecution.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							return;
						}
						break;
					case 1:
					{
						List<CutToNodeExecution> list = new List<CutToNodeExecution>(_cutToNodeDelayExecution);
						_cutToNodeDelayExecution.Clear();
						List<CutToNodeExecution>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										action(current._cacheNode, callFromNode, current._param);
										break;
									default:
									{
										current = enumerator.Current;
										Action<ICutToNodeBase, AGlobalScriptBase, int> cutToNodeDelayCallback = current._cutToNodeDelayCallback;
										if (cutToNodeDelayCallback == null)
										{
											action = cutToNodeDelayCallback;
											num = 2;
										}
										else
										{
											action = cutToNodeDelayCallback;
											num = 3;
										}
										continue;
									}
									case 2:
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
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
					}
					num = 1;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Error((string)(ZString.Format((string)("[Story]TryCallPreCutToNodeExecution err. Msg:{0}"), (string)(ex2.Message))));
			}
		}

		public static int GetCharacterID(IPCharacterEnum characterEnum, AvatarType avatarType, NpcCharacterEnum npcEnum)
		{
			if (characterEnum != IPCharacterEnum.None)
			{
				int num = 1;
				CCharacter current = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (characterEnum != (IPCharacterEnum)-1)
						{
							goto IL_0023;
						}
						break;
					case 0:
					{
						List<CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d2:
								num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CCharacter)(current)).IpId == characterEnum)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										return ((CUnit)(current)).Id;
									case 2:
										if (((CCharacter)(current)).AvatarType == avatarType)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_006e;
									}
									goto IL_00d2;
									continue;
									end_IL_006e:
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
						break;
					}
					}
					break;
					IL_0023:
					num = 0;
				}
			}
			if (npcEnum != NpcCharacterEnum.None)
			{
				int num = 1;
				CNpcCharacter current2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (npcEnum != (NpcCharacterEnum)-1)
						{
							goto IL_0159;
						}
						break;
					case 0:
					{
						List<CNpcCharacter>.Enumerator enumerator2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCNpcCharacters().GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a8:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((CNpcCharacter)(current2)).AvatarType == avatarType)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										return ((CUnit)(current2)).Id;
									default:
										current2 = enumerator2.Current;
										if (((CNpcCharacter)(current2)).IpId == npcEnum)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_018f;
										}
										num = 0;
										continue;
									}
									goto IL_01a8;
									continue;
									end_IL_018f:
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
						break;
					}
					}
					break;
					IL_0159:
					num = 0;
				}
			}
			return -1;
		}

		public static IPCharacterEnum GetCharacterEnum(int characterID)
		{
			int num = 2;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (IPCharacterEnum)(0);
				case 0:
					return ((CCharacter)(cCharacter)).IpId;
				}
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterID));
				num = ((cCharacter == null) ? 1 : 0);
			}
		}

		public static CIPCharacter GetDialogueCharacterCfg(IPCharacterEnum characterEnum)
		{
			switch (0)
			{
			default:
			{
				List<CIPCharacter>.Enumerator enumerator = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataList.GetEnumerator();
				try
				{
					CIPCharacter current = default;
					while (true)
					{
						IL_0074:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return current;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0046;
								}
								num = 1;
								continue;
							}
							current = enumerator.Current;
							if (((CIPCharacter)(current)).Id == characterEnum)
							{
								num = 0;
								continue;
							}
							goto IL_0074;
							continue;
							end_IL_0046:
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

		[AsyncStateMachine(typeof(<LoadPrefab>d__24))]
		public unsafe static ETTask<GameObject> LoadPrefab(string path)
		{
			<LoadPrefab>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			obj.path = path;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<LoadPrefab>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GameObject>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Load>d__25<>))]
		public static ETTask<T> Load<T>(string path) where T : class
		{
			<Load>d__25<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void AddSpritePreloadResource(List<string> lstRes, string spritePath)
		{
			int num = 3;
			PreloadResourceList preloadResourceList = default;
			string text = default;
			bool flag = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					((HashSet<string>)(((DialogueUtil.PreloadResourceList)(preloadResourceList)).SpritePaths)).Add((string)(text));
					return;
				case 7:
					text2 = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(spritePath)).Item1;
					goto IL_0104;
				default:
					if (string.IsNullOrEmpty(spritePath))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					preloadResourceList = lstRes as PreloadResourceList;
					if (preloadResourceList != null)
					{
						num = 1;
						break;
					}
					return;
				case 5:
					lstRes.Add(text);
					goto IL_0060;
				case 6:
					if (!lstRes.Contains(text))
					{
						num = 5;
						break;
					}
					goto IL_0060;
				case 0:
					flag = spritePath.EndsWith(".png");
					if (!flag)
					{
						num = 7;
						break;
					}
					text2 = spritePath;
					goto IL_0104;
				case 4:
					{
						text = (string)obj;
						if (string.IsNullOrEmpty(text))
						{
							return;
						}
						num = 6;
						break;
					}
					IL_0104:
					obj = text2;
					num = 4;
					break;
					IL_0060:
					if (flag)
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		public static Sprite GetPreloadedSprite(string spritePath)
		{
			int num = 1;
			string text2 = default;
			SpriteAtlas spriteAtlas = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					SpriteAtlas spriteAtlas2 = DialogueUtil.GetPreloadedAsset<SpriteAtlas>((string)(text2));
					if ((object)spriteAtlas2 == null)
					{
						spriteAtlas = spriteAtlas2;
						num = 4;
					}
					else
					{
						spriteAtlas = spriteAtlas2;
						num = 2;
					}
					break;
				}
				default:
					if (string.IsNullOrEmpty(spritePath))
					{
						return null;
					}
					num = 5;
					break;
				case 6:
					return DialogueUtil.GetPreloadedAsset<Sprite>((string)(spritePath));
				case 4:
					return null;
				case 5:
					num = (spritePath.EndsWith(".png") ? 6 : 3);
					break;
				case 3:
					(text2, text) = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(spritePath));
					if (!string.IsNullOrEmpty(text2))
					{
						num = 0;
						break;
					}
					return null;
				case 2:
					return ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(text));
				}
			}
		}

		public static T GetPreloadedAsset<T>(string path) where T : class
		{
			T cachedAsset = AssetCache.GetCachedAsset<T>(path);
			if (cachedAsset != null)
			{
				return cachedAsset;
			}
			Log.Error((string)(ZString.Format((string)("[DialogueUtil] 预加载缺失，请检查 GetDependencies 收集是否完整。path={0}"), (string)(path))));
			return null;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__30<>))]
		public static ETTask<T> LoadAsync<T>(string path) where T : class
		{
			<LoadAsync>d__30<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void AddAsyncLoadTask(string path)
		{
			((ALoader)(DialogueUtil.Loader)).AddLoadTask((string)(path));
		}

		public static void AddAsyncLoadTask<T>(string path)
		{
			DialogueUtil.Loader.AddLoadTask<T>(path);
		}

		[AsyncStateMachine(typeof(<StartLoadTaskAsync>d__33))]
		public unsafe static ETTask StartLoadTaskAsync()
		{
			<StartLoadTaskAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<StartLoadTaskAsync>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void UnloadScene(ET.Scene clientScene, GameObject sceneGo, List<GameObject> additiveSceneObjs = null, string reason = null, Dictionary<GameObject, ActorStateInfo> ChangedCharacterDict = null)
		{
			int num = 2;
			SceneLoaderComponent sceneLoaderComponent = default;
			KeyValuePair<GameObject, ActorStateInfo> current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (additiveSceneObjs.Count == 0)
					{
						return;
					}
					goto IL_003e;
				default:
					if ((UnityEngine.Object)(sceneGo) == (UnityEngine.Object)(null))
					{
						if (additiveSceneObjs != null)
						{
							num = 3;
							continue;
						}
						return;
					}
					goto IL_003e;
				case 0:
					sceneLoaderComponent = ((Entity)(clientScene)).GetComponent<SceneLoaderComponent>();
					if (ChangedCharacterDict != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						Dictionary<GameObject, ActorStateInfo>.Enumerator enumerator = ChangedCharacterDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00de:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current.Key) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										((UnityEngine.Object)(current.Key)).SafeDestroySelf();
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0090;
										}
										num = 1;
										continue;
									case 0:
										num = ((current.Value == null) ? 3 : 4);
										continue;
									case 4:
										DialogueUtil.ResetLocalActorState((GameObject)(current.Key), (ActorStateInfo)(current.Value));
										break;
									}
									goto IL_00de;
									continue;
									end_IL_0090:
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
						ChangedCharacterDict.Clear();
						break;
					}
					IL_003e:
					if (clientScene == null)
					{
						return;
					}
					num = 0;
					continue;
				}
				break;
			}
			num = 3;
			GameObject current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowSingletonManagerBase<StoryFlowSceneManager>.hasInstance)
					{
						num = 1;
						break;
					}
					goto IL_01ab;
				case 0:
					((SceneLoaderComponent)(sceneLoaderComponent)).ReleaseSceneRef((GameObject)(sceneGo), (string)(reason));
					goto IL_01f1;
				case 1:
					((StoryFlowSceneManager)(StoryFlowSingletonManagerBase<StoryFlowSceneManager>.current)).ReturnAllSceneObjects();
					goto IL_01ab;
				case 4:
					if ((UnityEngine.Object)(sceneGo) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_01f1;
				case 2:
					{
						List<GameObject>.Enumerator enumerator2 = additiveSceneObjs.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										((SceneLoaderComponent)(sceneLoaderComponent)).ReleaseSceneRef((GameObject)(current2), (string)(reason));
										break;
									default:
										current2 = enumerator2.Current;
										if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_01f1:
					if (additiveSceneObjs != null)
					{
						num = 2;
						break;
					}
					return;
					IL_01ab:
					num = 4;
					break;
				}
			}
		}

		private static void ResetLocalActorState(GameObject target, ActorStateInfo stateInfo)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null) || stateInfo == null)
					{
						return;
					}
					break;
				case 1:
					((GameObject)(target)).SetActive(((stateInfo.ObjectActiveState ? ((byte)1) : ((byte)0))) != 0);
					((Transform)(((GameObject)(target)).transform)).localPosition = (stateInfo.Position);
					((Transform)(((GameObject)(target)).transform)).localRotation = (stateInfo.Rotation);
					((Transform)(((GameObject)(target)).transform)).localScale = (stateInfo.Scale);
					return;
				}
				num = 1;
			}
		}

		public static void UnloadScene(ET.Scene clientScene, string resKey, string reason = null)
		{
			((SceneLoaderComponent)(((Entity)(clientScene)).GetComponent<SceneLoaderComponent>())).ReleaseSceneRef((string)(resKey), (string)(reason));
		}

		public static void UnloadCharacter(GameObject characterGo)
		{
			CharMaterialController charMaterialController = default;
						goto __obf_state_944_default;
			__obf_state_944_default:
				if (!(UnityEngine.Object)(characterGo) == (UnityEngine.Object)(null))
				{
					goto __obf_state_944_1;
				}
				return;
			__obf_state_944_2:
				((CharMaterialController)(charMaterialController)).RevertToBase();
				return;
			__obf_state_944_1:
				((GameObject)(characterGo)).FakeActive((((byte)(0))) != 0);
				charMaterialController = ((GameObject)(characterGo)).GetComponentInChildren<CharMaterialController>();
				if ((UnityEngine.Object)(charMaterialController))
				{
					goto __obf_state_944_2;
				}
				return;


		}

		public static bool JudgeNodeSceneReasonIsSame(ICutsceneNode node1, ICutsceneNode node2)
		{
			int num = 4;
			ILoadSceneNode loadSceneNode2 = default;
			ILoadSceneNode loadSceneNode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					loadSceneNode2 = node2 as ILoadSceneNode;
					num = ((loadSceneNode2 == null) ? 0 : 1);
					break;
				default:
					loadSceneNode = node1 as ILoadSceneNode;
					num = ((loadSceneNode != null) ? 2 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return ((ILoadSceneNode)(loadSceneNode)).LoadSceneReason == ((ILoadSceneNode)(loadSceneNode2)).LoadSceneReason;
				}
			}
		}

		public static void UnloadCutsceneNode(ET.Scene clientScene, ICutsceneNode flowNode, bool bUnloadScene = false, bool bClearState = true, int sceneID = -1)
		{
			int num = 0;
			Cutscene cutscene = default;
			PrefabActorGroup prefabActorGroup = default;
			DialogueActorGroup dialogueActorGroup = default;
			CutsceneGroup current = default;
			int num3 = default;
			string text = default;
			ILoadSceneNode loadSceneNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((ICutsceneNode)(flowNode)).cutscene;
					if ((UnityEngine.Object)(cutscene))
					{
						break;
					}
					goto IL_02d9;
				case 1:
					{
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0090:
								num = 3;
								while (true)
								{
									int num2;
									switch (num)
									{
									case 6:
										((CutsceneGroup)(prefabActorGroup)).ReleaseLocalActorInstance();
										break;
									case 4:
										if (dialogueActorGroup.ShowSignBoardCharId > ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = dialogueActorGroup.ShowSignBoardCharId;
											goto IL_01b5;
										}
										num = 8;
										continue;
									case 5:
										prefabActorGroup = current as PrefabActorGroup;
										if ((object)prefabActorGroup != null)
										{
											num = 6;
											continue;
										}
										break;
									case 2:
										DialogueUtil.ReturnObjectToPool((num3), (GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0);
										break;
									case 0:
										dialogueActorGroup = current as DialogueActorGroup;
										num = (((object)dialogueActorGroup == null) ? 5 : 4);
										continue;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0060;
										}
										num = 1;
										continue;
									case 7:
										if (!(UnityEngine.Object)(((CutsceneGroup)(current)).actor) == (UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject))
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											num = 7;
											continue;
										}
										break;
									case 8:
										{
											num2 = dialogueActorGroup.CharacterID;
											goto IL_01b5;
										}
										IL_01b5:
										num3 = num2;
										num = 2;
										continue;
									}
									goto IL_0090;
									continue;
									end_IL_0060:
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
						goto IL_01fa;
					}
					IL_01fa:
					while (true)
					{
						switch (num)
						{
						case 7:
							text = DialogueUtil.GetSceneReason((ICutsceneNode)(flowNode), (sceneID));
							goto IL_0318;
						case 4:
							if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							return;
						case 5:
							text = ((ILoadSceneNode)(loadSceneNode)).LoadSceneReason;
							goto IL_0318;
						default:
							DialogueUtil.ReturnSubCutscenePooledActors((Cutscene)(cutscene), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0);
							if (((Cutscene)(cutscene)).currentTime != 1913848805)
							{
								num = 6;
								continue;
							}
							goto IL_02cd;
						case 6:
							if (((Cutscene)(cutscene)).previousTime != 1913848805)
							{
								num = 8;
								continue;
							}
							goto IL_02cd;
						case 0:
							DialogueManager.DestroyCutscene((Cutscene)(cutscene));
							return;
						case 8:
							((Cutscene)(cutscene)).OnSampleEnded();
							((Cutscene)(cutscene)).Stop((Cutscene.StopMode)(2));
							goto IL_02cd;
						case 3:
							break;
						case 1:
							goto end_IL_01fa;
						case 9:
							goto IL_037a;
							IL_0318:
							num = 9;
							continue;
							IL_02cd:
							num = 1;
							continue;
						}
						loadSceneNode = flowNode as ILoadSceneNode;
						num = ((loadSceneNode != null) ? 5 : 7);
						continue;
						end_IL_01fa:
						break;
					}
					DialogueUtil.ReleaseResetSceneActors((Cutscene)(cutscene));
					DialogueUtil.ReleaseCharacterActorGroups((Cutscene)(cutscene));
					DialogueUtil.ClearReturnedDialogueActors((Cutscene)(cutscene));
					goto IL_02d9;
					IL_02d9:
					if (bUnloadScene)
					{
						num = 3;
						goto IL_01fa;
					}
					goto IL_0362;
					IL_037a:
					DialogueUtil.UnloadScene((ET.Scene)(clientScene), (GameObject)(((ICutsceneNode)(flowNode)).sceneObj), (List<GameObject>)(((ICutsceneNode)(flowNode)).additiveSceneObjs), (string)(text), (Dictionary<GameObject, ActorStateInfo>)(((ICutsceneNode)(flowNode)).ChangedCharacterDict));
					goto IL_0362;
					IL_0362:
					num = 4;
					goto IL_01fa;
				}
				num = 1;
			}
		}

		private static void ReleaseResetSceneActors(Cutscene cutscene)
		{
			switch (0)
			{
			default:
			{
				List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
				try
				{
					CutsceneGroup current = default;
					CharacterActorGroup characterActorGroup = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								break;
							case 7:
								((CutsceneGroup)(characterActorGroup)).ReleaseLocalActorInstance();
								break;
							case 5:
								if (characterActorGroup.HasInitLocalActor)
								{
									num = 7;
									continue;
								}
								break;
							case 1:
								if (!(UnityEngine.Object)(((CutsceneGroup)(current)).actor) == (UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject))
								{
									num = 6;
									continue;
								}
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 0:
								if (!string.IsNullOrEmpty(characterActorGroup.SceneCharactorPath))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (characterActorGroup.ResetSceneCharactor)
								{
									num = 5;
									continue;
								}
								break;
							case 6:
								characterActorGroup = current as CharacterActorGroup;
								if ((object)characterActorGroup != null)
								{
									num = 0;
									continue;
								}
								break;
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
			}
		}

		private static void ReleaseCharacterActorGroups(Cutscene cutscene)
		{
			int num = 1;
			int num3 = default;
			SubCutscene subCutscene = default;
			int num2 = default;
			CharacterActorGroup characterActorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01a8;
				case 5:
					DialogueUtil.ReleaseCharacterActorGroups((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst));
					break;
				case 7:
					num2 += 1;
					goto IL_0058;
				default:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					return;
				case 2:
					num = ((num3 >= cutscene.groups.Count) ? 13 : 10);
					continue;
				case 14:
					((CutsceneGroup)(characterActorGroup)).ReleaseLocalActorInstance();
					goto IL_00f0;
				case 10:
					characterActorGroup = cutscene.groups[num3] as CharacterActorGroup;
					if ((object)characterActorGroup != null)
					{
						num = 8;
						continue;
					}
					goto IL_00f0;
				case 6:
					num3 = 0;
					goto IL_01a8;
				case 12:
					if (cutscene.groups == null)
					{
						return;
					}
					num = 6;
					continue;
				case 13:
					if (((Cutscene)(cutscene)).directables == null)
					{
						return;
					}
					num = 0;
					continue;
				case 8:
					if (characterActorGroup.HasInitLocalActor)
					{
						num = 14;
						continue;
					}
					goto IL_00f0;
				case 3:
					if (num2 < ((Cutscene)(cutscene)).directables.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					subCutscene = ((Cutscene)(cutscene)).directables[num2] as SubCutscene;
					if ((object)subCutscene != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					if ((UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					{
						num2 = 0;
						goto IL_0058;
					}
					IL_01a8:
					num = 2;
					continue;
					IL_0058:
					num = 3;
					continue;
					IL_00f0:
					num = 11;
					continue;
				}
				num = 7;
			}
		}

		public static void UnloadCutscene(Cutscene cutscene, bool bUnloadScene)
		{
			int num = 0;
			DialogueActorGroup dialogueActorGroup = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0100:
							num = 2;
							while (true)
							{
								int num2;
								switch (num)
								{
								case 6:
									num2 = dialogueActorGroup.CharacterID;
									goto IL_0152;
								case 1:
									if (!(UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) == (UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject))
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									DialogueUtil.ReturnObjectToPool((num3), (GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0);
									break;
								case 0:
									if (dialogueActorGroup.ShowSignBoardCharId > 0)
									{
										num2 = dialogueActorGroup.ShowSignBoardCharId;
										goto IL_0152;
									}
									num = 6;
									continue;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_004e;
								case 4:
									if (!(UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								default:
									{
										dialogueActorGroup = enumerator.Current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_0152:
									num3 = num2;
									num = 3;
									continue;
								}
								goto IL_0100;
								continue;
								end_IL_004e:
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
					DialogueUtil.ReturnSubCutscenePooledActors((Cutscene)(cutscene), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0);
					((Cutscene)(cutscene)).Stop((Cutscene.StopMode)(2));
					DialogueUtil.ReleaseCharacterActorGroups((Cutscene)(cutscene));
					DialogueUtil.ClearReturnedDialogueActors((Cutscene)(cutscene));
					DialogueManager.DestroyCutscene((Cutscene)(cutscene));
					return;
				}
				}
				num = 1;
			}
		}

		private static void ReturnSubCutscenePooledActors(Cutscene cutscene, bool bUnloadScene)
		{
			int num = 0;
			Cutscene.SubCutscenePooledActor subCutscenePooledActor = default;
			List<Cutscene.SubCutscenePooledActor> subCutscenePooledActors = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((DialogueActorGroup)(subCutscenePooledActor.Group)).ClearActor();
					goto IL_009f;
				case 7:
					subCutscenePooledActor = subCutscenePooledActors[num2];
					if ((UnityEngine.Object)(subCutscenePooledActor.Actor) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0127;
				case 3:
					DialogueUtil.ReturnObjectToPool((subCutscenePooledActor.CharacterId), (GameObject)(subCutscenePooledActor.Actor), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0127;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004f;
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					subCutscenePooledActors = cutscene.SubCutscenePooledActors;
					if (subCutscenePooledActors.Count != 0)
					{
						num = 10;
						break;
					}
					return;
				case 6:
					num = ((num2 >= subCutscenePooledActors.Count) ? 5 : 7);
					break;
				case 1:
					if ((UnityEngine.Object)(((CutsceneGroup)(subCutscenePooledActor.Group)).actor) == (UnityEngine.Object)(subCutscenePooledActor.Actor))
					{
						num = 9;
						break;
					}
					goto IL_009f;
				case 4:
					if ((UnityEngine.Object)(subCutscenePooledActor.Group) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_009f;
				case 10:
					num2 = 0;
					goto IL_004f;
				case 5:
					{
						subCutscenePooledActors.Clear();
						return;
					}
					IL_004f:
					num = 6;
					break;
					IL_009f:
					num = 8;
					break;
					IL_0127:
					num = 4;
					break;
				}
			}
		}

		private static void ClearReturnedDialogueActors(Cutscene cutscene)
		{
			int num = 0;
			DialogueActorGroup dialogueActorGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 3:
									((DialogueActorGroup)(dialogueActorGroup)).ClearActor();
									break;
								default:
									dialogueActorGroup = enumerator.Current as DialogueActorGroup;
									if ((object)dialogueActorGroup != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if ((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) != (UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject))
									{
										num = 3;
										continue;
									}
									break;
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
				}
				num = 1;
			}
		}

		public static Cutscene InstantiateManagedCutscene(GameObject cutscenePrefab)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscenePrefab) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return DialogueManager.InstantiateCutscene((GameObject)(cutscenePrefab), (Transform)(null));
				}
				num = 1;
			}
		}

		public static Cutscene InstantiateManagedCutscene(CutsceneNodeBase node, string res = null)
		{
			if (node != null)
			{
				int num = 7;
				GameObject gameObject = default;
				Cutscene cutscene = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						res = node.res;
						goto IL_0070;
					case 8:
						if (string.IsNullOrEmpty(res))
						{
							num = 3;
							break;
						}
						goto IL_0054;
					case 10:
					{
						GameObject gameObject2 = DialogueUtil.GetPreloadedAsset<GameObject>((string)(res));
						if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
						{
							gameObject = gameObject2;
						}
						goto IL_0084;
					}
					case 0:
						gameObject = ((CutsceneNodeBase)(node)).cutscenePrefab;
						if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_0194;
					case 3:
						if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscenePrefab) == (UnityEngine.Object)(null))
						{
							return null;
						}
						goto IL_0054;
					case 1:
						cutscene = DialogueManager.InstantiateCutscene((GameObject)(gameObject), (Transform)(null));
						if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						return null;
					case 2:
						num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 1 : 5);
						break;
					case 5:
						Log.LogError((string)(ZString.Format((string)("Cutscene资源加载失败，请检查资源路径: {0}"), (string)(res))));
						return null;
					default:
						if (string.IsNullOrEmpty(res))
						{
							num = 9;
							break;
						}
						goto IL_0070;
					case 6:
						if (string.IsNullOrEmpty(res))
						{
							goto IL_0084;
						}
						goto IL_0194;
					case 4:
						{
							((CutsceneNodeBase)(node)).cutscenePrefab = (GameObject)(gameObject);
							((CutsceneNodeBase)(node)).cutscene = (Cutscene)(cutscene);
							cutscene.fromNode = node;
							CutsceneResourceScope.Bind((GameObject)(((UnityEngine.Component)(cutscene)).gameObject), (CutsceneResourceManifest)(((CutsceneNodeBase)(node)).GetBoundResourceManifest((string)(res))), (string)(res));
							return cutscene;
						}
						IL_0194:
						num = 10;
						break;
						IL_0084:
						num = 2;
						break;
						IL_0070:
						num = 8;
						break;
						IL_0054:
						num = 0;
						break;
					}
				}
			}
			return null;
		}

		public static string GetSceneReason(ICutsceneNode node, int sceneID = -1)
		{
			int num = 0;
			string text = default;
			Story story = default;
			FlowNode flowNode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (sceneID >= 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					text += sceneID;
					break;
				case 4:
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story != null)
					{
						num = 1;
						continue;
					}
					goto IL_008f;
				default:
					text = "";
					flowNode = node as FlowNode;
					if (flowNode != null)
					{
						num = 4;
						continue;
					}
					goto IL_008f;
				case 1:
					{
						text += ((Story)(story)).StoryId;
						goto IL_008f;
					}
					IL_008f:
					num = 2;
					continue;
				}
				break;
			}
			return text;
		}

		public unsafe static GameObject GetObjectFromPool(int characterID, bool autoActive = true, int autoCreate = 1, bool isSubCutsceneOrPreload = false)
		{
			int num = 17;
			MagClothHandler magClothHandler2 = default;
			GameObject gameObject2 = default;
			object obj4 = default;
			int num3 = default;
			object obj2 = default;
			string text = default;
			CharacterCacheInfo value = default;
			MagClothHandler magClothHandler = default;
			object obj6 = default;
			int num9 = default;
			object obj5 = default;
			int num8 = default;
			GameObject gameObject4 = default;
			int num6 = default;
			Dictionary<int, CharacterCacheInfo> dictionary3 = default;
			Dictionary<int, CharacterCacheInfo> dictionary = default;
			int key = default;
			GameObject gameObject = default;
			int refCount = default;
			while (true)
			{
				Dictionary<int, CharacterCacheInfo> dictionary2;
				int num5;
				GameObject gameObject3;
				int num7;
				object obj;
				int num2;
				object obj3;
				int num4;
				switch (num)
				{
				case 15:
					((MagClothHandler)(magClothHandler2)).PrepareForCutsceneSpawn();
					goto IL_014f;
				case 19:
					StationTemplateManager.InitActorComponent((GameObject)(gameObject2));
					if (isSubCutsceneOrPreload && !autoActive)
					{
						num = 3;
						break;
					}
					goto IL_0092;
				case 0:
					if (!isSubCutsceneOrPreload)
					{
						obj4 = " ref ";
						num3 = characterID;
						obj2 = "GetObjectFromPool characterid ";
						num = 7;
					}
					else
					{
						obj4 = " ref ";
						num3 = characterID;
						obj2 = "GetObjectFromPool characterid ";
						num = 1;
					}
					break;
				case 16:
					gameObject2 = GameObjectPoolHelper.GetObjectFromPool((string)(text), ((autoActive ? ((byte)1) : ((byte)0))) != 0, (autoCreate));
					if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 19;
					break;
				default:
					if (CharacterCache.TryGetValue(characterID, out value))
					{
						num = 9;
						break;
					}
					goto IL_01f3;
				case 5:
					((MagClothHandler)(magClothHandler)).PrepareForCutsceneSpawn();
					goto IL_0332;
				case 8:
					return value.gameObject;
				case 3:
					((GameObject)(gameObject2)).FakeActive((((byte)(0))) != 0);
					goto IL_0092;
				case 6:
					if (((GameObject)(gameObject2)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler2))))
					{
						num = 15;
						break;
					}
					goto IL_014f;
				case 2:
					StoryDebug.Log((string)(ZString.Concat((string)(obj6), (num9), (string)(obj5), (num8))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					text = DialogueUtil.GetCharacterPrefabPath((characterID));
					if (!string.IsNullOrEmpty(text))
					{
						num = 16;
						break;
					}
					return null;
				case 14:
				{
					Dictionary<int, CharacterCacheInfo> characterCache = CharacterCache;
					GameObject gameObject5 = gameObject2;
					if (!isSubCutsceneOrPreload)
					{
						gameObject4 = gameObject5;
						num6 = characterID;
						dictionary3 = characterCache;
						num = 11;
					}
					else
					{
						gameObject4 = gameObject5;
						num6 = characterID;
						dictionary3 = characterCache;
						num = 13;
					}
					break;
				}
				case 12:
					if ((int)((MagClothHandler)(magClothHandler)).LifecycleState != 2)
					{
						num = 5;
						break;
					}
					goto IL_0332;
				case 13:
					dictionary2 = dictionary3;
					num5 = num6;
					gameObject3 = gameObject4;
					num7 = 0;
					goto IL_039a;
				case 10:
				{
					CharacterCacheInfo characterCacheInfo = value;
					characterCacheInfo.refCount = ExprUtility.Add((characterCacheInfo.refCount), (1));
					StoryDebug.Log((string)(ZString.Concat((string)("GetObjectFromPool characterid "), (characterID), (string)(" ref "), (value.refCount))), (((byte)(0))) != 0);
					if (autoActive)
					{
						num = 18;
						break;
					}
					goto IL_0332;
				}
				case 9:
					if (!(UnityEngine.Object)(value.gameObject) != (UnityEngine.Object)(null))
					{
						goto IL_01f3;
					}
					if (!isSubCutsceneOrPreload)
					{
						num = 10;
						break;
					}
					goto IL_0332;
				case 7:
					obj = obj2;
					num2 = num3;
					obj3 = obj4;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0362;
				case 11:
					dictionary2 = dictionary3;
					num5 = num6;
					gameObject3 = gameObject4;
					num7 = 1;
					goto IL_039a;
				case 18:
					if (((GameObject)(value.gameObject)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 12;
						break;
					}
					goto IL_0332;
				case 1:
					obj = obj2;
					num2 = num3;
					obj3 = obj4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0362;
				case 4:
					{
						dictionary[key] = new CharacterCacheInfo(gameObject, refCount);
						return gameObject2;
					}
					IL_0362:
					num8 = num4;
					obj5 = obj3;
					num9 = num2;
					obj6 = obj;
					num = 2;
					break;
					IL_0332:
					num = 8;
					break;
					IL_0092:
					num = 6;
					break;
					IL_039a:
					refCount = num7;
					gameObject = gameObject3;
					key = num5;
					dictionary = dictionary2;
					num = 4;
					break;
					IL_01f3:
					num = 0;
					break;
					IL_014f:
					num = 14;
					break;
				}
			}
		}

		public static GameObject GetDialogueActorFromPool(int characterID)
		{
			int num = 2;
			CharacterCacheInfo characterCacheInfo = default;
			CharMaterialController charMaterialController = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					characterCacheInfo = CharacterCache[characterID];
					if ((UnityEngine.Object)(characterCacheInfo.dialogueFaceLodController) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					characterCacheInfo.dialogueFaceLodController = charMaterialController;
					break;
				case 0:
					if (((CharMaterialController)(charMaterialController)).SwitchFaceLod((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>((((byte)(1))) != 0);
					if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				default:
					gameObject = DialogueUtil.GetObjectFromPool((characterID), (((byte)(1))) != 0, (1), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 4;
					continue;
				}
				break;
			}
			return gameObject;
		}

		public static GameObject GetStoryObjectCache(int characterID)
		{
			int num = 0;
			CharacterCacheInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(value.gameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					return value.gameObject;
				default:
					if (CharacterCache.TryGetValue(characterID, out value))
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return null;
		}

		public unsafe static void ReturnObjectToPool(int characterID, GameObject go, bool isStoryEnd = false)
		{
			int num = 8;
			PoolObject poolObject = default;
			CharacterCacheInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (poolObject.isPooled)
					{
						return;
					}
					goto IL_0155;
				case 4:
					if ((UnityEngine.Object)(go) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0155;
				case 1:
					if (((GameObject)(go)).TryGetComponent(out *(PoolObject*)((UIntPtr)(&poolObject))))
					{
						num = 7;
						break;
					}
					goto IL_0155;
				case 5:
					DialogueUtil.ClearObjectState((GameObject)(go));
					goto IL_008b;
				case 3:
					num = ((!DialogueUtil.IsCharacterPinned((characterID))) ? 9 : 0);
					break;
				case 2:
					value.refCount -= 1;
					StoryDebug.Log((string)(ZString.Concat((string)("ReturnObjectToPool characterid "), (characterID), (string)(" ref "), (value.refCount))), (((byte)(0))) != 0);
					num = ((value.refCount <= ExprUtility.Multiply((-1691519837), (0))) ? 11 : 10);
					break;
				case 9:
					DialogueUtil.ReleaseCachedActor((GameObject)(go), (CharMaterialController)(value.dialogueFaceLodController));
					CharacterCache.Remove(characterID);
					return;
				case 0:
					DialogueUtil.UnloadCharacter((GameObject)(go));
					value.gameObject = go;
					return;
				case 11:
					value.refCount = 0;
					if (isStoryEnd)
					{
						num = 5;
						break;
					}
					goto IL_008b;
				case 10:
					value.gameObject = go;
					return;
				default:
					num = ((!CharacterCache.TryGetValue(characterID, out value)) ? 4 : 2);
					break;
				case 6:
					{
						((UnityEngine.Object)(go)).SafeDestroySelf();
						return;
					}
					IL_0155:
					num = 6;
					break;
					IL_008b:
					num = 3;
					break;
				}
			}
		}

		public unsafe static void PinCharacters(string owner, IEnumerable<int> characterIds)
		{
			int num = 1;
			HashSet<int> hashSet = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(owner))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					hashSet = new HashSet<int>();
					if (characterIds != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					using (IEnumerator<int> enumerator = characterIds.GetEnumerator())
					{
						while (true)
						{
							IL_0075:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((HashSet<int>)(hashSet)).Add((current));
									break;
								default:
									current = enumerator.Current;
									if (current > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0060;
									}
									num = 2;
									continue;
								}
								goto IL_0075;
								continue;
								end_IL_0060:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
			}
			switch (0)
			{
			default:
			{
				PinsByOwner.TryGetValue(owner, out var value);
				HashSet<int>.Enumerator enumerator2 = hashSet.GetEnumerator();
				try
				{
					int num2 = default;
					while (true)
					{
						IL_0133:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
								{
									goto end_IL_011a;
								}
								num = 2;
								continue;
							default:
								num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
								if (value != null)
								{
									num = 1;
									continue;
								}
								goto IL_013c;
							case 0:
								PinCounts[num2] = PinCounts.GetValueOrDefault(num2) + ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							case 1:
								{
									if (((HashSet<int>)(value)).Contains((num2)))
									{
										break;
									}
									goto IL_013c;
								}
								IL_013c:
								num = 0;
								continue;
							}
							goto IL_0133;
							continue;
							end_IL_011a:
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
				num = 3;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						PinsByOwner[owner] = hashSet;
						goto IL_0249;
					default:
						num = ((((HashSet<int>)(hashSet)).Count <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
						break;
					case 1:
						PinsByOwner.Remove(owner);
						goto IL_0249;
					case 2:
						{
							enumerator2 = value.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										default:
											num3 = ((HashSet<int>.Enumerator*)((nint)(&enumerator2)))->Current;
											if (!((HashSet<int>)(hashSet)).Contains((num3)))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											DialogueUtil.DecreasePin((num3));
											break;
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_0249:
						if (value != null)
						{
							num = 2;
							break;
						}
						return;
					}
				}
			}
			}
		}

		public unsafe static void UnpinCharacters(string owner)
		{
			int num = 0;
			HashSet<int> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (PinsByOwner.TryGetValue(owner, out value))
					{
						num = 1;
						break;
					}
					return;
				default:
					if (!string.IsNullOrEmpty(owner))
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					PinsByOwner.Remove(owner);
					HashSet<int>.Enumerator enumerator = value.GetEnumerator();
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
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							DialogueUtil.DecreasePin((((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current));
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
		}

		private static void DecreasePin(int characterID)
		{
			int num = 6;
			CharacterCacheInfo value2 = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					CharacterCache.Remove(characterID);
					return;
				case 3:
					PinCounts.Remove(characterID);
					if (CharacterCache.TryGetValue(characterID, out value2))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					PinCounts[characterID] = ExprUtility.Subtract((value), (1));
					return;
				case 7:
					if ((UnityEngine.Object)(value2.gameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0039;
				case 5:
					DialogueUtil.ReleaseCachedActor((GameObject)(value2.gameObject), (CharMaterialController)(value2.dialogueFaceLodController));
					goto IL_0039;
				case 2:
					num = ((value <= (1)) ? 3 : 0);
					break;
				case 4:
					if (value2.refCount <= 0)
					{
						num = 7;
						break;
					}
					return;
				default:
					{
						if (!PinCounts.TryGetValue(characterID, out value))
						{
							return;
						}
						num = 2;
						break;
					}
					IL_0039:
					num = 1;
					break;
				}
			}
		}

		private static bool IsCharacterPinned(int characterID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return PinCounts.ContainsKey(characterID);
				case 2:
					return (byte)(0) != 0;
				}
				num = ((characterID <= 0) ? 2 : 1);
			}
		}

		public static void ClearAllObjectState()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, CharacterCacheInfo>.Enumerator enumerator = CharacterCache.GetEnumerator();
				try
				{
					KeyValuePair<int, CharacterCacheInfo> current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								DialogueUtil.ClearObjectState((GameObject)(current.Value.gameObject));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Value.gameObject) != (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								break;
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
			}
		}

		public static void ClearObjectState(int characterID)
		{
			CharacterCacheInfo value = default;
						goto __obf_state_945_default;
			__obf_state_945_3:
				if ((UnityEngine.Object)(value.gameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_945_2;
				}
				goto IL_003b;
			__obf_state_945_2:
				DialogueUtil.ClearObjectState((GameObject)(value.gameObject));
				goto IL_003b;
			__obf_state_945_default:
				if (CharacterCache.TryGetValue(characterID, out value))
				{
					goto __obf_state_945_3;
				}
				goto IL_003b;
			__obf_state_945_0:
				{
					Log.LogInfo((string)("[Cultivation] 清理对象的动画状态 {0}"), (characterID));
					return;
				}
			IL_003b:
				goto __obf_state_945_0;


		}

		public unsafe static void ClearObjectState(GameObject go)
		{
			MagClothHandler magClothHandler = default;
						goto __obf_state_946_default;
			__obf_state_946_0:
				StoryDebug.Log((string)(ZString.Format((string)("{0} ClearObjectState"), (string)(((UnityEngine.Object)(go)).name))), (((byte)(0))) != 0);
				StorySceneManager.UnInitActorComponent((GameObject)(go));
				if (((GameObject)(go)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
				{
					goto __obf_state_946_1;
				}
				return;
			__obf_state_946_default:
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_946_0;
			__obf_state_946_1:
				((MagClothHandler)(magClothHandler)).ResetSessionState();
				return;


		}

		public static void ClearObjCache(bool bClearTemplate = false)
		{
			int num = 0;
			KeyValuePair<int, CharacterCacheInfo> current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StorySceneManager)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance)).Clear();
					goto IL_0038;
				default:
					if ((UnityEngine.Object)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance) != (UnityEngine.Object)(null) & bClearTemplate)
					{
						num = 2;
						break;
					}
					goto IL_0038;
				case 1:
					{
						Dictionary<int, CharacterCacheInfo>.Enumerator enumerator = CharacterCache.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e3:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										DialogueUtil.ReleaseCachedActor((GameObject)(current.Value.gameObject), (CharMaterialController)(current.Value.dialogueFaceLodController));
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.Value.gameObject) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0076;
									}
									goto IL_00e3;
									continue;
									end_IL_0076:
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
						CharacterCache.Clear();
						return;
					}
					IL_0038:
					num = 1;
					break;
				}
			}
		}

		public static string GetCharacterPrefabPath(int characterID)
		{
			int num = 1;
			CUnit cUnit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return ((CUnit)(cUnit)).Prefab;
				}
				CUnit cUnit2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterID));
				if (cUnit2 == null)
				{
					cUnit = cUnit2;
					num = 2;
				}
				else
				{
					cUnit = cUnit2;
					num = 0;
				}
			}
		}

		public static bool IsStoryItem(int characterID)
		{
			return ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterID)) is CStoryItem;
		}

		public static int GetInterfaceCharacterID(int characterID)
		{
			CCharacter cCharacter = default;
			int num2 = default;
						goto __obf_state_947_default;
			__obf_state_947_2:
				if (((CCharacter)(cCharacter)).AvatarType != (AvatarType)7)
				{
					goto IL_0097;
				}
				return num2;
			__obf_state_947_default:
				if (characterID > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_947_0;
				}
				return characterID;
			__obf_state_947_0:
				{
					num2 = characterID + (1);
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((num2)) as CCharacter;
					if (cCharacter != null)
					{
						goto __obf_state_947_2;
					}
					goto IL_0097;
				}
			IL_0097:
				return characterID;


		}

		public static void ReleaseObjectCache(int characterID)
		{
			int num = 3;
			CharacterCacheInfo value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (CharacterCache.TryGetValue(characterID, out value))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					CharacterCache.Remove(characterID);
					return;
				case 2:
					DialogueUtil.ReleaseCachedActor((GameObject)(value.gameObject), (CharMaterialController)(value.dialogueFaceLodController));
					break;
				case 0:
					if ((UnityEngine.Object)(value.gameObject) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		private unsafe static void ReleaseCachedActor(GameObject actor, CharMaterialController dialogueFaceLodController)
		{
			int num = 16;
			Transform transform = default;
			MagClothHandler magClothHandler = default;
			Transform transform3 = default;
			RigConstraintHandler rigConstraintHandler = default;
			BoxCollider boxCollider = default;
			while (true)
			{
				Transform transform2;
				switch (num)
				{
				case 11:
					transform2 = ((GameObject)(actor)).transform;
					goto IL_033a;
				case 14:
					transform = ((Transform)(((GameObject)(actor)).transform)).Find((string)("Root/Bip01_Pelvis"));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_018c;
				case 0:
					if ((UnityEngine.Object)(dialogueFaceLodController) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_029f;
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 1:
					((Transform)(((GameObject)(actor)).transform)).SetParent((Transform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Transform)(((GameObject)(actor)).transform)).position = (Vector3.zero);
					((Transform)(((GameObject)(actor)).transform)).rotation = (Quaternion.identity);
					StationTemplateManager.UnInitActorComponent((GameObject)(actor));
					if (((GameObject)(actor)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 15;
						break;
					}
					goto IL_0057;
				case 8:
					transform = transform3;
					goto IL_018c;
				case 15:
					((MagClothHandler)(magClothHandler)).ResetForPoolReturn();
					goto IL_0057;
				case 9:
					num = (Application.isPlaying ? 0 : 3);
					break;
				case 7:
					((CharMaterialController)(dialogueFaceLodController)).SwitchFaceLod((1));
					goto IL_029f;
				case 3:
					((UnityEngine.Object)(actor)).SafeDestroySelf();
					return;
				case 10:
					transform2 = ((Transform)(((GameObject)(actor)).transform)).GetChild((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_033a;
				case 13:
					if (((GameObject)(actor)).TryGetComponent(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
					{
						num = 6;
						break;
					}
					return;
				case 12:
					boxCollider = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).GetComponent<BoxCollider>();
					if ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0079;
				case 4:
					num = ((((Transform)(((GameObject)(actor)).transform)).childCount <= 0) ? 11 : 10);
					break;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(boxCollider));
					goto IL_0079;
				case 6:
					((RigConstraintHandler)(rigConstraintHandler)).RestoreHandBindRotationsForPool();
					return;
				case 5:
					{
						GameObjectPoolHelper.ReturnObjectToPool((GameObject)(actor), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						if (!((GameObject)(actor)).activeSelf)
						{
							num = 13;
							break;
						}
						return;
					}
					IL_0057:
					num = 9;
					break;
					IL_018c:
					num = 12;
					break;
					IL_0079:
					num = 1;
					break;
					IL_029f:
					num = 5;
					break;
					IL_033a:
					transform3 = transform2;
					num = 8;
					break;
				}
			}
		}

		public static string GetIpCharacterName(IPCharacterEnum characterEnum)
		{
			int num = 0;
			CIPCharacter value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).DataMap.TryGetValue(characterEnum, out value))
					{
						return "";
					}
					break;
				case 1:
					return ((CIPCharacter)(value)).Name;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PreloadStory>d__68))]
		public unsafe static ETTask PreloadStory(Story story)
		{
			<PreloadStory>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<PreloadStory>d__68*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseOtherDialogue>d__69))]
		public unsafe static ETTask CloseOtherDialogue(string dialogueName)
		{
			<CloseOtherDialogue>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<CloseOtherDialogue>d__69*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrewarmScene>d__70))]
		public unsafe static ETTask PrewarmScene(int sceneID)
		{
			<PrewarmScene>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.sceneID = sceneID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<PrewarmScene>d__70*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrewarmSceneShader>d__71))]
		public unsafe static ETTask PrewarmSceneShader(List<string> scenePaths)
		{
			<PrewarmSceneShader>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueUtil.<PrewarmSceneShader>d__71*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void AddConversationRecord(ConversationData conversation)
		{
			int num = 3;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (storyComponent.ConversationRecordLs.Count >= ExprUtility.Add((-2060908889), (2060908989)))
					{
						num = 0;
						continue;
					}
					goto IL_0090;
				case 0:
					storyComponent.ConversationRecordLs.RemoveAt(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0090;
				case 1:
					{
						storyComponent.ConversationRecordLs.Add(conversation);
						return;
					}
					IL_0090:
					num = 1;
					continue;
				}
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public static void AddConversationRecord(int conversationID, ConversationType conversationType, int choiceIndex = -1)
		{
			int num = 2;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (storyComponent.ConversationRecordLs.Count >= 100)
					{
						num = 3;
						continue;
					}
					goto IL_0076;
				case 3:
					storyComponent.ConversationRecordLs.RemoveAt(0);
					goto IL_0076;
				case 1:
					{
						storyComponent.ConversationRecordLs.Add(new ConversationData
						{
							ConversationId = conversationID,
							ConversationType = conversationType,
							ChoiceIndex = choiceIndex
						});
						return;
					}
					IL_0076:
					num = 1;
					continue;
				}
				storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
				if (storyComponent == null)
				{
					return;
				}
				num = 0;
			}
		}

		public static void ClearConversationRecord()
		{
			int num = 0;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return;
					}
					break;
				case 1:
					storyComponent.ConversationRecordLs.Clear();
					return;
				}
				num = 1;
			}
		}

		public static List<ConversationData> GetAllConversationRecord()
		{
			int num = 0;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						return null;
					}
					break;
				case 1:
					return storyComponent.ConversationRecordLs;
				}
				num = 1;
			}
		}

		public static int GetLastBracketInt(string input)
		{
			int num = 3;
			Match match = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(input) ? 2 : 1);
					break;
				case 1:
					match = Regex.Match((string)(input), (string)("\\[(\\d+)\\]$"));
					num = ((!((Group)(match)).Success) ? 4 : 0);
					break;
				case 0:
					return int.Parse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(ExprUtility.Xor((-2097817526), (-2097817525)))])).Value);
				case 2:
					throw new ArgumentException("输入不能为空");
				case 4:
					throw new FormatException("未找到匹配的方括号整数");
				}
			}
		}
	}
}
