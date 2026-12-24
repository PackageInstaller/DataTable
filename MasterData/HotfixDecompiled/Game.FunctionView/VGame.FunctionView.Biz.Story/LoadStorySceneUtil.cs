namespace VGame.FunctionView.Biz.Story
{
	public static class LoadStorySceneUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSceneInternal>d__3<T> : IAsyncStateMachine where T : FlowNode, ICutsceneNode
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryScene storyScene;

			public int sceneID;

			public T flowNode;

			public int sceneLightInfoId;

			public ALoader ownedLoader;

			public string reason;

			public bool checkReason;

			public Cutscene cutscene;

			public bool additive;

			private int <loadSceneId>5__2;

			private SceneLoaderComponent <sceneLoaderComponent>5__3;

			private LightingProfile <lightData>5__4;

			private RenderEnvironmentProfile <weatherProfile>5__5;

			private ALoader <loader>5__6;

			private StoryResourceScopeComponent <storyScope>5__7;

			private StoryComponent <storyComponent>5__8;

			private T <>7__wrap8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask<GameObject> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0238;
					}
					ETTask<List<GameObject>> awaiter2;
					if (num == (1))
					{
						awaiter2 = (ETTask<List<GameObject>>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_03d4;
					}
					<loadSceneId>5__2 = ((storyScene != null) ? ((CBasesScene)(storyScene)).Id : sceneID);
					Scene scene = ((Node)(flowNode)).ClientScene();
					TraceRt.ViewEnter((275299665));
					SceneLoaderComponent sceneLoaderComponent = ((Entity)(scene)).GetOrAddComponent<SceneLoaderComponent>();
					TraceRt.ViewExit();
					<sceneLoaderComponent>5__3 = sceneLoaderComponent;
					if (<sceneLoaderComponent>5__3 != null)
					{
						LoadStorySceneUtil.GetSceneWeatherLight((<loadSceneId>5__2), (sceneLightInfoId), (SceneLoaderComponent)(<sceneLoaderComponent>5__3), out <lightData>5__4, out <weatherProfile>5__5);
						<loader>5__6 = ownedLoader ?? ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("dialogue"), (((byte)(1))) != 0, (((byte)(0))) != 0);
						VGame.Model.Story story = ((Node)(flowNode)).GraphAgent<Story>();
						<storyScope>5__7 = ((story != null) ? ((Entity)(story)).GetComponent<StoryResourceScopeComponent>() : null);
						VGameAudioSignalSystem.TriggerSceneConditionSignal((((SceneLoaderComponent)(<sceneLoaderComponent>5__3)).CurrentSceneWeatherId));
						<storyComponent>5__8 = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
						if (string.IsNullOrEmpty(reason))
						{
							reason = DialogueUtil.GetSceneReason((ICutsceneNode)(flowNode), (sceneID));
						}
						<>7__wrap8 = flowNode;
						awaiter = ((ETTask<GameObject>)(((SceneLoaderComponent)(<sceneLoaderComponent>5__3)).LoadScene((ALoader)(<loader>5__6), (<loadSceneId>5__2), (string)(reason), (Action<float>)(null), ((checkReason ? ((byte)1) : ((byte)0))) != 0, (StoryResourceScopeComponent)(<storyScope>5__7)))).GetAwaiter();
						if (!((ETTask<GameObject>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0238;
					}
					goto end_IL_0007;
					IL_047e:
					GameObject gameObject = ((ICutsceneNode)(flowNode)).sceneObj;
					VGameScene vGameScene = (((object)gameObject != null) ? ((GameObject)(gameObject)).GetComponent<VGameScene>() : null);
					if ((UnityEngine.Object)(vGameScene) != (UnityEngine.Object)(null) && <storyComponent>5__8 != null && (UnityEngine.Object)(<lightData>5__4) != (UnityEngine.Object)(null))
					{
						((VGameScene)(vGameScene)).SwitchLightingSettings((LightingProfile)(<lightData>5__4), (RenderEnvironmentProfile)(<weatherProfile>5__5));
					}
					goto end_IL_0007;
					IL_03d4:
					List<GameObject>.Enumerator enumerator = ((ETTask<List<GameObject>>)(awaiter2)).GetResult().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GameObject current = enumerator.Current;
							if (((ICutsceneNode)(flowNode)).additiveSceneObjs != null)
							{
								((ICutsceneNode)(flowNode)).additiveSceneObjs.Add(current);
							}
							if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null) && cutscene.AdditiveScenes != null)
							{
								cutscene.AdditiveScenes.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					goto IL_047e;
					IL_0238:
					GameObject gameObject2 = ((ETTask<GameObject>)(awaiter)).GetResult();
					((ICutsceneNode)(<>7__wrap8)).sceneObj = (GameObject)(gameObject2);
					<>7__wrap8 = null;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						cutscene.ChangedCharacterDict = ((ICutsceneNode)(flowNode)).ChangedCharacterDict;
					}
					if ((UnityEngine.Object)(((ICutsceneNode)(flowNode)).sceneObj) != (UnityEngine.Object)(null))
					{
						((ICutsceneNode)(flowNode)).OnSetSceneObj();
					}
					if (additive)
					{
						if (((ICutsceneNode)(flowNode)).additiveSceneObjs != null)
						{
							((ICutsceneNode)(flowNode)).additiveSceneObjs.Clear();
						}
						if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null) && cutscene.AdditiveScenes != null)
						{
							cutscene.AdditiveScenes.Clear();
						}
						awaiter2 = ((ETTask<List<GameObject>>)(((SceneLoaderComponent)(<sceneLoaderComponent>5__3)).LoadSceneAddition((ALoader)(<loader>5__6), (<loadSceneId>5__2), (string)(reason), (Action<float>)(null), ((checkReason ? ((byte)1) : ((byte)0))) != 0, (StoryResourceScopeComponent)(<storyScope>5__7)))).GetAwaiter();
						if (!((ETTask<List<GameObject>>)(awaiter2)).IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_03d4;
					}
					goto IL_047e;
					end_IL_0007:;
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<sceneLoaderComponent>5__3 = null;
					<lightData>5__4 = null;
					<weatherProfile>5__5 = null;
					<loader>5__6 = null;
					<storyScope>5__7 = null;
					<storyComponent>5__8 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<sceneLoaderComponent>5__3 = null;
				<lightData>5__4 = null;
				<weatherProfile>5__5 = null;
				<loader>5__6 = null;
				<storyScope>5__7 = null;
				<storyComponent>5__8 = null;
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
		private struct <LoadStoryScene>d__1<T> : IAsyncStateMachine where T : FlowNode, ICutsceneNode
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ALoader ownedLoader;

			public T flowNode;

			public int sceneID;

			public int sceneLightInfoId;

			public StoryScene storyScene;

			public Cutscene cutscene;

			public bool additive;

			public string reason;

			public bool checkReason;

			private StoryComponent <storyComponent>5__2;

			private int? <storyId>5__3;

			private bool <hasLoading>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask<bool> awaiter2;
					ETTask awaiter;
					bool flag;
					ET.EventSystem eventSystem;
					Scene clientScene;
					ETTask eTTask;
					switch (num)
					{
					default:
					{
						if (ownedLoader == null)
						{
							ownedLoader = TryGetStoryOwnedLoader(flowNode);
						}
						<storyComponent>5__2 = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
						VGame.Model.Story story = ((Node)(flowNode)).GraphAgent<Story>();
						<storyId>5__3 = ((story != null) ? new int?(((Story)(story)).StoryId) : ((int?)null));
						if (((!(<storyId>5__3 > 0)) ? (0) : ((((StoryComponent)(<storyComponent>5__2)).GetLastSceneStoryID() == <storyId>5__3) ? 1 : 0)) == 0 && !((UILoadingComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<UILoadingComponent>())).HasLoading())
						{
							awaiter2 = ((ETTask<bool>)(((StoryComponent)(<storyComponent>5__2)).TriggerSwitchStorySceneLoading((sceneID)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter2)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter2;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_01a3;
						}
						((StoryComponent)(<storyComponent>5__2)).RecordStorySceneID((sceneID));
						awaiter = ((ETTask)(LoadSceneInternal(flowNode, sceneID, sceneLightInfoId, storyScene, cutscene, additive, reason, checkReason, ownedLoader))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 3);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_03e1;
					}
					case 0:
						awaiter2 = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01a3;
					case 1:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0266;
					case 2:
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_031c;
					case 3:
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03e1;
						}
						IL_03e1:
						((ETTask)(awaiter)).GetResult();
						break;
						IL_01a3:
						flag = ((ETTask<bool>)(awaiter2)).GetResult();
						<hasLoading>5__4 = flag;
						awaiter = ((ETTask)(LoadSceneInternal(flowNode, sceneID, sceneLightInfoId, storyScene, cutscene, additive, reason, checkReason, ownedLoader))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0266;
						IL_031c:
						((ETTask)(awaiter)).GetResult();
						break;
						IL_0266:
						((ETTask)(awaiter)).GetResult();
						if (!<hasLoading>5__4)
						{
							break;
						}
						eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						clientScene = YIUIComponent.ClientScene;
						TraceRt.ViewEnter((321536292));
						eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
						TraceRt.ViewExit();
						awaiter = ((ETTask)(eTTask)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 2);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_031c;
					}
					((StoryComponent)(<storyComponent>5__2)).SetLastSceneStoryID((<storyId>5__3));
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					<storyComponent>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<storyComponent>5__2 = null;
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

		internal unsafe static void AddScenePrefabDependencies(CBasesScene scene, List<string> paths)
		{
			int num = 2;
			<>c__DisplayClass0_0 obj = default;
			string[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Add((string)(((CBasesScene)(scene)).SceneReskey), ref *(LoadStorySceneUtil.<>c__DisplayClass0_0*)((UIntPtr)(&obj)));
					array = ((CBasesScene)(scene)).AdditiveSceneReskeys;
					num2 = 0;
					goto IL_006d;
				case 3:
					if (num2 < array.Length)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						Add((string)(array[num2]), ref *(LoadStorySceneUtil.<>c__DisplayClass0_0*)((UIntPtr)(&obj)));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006d;
					}
					IL_006d:
					num = 3;
					continue;
				}
				obj.paths = paths;
				if (scene == null)
				{
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<LoadStoryScene>d__1<>))]
		public unsafe static ETTask LoadStoryScene<T>(int sceneID, T flowNode, StoryScene storyScene = null, Cutscene cutscene = null, bool additive = true, string reason = null, bool checkReason = false, ALoader ownedLoader = null, int sceneLightInfoId = 0) where T : FlowNode, ICutsceneNode
		{
			<LoadStoryScene>d__1<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.sceneID = sceneID;
			stateMachine.flowNode = flowNode;
			stateMachine.storyScene = storyScene;
			stateMachine.cutscene = cutscene;
			stateMachine.additive = additive;
			stateMachine.reason = reason;
			stateMachine.checkReason = checkReason;
			stateMachine.ownedLoader = ownedLoader;
			stateMachine.sceneLightInfoId = sceneLightInfoId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private static ALoader TryGetStoryOwnedLoader<T>(T flowNode) where T : FlowNode, ICutsceneNode
		{
			try
			{
				VGame.Model.Story story = ((Node)(flowNode)).GraphAgent<Story>();
				if (story == null)
				{
					return null;
				}
				Scene scene = ((Node)(flowNode)).ClientScene();
				StoryComponent storyComponent = ((scene != null) ? ((Entity)(scene)).GetComponent<StoryComponent>() : null);
				if (storyComponent == null)
				{
					return null;
				}
				return StoryResourcesCollector.GetStoryLoader((StoryComponent)(storyComponent), (((Story)(story)).StoryId));
			}
			catch (Exception ex)
			{
				Log.LogWarning((string)(ZString.Format((string)("[Story] TryGetStoryOwnedLoader 失败，回退 dialogue loader：{0}"), (string)(ex.Message))));
				return null;
			}
		}

		[AsyncStateMachine(typeof(<LoadSceneInternal>d__3<>))]
		private unsafe static ETTask LoadSceneInternal<T>(T flowNode, int sceneID, int sceneLightInfoId, StoryScene storyScene, Cutscene cutscene, bool additive, string reason = null, bool checkReason = false, ALoader ownedLoader = null) where T : FlowNode, ICutsceneNode
		{
			<LoadSceneInternal>d__3<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.flowNode = flowNode;
			stateMachine.sceneID = sceneID;
			stateMachine.sceneLightInfoId = sceneLightInfoId;
			stateMachine.storyScene = storyScene;
			stateMachine.cutscene = cutscene;
			stateMachine.additive = additive;
			stateMachine.reason = reason;
			stateMachine.checkReason = checkReason;
			stateMachine.ownedLoader = ownedLoader;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		public static cfg.Cultivation.EWeatherType GetWeatherType(int weatherID)
		{
			int num = 3;
			cfg.Cultivation.CWeather cWeather = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					cfg.Cultivation.CWeather cWeather2 = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((weatherID));
					if (cWeather2 == null)
					{
						cWeather = cWeather2;
						num = 1;
					}
					else
					{
						cWeather = cWeather2;
						num = 2;
					}
					break;
				}
				case 0:
					return (cfg.Cultivation.EWeatherType)(1);
				default:
					num = ((weatherID <= 0) ? 0 : 4);
					break;
				case 1:
					return (cfg.Cultivation.EWeatherType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
				}
			}
		}

		public static int ResolveSceneLightInfoId(int sceneID, int sceneStateId, cfg.Cultivation.EWeatherType weatherType)
		{
			int num = 0;
			SceneLightInfo sceneLightInfo = default;
			SceneLightData sceneLightData = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return 0;
				case 3:
					if (((SceneLightInfo)(sceneLightInfo)).SceneLightDataList.Length == 0)
					{
						goto IL_008d;
					}
					num = 1;
					break;
				default:
					sceneLightInfo = ((TbSceneLightInfo)(((Tables)(CfgManager.tables)).TbSceneLightInfo)).GetOrDefault((sceneID));
					if (sceneLightInfo != null)
					{
						num = 3;
						break;
					}
					goto IL_008d;
				case 4:
					return 0;
				case 1:
				{
					SceneLightData sceneLightData2 = LoadStorySceneUtil.MatchSceneLightData((SceneLightInfo)(sceneLightInfo), (sceneStateId), (cfg.Cultivation.EWeatherType)((int)weatherType));
					if (sceneLightData2 == null)
					{
						sceneLightData = sceneLightData2;
						num = 5;
					}
					else
					{
						sceneLightData = sceneLightData2;
						num = 2;
					}
					break;
				}
				case 2:
					{
						return ((SceneLightData)(sceneLightData)).SceneLightInfoId;
					}
					IL_008d:
					num = 4;
					break;
				}
			}
		}

		public static SceneLightData GetSceneLightDataByInfoId(int sceneID, int sceneLightInfoId)
		{
			int num = 6;
			SceneLightData[] array = default;
			SceneLightInfo sceneLightInfo = default;
			int num2 = default;
			SceneLightData sceneLightData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
					array = ((SceneLightInfo)(sceneLightInfo)).SceneLightDataList;
					num2 = 0;
					goto IL_00f2;
				case 1:
					if (((SceneLightData)(sceneLightData)).SceneLightInfoId == sceneLightInfoId)
					{
						return sceneLightData;
					}
					goto IL_009f;
				case 3:
					sceneLightData = array[num2];
					if (sceneLightData != null)
					{
						num = 1;
						break;
					}
					goto IL_009f;
				case 0:
					obj2 = ((SceneLightInfo)(sceneLightInfo)).SceneLightDataList;
					goto IL_0151;
				case 4:
					if (num2 < array.Length)
					{
						num = 3;
						break;
					}
					return null;
				case 2:
					num2 += 1;
					goto IL_00f2;
				case 5:
					sceneLightInfo = ((TbSceneLightInfo)(((Tables)(CfgManager.tables)).TbSceneLightInfo)).GetOrDefault((sceneID));
					if (sceneLightInfo == null)
					{
						obj2 = null;
						goto IL_0151;
					}
					num = 0;
					break;
				default:
					if (sceneLightInfoId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					num = 5;
					break;
				case 8:
					{
						if (obj == null)
						{
							return null;
						}
						num = 7;
						break;
					}
					IL_009f:
					num = 2;
					break;
					IL_0151:
					obj = obj2;
					num = 8;
					break;
					IL_00f2:
					num = 4;
					break;
				}
			}
		}

		public unsafe static bool ApplySceneLight(int sceneID, int sceneLightInfoId, VGameScene vGameScene)
		{
			int num = 4;
			SceneLightData sceneLightData = default;
			LightingProfile lightingProfile = default;
			RenderEnvironmentProfile renderEnvironmentProfile = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					Log.Warning((string)(ZString.Format((string)("[Story] 预览光照未找到灯光行: sceneID:{0} sceneLightInfoId:{1}"), (sceneID), (sceneLightInfoId))));
					return (byte)(0) != 0;
				case 1:
					LoadStorySceneUtil.ResolveLightAndWeather((SceneLightData)(sceneLightData), out *(LightingProfile*)((UIntPtr)(&lightingProfile)), out *(RenderEnvironmentProfile*)((UIntPtr)(&renderEnvironmentProfile)));
					num = ((!(UnityEngine.Object)(lightingProfile) == (UnityEngine.Object)(null)) ? 5 : 0);
					break;
				case 6:
					if (sceneLightInfoId <= 0)
					{
						goto IL_00cf;
					}
					num = 3;
					break;
				default:
					if (!(UnityEngine.Object)(vGameScene) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00cf;
				case 3:
					sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((sceneID), (sceneLightInfoId));
					num = ((sceneLightData == null) ? 2 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						((VGameScene)(vGameScene)).SwitchLightingSettings((LightingProfile)(lightingProfile), (RenderEnvironmentProfile)(renderEnvironmentProfile));
						return (byte)(1) != 0;
					}
					IL_00cf:
					num = 7;
					break;
				}
			}
		}

		private static void ResolveLightAndWeather(SceneLightData data, out LightingProfile lightData, out RenderEnvironmentProfile weatherProfile)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					lightData = DialogueUtil.GetPreloadedAsset<LightingProfile>((string)(((SceneLightData)(data)).SceneLightmapData));
					weatherProfile = null;
					if (!string.IsNullOrEmpty(((SceneLightData)(data)).SceneWeatherData))
					{
						break;
					}
					return;
				case 1:
					weatherProfile = DialogueUtil.GetPreloadedAsset<RenderEnvironmentProfile>((string)(((SceneLightData)(data)).SceneWeatherData));
					return;
				}
				num = 1;
			}
		}

		private static SceneLightData MatchSceneLightData(SceneLightInfo lightCfg, int sceneStateId, cfg.Cultivation.EWeatherType weatherType)
		{
			if (lightCfg != null)
			{
				int num = 0;
				int num2 = default;
				SceneLightData[] array = default;
				SceneLightData sceneLightData2 = default;
				SceneLightData sceneLightData = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 < array.Length)
						{
							num = 3;
							continue;
						}
						return sceneLightData2;
					case 3:
						sceneLightData = array[num2];
						if (((SceneLightData)(sceneLightData)).SceneStateId == sceneStateId)
						{
							num = 2;
							continue;
						}
						goto IL_0053;
					case 5:
						sceneLightData2 = null;
						array = ((SceneLightInfo)(lightCfg)).SceneLightDataList;
						num2 = 0;
						goto IL_004a;
					case 4:
						num2 += 1;
						goto IL_004a;
					case 2:
						{
							if (((SceneLightData)(sceneLightData)).SceneWeatherId == weatherType)
							{
								return sceneLightData;
							}
							if (sceneLightData2 == null)
							{
								sceneLightData2 = sceneLightData;
							}
							goto IL_0053;
						}
						IL_0053:
						num = 4;
						continue;
						IL_004a:
						num = 1;
						continue;
					}
					if (((SceneLightInfo)(lightCfg)).SceneLightDataList.Length != 0)
					{
						num = 5;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private unsafe static void GetSceneWeatherLight(int sceneId, int sceneLightInfoId, SceneLoaderComponent sceneLoaderComponent, out LightingProfile lightData, out RenderEnvironmentProfile weatherProfile)
		{
			int num = 2;
			object obj2 = default;
			int num5 = default;
			int num7 = default;
			int num9 = default;
			int num11 = default;
			object obj4 = default;
			object obj6 = default;
			SceneLightData sceneLightData = default;
			SceneLightInfo sceneLightInfo = default;
			SceneLoaderComponent sceneLoaderComponent4 = default;
			object obj23 = default;
			int num27 = default;
			int num26 = default;
			int num25 = default;
			int num24 = default;
			object obj22 = default;
			object obj21 = default;
			object obj20 = default;
			object obj14 = default;
			object obj12 = default;
			object obj10 = default;
			int num19 = default;
			int num17 = default;
			int num15 = default;
			int num13 = default;
			object obj8 = default;
			object obj19 = default;
			int num23 = default;
			int num22 = default;
			int num21 = default;
			int num20 = default;
			object obj18 = default;
			object obj17 = default;
			object obj16 = default;
			object obj15 = default;
			SceneLoaderComponent sceneLoaderComponent2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int num4;
				int num6;
				int num8;
				int num10;
				object obj3;
				object obj5;
				string text;
				SceneLoaderComponent sceneLoaderComponent3;
				int num3;
				object obj7;
				int num12;
				int num14;
				int num16;
				int num18;
				object obj9;
				object obj11;
				object obj13;
				string text2;
				switch (num)
				{
				case 10:
					Log.Warning((string)(ZString.Format((string)("[Story] SwitchLightingSettings 未找到灯光行: sceneID:{0} sceneLightInfoId:{1}"), (sceneId), (sceneLightInfoId))));
					return;
				case 1:
					obj = obj2;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					obj3 = obj4;
					obj5 = obj6;
					text = "loaded";
					goto IL_02c0;
				case 12:
				{
					LoadStorySceneUtil.ResolveLightAndWeather((SceneLightData)(sceneLightData), out lightData, out weatherProfile);
					int num32 = ((SceneLightData)(sceneLightData)).SceneStateId;
					cfg.Cultivation.EWeatherType eWeatherType = ((SceneLightData)(sceneLightData)).SceneWeatherId;
					string text3 = ((SceneLightData)(sceneLightData)).SceneLightmapData;
					string text4 = ((SceneLightData)(sceneLightData)).SceneWeatherData;
					if (!(UnityEngine.Object)(lightData) != (UnityEngine.Object)(null))
					{
						obj6 = text4;
						obj4 = text3;
						num11 = (int)eWeatherType;
						num9 = num32;
						num7 = sceneLightInfoId;
						num5 = sceneId;
						obj2 = "[Story] SwitchLightingSettings 调试: sceneID:{0} sceneLightInfoId:{1} 行状态:{2} 行天气:{3} SceneLightmapData:{4} SceneWeatherData:{5} lightProfile:{6} weatherProfile:{7}";
						num = 0;
					}
					else
					{
						obj6 = text4;
						obj4 = text3;
						num11 = (int)eWeatherType;
						num9 = num32;
						num7 = sceneLightInfoId;
						num5 = sceneId;
						obj2 = "[Story] SwitchLightingSettings 调试: sceneID:{0} sceneLightInfoId:{1} 行状态:{2} 行天气:{3} SceneLightmapData:{4} SceneWeatherData:{5} lightProfile:{6} weatherProfile:{7}";
						num = 1;
					}
					break;
				}
				default:
					lightData = null;
					weatherProfile = null;
					((SceneLoaderComponent)(sceneLoaderComponent)).CurrentSceneStateId = (-1);
					((SceneLoaderComponent)(sceneLoaderComponent)).CurrentSceneWeatherId = (-1);
					sceneLightInfo = ((TbSceneLightInfo)(((Tables)(CfgManager.tables)).TbSceneLightInfo)).GetOrDefault((sceneId));
					if (sceneLightInfo != null)
					{
						num = 8;
						break;
					}
					return;
				case 14:
					((SceneLoaderComponent)(sceneLoaderComponent)).CurrentSceneStateId = (((SceneLightData)(sceneLightData)).SceneStateId);
					if (!(UnityEngine.Object)(weatherProfile) != (UnityEngine.Object)(null))
					{
						sceneLoaderComponent4 = sceneLoaderComponent;
						num = 6;
					}
					else
					{
						sceneLoaderComponent4 = sceneLoaderComponent;
						num = 13;
					}
					break;
				case 5:
				{
					object obj24 = obj23;
					int num28 = num27;
					int num29 = num26;
					int num30 = num25;
					int num31 = num24;
					object obj25 = obj22;
					object obj26 = obj21;
					object obj27 = obj20;
					if (!(UnityEngine.Object)(weatherProfile) != (UnityEngine.Object)(null))
					{
						obj14 = obj27;
						obj12 = obj26;
						obj10 = obj25;
						num19 = num31;
						num17 = num30;
						num15 = num29;
						num13 = num28;
						obj8 = obj24;
						num = 3;
					}
					else
					{
						obj14 = obj27;
						obj12 = obj26;
						obj10 = obj25;
						num19 = num31;
						num17 = num30;
						num15 = num29;
						num13 = num28;
						obj8 = obj24;
						num = 11;
					}
					break;
				}
				case 4:
					Log.Info((string)(ZString.Format((string)(obj19), (num23), (num22), (num21), (cfg.Cultivation.EWeatherType)(num20), (string)(obj18), (string)(obj17), (string)(obj16), (string)(obj15))));
					if (!(UnityEngine.Object)(lightData) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 8:
					if (((SceneLightInfo)(sceneLightInfo)).SceneLightDataList.Length == 0)
					{
						return;
					}
					num = 7;
					break;
				case 7:
					sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((sceneId), (sceneLightInfoId));
					num = ((sceneLightData == null) ? 10 : 12);
					break;
				case 13:
					sceneLoaderComponent3 = sceneLoaderComponent4;
					num3 = (int)((SceneLightData)(sceneLightData)).SceneWeatherId;
					goto IL_0348;
				case 3:
					obj7 = obj8;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					text2 = "null";
					goto IL_0311;
				case 11:
					obj7 = obj8;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					text2 = "loaded";
					goto IL_0311;
				case 0:
					obj = obj2;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					obj3 = obj4;
					obj5 = obj6;
					text = "null";
					goto IL_02c0;
				case 6:
					sceneLoaderComponent3 = sceneLoaderComponent4;
					num3 = -1;
					goto IL_0348;
				case 9:
					{
						((SceneLoaderComponent)(sceneLoaderComponent2)).CurrentSceneWeatherId = (num2);
						return;
					}
					IL_0311:
					obj15 = text2;
					obj16 = obj13;
					obj17 = obj11;
					obj18 = obj9;
					num20 = num18;
					num21 = num16;
					num22 = num14;
					num23 = num12;
					obj19 = obj7;
					num = 4;
					break;
					IL_0348:
					num2 = num3;
					sceneLoaderComponent2 = sceneLoaderComponent3;
					num = 9;
					break;
					IL_02c0:
					obj20 = text;
					obj21 = obj5;
					obj22 = obj3;
					num24 = num10;
					num25 = num8;
					num26 = num6;
					num27 = num4;
					obj23 = obj;
					num = 5;
					break;
				}
			}
		}
	}
}
