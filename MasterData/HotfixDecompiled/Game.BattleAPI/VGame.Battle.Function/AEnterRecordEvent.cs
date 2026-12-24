namespace VGame.Battle.Function
{
	public abstract class AEnterRecordEvent : EventWithRes<Evt_EnterRecord>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_EnterRecord args;

			public AEnterRecordEvent <>4__this;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AEnterRecordEvent aEnterRecordEvent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<Scene> eTTask = default;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<Scene>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						default:
							if (args.dungeonRecord == null)
							{
								break;
							}
							num2 = 5;
							continue;
						case 6:
						{
							BattleRecordComponent battleRecordComponent = ((Entity)(scene)).GetComponent<BattleRecordComponent>();
							((BattleRecordComponent)(battleRecordComponent)).Running = ((((BattleWorkerSession)(((BattleRecordComponent)(battleRecordComponent)).WorkerSession)).Attached ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						case 5:
							eTTask = ((ETTask<Scene>)(((AEnterRecordEvent)(aEnterRecordEvent)).EnterBattleScene((Scene)(this.scene), (DungeonRecord)(args.dungeonRecord), ((args.SkipOpening ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<Scene>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0087;
						case 4:
							scene = ((ETTask<Scene>)(eTTask)).GetResult();
							if (scene != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							if (!((Entity)(scene)).IsDisposed)
							{
								num2 = 6;
								continue;
							}
							break;
						case 0:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Scene>*)((UIntPtr)(&eTTask)), ref *(AEnterRecordEvent.<Run>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							}
							IL_0087:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected unsafe override void Init(Scene scene, ref Evt_EnterRecord evt)
		{
			switch (0)
			{
			}
			((EventWithRes<Evt_EnterRecord>)(this)).Init((Scene)(scene), ref *(Evt_EnterRecord*)((UIntPtr)Unsafe.AsPointer(ref evt)));
			if (evt.dungeonRecord != null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				DungeonRecord dungeonRecord = MemoryPackSerializeHelper.DeserializeFromBytes<DungeonRecord>((File.ReadAllBytes(evt.path)), (((byte)(1))) != 0);
				evt.dungeonRecord = dungeonRecord;
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		protected override void GetDependentRes(Scene scene, Evt_EnterRecord evt, List<string> lstRes)
		{
			GameScene gameScene = default;
						goto __obf_state_36_default;
			__obf_state_36_0:
				gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((evt.dungeonRecord.sceneId));
				if (gameScene != null)
				{
					goto __obf_state_36_1;
				}
				return;
			__obf_state_36_1:
				lstRes.Add(PathUtil.GetTerrainPath((((GameScene)(gameScene)).Terrain)));
				return;
			__obf_state_36_default:
				if (evt.dungeonRecord == null)
				{
					return;
				}
				goto __obf_state_36_0;


		}

		protected abstract ETTask<Scene> EnterBattleScene(Scene clientScene, DungeonRecord record, bool skipOpening);

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_EnterRecord args)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(AEnterRecordEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
