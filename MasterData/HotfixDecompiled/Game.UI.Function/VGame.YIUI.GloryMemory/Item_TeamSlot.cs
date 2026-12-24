namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamSlot : Item_TeamSlotBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyTagEditAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamSlot <>4__this;

			public string text;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamSlot item_TeamSlot = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 6, 
						0 => 7, 
						2 => 16, 
						_ => 21, 
					};
					ETTask eTTask = default;
					int editingTagIndex = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							((ETTask)(eTTask)).GetResult();
							TraceRt.ViewEnter((81798577));
							UIHelper.SmallPopupTips((string)("网络异常，标签保存失败"), (Action<bool>)(null), (System.Action)(null));
							TraceRt.ViewExit();
							Log.LogWarning((string)("[GloryMemory][Tag] 主界面槽位编辑标签请求失败，已回滚: teamId={0} slotId={1}"), (item_TeamSlot._teamId), (item_TeamSlot._slotId));
							goto IL_00ff;
						case 1:
							if (editingTagIndex < item_TeamSlot._currentTagList.Count)
							{
								num2 = 11;
								continue;
							}
							goto IL_04e4;
						case 3:
							if (editingTagIndex >= 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_04e4;
						case 15:
							((ETTask)(eTTask)).GetResult();
							item_TeamSlot._tagRequestInFlight = (byte)(1) != 0;
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).NetworkComp())).RequestGloryMemorySlotEditTags((item_TeamSlot._teamId), (item_TeamSlot._slotId), (IList<string>)(item_TeamSlot._currentTagList)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01e9;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0438;
						case 2:
							item_TeamSlot._tagBackupList.Clear();
							item_TeamSlot._tagBackupList.AddRange(item_TeamSlot._currentTagList);
							editingTagIndex = item_TeamSlot._editingTagIndex;
							num2 = (string.IsNullOrEmpty(text) ? 5 : 3);
							continue;
						case 11:
							item_TeamSlot._currentTagList[editingTagIndex] = text;
							goto IL_0316;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_033a;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e9;
						case 5:
							if (editingTagIndex >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 19;
								continue;
							}
							goto IL_0316;
						case 12:
							if (item_TeamSlot._currentTagList.Count < (1))
							{
								num2 = 10;
								continue;
							}
							goto IL_0316;
						case 10:
							item_TeamSlot._currentTagList.Add(text);
							goto IL_0316;
						case 14:
							eTTask = ((ETTask)(((Item_TeamSlot)(item_TeamSlot)).RefreshTagListAsync((List<string>)(item_TeamSlot._currentTagList)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0438;
						case 8:
							item_TeamSlot._currentTagList.Clear();
							item_TeamSlot._currentTagList.AddRange(item_TeamSlot._tagBackupList);
							eTTask = ((ETTask)(((Item_TeamSlot)(item_TeamSlot)).RefreshTagListAsync((List<string>)(item_TeamSlot._currentTagList)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_033a;
						default:
							if (item_TeamSlot._currentTagList == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 19:
							if (editingTagIndex < item_TeamSlot._currentTagList.Count)
							{
								num2 = 18;
								continue;
							}
							goto IL_0316;
						case 9:
						{
							bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
							item_TeamSlot._tagRequestInFlight = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (!flag)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ff;
						}
						case 18:
							item_TeamSlot._currentTagList.RemoveAt(editingTagIndex);
							goto IL_0316;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							{
								((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).SyncSlotTagList((item_TeamSlot._teamId), (item_TeamSlot._slotId), (IReadOnlyList<string>)(item_TeamSlot._currentTagList));
								break;
							}
							IL_0438:
							num2 = 15;
							continue;
							IL_04e4:
							num2 = 12;
							continue;
							IL_01e9:
							num2 = 9;
							continue;
							IL_033a:
							num2 = 17;
							continue;
							IL_0316:
							num2 = 14;
							continue;
							IL_00ff:
							num2 = 20;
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
		private struct <PlayDropAreaShowAsync>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamSlot <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamSlot item_TeamSlot = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(item_TeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Droppable_Ban_Show"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ce;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (version != item_TeamSlot._dragAnimVersion)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							{
								((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(item_TeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Droppable_Ban_Loop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
								break;
							}
							IL_00ce:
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
		private struct <PlayHintHideAsync>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamSlot <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamSlot item_TeamSlot = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							item_TeamSlot._animTasks.Clear();
							item_TeamSlot._animTasks.Add(((UIAnimationAdapter)(((Item_TeamSlotBase)(item_TeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Hint_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (delayFrame), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
							item_TeamSlot._animTasks.Add(((UIBase)(((Item_TeamSlotBase)(item_TeamSlot)).u_UIItem_TeamRating_1)).PlayByAnimEventHide());
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(item_TeamSlot._animTasks)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a4:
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
		private struct <PlayHintShowAsync>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamSlot <>4__this;

			public int delayFrame;

			public bool isInitHide;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamSlot item_TeamSlot = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					ETTask eTTask = default;
					int num3 = default;
					List<Item_TeamCharacter> list = default;
					int num4 = default;
					Item_TeamCharacter item_TeamCharacter = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num3 += 1;
							goto IL_0235;
						case 1:
							num2 = ((num3 >= list.Count) ? 0 : 7);
							continue;
						case 8:
						{
							int num5 = delayFrame + num4 * 2;
							item_TeamSlot._animTasks.Add(((Item_TeamCharacter)(item_TeamCharacter)).PlayShowAndHintAsync((num5), ((isInitHide ? ((byte)1) : ((byte)0))) != 0));
							num4 = ExprUtility.Add((num4), (1));
							goto IL_02a4;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027b;
						default:
							item_TeamSlot._animTasks.Clear();
							item_TeamSlot._animTasks.Add(((UIAnimationAdapter)(((Item_TeamSlotBase)(item_TeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Hint_Show"), (((byte)(1))) != 0, (delayFrame), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
							item_TeamSlot._animTasks.Add(((UIBase)(((Item_TeamSlotBase)(item_TeamSlot)).u_UIItem_TeamRating_1)).PlayByAnimEventShow());
							list = ((Item_TeamSlotBase)(item_TeamSlot)).Item_TeamCharacterList;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0235;
						case 0:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(item_TeamSlot._animTasks)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_027b;
						case 7:
							item_TeamCharacter = list[num3];
							if (!((Item_TeamCharacter)(item_TeamCharacter)).IsEmpty)
							{
								num2 = 8;
								continue;
							}
							goto IL_02a4;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_027b:
							num2 = 4;
							continue;
							IL_02a4:
							num2 = 3;
							continue;
							IL_0235:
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
		private struct <RefreshTagListAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamSlot <>4__this;

			public List<string> tagList;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamSlot item_TeamSlot = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 8);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num5 = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						int num6;
						switch (num2)
						{
						case 4:
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0295;
						default:
							item_TeamSlot._currentTagList = tagList;
							item_TeamSlot._tagSlotDataList.Clear();
							num2 = ((tagList == null) ? 4 : 0);
							continue;
						case 2:
							item_TeamSlot._tagSlotDataList.Add(null);
							goto IL_0089;
						case 1:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012f;
						case 5:
							num2 = ((num5 >= num3) ? 11 : 7);
							continue;
						case 0:
							num6 = tagList.Count;
							goto IL_0295;
						case 7:
							item_TeamSlot._tagSlotDataList.Add(tagList[num5]);
							num5 += 1;
							goto IL_0289;
						case 11:
							if (num3 < ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 2;
								continue;
							}
							goto IL_0089;
						case 6:
							num3 = Mathf.Min((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0289;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<string>)(item_TeamSlot._tagSlotDataList), (PooledUIElementCollection<Item_TeamTag>)(item_TeamSlot._teamTagList), (Action<string, Item_TeamTag, int>)(new Action<string, Item_TeamTag, int>(item_TeamSlot.SetTeamTagData)), (RectTransform)(((Item_TeamSlotBase)(item_TeamSlot)).u_ComSlot_TeamTagYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_012f;
						case 9:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0089:
							num2 = 10;
							continue;
							IL_0289:
							num2 = 5;
							continue;
							IL_0295:
							num4 = num6;
							num2 = 6;
							continue;
							IL_012f:
							num2 = 9;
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

		private const int CharacterAnimIntervalFrame = 2;

		private const string AnimShow = "UI_Item_TeamSlot_Show";

		private const string AnimHintShow = "UI_Item_TeamSlot_Hint_Show";

		private const string AnimHintHide = "UI_Item_TeamSlot_Hint_Hide";

		private const string AnimDropBanShow = "UI_Item_TeamSlot_Droppable_Ban_Show";

		private const string AnimDropBanLoop = "UI_Item_TeamSlot_Droppable_Ban_Loop";

		private const string AnimDropBanHint = "UI_Item_TeamSlot_Droppable_Ban_Hint";

		private const string AnimDropBanHide = "UI_Item_TeamSlot_Droppable_Ban_Hide";

		private int _dragAnimVersion;

		private int _showPosition;

		private bool _hasSlotData;

		private bool _isLocked;

		private PooledUIElementCollection<Item_TeamTag> _teamTagList;

		private readonly List<string> _tagSlotDataList = new List<string>(1);

		private readonly List<ETTask> _animTasks = new List<ETTask>(ExprUtility.Add((2018297415), (-2018297411)));

		private List<string> _currentTagList;

		private int _editingTagIndex;

		private int _teamId;

		private int _slotId;

		private bool _tagRequestInFlight;

		private readonly List<string> _tagBackupList = new List<string>(ExprUtility.Xor((-2097817526), (-2097817525)));

		public Action<int> OnClickDetail;

		private List<RectTransform> _contentRects;

		private List<Vector3> _contentOriginalLocalPositions;

		protected override void Initialize()
		{
			_teamTagList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_TeamTag>((UIBase)(this));
			((Item_TeamSlot)(this)).BuildContentRects();
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<Item_TeamTag> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PooledUIElementCollection<Item_TeamTag>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					_teamTagList = null;
					return;
				}
				PooledUIElementCollection<Item_TeamTag> teamTagList = _teamTagList;
				if (teamTagList == null)
				{
					pooledUIElementCollection = teamTagList;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = teamTagList;
					num = 2;
				}
			}
		}

		protected override void OnEventClickDetailAction()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 0:
				{
					Action<int> onClickDetail = OnClickDetail;
					if (onClickDetail == null)
					{
						action = onClickDetail;
						num = 3;
					}
					else
					{
						action = onClickDetail;
						num = 1;
					}
					break;
				}
				default:
					if (!_hasSlotData)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					action(_showPosition);
					return;
				}
			}
		}

		protected override void OnEventClickLockedAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = YIUIL10N.GetText((300186));
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((180076102));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					num = (_isLocked ? 1 : 0);
					break;
				case 0:
					((Item_TeamSlotBase)(this)).OnEventClickDetailAction();
					return;
				}
			}
		}

		public void SetData(int teamId, int showPosition)
		{
			int num = 3;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			GloryMemoryComponent gloryMemoryComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)("teamBriefData is null"));
					return;
				case 0:
					((Item_TeamSlot)(this)).Empty((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 6:
					num = ((showPosition + ExprUtility.Xor((-2097817526), (-2097817525)) <= gloryMemoryTeamBriefData.SlotCount) ? 5 : 0);
					break;
				default:
					_teamId = teamId;
					_showPosition = showPosition;
					((Item_TeamSlotBase)(this)).ApplyStateTeamColor((Item_TeamSlotBase.ETeamColor)(GloryMemoryTeamColorHelper.GetColorState((teamId))));
					gloryMemoryComponent = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
					gloryMemoryTeamBriefData = ((GloryMemoryComponent)(gloryMemoryComponent)).GetTeamBriefDataById((teamId));
					num = ((gloryMemoryTeamBriefData == null) ? 1 : 4);
					break;
				case 4:
					((Item_TeamSlot)(this)).Empty((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Item_TeamSlot)(this)).Lock((((byte)(0))) != 0);
					((TMP_Text)(((Item_TeamSlotBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("0{0}"), (showPosition + (1))));
					num = ((ExprUtility.Add((showPosition), (1)) > gloryMemoryTeamBriefData.UnlockedSlotCount) ? 2 : 6);
					break;
				case 2:
					((Item_TeamSlot)(this)).Lock((((byte)(1))) != 0);
					return;
				case 5:
				{
					GloryMemorySlotBriefData gloryMemorySlotBriefData = ((GloryMemoryComponent)(gloryMemoryComponent)).GetSlotBriefDataByShowPosition((GloryMemoryTeamBriefData)(gloryMemoryTeamBriefData), (showPosition));
					((Item_TeamSlot)(this)).SetData((GloryMemorySlotBriefData)(gloryMemorySlotBriefData));
					return;
				}
				}
			}
		}

		public void SetData(int teamId, int showPosition, GloryMemorySlotBriefData data, bool isLocked)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_TeamSlot)(this)).Lock((((byte)(1))) != 0);
					return;
				case 0:
					((Item_TeamSlot)(this)).Lock((((byte)(0))) != 0);
					((Item_TeamSlot)(this)).SetData((GloryMemorySlotBriefData)(data));
					return;
				}
				_teamId = teamId;
				_showPosition = showPosition;
				_isLocked = isLocked;
				((Item_TeamSlotBase)(this)).ApplyStateTeamColor((Item_TeamSlotBase.ETeamColor)(GloryMemoryTeamColorHelper.GetColorState((teamId))));
				((TMP_Text)(((Item_TeamSlotBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("0{0}"), (showPosition + (1))));
				num = ((!isLocked) ? 0 : 1);
			}
		}

		public void SetDragEmpty(bool empty)
		{
			((Item_TeamSlot)(this)).Empty(((empty ? ((byte)1) : ((byte)0))) != 0);
		}

		public void PlayContentFlyIn(Vector3 sourceWorldPos, float duration, float delay = 0f)
		{
			int num = 5;
			RectTransform rectTransform2 = default;
			Transform transform = default;
			Vector3 vector2 = default;
			int num2 = default;
			RectTransform rectTransform4 = default;
			Vector3 vector4 = default;
			while (true)
			{
				RectTransform rectTransform;
				Vector3 vector;
				switch (num)
				{
				case 6:
					rectTransform = rectTransform2;
					vector = ((Transform)(transform)).InverseTransformVector((vector2));
					break;
				case 2:
					((Item_TeamSlot)(this)).StopContentFly();
					vector2 = (sourceWorldPos) - (((Transform)(OwnerRectTransform)).position);
					num2 = 0;
					goto IL_00c0;
				default:
					if (_contentRects == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
				{
					RectTransform rectTransform5 = _contentRects[num2];
					transform = ((Transform)(rectTransform5)).parent;
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						rectTransform2 = rectTransform5;
						num = 1;
					}
					else
					{
						rectTransform2 = rectTransform5;
						num = 6;
					}
					continue;
				}
				case 1:
					rectTransform = rectTransform2;
					vector = vector2;
					break;
				case 3:
				{
					RectTransform rectTransform3 = rectTransform4;
					Vector3 vector3 = vector4;
					Vector3 vector5 = _contentOriginalLocalPositions[num2];
					((Transform)(rectTransform3)).localPosition = ((vector5) + (vector3));
					((TweenerCore<Vector3, Vector3, VectorOptions>)(((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(rectTransform3)).DOLocalMove((vector5), (duration), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).SetDelay((delay)))).SetEase((Ease)(9));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c0;
				}
				case 4:
					{
						if (num2 >= _contentRects.Count)
						{
							return;
						}
						num = 0;
						continue;
					}
					IL_00c0:
					num = 4;
					continue;
				}
				vector4 = vector;
				rectTransform4 = rectTransform;
				num = 3;
			}
		}

		public void StopContentFly()
		{
			int num2 = default;
						goto __obf_state_599_default;
			__obf_state_599_0:
				{
					RectTransform rectTransform = _contentRects[num2];
					((UnityEngine.Component)(rectTransform)).DOKill((((byte)(0))) != 0);
					((Transform)(rectTransform)).localPosition = (_contentOriginalLocalPositions[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001e;
				}
			__obf_state_599_default:
				if (_contentRects == null)
				{
					return;
				}
				goto __obf_state_599_2;
			__obf_state_599_3:
				if (num2 < _contentRects.Count)
				{
					goto __obf_state_599_0;
				}
				return;
			__obf_state_599_2:
				{
					num2 = 0;
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_599_3;


		}

		public void PlayDropAreaShow()
		{
			((ETTask)(((Item_TeamSlot)(this)).PlayDropAreaShowAsync((_dragAnimVersion += 1)))).Coroutine();
		}

		public void PlayCharacterShowAndHint()
		{
		}

		public void PlayDropAreaHint()
		{
			_dragAnimVersion += 1;
			((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Droppable_Ban_Hint"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
		}

		public void PlayDropAreaLoop()
		{
			_dragAnimVersion = ExprUtility.Add((_dragAnimVersion), (1));
			((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Droppable_Ban_Loop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		public void PlayAnimShow()
		{
			((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Show"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayHintShowAsync>d__41))]
		public unsafe ETTask PlayHintShowAsync(int delayFrame = 0, bool isInitHide = false)
		{
			<PlayHintShowAsync>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.isInitHide = isInitHide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHintHideAsync>d__42))]
		public unsafe ETTask PlayHintHideAsync(int delayFrame = 0)
		{
			<PlayHintHideAsync>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StopDropArea()
		{
			_dragAnimVersion += 1;
			((ETTask)(((UIAnimationAdapter)(((Item_TeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_TeamSlot_Droppable_Ban_Hide"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
			((Item_TeamSlotBase)(this)).ApplyStateDropState((Item_TeamSlotBase.EDropState)(0));
		}

		private void BuildContentRects()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_contentOriginalLocalPositions == null)
					{
						num = 0;
						break;
					}
					goto IL_005a;
				default:
					if (_contentRects == null)
					{
						num = 3;
						break;
					}
					goto IL_0052;
				case 3:
					_contentRects = new List<RectTransform>(8);
					goto IL_0052;
				case 7:
					_contentRects.Clear();
					_contentOriginalLocalPositions.Clear();
					num2 = 0;
					goto IL_0098;
				case 6:
					num = ((num2 >= ((Item_TeamSlotBase)(this)).Item_TeamCharacterList.Count) ? 5 : 2);
					break;
				case 2:
					((Item_TeamSlot)(this)).AddContentRect((RectTransform)(((Item_TeamSlotBase)(this)).Item_TeamCharacterList[num2].OwnerRectTransform));
					num2 += 1;
					goto IL_0098;
				case 0:
					_contentOriginalLocalPositions = new List<Vector3>(8);
					goto IL_005a;
				case 5:
					{
						((Item_TeamSlot)(this)).AddContentRect((RectTransform)(((Item_TeamSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot.rectTransform));
						((Item_TeamSlot)(this)).AddContentRect((RectTransform)(((Item_TeamSlotBase)(this)).u_ComSlot_TeamTagRectTransform));
						((Item_TeamSlot)(this)).AddContentRect((RectTransform)(((Item_TeamSlotBase)(this)).u_ComBtn_DeailsRectTransform));
						return;
					}
					IL_0052:
					num = 1;
					break;
					IL_0098:
					num = 6;
					break;
					IL_005a:
					num = 7;
					break;
				}
			}
		}

		private void AddContentRect(RectTransform rt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					_contentRects.Add(rt);
					_contentOriginalLocalPositions.Add(((Transform)(rt)).localPosition);
					return;
				}
				num = 1;
			}
		}

		private void SetData(GloryMemorySlotBriefData data)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= ((Item_TeamSlotBase)(this)).Item_TeamCharacterList.Count)
					{
						return;
					}
					num = 7;
					continue;
				case 4:
					((Item_TeamSlot)(this)).Empty((((byte)(0))) != 0);
					_slotId = data.SlotId;
					_showPosition = data.ShowPosition;
					((Item_TeamRating_1)(((Item_TeamSlotBase)(this)).u_UIItem_TeamRating_1)).SetData((data.Point), (data.Grade), (data.ScriptID));
					((ETTask)(((Item_TeamSlot)(this)).RefreshTagListAsync((List<string>)(data.TagList)))).Coroutine();
					num2 = 0;
					goto IL_0110;
				case 1:
					((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).Item_TeamCharacterList[num2])).Empty();
					break;
				case 7:
					num = ((num2 >= data.MemberBriefList.Count) ? 1 : 5);
					continue;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0110;
				case 2:
					((Item_TeamSlot)(this)).Empty((((byte)(1))) != 0);
					_currentTagList = null;
					return;
				case 5:
					((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).Item_TeamCharacterList[num2])).SetData((data.MemberBriefList[num2].Vtype), ((data.MemberBriefList[num2].IsChampionColor ? ((byte)1) : ((byte)0))) != 0);
					break;
				default:
					{
						_hasSlotData = data != null;
						num = ((data != null) ? 4 : 2);
						continue;
					}
					IL_0110:
					num = 3;
					continue;
				}
				num = 6;
			}
		}

		private void Empty(bool empty)
		{
			switch ((!empty) ? 0 : 1)
			{
			case 0:
				((Item_TeamSlotBase)(this)).ApplyStateIsEmpty((Item_TeamSlotBase.EIsEmpty)(ExprUtility.Xor((-2097817526), (-2097817525))));
				return;
			}
			_hasSlotData = (byte)(0) != 0;
			((Item_TeamSlotBase)(this)).ApplyStateIsEmpty((Item_TeamSlotBase.EIsEmpty)(ExprUtility.Multiply((-1691519837), (0))));
			((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_1)).Empty();
			((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_2)).Empty();
			((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_3)).Empty();
			((Item_TeamCharacter)(((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_4)).Empty();
		}

		private void Lock(bool locked)
		{
			switch ((!locked) ? 0 : 1)
			{
			default:
				((Item_TeamSlot)(this)).Empty((((byte)(1))) != 0);
				((Item_TeamSlotBase)(this)).ApplyStateIsLocked((Item_TeamSlotBase.EIsLocked)(0));
				break;
			case 0:
				((Item_TeamSlotBase)(this)).ApplyStateIsLocked((Item_TeamSlotBase.EIsLocked)(ExprUtility.Xor((-2097817526), (-2097817525))));
				break;
			}
		}

		private void SetTeamTagData(string tag, Item_TeamTag item, int idx)
		{
			((Item_TeamTag)(item)).SetData((string)(tag), (idx), (Action<int>)(new Action<int>(OnTeamTagClicked)));
		}

		[AsyncStateMachine(typeof(<RefreshTagListAsync>d__50))]
		private unsafe ETTask RefreshTagListAsync(List<string> tagList)
		{
			<RefreshTagListAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tagList = tagList;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTeamTagClicked(int index)
		{
			int num = 2;
			int num9 = default;
			int num6 = default;
			string text2 = default;
			object obj3 = default;
			object obj2 = default;
			int num8 = default;
			while (true)
			{
				int num10;
				object obj4;
				int num4;
				switch (num)
				{
				default:
					if (_currentTagList == null)
					{
						return;
					}
					num = 8;
					break;
				case 4:
					num10 = num9;
					obj4 = null;
					goto IL_011a;
				case 9:
					num10 = num9;
					obj4 = _currentTagList[index];
					goto IL_011a;
				case 3:
				{
					int num5 = num6;
					text2 = (string)obj3;
					obj2 = ((num5 == 0) ? "新建标签" : "修改标签");
					num = 5;
					break;
				}
				case 1:
					num4 = ((index < _currentTagList.Count) ? 1 : 0);
					goto IL_00f6;
				case 0:
					_editingTagIndex = index;
					num = ((index >= 0) ? 1 : 7);
					break;
				case 6:
				{
					int num7 = num8;
					if (num7 == 0)
					{
						num9 = num7;
						num = 4;
					}
					else
					{
						num9 = num7;
						num = 9;
					}
					break;
				}
				case 8:
					if (!_tagRequestInFlight)
					{
						num = 0;
						break;
					}
					return;
				case 7:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f6;
				case 5:
					{
						object obj = obj2;
						int num2 = ExprUtility.Add((2018297415), (-2018297411));
						string text = text2;
						Action<string> action = OnTagInputConfirm;
						int num3 = 1;
						TraceRt.ViewEnter((ExprUtility.Multiply((923583319), (-757281733))));
						UIHelper.SmallPopupInput((string)(obj), (num2), (string)(text), (Action<string>)(action), (System.Action)(null), (((byte)num3)) != 0);
						TraceRt.ViewExit();
						return;
					}
					IL_011a:
					obj3 = obj4;
					num6 = num10;
					num = 3;
					break;
					IL_00f6:
					num8 = num4;
					num = 6;
					break;
				}
			}
		}

		private void OnTagInputConfirm(string text)
		{
			((ETTask)(((Item_TeamSlot)(this)).ApplyTagEditAsync((string)(text)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ApplyTagEditAsync>d__53))]
		private unsafe ETTask ApplyTagEditAsync(string text)
		{
			<ApplyTagEditAsync>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.text = text;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayDropAreaShowAsync>d__54))]
		private unsafe ETTask PlayDropAreaShowAsync(int version)
		{
			<PlayDropAreaShowAsync>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
