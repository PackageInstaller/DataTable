namespace VGame.YIUI.ReceiveRewardTips
{
	[PanelEvent]
	public sealed class ReceiveRewardTipsPanel : ReceiveRewardTipsPanelBase, IYIUIOpen<Dictionary<int, int>>, IYIUIOpen, IYIUIOpen<Dictionary<int, int>, string>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public ReceiveRewardItemData data;

			internal void <ReceiveRewardItemRenderer>b__0(Item_CommonItem_1_WithName loaded)
			{
				((Item_CommonItem_1_WithName)(loaded)).UpdateInfoAndDesc((data.RewardID), (string)(data.RewardName), (data.RewardNum));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ReceiveRewardTipsPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReceiveRewardTipsPanel receiveRewardTipsPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(receiveRewardTipsPanel)).PlayByAnimEventHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private unsafe void MoveNext()
			{
				bool flag;
				try
				{
					flag = 0 switch
					{
						_ => (byte)(1) != 0, 
					};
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
		private struct <OnOpen>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReceiveRewardTipsPanel <>4__this;

			public Dictionary<int, int> itemDict;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReceiveRewardTipsPanel receiveRewardTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((ReceiveRewardTipsPanel)(receiveRewardTipsPanel)).OpenRewards((Dictionary<int, int>)(itemDict), (string)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009f;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_009f:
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
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReceiveRewardTipsPanel <>4__this;

			public Dictionary<int, int> itemDict;

			public string title;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReceiveRewardTipsPanel receiveRewardTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						default:
							eTTask = ((ETTask<bool>)(((ReceiveRewardTipsPanel)(receiveRewardTipsPanel)).OpenRewards((Dictionary<int, int>)(itemDict), (string)(title)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fb;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fb:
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
		private struct <OpenRewards>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ReceiveRewardTipsPanel <>4__this;

			public string title;

			public Dictionary<int, int> itemDict;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ReceiveRewardTipsPanel receiveRewardTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					TextMeshProUGUI textMeshProUGUI2 = default;
					ETTask eTTask = default;
					TextMeshProUGUI textMeshProUGUI3 = default;
					object obj = default;
					while (true)
					{
						TextMeshProUGUI textMeshProUGUI;
						string text;
						switch (num2)
						{
						case 7:
							textMeshProUGUI = textMeshProUGUI2;
							text = title;
							goto IL_0231;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						default:
							if ((UnityEngine.Object)(((ReceiveRewardTipsPanelBase)(receiveRewardTipsPanel)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_00cb;
						case 0:
						{
							TextMeshProUGUI textMeshProUGUI4 = ((ReceiveRewardTipsPanelBase)(receiveRewardTipsPanel)).u_ComTxt_TitleTextMeshProUGUI;
							if (!string.IsNullOrEmpty(title))
							{
								textMeshProUGUI2 = textMeshProUGUI4;
								num2 = 7;
							}
							else
							{
								textMeshProUGUI2 = textMeshProUGUI4;
								num2 = 6;
							}
							continue;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
							goto IL_00cb;
						case 6:
							textMeshProUGUI = textMeshProUGUI2;
							text = "获得物品";
							goto IL_0231;
						case 8:
							receiveRewardTipsPanel._rewardShown = (byte)(0) != 0;
							receiveRewardTipsPanel.rewardItemDatas = ((ReceiveRewardTipsPanel)(receiveRewardTipsPanel)).BuildRewardItemDataListFromConfig((Dictionary<int, int>)(itemDict));
							((ReceiveRewardTipsPanel)(receiveRewardTipsPanel)).ApplyContentCentering((receiveRewardTipsPanel.rewardItemDatas.Count), (((byte)(0))) != 0);
							((YIUILoopScroll<ReceiveRewardItemData, Item_WithScale>)(receiveRewardTipsPanel.m_ReceiveRewardTipsUI)).SetDataRefresh((IList<ReceiveRewardItemData>)(receiveRewardTipsPanel.rewardItemDatas));
							((ReceiveRewardTipsPanel)(receiveRewardTipsPanel)).ApplyContentCentering((receiveRewardTipsPanel.rewardItemDatas.Count), (((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0134;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0134:
							num2 = 5;
							continue;
							IL_0231:
							obj = text;
							textMeshProUGUI3 = textMeshProUGUI;
							num2 = 3;
							continue;
							IL_00cb:
							num2 = 8;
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

		private List<ReceiveRewardItemData> rewardItemDatas;

		private YIUILoopScroll<ReceiveRewardItemData, Item_WithScale> m_ReceiveRewardTipsUI;

		private GridLayoutGroup _contentLayoutGroup;

		private bool _cellSizeSynced;

		private float _maxViewportHeight;

		private RectOffset _defaultPadding;

		private float _defaultScrollSensitivity;

		private const float ItemScale = 1.5f;

		private const string ItemMotionName = "ReceiveRewardTipsPanel_ItemMotion";

		private const string DefaultTitle = "获得物品";

		private bool _rewardShown;

		public override bool PlaySoundOnOpenTween => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((ReceiveRewardTipsPanelBase)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_WithScale.prefab");
			lstRes.Add("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_WithName.prefab");
		}

		private ReceiveRewardItemData BuildRewardItemDataFromConfig(int itemId, int itemCount)
		{
			int num = 1;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)(ZString.Format((string)("物品配置不存在: itemId={0}"), (itemId))));
					return null;
				default:
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((itemId));
					num = ((cItemConf == null) ? 2 : 0);
					break;
				case 0:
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
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								KeyValuePair<int, int> current = enumerator.Current;
								receiveRewardItemData = ((ReceiveRewardTipsPanel)(this)).BuildRewardItemDataFromConfig((current.Key), (current.Value));
								if (receiveRewardItemData != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							case 2:
								list.Add(receiveRewardItemData);
								break;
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

		protected unsafe override void Initialize()
		{
			RectTransform rectTransform = default;
			RectTransform rectTransform2 = default;
						goto __obf_state_302_default;
			__obf_state_302_2:
				{
					RectOffset rectOffset = ((LayoutGroup)(_contentLayoutGroup)).padding;
					_defaultPadding = new RectOffset(((RectOffset)(rectOffset)).left, ((RectOffset)(rectOffset)).right, ((RectOffset)(rectOffset)).top, ((RectOffset)(rectOffset)).bottom);
					goto IL_008b;
				}
			__obf_state_302_5:
				_contentLayoutGroup = ((UnityEngine.Component)(rectTransform)).GetComponent<GridLayoutGroup>();
				goto IL_0172;
			__obf_state_302_3:
				if ((UnityEngine.Object)(_contentLayoutGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_302_2;
				}
				goto IL_008b;
			__obf_state_302_6:
				rectTransform2 = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).viewport;
				if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_302_4;
				}
				goto IL_017e;
			__obf_state_302_4:
				{
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					_maxViewportHeight = ((Rect*)((nint)(&rect)))->height;
					goto IL_017e;
				}
			__obf_state_302_default:
				m_ReceiveRewardTipsUI = new YIUILoopScroll<ReceiveRewardItemData, Item_WithScale>(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect, ReceiveRewardItemRenderer);
				rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).content;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_302_5;
				}
				goto IL_0172;
			__obf_state_302_0:
				{
					_defaultScrollSensitivity = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).scrollSensitivity;
					return;
				}
			IL_0172:
				goto __obf_state_302_6;
			IL_017e:
				goto __obf_state_302_3;
			IL_008b:
				goto __obf_state_302_0;


		}

		protected override void OnEnable()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((524316726));
			YIUI_Popup_EXPTipsComponent yIUI_Popup_EXPTipsComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_Popup_EXPTipsComponent>();
			TraceRt.ViewExit();
			((BindableProperty<bool>)(yIUI_Popup_EXPTipsComponent.eventPenetration)).Value = (((byte)(0))) != 0;
		}

		protected override void OnDisable()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((132560546));
			YIUI_Popup_EXPTipsComponent yIUI_Popup_EXPTipsComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_Popup_EXPTipsComponent>();
			TraceRt.ViewExit();
			((BindableProperty<bool>)(yIUI_Popup_EXPTipsComponent.eventPenetration)).Value = (((byte)(1))) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventBtn_CloseAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
		}

		private void ReceiveRewardItemRenderer(int index, ReceiveRewardItemData data, Item_WithScale item, bool select)
		{
			int num = 5;
			<>c__DisplayClass21_0 obj = default;
			Item_CommonItem_1_WithName item_CommonItem_1_WithName = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!_cellSizeSynced)
					{
						num = 2;
						break;
					}
					goto IL_0035;
				case 3:
					((Item_WithScale)(item)).LoadOrigin((string)("VGameUI/Common/Prefabs/Item/Item_CommonItem_1_WithName.prefab"), (-1719887780), (Action<Item_CommonItem_1_WithName>)(new Action<Item_CommonItem_1_WithName>(obj.<ReceiveRewardItemRenderer>b__0)));
					goto IL_002d;
				case 6:
					((Item_CommonItem_1_WithName)(item_CommonItem_1_WithName)).UpdateInfoAndDesc((obj.data.RewardID), (string)(obj.data.RewardName), (obj.data.RewardNum));
					goto IL_002d;
				case 2:
					if ((UnityEngine.Object)(_contentLayoutGroup) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0035;
				default:
					obj = new <>c__DisplayClass21_0();
					obj.data = data;
					item_CommonItem_1_WithName = ((Item_WithScale)(item)).Origin as Item_CommonItem_1_WithName;
					num = ((item_CommonItem_1_WithName != null) ? 6 : 3);
					break;
				case 0:
					((GridLayoutGroup)(_contentLayoutGroup)).cellSize = (((RectTransform)(item.OwnerRectTransform)).sizeDelta);
					_cellSizeSynced = (byte)(1) != 0;
					goto IL_0035;
				case 4:
					{
						((ReceiveRewardTipsPanel)(this)).EnsureItemMotion((Item_WithScale)(item));
						return;
					}
					IL_002d:
					num = 1;
					break;
					IL_0035:
					num = 4;
					break;
				}
			}
		}

		private void EnsureItemMotion(Item_WithScale item)
		{
			object obj = item?.OwnerRectTransform;
			int num = 8;
			int num2 = default;
			Transform transform5 = default;
			RectTransform ownerRectTransform = default;
			Transform transform3 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			bool flag = default;
			RectTransform rectTransform = default;
			GameObject gameObject = default;
			Transform transform = default;
			Transform transform2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b7;
				case 3:
					transform5 = ((Transform)(ownerRectTransform)).GetChild((num2));
					if (!(UnityEngine.Object)(transform5) == (UnityEngine.Object)(transform3))
					{
						num = 0;
						break;
					}
					goto IL_0354;
				default:
					if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 14:
					uIAnimationAdapter = ((UnityEngine.Component)(transform3)).GetComponent<UIAnimationAdapter>();
					if ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_0360;
				case 2:
					((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					((Transform)(rectTransform)).localScale = (Vector3.one);
					goto IL_023e;
				case 5:
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 14);
					break;
				case 6:
					if (_rewardShown)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(ReceiveRewardTipsPanelBase.ReceiveRewardTipsPanel_ItemMotion));
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 0:
					((Transform)(transform5)).SetParent((Transform)(transform), (((byte)(0))) != 0);
					goto IL_0354;
				case 1:
				{
					Transform transform4 = ((Transform)(transform3)).Find((string)("VX_Content"));
					transform2 = ((!(UnityEngine.Object)(transform4) != (UnityEngine.Object)(null)) ? transform3 : transform4);
					num = 9;
					break;
				}
				case 4:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
					return;
				case 10:
					ownerRectTransform = item.OwnerRectTransform;
					transform3 = ((Transform)(ownerRectTransform)).Find((string)("ReceiveRewardTipsPanel_ItemMotion"));
					flag = (UnityEngine.Object)(transform3) == (UnityEngine.Object)(null);
					if (flag)
					{
						num = 7;
						break;
					}
					goto IL_023e;
				case 12:
				{
					UIAnimationAdapter[] array = new UIAnimationAdapter[1];
					array[0] = uIAnimationAdapter;
					((UIBase)(this)).AddExtraAnimAdapter((array));
					goto IL_0360;
				}
				case 13:
					((UnityEngine.Object)(gameObject)).name = (string)("ReceiveRewardTipsPanel_ItemMotion");
					transform3 = ((GameObject)(gameObject)).transform;
					((Transform)(transform3)).SetParent((Transform)(ownerRectTransform), (((byte)(0))) != 0);
					rectTransform = transform3 as RectTransform;
					if ((object)rectTransform != null)
					{
						num = 2;
						break;
					}
					goto IL_023e;
				case 9:
					{
						transform = transform2;
						num2 = ((Transform)(ownerRectTransform)).childCount - (1);
						goto IL_01b7;
					}
					IL_023e:
					num = 1;
					break;
					IL_01b7:
					num = 5;
					break;
					IL_0354:
					num = 11;
					break;
					IL_0360:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__23))]
		public unsafe ETTask<bool> OnOpen(Dictionary<int, int> itemDict)
		{
			<OnOpen>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.itemDict = itemDict;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		public unsafe ETTask<bool> OnOpen(Dictionary<int, int> itemDict, string title)
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.itemDict = itemDict;
			obj.title = title;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenRewards>d__25))]
		private unsafe ETTask<bool> OpenRewards(Dictionary<int, int> itemDict, string title)
		{
			<OpenRewards>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.itemDict = itemDict;
			obj.title = title;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30044), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30039), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private unsafe void ApplyContentCentering(int itemCount, bool itemsRefreshed)
		{
			int num = 11;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect3 = default;
			float num8 = default;
			RectTransform rectTransform = default;
			bool flag = default;
			float num5 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			float num2 = default;
			while (true)
			{
				UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect2;
				float num6;
				float num9;
				switch (num)
				{
				case 9:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num6 = _defaultScrollSensitivity;
					goto IL_03db;
				case 6:
				{
					float num7 = num8;
					((RectTransform)(rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (num7));
					((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect.canDrag = ((itemsRefreshed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | flag;
					((Graphic)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupImage)).raycastTarget = (((((itemsRefreshed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | flag) ? ((byte)1) : ((byte)0))) != 0;
					UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect4 = ((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect;
					if (ExprUtility.Or((((itemsRefreshed ? 1 : 0) == 0) ? 1 : 0), (flag ? 1 : 0)) == 0)
					{
						loopVerticalScrollRect3 = loopVerticalScrollRect4;
						num = 0;
					}
					else
					{
						loopVerticalScrollRect3 = loopVerticalScrollRect4;
						num = 9;
					}
					break;
				}
				case 3:
					num = ((itemCount > 0) ? 2 : 7);
					break;
				case 7:
					if (_defaultPadding != null)
					{
						num = 12;
						break;
					}
					goto IL_0152;
				case 12:
					((LayoutGroup)(_contentLayoutGroup)).padding = (RectOffset)(new RectOffset(((RectOffset)(_defaultPadding)).left, ((RectOffset)(_defaultPadding)).right, ((RectOffset)(_defaultPadding)).top, ((RectOffset)(_defaultPadding)).bottom));
					goto IL_0152;
				case 10:
					if (_maxViewportHeight > 1913848805)
					{
						num = 8;
						break;
					}
					goto IL_012d;
				case 2:
				{
					int num10 = ((GridLayoutGroup)(_contentLayoutGroup)).constraintCount;
					int num11 = Mathf.Min((itemCount), (num10));
					int num12 = Mathf.CeilToInt((ExprUtility.Divide((itemCount), (num10))));
					Vector2 vector = ((GridLayoutGroup)(_contentLayoutGroup)).cellSize;
					Vector2 vector2 = ((GridLayoutGroup)(_contentLayoutGroup)).spacing;
					num5 = ExprUtility.Add(((float)num11 * vector.x), ((float)(num11 - ExprUtility.Xor((-2097817526), (-2097817525))) * vector2.x));
					float num13 = (float)num12 * vector.y + ExprUtility.Multiply((num12 - (1)), (vector2.y));
					flag = num13 > _maxViewportHeight;
					if (!itemsRefreshed || flag)
					{
						num = 13;
						break;
					}
					num9 = num13;
					goto IL_03b1;
				}
				case 13:
					num9 = _maxViewportHeight;
					goto IL_03b1;
				case 4:
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num6 = 1913848805;
					goto IL_03db;
				case 1:
					((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect.canDrag = (byte)(1) != 0;
					((Graphic)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupImage)).raycastTarget = (((byte)(1))) != 0;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).scrollSensitivity = (_defaultScrollSensitivity);
					return;
				default:
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ReceiveRewardTipsPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect)).viewport;
					if (!(UnityEngine.Object)(_contentLayoutGroup) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 8:
					((RectTransform)(rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (_maxViewportHeight));
					goto IL_012d;
				case 5:
					{
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).scrollSensitivity = (num2);
						int num3 = 0;
						Rect rect = ((RectTransform)(rectTransform)).rect;
						int num4 = Mathf.Max((num3), (Mathf.RoundToInt((ExprUtility.Divide((((Rect*)((nint)(&rect)))->width - num5), (-1492999995))))));
						RectOffset rectOffset = ((LayoutGroup)(_contentLayoutGroup)).padding;
						((RectOffset)(rectOffset)).left = (num4);
						((RectOffset)(rectOffset)).right = (num4);
						((RectOffset)(rectOffset)).top = (0);
						((RectOffset)(rectOffset)).bottom = (0);
						((LayoutGroup)(_contentLayoutGroup)).padding = (RectOffset)(rectOffset);
						return;
					}
					IL_03b1:
					num8 = num9;
					num = 6;
					break;
					IL_0152:
					num = 10;
					break;
					IL_03db:
					num2 = num6;
					loopVerticalScrollRect = loopVerticalScrollRect2;
					num = 5;
					break;
					IL_012d:
					num = 1;
					break;
				}
			}
		}

		protected override void OnOpenTweenEnd()
		{
			((BasePanel)(this)).OnOpenTweenEnd();
			_rewardShown = (byte)(1) != 0;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__30))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
