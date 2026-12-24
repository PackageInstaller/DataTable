namespace Slate.ActionClips
{
	[Name("进入PVE战斗")]
	[Attachable(new System.Type[] { typeof(ActionTrack) })]
	public class EnterPVEBattleClip : ActionClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BattleInfoReq>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public EnterPVEBattleClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EnterPVEBattleClip enterPVEBattleClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 8);
					DungeonComponent dungeonComponent5 = default;
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = default;
					int num3 = default;
					NetworkResult<ZonePrologueFightResp> networkResult = default;
					CDungeonConf cDungeonConf = default;
					DungeonComponent dungeonComponent3 = default;
					ETTask<NetworkResult<ZonePrologueFightResp>> eTTask = default;
					DungeonComponent dungeonComponent = default;
					object obj = default;
					while (true)
					{
						DungeonComponent dungeonComponent6;
						object obj2;
						switch (num2)
						{
						case 3:
							dungeonComponent6 = dungeonComponent5;
							obj2 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo2)).ExplosionPointList;
							break;
						case 7:
							num3 = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).DungeonId;
							cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num3));
							if (cDungeonConf == null)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						case 0:
						{
							enterPVEBattleClip.isReturnBattleInfo = (byte)(1) != 0;
							Scene clientScene2 = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((240263251));
							DungeonComponent dungeonComponent7 = ((Entity)(clientScene2)).GetOrAddComponent<DungeonComponent>();
							TraceRt.ViewExit();
							dungeonComponent3 = dungeonComponent7;
							if (dungeonComponent3 != null)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						}
						case 9:
							dungeonComponent6 = dungeonComponent5;
							obj2 = null;
							break;
						default:
						{
							ZonePrologueFightReq zonePrologueFightReq = new ZonePrologueFightReq();
							eTTask = ((ETTask<NetworkResult<ZonePrologueFightResp>>)(((NetworkComponent)(((Entity)(scene)).GetComponent<NetworkComponent>())).SendAsync<ZonePrologueFightResp>(((uint)51384335), (IMsg)(zonePrologueFightReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZonePrologueFightResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0434;
						}
						case 10:
							networkResult = ((ETTask<NetworkResult<ZonePrologueFightResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 6:
						{
							enterPVEBattleClip.SceneId = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).LevelId;
							((DungeonComponent)(dungeonComponent3)).SetDungeonBasicData((num3), (EDungeonType)((int)((CDungeonConf)(cDungeonConf)).Type), (((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).LevelId));
							((DungeonComponent)(dungeonComponent3)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
							{
								SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).PlayerTeam)).Info), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2)),
								ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).PlayerTeam)).TeamExtraBuildData)),
								CustomTeamName = Lang.GetText((enterPVEBattleClip.teamNameTextID), (((byte)(0))) != 0),
								CustomTeamIcon = enterPVEBattleClip.teamNameIcon
							}), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((DungeonComponent)(dungeonComponent3)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
							{
								SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).EnemyTeam)).Info), (((byte)(0))) != 0, (ESaveDataSource)(2)),
								ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).EnemyTeam)).TeamExtraBuildData))
							}), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							DungeonComponent dungeonComponent4 = dungeonComponent3;
							ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = ((ZonePrologueFightResp)(((NetworkResult<ZonePrologueFightResp>*)((nint)(&networkResult)))->Data)).ExplosionPointInfo;
							if (zoneFightExplosionPointInfo == null)
							{
								zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
								dungeonComponent5 = dungeonComponent4;
								num2 = 9;
							}
							else
							{
								zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
								dungeonComponent5 = dungeonComponent4;
								num2 = 3;
							}
							continue;
						}
						case 2:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = enterPVEBattleClip.SceneId,
								preBattleType = (EPreBattleType)2
							};
							TraceRt.ViewEnter((122363927));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_EnterPVE));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 8:
							eTTask = (ETTask<NetworkResult<ZonePrologueFightResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0434;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZonePrologueFightResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((DungeonComponent)(dungeonComponent)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
								DungeonComponent dungeonComponent2 = dungeonComponent3;
								PrologueDungeonData prologueDungeonData = new PrologueDungeonData();
								int matchRegionTextId = enterPVEBattleClip.matchRegionTextId;
								TraceRt.ViewEnter((ExprUtility.Xor((-401395894), (-269055413))));
								((PrologueDungeonData)(prologueDungeonData)).MatchRegionTextID = (matchRegionTextId);
								TraceRt.ViewExit();
								int matchNameTextID = enterPVEBattleClip.matchNameTextID;
								TraceRt.ViewEnter((ExprUtility.Multiply((-1376170419), (1838869762))));
								((PrologueDungeonData)(prologueDungeonData)).MatchNameTextID = (matchNameTextID);
								TraceRt.ViewExit();
								((DungeonComponent)(dungeonComponent2)).SetPrologueDungeonData((PrologueDungeonData)(prologueDungeonData));
								if (enterPVEBattleClip.enterBattle)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0037;
							}
							IL_0434:
							num2 = 10;
							continue;
						}
						obj = obj2;
						dungeonComponent = dungeonComponent6;
						num2 = 4;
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

		[HideInInspector]
		private int SceneId;

		public int teamNameTextID;

		public int matchRegionTextId;

		public int matchNameTextID;

		public string teamNameIcon;

		private RenderTexture _renderTexture;

		private bool isReturnBattleInfo;

		private bool enterBattle;

		protected override void OnEnter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
					{
						sceneId = SceneId,
						preBattleType = (EPreBattleType)2
					};
					TraceRt.ViewEnter((296504450));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_EnterPVE));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					((ETTask)(((EnterPVEBattleClip)(this)).BattleInfoReq((Scene)(YIUIComponent.ClientScene)))).Coroutine();
					return;
				case 2:
					enterBattle = (byte)(1) != 0;
					num = ((!isReturnBattleInfo) ? 1 : 0);
					break;
				}
			}
		}

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
			isReturnBattleInfo = (byte)(0) != 0;
			enterBattle = (byte)(0) != 0;
			((ETTask)(((EnterPVEBattleClip)(this)).BattleInfoReq((Scene)(YIUIComponent.ClientScene)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<BattleInfoReq>d__10))]
		private unsafe ETTask BattleInfoReq(Scene scene)
		{
			<BattleInfoReq>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterPVEBattleClip.<BattleInfoReq>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					if ((UnityEngine.Object)(_renderTexture) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_renderTexture));
					return;
				}
				num = 1;
			}
		}
	}
}
