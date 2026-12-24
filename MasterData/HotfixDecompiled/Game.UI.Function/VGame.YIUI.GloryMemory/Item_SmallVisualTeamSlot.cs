namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_SmallVisualTeamSlot : Item_SmallVisualTeamSlotBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayDropAreaShowAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SmallVisualTeamSlot <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Droppable_Ban_Show"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0098;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (version == item_SmallVisualTeamSlot._dropAreaAnimVersion)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							{
								((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Droppable_Ban_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0098:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHintHideAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SmallVisualTeamSlot <>4__this;

			public int delayFrame;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						default:
							item_SmallVisualTeamSlot._animTasks.Clear();
							item_SmallVisualTeamSlot._animTasks.Add(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Hint_Hide"), (((byte)(1))) != 0, (delayFrame), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
							item_SmallVisualTeamSlot._animTasks.Add(((UIBase)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_UIItem_TeamRating_2)).PlayByAnimEventHide());
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(item_SmallVisualTeamSlot._animTasks)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b6;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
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
		private struct <PlayHintShowAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_SmallVisualTeamSlot <>4__this;

			public int delayFrame;

			public bool isInitHide;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 0);
					ETTask eTTask = default;
					int num3 = default;
					Item_SmallVisualTeamCharacter item_SmallVisualTeamCharacter = default;
					int num4 = default;
					List<Item_SmallVisualTeamCharacter> list = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a3;
						case 2:
						{
							int num5 = ExprUtility.Add((delayFrame), (num3 * 2));
							item_SmallVisualTeamSlot._animTasks.Add(((Item_SmallVisualTeamCharacter)(item_SmallVisualTeamCharacter)).PlayShowAndHintAsync((num5), ((isInitHide ? ((byte)1) : ((byte)0))) != 0));
							num3 = ExprUtility.Add((num3), (1));
							goto IL_01bb;
						}
						case 5:
							num4 += 1;
							goto IL_01af;
						case 6:
							num2 = ((num4 < list.Count) ? 4 : 1);
							continue;
						case 1:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(item_SmallVisualTeamSlot._animTasks)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01a3;
						case 4:
							item_SmallVisualTeamCharacter = list[num4];
							if (!((Item_SmallVisualTeamCharacter)(item_SmallVisualTeamCharacter)).IsEmpty)
							{
								num2 = 2;
								continue;
							}
							goto IL_01bb;
						default:
							item_SmallVisualTeamSlot._animTasks.Clear();
							item_SmallVisualTeamSlot._animTasks.Add(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Hint_Show"), (((byte)(1))) != 0, (delayFrame), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
							item_SmallVisualTeamSlot._animTasks.Add(((UIBase)(((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).u_UIItem_TeamRating_2)).PlayByAnimEventShow());
							list = ((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).Item_SmallVisualTeamCharacterList;
							num3 = 0;
							num4 = 0;
							goto IL_01af;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01bb:
							num2 = 5;
							continue;
							IL_01a3:
							num2 = 3;
							continue;
							IL_01af:
							num2 = 6;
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

		private const string AnimHintShow = "UI_Item_SmallVisualTeamSlot_Hint_Show";

		private const string AnimHintHide = "UI_Item_SmallVisualTeamSlot_Hint_Hide";

		private const string AnimDropAreaShow = "UI_Item_SmallVisualTeamSlot_Droppable_Ban_Show";

		private const string AnimDropAreaLoop = "UI_Item_SmallVisualTeamSlot_Droppable_Ban_Loop";

		private const string AnimDropAreaHint = "UI_Item_SmallVisualTeamSlot_Droppable_Ban_Hint";

		private const string AnimDropAreaHide = "UI_Item_SmallVisualTeamSlot_Droppable_Ban_Hide";

		private const int CharacterAnimIntervalFrame = 2;

		private int _dropAreaAnimVersion;

		private readonly List<ETTask> _animTasks = new List<ETTask>(4);

		private int _showPosition;

		private bool _hasSlotData;

		private int _teamId;

		private bool _isRedPointActive;

		public Action<int> OnClickDetail;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
			System.Action action = OnTempTeamRedPointChanged;
			int[] array = new int[1];
			array[0] = 24;
			((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
		}

		protected override void OnDisable()
		{
			((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnTempTeamRedPointChanged)));
		}

		protected override void OnDestroy()
		{
		}

		public void PlayDropAreaShow()
		{
			((ETTask)(((Item_SmallVisualTeamSlot)(this)).PlayDropAreaShowAsync((_dropAreaAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayDropAreaShowAsync>d__20))]
		private unsafe ETTask PlayDropAreaShowAsync(int version)
		{
			<PlayDropAreaShowAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayDropAreaHint()
		{
			_dropAreaAnimVersion += 1;
			((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Droppable_Ban_Hint"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
		}

		public void PlayDropAreaLoop()
		{
			_dropAreaAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525));
			((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Droppable_Ban_Loop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		public void StopDropArea()
		{
			_dropAreaAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525));
			((ETTask)(((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(this)).u_ComUIAnimationAdapter)).Play((string)("UI_Item_SmallVisualTeamSlot_Droppable_Ban_Hide"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
			((Item_SmallVisualTeamSlotBase)(this)).ApplyStateDropState((Item_SmallVisualTeamSlotBase.EDropState)(0));
		}

		public void SetData(GloryMemorySlotBriefData data, int teamId = 0)
		{
			int num = 5;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot3 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = default;
			int isRedPointActive = default;
			int num2 = default;
			while (true)
			{
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot4;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot2;
				int num3;
				switch (num)
				{
				case 0:
					item_SmallVisualTeamSlot4 = item_SmallVisualTeamSlot3;
					if (teamId != 0)
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 4;
						break;
					}
					goto IL_00da;
				case 3:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num3 = 0;
					goto IL_00e7;
				default:
					_teamId = teamId;
					_hasSlotData = data != null;
					item_SmallVisualTeamSlot4 = this;
					if (data != null)
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 0;
						break;
					}
					goto IL_00da;
				case 4:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num3 = (((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).HasSys((ExprUtility.Xor((-1461353317), (-1461353341))), (teamId)) ? 1 : 0);
					goto IL_00e7;
				case 1:
					item_SmallVisualTeamSlot._isRedPointActive = (byte)isRedPointActive != 0;
					((Item_SmallVisualTeamSlot)(this)).SetRedPointActive(((_isRedPointActive ? ((byte)1) : ((byte)0))) != 0);
					if (data == null)
					{
						num = 2;
						break;
					}
					num = 5;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (num2 >= ((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList.Count)
							{
								return;
							}
							num = 4;
							break;
						case 2:
						{
							GloryMemorySlotMemberBriefData gloryMemorySlotMemberBriefData = data.MemberBriefList[num2];
							((Item_SmallVisualTeamCharacter)(((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList[num2])).SetData((gloryMemorySlotMemberBriefData.Vtype), ((gloryMemorySlotMemberBriefData.IsChampionColor ? ((byte)1) : ((byte)0))) != 0);
							goto IL_01eb;
						}
						case 1:
							num2 += 1;
							goto IL_0231;
						case 4:
							num = ((num2 < data.MemberBriefList.Count) ? 2 : 0);
							break;
						case 0:
							((Item_SmallVisualTeamCharacter)(((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList[num2])).Empty((((byte)(1))) != 0);
							goto IL_01eb;
						default:
							{
								_showPosition = data.ShowPosition;
								((Item_TeamRating_2)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_TeamRating_2)).SetData((data.Point), (data.Grade), (data.ScriptID));
								((Item_SmallVisualTeamSlotBase)(this)).ApplyStateIsEmpty((Item_SmallVisualTeamSlotBase.EIsEmpty)(ExprUtility.Xor((-2097817526), (-2097817525))));
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0231;
							}
							IL_01eb:
							num = 1;
							break;
							IL_0231:
							num = 3;
							break;
						}
					}
				case 2:
					{
						((Item_SmallVisualTeamSlotBase)(this)).ApplyStateIsEmpty((Item_SmallVisualTeamSlotBase.EIsEmpty)(0));
						List<Item_SmallVisualTeamCharacter>.Enumerator enumerator = ((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								((Item_SmallVisualTeamCharacter)(enumerator.Current)).Empty((((byte)(1))) != 0);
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
					IL_00e7:
					isRedPointActive = num3;
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num = 1;
					break;
					IL_00da:
					item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
					num = 3;
					break;
				}
			}
		}

		public void SetShowPosition(int showPosition)
		{
			_showPosition = showPosition;
			((TMP_Text)(((Item_SmallVisualTeamSlotBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("0{0}"), (showPosition + ExprUtility.Xor((-2097817526), (-2097817525)))));
		}

		public void SetDragEmpty(bool empty)
		{
			int num = 2;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot2 = default;
			int num2 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot3 = default;
			int num4 = default;
			while (true)
			{
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot;
				int num3;
				switch (num)
				{
				default:
					if (!empty)
					{
						item_SmallVisualTeamSlot2 = this;
						num = 0;
					}
					else
					{
						item_SmallVisualTeamSlot2 = this;
						num = 3;
					}
					continue;
				case 3:
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num3 = 0;
					break;
				case 0:
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num3 = 1;
					break;
				case 6:
					num2 = 0;
					goto IL_00ed;
				case 1:
					((Item_SmallVisualTeamCharacter)(((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList[num2])).Empty((((byte)(1))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ed;
				case 4:
					((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot3)).ApplyStateIsEmpty((Item_SmallVisualTeamSlotBase.EIsEmpty)(num4));
					if (empty)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					{
						if (num2 < ((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList.Count)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00ed:
					num = 5;
					continue;
				}
				num4 = num3;
				item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot;
				num = 4;
			}
		}

		public void SetRedPointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((Item_SmallVisualTeamSlotBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayHintShowAsync>d__28))]
		public unsafe ETTask PlayHintShowAsync(int delayFrame = 0, bool isInitHide = false)
		{
			<PlayHintShowAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.isInitHide = isInitHide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHintHideAsync>d__29))]
		public unsafe ETTask PlayHintHideAsync(int delayFrame = 0)
		{
			<PlayHintHideAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTempTeamRedPointChanged()
		{
			int num = 3;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot3 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = default;
			int isRedPointActive = default;
			while (true)
			{
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot2;
				int num2;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot4;
				switch (num)
				{
				case 4:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num2 = (((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).HasSys((ExprUtility.Xor((-1461353317), (-1461353341))), (_teamId)) ? 1 : 0);
					goto IL_00a8;
				case 2:
					item_SmallVisualTeamSlot4 = item_SmallVisualTeamSlot3;
					if (_teamId != 0)
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 4;
						break;
					}
					goto IL_009c;
				default:
					item_SmallVisualTeamSlot4 = this;
					if (_hasSlotData)
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 2;
						break;
					}
					goto IL_009c;
				case 1:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num2 = 0;
					goto IL_00a8;
				case 0:
					{
						item_SmallVisualTeamSlot._isRedPointActive = (byte)isRedPointActive != 0;
						((Item_SmallVisualTeamSlot)(this)).SetRedPointActive(((_isRedPointActive ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00a8:
					isRedPointActive = num2;
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num = 0;
					break;
					IL_009c:
					item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
					num = 1;
					break;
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
				case 0:
					if (_teamId != 0)
					{
						num = 5;
						break;
					}
					goto IL_005b;
				case 3:
					if (_isRedPointActive)
					{
						num = 0;
						break;
					}
					goto IL_005b;
				default:
					if (!_hasSlotData)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					return;
				case 5:
				{
					_isRedPointActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Item_SmallVisualTeamSlot)(this)).SetRedPointActive((((byte)(0))) != 0);
					Scene clientScene = YIUIComponent.ClientScene;
					List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (ExprUtility.Xor((-1461353317), (-1461353341)));
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((_teamId));
					list.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
					goto IL_005b;
				}
				case 6:
				{
					Action<int> onClickDetail = OnClickDetail;
					if (onClickDetail == null)
					{
						action = onClickDetail;
						num = 4;
					}
					else
					{
						action = onClickDetail;
						num = 1;
					}
					break;
				}
				case 1:
					{
						action(_showPosition);
						return;
					}
					IL_005b:
					num = 6;
					break;
				}
			}
		}
	}
}
