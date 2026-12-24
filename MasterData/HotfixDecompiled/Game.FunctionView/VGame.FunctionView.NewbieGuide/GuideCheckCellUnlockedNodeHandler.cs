namespace VGame.FunctionView.NewbieGuide
{
	public class GuideCheckCellUnlockedNodeHandler : AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCheckCellUnlockedNode node;

			public GuideCheckCellUnlockedNodeHandler <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideCheckCellUnlockedNodeHandler guideCheckCellUnlockedNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 12 : 15);
					ETTask eTTask = default;
					NewbieGuideComponent newbieGuideComponent = default;
					object obj2 = default;
					Scene scene = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 16:
							if (!string.IsNullOrEmpty(node.WaitEvent))
							{
								num2 = 13;
								continue;
							}
							goto IL_0338;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_038b;
						case 1:
							((NewbieGuideComponent)(newbieGuideComponent)).FireFailure((string)("芯盒格子尚未全部解锁"));
							((AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>)(guideCheckCellUnlockedNodeHandler)).CallFailure((flow), (GuideCheckCellUnlockedNode)(node));
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>)(guideCheckCellUnlockedNodeHandler)).CompleteAsync((flow), (GuideCheckCellUnlockedNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_038b;
						case 14:
							newbieGuideComponent = (NewbieGuideComponent)obj2;
							if (newbieGuideComponent == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						case 11:
						{
							bool flag = GuideCheckCellUnlockedNodeHandler.IsSpecifiedCellsUnlocked((string)(node.Cells));
							if (((GuideCheckCellUnlockedNodeHandler)(guideCheckCellUnlockedNodeHandler)).IsSkipUnlockPopup())
							{
								num2 = ((!flag) ? 1 : 10);
								continue;
							}
							if (flag)
							{
								num2 = 16;
								continue;
							}
							goto IL_0338;
						}
						case 2:
							((ETTask)(eTTask)).GetResult();
							break;
						case 10:
							if (!string.IsNullOrEmpty(node.WaitEvent))
							{
								num2 = 6;
								continue;
							}
							goto IL_0138;
						case 17:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num == (1)) ? 5 : 18);
							continue;
						case 13:
							((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)(node.WaitEvent.Trim()));
							eTTask = ((ETTask)(((AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>)(guideCheckCellUnlockedNodeHandler)).CompleteAsync((flow), (GuideCheckCellUnlockedNode)(node)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0144;
						case 18:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 3;
							}
							else
							{
								scene = clientScene;
								num2 = 7;
							}
							continue;
						}
						case 7:
							obj = ((Entity)(scene)).NewbieGuideComp();
							goto IL_03d3;
						case 3:
							obj = null;
							goto IL_03d3;
						case 6:
							((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)(node.WaitEvent.Trim()));
							goto IL_0138;
						case 4:
							{
								guideCheckCellUnlockedNodeHandler.cachedNode = node;
								guideCheckCellUnlockedNodeHandler.cachedFlow = flow;
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CellBoxUnlockPopupClosed>)(new Action<Evt_CellBoxUnlockPopupClosed>(guideCheckCellUnlockedNodeHandler.OnPopupClosed)), (((byte)(0))) != 0);
								break;
							}
							IL_03d3:
							obj2 = obj;
							num2 = 14;
							continue;
							IL_0144:
							num2 = 17;
							continue;
							IL_0338:
							num2 = 4;
							continue;
							IL_0138:
							num2 = 9;
							continue;
							IL_038b:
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

		private GuideCheckCellUnlockedNode cachedNode;

		private Flow cachedFlow;

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideCheckCellUnlockedNode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideCheckCellUnlockedNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPopupClosed(Evt_CellBoxUnlockPopupClosed evt)
		{
			int num = 4;
			NewbieGuideComponent newbieGuideComponent = default;
			object obj = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					newbieGuideComponent = (NewbieGuideComponent)obj;
					if (newbieGuideComponent == null)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					((ETTask)(((AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>)(this)).CompleteAsync((cachedFlow), (GuideCheckCellUnlockedNode)(cachedNode)))).Coroutine();
					return;
				case 2:
					obj2 = null;
					goto IL_0145;
				case 7:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)(cachedNode.WaitEvent.Trim()));
					goto IL_00bb;
				case 6:
					obj2 = ((Entity)(scene)).NewbieGuideComp();
					goto IL_0145;
				case 1:
					num = ((!GuideCheckCellUnlockedNodeHandler.IsSpecifiedCellsUnlocked((string)(cachedNode.Cells))) ? 8 : 0);
					continue;
				case 0:
					if (!string.IsNullOrEmpty(cachedNode.WaitEvent))
					{
						num = 7;
						continue;
					}
					goto IL_00bb;
				case 8:
					{
						((NewbieGuideComponent)(newbieGuideComponent)).FireFailure((string)("芯盒格子尚未全部解锁"));
						((AGuideFlowNodeHandler<GuideCheckCellUnlockedNode>)(this)).CallFailure((cachedFlow), (GuideCheckCellUnlockedNode)(cachedNode));
						return;
					}
					IL_00bb:
					num = 3;
					continue;
					IL_0145:
					obj = obj2;
					num = 5;
					continue;
				}
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_CellBoxUnlockPopupClosed>)(new Action<Evt_CellBoxUnlockPopupClosed>(OnPopupClosed)));
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 6;
				}
			}
		}

		private bool IsSkipUnlockPopup()
		{
			int num = 4;
			Scene scene = default;
			LocalStorageComponent localStorageComponent2 = default;
			int? num2 = default;
			while (true)
			{
				int? num3;
				switch (num)
				{
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 0:
					return (byte)(0) != 0;
				case 5:
					num3 = ((LocalStorageComponent)(localStorageComponent2)).GetIntAccountPref((string)("SkipUnlockMsgBox"), (0));
					goto IL_00bd;
				case 1:
					num3 = null;
					goto IL_00bd;
				case 2:
				{
					LocalStorageComponent localStorageComponent = ((Entity)(scene)).LocalStorageComp();
					if (localStorageComponent == null)
					{
						localStorageComponent2 = localStorageComponent;
						num = 1;
					}
					else
					{
						localStorageComponent2 = localStorageComponent;
						num = 5;
					}
					break;
				}
				case 3:
					{
						return num2 > 0;
					}
					IL_00bd:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		private static bool IsSpecifiedCellsUnlocked(string cells)
		{
			int num = 5;
			List<Vector2_Int> list = default;
			List<Vector2_Int> list2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<Vector2_Int>();
					num = ((!GuideCheckCellUnlockedNodeHandler.TryCollectCellPositions((string)(cells), (List<Vector2_Int>)(list))) ? 2 : 3);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (list2.Contains(list[num2]) ? 6 : 1);
					break;
				case 6:
					num2 += 1;
					goto IL_00b0;
				case 3:
					list2 = GuideCheckCellUnlockedNodeHandler.GetCurrentUnlockedCells();
					num = ((list2 == null) ? 8 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 = 0;
					goto IL_00b0;
				case 9:
					num = ((num2 >= list.Count) ? 0 : 7);
					break;
				case 0:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00b0:
					num = 9;
					break;
				}
			}
		}

		private static bool TryParseCellConfig(string raw, out Vector2_Int pos)
		{
			int num = 4;
			string[] array = default;
			int result = default;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					if (int.TryParse(array[0].Trim(), out result))
					{
						num = 0;
						break;
					}
					goto IL_00a5;
				case 0:
					if (!int.TryParse(array[1].Trim(), out result2))
					{
						goto IL_00a5;
					}
					num = 5;
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					pos = default;
					num = ((!string.IsNullOrEmpty(raw)) ? 6 : 1);
					break;
				case 6:
					array = raw.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array.Length != 2) ? 7 : 2);
					break;
				case 5:
					{
						pos = new Vector2_Int(result, result2);
						return (byte)(1) != 0;
					}
					IL_00a5:
					num = 3;
					break;
				}
			}
		}

		private unsafe static bool TryCollectCellPositions(string cells, List<Vector2_Int> targets)
		{
			int num = 6;
			string[] array = default;
			int num2 = default;
			Vector2_Int item = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					array = cells.Split((char)ExprUtility.Multiply((1524651679), (868063748)), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_0039;
				case 0:
					return (byte)(0) != 0;
				case 4:
					targets.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0039;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((num2 >= array.Length) ? 2 : 3);
					break;
				default:
					num = (string.IsNullOrEmpty(cells) ? 0 : 5);
					break;
				case 3:
					num = (GuideCheckCellUnlockedNodeHandler.TryParseCellConfig((string)(array[num2]), out *(Vector2_Int*)((UIntPtr)(&item))) ? 4 : 1);
					break;
				case 2:
					{
						return targets.Count > 0;
					}
					IL_0039:
					num = 7;
					break;
				}
			}
		}

		private static List<Vector2_Int> GetCurrentUnlockedCells()
		{
			int num = 6;
			object obj7 = default;
			DungeonComponent dungeonComponent = default;
			object obj6 = default;
			Scene scene = default;
			object obj11 = default;
			object obj = default;
			object obj3 = default;
			while (true)
			{
				object obj9;
				object obj2;
				object obj4;
				switch (num)
				{
				case 3:
				{
					object obj8 = obj7;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((DungeonComponent)(dungeonComponent)).GetTeamExtraBuildData((((byte)(1))) != 0);
					TraceRt.ViewEnter((44348096));
					obj9 = ((TeamSaveData)(obj8)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (BoardData)(null));
					TraceRt.ViewExit();
					goto IL_014b;
				}
				case 8:
					obj9 = null;
					goto IL_014b;
				case 4:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						num = 8;
					}
					else
					{
						obj7 = obj5;
						num = 3;
					}
					break;
				}
				case 10:
					obj2 = ((Entity)(scene)).DungeonComp();
					goto IL_0118;
				case 1:
					obj4 = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0124;
				case 2:
					return null;
				case 0:
				{
					object obj10 = obj11;
					if (obj10 == null)
					{
						obj = obj10;
						num = 2;
					}
					else
					{
						obj = obj10;
						num = 5;
					}
					break;
				}
				case 9:
					obj2 = null;
					goto IL_0118;
				case 7:
					dungeonComponent = (DungeonComponent)obj3;
					if (dungeonComponent == null)
					{
						obj4 = null;
						goto IL_0124;
					}
					num = 1;
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 9;
					}
					else
					{
						scene = clientScene;
						num = 10;
					}
					break;
				}
				case 5:
					{
						return ((BoardData)obj).ReleaseList;
					}
					IL_0118:
					obj3 = obj2;
					num = 7;
					break;
					IL_014b:
					obj11 = obj9;
					num = 0;
					break;
					IL_0124:
					obj6 = obj4;
					num = 4;
					break;
				}
			}
		}
	}
}
