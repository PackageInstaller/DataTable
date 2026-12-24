namespace VGame.YIUI.PlotRecapPopup
{
	public sealed class PopUpInfoMixView : PopUpInfoMixViewBase, IYIUIOpen<string, string>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__7 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0098;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PopUpInfoMixView <>4__this;

			public string icon;

			public string description;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopUpInfoMixView popUpInfoMixView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((PopUpInfoMixView)(popUpInfoMixView)).SetData((string)(icon), (string)(description));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ea;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00ea:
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
		private struct <OnOpenTween>d__13 : IAsyncStateMachine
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
							goto IL_0044;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <PlayShowTween>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PopUpInfoMixView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopUpInfoMixView popUpInfoMixView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					PlotInfoSummaryItem plotInfoSummaryItem = default;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!(UnityEngine.Object)(((Transform)(plotInfoSummaryItem.OwnerRectTransform)).parent) != (UnityEngine.Object)(((YIUILoopScroll<string, PlotInfoSummaryItem>)(popUpInfoMixView._textLoop)).Content))
							{
								num2 = 0;
								continue;
							}
							goto IL_0229;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num2 = ((num3 >= ((YIUILoopScroll<string, PlotInfoSummaryItem>)(popUpInfoMixView._textLoop)).ItemEnd) ? 8 : 7);
							continue;
						case 7:
							plotInfoSummaryItem = ((YIUILoopScroll<string, PlotInfoSummaryItem>)(popUpInfoMixView._textLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
							if (plotInfoSummaryItem != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0229;
						case 0:
							if (((YIUILoopScroll<string, PlotInfoSummaryItem>)(popUpInfoMixView._textLoop)).GetItemIndex((PlotInfoSummaryItem)(plotInfoSummaryItem)) == num3)
							{
								num2 = 2;
								continue;
							}
							goto IL_0229;
						case 10:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0140;
						case 2:
							((PopUpInfoMixView)(popUpInfoMixView)).TryPlayItemShow((UIBase)(plotInfoSummaryItem));
							goto IL_0229;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024d;
						default:
							popUpInfoMixView._showStarted = (byte)(1) != 0;
							num3 = ((YIUILoopScroll<string, PlotInfoSummaryItem>)(popUpInfoMixView._textLoop)).ItemStart;
							goto IL_0140;
						case 8:
							eTTask = ((ETTask)(((UIBase)(popUpInfoMixView)).PlayByAnimEventShow())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_024d;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_024d:
							num2 = 9;
							continue;
							IL_0140:
							num2 = 3;
							continue;
							IL_0229:
							num2 = 10;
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

		private readonly List<string> _descList = new List<string>(1) { string.Empty };

		private YIUILoopScroll<string, PlotInfoSummaryItem> _textLoop;

		private bool _showStarted;

		private readonly HashSet<UIBase> _itemShowPlayed = new HashSet<UIBase>();

		protected override void Initialize()
		{
			_textLoop = new YIUILoopScroll<string, PlotInfoSummaryItem>(((PopUpInfoMixViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1, OnRenderText);
			((GameObject)(((UnityEngine.Component)(((PopUpInfoMixViewBase)(this)).u_ComImg_GradientRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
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

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(string icon, string description)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.icon = icon;
			obj.description = description;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(string icon, string description)
		{
			int num = 3;
			object value = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				List<string> list2;
				int num3;
				string text;
				switch (num)
				{
				case 5:
					list2 = _descList;
					num3 = 0;
					text = description;
					if (text == null)
					{
						value = text;
						num2 = num3;
						list = list2;
						num = 4;
						break;
					}
					goto IL_0107;
				default:
					_showStarted = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((HashSet<UIBase>)(_itemShowPlayed)).Clear();
					num = ((!string.IsNullOrEmpty(icon)) ? 0 : 1);
					break;
				case 4:
					list2 = list;
					num3 = num2;
					text = string.Empty;
					goto IL_0107;
				case 0:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((PopUpInfoMixViewBase)(this)).u_ComImg_PictureImage), (string)(icon), (string)("PopUpInfoMixView"), (((byte)(0))) != 0);
					goto IL_009a;
				case 1:
					VGame.YIUI.TextureLoader.SetTextureById((Image)(((PopUpInfoMixViewBase)(this)).u_ComImg_PictureImage), (1002), (string)("PopUpInfoMixView"), (((byte)(0))) != 0);
					goto IL_009a;
				case 2:
					{
						list[num2] = (string)value;
						((YIUILoopScroll<string, PlotInfoSummaryItem>)(_textLoop)).SetDataRefresh((IList<string>)(_descList));
						PopUpInfoMixView.RefreshGradientVisibility((UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((PopUpInfoMixViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect_1), (RectTransform)(((PopUpInfoMixViewBase)(this)).u_ComContentRectTransform), (RectTransform)(((PopUpInfoMixViewBase)(this)).u_ComImg_GradientRectTransform));
						return;
					}
					IL_009a:
					num = 5;
					break;
					IL_0107:
					value = text;
					num2 = num3;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private void OnRenderText(int index, string text, PlotInfoSummaryItem item, bool select)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text2;
				switch (num)
				{
				case 0:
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
						num = 0;
						break;
					}
					goto IL_0047;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((PopUpInfoMixView)(this)).TryPlayItemShow((UIBase)(item));
						return;
					}
					IL_0047:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__13))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowTween>d__14))]
		public unsafe ETTask PlayShowTween()
		{
			<PlayShowTween>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryPlayItemShow(UIBase item)
		{
						goto __obf_state_374_default;
			__obf_state_374_default:
				if (_showStarted && item != null)
				{
					goto __obf_state_374_0;
				}
				return;
			__obf_state_374_0:
				if (!(UnityEngine.Object)(item.OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_374_1;
				}
				return;
			__obf_state_374_1:
				if (((GameObject)(item.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_374_2;
				}
				return;
			__obf_state_374_2:
				if (((HashSet<UIBase>)(_itemShowPlayed)).Add((UIBase)(item)))
				{
					goto __obf_state_374_4;
				}
				return;
			__obf_state_374_4:
				((ETTask)(((UIBase)(item)).PlayAllAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
				return;


		}

		private unsafe static void RefreshGradientVisibility(UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect scroll, RectTransform content, RectTransform gradient)
		{
			int num = 4;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(content));
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(scroll)).viewport;
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 3 : 2);
					break;
				case 3:
					((GameObject)(((UnityEngine.Component)(gradient)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 5:
					if (!(UnityEngine.Object)(content) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!(UnityEngine.Object)(scroll) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					if (!(UnityEngine.Object)(gradient) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					GameObject gameObject = ((UnityEngine.Component)(gradient)).gameObject;
					Rect rect = ((RectTransform)(content)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(rectTransform)).rect;
					((GameObject)(gameObject)).SetActive((((num2 > ((Rect*)((nint)(&rect)))->height) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
			}
		}
	}
}
