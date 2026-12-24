namespace VGame.YIUI.PlotRecapPopup
{
	public sealed class PlotInfoPopUpView : PlotInfoPopUpViewBase, IYIUIOpen<PersonalStoryDisplayData, PlotInfoPopUpViewBase.ETwomodes>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d8:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlotInfoPopUpView <>4__this;

			public PersonalStoryDisplayData data;

			public ETwomodes mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotInfoPopUpView plotInfoPopUpView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						default:
							((PlotInfoPopUpView)(plotInfoPopUpView)).SetData((PersonalStoryDisplayData)(data), (PlotInfoPopUpViewBase.ETwomodes)((int)mode));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0078;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0078:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__22 : IAsyncStateMachine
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
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b2;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b2:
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
		private struct <PlayShowTween>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotInfoPopUpView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlotInfoPopUpView plotInfoPopUpView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013c;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							plotInfoPopUpView._showStarted = (byte)(1) != 0;
							((PlotInfoPopUpView)(plotInfoPopUpView)).PlayLoopItemsShow<BranchItem, PlotTreePopUpPictureItem>((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(plotInfoPopUpView._picLoop));
							((PlotInfoPopUpView)(plotInfoPopUpView)).PlayLoopItemsShow<string, PlotInfoSummaryItem>((YIUILoopScroll<string, PlotInfoSummaryItem>)(plotInfoPopUpView._branchTextLoop));
							((PlotInfoPopUpView)(plotInfoPopUpView)).PlayLoopItemsShow<string, PlotInfoSummaryItem>((YIUILoopScroll<string, PlotInfoSummaryItem>)(plotInfoPopUpView._textOnlyLoop));
							eTTask = ((ETTask)(((UIBase)(plotInfoPopUpView)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_013c;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_013c:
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

		private PersonalStoryDisplayData _data;

		private YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem> _picLoop;

		private YIUILoopScroll<string, PlotInfoSummaryItem> _branchTextLoop;

		private YIUILoopScroll<string, PlotInfoSummaryItem> _textOnlyLoop;

		private readonly List<string> _descList = new List<string>(1) { string.Empty };

		private const int DefaultBranchIconId = 1002;

		private int _selectedBranchId = -1;

		private readonly HashSet<int> _lockedBranchIds = new HashSet<int>();

		private int _lastValidIndex = -1;

		private readonly HashSet<UIBase> _itemShowPlayed = new HashSet<UIBase>();

		private bool _showStarted;

		public int SelectedBranchId => _selectedBranchId;

		public List<int> SelectedNodeIds
		{
			get
			{
				int num = 6;
				BranchItem branchItem = default;
				object obj3 = default;
				List<BranchItem> list2 = default;
				CBranch cBranch = default;
				object obj = default;
				while (true)
				{
					object obj4;
					object obj2;
					switch (num)
					{
					case 3:
						obj4 = null;
						goto IL_0161;
					case 9:
						branchItem = (BranchItem)obj3;
						if (branchItem != null)
						{
							num = 2;
							break;
						}
						obj2 = null;
						goto IL_016e;
					case 8:
						obj4 = null;
						goto IL_0161;
					case 10:
						obj4 = list2.Find((BranchItem item) => ((item != null) ? 1 : 0) switch
						{
							0 => (byte)(0) != 0, 
							_ => ((BranchItem)(item)).BranchID == _selectedBranchId, 
						});
						goto IL_0161;
					case 1:
					{
						CBranch cBranch2 = ((TBBranch)(((Tables)(CfgManager.tables)).TBBranch)).GetOrDefault((_data.StoryId));
						if (cBranch2 == null)
						{
							cBranch = cBranch2;
							num = 8;
						}
						else
						{
							cBranch = cBranch2;
							num = 0;
						}
						break;
					}
					case 5:
						if (_selectedBranchId < ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_0045;
						}
						num = 1;
						break;
					default:
						if (_data != null)
						{
							num = 5;
							break;
						}
						goto IL_0045;
					case 2:
						obj2 = ((BranchItem)(branchItem)).NodeID;
						goto IL_016e;
					case 0:
					{
						List<BranchItem> list = ((CBranch)(cBranch)).BranchItemList;
						if (list == null)
						{
							list2 = list;
							num = 3;
						}
						else
						{
							list2 = list;
							num = 10;
						}
						break;
					}
					case 4:
						if (obj == null)
						{
							return new List<int>();
						}
						num = 7;
						break;
					case 7:
						{
							return new List<int>(((BranchItem)(branchItem)).NodeID);
						}
						IL_016e:
						obj = obj2;
						num = 4;
						break;
						IL_0161:
						obj3 = obj4;
						num = 9;
						break;
						IL_0045:
						return new List<int>();
					}
				}
			}
		}

		protected override void Initialize()
		{
			_picLoop = new YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>(((PlotInfoPopUpViewBase)(this)).u_ComBranchImage, OnRenderPicItem);
			((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).SetOnClickInfo((string)("u_EventOnclickBranch"), (YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>.OnClickItemEvent)(new YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>.OnClickItemEvent(OnClickPicItem)));
			((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).ChangeRepetitionCancel((((byte)(0))) != 0);
			_branchTextLoop = new YIUILoopScroll<string, PlotInfoSummaryItem>(((PlotInfoPopUpViewBase)(this)).u_ComBranchText, OnRenderSummaryItem);
			_textOnlyLoop = new YIUILoopScroll<string, PlotInfoSummaryItem>(((PlotInfoPopUpViewBase)(this)).u_ComTextOnly, OnRenderSummaryItem);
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
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__21))]
		public unsafe ETTask<bool> OnOpen(PersonalStoryDisplayData data, ETwomodes mode)
		{
			<OnOpen>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__22))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowTween>d__23))]
		public unsafe ETTask PlayShowTween()
		{
			<PlayShowTween>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(PersonalStoryDisplayData data, ETwomodes mode)
		{
			int num = 7;
			BranchItem branchItem = default;
			List<BranchItem> list2 = default;
			Scene scene = default;
			PlotRecapComponent plotRecapComponent2 = default;
			CBasic cBasic = default;
			int num2 = default;
			List<BranchItem> list = default;
			int num3 = default;
			object obj5 = default;
			CBranch cBranch2 = default;
			HashSet<int> hashSet = default;
			object obj8 = default;
			object obj6 = default;
			object obj4 = default;
			while (true)
			{
				object obj3;
				object obj;
				object obj7;
				object obj2;
				switch (num)
				{
				case 13:
					if (((BranchItem)(branchItem)).NodeID.Count != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0451;
				case 9:
					((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).SetDataRefresh((IList<BranchItem>)(list2));
					goto IL_00ee;
				case 12:
					obj3 = null;
					goto IL_052a;
				case 28:
				{
					PlotRecapComponent plotRecapComponent = ((Entity)(scene)).PlotRecapComp();
					if (plotRecapComponent == null)
					{
						plotRecapComponent2 = plotRecapComponent;
						num = 0;
					}
					else
					{
						plotRecapComponent2 = plotRecapComponent;
						num = 3;
					}
					continue;
				}
				case 24:
					cBasic = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((_data.StoryId));
					num = ((mode != ETwomodes.MixImgTxt) ? 11 : 23);
					continue;
				case 21:
					num = ((num2 < list.Count) ? 15 : 27);
					continue;
				case 14:
					_descList[0] = Lang.GetText((((PlotInfoPopUpView)(this)).GetTextDesId((CBasic)(cBasic))), (((byte)(0))) != 0);
					((YIUILoopScroll<string, PlotInfoSummaryItem>)(_branchTextLoop)).SetDataRefresh((IList<string>)(_descList));
					return;
				case 25:
					_selectedBranchId = ((BranchItem)(list2[num3])).BranchID;
					_lastValidIndex = num3;
					((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).SetDataRefresh((IList<BranchItem>)(list2), (num3));
					goto IL_00ee;
				case 2:
					num2 += 1;
					goto IL_0310;
				case 20:
					((HashSet<int>)(_lockedBranchIds)).Add((((BranchItem)(branchItem)).BranchID));
					goto IL_0451;
				case 3:
					obj3 = ((PlotRecapComponent)(plotRecapComponent2)).GetCachedReadNodes((_data.StoryId));
					goto IL_052a;
				case 1:
				{
					list = (List<BranchItem>)obj5;
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 12;
					}
					else
					{
						scene = clientScene;
						num = 28;
					}
					continue;
				}
				case 19:
					obj = ((CBranch)(cBranch2)).BranchItemList;
					goto IL_04c8;
				case 17:
					hashSet = (HashSet<int>)obj8;
					list2 = new List<BranchItem>();
					num3 = -1;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0310;
				case 16:
					obj7 = obj6;
					if (obj7 == null)
					{
						obj8 = obj7;
						num = 26;
						continue;
					}
					goto IL_0546;
				case 26:
					obj7 = new HashSet<int>();
					goto IL_0546;
				case 5:
					num3 = ExprUtility.Subtract((list2.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0451;
				case 0:
					obj3 = null;
					goto IL_052a;
				case 8:
					if (num3 < 0)
					{
						num = 5;
						continue;
					}
					goto IL_0451;
				case 23:
				{
					((PlotInfoPopUpViewBase)(this)).ApplyStateTwomodes((PlotInfoPopUpViewBase.ETwomodes)(0));
					CBranch cBranch = ((TBBranch)(((Tables)(CfgManager.tables)).TBBranch)).GetOrDefault((_data.StoryId));
					if (cBranch == null)
					{
						cBranch2 = cBranch;
						num = 18;
					}
					else
					{
						cBranch2 = cBranch;
						num = 19;
					}
					continue;
				}
				case 4:
					obj2 = obj4;
					if (obj2 == null)
					{
						obj5 = obj2;
						num = 6;
						continue;
					}
					goto IL_04e4;
				case 6:
					obj2 = new List<BranchItem>();
					goto IL_04e4;
				case 22:
					list2.Add(branchItem);
					num = (PlotInfoPopUpView.IsBranchRead((BranchItem)(branchItem), (HashSet<int>)(hashSet)) ? 8 : 20);
					continue;
				case 27:
					num = ((num3 < 0) ? 9 : 25);
					continue;
				case 15:
					branchItem = list[num2];
					if (branchItem != null)
					{
						num = 10;
						continue;
					}
					goto IL_0451;
				case 18:
					obj = null;
					goto IL_04c8;
				case 10:
					if (((BranchItem)(branchItem)).NodeID != null)
					{
						num = 13;
						continue;
					}
					goto IL_0451;
				case 11:
					{
						((PlotInfoPopUpViewBase)(this)).ApplyStateTwomodes((PlotInfoPopUpViewBase.ETwomodes)(1));
						_descList[0] = Lang.GetText((((PlotInfoPopUpView)(this)).GetTextDesId((CBasic)(cBasic))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((YIUILoopScroll<string, PlotInfoSummaryItem>)(_textOnlyLoop)).SetDataRefresh((IList<string>)(_descList));
						return;
					}
					IL_0310:
					num = 21;
					continue;
					IL_052a:
					obj6 = obj3;
					num = 16;
					continue;
					IL_04e4:
					obj5 = obj2;
					num = 1;
					continue;
					IL_00ee:
					num = 14;
					continue;
					IL_0546:
					obj8 = obj7;
					num = 17;
					continue;
					IL_04c8:
					obj4 = obj;
					num = 4;
					continue;
					IL_0451:
					num = 2;
					continue;
				}
				_data = data;
				_selectedBranchId = -1;
				_lastValidIndex = -1;
				((HashSet<int>)(_lockedBranchIds)).Clear();
				((HashSet<UIBase>)(_itemShowPlayed)).Clear();
				_showStarted = (byte)(0) != 0;
				((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).ClearSelect((((byte)(1))) != 0);
				if (_data != null)
				{
					num = 24;
					continue;
				}
				return;
			}
		}

		private int GetTextDesId(CBasic basic)
		{
			int num = 6;
			BranchItem branchItem = default;
			object obj = default;
			List<BranchItem> list2 = default;
			CBranch cBranch = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (_data.BranchId >= 0)
					{
						num = 5;
						break;
					}
					goto IL_0036;
				case 1:
					if (((BranchItem)(branchItem)).StoryDes > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_0036;
				case 7:
					branchItem = (BranchItem)obj;
					if (branchItem != null)
					{
						num = 1;
						break;
					}
					goto IL_0036;
				case 9:
					obj2 = null;
					goto IL_0147;
				case 3:
					return ((BranchItem)(branchItem)).StoryDes;
				case 4:
					obj2 = list2.Find((BranchItem item) => ((item != null) ? 1 : 0) switch
					{
						0 => (byte)(0) != 0, 
						_ => ((BranchItem)(item)).BranchID == _data.BranchId, 
					});
					goto IL_0147;
				case 5:
				{
					CBranch cBranch2 = ((TBBranch)(((Tables)(CfgManager.tables)).TBBranch)).GetOrDefault((_data.StoryId));
					if (cBranch2 == null)
					{
						cBranch = cBranch2;
						num = 8;
					}
					else
					{
						cBranch = cBranch2;
						num = 0;
					}
					break;
				}
				case 8:
					obj2 = null;
					goto IL_0147;
				case 0:
				{
					List<BranchItem> list = ((CBranch)(cBranch)).BranchItemList;
					if (list == null)
					{
						list2 = list;
						num = 9;
					}
					else
					{
						list2 = list;
						num = 4;
					}
					break;
				}
				case 2:
					{
						return ((CBasic)(basic)).StoryDes;
					}
					IL_0036:
					num = 2;
					break;
					IL_0147:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}

		private void PlayLoopItemsShow<TData, TItem>(YIUILoopScroll<TData, TItem> loop) where TItem : UIBase
		{
			if (loop == null)
			{
				return;
			}
			for (int i = loop.ItemStart; i < loop.ItemEnd; i += 1)
			{
				TItem itemByIndex = loop.GetItemByIndex(i, (byte)(0) != 0);
				if (itemByIndex != null && !(UnityEngine.Object)(((Transform)(itemByIndex.OwnerRectTransform)).parent) != (UnityEngine.Object)(loop.Content) && loop.GetItemIndex(itemByIndex) == i)
				{
					((PlotInfoPopUpView)(this)).TryPlayItemShow((UIBase)(itemByIndex));
				}
			}
		}

		private void TryPlayItemShow(UIBase item)
		{
						goto __obf_state_373_default;
			__obf_state_373_default:
				if (_showStarted && item != null)
				{
					goto __obf_state_373_2;
				}
				return;
			__obf_state_373_4:
				if (((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_373_1;
				}
				return;
			__obf_state_373_1:
				if (((HashSet<UIBase>)(_itemShowPlayed)).Add((UIBase)(item)))
				{
					goto __obf_state_373_5;
				}
				return;
			__obf_state_373_0:
				if (((GameObject)(item.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_373_3;
				}
				return;
			__obf_state_373_3:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_373_4;
			__obf_state_373_2:
				if ((UnityEngine.Object)(item.OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_373_0;
			__obf_state_373_5:
				((ETTask)(((UIBase)(item)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}

		private void OnRenderPicItem(int index, BranchItem data, PlotTreePopUpPictureItem item, bool select)
		{
			if (data == null)
			{
				return;
			}
			int num = 5;
			TextMeshProUGUI textMeshProUGUI2 = default;
			PlotTreePopUpPictureItem plotTreePopUpPictureItem3 = default;
			int num3 = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj2 = default;
			PlotTreePopUpPictureItem plotTreePopUpPictureItem2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				PlotTreePopUpPictureItem plotTreePopUpPictureItem;
				int num2;
				switch (num)
				{
				case 10:
					textMeshProUGUI = textMeshProUGUI2;
					text = ZString.Format((string)("ID:{0}"), (((BranchItem)(data)).Subtitle));
					goto IL_025a;
				case 0:
					((PlotTreePopUpPictureItem)(plotTreePopUpPictureItem3)).SetSelected((((byte)num3)) != 0);
					if (!flag)
					{
						num = 11;
						break;
					}
					goto IL_020f;
				default:
				{
					TextMeshProUGUI textMeshProUGUI8 = ((PlotTreePopUpPictureItemBase)(item)).u_ComTitle;
					if (((BranchItem)(data)).NodeTitle <= 0)
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 6;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI8;
						num = 7;
					}
					break;
				}
				case 4:
				{
					((TMP_Text)(textMeshProUGUI6)).text = (string)(obj2);
					TextMeshProUGUI textMeshProUGUI7 = ((PlotTreePopUpPictureItemBase)(item)).u_ComSubTitle;
					if (((BranchItem)(data)).Subtitle <= ExprUtility.Multiply((-1691519837), (0)))
					{
						textMeshProUGUI2 = textMeshProUGUI7;
						num = 10;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI7;
						num = 2;
					}
					break;
				}
				case 7:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = Lang.GetText((((BranchItem)(data)).NodeTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0232;
				case 11:
					PlotInfoPopUpView.SetBranchIconOrDefault((PlotTreePopUpPictureItem)(item), (string)(((BranchItem)(data)).Icon));
					goto IL_020f;
				case 9:
					plotTreePopUpPictureItem = plotTreePopUpPictureItem2;
					num2 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0283;
				case 6:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = ZString.Format((string)("ID:{0}"), (((BranchItem)(data)).NodeTitle));
					goto IL_0232;
				case 1:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					flag = ((HashSet<int>)(_lockedBranchIds)).Contains((((BranchItem)(data)).BranchID));
					((PlotTreePopUpPictureItem)(item)).SetLocked(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (select)
					{
						plotTreePopUpPictureItem2 = item;
						num = 9;
					}
					else
					{
						plotTreePopUpPictureItem2 = item;
						num = 3;
					}
					break;
				case 3:
					plotTreePopUpPictureItem = plotTreePopUpPictureItem2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0283;
				case 2:
					textMeshProUGUI = textMeshProUGUI2;
					text = Lang.GetText((((BranchItem)(data)).Subtitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_025a;
				case 8:
					{
						((PlotInfoPopUpView)(this)).TryPlayItemShow((UIBase)(item));
						return;
					}
					IL_020f:
					num = 8;
					break;
					IL_0283:
					num3 = num2;
					plotTreePopUpPictureItem3 = plotTreePopUpPictureItem;
					num = 0;
					break;
					IL_0232:
					obj2 = text2;
					textMeshProUGUI6 = textMeshProUGUI4;
					num = 4;
					break;
					IL_025a:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 1;
					break;
				}
			}
		}

		private static void SetBranchIconOrDefault(PlotTreePopUpPictureItem item, string icon)
		{
			int num = 5;
			cfg.common.Texture texture2 = default;
			object value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((PlotTreePopUpPictureItemBase)(item)).u_ComIcon), (string)(icon), (string)("PlotInfoPopUpView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					if (!string.IsNullOrEmpty(icon))
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_00e2;
				case 3:
					obj = ((cfg.common.Texture)(texture2)).Path;
					goto IL_00e2;
				case 6:
					obj = null;
					goto IL_00e2;
				case 2:
					num = (string.IsNullOrWhiteSpace((string)value) ? 4 : 0);
					break;
				case 1:
				{
					cfg.common.Texture texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(icon));
					if (texture == null)
					{
						texture2 = texture;
						num = 6;
					}
					else
					{
						texture2 = texture;
						num = 3;
					}
					break;
				}
				case 4:
					{
						VGame.YIUI.TextureLoader.SetTextureById((Image)(((PlotTreePopUpPictureItemBase)(item)).u_ComIcon), (1002), (string)("PlotInfoPopUpView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00e2:
					value = obj;
					num = 2;
					break;
				}
			}
		}

		private void OnClickPicItem(int index, BranchItem data, PlotTreePopUpPictureItem item, bool select)
		{
			if (data == null)
			{
				return;
			}
			int num;
			if (select)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0065;
			IL_000b:
			PlotInfoPopUpView plotInfoPopUpView2 = default;
			PlotInfoPopUpView plotInfoPopUpView = default;
			int selectedBranchId = default;
			while (true)
			{
				PlotInfoPopUpView plotInfoPopUpView3;
				int num4;
				switch (num)
				{
				case 2:
					((PlotTreePopUpPictureItem)(item)).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0);
					if (!select)
					{
						plotInfoPopUpView2 = this;
						num = 6;
					}
					else
					{
						plotInfoPopUpView2 = this;
						num = 4;
					}
					continue;
				case 1:
					_lastValidIndex = index;
					return;
				case 6:
					plotInfoPopUpView3 = plotInfoPopUpView2;
					num4 = -1;
					goto IL_0192;
				case 0:
					((YIUILoopScroll<BranchItem, PlotTreePopUpPictureItem>)(_picLoop)).OnClickItem((_lastValidIndex));
					return;
				case 4:
					plotInfoPopUpView3 = plotInfoPopUpView2;
					num4 = ((BranchItem)(data)).BranchID;
					goto IL_0192;
				case 5:
				{
					string text = Lang.GetText((300765), (((byte)(0))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((512251626));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					if (_lastValidIndex < 0)
					{
						return;
					}
					num = 0;
					continue;
				}
				case 7:
					{
						plotInfoPopUpView._selectedBranchId = selectedBranchId;
						if (select)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0192:
					selectedBranchId = num4;
					plotInfoPopUpView = plotInfoPopUpView3;
					num = 7;
					continue;
				}
				if (!((HashSet<int>)(_lockedBranchIds)).Contains((((BranchItem)(data)).BranchID)))
				{
					break;
				}
				num = 5;
			}
			goto IL_0065;
			IL_0065:
			num = 2;
			goto IL_000b;
		}

		private void OnRenderSummaryItem(int index, string text, PlotInfoSummaryItem item, bool select)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text2;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI;
					text2 = string.Empty;
					goto IL_0047;
				default:
					textMeshProUGUI2 = ((PlotInfoSummaryItemBase)(item)).u_ComText;
					text2 = text;
					if (text2 == null)
					{
						obj = text2;
						textMeshProUGUI = textMeshProUGUI2;
						num = 1;
						break;
					}
					goto IL_0047;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((PlotInfoPopUpView)(this)).TryPlayItemShow((UIBase)(item));
						return;
					}
					IL_0047:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					break;
				}
			}
		}

		private static bool IsBranchRead(BranchItem item, HashSet<int> readNodes)
		{
			switch (0)
			{
			default:
			{
				List<int>.Enumerator enumerator = ((BranchItem)(item)).NodeID.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0080:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							}
							int current = enumerator.Current;
							if (!((HashSet<int>)(readNodes)).Contains((current)))
							{
								num = 2;
								continue;
							}
							goto IL_0080;
							continue;
							end_IL_0033:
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
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}
	}
}
