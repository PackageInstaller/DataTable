namespace VGame.YIUI.Newbie
{
	[Event(SceneType.Client)]
	public class EnterNewbieBattleEvent : AAsyncEvent<Evt_EnterNewbieBattle>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BattleInfoReq>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public EnterNewbieBattleEvent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterNewbieBattleEvent enterNewbieBattleEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					DungeonComponent dungeonComponent3 = default;
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = default;
					DungeonComponent dungeonComponent5 = default;
					object obj = default;
					DungeonComponent dungeonComponent = default;
					NetworkResult<ZonePrologueFightResp> networkResult = default;
					ETTask<NetworkResult<ZonePrologueFightResp>> eTTask = default;
					int num3 = default;
					CDungeonConf cDungeonConf = default;
					while (true)
					{
						DungeonComponent dungeonComponent7;
						object obj2;
						switch (num2)
						{
						case 3:
							dungeonComponent7 = dungeonComponent3;
							obj2 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo2)).ExplosionPointList;
							break;
						case 5:
						{
							((DungeonComponent)(dungeonComponent5)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
							DungeonComponent dungeonComponent6 = dungeonComponent;
							PrologueDungeonData prologueDungeonData = new PrologueDungeonData();
							int matchRegionTextId = enterNewbieBattleEvent.matchRegionTextId;
							TraceRt.ViewEnter((525018523));
							((PrologueDungeonData)(prologueDungeonData)).MatchRegionTextID = (matchRegionTextId);
							TraceRt.ViewExit();
							int matchNameTextID = enterNewbieBattleEvent.matchNameTextID;
							TraceRt.ViewEnter((ExprUtility.Xor((438644987), (296451459))));
							((PrologueDungeonData)(prologueDungeonData)).MatchNameTextID = (matchNameTextID);
							TraceRt.ViewExit();
							((DungeonComponent)(dungeonComponent6)).SetPrologueDungeonData((PrologueDungeonData)(prologueDungeonData));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).LevelId,
								preBattleType = (EPreBattleType)2
							};
							TraceRt.ViewEnter((ExprUtility.Xor((-1838673422), (-2034741573))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene2), (evt_EnterPVE));
							TraceRt.ViewExit();
							Log.Info((string)("[NewbieEvent] EnterNewbieBattleEvent 进战斗"));
							goto end_IL_0037;
						}
						case 4:
							networkResult = ((ETTask<NetworkResult<ZonePrologueFightResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 7:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Multiply((-972954897), (-1701921461))));
							DungeonComponent dungeonComponent4 = ((Entity)(clientScene)).GetOrAddComponent<DungeonComponent>();
							TraceRt.ViewExit();
							dungeonComponent = dungeonComponent4;
							if (dungeonComponent == null)
							{
								goto end_IL_0037;
							}
							num2 = 8;
							continue;
						}
						case 8:
							num3 = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).DungeonId;
							cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num3));
							if (cDungeonConf == null)
							{
								goto end_IL_0037;
							}
							num2 = 9;
							continue;
						default:
						{
							ZonePrologueFightReq zonePrologueFightReq = new ZonePrologueFightReq();
							eTTask = ((ETTask<NetworkResult<ZonePrologueFightResp>>)(((NetworkComponent)(((Entity)(scene)).GetComponent<NetworkComponent>())).SendAsync<ZonePrologueFightResp>(((uint)51384335), (IMsg)(zonePrologueFightReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZonePrologueFightResp>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02bc;
						}
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							dungeonComponent7 = dungeonComponent3;
							obj2 = null;
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZonePrologueFightResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bc;
						case 9:
							{
								((DungeonComponent)(dungeonComponent)).SetDungeonBasicData((num3), (EDungeonType)((int)((CDungeonConf)(cDungeonConf)).Type), (((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).LevelId));
								((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
								{
									SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).PlayerTeam)).Info), (((byte)(0))) != 0, (ESaveDataSource)(2)),
									ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).PlayerTeam)).TeamExtraBuildData)),
									CustomTeamName = Lang.GetText((enterNewbieBattleEvent.teamNameTextID), (((byte)(0))) != 0),
									CustomTeamIcon = enterNewbieBattleEvent.teamNameIcon
								}), (((byte)(1))) != 0);
								((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
								{
									SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).EnemyTeam)).Info), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2)),
									ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).EnemyTeam)).TeamExtraBuildData))
								}), (((byte)(0))) != 0);
								DungeonComponent dungeonComponent2 = dungeonComponent;
								ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).ExplosionPointInfo;
								if (zoneFightExplosionPointInfo == null)
								{
									zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
									dungeonComponent3 = dungeonComponent2;
									num2 = 2;
								}
								else
								{
									zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
									dungeonComponent3 = dungeonComponent2;
									num2 = 3;
								}
								continue;
							}
							IL_02bc:
							num2 = 4;
							continue;
						}
						obj = obj2;
						dungeonComponent5 = dungeonComponent7;
						num2 = 5;
						continue;
						end_IL_0037:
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
		private struct <Run>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EnterNewbieBattleEvent <>4__this;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterNewbieBattleEvent enterNewbieBattleEvent = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					ETTask<Texture2D> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 6);
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							LoadingAnimationData.OpenTweenTexture = ((ETTask<Texture2D>)(eTTask2)).GetResult();
							Log.Info((string)("[NewbieEvent] EnterNewbieBattleEvent 设置战斗loading的底图"));
							eTTask = ((ETTask)(((EnterNewbieBattleEvent)(enterNewbieBattleEvent)).BattleInfoReq((Scene)(scene)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008b;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							eTTask2 = ((ETTask<Texture2D>)(GlobalUtil.ScreenShot())).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01f4;
						case 5:
							eTTask2 = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f4:
							num2 = 4;
							continue;
							IL_008b:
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

		private int teamNameTextID = 900037;

		private int matchRegionTextId = 0xBFE6D7C ^ 200529599;

		private int matchNameTextID = 900036;

		private string teamNameIcon = "四叶草";

		[AsyncStateMachine(typeof(<Run>d__4))]
		protected unsafe override ETTask Run(Scene scene, Evt_EnterNewbieBattle evt)
		{
			<Run>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BattleInfoReq>d__5))]
		private unsafe ETTask BattleInfoReq(Scene scene)
		{
			<BattleInfoReq>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
