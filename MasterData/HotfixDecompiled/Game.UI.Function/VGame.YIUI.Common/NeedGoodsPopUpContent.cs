namespace VGame.YIUI.Common
{
	public sealed class NeedGoodsPopUpContent : NeedGoodsPopUpContentBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowAsync>d__6<Data> : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<Data> datas;

			public NeedGoodsPopUpContent <>4__this;

			public Action<Data, Item_CommonItem_1_Big, int> setDataAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				NeedGoodsPopUpContent needGoodsPopUpContent = <>4__this;
				try
				{
					ETTask<YIUIAsyncMatchResult> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<YIUIAsyncMatchResult>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00d2;
					}
					if (datas != null && datas.Count > ExprUtility.Multiply((-1691519837), (0)) && needGoodsPopUpContent.m_Items != null)
					{
						awaiter = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync(datas, needGoodsPopUpContent.m_Items, setDataAction, needGoodsPopUpContent.OwnerRectTransform))).GetAwaiter();
						if (!((ETTask<YIUIAsyncMatchResult>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d2;
					}
					goto end_IL_000e;
					IL_00d2:
					((ETTask<YIUIAsyncMatchResult>)(awaiter)).GetResult();
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		private PooledUIElementCollection<Item_CommonItem_1_Big> m_Items;

		protected override void Initialize()
		{
			m_Items = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CommonItem_1_Big>((UIBase)(this));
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

		[AsyncStateMachine(typeof(<ShowAsync>d__6<>))]
		public unsafe ETTask ShowAsync<Data>(List<Data> datas, Action<Data, Item_CommonItem_1_Big, int> setDataAction)
		{
			<ShowAsync>d__6<Data> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.datas = datas;
			stateMachine.setDataAction = setDataAction;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		public void ApplyPopupSpacing(int midPaddingTop, float itemGap, float contentOffsetY)
		{
			int num = 1;
			RectTransform rectTransform = default;
			object obj2 = default;
			VerticalLayoutGroup verticalLayoutGroup = default;
			Transform transform = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					rectTransform = (RectTransform)obj2;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					verticalLayoutGroup = ((UnityEngine.Component)(rectTransform)).GetComponent<VerticalLayoutGroup>();
					if (!(UnityEngine.Object)(verticalLayoutGroup) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					obj = ((Transform)(transform)).parent as RectTransform;
					goto IL_00af;
				default:
					transform = ((Transform)(OwnerRectTransform)).parent;
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_00af;
					}
					num = 3;
					break;
				case 0:
					{
						RectOffset rectOffset = ((LayoutGroup)(verticalLayoutGroup)).padding;
						((RectOffset)(rectOffset)).top = (midPaddingTop);
						((LayoutGroup)(verticalLayoutGroup)).padding = (RectOffset)(rectOffset);
						((HorizontalOrVerticalLayoutGroup)(verticalLayoutGroup)).spacing = (itemGap);
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
						RectTransform rectTransform2 = rectTransform;
						((RectTransform)(rectTransform2)).anchoredPosition = ((((RectTransform)(rectTransform2)).anchoredPosition) + (new Vector2(1913848805, contentOffsetY)));
						return;
					}
					IL_00af:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
