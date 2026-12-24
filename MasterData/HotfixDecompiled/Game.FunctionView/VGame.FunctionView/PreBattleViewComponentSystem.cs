namespace VGame.FunctionView
{
	[FriendOf(typeof(PreBattleViewComponent))]
	public static class PreBattleViewComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_PreBattleViewComponent_AwakeSystem : AwakeSystem<PreBattleViewComponent>
		{
			protected override void Awake(PreBattleViewComponent self)
			{
				PreBattleViewComponentSystem.Awake((PreBattleViewComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_PreBattleViewComponent_DestroySystem : DestroySystem<PreBattleViewComponent>
		{
			protected override void Destroy(PreBattleViewComponent self)
			{
				PreBattleViewComponentSystem.Destroy((PreBattleViewComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseLoading>d__23 : IAsyncStateMachine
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((280491147));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0049;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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
		private struct <EnterPVPSelect>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleViewComponent self;

			public List<PVPBattleCharacterData> confirmedCharacters;

			public List<PVPBattleCharacterData> candidates;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 26, 
						0 => 0, 
						1 => 25, 
						_ => 3, 
					};
					ET.EventSystem eventSystem9 = default;
					Scene scene11 = default;
					ref PVPSelectLoadEvent reference6 = default;
					int slotIndex = default;
					List<PVPBattleCharacterData> list = default;
					ref PVPSelectLoadEvent reference3 = default;
					PVPSelectLoadEvent pVPSelectLoadEvent = default;
					Scene scene6 = default;
					ET.EventSystem eventSystem4 = default;
					ETTask eTTask = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					ETTask<bool> eTTask2 = default;
					ET.EventSystem eventSystem2 = default;
					Scene scene3 = default;
					ref PVPSelectLoadEvent reference = default;
					int num5 = default;
					ET.EventSystem eventSystem7 = default;
					Scene scene9 = default;
					ref PVPSelectLoadEvent reference5 = default;
					object data = default;
					Scene scene2 = default;
					while (true)
					{
						ET.EventSystem eventSystem3;
						Scene scene5;
						ref PVPSelectLoadEvent reference2;
						object obj;
						ET.EventSystem eventSystem5;
						Scene scene7;
						ref PVPSelectLoadEvent reference4;
						int num6;
						switch (num2)
						{
						default:
							self.PVPSelectSlots.Clear();
							if (confirmedCharacters != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_01e3;
						case 12:
						{
							ET.EventSystem eventSystem8 = eventSystem9;
							Scene scene10 = scene11;
							reference6.slotIndex = slotIndex;
							if (list.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								reference3 = ref pVPSelectLoadEvent;
								scene6 = scene10;
								eventSystem4 = eventSystem8;
								num2 = 16;
							}
							else
							{
								reference3 = ref pVPSelectLoadEvent;
								scene6 = scene10;
								eventSystem4 = eventSystem8;
								num2 = 5;
							}
							continue;
						}
						case 5:
							eventSystem3 = eventSystem4;
							scene5 = scene6;
							reference2 = ref reference3;
							obj = list[0];
							goto IL_067d;
						case 4:
							eTTask = ((ETTask)(PreBattleViewComponentSystem.LoadUnit((PreBattleViewComponent)(self), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_032b;
						case 20:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_023e;
						case 21:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 17:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 24:
							eventSystem5 = eventSystem2;
							scene7 = scene3;
							reference4 = ref reference;
							num6 = -1;
							goto IL_0645;
						case 6:
							num5 = 0;
							goto IL_0271;
						case 9:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0271;
						case 14:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							if (num5 < confirmedCharacters.Count)
							{
								num2 = 10;
								continue;
							}
							goto IL_01e3;
						case 26:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0182;
						case 16:
							eventSystem3 = eventSystem4;
							scene5 = scene6;
							reference2 = ref reference3;
							obj = null;
							goto IL_067d;
						case 7:
						{
							ET.EventSystem eventSystem6 = eventSystem7;
							Scene scene8 = scene9;
							reference5.data = (PVPBattleCharacterData)data;
							pVPSelectLoadEvent.bSilent = (byte)(1) != 0;
							PVPSelectLoadEvent pVPSelectLoadEvent2 = pVPSelectLoadEvent;
							TraceRt.ViewEnter((ExprUtility.Add((287377489), (-154305907))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(scene8), (pVPSelectLoadEvent2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0182;
						}
						case 27:
							eventSystem5 = eventSystem2;
							scene7 = scene3;
							reference4 = ref reference;
							num6 = list.Count - ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0645;
						case 18:
						{
							scene2 = ((Entity)(self)).CurrentScene();
							Scene scene4 = scene2;
							TraceRt.ViewEnter((111298762));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene4));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_023e;
						}
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_032b;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0313;
						case 1:
							self.PVPSelectSlots[num5] = confirmedCharacters[num5];
							goto IL_02b6;
						case 23:
							if (confirmedCharacters[num5] != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_02b6;
						case 2:
						{
							list = ((PreBattleViewComponent)(self)).GetOnStageCharacters();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							pVPSelectLoadEvent = default;
							if (list.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								reference = ref pVPSelectLoadEvent;
								scene3 = clientScene;
								eventSystem2 = eventSystem;
								num2 = 24;
							}
							else
							{
								reference = ref pVPSelectLoadEvent;
								scene3 = clientScene;
								eventSystem2 = eventSystem;
								num2 = 27;
							}
							continue;
						}
						case 13:
							((PreBattleViewComponent)(self)).SetRoundCandidates((List<PVPBattleCharacterData>)(candidates));
							eTTask2 = ((ETTask<bool>)(PreBattleViewComponentSystem.PreloadSelectResources((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_0313;
						case 10:
							if (num5 < 3)
							{
								num2 = 23;
								continue;
							}
							goto IL_01e3;
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_054e;
						case 11:
						{
							bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
							if (!((PreBattleViewComponent)(self)).IsLoadedUnit && !flag)
							{
								num2 = 18;
								continue;
							}
							goto IL_054e;
						}
						case 19:
						{
							Scene scene = scene2;
							int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
							int num4 = 2;
							TraceRt.ViewEnter((518050739));
							BattleAPI.SetTeamState((Scene)(scene), (num3), (ETeamState)(num4));
							TraceRt.ViewExit();
							goto IL_023e;
						}
						case 22:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_054e:
							num2 = 2;
							continue;
							IL_023e:
							num2 = 4;
							continue;
							IL_01e3:
							num2 = 13;
							continue;
							IL_032b:
							num2 = 15;
							continue;
							IL_02b6:
							num2 = 9;
							continue;
							IL_0313:
							num2 = 11;
							continue;
							IL_067d:
							data = obj;
							reference5 = ref reference2;
							scene9 = scene5;
							eventSystem7 = eventSystem3;
							num2 = 7;
							continue;
							IL_0182:
							num2 = 22;
							continue;
							IL_0271:
							num2 = 8;
							continue;
							IL_0645:
							slotIndex = num6;
							reference6 = ref reference4;
							scene11 = scene7;
							eventSystem9 = eventSystem5;
							num2 = 12;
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
		private struct <LoadStageAssetsAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PreBattleViewComponent self;

			private ETTask <presentationLoad>5__2;

			private AssetScopeBinder.LoaderLease <lease>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						2 => 8, 
						1 => 2, 
						_ => 4, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f8;
						case 11:
							if (((ALoader)(<lease>5__3.Loader)).IsLoading)
							{
								num2 = 10;
								continue;
							}
							goto IL_026b;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c1;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_026b;
						case 10:
							eTTask = ((ETTask)(((ResLoader)((ResLoader)<lease>5__3.Loader)).WaitForFinish())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ff;
						case 6:
							<lease>5__3 = AssetScopeBinder.AcquireLoader((string)("PreBattleStage"));
							self.StageLease = <lease>5__3;
							((ALoader)(<lease>5__3.Loader)).AddLoadTask((string)(PreBattleViewComponent.PreBattleGOPath));
							((ALoader)(<lease>5__3.Loader)).AddLoadTask((string)(PreBattleViewComponent.UnitBGPath));
							eTTask = ((ETTask)(((ALoader)(<lease>5__3.Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_02f8;
						case 3:
							eTTask = ((ETTask)(<presentationLoad>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00c1;
						default:
							<presentationLoad>5__2 = ((PreBattleViewComponent)(self)).LoadPresentationAssets();
							<lease>5__3 = self.StageLease;
							num2 = ((!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <lease>5__3)))->IsValid) ? 6 : 11);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ff;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_026b;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = self.StageLease.LeaseId == <lease>5__3.LeaseId;
								break;
							}
							IL_00c1:
							num2 = 5;
							continue;
							IL_02f8:
							num2 = 1;
							continue;
							IL_026b:
							num2 = 3;
							continue;
							IL_00ff:
							num2 = 7;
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
					<presentationLoad>5__2 = null;
					<lease>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<presentationLoad>5__2 = null;
				<lease>5__3 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadUnit>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleViewComponent self;

			public bool preloadBackupPresentation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_SceneChangeLoadBattle evt_SceneChangeLoadBattle = new Evt_SceneChangeLoadBattle
							{
								Stage = (EBattleResStage)(1),
								bOutsideBattle = ((byte)(1) != 0),
								PreviewSetup = ((PreBattleViewComponent)(self)).PreviewSetup,
								PreloadBackupPresentation = preloadBackupPresentation
							};
							TraceRt.ViewEnter((455016303));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_SceneChangeLoadBattle));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016b;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_016b:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenCultivation>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleViewComponent self;

			private TeamSaveData <saveData>5__2;

			private VGame.Battle.Model.TeamExtraBuildData <extraData>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						4 => 0, 
						0 => 12, 
						3 => 4, 
						2 => 16, 
						1 => 5, 
						_ => 18, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							DungeonComponent dungeonComponent = ((Entity)(((Entity)(self)).ClientScene())).DungeonComp();
							<saveData>5__2 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(1))) != 0);
							<extraData>5__3 = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
							if (<saveData>5__2 != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_03dd;
						}
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0246;
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Multiply((719987541), (817263))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(clientScene2), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0246;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04dd;
						case 9:
							eTTask = ((ETTask)(PreBattleViewComponentSystem.OpenLoading((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0089;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						case 11:
							if (<saveData>5__2.boardList[0] != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_03dd;
						case 17:
						{
							((ETTask)(eTTask)).GetResult();
							BattleSetupData battleSetupData = ((PreBattleViewComponent)(self)).PreviewSetup;
							TraceRt.ViewEnter((249506533));
							((BattleSetupData)(battleSetupData)).ClearTeamData();
							TraceRt.ViewExit();
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple = (1, (byte)(0) != 0, <saveData>5__2, <extraData>5__3);
							TraceRt.ViewEnter((433109011));
							((BattleSetupData)(battleSetupData)).AddTeamData((valueTuple));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(PreBattleViewComponentSystem.LoadUnit((PreBattleViewComponent)(self), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_04dd;
						}
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(PreBattleViewComponentSystem.CloseLoading((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0092;
						case 14:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(YIUIComponent.Instance)).ClientScene();
							Evt_LoadBattlePrepare evt_LoadBattlePrepare = new Evt_LoadBattlePrepare
							{
								type = 0
							};
							TraceRt.ViewEnter((334517924));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene), (evt_LoadBattlePrepare));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_04c5;
						}
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c5;
						case 7:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							int num3 = 1;
							int num4 = 1;
							int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
							int num6 = 1;
							TraceRt.ViewEnter((ExprUtility.Multiply((2090083889), (-1403745250))));
							UIHelper.ShowMessageBox((string)("开发中提示：当前芯盒内没有角色，无法打开战备，请从商店 - 芯盒进入芯盒来放置角色"), (Action<MessageBoxCallbackData>)(null), (MessageBoxStyle)(num3), (MessageBoxType)(num4), (string)("确定"), (string)("取 消"), (((byte)num5)) != 0, (BtnColor)(num6), (System.Action)(null));
							TraceRt.ViewExit();
							break;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 19:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (<saveData>5__2.boardList[0].ChessData.Count != 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_03dd;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_SpecialAudio evt_SpecialAudio = new Evt_SpecialAudio
								{
									stageType = (CommonState)(33),
									signalState = (SignalStateType)(0)
								};
								TraceRt.ViewEnter((54170398));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_SpecialAudio));
								TraceRt.ViewExit();
								break;
							}
							IL_03dd:
							num2 = 8;
							continue;
							IL_04c5:
							num2 = 3;
							continue;
							IL_0246:
							num2 = 6;
							continue;
							IL_0092:
							num2 = 13;
							continue;
							IL_0089:
							num2 = 17;
							continue;
							IL_04dd:
							num2 = 14;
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
					<saveData>5__2 = null;
					<extraData>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<saveData>5__2 = null;
				<extraData>5__3 = null;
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
		private struct <OpenLoading>d__22 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowLoading evt_ShowLoading = new Evt_ShowLoading
							{
								UIPath = "CommonLoadingPanel"
							};
							TraceRt.ViewEnter((372593387));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowLoading));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b0;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenPVPDetail>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleViewComponent self;

			public int VTypeID;

			public IPCharacterEnum IPCharacterEnum;

			private TeamSaveData <saveData>5__2;

			private VGame.Battle.Model.TeamExtraBuildData <extraData>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						0 => 14, 
						3 => 2, 
						1 => 16, 
						4 => 9, 
						2 => 0, 
						_ => 19, 
					};
					PVPArenaComponent pVPArenaComponent = default;
					ETTask eTTask = default;
					ref <OpenPVPDetail>d__25 reference4 = default;
					int num6 = default;
					BoardInfo boardInfo = default;
					int selectBoardIdx = default;
					ref <OpenPVPDetail>d__25 reference2 = default;
					int num4 = default;
					object obj2 = default;
					while (true)
					{
						ref <OpenPVPDetail>d__25 reference3;
						int num5;
						object obj3;
						switch (num2)
						{
						case 21:
							<saveData>5__2 = ((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData;
							goto IL_01e1;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ae;
						case 22:
							reference3 = ref reference4;
							num5 = num6;
							obj3 = boardInfo.characterBuildData[(int)IPCharacterEnum];
							goto IL_06ed;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 5:
						{
							int num7 = VTypeID;
							BoardInfo boardInfo2 = ((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData.boardList[selectBoardIdx];
							if (boardInfo2 == null)
							{
								boardInfo = boardInfo2;
								num6 = num7;
								reference4 = ref this;
								num2 = 7;
							}
							else
							{
								boardInfo = boardInfo2;
								num6 = num7;
								reference4 = ref this;
								num2 = 22;
							}
							continue;
						}
						case 6:
							if (<saveData>5__2 == null)
							{
								break;
							}
							num2 = 12;
							continue;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 23:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(YIUIComponent.Instance)).ClientScene();
							Evt_LoadBattlePrepare evt_LoadBattlePrepare = new Evt_LoadBattlePrepare
							{
								type = (1),
								IPCharacterEnum = IPCharacterEnum
							};
							TraceRt.ViewEnter((468143941));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_LoadBattlePrepare));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0122;
						}
						case 12:
							<extraData>5__3 = ((PVPArenaComponent)(pVPArenaComponent)).TeamExtraBuildData;
							eTTask = ((ETTask)(PreBattleViewComponentSystem.OpenLoading((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00ae;
						default:
						{
							Scene scene = ((Entity)(self)).ClientScene();
							<saveData>5__2 = null;
							pVPArenaComponent = ((Entity)(scene)).PVPArenaComp();
							selectBoardIdx = ((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData.selectBoardIdx;
							if (((TeamSaveData)(((PVPArenaComponent)(pVPArenaComponent)).TeamSaveData)).GetCharacterChessIdx((VTypeID), (selectBoardIdx)) > 0)
							{
								num2 = 21;
								continue;
							}
							goto IL_01e1;
						}
						case 17:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(PreBattleViewComponentSystem.CloseLoading((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_03bd;
						case 7:
							reference3 = ref reference4;
							num5 = num6;
							obj3 = null;
							goto IL_06ed;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							BattleSetupData battleSetupData = ((PreBattleViewComponent)(self)).PreviewSetup;
							TraceRt.ViewEnter((457839524));
							((BattleSetupData)(battleSetupData)).ClearTeamData();
							TraceRt.ViewExit();
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple = (1, (byte)(0) != 0, <saveData>5__2, <extraData>5__3);
							TraceRt.ViewEnter((130766708));
							((BattleSetupData)(battleSetupData)).AddTeamData((valueTuple));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(PreBattleViewComponentSystem.LoadUnit((PreBattleViewComponent)(self), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0354;
						}
						case 4:
						{
							ref <OpenPVPDetail>d__25 reference = ref reference2;
							int num3 = num4;
							object obj = obj2;
							TraceRt.ViewEnter((189039154));
							TeamSaveData teamSaveData = TeamSaveData.CreateOnlyCharacterDefaultData((num3), (CharacterBuildInfo)(obj));
							TraceRt.ViewExit();
							reference.<saveData>5__2 = teamSaveData;
							goto IL_0116;
						}
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0354;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03bd;
						case 15:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (<saveData>5__2 == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0116;
						case 20:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((184990655));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_016b;
						}
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01e1:
							num2 = 3;
							continue;
							IL_0116:
							num2 = 6;
							continue;
							IL_0354:
							num2 = 23;
							continue;
							IL_016b:
							num2 = 17;
							continue;
							IL_0122:
							num2 = 18;
							continue;
							IL_03bd:
							num2 = 8;
							continue;
							IL_06ed:
							obj2 = obj3;
							num4 = num5;
							reference2 = ref reference3;
							num2 = 4;
							continue;
							IL_00ae:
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
					<saveData>5__2 = null;
					<extraData>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<saveData>5__2 = null;
				<extraData>5__3 = null;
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
		private struct <PreloadSelectResources>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PreBattleViewComponent self;

			private List<PVPBattleCharacterData> <spawn>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag2;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 1;
						goto IL_022b;
					}
					num2 = 0;
					BattleSetupData battleSetupData2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							flag2 = (byte)(0) != 0;
							goto end_IL_002d;
						default:
						{
							battleSetupData2 = ((PreBattleViewComponent)(self)).PreviewSetup;
							BattleSetupData battleSetupData3 = battleSetupData2;
							TraceRt.ViewEnter((ExprUtility.Add((-982366994), (1042641943))));
							((BattleSetupData)(battleSetupData3)).ClearTeamData();
							TraceRt.ViewExit();
							<spawn>5__2 = ((PreBattleViewComponent)(self)).GetSpawnCharacters();
							num2 = ((<spawn>5__2.Count == 0) ? 1 : 2);
							continue;
						}
						case 2:
						{
							BattleSetupData battleSetupData = battleSetupData2;
							? valueTuple = (1, (byte)(0) != 0, ((PreBattleViewComponent)(self)).BuildPVPSelectSaveData(), null);
							TraceRt.ViewEnter((38607747));
							((BattleSetupData)(battleSetupData)).AddTeamData((((int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData))valueTuple));
							TraceRt.ViewExit();
							bool flag = (byte)(0) != 0;
							List<PVPBattleCharacterData>.Enumerator enumerator = <spawn>5__2.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01c7:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 2:
											flag = (byte)(1) != 0;
											goto end_IL_0157;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0157;
											}
											num2 = 0;
											continue;
										}
										PVPBattleCharacterData current = enumerator.Current;
										if (!((HashSet<int>)(self.HasLoad)).Contains((((PVPBattleCharacterData)(current)).CharacterID)))
										{
											num2 = 2;
											continue;
										}
										goto IL_01c7;
										continue;
										end_IL_0157:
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
											goto IL_01ed;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_01ed:
									num2 = 0;
								}
							}
							num2 = (flag ? 3 : 0);
							break;
						}
						}
						goto IL_022b;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_022b:
					ETTask eTTask = default;
					Scene scene2 = default;
					BattleWorldSnapshot battleWorldSnapshot = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(PreBattleViewComponentSystem.LoadUnit((PreBattleViewComponent)(self), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_037f;
						default:
							flag2 = (byte)(0) != 0;
							break;
						case 3:
							if (!((PreBattleViewComponent)(self)).IsLoadedUnit)
							{
								num2 = 5;
								continue;
							}
							goto IL_03e2;
						case 5:
						{
							scene2 = ((Entity)(self)).CurrentScene();
							Scene scene3 = scene2;
							TraceRt.ViewEnter((46175113));
							BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene3));
							TraceRt.ViewExit();
							battleWorldSnapshot = battleWorldSnapshot2;
							if (battleWorldSnapshot != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_03e2;
						}
						case 8:
						{
							Scene scene = scene2;
							int num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
							int num6 = 2;
							TraceRt.ViewEnter((25362909 ^ 0x4D14157));
							BattleAPI.SetTeamState((Scene)(scene), (num5), (ETeamState)(num6));
							TraceRt.ViewExit();
							goto IL_03e2;
						}
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_03e2;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_037f;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								List<PVPBattleCharacterData>.Enumerator enumerator = <spawn>5__2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_04a2:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_044e;
												}
												num2 = 1;
												continue;
											}
											PVPBattleCharacterData current2 = enumerator.Current;
											((HashSet<int>)(self.HasLoad)).Add((((PVPBattleCharacterData)(current2)).CharacterID));
											goto IL_04a2;
											continue;
											end_IL_044e:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 3;
								while (true)
								{
									int num4;
									switch (num2)
									{
									case 1:
										num4 = 0;
										goto IL_0579;
									case 0:
										num4 = (((GameObject)(self.PreBattleGo)).activeInHierarchy ? 1 : 0);
										goto IL_0579;
									default:
										num2 = ((!(UnityEngine.Object)(self.PreBattleGo) != (UnityEngine.Object)(null)) ? 1 : 0);
										continue;
									case 2:
										{
											bool flag3 = (byte)num3 != 0;
											Log.Info((string)(ZString.Format((string)("[PVPSelect] 预载完成 spawn={0} loaded={1} fullTick={2} stageActive={3}"), (<spawn>5__2.Count), (((HashSet<int>)(self.HasLoad)).Count), ((((PreBattleViewComponent)(self)).IsPVPSelectFullWorldTickActive() ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0)));
											flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											break;
										}
										IL_0579:
										num3 = num4;
										num2 = 2;
										continue;
									}
									break;
								}
								break;
							}
							IL_037f:
							num2 = 6;
							continue;
							IL_03e2:
							num2 = 4;
							continue;
						}
						break;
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
					<spawn>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<spawn>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag2 ? ((byte)1) : ((byte)0))) != 0);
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareRoundCandidates>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PreBattleViewComponent self;

			public List<PVPBattleCharacterData> candidates;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((PreBattleViewComponent)(self)).SetRoundCandidates((List<PVPBattleCharacterData>)(candidates));
							eTTask2 = ((ETTask<bool>)(PreBattleViewComponentSystem.PreloadSelectResources((PreBattleViewComponent)(self)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0186;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != (1)) ? 8 : 1);
							continue;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0186;
						case 8:
							if (!((PreBattleViewComponent)(self)).IsLoadedUnit)
							{
								break;
							}
							num2 = 2;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b7;
						case 4:
						{
							((ETTask<bool>)(eTTask2)).GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							PVPSelectLoadEvent pVPSelectLoadEvent = new PVPSelectLoadEvent
							{
								bPreloadBackupOnly = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((197697797));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (pVPSelectLoadEvent));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01b7;
						}
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01b7:
							num2 = 6;
							continue;
							IL_0186:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReleaseAfterExit>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Animator animator;

			public PreBattleViewComponent self;

			public long leaseId;

			private double <deadline>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (((Behaviour)(animator)).isActiveAndEnabled)
							{
								num2 = 4;
								continue;
							}
							goto IL_00cb;
						case 6:
							if (!((Animator)(animator)).IsInTransition((ExprUtility.Multiply((-1691519837), (0)))))
							{
								num2 = 1;
								continue;
							}
							goto IL_00d7;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01ea;
						default:
							<deadline>5__2 = Time.realtimeSinceStartupAsDouble + -2072760749;
							goto IL_01a2;
						case 9:
							((ETTask)(eTTask)).GetResult();
							if (self.StageLease.LeaseId != leaseId)
							{
								break;
							}
							goto IL_01a2;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ea;
						case 4:
							if (Time.realtimeSinceStartupAsDouble < <deadline>5__2)
							{
								num2 = 6;
								continue;
							}
							goto IL_00cb;
						case 1:
						{
							AnimatorStateInfo animatorStateInfo = ((Animator)(animator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
							if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash == HiddenStateHash)
							{
								goto IL_00cb;
							}
							goto IL_00d7;
						}
						case 8:
							{
								PreBattleViewComponentSystem.ReleaseStage((PreBattleViewComponent)(self));
								break;
							}
							IL_00d7:
							num2 = 7;
							continue;
							IL_01a2:
							num2 = 5;
							continue;
							IL_01ea:
							num2 = 9;
							continue;
							IL_00cb:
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
		private struct <ReleaseInBatches>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssetScopeBinder.LoaderLease lease;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						goto IL_0059;
					}
					int num2 = 3;
					goto IL_0029;
					IL_0029:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							if (!((ALoader)(lease.Loader)).IsLoading)
							{
								num2 = 6;
								continue;
							}
							goto IL_015f;
						case 6:
							if (((ALoader)(lease.Loader)).EvictAssets((16)) >= 16)
							{
								num2 = 5;
								continue;
							}
							goto IL_016a;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_021b;
						case 0:
							if (ET.Singleton<LoaderComponent>.Instance != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0029;
						case 9:
							AssetScopeBinder.Release((lease));
							goto end_IL_0029;
						case 5:
							if (((HashSet<string>)(((ALoader)(lease.Loader)).ResCache)).Count != 0)
							{
								goto IL_015f;
							}
							goto IL_016a;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021b;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								if (((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(lease.Loader), (lease.LeaseId)))
								{
									num2 = 7;
									continue;
								}
								goto end_IL_0029;
							}
							IL_016a:
							num2 = 9;
							continue;
							IL_021b:
							num2 = 8;
							continue;
							IL_015f:
							num2 = 2;
							continue;
						}
						goto IL_0059;
						continue;
						end_IL_0029:
						break;
					}
					goto end_IL_0021;
					IL_0059:
					num2 = 0;
					goto IL_0029;
					end_IL_0021:;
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
		private struct <ReleaseStageAssets>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AssetScopeBinder.LoaderLease lease;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0073;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								AssetScopeBinder.Release((lease));
								AssetCache.ReleaseIfUnreferenced((string)(PreBattleViewComponent.PreBattleGOPath));
								AssetCache.ReleaseIfUnreferenced((string)(PreBattleViewComponent.UnitBGPath));
								break;
							}
							IL_0073:
							num2 = 3;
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
		private struct <SelectCharacterToSlot>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int slotIndex;

			public PVPBattleCharacterData data;

			public PreBattleViewComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (data != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008c;
						case 1:
						{
							self.PVPSelectSlots[slotIndex] = data;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							PVPSelectLoadEvent pVPSelectLoadEvent = new PVPSelectLoadEvent
							{
								slotIndex = slotIndex,
								data = data
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-1450290141), (-381146752))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (pVPSelectLoadEvent));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_008c;
						}
						default:
							if (slotIndex < ExprUtility.Multiply((-1691519837), (0)))
							{
								break;
							}
							num2 = 3;
							continue;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008c:
							num2 = 5;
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

		private static readonly int HiddenStateHash = Animator.StringToHash((string)("Base Layer.Hidden"));

		[EntitySystem]
		private static void Awake(this PreBattleViewComponent self)
		{
			((PreBattleViewComponent)(self)).PreBattleState = (EPreBattleState)(6);
		}

		[EntitySystem]
		private static void Destroy(this PreBattleViewComponent self)
		{
						goto __obf_state_362_default;
			__obf_state_362_6:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene3 = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((246504585));
					((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (default));
					TraceRt.ViewExit();
					goto IL_00ae;
				}
			__obf_state_362_5:
				if (((PreBattleViewComponent)(self)).IsShowing)
				{
					goto __obf_state_362_6;
				}
				goto IL_00ae;
			__obf_state_362_1:
				if (((PreBattleViewComponent)(self)).IsLoadedUnit)
				{
					goto __obf_state_362_3;
				}
				goto IL_0089;
			__obf_state_362_3:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((320535052));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (default));
					TraceRt.ViewExit();
					goto IL_0089;
				}
			__obf_state_362_2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((96481136));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					goto IL_0150;
				}
			__obf_state_362_default:
				if (((PreBattleViewComponent)(self)).IsShowingDetail)
				{
					goto __obf_state_362_2;
				}
				goto IL_0150;
			__obf_state_362_4:
				{
					PreBattleViewComponentSystem.ReleaseStage((PreBattleViewComponent)(self));
					((PreBattleViewComponent)(self)).ReleasePresentationAssets();
					((HashSet<string>)(((PreBattleViewComponent)(self)).PresentationAssets.Dependencies)).Clear();
					((HashSet<string>)(((PreBattleViewComponent)(self)).PresentationAssets.ListRes)).Clear();
					return;
				}
			IL_00ae:
				goto __obf_state_362_1;
			IL_0150:
				goto __obf_state_362_5;
			IL_0089:
				goto __obf_state_362_4;


		}

		public static void InitPos(this PreBattleViewComponent self)
		{
			((PreBattleViewComponent)(self)).InitPos((null));
		}

		internal unsafe static void InitPos(this PreBattleViewComponent self, TSVector? positionOverride)
		{
			int num = 6;
			Transform transform3 = default;
			TSVector? tSVector3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			ref BattleWorldTeam reference2 = default;
			int num2 = default;
			int num3 = default;
			ref BattleWorldUnit reference = default;
			Transform transform = default;
			TSVector tSVector = default;
			while (true)
			{
				Transform transform2;
				TSVector tSVector2;
				switch (num)
				{
				case 8:
					transform2 = transform3;
					tSVector2 = tSVector3.GetValueOrDefault();
					goto IL_01cb;
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						return;
					}
					num = 4;
					break;
				case 7:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((300019732));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 1;
					break;
				}
				case 9:
					reference2 = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					if (reference2.MemberCount == 0)
					{
						return;
					}
					num = 5;
					break;
				case 5:
				{
					int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)), (0));
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num4), out *(int*)((UIntPtr)(&num3))))
					{
						num = 2;
						break;
					}
					return;
				}
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					if (num2 < 0)
					{
						return;
					}
					num = 9;
					break;
				case 2:
				{
					reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3));
					Transform transform4 = ((GameObject)(self.PreBattleGo)).transform;
					tSVector3 = positionOverride;
					if (!tSVector3.HasValue)
					{
						transform3 = transform4;
						num = 0;
					}
					else
					{
						transform3 = transform4;
						num = 8;
					}
					break;
				}
				case 0:
					transform2 = transform3;
					tSVector2 = reference.Position;
					goto IL_01cb;
				default:
					if ((UnityEngine.Object)(self.PreBattleGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 3:
					{
						((Transform)(transform)).SetPositionAndRotation(((tSVector).ToVector3()), ((reference.Rotation).ToQuaternion()));
						return;
					}
					IL_01cb:
					tSVector = tSVector2;
					transform = transform2;
					num = 3;
					break;
				}
			}
		}

		public unsafe static void InitUnitBGPos(this PreBattleViewComponent self)
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num5 = default;
			ref BattleWorldTeam reference2 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num5)).MemberCount == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					reference2 = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num5));
					num4 = reference2.ViewForceIdx;
					if (num4 < 0)
					{
						num = 1;
						continue;
					}
					goto IL_013d;
				case 5:
					num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					if (num5 >= 0)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					if (num4 < reference2.MemberCount)
					{
						num = 8;
						continue;
					}
					return;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId == 0)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					num4 = 0;
					goto IL_013d;
				case 8:
				{
					int num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)), (num4));
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((num3), out *(int*)((UIntPtr)(&num2))))
					{
						return;
					}
					num = 2;
					continue;
				}
				case 2:
					{
						ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
						((Transform)(((GameObject)(self.UnitBGGo)).transform)).SetPositionAndRotation(((reference.Position).ToVector3()), ((reference.Rotation).ToQuaternion()));
						((GameObject)(self.UnitBGGo)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_013d:
					num = 6;
					continue;
				}
				Scene scene = ((Entity)(self)).CurrentScene();
				TraceRt.ViewEnter((496747102));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot != null)
				{
					num = 7;
					continue;
				}
				return;
			}
		}

		public unsafe static ETTask LoadPresentationAssets(this PreBattleViewComponent self)
		{
			int num = 0;
			PreBattlePresentationAssets preBattlePresentationAssets = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((HashSet<string>)(preBattlePresentationAssets.ListRes)).Count == 0)
					{
						num = 1;
						break;
					}
					goto IL_004e;
				case 3:
					self.PresentationLease = AssetScopeBinder.AcquireLoader((string)("PreBattlePresentation"));
					goto IL_0028;
				default:
					preBattlePresentationAssets = ((PreBattleViewComponent)(self)).PresentationAssets;
					if (((HashSet<string>)(preBattlePresentationAssets.Dependencies)).Count == 0)
					{
						num = 5;
						break;
					}
					goto IL_004e;
				case 1:
					return ETTask.CompletedTask;
				case 4:
					if (!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.PresentationLease)))->IsValid)
					{
						num = 3;
						break;
					}
					goto IL_0028;
				case 2:
					{
						ALoader loader = self.PresentationLease.Loader;
						HashSet<string>.Enumerator enumerator = preBattlePresentationAssets.Dependencies.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012c:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00f5;
									}
									string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									((ALoader)(loader)).AddLoadTask((string)(text));
									goto IL_012c;
									continue;
									end_IL_00f5:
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
							BattleCharacterResViewLoader.AddListRes((ALoader)(loader), (HashSet<string>)(preBattlePresentationAssets.ListRes));
							return ((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null));
						}
					}
					IL_0028:
					num = 2;
					break;
					IL_004e:
					num = 4;
					break;
				}
			}
		}

		public static void ReleaseOpeningAssets(this PreBattleViewComponent self, long leaseId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.PresentationLease.LeaseId != leaseId)
					{
						return;
					}
					break;
				case 1:
				{
					AssetScopeBinder.LoaderLease presentationLease = self.PresentationLease;
					self.PresentationLease = default;
					((ETTask)(PreBattleViewComponentSystem.ReleaseInBatches((presentationLease)))).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ReleaseInBatches>d__8))]
		private unsafe static ETTask ReleaseInBatches(AssetScopeBinder.LoaderLease lease)
		{
			<ReleaseInBatches>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.lease = lease;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<ReleaseInBatches>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static void ReleasePresentationAssets(this PreBattleViewComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.PresentationLease)))->IsValid)
					{
						return;
					}
					break;
				case 1:
					AssetScopeBinder.Release((self.PresentationLease));
					self.PresentationLease = default;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<LoadStageAssetsAsync>d__10))]
		public unsafe static ETTask<bool> LoadStageAssetsAsync(this PreBattleViewComponent self)
		{
			<LoadStageAssetsAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<LoadStageAssetsAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void CreateStage(this PreBattleViewComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self.PreBattleGo) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					GameObject gameObject = AssetCache.GetCachedAsset<GameObject>((string)(PreBattleViewComponent.PreBattleGOPath));
					GameObject gameObject2 = AssetCache.GetCachedAsset<GameObject>((string)(PreBattleViewComponent.UnitBGPath));
					self.PreBattleGo = UnityEngine.Object.Instantiate((GameObject)(gameObject));
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.PreBattleGo));
					((PreBattleViewComponent)(self)).IsShowingScene = (((byte)(1))) != 0;
					((PreBattleViewComponent)(self)).InitPos();
					self.UnitBGGo = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(self.UnitBGGo));
					((GameObject)(self.UnitBGGo)).SetActive((((byte)(0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		public static void ExitPreBattleStage(this PreBattleViewComponent self)
		{
						goto __obf_state_363_default;
			__obf_state_363_5:
				if (!((GameObject)(self.PreBattleGo)).activeInHierarchy)
				{
					goto IL_00b2;
				}
				goto __obf_state_363_4;
			__obf_state_363_default:
				if (((PreBattleViewComponent)(self)).PreBattleState != (EPreBattleState)6)
				{
					goto __obf_state_363_1;
				}
				goto IL_0042;
			__obf_state_363_0:
				if (!(UnityEngine.Object)(self.PreBattleGo) == (UnityEngine.Object)(null))
				{
					goto __obf_state_363_5;
				}
				goto IL_00b2;
			__obf_state_363_1:
				((PreBattleViewComponent)(self)).SetState((EPreBattleState)(6));
				goto IL_0042;
			__obf_state_363_3:
				PreBattleViewComponentSystem.ReleaseStage((PreBattleViewComponent)(self));
				return;
			__obf_state_363_4:
				{
					((ETTask)(PreBattleViewComponentSystem.ReleaseAfterExit((PreBattleViewComponent)(self), (Animator)(((GameObject)(self.PreBattleGo)).GetComponent<Animator>()), (self.StageLease.LeaseId)))).Coroutine();
					return;
				}
			IL_00b2:
				goto __obf_state_363_3;
			IL_0042:
				goto __obf_state_363_0;


		}

		[AsyncStateMachine(typeof(<ReleaseAfterExit>d__13))]
		private unsafe static ETTask ReleaseAfterExit(this PreBattleViewComponent self, Animator animator, long leaseId)
		{
			<ReleaseAfterExit>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.animator = animator;
			obj.leaseId = leaseId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<ReleaseAfterExit>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void ReleaseStage(this PreBattleViewComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref self.StageLease)))->IsValid)
					{
						return;
					}
					break;
				case 0:
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(self.PreBattleGo));
					UnityEngine.Object.Destroy((UnityEngine.Object)(self.UnitBGGo));
					self.PreBattleGo = null;
					self.UnitBGGo = null;
					((PreBattleViewComponent)(self)).IsShowingScene = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					AssetScopeBinder.LoaderLease stageLease = self.StageLease;
					self.StageLease = default;
					((ETTask)(PreBattleViewComponentSystem.ReleaseStageAssets((stageLease)))).Coroutine();
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ReleaseStageAssets>d__15))]
		private unsafe static ETTask ReleaseStageAssets(AssetScopeBinder.LoaderLease lease)
		{
			<ReleaseStageAssets>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.lease = lease;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<ReleaseStageAssets>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnPreBattleUIStateChange(this PreBattleViewComponent self, EPreBattleState state)
		{
						goto __obf_state_364_default;
			__obf_state_364_0:
				if (state == (EPreBattleState)(4))
				{
					goto __obf_state_364_2;
				}
				goto IL_00b7;
			__obf_state_364_1:
				((Animator)(((GameObject)(self.PreBattleGo)).GetComponent<Animator>())).SetInteger((string)("State"), ((int)state));
				((Animator)(((GameObject)(self.UnitBGGo)).GetComponent<Animator>())).SetInteger((string)("State"), ((int)state));
				return;
			__obf_state_364_default:
				if ((UnityEngine.Object)(self.PreBattleGo) != (UnityEngine.Object)(null))
				{
					if (state == EPreBattleState.Init)
					{
						goto __obf_state_364_4;
					}
					goto IL_007f;
				}
				return;
			__obf_state_364_2:
				((PreBattleViewComponent)(self)).InitUnitBGPos();
				goto IL_00b7;
			__obf_state_364_4:
				{
					((PreBattleViewComponent)(self)).InitPos();
					goto IL_007f;
				}
			IL_00b7:
				goto __obf_state_364_1;
			IL_007f:
				goto __obf_state_364_0;


		}

		public static void SetShowcase(this PreBattleViewComponent self, int showcase)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self.PreBattleGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Animator)(((GameObject)(self.PreBattleGo)).GetComponent<Animator>())).SetInteger((string)("Showcase"), (showcase));
					return;
				}
				num = 1;
			}
		}

		public static void SetHasStory(this PreBattleViewComponent self, bool bHasStory)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self.PreBattleGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Animator)(((GameObject)(self.PreBattleGo)).GetComponent<Animator>())).SetBool((string)("bHasStory"), ((bHasStory ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static void SetState(this PreBattleViewComponent self, EPreBattleState state)
		{
			((PreBattleViewComponent)(self)).PreBattleState = (EPreBattleState)((int)state);
			((PreBattleViewComponent)(self)).OnPreBattleUIStateChange((EPreBattleState)((int)state));
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PreBattleUIStateChange
			{
				state = state
			}));
		}

		public static void SetActive(this PreBattleViewComponent self, bool isShow)
		{
						goto __obf_state_365_default;
			__obf_state_365_2:
				if (((PreBattleViewComponent)(self)).IsShowingScene == isShow)
				{
					return;
				}
				if (!isShow)
				{
					goto __obf_state_365_0;
				}
				goto IL_003c;
			__obf_state_365_default:
				if ((UnityEngine.Object)(self.PreBattleGo) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_365_2;
			__obf_state_365_0:
				{
					CameraComponent cameraComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<CameraComponent>();
					((Camera)(((CameraComponent)(cameraComponent)).GetMainCamera())).nearClipPlane = (-1860229462);
					((Camera)(((CameraComponent)(cameraComponent)).GetMainCamera())).farClipPlane = (474423589);
					goto IL_003c;
				}
			__obf_state_365_3:
				{
					((GameObject)(self.PreBattleGo)).SetActive(((isShow ? ((byte)1) : ((byte)0))) != 0);
					((PreBattleViewComponent)(self)).IsShowingScene = ((isShow ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_003c:
				goto __obf_state_365_3;


		}

		[AsyncStateMachine(typeof(<LoadUnit>d__21))]
		private unsafe static ETTask LoadUnit(this PreBattleViewComponent self, bool preloadBackupPresentation = false)
		{
			<LoadUnit>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.preloadBackupPresentation = preloadBackupPresentation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<LoadUnit>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenLoading>d__22))]
		private unsafe static ETTask OpenLoading(this PreBattleViewComponent self)
		{
			<OpenLoading>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<OpenLoading>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseLoading>d__23))]
		private unsafe static ETTask CloseLoading(this PreBattleViewComponent self)
		{
			<CloseLoading>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<CloseLoading>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenCultivation>d__24))]
		public unsafe static ETTask OpenCultivation(this PreBattleViewComponent self)
		{
			<OpenCultivation>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<OpenCultivation>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPVPDetail>d__25))]
		public unsafe static ETTask OpenPVPDetail(this PreBattleViewComponent self, int VTypeID, IPCharacterEnum IPCharacterEnum)
		{
			<OpenPVPDetail>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.VTypeID = VTypeID;
			obj.IPCharacterEnum = IPCharacterEnum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<OpenPVPDetail>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static List<PVPBattleCharacterData> GetOnStageCharacters(this PreBattleViewComponent self)
		{
			int num2 = default;
			List<PVPBattleCharacterData> list = default;
			PVPBattleCharacterData value = default;
						goto __obf_state_366_default;
			__obf_state_366_4:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_006a;
			__obf_state_366_2:
				list.Add(value);
				goto IL_0044;
			__obf_state_366_0:
				if (self.PVPSelectSlots.TryGetValue(num2, out value) && value != null)
				{
					goto __obf_state_366_2;
				}
				goto IL_0044;
			__obf_state_366_3:
				if (num2 >= 0)
				{
					goto __obf_state_366_0;
				}
				return list;
			__obf_state_366_default:
				{
					list = new List<PVPBattleCharacterData>();
					num2 = 2;
					goto IL_006a;
				}
			IL_0044:
				goto __obf_state_366_4;
			IL_006a:
				goto __obf_state_366_3;


		}

		public static void SetRoundCandidates(this PreBattleViewComponent self, List<PVPBattleCharacterData> candidates)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.PVPSelectCandidates.AddRange(candidates);
					return;
				}
				self.PVPSelectCandidates.Clear();
				if (candidates != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static List<PVPBattleCharacterData> GetBackupCandidates(this PreBattleViewComponent self)
		{
			switch (0)
			{
			default:
			{
				List<PVPBattleCharacterData> list = new List<PVPBattleCharacterData>();
				HashSet<int> hashSet = new HashSet<int>();
				List<PVPBattleCharacterData>.Enumerator enumerator = ((PreBattleViewComponent)(self)).GetOnStageCharacters().GetEnumerator();
				try
				{
					while (true)
					{
						IL_005f:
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
								goto end_IL_0043;
							}
							PVPBattleCharacterData current = enumerator.Current;
							((HashSet<int>)(hashSet)).Add((((PVPBattleCharacterData)(current)).CharacterID));
							goto IL_005f;
							continue;
							end_IL_0043:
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
					enumerator = self.PVPSelectCandidates.GetEnumerator();
					try
					{
						PVPBattleCharacterData current2 = default;
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current2 = enumerator.Current;
									if (current2 != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (!((HashSet<int>)(hashSet)).Contains((((PVPBattleCharacterData)(current2)).CharacterID)))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									list.Add(current2);
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return list;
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
		}

		public static List<PVPBattleCharacterData> GetSpawnCharacters(this PreBattleViewComponent self)
		{
			switch (0)
			{
			default:
			{
				List<PVPBattleCharacterData> list = new List<PVPBattleCharacterData>();
				HashSet<int> hashSet = new HashSet<int>();
				List<PVPBattleCharacterData>.Enumerator enumerator = ((PreBattleViewComponent)(self)).GetOnStageCharacters().GetEnumerator();
				try
				{
					PVPBattleCharacterData current = default;
					while (true)
					{
						IL_008e:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((HashSet<int>)(hashSet)).Add((((PVPBattleCharacterData)(current)).CharacterID)))
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								list.Add(current);
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0043;
							}
							goto IL_008e;
							continue;
							end_IL_0043:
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
					enumerator = self.PVPSelectCandidates.GetEnumerator();
					try
					{
						PVPBattleCharacterData current2 = default;
						while (true)
						{
							int num = 2;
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
									return list;
								case 3:
									list.Add(current2);
									break;
								case 0:
									if (((HashSet<int>)(hashSet)).Add((((PVPBattleCharacterData)(current2)).CharacterID)))
									{
										num = 3;
										continue;
									}
									break;
								default:
									current2 = enumerator.Current;
									if (current2 != null)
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
		}

		public static bool TryMarkSelectUnitSpawned(this PreBattleViewComponent self, int characterID)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((HashSet<int>)(self.PVPSelectSpawned)).Contains((characterID))) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					((HashSet<int>)(self.PVPSelectSpawned)).Add((characterID));
					return (byte)(1) != 0;
				}
			}
		}

		public static bool IsPVPSelectFullWorldTickActive(this PreBattleViewComponent self)
		{
			return self.IsFullWorldTickActive;
		}

		public static void SetPVPSelectFullWorldTickActive(this PreBattleViewComponent self, bool value)
		{
			self.IsFullWorldTickActive = value;
		}

		public static GameObject GetPreBattleGo(this PreBattleViewComponent self)
		{
			return self.PreBattleGo;
		}

		public static void ResetPVPSelectState(this PreBattleViewComponent self)
		{
			self.PVPSelectSlots.Clear();
			self.PVPSelectCandidates.Clear();
			((HashSet<int>)(self.PVPSelectSpawned)).Clear();
			((HashSet<int>)(self.HasLoad)).Clear();
			((PreBattleViewComponent)(self)).IsLoadedUnit = (((byte)(0))) != 0;
			self.IsFullWorldTickActive = (byte)(0) != 0;
		}

		public static TeamSaveData BuildPVPSelectSaveData(this PreBattleViewComponent self)
		{
			return PVPCharacterDataExtensions.GetMultiCharacterTeamSaveData((PreBattleViewComponent.PVPSelectBoardID), (IList<PVPBattleCharacterData>)(((PreBattleViewComponent)(self)).GetOnStageCharacters()), (IList<PVPBattleCharacterData>)(((PreBattleViewComponent)(self)).GetBackupCandidates()));
		}

		public static VGame.Battle.Model.TeamExtraBuildData BuildPVPSelectExtraData(this PreBattleViewComponent self)
		{
			return PVPCharacterDataExtensions.GetMultiCharacterExtraBuildData((IList<PVPBattleCharacterData>)(((PreBattleViewComponent)(self)).GetOnStageCharacters()), (IList<PVPBattleCharacterData>)(((PreBattleViewComponent)(self)).GetBackupCandidates()));
		}

		[AsyncStateMachine(typeof(<PreloadSelectResources>d__37))]
		private unsafe static ETTask<bool> PreloadSelectResources(this PreBattleViewComponent self)
		{
			<PreloadSelectResources>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<PreloadSelectResources>d__37*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPVPSelect>d__38))]
		public unsafe static ETTask EnterPVPSelect(this PreBattleViewComponent self, List<PVPBattleCharacterData> confirmedCharacters, List<PVPBattleCharacterData> candidates)
		{
			<EnterPVPSelect>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.confirmedCharacters = confirmedCharacters;
			obj.candidates = candidates;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<EnterPVPSelect>d__38*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareRoundCandidates>d__39))]
		public unsafe static ETTask PrepareRoundCandidates(this PreBattleViewComponent self, List<PVPBattleCharacterData> candidates)
		{
			<PrepareRoundCandidates>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.candidates = candidates;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<PrepareRoundCandidates>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SelectCharacterToSlot>d__40))]
		public unsafe static ETTask SelectCharacterToSlot(this PreBattleViewComponent self, int slotIndex, PVPBattleCharacterData data)
		{
			<SelectCharacterToSlot>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.slotIndex = slotIndex;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PreBattleViewComponentSystem.<SelectCharacterToSlot>d__40*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
