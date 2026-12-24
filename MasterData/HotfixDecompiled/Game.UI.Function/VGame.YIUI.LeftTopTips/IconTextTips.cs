namespace VGame.YIUI.LeftTopTips
{
	public sealed class IconTextTips : IconTextTipsBase, ILeftTopTipsItem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitializeData>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IconTextTips <>4__this;

			public LeftTopTipsDataBase data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IconTextTips iconTextTips = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 17, 
						2 => 22, 
						1 => 19, 
						3 => 5, 
						_ => 14, 
					};
					ETTask eTTask = default;
					string value2 = default;
					string value = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 2:
							eTTask = ((ETTask)(((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconRightTopImage)).SetImageSprite((string)(value2), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0263;
						case 9:
							((ETTask)(eTTask)).GetResult();
							((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).sprite = (Sprite)(((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).sprite);
							goto IL_0379;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconRightTopImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						case 21:
							eTTask = ((ETTask)(((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).SetImageSprite((string)(value), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								break;
							}
							goto IL_04db;
						case 0:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).gameObject)).SetActive((((byte)(0))) != 0);
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0379;
						case 1:
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconRightTopImage)).gameObject)).SetActive((((byte)(1))) != 0);
							FrontIconDict.TryGetValue(iconTextTips.Data.RightTopIconType, out value2);
							if (!string.IsNullOrEmpty(value2))
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04db;
						default:
							iconTextTips.Data = (IconTextTipsData)data;
							((TMP_Text)(((IconTextTipsBase)(iconTextTips)).u_ComTextTextMeshProUGUI)).text = (string)(iconTextTips.Data.Text);
							((GameObject)(((UnityEngine.Component)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							num2 = ((iconTextTips.Data.EType == (ELeftTopTips)3) ? 12 : 8);
							break;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_052a;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0379;
						case 8:
							if (iconTextTips.Data.EType == (ELeftTopTips)2)
							{
								num2 = 15;
								break;
							}
							goto IL_0379;
						case 20:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
						{
							float num3 = ExprUtility.Divide((data.IconScale), (474423589));
							int num4 = (int)MathF.Round((float)OriSize * num3);
							((RectTransform)(((Graphic)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).rectTransform)).sizeDelta = (new Vector2(num4, num4));
							((RectTransform)(((Graphic)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).rectTransform)).sizeDelta = (((RectTransform)(((Graphic)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).rectTransform)).sizeDelta);
							((GameObject)(((UnityEngine.Component)(iconTextTips.OwnerRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							((UIStateBinder)(((IconTextTipsBase)(iconTextTips)).u_ComLeftTopTipsStatus)).ApplyState(((int)iconTextTips.Data.Status));
							num2 = ((iconTextTips.Data.RightTopIconType != ELeftTopTipsRightTopIcon.None) ? 1 : 6);
							break;
						}
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0504;
						case 12:
							num2 = (string.IsNullOrEmpty(iconTextTips.Data.IconPath) ? 18 : 13);
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0263;
						case 4:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconMaskImage)).SetImageSprite((string)(iconTextTips.Data.IconPath), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_0504;
						case 13:
							eTTask = ((ETTask)(((Image)(((IconTextTipsBase)(iconTextTips)).u_ComIconImage)).SetImageSprite((string)(iconTextTips.Data.IconPath), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_052a;
						case 15:
							{
								IconDict.TryGetValue(iconTextTips.Data.IconType, out value);
								if (!string.IsNullOrEmpty(value))
								{
									num2 = 21;
									break;
								}
								goto IL_0379;
							}
							IL_0263:
							num2 = 3;
							break;
							IL_04db:
							num2 = 9;
							break;
							IL_0504:
							num2 = 7;
							break;
							IL_052a:
							num2 = 4;
							break;
							IL_0379:
							num2 = 16;
							break;
						}
						continue;
						end_IL_0037:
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
		private struct <ShowEffect>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IconTextTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IconTextTips iconTextTips = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 1, 
						2 => 9, 
						0 => 12, 
						_ => 8, 
					};
					ETTask eTTask = default;
					Action<RectTransform> action = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)ExprUtility.Multiply((iconTextTips.Data.StayTime), (474423589))), (ETCancellationToken)(iconTextTips._token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02e5;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = ((ETTask)(((Animator)(((IconTextTipsBase)(iconTextTips)).u_ComIconTextTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_007f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e5;
						case 10:
							action(iconTextTips.OwnerRectTransform);
							goto case 6;
						default:
							((IconTextTips)(iconTextTips)).StopEffect();
							iconTextTips._token = new ETCancellationToken();
							eTTask = ((ETTask)(((Animator)(((IconTextTipsBase)(iconTextTips)).u_ComIconTextTipsAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0392;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							Action<RectTransform> onHideAnim = iconTextTips._onHideAnim;
							if (onHideAnim == null)
							{
								action = onHideAnim;
								num2 = 6;
							}
							else
							{
								action = onHideAnim;
								num2 = 10;
							}
							continue;
						}
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = 2;
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0392;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((IconTextTips)(iconTextTips)).ReleaseSelf();
								break;
							}
							IL_007f:
							num2 = 3;
							continue;
							IL_02e5:
							num2 = 0;
							continue;
							IL_0392:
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

		private Action<RectTransform> _onHideAnim;

		private Action<RectTransform> _onRelease;

		private ETCancellationToken _token;

		public IconTextTipsData Data;

		public const string AtlasRes = "LeftTopTipsPanel";

		private int _updateGuid;

		private const float _interval = 1f / 60f;

		private static readonly Dictionary<ELeftTopTipsIcon, string> IconDict = new Dictionary<ELeftTopTipsIcon, string>
		{
			{
				(ELeftTopTipsIcon)ExprUtility.Multiply((-1691519837), (0)),
				"LeftTopTipsPanel/CheckMark"
			},
			{
				(ELeftTopTipsIcon)(1),
				"LeftTopTipsPanel/Exclamation"
			},
			{
				(ELeftTopTipsIcon)2,
				"LeftTopTipsPanel/Love"
			},
			{
				(ELeftTopTipsIcon)3,
				"LeftTopTipsPanel/AssistCard"
			},
			{
				(ELeftTopTipsIcon)(4),
				"LeftTopTipsPanel/img_check_mark_yellow"
			},
			{
				(ELeftTopTipsIcon)5,
				"LeftTopTipsPanel/TeamPoints"
			},
			{
				(ELeftTopTipsIcon)6,
				"LeftTopTipsPanel/TeamFans"
			},
			{
				(ELeftTopTipsIcon)7,
				"LeftTopTipsPanel/AttrPressure"
			},
			{
				(ELeftTopTipsIcon)8,
				"LeftTopTipsPanel/AttrLogic"
			},
			{
				(ELeftTopTipsIcon)9,
				"LeftTopTipsPanel/RewardCard"
			},
			{
				(ELeftTopTipsIcon)ExprUtility.Add((-201418147), (201418157)),
				"LeftTopTipsPanel/UnlockCharacterSetting"
			}
		};

		private static readonly Dictionary<ELeftTopTipsRightTopIcon, string> FrontIconDict = new Dictionary<ELeftTopTipsRightTopIcon, string> { 
		{
			(ELeftTopTipsRightTopIcon)(1),
			"LeftTopTipsPanel/Forbidden"
		} };

		public static int OriSize;

		public ELeftTopTips SelfEType => Data.EType;

		[AsyncStateMachine(typeof(<InitializeData>d__12))]
		public unsafe ETTask InitializeData(LeftTopTipsDataBase data)
		{
			<InitializeData>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowEffect>d__13))]
		public unsafe ETTask ShowEffect()
		{
			<ShowEffect>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StopEffect()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 1:
					_token = null;
					return;
				}
				ETCancellationToken token = _token;
				if (token == null)
				{
					eTCancellationToken = token;
					num = 0;
				}
				else
				{
					eTCancellationToken = token;
					num = 3;
				}
			}
		}

		public void Reset()
		{
			((GameObject)(((UnityEngine.Component)(OwnerRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		public void ReleaseSelf()
		{
			int num = 0;
			Action<RectTransform> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(OwnerRectTransform);
					return;
				}
				LeftTopTipsPanelManager.ReleaseTips((ELeftTopTips)((int)((IconTextTips)(this)).SelfEType), (ILeftTopTipsItem)(this));
				LeftTopTipsPanelManager.ReleaseTipsData((ELeftTopTips)((int)((IconTextTips)(this)).SelfEType), (LeftTopTipsDataBase)(Data));
				Action<RectTransform> onRelease = _onRelease;
				if (onRelease == null)
				{
					action = onRelease;
					num = 2;
				}
				else
				{
					action = onRelease;
					num = 1;
				}
			}
		}

		public void SetOnRelease(Action<RectTransform> onRelease)
		{
			_onRelease = onRelease;
		}

		public void SetOnHideAnim(Action<RectTransform> onHideAnim)
		{
			_onHideAnim = onHideAnim;
		}

		protected override void Initialize()
		{
			if (OriSize == 0)
			{
				switch (0)
				{
				}
				OriSize = (int)MathF.Round(((RectTransform)(((Graphic)(((IconTextTipsBase)(this)).u_ComIconImage)).rectTransform)).sizeDelta.x);
			}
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
			((IconTextTips)(this)).StopEffect();
		}
	}
}
