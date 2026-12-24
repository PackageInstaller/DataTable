namespace VGame.YIUI.MyIdolTotal
{
	[PanelEvent]
	public sealed class MyIdolTotalPanel : MyIdolTotalPanelBase, IYIUIOpen<Dictionary<int, int>>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0088;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0088:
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
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolTotalPanel <>4__this;

			public Dictionary<int, int> reward;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolTotalPanel myIdolTotalPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0135;
						case 5:
							((ETTask)(eTTask)).GetResult();
							myIdolTotalPanel._reward = reward;
							if (myIdolTotalPanel._myIdolComponent != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0141;
						case 4:
							myIdolTotalPanel._myIdolRunningComponent = ((MyIdolComponent)(myIdolTotalPanel._myIdolComponent)).RunningComp();
							goto IL_0141;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((TMP_Text)(((MyIdolTotalPanelBase)(myIdolTotalPanel)).u_ComTXt_NumTextMeshProUGUI)).text = (string)(((MyIdolRunningComponent)(myIdolTotalPanel._myIdolRunningComponent)).GetTotalSupportLetterCount().ToString());
								((MyIdolTotalPanel)(myIdolTotalPanel)).ShowReward();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0141:
							num2 = 2;
							continue;
							IL_0135:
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

		private MyIdolComponent _myIdolComponent;

		private MyIdolRunningComponent _myIdolRunningComponent;

		private Dictionary<int, int> _reward;

		private YIUILoopScroll<ReceiveRewardItemData, Item_CommonItem_2_Big> _loopScrollAward;

		private List<ReceiveRewardItemData> rewardItemDatas;

		protected override void Initialize()
		{
			_myIdolComponent = ((Entity)(YIUIComponent.Instance)).MyIdolComp();
			_loopScrollAward = new YIUILoopScroll<ReceiveRewardItemData, Item_CommonItem_2_Big>(((MyIdolTotalPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, AwardItemRenderer);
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

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(Dictionary<int, int> reward)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.reward = reward;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private ReceiveRewardItemData BuildRewardItemDataFromConfig(int itemId, int itemCount)
		{
			int num = 2;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)(ZString.Format((string)("物品配置不存在: itemId={0}"), (itemId))));
					return null;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					num = ((cItemConf == null) ? 0 : 1);
					break;
				case 1:
					return new ReceiveRewardItemData
					{
						RewardID = ((CItemConf)(cItemConf)).Id,
						RewardName = ((CItemConf)(cItemConf)).Name,
						RewardDesc = ((CItemConf)(cItemConf)).Desc,
						RewardType = ((CItemConf)(cItemConf)).Type,
						RewardNum = itemCount,
						RewardIconName = ((CItemConf)(cItemConf)).ItemIconName,
						RewardQualityType = ((CItemConf)(cItemConf)).Quality
					};
				}
			}
		}

		private List<ReceiveRewardItemData> BuildRewardItemDataListFromConfig(Dictionary<int, int> itemDict)
		{
			switch (0)
			{
			default:
			{
				List<ReceiveRewardItemData> list = new List<ReceiveRewardItemData>();
				Dictionary<int, int>.Enumerator enumerator = itemDict.GetEnumerator();
				try
				{
					ReceiveRewardItemData receiveRewardItemData = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								list.Add(receiveRewardItemData);
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return list;
							default:
							{
								KeyValuePair<int, int> current = enumerator.Current;
								receiveRewardItemData = ((MyIdolTotalPanel)(this)).BuildRewardItemDataFromConfig((current.Key), (current.Value));
								if (receiveRewardItemData != null)
								{
									num = 1;
									continue;
								}
								break;
							}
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

		private void ShowReward()
		{
			rewardItemDatas = ((MyIdolTotalPanel)(this)).BuildRewardItemDataListFromConfig((Dictionary<int, int>)(_reward));
			((YIUILoopScroll<ReceiveRewardItemData, Item_CommonItem_2_Big>)(_loopScrollAward)).SetDataRefresh((IList<ReceiveRewardItemData>)(rewardItemDatas));
		}

		private void SetBgStatus(bool isReward)
		{
			((GameObject)(((UnityEngine.Component)(((MyIdolTotalPanelBase)(this)).u_ComBgRectTransform)).gameObject)).SetActive(((((isReward ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyIdolTotalPanelBase)(this)).u_ComBg_RewardRectTransform)).gameObject)).SetActive(((isReward ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyIdolTotalPanelBase)(this)).u_ComMessageInfoRectTransform)).gameObject)).SetActive(((((isReward ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyIdolTotalPanelBase)(this)).u_ComRewardTipsRectTransform)).gameObject)).SetActive(((isReward ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((MyIdolTotalPanelBase)(this)).u_ComCloseBtnRectTransform)).gameObject)).SetActive(((isReward ? ((byte)1) : ((byte)0))) != 0);
		}

		private void AwardItemRenderer(int index, ReceiveRewardItemData data, Item_CommonItem_2_Big item, bool select)
		{
			CItemConf cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((data.RewardID));
			((Item_CommonItem_2_Big)(item)).UpdateInfoAndDesc((((CItemConf)(cItemConf)).Id), (string)(((CItemConf)(cItemConf)).Name), (string)(((CItemConf)(cItemConf)).ItemIconName), (data.RewardNum), (string)(((CItemConf)(cItemConf)).Desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (Action<int>)(null));
		}
	}
}
