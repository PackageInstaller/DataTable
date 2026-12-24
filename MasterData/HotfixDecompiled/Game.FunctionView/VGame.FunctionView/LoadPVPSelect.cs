namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LoadPVPSelect : AAsyncEvent<PVPSelectLoadEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public PVPSelectLoadEvent evt;

			private Scene <currentScene>5__2;

			private PreBattleViewComponent <preBattleView>5__3;

			private int <teamId>5__4;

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
						0 => 5, 
						2 => 20, 
						3 => 11, 
						1 => 25, 
						_ => 17, 
					};
					ETTask<CameraAnimationCruve> eTTask2 = default;
					ETTask eTTask = default;
					object obj2 = default;
					int num4 = default;
					CameraComponent cameraComponent = default;
					GameObject gameObject = default;
					object obj3 = default;
					int num6 = default;
					int num7 = default;
					while (true)
					{
						object obj;
						int num3;
						int num5;
						switch (num2)
						{
						case 0:
							eTTask2 = ((ETTask<CameraAnimationCruve>)(((YIUILoader)(YIUILoader.Instance)).LoadAssetAsync<CameraAnimationCruve>((string)("XingTong_10000000_BalancePick1_01_Loop_Cam01_CAC.Asset"), (string)("PVPSelectCharacterPanel")))).GetAwaiter();
							if (!((ETTask<CameraAnimationCruve>)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_089f;
						case 18:
							LoadPVPSelect.EnsureSelectBackupUnits((Scene)(<currentScene>5__2), (PreBattleViewComponent)(<preBattleView>5__3));
							eTTask = ((ETTask)(((TerrainViewComponent)(((Entity)(<currentScene>5__2)).GetComponent<TerrainViewComponent>())).WaitComplete())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01a3;
						case 16:
							obj = obj2;
							num3 = num4;
							num5 = ((PVPBattleCharacterData)(evt.data)).CharacterID;
							goto IL_09b8;
						case 12:
							num2 = (evt.bPreloadBackupOnly ? 18 : 8);
							continue;
						case 15:
							((CameraComponent)(cameraComponent)).LockAnimationCamera((string)("PVPSelect"));
							goto case 21;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_054a;
						case 28:
							((Transform)(((GameObject)(gameObject)).transform)).SetPositionAndRotation((LoadPVPSelect.SelectAnchorPosition), (LoadPVPSelect.SelectAnchorRotation));
							goto IL_06cc;
						case 24:
							<teamId>5__4 = LoadPVPSelect.EnsureSelectBackupUnits((Scene)(<currentScene>5__2), (PreBattleViewComponent)(<preBattleView>5__3));
							eTTask = ((ETTask)(((TerrainViewComponent)(((Entity)(<currentScene>5__2)).GetComponent<TerrainViewComponent>())).WaitComplete())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_06c0;
						case 14:
						{
							BattleSetupData battleSetupData = ((PreBattleViewComponent)(<preBattleView>5__3)).PreviewSetup;
							TraceRt.ViewEnter((29409970));
							((BattleSetupData)(battleSetupData)).ClearTeamData();
							TraceRt.ViewExit();
							LoadPVPSelect.ReSet((Scene)(this.scene));
							((PreBattleViewComponent)(<preBattleView>5__3)).CreateStage();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene7 = <currentScene>5__2;
							Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
							{
								state = (EPreBattleState)6
							};
							TraceRt.ViewEnter((93684412));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene7), (evt_PreBattleUIStateChange));
							TraceRt.ViewExit();
							((PreBattleViewComponent)(<preBattleView>5__3)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((TerrainViewComponent)(((Entity)(<currentScene>5__2)).GetComponent<TerrainViewComponent>())).WaitComplete())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_054a;
						}
						case 2:
						{
							((ETTask)(eTTask)).GetResult();
							Scene scene3 = <currentScene>5__2;
							int num10 = <teamId>5__4;
							TeamSaveData teamSaveData = ((PreBattleViewComponent)(<preBattleView>5__3)).BuildPVPSelectSaveData();
							VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((PreBattleViewComponent)(<preBattleView>5__3)).BuildPVPSelectExtraData();
							TraceRt.ViewEnter((132101874));
							BattleAPI.PreviewSetDataSource((Scene)(scene3), (num10), (TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
							TraceRt.ViewExit();
							Scene scene4 = <currentScene>5__2;
							int num11 = <teamId>5__4;
							int num12 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((408826337));
							BattleAPI.SetTeamState((Scene)(scene4), (num11), (ETeamState)(num12));
							TraceRt.ViewExit();
							Scene scene5 = <currentScene>5__2;
							int num13 = <teamId>5__4;
							int num14 = -1;
							TraceRt.ViewEnter((19543510));
							BattleAPI.SetViewForce((Scene)(scene5), (num13), (num14));
							TraceRt.ViewExit();
							Scene scene6 = <currentScene>5__2;
							int num15 = <teamId>5__4;
							TraceRt.ViewEnter((249041591));
							BattleAPI.ClearPassiveSkill((Scene)(scene6), (num15));
							TraceRt.ViewExit();
							int slotIndex = evt.slotIndex;
							if (evt.data == null)
							{
								num4 = slotIndex;
								obj2 = "[PVPSelect] apply slot={0} vtype={1} team={2} onStage={3}";
								num2 = 23;
							}
							else
							{
								num4 = slotIndex;
								obj2 = "[PVPSelect] apply slot={0} vtype={1} team={2} onStage={3}";
								num2 = 16;
							}
							continue;
						}
						case 21:
							num2 = 3;
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06c0;
						case 8:
							num2 = ((evt.slotIndex < 0) ? 9 : 24);
							continue;
						case 25:
							eTTask2 = (ETTask<CameraAnimationCruve>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_089f;
						case 22:
						{
							((ETTask<CameraAnimationCruve>)(eTTask2)).GetResult();
							((BattleBackupResComponent)(BattleBackupResComponentSystem.Find((Scene)(<currentScene>5__2)))).ShowLoadingMask = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							CameraComponent cameraComponent2 = ((Entity)(<currentScene>5__2)).GetComponent<CameraComponent>();
							if (cameraComponent2 == null)
							{
								cameraComponent = cameraComponent2;
								num2 = 21;
							}
							else
							{
								cameraComponent = cameraComponent2;
								num2 = 15;
							}
							continue;
						}
						case 7:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 19:
							BattleAPI.PreviewUnbindEnterFrameShowcase((Scene)(<currentScene>5__2), (Scene)(this.scene));
							BattleAPI.PreviewBindEnterFrame((Scene)(<currentScene>5__2), (Scene)(this.scene));
							((PreBattleViewComponent)(<preBattleView>5__3)).SetPVPSelectFullWorldTickActive((((byte)(1))) != 0);
							goto IL_0953;
						default:
						{
							<currentScene>5__2 = ((Scene)(this.scene)).CurrentScene();
							<preBattleView>5__3 = ((Entity)(<currentScene>5__2)).GetComponent<PreBattleViewComponent>();
							Scene scene2 = <currentScene>5__2;
							int num9 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((53529156));
							BattleAPI.PreviewEnsureSimulation((Scene)(scene2), (num9));
							TraceRt.ViewExit();
							if (!((PreBattleViewComponent)(<preBattleView>5__3)).IsLoadedUnit)
							{
								num2 = 14;
								continue;
							}
							goto IL_086e;
						}
						case 9:
							LoadPVPSelect.ApplyPVPSelectCamera((Scene)(<currentScene>5__2));
							break;
						case 26:
						{
							Log.Info((string)(ZString.Format((string)(obj3), (num6), (num7), (<teamId>5__4), (((PreBattleViewComponent)(<preBattleView>5__3)).GetOnStageCharacters().Count))));
							BattleLineupGate.RebuildTeam((Scene)(<currentScene>5__2), (<teamId>5__4), (((byte)(0))) != 0);
							LoadPVPSelect.PostSelectPose((Scene)(<currentScene>5__2), (<teamId>5__4));
							Scene scene = <currentScene>5__2;
							int num8 = <teamId>5__4;
							TraceRt.ViewEnter((499436220));
							BattleAPI.ResetTeamPositionAndFSM((Scene)(scene), (num8));
							TraceRt.ViewExit();
							if (!((PreBattleViewComponent)(<preBattleView>5__3)).IsPVPSelectFullWorldTickActive())
							{
								num2 = 19;
								continue;
							}
							goto IL_0953;
						}
						case 13:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CameraAnimationCruve>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a3;
						case 3:
							((PreBattleViewComponent)(<preBattleView>5__3)).IsLoadedUnit = (((byte)(1))) != 0;
							goto IL_086e;
						case 6:
							((ETTask)(eTTask)).GetResult();
							BattleAPI.PreviewBindEnterFrameShowcase((Scene)(<currentScene>5__2), (Scene)(this.scene));
							((PreBattleViewComponent)(<preBattleView>5__3)).SetPVPSelectFullWorldTickActive((((byte)(0))) != 0);
							gameObject = ((PreBattleViewComponent)(<preBattleView>5__3)).GetPreBattleGo();
							if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
							{
								num2 = 28;
								continue;
							}
							goto IL_06cc;
						case 27:
							((ETTask)(eTTask)).GetResult();
							break;
						case 23:
							obj = obj2;
							num3 = num4;
							num5 = 0;
							goto IL_09b8;
						case 10:
							{
								((PreBattleViewComponent)(<preBattleView>5__3)).InitPos();
								LoadPVPSelect.ApplyPVPSelectCamera((Scene)(<currentScene>5__2));
								break;
							}
							IL_054a:
							num2 = 6;
							continue;
							IL_086e:
							num2 = 12;
							continue;
							IL_0953:
							num2 = 10;
							continue;
							IL_01a3:
							num2 = 27;
							continue;
							IL_09b8:
							num7 = num5;
							num6 = num3;
							obj3 = obj;
							num2 = 26;
							continue;
							IL_089f:
							num2 = 22;
							continue;
							IL_06c0:
							num2 = 2;
							continue;
							IL_06cc:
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
					<currentScene>5__2 = null;
					<preBattleView>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
				<preBattleView>5__3 = null;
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

		private static int distance = ExprUtility.Multiply((654786763), (-1431824712));

		private const int SelectTeamId = 1;

		private const string PVPSelectCamCacKey = "XingTong_10000000_BalancePick1_01_Loop_Cam01_CAC.Asset";

		internal const string AnimeCameraLockOwner = "PVPSelect";

		private static Vector3 SelectAnchorPosition => new Vector3((float)distance / -1492999995, 1913848805, 1913848805);

		private static Quaternion SelectAnchorRotation => Quaternion.LookRotation((Vector3.left), (Vector3.up));

		[AsyncStateMachine(typeof(<Run>d__8))]
		protected unsafe override ETTask Run(Scene scene, PVPSelectLoadEvent evt)
		{
			<Run>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoadPVPSelect.<Run>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int EnsureSelectBackupUnits(Scene currentScene, PreBattleViewComponent preBattleView)
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Xor((-2097817526), (-2097817525));
				TraceRt.ViewEnter((260858337));
				int num2 = BattleAPI.PreviewEnsureHumanTeam((Scene)(currentScene), (num));
				TraceRt.ViewExit();
				int result = num2;
				List<PVPBattleCharacterData>.Enumerator enumerator = ((PreBattleViewComponent)(preBattleView)).GetSpawnCharacters().GetEnumerator();
				try
				{
					PVPBattleCharacterData current = default;
					while (true)
					{
						int num3 = 0;
						while (true)
						{
							switch (num3)
							{
							case 3:
								if (((PreBattleViewComponent)(preBattleView)).TryMarkSelectUnitSpawned((((PVPBattleCharacterData)(current)).CharacterID)))
								{
									num3 = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num3 = 3;
									continue;
								}
								break;
							case 2:
							{
								int num4 = 1;
								int num5 = ((PVPBattleCharacterData)(current)).CharacterID;
								int num6 = 0;
								int num7 = ((PVPBattleCharacterData)(current)).StyleID;
								int num8 = distance;
								TraceRt.ViewEnter((477085094));
								BattleAPI.PreviewSpawnSelectBackup((Scene)(currentScene), (num4), (num5), (num6), (num7), (num8));
								TraceRt.ViewExit();
								break;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num3 = 1;
									continue;
								}
								return result;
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

		private unsafe static void PostSelectPose(Scene battleScene, int teamId)
		{
			int num = 0;
			int num3 = default;
			ref BattleWorldTeam reference = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 >= reference.MemberCount)
					{
						return;
					}
					num = 2;
					continue;
				default:
				{
					TraceRt.ViewEnter((348233370));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 4;
					continue;
				}
				case 2:
				{
					int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (num3));
					int num5 = 0x766C37C8 ^ 1986803335;
					int num6 = 0;
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((301717293));
					BattleAPI.PostUnitInput((Scene)(battleScene), (num4), (EInputKey)(num5), (((byte)num6)) != 0, (((byte)num7)) != 0);
					TraceRt.ViewExit();
					int num8 = 334;
					int num9 = 1;
					int num10 = 1;
					TraceRt.ViewEnter((19259462));
					BattleAPI.PostUnitInput((Scene)(battleScene), (num4), (EInputKey)(num8), (((byte)num9)) != 0, (((byte)num10)) != 0);
					TraceRt.ViewExit();
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 1:
					reference = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num2));
					LoadPVPSelect.PlaySelectTwinkle((reference.MemberCount));
					num3 = 0;
					break;
				case 4:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((teamId));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 3;
			}
		}

		private static void PlaySelectTwinkle(int memberCount)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = 0x306988FB ^ 812252547;
					goto IL_006a;
				case 1:
					if (memberCount >= 3)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					num = ((memberCount != 2) ? 1 : 0);
					break;
				case 0:
					num2 = 30071;
					goto IL_006a;
				case 3:
					num2 = 30070;
					goto IL_006a;
				default:
					num = ((memberCount != (1)) ? 4 : 3);
					break;
				case 2:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((num2), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						return;
					}
					IL_006a:
					num = 2;
					break;
				}
			}
		}

		private unsafe static void ApplyPVPSelectCamera(Scene currentScene)
		{
			int num = 12;
			Quaternion quaternion3 = default;
			Vector3 vector4 = default;
			CameraAnimationCruve cameraAnimationCruve = default;
			Quaternion quaternion4 = default;
			Vector3 vector6 = default;
			CameraComponent cameraComponent2 = default;
			Vector3 vector = default;
			Quaternion quaternion2 = default;
			float num2 = default;
			Vector3 vector3 = default;
			float num4 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				Vector3 vector7;
				Vector3 vector5;
				float num7;
				switch (num)
				{
				case 8:
					vector7 = LoadPVPSelect.SelectAnchorPosition;
					quaternion3 = LoadPVPSelect.SelectAnchorRotation;
					vector4 = new Vector3(((AnimationCurve)(cameraAnimationCruve.positionCurveX)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.positionCurveY)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.positionCurveZ)).Evaluate((1913848805)));
					quaternion4 = new Quaternion(((AnimationCurve)(cameraAnimationCruve.rotationCurveX)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveY)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveZ)).Evaluate((1913848805)), ((AnimationCurve)(cameraAnimationCruve.rotationCurveW)).Evaluate((1913848805)));
					if (cameraAnimationCruve.FovCurve != null)
					{
						vector6 = vector7;
						num = 0;
						break;
					}
					goto IL_03df;
				case 13:
					((CameraComponent)(cameraComponent2)).SwitchPrebattleCamera((vector), (quaternion2), (num2));
					goto case 2;
				case 11:
				{
					Vector3 vector2 = vector3;
					num2 = num4;
					vector = (vector2) + ((quaternion3) * (vector4));
					quaternion2 = (quaternion3) * (quaternion4);
					CameraComponent cameraComponent = ((Entity)(currentScene)).GetComponent<CameraComponent>();
					if (cameraComponent == null)
					{
						cameraComponent2 = cameraComponent;
						num = 2;
					}
					else
					{
						cameraComponent2 = cameraComponent;
						num = 13;
					}
					break;
				}
				case 2:
					num = 15;
					break;
				case 1:
					if (((CameraAnimationCruve)(cameraAnimationCruve)).bVaild)
					{
						num = 8;
						break;
					}
					goto IL_03c5;
				case 0:
					vector7 = vector6;
					if (((AnimationCurve)(cameraAnimationCruve.FovCurve)).length <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_03df;
					}
					vector6 = vector7;
					num = 14;
					break;
				case 9:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).TeamIndexOf((((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId));
					if (num3 >= 0)
					{
						num = 7;
						break;
					}
					goto IL_02bf;
				case 4:
					vector5 = vector6;
					num7 = 1608264047;
					goto IL_03fb;
				default:
				{
					TraceRt.ViewEnter((1405503476 ^ 0x435CCB8F));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(currentScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 5;
						break;
					}
					goto IL_02bf;
				}
				case 14:
					vector5 = vector6;
					num7 = ((AnimationCurve)(cameraAnimationCruve.FovCurve)).Evaluate((1913848805));
					goto IL_03fb;
				case 3:
				{
					int num5 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					int num6 = -1;
					TraceRt.ViewEnter((241188185));
					BattleAPI.SetViewForce((Scene)(currentScene), (num5), (num6));
					TraceRt.ViewExit();
					goto IL_02bf;
				}
				case 10:
					Log.Error((string)(ZString.Format((string)("[PVPSelect] 选角相机曲线缺失或不完整: {0}"), (string)("XingTong_10000000_BalancePick1_01_Loop_Cam01_CAC.Asset"))));
					return;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TeamAt((num3)).MemberCount > 0)
					{
						num = 3;
						break;
					}
					goto IL_02bf;
				case 6:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
					Evt_PreBattleUIStateChange evt_PreBattleUIStateChange = new Evt_PreBattleUIStateChange
					{
						state = (EPreBattleState)ExprUtility.Multiply((-1691519837), (0))
					};
					TraceRt.ViewEnter((46046245));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_PreBattleUIStateChange));
					TraceRt.ViewExit();
					cameraAnimationCruve = AssetCache.GetCachedAsset<CameraAnimationCruve>((string)("XingTong_10000000_BalancePick1_01_Loop_Cam01_CAC.Asset"));
					if (!(UnityEngine.Object)(cameraAnimationCruve) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_03c5;
				}
				case 5:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId != 0)
					{
						num = 9;
						break;
					}
					goto IL_02bf;
				case 15:
					{
						Log.Info((string)(ZString.Format((string)("[PVPSelectCam] apply pos={0} rot={1} fov={2:F1}"), (string)(vector.ToString()), (string)(((Quaternion*)((nint)(&quaternion2)))->eulerAngles.ToString()), (num2))));
						return;
					}
					IL_03c5:
					num = 10;
					break;
					IL_03fb:
					num4 = num7;
					vector3 = vector5;
					num = 11;
					break;
					IL_03df:
					vector6 = vector7;
					num = 4;
					break;
					IL_02bf:
					num = 6;
					break;
				}
			}
		}

		private static void ReSet(Scene scene)
		{
			Scene scene2 = ((Scene)(scene)).CurrentScene();
			TraceRt.ViewEnter((307064176));
			BattleAPI.PreviewResetUnitAndTeam((Scene)(scene2));
			TraceRt.ViewExit();
		}
	}
}
