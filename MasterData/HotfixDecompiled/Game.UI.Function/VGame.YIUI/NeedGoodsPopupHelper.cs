namespace VGame.YIUI
{
	public static class NeedGoodsPopupHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public List<NeedGoodsItemData> snapshot;

			internal void <ShowNeedGoodsPopup>b__0(object ui)
			{
				int num = 0;
				NeedGoodsPopUpContent needGoodsPopUpContent = default;
				while (true)
				{
					switch (num)
					{
					default:
						needGoodsPopUpContent = ui as NeedGoodsPopUpContent;
						if (needGoodsPopUpContent != null)
						{
							break;
						}
						return;
					case 1:
						((ETTask)(NeedGoodsPopupHelper.SetupContentAsync((NeedGoodsPopUpContent)(needGoodsPopUpContent), (List<NeedGoodsItemData>)(snapshot)))).Coroutine();
						return;
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetupContentAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NeedGoodsPopUpContent content;

			public List<NeedGoodsItemData> costs;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if ((UnityEngine.Object)(content.OwnerRectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007e;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((NeedGoodsPopUpContent)(content)).ShowAsync((List<NeedGoodsItemData>)(costs), (Action<NeedGoodsItemData, Item_CommonItem_1_Big, int>)(new Action<NeedGoodsItemData, Item_CommonItem_1_Big, int>(SetItemData))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_007e;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (content != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 3:
							{
								((NeedGoodsPopUpContent)(content)).ApplyPopupSpacing((0x23965891 ^ 597055631), (433108124), (454113491));
								break;
							}
							IL_007e:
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

		private const int DefaultMidPaddingTop = 30;

		private const float DefaultItemGap = 22f;

		private const float DefaultContentOffsetY = 4f;

		public static void ShowNeedGoodsPopup(string content, IReadOnlyList<NeedGoodsItemData> costs, Func<MessageBoxStyle, Func<ETTask>, ETTask> callback, string title = "提示", string okLabel = "确 认", string cancelLabel = "取 消", CommonPopupState popupState = CommonPopupState.MiddlePopup)
		{
			<>c__DisplayClass3_0 obj = default;
						goto __obf_state_10_default;
			__obf_state_10_default:
				obj = new <>c__DisplayClass3_0();
				if (costs == null)
				{
					return;
				}
				goto __obf_state_10_0;
			__obf_state_10_0:
				if (costs.Count == 0)
				{
					return;
				}
				goto __obf_state_10_1;
			__obf_state_10_1:
				obj.snapshot = new List<NeedGoodsItemData>(costs);
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(new PopupData
				{
					PopupState = popupState,
					Title = title,
					ContentText = content,
					Style = (MessageBoxStyle)3,
					OkLabel = okLabel,
					CancelLabel = cancelLabel,
					UIType = typeof(NeedGoodsPopUpContent),
					ContentPrefabPath = "VGameUI/Common/Prefabs/NeedGoodsPopUpContent.prefab",
					SetupUIAction = obj.<ShowNeedGoodsPopup>b__0,
					Callback = callback
				}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<SetupContentAsync>d__4))]
		private unsafe static ETTask SetupContentAsync(NeedGoodsPopUpContent content, List<NeedGoodsItemData> costs)
		{
			<SetupContentAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.content = content;
			obj.costs = costs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetItemData(NeedGoodsItemData data, Item_CommonItem_1_Big item, int idx)
		{
			((Item_CommonItem_1_Big)(item)).SetData((data.ItemId), (data.NeedCount));
		}
	}
}
