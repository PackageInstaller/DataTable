namespace VGame.FunctionView
{
	public class PlayCutsceneByCharacterNodeHandler : CutsceneNodeBaseHandler<PlayCutsceneByCharacterNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public PlayCutsceneByCharacterNodeHandler <>4__this;

			public Flow flow;

			internal void <Exec>b__0(Cutscene.StopMode stopMode)
			{
				Log.Info((string)("PlayCutsceneByCharacterNodeHandler finish, disactive the camera"));
				((PlayCutsceneByCharacterNodeHandler)(<>4__this)).OnCutsceneEnd((flow));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayCutsceneByCharacterNode node;

			public Flow flow;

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
					int num2 = ((num == 0) ? 16 : 3);
					ETTask eTTask = default;
					bool flag2 = default;
					int num3 = default;
					CCharacter cCharacter = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							num2 = (((FlowNode)(node)).prepared ? 5 : 15);
							continue;
						case 19:
							((ETTask)(eTTask)).GetResult();
							goto IL_01d7;
						case 10:
							flag2 = (byte)(1) != 0;
							num3 = ((ValueInput<int>)(node.characterInput)).GetValue();
							goto IL_03be;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0447;
						case 21:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_00d2;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 14 : 21);
							continue;
						case 12:
						{
							FlowOutput output2 = node.output;
							Flow flow2 = this.flow;
							TraceRt.ViewEnter((450507765));
							((FlowOutput)(output2)).Call((flow2));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							num3 = 0;
							if (node.characterInput != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_03be;
						case 9:
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 11;
								continue;
							}
							goto IL_01d7;
						case 18:
						{
							PlayCutsceneByCharacterNode playCutsceneByCharacterNode = node;
							int num4 = 1;
							TraceRt.ViewEnter((378966723));
							((FlowNode)(playCutsceneByCharacterNode)).prepared = (((byte)num4)) != 0;
							TraceRt.ViewExit();
							num2 = (((FlowNode)(node)).isPreparing ? 6 : 7);
							continue;
						}
						case 11:
							eTTask = ((ETTask)(((Cutscene)(((PlayCutsceneByCharacterNode)(node)).cutscene)).Prepare((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0447;
						case 6:
						{
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((322518183));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						}
						case 17:
							flag = (byte)(1) != 0;
							break;
						case 1:
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num3));
							if (cCharacter != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_00ba;
						case 13:
							((Cutscene)(((PlayCutsceneByCharacterNode)(node)).cutscene)).SetBodyType((num3), (EBodyType)((int)((CCharacter)(cCharacter)).BodyType));
							goto IL_00ba;
						case 5:
							num2 = (((FlowNode)(node)).isPreparing ? 12 : 17);
							continue;
						case 8:
							((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							if (flag2)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ba;
						case 2:
							NodeHandlerTools.InstantiateCutscene((CutsceneNodeBase)(node), (Action<CutsceneNodeBase>)(null), (string)(null), (((byte)(0))) != 0);
							if ((UnityEngine.Object)(((PlayCutsceneByCharacterNode)(node)).cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_01d7;
						case 7:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_01d7:
							num2 = 18;
							continue;
							IL_00d2:
							num2 = 4;
							continue;
							IL_00ba:
							num2 = 9;
							continue;
							IL_0447:
							num2 = 19;
							continue;
							IL_03be:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		protected override void RegisterCustomPorts(PlayCutsceneByCharacterNode flowNode)
		{
			TraceRt.ViewEnter((183693056));
			ValueInput<int> characterInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("Character"), (string)(""));
			TraceRt.ViewExit();
			flowNode.characterInput = characterInput;
		}

		[AsyncStateMachine(typeof(<Prepare>d__1))]
		public unsafe override ETTask<bool> Prepare(Flow flow, PlayCutsceneByCharacterNode node)
		{
			<Prepare>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneByCharacterNodeHandler.<Prepare>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, PlayCutsceneByCharacterNode flowNode)
		{
			int num = 1;
			<>c__DisplayClass2_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass2_0();
					obj.<>4__this = this;
					obj.flow = flow;
					if ((UnityEngine.Object)(((PlayCutsceneByCharacterNode)(flowNode)).cutscene) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
					((Cutscene)(((PlayCutsceneByCharacterNode)(flowNode)).cutscene)).Play((Action<Cutscene.StopMode>)(new Action<Cutscene.StopMode>(obj.<Exec>b__0)));
					return;
				}
				num = 0;
			}
		}

		private void OnCharacterActorGroupReleaseLocalActorInstanceOverrideCallback(PlayCutsceneByCharacterNode flowNode, CharacterActorGroup actorGroup)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					DialogueUtil.ReturnObjectToPool((actorGroup.CharacterID), (GameObject)(((CutsceneGroup)(actorGroup)).actor), (((byte)(0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(actorGroup))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void OnCutsceneEnd(Flow flow)
		{
			PlayCutsceneByCharacterNode playCutsceneByCharacterNode = ((Flow*)((nint)(&flow)))->node as PlayCutsceneByCharacterNode;
			FlowOutput output = playCutsceneByCharacterNode.output;
			Flow flow2 = flow;
			TraceRt.ViewEnter((276225211));
			((FlowOutput)(output)).Call((flow2));
			TraceRt.ViewExit();
			((PlayCutsceneByCharacterNodeHandler)(this)).OnNodeFinish((PlayCutsceneByCharacterNode)(playCutsceneByCharacterNode));
		}

		private void OnNodeFinish(PlayCutsceneByCharacterNode flowNode)
		{
			int num = 0;
			TraceRt.ViewEnter((308295253));
			((FlowNode)(flowNode)).prepared = (((byte)num)) != 0;
			TraceRt.ViewExit();
			((PlayCutsceneByCharacterNodeHandler)(this)).RecycleCutsceneObjs((PlayCutsceneByCharacterNode)(flowNode));
		}

		private void RecycleCutsceneObjs(PlayCutsceneByCharacterNode flowNode)
		{
			if (flowNode == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					DialogueManager.DestroyCutscene((Cutscene)(((PlayCutsceneByCharacterNode)(flowNode)).cutscene));
					((PlayCutsceneByCharacterNode)(flowNode)).cutscene = (Cutscene)(null);
					return;
				}
				if ((UnityEngine.Object)(((PlayCutsceneByCharacterNode)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
