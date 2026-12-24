namespace VGame.FunctionView
{
	public static class BattleSettleSceneHelper
	{
		private sealed class ScoreScenePreparation
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <PrepareCoreAsync>d__8 : IAsyncStateMachine
			{
				public int <>1__state;

				public AsyncTaskMethodBuilder<SceneCharacterManager> <>t__builder;

				public ScoreScenePreparation <>4__this;

				private object <>u__1;

				private void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					ScoreScenePreparation scoreScenePreparation = <>4__this;
					SceneCharacterManager result;
					try
					{
						switch (0)
						{
						default:
							try
							{
								int num2 = ((num != 0) ? 0 : 1);
								ETTask<SceneCharacterManager> awaiter = default;
								while (true)
								{
									switch (num2)
									{
									default:
										awaiter = ((ETTask<SceneCharacterManager>)(BattleSettleComponentSystem.OpenSettlementScene((Scene)(scoreScenePreparation.scene), (scoreScenePreparation.viewData), (Func<bool>)(scoreScenePreparation.isCurrent)))).GetAwaiter();
										if (!((ETTask<SceneCharacterManager>)(awaiter)).IsCompleted)
										{
											num2 = 3;
											continue;
										}
										goto IL_00a6;
									case 1:
										awaiter = (ETTask<SceneCharacterManager>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_00a6;
									case 3:
										num = (<>1__state = 0);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									case 2:
										{
											result = ((ETTask<SceneCharacterManager>)(awaiter)).GetResult();
											break;
										}
										IL_00a6:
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
								default:
									Log.Error((Exception)(ex));
									result = null;
									break;
								}
							}
							break;
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						}
						Exception exception = ex2;
						<>1__state = -2;
						<>t__builder.SetException(exception);
						return;
					}
					switch (0)
					{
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

			private readonly Scene scene;

			private readonly BattleSettlementData viewData;

			private readonly Func<bool> isCurrent;

			private Task<SceneCharacterManager> preparationTask;

			public ScoreScenePreparation(Scene scene, BattleSettlementData viewData, Func<bool> isCurrent)
			{
				this.scene = scene;
				this.viewData = viewData;
				this.isCurrent = isCurrent;
			}

			public bool Matches(BattleSettlementData data)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return isCurrent();
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((viewData.SettleData == data.SettleData) ? 1 : 2);
				}
			}

			public Task<SceneCharacterManager> PrepareAsync()
			{
				int num = 2;
				Task<SceneCharacterManager> result = default;
				while (true)
				{
					Task<SceneCharacterManager> task;
					switch (num)
					{
					case 1:
						task = (preparationTask = ((BattleSettleSceneHelper.ScoreScenePreparation)(this)).PrepareCoreAsync());
						goto IL_004e;
					default:
						task = preparationTask;
						if (task == null)
						{
							result = task;
							num = 1;
							break;
						}
						goto IL_004e;
					case 0:
						{
							return result;
						}
						IL_004e:
						result = task;
						num = 0;
						break;
					}
				}
			}

			public SceneCharacterManager GetPreparedManager()
			{
				int num = 1;
				Task<SceneCharacterManager> task = default;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					case 3:
						num3 = ((task.Status == (TaskStatus)5) ? 1 : 0);
						goto IL_007d;
					case 4:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_007d;
					case 0:
						if (num2 == 0)
						{
							return null;
						}
						num = 2;
						continue;
					case 2:
						{
							return preparationTask.Result;
						}
						IL_007d:
						num2 = num3;
						num = 0;
						continue;
					}
					Task<SceneCharacterManager> task2 = preparationTask;
					if (task2 == null)
					{
						task = task2;
						num = 4;
					}
					else
					{
						task = task2;
						num = 3;
					}
				}
			}

			[AsyncStateMachine(typeof(<PrepareCoreAsync>d__8))]
			private Task<SceneCharacterManager> PrepareCoreAsync()
			{
				<PrepareCoreAsync>d__8 stateMachine = default;
				stateMachine.<>t__builder = AsyncTaskMethodBuilder<SceneCharacterManager>.Create();
				stateMachine.<>4__this = this;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public int version;

			public long sceneId;

			public Scene scene;

			public long? ownerId;

			internal bool <BeginSceneOpen>b__0()
			{
				int num = 8;
				Scene scene2 = default;
				BattleSettleComponent battleSettleComponent2 = default;
				int num2 = default;
				while (true)
				{
					int num3;
					switch (num)
					{
					default:
						if (version == sceneVersion)
						{
							num = 6;
							break;
						}
						goto IL_00ff;
					case 5:
						return (ownerId.HasValue ? 1 : 0) == 0;
					case 0:
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_012d;
					case 2:
						num3 = ((((Entity)(scene2)).InstanceId == sceneId) ? 1 : 0);
						goto IL_012d;
					case 4:
						return ((Entity)(battleSettleComponent2)).InstanceId == ownerId;
					case 7:
					{
						BattleSettleComponent battleSettleComponent = ((Entity)(this.scene)).GetComponent<BattleSettleComponent>();
						if (battleSettleComponent == null)
						{
							battleSettleComponent2 = battleSettleComponent;
							num = 5;
						}
						else
						{
							battleSettleComponent2 = battleSettleComponent;
							num = 4;
						}
						break;
					}
					case 6:
					{
						Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
						if (scene == null)
						{
							scene2 = scene;
							num = 0;
						}
						else
						{
							scene2 = scene;
							num = 2;
						}
						break;
					}
					case 3:
						if (num2 != 0)
						{
							num = 7;
							break;
						}
						goto IL_00ff;
					case 1:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_012d:
						num2 = num3;
						num = 3;
						break;
						IL_00ff:
						num = 1;
						break;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateCharacters>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SceneCharacterManager sceneCharacterManager;

			public bool isWin;

			public int[] characterConfigIds;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 10);
					(string, string, string, List<string>, float, float)[] array = default;
					int num4 = default;
					ETTask eTTask = default;
					string item2 = default;
					CBattleSettle cBattleSettle = default;
					string item = default;
					CUnit cUnit = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							array = new (string, string, string, List<string>, float, float)[characterConfigIds.Length];
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0091;
						case 17:
							num4 += 1;
							goto IL_0091;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							((SceneCharacterManager)(sceneCharacterManager)).SetBattleResult(((isWin ? ((byte)1) : ((byte)0))) != 0);
							if (characterConfigIds != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 11:
							item2 = ((CBattleSettle)(cBattleSettle)).AnimList[1];
							goto IL_023d;
						case 5:
							item2 = ((CBattleSettle)(cBattleSettle)).AnimList[3];
							goto IL_023d;
						case 18:
							item = ((CBattleSettle)(cBattleSettle)).AnimList[2];
							item2 = null;
							if (num4 == 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_023d;
						case 4:
							item = ((CBattleSettle)(cBattleSettle)).AnimList[ExprUtility.Multiply((-1691519837), (0))];
							item2 = null;
							if (num4 == 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_023d;
						case 13:
						{
							float num5 = 1913848805;
							float num6 = 1913848805;
							num5 = ((CBattleSettle)(cBattleSettle)).WinCreateYoffset;
							num6 = ((CBattleSettle)(cBattleSettle)).FailCreateYoffset;
							array[num4] = (((CUnit)(cUnit)).Prefab, item, item2, ((CBattleSettle)(cBattleSettle)).HidePartList, num5, num6);
							goto IL_02fe;
						}
						case 6:
							if (characterConfigIds.Length != 0)
							{
								num2 = 1;
								continue;
							}
							break;
						case 7:
							item2 = null;
							num2 = (isWin ? 4 : 18);
							continue;
						case 12:
							if (((CBattleSettle)(cBattleSettle)).AnimList != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_02fe;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						case 0:
							num2 = ((num4 >= characterConfigIds.Length) ? 14 : 3);
							continue;
						case 16:
							cBattleSettle = ((TbBattleSettle)(((Tables)(CfgManager.tables)).TbBattleSettle)).GetOrDefault((num3));
							if (cBattleSettle != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_02fe;
						case 8:
							if (((CBattleSettle)(cBattleSettle)).AnimList.Count > num4)
							{
								num2 = 7;
								continue;
							}
							goto IL_02fe;
						case 14:
							eTTask = ((ETTask)(((SceneCharacterManager)(sceneCharacterManager)).CreateCharacters((array), ((isWin ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0088;
						case 3:
							num3 = characterConfigIds[num4];
							cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((num3));
							if (cUnit != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_02fe;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0088:
							num2 = 2;
							continue;
							IL_023d:
							num2 = 13;
							continue;
							IL_0091:
							num2 = 0;
							continue;
							IL_02fe:
							num2 = 17;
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
		private struct <WaitForScoreScene>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSettlementData data;

			private ScoreScenePreparation <preparation>5__2;

			private TaskAwaiter<SceneCharacterManager> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					TaskAwaiter<SceneCharacterManager> taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<preparation>5__2 = scoreScenePreparation;
							if (<preparation>5__2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_010f;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 0:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0133;
						case 5:
							if (((BattleSettleSceneHelper.ScoreScenePreparation)(<preparation>5__2)).Matches((data)))
							{
								num2 = 3;
								continue;
							}
							goto IL_010f;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<SceneCharacterManager>*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 3:
							taskAwaiter = ((BattleSettleSceneHelper.ScoreScenePreparation)(<preparation>5__2)).PrepareAsync().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0133;
						case 4:
							{
								taskAwaiter.GetResult();
								flag = ((BattleSettleSceneHelper.ScoreScenePreparation)(<preparation>5__2)).Matches((data));
								break;
							}
							IL_010f:
							num2 = 1;
							continue;
							IL_0133:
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
					<preparation>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<preparation>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static GameObject settleSceneObj;

		private static BattleSettleComponent sceneOwner;

		private static int sceneVersion;

		private static ScoreScenePreparation scoreScenePreparation;

		internal static void RegisterScoreScene(Scene scene, BattleSettlementData data, Func<bool> isCurrent)
		{
			scoreScenePreparation = new ScoreScenePreparation(scene, data, isCurrent);
		}

		[AsyncStateMachine(typeof(<WaitForScoreScene>d__6))]
		public unsafe static ETTask<bool> WaitForScoreScene(BattleSettlementData data)
		{
			<WaitForScoreScene>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleSceneHelper.<WaitForScoreScene>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsCurrentScoreScene(BattleSettlementData data)
		{
			int num = 2;
			ScoreScenePreparation scoreScenePreparation = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((BattleSettleSceneHelper.ScoreScenePreparation)(scoreScenePreparation)).Matches((data));
				}
				ScoreScenePreparation scoreScenePreparation2 = BattleSettleSceneHelper.scoreScenePreparation;
				if (scoreScenePreparation2 == null)
				{
					scoreScenePreparation = scoreScenePreparation2;
					num = 1;
				}
				else
				{
					scoreScenePreparation = scoreScenePreparation2;
					num = 0;
				}
			}
		}

		public static SceneCharacterManager GetPreparedScoreScene(BattleSettlementData data)
		{
			ScoreScenePreparation scoreScenePreparation = default;
						goto __obf_state_82_default;
			__obf_state_82_default:
				scoreScenePreparation = BattleSettleSceneHelper.scoreScenePreparation;
				if (!data.IsPreview && scoreScenePreparation != null)
				{
					goto __obf_state_82_0;
				}
				goto IL_0047;
			__obf_state_82_0:
				if (((BattleSettleSceneHelper.ScoreScenePreparation)(scoreScenePreparation)).Matches((data)))
				{
					goto __obf_state_82_2;
				}
				goto IL_0047;
			__obf_state_82_2:
				{
					return ((BattleSettleSceneHelper.ScoreScenePreparation)(scoreScenePreparation)).GetPreparedManager();
				}
			IL_0047:
				return null;


		}

		internal static Func<bool> BeginSceneOpen(Scene scene)
		{
			int num = 0;
			BattleSettleComponent battleSettleComponent = default;
			<>c__DisplayClass9_0 obj7 = default;
			<>c__DisplayClass9_0 obj5 = default;
			<>c__DisplayClass9_0 obj2 = default;
			<>c__DisplayClass9_0 obj3 = default;
			long? ownerId = default;
			while (true)
			{
				<>c__DisplayClass9_0 obj4;
				<>c__DisplayClass9_0 obj6;
				long? num2;
				switch (num)
				{
				default:
				{
					<>c__DisplayClass9_0 obj8 = new <>c__DisplayClass9_0();
					obj8.scene = scene;
					obj8.sceneId = ((Entity)(obj8.scene)).InstanceId;
					BattleSettleComponent battleSettleComponent2 = ((Entity)(obj8.scene)).GetComponent<BattleSettleComponent>();
					if (battleSettleComponent2 == null)
					{
						battleSettleComponent = battleSettleComponent2;
						obj7 = obj8;
						obj5 = obj8;
						num = 1;
					}
					else
					{
						battleSettleComponent = battleSettleComponent2;
						obj7 = obj8;
						obj5 = obj8;
						num = 3;
					}
					break;
				}
				case 3:
					obj4 = obj5;
					obj6 = obj7;
					num2 = ((Entity)(battleSettleComponent)).InstanceId;
					goto IL_00a1;
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					num2 = null;
					goto IL_00a1;
				case 2:
					{
						<>c__DisplayClass9_0 obj = obj2;
						obj3.ownerId = ownerId;
						obj.version = (sceneVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
						scoreScenePreparation = null;
						return () =>
						{
							int num3 = 8;
							Scene scene3 = default;
							BattleSettleComponent battleSettleComponent4 = default;
							int num4 = default;
							while (true)
							{
								int num5;
								switch (num3)
								{
								default:
									if (obj.version == sceneVersion)
									{
										num3 = 6;
										break;
									}
									goto IL_00ff;
								case 5:
									return (obj.ownerId.HasValue ? 1 : 0) == 0;
								case 0:
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_012d;
								case 2:
									num5 = ((((Entity)(scene3)).InstanceId == obj.sceneId) ? 1 : 0);
									goto IL_012d;
								case 4:
									return ((Entity)(battleSettleComponent4)).InstanceId == obj.ownerId;
								case 7:
								{
									BattleSettleComponent battleSettleComponent3 = ((Entity)(obj.scene)).GetComponent<BattleSettleComponent>();
									if (battleSettleComponent3 == null)
									{
										battleSettleComponent4 = battleSettleComponent3;
										num3 = 5;
									}
									else
									{
										battleSettleComponent4 = battleSettleComponent3;
										num3 = 4;
									}
									break;
								}
								case 6:
								{
									Scene scene2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
									if (scene2 == null)
									{
										scene3 = scene2;
										num3 = 0;
									}
									else
									{
										scene3 = scene2;
										num3 = 2;
									}
									break;
								}
								case 3:
									if (num4 != 0)
									{
										num3 = 7;
										break;
									}
									goto IL_00ff;
								case 1:
									{
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									}
									IL_012d:
									num4 = num5;
									num3 = 3;
									break;
									IL_00ff:
									num3 = 1;
									break;
								}
							}
						};
					}
					IL_00a1:
					ownerId = num2;
					obj3 = obj6;
					obj2 = obj4;
					num = 2;
					break;
				}
			}
		}

		internal static GameObject BeginSceneClose()
		{
			sceneVersion += 1;
			scoreScenePreparation = null;
			return settleSceneObj;
		}

		public static SceneCharacterManager GetSceneCharacterManager()
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return ((GameObject)(gameObject)).GetComponent<SceneCharacterManager>();
				}
				GameObject gameObject2 = settleSceneObj;
				if ((object)gameObject2 == null)
				{
					gameObject = gameObject2;
					num = 0;
				}
				else
				{
					gameObject = gameObject2;
					num = 2;
				}
			}
		}

		internal static GameObject CreateBattleSettleScene(GameObject prefab)
		{
			BattleSettleSceneHelper.DestroySceneInstance();
			sceneOwner = ((Entity)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())).GetComponent<BattleSettleComponent>();
			settleSceneObj = UnityEngine.Object.Instantiate((GameObject)(prefab));
			return settleSceneObj;
		}

		internal static void DestroySceneForOwner(BattleSettleComponent owner)
		{
			switch (0)
			{
			}
			if (sceneOwner == owner)
			{
				BattleSettleSceneHelper.DestroySceneInstance();
			}
		}

		internal static void DestroySceneIfCurrent(GameObject instance)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(instance))
					{
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(settleSceneObj))
					{
						BattleSettleSceneHelper.DestroySceneInstance();
					}
					return;
				}
				num = 1;
			}
		}

		public static void DestorySettleScene()
		{
			BattleSettleSceneHelper.BeginSceneClose();
			BattleSettleSceneHelper.DestroySceneInstance();
		}

		private static void DestroySceneInstance()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(settleSceneObj));
					settleSceneObj = null;
					return;
				}
				sceneOwner = null;
				if ((UnityEngine.Object)(settleSceneObj))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void ClearCharacter()
		{
			int num = 1;
			SceneCharacterManager sceneCharacterManager = default;
			while (true)
			{
				switch (num)
				{
				default:
					sceneCharacterManager = BattleSettleSceneHelper.GetSceneCharacterManager();
					if (!(UnityEngine.Object)(sceneCharacterManager))
					{
						return;
					}
					break;
				case 0:
					((SceneCharacterManager)(sceneCharacterManager)).DestroyCharacters();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<CreateCharacters>d__18))]
		internal unsafe static ETTask CreateCharacters(SceneCharacterManager sceneCharacterManager, bool isWin, params int[] characterConfigIds)
		{
			<CreateCharacters>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.sceneCharacterManager = sceneCharacterManager;
			obj.isWin = isWin;
			obj.characterConfigIds = characterConfigIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleSceneHelper.<CreateCharacters>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
