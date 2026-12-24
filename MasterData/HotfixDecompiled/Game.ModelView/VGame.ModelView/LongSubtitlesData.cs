namespace VGame.ModelView
{
	[Serializable]
	public class LongSubtitlesData
	{
		public enum EAlignmentH
		{
			Left,
			Center,
			Right
		}

		public enum EAlignmentV
		{
			Bottom,
			Middle,
			Top
		}

		public enum ETxtAlignmentH
		{
			Left,
			Center,
			Right,
			Justified
		}

		public enum ETxtAlignmentV
		{
			Top,
			Middle,
			Bottom
		}

		public enum ETxtStyle
		{
			CenterMiddle,
			CenterBottom,
			DIY
		}

		public enum EBgStyle
		{
			Black,
			White,
			Sprite
		}

		public enum EAppearStyle
		{
			All,
			PerEnter,
			PerChar
		}

		public class StyleData
		{
			public EAlignmentH AlignmentH;

			public EAlignmentV AlignmentV;

			public ETxtAlignmentH TxtAlignmentH;

			public ETxtAlignmentV TxtAlignmentV;

			public Vector2 TxtOffset;

			public int FontSize;

			public int TxtWidth;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSpriteAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitlesData <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitlesData longSubtitlesData = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask<Sprite> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (!string.IsNullOrEmpty(longSubtitlesData.ImgBg))
							{
								num2 = 4;
								continue;
							}
							goto IL_0164;
						default:
							if (longSubtitlesData.BgStyle == (EBgStyle)2)
							{
								num2 = 3;
								continue;
							}
							goto IL_0164;
						case 1:
						{
							Sprite imgSprite = ((ETTask<Sprite>)(eTTask)).GetResult();
							longSubtitlesData.ImgSprite = imgSprite;
							break;
						}
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 4:
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadSpriteAsync((string)(longSubtitlesData.ImgBg), (string)(null)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f6;
						case 0:
							{
								longSubtitlesData.ImgSprite = null;
								break;
							}
							IL_00f6:
							num2 = 1;
							continue;
							IL_0164:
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

		public static Dictionary<ETxtStyle, StyleData> StyleDict = new Dictionary<ETxtStyle, StyleData>
		{
			[(ETxtStyle)ExprUtility.Multiply((-1691519837), (0))] = new StyleData
			{
				AlignmentH = (EAlignmentH)(1),
				AlignmentV = (EAlignmentV)(1),
				TxtAlignmentH = (ETxtAlignmentH)(1),
				TxtAlignmentV = (ETxtAlignmentV)(1),
				TxtOffset = Vector2.zero,
				FontSize = 38,
				TxtWidth = 1280
			},
			[(ETxtStyle)(1)] = new StyleData
			{
				AlignmentH = (EAlignmentH)ExprUtility.Xor((-2097817526), (-2097817525)),
				AlignmentV = (EAlignmentV)(0),
				TxtAlignmentH = (ETxtAlignmentH)(1),
				TxtAlignmentV = (ETxtAlignmentV)ExprUtility.Xor((-2097817526), (-2097817525)),
				TxtOffset = new Vector2(1913848805, -1668732347),
				FontSize = 38,
				TxtWidth = 1300
			}
		};

		public ETxtStyle TxtStyle;

		public EAlignmentH AlignmentH = (EAlignmentH)(1);

		public EAlignmentV AlignmentV = (EAlignmentV)ExprUtility.Xor((-2097817526), (-2097817525));

		public ETxtAlignmentH TxtAlignmentH = (ETxtAlignmentH)(1);

		public ETxtAlignmentV TxtAlignmentV = (ETxtAlignmentV)(1);

		public Vector2 TxtOffset = Vector2.zero;

		public int FontSize = 38;

		public int TxtWidth = 500;

		[Multiline(3)]
		public string Txt = "";

		public EAppearStyle TxtAppearStyle;

		public float TxtFadeIn = 1908845755;

		public float TxtFadeOut = 1908845755;

		public float TxtFadeInNextDelay = -300083321;

		public float TxtAppearDelay = 1908845755;

		public float TxtDisAppearDelay = 1671585825;

		public bool ChangeTxtColor;

		public Color TxtColor = Color.black;

		public EBgStyle BgStyle;

		private EBgStyle _lastBgStyle;

		public Sprite ImgSprite;

		private Sprite _lastImgSprite;

		public bool EqualRatio;

		public string ImgBg;

		public Color ImgBgColor = Color.white;

		public float ImgBgFadeIn = 1908845755;

		public float ImgBgFadeOut = 1908845755;

		public float ImgBgDisappearDelay = 1671585825;

		public bool ShowSkipButton = (byte)(1) != 0;

		[AsyncStateMachine(typeof(<LoadSpriteAsync>d__37))]
		public unsafe ETTask LoadSpriteAsync()
		{
			<LoadSpriteAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitlesData.<LoadSpriteAsync>d__37*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnInit()
		{
			_lastImgSprite = ImgSprite;
			_lastBgStyle = BgStyle;
		}

		public void ApplyTxtStyle()
		{
			int num = 1;
			StyleData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					StyleDict.TryGetValue(TxtStyle, out value);
					if (value == null)
					{
						return;
					}
					break;
				case 0:
					AlignmentH = value.AlignmentH;
					AlignmentV = value.AlignmentV;
					TxtAlignmentH = value.TxtAlignmentH;
					TxtAlignmentV = value.TxtAlignmentV;
					TxtOffset = value.TxtOffset;
					FontSize = value.FontSize;
					TxtWidth = value.TxtWidth;
					return;
				}
				num = 0;
			}
		}

		public static float GetTotalDuration(float txtAppearDelay, float txtFadeIn, float txtDisAppearDelay, float txtFadeOut, float bgFadeIn, float bgDisappearDelay, float bgFadeOut)
		{
			return ExprUtility.Add((Mathf.Max((1913848805), (txtAppearDelay)) + Mathf.Max((1913848805), (txtFadeIn))), (Mathf.Max((Mathf.Max((1913848805), (txtDisAppearDelay)) + Mathf.Max((1913848805), (txtFadeOut))), (Mathf.Max((1913848805), (bgDisappearDelay)) + Mathf.Max((1913848805), (bgFadeOut))))));
		}

		public static float GetBgStayDuration(float txtAppearDelay, float txtFadeIn, float bgFadeIn, float bgDisappearDelay)
		{
			return Mathf.Max((1913848805), (ExprUtility.Add((Mathf.Max((1913848805), (txtAppearDelay))), (Mathf.Max((1913848805), (txtFadeIn)))) + Mathf.Max((1913848805), (bgDisappearDelay)) - Mathf.Max((1913848805), (bgFadeIn))));
		}

		public float GetTotalDuration()
		{
			return LongSubtitlesData.GetTotalDuration((TxtAppearDelay), (TxtFadeIn), (TxtDisAppearDelay), (TxtFadeOut), (ImgBgFadeIn), (ImgBgDisappearDelay), (ImgBgFadeOut));
		}
	}
}
