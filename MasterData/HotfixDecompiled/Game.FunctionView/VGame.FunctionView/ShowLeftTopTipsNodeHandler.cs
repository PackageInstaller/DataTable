namespace VGame.FunctionView
{
	public class ShowLeftTopTipsNodeHandler : AExecTriggerNodeHandler<ShowLeftTopTipsNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ShowLeftTopTipsNode node;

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
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = (byte)(1) != 0;
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009d;
						case 5:
							((ETTask)(eTTask)).GetResult();
							num2 = (((FlowNode)(node)).isPreparing ? 1 : 0);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 1:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((343009136));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_009d:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[AsyncStateMachine(typeof(<Prepare>d__0))]
		public unsafe override ETTask<bool> Prepare(Flow flow, ShowLeftTopTipsNode node)
		{
			<Prepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowLeftTopTipsNodeHandler.<Prepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, ShowLeftTopTipsNode node)
		{
			int num = 0;
			string tips = default;
			string text = default;
			object obj2 = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(tips, (ELeftTopTips)3, (ELeftTopTipsIcon)(0), text, node.TipsStatus, node.Duration, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
					goto IL_0205;
				case 4:
				{
					Log.LogError((string)("[ShowLeftTopTipsNode] 状态ID {0} 或其图标找不到，tips 不弹出"), (node.StatusID));
					FlowOutput output2 = node.output;
					TraceRt.ViewEnter((ExprUtility.Multiply((787446991), (872521716))));
					((FlowOutput)(output2)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					text = (string)obj2;
					num = (string.IsNullOrEmpty(text) ? 4 : 5);
					break;
				case 3:
					obj = IconUtils.GetStatusIconPath((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon));
					goto IL_0261;
				case 1:
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(tips, (ELeftTopTips)2, node.Icon, null, node.TipsStatus, node.Duration, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
					goto IL_0205;
				default:
					tips = Lang.GetText((node.TextID), (((byte)(0))) != 0);
					num = ((!node.UseStatusIcon) ? 1 : 2);
					break;
				case 2:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((node.StatusID));
					if (cCultivationStatus != null)
					{
						num = 3;
						break;
					}
					obj = null;
					goto IL_0261;
				case 7:
					{
						FlowOutput output = node.output;
						TraceRt.ViewEnter((190576400));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0205:
					num = 7;
					break;
					IL_0261:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}
	}
}
