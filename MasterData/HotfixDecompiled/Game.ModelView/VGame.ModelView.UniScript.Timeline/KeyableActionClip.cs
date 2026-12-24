namespace VGame.ModelView.UniScript.Timeline
{
	public abstract class KeyableActionClip : Game.Base.UniScript.TL.ActionClip, IKeyable, Game.Base.UniScript.TL.IDirectable
	{
		[fsSerializeAs("_animationData")]
		[MemoryPackOrder(-100)]
		[MemoryPackInclude]
		[HideInInspector]
		protected AnimationDataCollection _animationData = new AnimationDataCollection();

		[fsSerializeAs("_blendIn")]
		[MemoryPackOrder(-101)]
		[MemoryPackInclude]
		[HideInInspector]
		protected FP _blendIn;

		[fsSerializeAs("_blendOut")]
		[MemoryPackOrder(-102)]
		[MemoryPackInclude]
		[HideInInspector]
		protected FP _blendOut;

		[fsSerializeAs("interpolation")]
		[MemoryPackOrder(-103)]
		[MemoryPackInclude]
		public Game.Base.UniScript.CanvasCore.Animation.EaseType interpolation = (Game.Base.UniScript.CanvasCore.Animation.EaseType)3;

		public AnimationDataCollection animationData
		{
			get
			{
				return _animationData;
			}
			private set
			{
				_animationData = value;
			}
		}

		public override FP blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override FP blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public virtual object animatedParametersTarget => this;

		public bool hasParameters
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).isValid;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((KeyableActionClip)(this)).animationData != null) ? 2 : 1);
				}
			}
		}

		public bool hasActiveParameters
		{
			get
			{
				int num = 6;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 < ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters.Count) ? 7 : 8);
						break;
					case 4:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_014f;
					case 3:
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_014f;
					default:
						if (((KeyableActionClip)(this)).hasParameters)
						{
							num = 5;
							break;
						}
						goto IL_015a;
					case 7:
						num = (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters[num2])).enabled ? 0 : 4);
						break;
					case 5:
					{
						TraceRt.ViewEnter((0x66446628 ^ 2143397255));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						if (flag)
						{
							num = 3;
							break;
						}
						goto IL_015a;
					}
					case 0:
						return (byte)(1) != 0;
					case 2:
						return (byte)(0) != 0;
					case 8:
						{
							return (byte)(0) != 0;
						}
						IL_014f:
						num = 1;
						break;
						IL_015a:
						num = 2;
						break;
					}
				}
			}
		}

		public virtual bool useWeightInParameters => (byte)(1) != 0;

		public virtual Game.Base.UniScript.CanvasCore.Animation.EaseType animatedParametersInterpolation => interpolation;

		protected override void OnAfterValidate()
		{
			((Game.Base.UniScript.TL.ActionClip)(this)).OnAfterValidate();
			((KeyableActionClip)(this)).ValidateAnimParams();
		}

		private void ValidateAnimParams()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((KeyableActionClip)(this)).animationData != null)
					{
						break;
					}
					return;
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).Validate((VGame.ModelView.UniScript.Timeline.IKeyable)(this));
					return;
				}
				num = 0;
			}
		}

		public override void OnEnter()
		{
			((KeyableActionClip)(this)).SetAnimParamsSnapshot();
			((Game.Base.UniScript.TL.ActionClip)(this)).OnEnter();
		}

		private void SetAnimParamsSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).SetSnapshot();
					return;
				}
				if (((KeyableActionClip)(this)).hasParameters)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnUpdate(FP time, FP previousTime)
		{
			((KeyableActionClip)(this)).UpdateAnimParams((time), (previousTime));
			TraceRt.ViewEnter((ExprUtility.Multiply((-1526243181), (-1081606800))));
			((Game.Base.UniScript.TL.ActionClip)(this)).OnUpdate((time), (previousTime));
			TraceRt.ViewExit();
		}

		private unsafe void UpdateAnimParams(FP time, FP previousTime)
		{
			int num = 6;
			FP fP = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 0:
					fP = ((Game.Base.UniScript.TL.ActionClip)(this)).GetClipWeight((time));
					num = ((((KeyableActionClip)(this)).animatedParametersInterpolation != Game.Base.UniScript.CanvasCore.Animation.EaseType.Linear) ? 2 : 1);
					break;
				case 1:
					num4 = ((FP*)((nint)(&fP)))->AsFloat();
					goto IL_0147;
				case 2:
				{
					FP fP2 = Game.Base.UniScript.CanvasCore.Animation.Easing.Ease((Game.Base.UniScript.CanvasCore.Animation.EaseType)((int)((KeyableActionClip)(this)).animatedParametersInterpolation), ((FP)(0)), ((FP)(1)), (fP));
					num4 = ((FP*)((nint)(&fP2)))->AsFloat();
					goto IL_0147;
				}
				case 5:
					((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).Evaluate((((FP*)((nint)(&time)))->AsFloat()), (((FP*)((nint)(&previousTime)))->AsFloat()), (num2));
					return;
				default:
					if (((KeyableActionClip)(this)).hasParameters)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					num2 = num3;
					goto IL_00ca;
				case 4:
					{
						num2 = 1908845755;
						if (((KeyableActionClip)(this)).useWeightInParameters)
						{
							num = 0;
							break;
						}
						goto IL_00ca;
					}
					IL_0147:
					num3 = num4;
					num = 3;
					break;
					IL_00ca:
					num = 5;
					break;
				}
			}
		}
	}
}
