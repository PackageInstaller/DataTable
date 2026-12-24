namespace VGame.UniScript.Impl
{
	public class CLIP_PlayAnimationHandler : AActionClipHandler<CLIP_PlayAnimation>
	{
		private sealed class InitializeCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0025;
				IL_0025:
				num = 1;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_0075;
						}
						return;
					case 2:
						((IClipPlayAnimationPresentation)(presentation)).OnInitialize((CLIP_PlayAnimation)((CLIP_PlayAnimation)target));
						return;
					}
					break;
					IL_0075:
					num = 2;
				}
				TraceRt.E1((38474498), ((int)ExprUtility.Xor((extra), (ExprUtility.ShiftRight((extra), (32))))));
				goto IL_0025;
			}
		}

		private sealed class EnterCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 2;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_0024;
						}
						return;
					case 1:
						((IClipPlayAnimationPresentation)(presentation)).OnEnter((CLIP_PlayAnimation)((CLIP_PlayAnimation)target), (string)((string)argument), (FP.FromRaw((extra))));
						return;
					}
					break;
					IL_0024:
					num = 1;
				}
				TraceRt.E1((ExprUtility.Add((-668578389), (1139736093))), ((int)(extra ^ (extra >> 32))));
				goto IL_001c;
			}
		}

		private sealed class AnimMetaCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 1;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_0042;
						}
						return;
					case 2:
						((IClipPlayAnimationPresentation)(presentation)).AnimMetaUpdate((CLIP_PlayAnimation)((CLIP_PlayAnimation)target), (FP.FromRaw((extra))), (AnimationMeta)((AnimationMeta)argument));
						return;
					}
					break;
					IL_0042:
					num = 2;
				}
				TraceRt.E1((373410368), ((int)ExprUtility.Xor((extra), (extra >> 32))));
				goto IL_001c;
			}
		}

		private sealed class ExitCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0051;
				IL_0051:
				num = 1;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_0048;
						}
						return;
					case 0:
						((IClipPlayAnimationPresentation)(presentation)).OnExit((CLIP_PlayAnimation)((CLIP_PlayAnimation)target), (FP.FromRaw((extra))));
						return;
					}
					break;
					IL_0048:
					num = 0;
				}
				TraceRt.E1((125696560), ((int)ExprUtility.Xor((extra), (extra >> 32))));
				goto IL_0051;
			}
		}

		private sealed class RootDestroyedCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 0;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_0024;
						}
						return;
					case 2:
						((IClipPlayAnimationPresentation)(presentation)).OnRootDestroyed((CLIP_PlayAnimation)((CLIP_PlayAnimation)target), (FP.FromRaw((extra))));
						return;
					}
					break;
					IL_0024:
					num = 2;
				}
				TraceRt.E1((ExprUtility.Xor((1620811696), (1908174951))), ((int)(extra ^ (extra >> 32))));
				goto IL_001c;
			}
		}

		private sealed class ResumeCommandInvoker : IPresentationCommandInvoker
		{
			public void Execute(object target, object argument, long extra)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0062;
				IL_0062:
				num = 2;
				goto IL_0008;
				IL_0008:
				IClipPlayAnimationPresentation presentation = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						presentation = CLIP_PlayAnimation.Presentation;
						if (presentation != null)
						{
							goto IL_001c;
						}
						return;
					case 0:
						((IClipPlayAnimationPresentation)(presentation)).OnResume((CLIP_PlayAnimation)((CLIP_PlayAnimation)target), ((((ulong)extra > (ulong)(0)) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					break;
					IL_001c:
					num = 0;
				}
				TraceRt.E1((73390705), ((int)(extra ^ (extra >> 32))));
				goto IL_0062;
			}
		}

		private static readonly IPresentationCommandInvoker InitializeInvoker = new InitializeCommandInvoker();

		private static readonly IPresentationCommandInvoker EnterInvoker = new EnterCommandInvoker();

		private static readonly IPresentationCommandInvoker AnimMetaInvoker = new AnimMetaCommandInvoker();

		private static readonly IPresentationCommandInvoker ExitInvoker = new ExitCommandInvoker();

		private static readonly IPresentationCommandInvoker RootDestroyedInvoker = new RootDestroyedCommandInvoker();

		private static readonly IPresentationCommandInvoker ResumeInvoker = new ResumeCommandInvoker();

		private static readonly string[] MorphVariantSuffixes;

		public override bool CanViewSeek => (byte)(1) != 0;

		public new static bool IsEnterCommand(in PresentationCommand command)
		{
			return command.Invoker == EnterInvoker;
		}

		public new static bool IsExitCommand(in PresentationCommand command)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return command.Invoker == RootDestroyedInvoker;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((command.Invoker != ExitInvoker) ? 0 : 2);
			}
		}

		public unsafe override bool OnInitialize(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(InitializeInvoker), (clip), (null), (0));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
				return ((AActionClipHandler<CLIP_PlayAnimation>)(this)).OnInitialize((CLIP_PlayAnimation)(clip));
			}
			}
			TraceRt.E0((104128752));
			goto IL_0040;
		}

		public unsafe override void OnEnter(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_018b;
			IL_018b:
			num = 6;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			object obj2 = default;
			string text = default;
			FP fP12 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			FP fP10 = default;
			FP fP7 = default;
			UnitTimeComponent unitTimeComponent2 = default;
			SerializableUnit serializableUnit = default;
			FP? fP11 = default;
			FP fP2 = default;
			FP fP4 = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				FP fP13;
				FP? fP9;
				object obj;
				FP fP6;
				FP fP8;
				switch (num)
				{
				case 4:
					unit = (Unit)obj2;
					text = CLIP_PlayAnimationHandler.VariantEffectKey((CLIP_PlayAnimation)(clip), (CLIP_PlayAnimationHandler.GetFormState((Unit)(unit))));
					((CLIP_PlayAnimation)(clip)).AutoScale();
					cLIP_PlayAnimation2 = clip;
					fP13 = ((CLIP_PlayAnimation)(clip)).GetAnimTime(((0)));
					if (TraceRt.On)
					{
						fP12 = fP13;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 13;
						continue;
					}
					goto IL_0262;
				case 13:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					fP13 = __TraceHelpers.W_FP((fP12), (297742094));
					goto IL_0262;
				case 8:
				{
					FP fP14 = fP10;
					if (((ActionClip)(clip)).root == null)
					{
						fP7 = fP14;
						num = 0;
					}
					else
					{
						fP7 = fP14;
						num = 9;
					}
					continue;
				}
				case 3:
					fP9 = ((UnitTimeComponent)(unitTimeComponent2)).FixedTime;
					goto IL_028e;
				case 15:
					cLIP_PlayAnimation.lastTime = fP12;
					num = ((unit != null) ? 14 : 11);
					continue;
				case 6:
				{
					((CLIP_PlayAnimationHandler)(this)).Init((CLIP_PlayAnimation)(clip));
					SerializableUnit obj3 = ((ActionClip)(clip)).actor as SerializableUnit;
					if (obj3 == null)
					{
						serializableUnit = obj3;
						num = 10;
					}
					else
					{
						serializableUnit = obj3;
						num = 12;
					}
					continue;
				}
				case 14:
				{
					UnitTimeComponent unitTimeComponent = ((Entity)(unit)).GetComponent<UnitTimeComponent>();
					if (unitTimeComponent == null)
					{
						unitTimeComponent2 = unitTimeComponent;
						num = 2;
					}
					else
					{
						unitTimeComponent2 = unitTimeComponent;
						num = 3;
					}
					continue;
				}
				case 12:
					obj = ((SerializableUnit)(serializableUnit)).Unit;
					goto IL_0244;
				case 5:
					fP10 = fP11 ?? FP.Zero;
					num = 8;
					continue;
				case 11:
					fP9 = null;
					goto IL_028e;
				case 0:
					fP6 = fP7;
					fP8 = FP.Zero;
					goto IL_02c6;
				case 2:
					fP9 = null;
					goto IL_028e;
				case 9:
					fP6 = fP7;
					fP8 = (((IDirector)(((ActionClip)(clip)).root)).currentTime) - (((ActionClip)(clip)).startTime);
					goto IL_02c6;
				case 10:
					obj = null;
					goto IL_0244;
				case 7:
					{
						FP fP = fP2;
						FP fP3 = fP4;
						FP fP5 = (fP) - (fP3);
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(EnterInvoker), (clip), (text), (((FP*)((nint)(&fP5)))->RawValue));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
						return;
					}
					IL_02c6:
					fP4 = fP8;
					fP2 = fP6;
					num = 7;
					continue;
					IL_0262:
					fP12 = fP13;
					cLIP_PlayAnimation = cLIP_PlayAnimation2;
					num = 15;
					continue;
					IL_0244:
					obj2 = obj;
					num = 4;
					continue;
					IL_028e:
					fP11 = fP9;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((300860456));
			goto IL_018b;
		}

		public override void OnReverseEnter(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((CLIP_PlayAnimationHandler)(this)).Init((CLIP_PlayAnimation)(clip));
				((AActionClipHandler<CLIP_PlayAnimation>)(this)).OnEnter((CLIP_PlayAnimation)(clip));
				return;
			}
			TraceRt.E0((235346984));
			goto IL_0032;
		}

		public override void OnUpdate(CLIP_PlayAnimation clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 2;
			goto IL_0008;
			IL_0008:
			FP fP2 = default;
			FP fP = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				FP fP3;
				switch (num)
				{
				case 2:
					fP2 = ((CLIP_PlayAnimation)(clip)).GetAnimTime((time));
					cLIP_PlayAnimation2 = clip;
					fP3 = fP2;
					if (TraceRt.On)
					{
						fP = fP3;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 3:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					fP3 = __TraceHelpers.W_FP((fP), (78612824));
					goto IL_00a1;
				case 0:
					{
						cLIP_PlayAnimation.lastTime = fP;
						((AActionClipHandler<CLIP_PlayAnimation>)(this)).OnUpdate((CLIP_PlayAnimation)(clip), (fP2));
						((CLIP_PlayAnimationHandler)(this)).AnimMetaUpdate((CLIP_PlayAnimation)(clip), (fP2));
						return;
					}
					IL_00a1:
					fP = fP3;
					cLIP_PlayAnimation = cLIP_PlayAnimation2;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 330976612;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_005f;
		}

		private unsafe void QueueMetaPresentation(CLIP_PlayAnimation clip, FP time, AnimationMeta meta)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (meta.blendShapeClips.Count == 0)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					if (meta.blendShapeClips != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
				{
					PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(AnimMetaInvoker), (clip), (meta), (((FP*)((nint)(&time)))->RawValue));
					BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				}
				break;
			}
			int num2 = ExprUtility.Xor((-2063074696), (-1642904025));
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_003a;
		}

		public override void OnViewUpdate(CLIP_PlayAnimation clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002b;
			IL_002b:
			num = 3;
			goto IL_0008;
			IL_0008:
			IClipPlayAnimationPresentation clipPlayAnimationPresentation = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 3:
				{
					IClipPlayAnimationPresentation presentation = CLIP_PlayAnimation.Presentation;
					if (presentation == null)
					{
						clipPlayAnimationPresentation = presentation;
						num = 2;
					}
					else
					{
						clipPlayAnimationPresentation = presentation;
						num = 1;
					}
					continue;
				}
				case 1:
					((IClipPlayAnimationPresentation)(clipPlayAnimationPresentation)).OnViewUpdate((CLIP_PlayAnimation)(clip), (time));
					return;
				}
				break;
			}
			int num2 = 94461959;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_002b;
		}

		public unsafe override void OnExit(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				((CLIP_PlayAnimationHandler)(this)).ClearMetaStates((CLIP_PlayAnimation)(clip));
				FP fP = CLIP_PlayAnimationHandler.AlignmentTime((CLIP_PlayAnimation)(clip));
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(ExitInvoker), (clip), (null), (((FP*)((nint)(&fP)))->RawValue));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
				return;
			}
			}
			TraceRt.E0((61922656));
			goto IL_0029;
		}

		public unsafe override void OnRootDestroyed(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				((CLIP_PlayAnimationHandler)(this)).ClearMetaStates((CLIP_PlayAnimation)(clip));
				FP fP = CLIP_PlayAnimationHandler.AlignmentTime((CLIP_PlayAnimation)(clip));
				PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(RootDestroyedInvoker), (clip), (null), (((FP*)((nint)(&fP)))->RawValue));
				BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
				((AActionClipHandler<CLIP_PlayAnimation>)(this)).OnRootDestroyed((CLIP_PlayAnimation)(clip));
				return;
			}
			}
			TraceRt.E0((563179964 ^ 0x2C3BD4BF));
			goto IL_0018;
		}

		public override void OnViewSeek(CLIP_PlayAnimation clip, FP elapsed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			IClipPlayAnimationPresentation clipPlayAnimationPresentation = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					IClipPlayAnimationPresentation presentation = CLIP_PlayAnimation.Presentation;
					if (presentation == null)
					{
						clipPlayAnimationPresentation = presentation;
						num = 3;
					}
					else
					{
						clipPlayAnimationPresentation = presentation;
						num = 1;
					}
					continue;
				}
				case 3:
					return;
				case 1:
					((IClipPlayAnimationPresentation)(clipPlayAnimationPresentation)).OnSeek((CLIP_PlayAnimation)(clip), (elapsed));
					return;
				}
				break;
			}
			int num2 = 323142992;
			long serializedValue = elapsed._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0020;
		}

		private static FP AlignmentTime(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ActionClip)(clip)).root != null) ? 3 : 1);
					continue;
				case 1:
					return clip.lastTime;
				case 3:
					return ((CLIP_PlayAnimation)(clip)).GetAnimTime((((IDirectable)(clip)).ToLocalTime((((IDirector)(((ActionClip)(clip)).root)).currentTime))));
				}
				break;
			}
			TraceRt.E0((0x4245E06A ^ 1352633163));
			goto IL_0039;
		}

		public unsafe override void OnResume(CLIP_PlayAnimation clip, bool inEditor = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 2;
			goto IL_0008;
			IL_0008:
			object obj3 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation3 = default;
			IPresentationCommandInvoker presentationCommandInvoker3 = default;
			IPresentationCommandInvoker presentationCommandInvoker = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			object obj = default;
			long num2 = default;
			while (true)
			{
				IPresentationCommandInvoker presentationCommandInvoker2;
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj2;
				long num3;
				switch (num)
				{
				case 2:
				{
					IPresentationCommandInvoker resumeInvoker = ResumeInvoker;
					if (!inEditor)
					{
						obj3 = null;
						cLIP_PlayAnimation3 = clip;
						presentationCommandInvoker3 = resumeInvoker;
						num = 0;
					}
					else
					{
						obj3 = null;
						cLIP_PlayAnimation3 = clip;
						presentationCommandInvoker3 = resumeInvoker;
						num = 4;
					}
					continue;
				}
				case 4:
					presentationCommandInvoker2 = presentationCommandInvoker3;
					cLIP_PlayAnimation2 = cLIP_PlayAnimation3;
					obj2 = obj3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b6;
				case 0:
					presentationCommandInvoker2 = presentationCommandInvoker3;
					cLIP_PlayAnimation2 = cLIP_PlayAnimation3;
					obj2 = obj3;
					num3 = 0;
					goto IL_00b6;
				case 1:
					{
						PresentationCommand presentationCommand = PresentationCommand.FromInvoker((IPresentationCommandInvoker)(presentationCommandInvoker), (cLIP_PlayAnimation), (obj), (num2));
						BattlePresentationDispatch.DispatchCommand(in *(PresentationCommand*)((UIntPtr)(&presentationCommand)), (((byte)(1))) != 0);
						return;
					}
					IL_00b6:
					num2 = num3;
					obj = obj2;
					cLIP_PlayAnimation = cLIP_PlayAnimation2;
					presentationCommandInvoker = presentationCommandInvoker2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-753336317), (-1463070944))), (inEditor ? 1 : 0));
			goto IL_005b;
		}

		private unsafe static int GetFormState(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_004e;
			IL_004e:
			num = 5;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						goto IL_00ae;
					}
					num = 3;
					continue;
				case 0:
					return 0;
				case 4:
					return 0;
				case 5:
					if (unit != null)
					{
						num = 1;
						continue;
					}
					goto IL_00ae;
				case 3:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 2 : 4);
					continue;
				case 2:
					{
						FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(202));
						return ((FP*)((nint)(&fP)))->AsInt();
					}
					IL_00ae:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((533674751));
			goto IL_004e;
		}

		public static string VariantEffectKey(CLIP_PlayAnimation clip, int formState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (formState >= MorphVariantSuffixes.Length)
					{
						goto IL_0044;
					}
					num = 0;
					continue;
				case 1:
					if (formState > 0)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 0:
					{
						return ZString.Concat((string)(((CLIP_PlayAnimation)(clip)).AnimationClipKey), (string)(MorphVariantSuffixes[formState]));
					}
					IL_0044:
					return null;
				}
				break;
			}
			TraceRt.E1((295067948), (formState));
			goto IL_003c;
		}

		public void Init(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<AnimSetWarpTargetOffset, bool> dictionary3 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			object obj = default;
			Dictionary<AnimSetAgainstOffset, bool> dictionary6 = default;
			object obj4 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation4 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation3 = default;
			object obj3 = default;
			Dictionary<AnimSkillPoseRange, bool> dictionary2 = default;
			while (true)
			{
				Dictionary<AnimSetWarpTargetOffset, bool> dictionary4;
				CLIP_PlayAnimation cLIP_PlayAnimation6;
				object obj6;
				CLIP_PlayAnimation cLIP_PlayAnimation5;
				object obj5;
				Dictionary<AnimSkillPoseRange, bool> dictionary;
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj2;
				Dictionary<AnimSetAgainstOffset, bool> dictionary5;
				switch (num)
				{
				case 8:
					dictionary4 = dictionary3;
					TraceRt.WS((180843944));
					goto IL_01b4;
				case 0:
					cLIP_PlayAnimation6 = cLIP_PlayAnimation;
					obj6 = obj;
					TraceRt.WO((obj6), (283053229));
					goto IL_0223;
				case 9:
					dictionary6.Clear();
					cLIP_PlayAnimation5 = clip;
					obj5 = null;
					if (TraceRt.On)
					{
						obj4 = obj5;
						cLIP_PlayAnimation4 = cLIP_PlayAnimation5;
						num = 3;
						continue;
					}
					goto IL_01e7;
				case 3:
					cLIP_PlayAnimation5 = cLIP_PlayAnimation4;
					obj5 = obj4;
					TraceRt.WO((obj5), (403099443));
					goto IL_01e7;
				case 13:
					cLIP_PlayAnimation3.cachedSkillComp = (SkillComponent)obj3;
					cLIP_PlayAnimation6 = clip;
					obj6 = null;
					if (TraceRt.On)
					{
						obj = obj6;
						cLIP_PlayAnimation = cLIP_PlayAnimation6;
						num = 0;
						continue;
					}
					goto IL_0223;
				case 11:
					dictionary = dictionary2;
					TraceRt.WS((425993465));
					goto IL_019c;
				case 1:
					cLIP_PlayAnimation4.cachedUnit = (Unit)obj4;
					cLIP_PlayAnimation2 = clip;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						cLIP_PlayAnimation3 = cLIP_PlayAnimation2;
						num = 12;
						continue;
					}
					goto IL_0205;
				case 10:
					dictionary5 = dictionary6;
					TraceRt.WS((96809891));
					goto IL_01cc;
				case 6:
					dictionary2.Clear();
					dictionary4 = clip.motionWarpTriggeredStates;
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						num = 8;
						continue;
					}
					goto IL_01b4;
				case 7:
					dictionary3.Clear();
					dictionary5 = clip.againstOffsetTriggeredStates;
					if (TraceRt.On)
					{
						dictionary6 = dictionary5;
						num = 10;
						continue;
					}
					goto IL_01cc;
				case 12:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation3;
					obj2 = obj3;
					TraceRt.WO((obj2), (327864100));
					goto IL_0205;
				case 2:
					dictionary = clip.skillPoseTriggeredStates;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 11;
						continue;
					}
					goto IL_019c;
				case 5:
					{
						cLIP_PlayAnimation.cachedMoveComp = (SimpleMoveComponent)obj;
						return;
					}
					IL_01b4:
					dictionary3 = dictionary4;
					num = 7;
					continue;
					IL_01e7:
					obj4 = obj5;
					cLIP_PlayAnimation4 = cLIP_PlayAnimation5;
					num = 1;
					continue;
					IL_01cc:
					dictionary6 = dictionary5;
					num = 9;
					continue;
					IL_0223:
					obj = obj6;
					cLIP_PlayAnimation = cLIP_PlayAnimation6;
					num = 5;
					continue;
					IL_0205:
					obj3 = obj2;
					cLIP_PlayAnimation3 = cLIP_PlayAnimation2;
					num = 13;
					continue;
					IL_019c:
					dictionary2 = dictionary;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((310152817));
			goto IL_0082;
		}

		public void ClearMetaStates(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0008;
			}
			goto IL_0216;
			IL_0216:
			num = 15;
			goto IL_0008;
			IL_0008:
			Dictionary<AnimSkillPoseRange, bool> dictionary6 = default;
			Dictionary<AnimSetWarpTargetOffset, bool> dictionary2 = default;
			Dictionary<AnimSetAgainstOffset, bool> dictionary = default;
			while (true)
			{
				Dictionary<AnimSetWarpTargetOffset, bool> dictionary3;
				Dictionary<AnimSetAgainstOffset, bool> dictionary4;
				Dictionary<AnimSkillPoseRange, bool> dictionary5;
				switch (num)
				{
				case 9:
					dictionary6.Clear();
					dictionary3 = clip.motionWarpTriggeredStates;
					if (TraceRt.On)
					{
						dictionary2 = dictionary3;
						num = 16;
						continue;
					}
					goto IL_027a;
				case 13:
					dictionary4 = dictionary;
					TraceRt.WS((156336729));
					goto IL_0292;
				case 2:
					dictionary5 = dictionary6;
					TraceRt.WS((162621878));
					goto IL_0262;
				case 1:
					if (clip.cachedMoveComp != null)
					{
						num = 14;
						continue;
					}
					goto IL_01e9;
				case 7:
					if (clip.cachedSkillComp != null)
					{
						num = 10;
						continue;
					}
					goto IL_0231;
				case 11:
					dictionary5 = clip.skillPoseTriggeredStates;
					if (TraceRt.On)
					{
						dictionary6 = dictionary5;
						num = 2;
						continue;
					}
					goto IL_0262;
				case 8:
					if (CLIP_PlayAnimationHandler.HasActive<AnimSetWarpTargetOffset>((Dictionary<AnimSetWarpTargetOffset, bool>)(clip.motionWarpTriggeredStates)))
					{
						num = 1;
						continue;
					}
					goto IL_01e9;
				case 16:
					dictionary3 = dictionary2;
					TraceRt.WS((ExprUtility.Xor((224956544), (125475271))));
					goto IL_027a;
				case 15:
					if (CLIP_PlayAnimationHandler.HasActive<AnimSkillPoseRange>((Dictionary<AnimSkillPoseRange, bool>)(clip.skillPoseTriggeredStates)))
					{
						num = 7;
						continue;
					}
					goto IL_0231;
				case 0:
					((SimpleMoveComponent)(clip.cachedMoveComp)).SelfAgainstOffset = (TSVector.zero);
					goto IL_0118;
				case 3:
					dictionary2.Clear();
					dictionary4 = clip.againstOffsetTriggeredStates;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 13;
						continue;
					}
					goto IL_0292;
				case 14:
					((SimpleMoveComponent)(clip.cachedMoveComp)).SelfPosOffset = (TSVector.zero);
					goto IL_01e9;
				case 10:
					((SkillComponent)(clip.cachedSkillComp)).PoseDirection = (EPoseDirection)(0);
					goto IL_0231;
				case 6:
					if (clip.cachedMoveComp != null)
					{
						num = 0;
						continue;
					}
					goto IL_0118;
				case 5:
					if (CLIP_PlayAnimationHandler.HasActive<AnimSetAgainstOffset>((Dictionary<AnimSetAgainstOffset, bool>)(clip.againstOffsetTriggeredStates)))
					{
						num = 6;
						continue;
					}
					goto IL_0118;
				case 4:
					{
						dictionary.Clear();
						return;
					}
					IL_027a:
					dictionary2 = dictionary3;
					num = 3;
					continue;
					IL_01e9:
					num = 5;
					continue;
					IL_0118:
					num = 11;
					continue;
					IL_0262:
					dictionary6 = dictionary5;
					num = 9;
					continue;
					IL_0292:
					dictionary = dictionary4;
					num = 4;
					continue;
					IL_0231:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((102786585));
			goto IL_0216;
		}

		private static bool HasActive<TKey>(Dictionary<TKey, bool> states)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((1190844651), (1529268195))));
			}
			foreach (KeyValuePair<TKey, bool> state in states)
			{
				if (state.Value)
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void AnimMetaUpdate(CLIP_PlayAnimation clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_000c;
			IL_000c:
			CAnimation cAnimation = default;
			object obj = default;
			CAnimationPrefix cAnimationPrefix = default;
			FP fP = default;
			AnimationMeta value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cAnimation = ((CLIP_PlayAnimation)(clip)).animConf;
					if (cAnimation == null)
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					if (obj == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((CAnimationPrefix)(cAnimationPrefix)).TryLoadMeta();
					goto IL_00a5;
				case 1:
					if (clip == null)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					fP = time;
					cAnimationPrefix = ((CLIP_PlayAnimation)(clip)).animPrefixConf;
					if (cAnimationPrefix != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a5;
				case 3:
				{
					int key = ((CAnimation)(cAnimation)).AnimId;
					if (!cAnimationPrefix.AnimMeta.TryGetValue(key, out value) || value == null)
					{
						return;
					}
					num = 5;
					continue;
				}
				case 5:
					{
						((CLIP_PlayAnimationHandler)(this)).UpdateCachedComponents((CLIP_PlayAnimation)(clip));
						((CLIP_PlayAnimationHandler)(this)).ProcessClipCollection_AnimSkillPoseRange((CLIP_PlayAnimation)(clip), (List<AnimSkillPoseRange>)(value.skillPoseRangeClips), (Dictionary<AnimSkillPoseRange, bool>)(clip.skillPoseTriggeredStates), (fP));
						((CLIP_PlayAnimationHandler)(this)).ProcessClipCollection_AnimSetWarpTargetOffset((CLIP_PlayAnimation)(clip), (List<AnimSetWarpTargetOffset>)(value.motionWarpOffsetClips), (Dictionary<AnimSetWarpTargetOffset, bool>)(clip.motionWarpTriggeredStates), (fP));
						((CLIP_PlayAnimationHandler)(this)).ProcessClipCollection_AnimSetAgainstOffset((CLIP_PlayAnimation)(clip), (List<AnimSetAgainstOffset>)(value.againstOffsetClips), (Dictionary<AnimSetAgainstOffset, bool>)(clip.againstOffsetTriggeredStates), (fP));
						((CLIP_PlayAnimationHandler)(this)).QueueMetaPresentation((CLIP_PlayAnimation)(clip), (time), (AnimationMeta)(value));
						return;
					}
					IL_00a5:
					obj = cAnimationPrefix?.AnimMeta;
					num = 6;
					continue;
				}
				break;
			}
			int num2 = 289988075;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0054;
		}

		private void ProcessClipCollection_AnimSkillPoseRange(CLIP_PlayAnimation AniClip, List<AnimSkillPoseRange> clips, Dictionary<AnimSkillPoseRange, bool> triggeredStates, FP currentTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0051;
			IL_0051:
			num = 0;
			goto IL_0009;
			IL_0009:
			bool flag = default;
			AnimSkillPoseRange current = default;
			FP fP = default;
			Dictionary<AnimSkillPoseRange, bool> dictionary2 = default;
			AnimSkillPoseRange animSkillPoseRange2 = default;
			int num5 = default;
			FP fP2 = default;
			bool flag2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (clips != null)
					{
						goto IL_003f;
					}
					return;
				case 1:
				{
					List<AnimSkillPoseRange>.Enumerator enumerator = clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								Dictionary<AnimSkillPoseRange, bool> dictionary;
								AnimSkillPoseRange animSkillPoseRange;
								int num4;
								int num2;
								switch (num)
								{
								case 10:
									flag = triggeredStates.GetValueOrDefault(current, (byte)(0) != 0);
									num = ((currentTime) >= (fP) ? 11 : 3);
									continue;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 7:
									dictionary = dictionary2;
									animSkillPoseRange = animSkillPoseRange2;
									num4 = num5;
									TraceRt.WS((280817598));
									goto IL_02af;
								case 6:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									((CLIP_PlayAnimationHandler)(this)).SkillPoseRange_Enter((AnimSkillPoseRange)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_0222;
								case 4:
									dictionary = triggeredStates;
									animSkillPoseRange = current;
									num4 = (flag ? 1 : 0);
									if (TraceRt.On)
									{
										num5 = num4;
										animSkillPoseRange2 = animSkillPoseRange;
										dictionary2 = dictionary;
										num = 7;
										continue;
									}
									goto IL_02af;
								case 9:
									dictionary2[animSkillPoseRange2] = (byte)num5 != 0;
									break;
								case 11:
									num2 = ((currentTime) < (fP2) ? 1 : 0);
									goto IL_028f;
								case 0:
									if (((flag2 ? 1 : 0) == 0) & flag)
									{
										num = 5;
										continue;
									}
									goto IL_0222;
								case 5:
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									((CLIP_PlayAnimationHandler)(this)).SkillPoseRange_Exit((AnimSkillPoseRange)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_0222;
								case 8:
									flag2 = (byte)num3 != 0;
									num = ((flag2 && !flag) ? 6 : 0);
									continue;
								case 3:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_028f;
								default:
									{
										current = enumerator.Current;
										(fP, fP2) = ((CLIP_PlayAnimationHandler)(this)).GetTimeRange((AnimMetaExtra)(current));
										if (!(fP2) <= ((0)))
										{
											num = 10;
											continue;
										}
										break;
									}
									IL_02af:
									num5 = num4;
									animSkillPoseRange2 = animSkillPoseRange;
									dictionary2 = dictionary;
									num = 9;
									continue;
									IL_0222:
									num = 4;
									continue;
									IL_028f:
									num3 = num2;
									num = 8;
									continue;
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
				break;
				IL_003f:
				num = 1;
			}
			int num6 = 163372954;
			long serializedValue = currentTime._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0051;
		}

		private void ProcessClipCollection_AnimSetAgainstOffset(CLIP_PlayAnimation AniClip, List<AnimSetAgainstOffset> clips, Dictionary<AnimSetAgainstOffset, bool> triggeredStates, FP currentTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0039;
			IL_0039:
			num = 0;
			goto IL_0009;
			IL_0009:
			Dictionary<AnimSetAgainstOffset, bool> dictionary2 = default;
			AnimSetAgainstOffset animSetAgainstOffset2 = default;
			int num3 = default;
			bool flag = default;
			int num4 = default;
			bool flag2 = default;
			AnimSetAgainstOffset current = default;
			FP fP2 = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (clips != null)
					{
						goto IL_0030;
					}
					return;
				case 2:
				{
					List<AnimSetAgainstOffset>.Enumerator enumerator = clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 5;
							while (true)
							{
								Dictionary<AnimSetAgainstOffset, bool> dictionary;
								AnimSetAgainstOffset animSetAgainstOffset;
								int num2;
								int num5;
								switch (num)
								{
								case 2:
									dictionary = dictionary2;
									animSetAgainstOffset = animSetAgainstOffset2;
									num2 = num3;
									TraceRt.WS((ExprUtility.Add((-1621639009), (-2143125027))));
									goto IL_02af;
								case 3:
									flag = (byte)num4 != 0;
									num = ((!flag || flag2) ? 11 : 7);
									continue;
								case 6:
									dictionary = triggeredStates;
									animSetAgainstOffset = current;
									num2 = (flag2 ? 1 : 0);
									if (TraceRt.On)
									{
										num3 = num2;
										animSetAgainstOffset2 = animSetAgainstOffset;
										dictionary2 = dictionary;
										num = 2;
										continue;
									}
									goto IL_02af;
								case 4:
									flag2 = (byte)(0) != 0;
									((CLIP_PlayAnimationHandler)(this)).AgainstOffset_Exit((AnimSetAgainstOffset)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_011c;
								case 7:
									flag2 = (byte)(1) != 0;
									((CLIP_PlayAnimationHandler)(this)).AgainstOffset_Enter((AnimSetAgainstOffset)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_011c;
								case 10:
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_028f;
								case 8:
									dictionary2[animSetAgainstOffset2] = (byte)num3 != 0;
									break;
								case 0:
									num5 = ((currentTime) < (fP2) ? 1 : 0);
									goto IL_028f;
								default:
									current = enumerator.Current;
									(fP, fP2) = ((CLIP_PlayAnimationHandler)(this)).GetTimeRange((AnimMetaExtra)(current));
									if (!(fP2) <= ((0)))
									{
										num = 9;
										continue;
									}
									break;
								case 9:
									flag2 = triggeredStates.GetValueOrDefault(current, (byte)(0) != 0);
									num = ((currentTime) >= (fP) ? 0 : 10);
									continue;
								case 11:
									if (((flag ? 1 : 0) == 0) & flag2)
									{
										num = 4;
										continue;
									}
									goto IL_011c;
								case 5:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									IL_011c:
									num = 6;
									continue;
									IL_02af:
									num3 = num2;
									animSetAgainstOffset2 = animSetAgainstOffset;
									dictionary2 = dictionary;
									num = 8;
									continue;
									IL_028f:
									num4 = num5;
									num = 3;
									continue;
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
				break;
				IL_0030:
				num = 2;
			}
			int num6 = 417791171;
			long serializedValue = currentTime._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0039;
		}

		private void ProcessClipCollection_AnimSetWarpTargetOffset(CLIP_PlayAnimation AniClip, List<AnimSetWarpTargetOffset> clips, Dictionary<AnimSetWarpTargetOffset, bool> triggeredStates, FP currentTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0040;
			IL_0040:
			num = 2;
			goto IL_0009;
			IL_0009:
			FP fP2 = default;
			Dictionary<AnimSetWarpTargetOffset, bool> dictionary2 = default;
			AnimSetWarpTargetOffset animSetWarpTargetOffset2 = default;
			int num3 = default;
			bool flag = default;
			AnimSetWarpTargetOffset current = default;
			FP fP = default;
			bool flag2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clips != null)
					{
						goto IL_001e;
					}
					return;
				case 0:
				{
					List<AnimSetWarpTargetOffset>.Enumerator enumerator = clips.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								int num4;
								Dictionary<AnimSetWarpTargetOffset, bool> dictionary;
								AnimSetWarpTargetOffset animSetWarpTargetOffset;
								int num2;
								switch (num)
								{
								case 0:
									num4 = ((currentTime) < (fP2) ? 1 : 0);
									goto IL_0289;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 4;
									continue;
								case 3:
									dictionary = dictionary2;
									animSetWarpTargetOffset = animSetWarpTargetOffset2;
									num2 = num3;
									TraceRt.WS((ExprUtility.Xor((-1483408528), (-1279844889))));
									goto IL_02a9;
								case 8:
									flag = (byte)(1) != 0;
									((CLIP_PlayAnimationHandler)(this)).MotionWarpOffset_Enter((AnimSetWarpTargetOffset)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_00f1;
								case 6:
									dictionary2[animSetWarpTargetOffset2] = (byte)num3 != 0;
									break;
								case 9:
									flag = triggeredStates.GetValueOrDefault(current, (byte)(0) != 0);
									num = ((currentTime) >= (fP) ? 0 : 5);
									continue;
								case 1:
									flag2 = (byte)num5 != 0;
									num = ((flag2 && !flag) ? 8 : 10);
									continue;
								case 10:
									if (((flag2 ? 1 : 0) == 0) & flag)
									{
										num = 7;
										continue;
									}
									goto IL_00f1;
								case 7:
									flag = (byte)(0) != 0;
									((CLIP_PlayAnimationHandler)(this)).MotionWarpOffset_Exit((AnimSetWarpTargetOffset)(current), (CLIP_PlayAnimation)(AniClip));
									goto IL_00f1;
								case 5:
									num4 = 0;
									goto IL_0289;
								default:
									current = enumerator.Current;
									(fP, fP2) = ((CLIP_PlayAnimationHandler)(this)).GetTimeRange((AnimMetaExtra)(current));
									if (!(fP2) <= ((0)))
									{
										num = 9;
										continue;
									}
									break;
								case 11:
									{
										dictionary = triggeredStates;
										animSetWarpTargetOffset = current;
										num2 = (flag ? 1 : 0);
										if (TraceRt.On)
										{
											num3 = num2;
											animSetWarpTargetOffset2 = animSetWarpTargetOffset;
											dictionary2 = dictionary;
											num = 3;
											continue;
										}
										goto IL_02a9;
									}
									IL_00f1:
									num = 11;
									continue;
									IL_02a9:
									num3 = num2;
									animSetWarpTargetOffset2 = animSetWarpTargetOffset;
									dictionary2 = dictionary;
									num = 6;
									continue;
									IL_0289:
									num5 = num4;
									num = 1;
									continue;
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
				break;
				IL_001e:
				num = 0;
			}
			int num6 = ExprUtility.Multiply((-1657388805), (-136093));
			long serializedValue = currentTime._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0040;
		}

		private (FP startTime, FP endTime) GetTimeRange(AnimMetaExtra clip)
		{
			return (startTime: clip.StartTime, endTime: clip.EndTime);
		}

		private void UpdateCachedComponents(CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_007c;
			IL_007c:
			num = 15;
			goto IL_000b;
			IL_000b:
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			object obj2 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation4 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation9 = default;
			Unit unit2 = default;
			Unit unit = default;
			CLIP_PlayAnimation cLIP_PlayAnimation8 = default;
			object obj8 = default;
			object obj6 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation5 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation12 = default;
			object obj10 = default;
			IActor actor2 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation6 = default;
			object obj = default;
			while (true)
			{
				CLIP_PlayAnimation cLIP_PlayAnimation3;
				object obj4;
				CLIP_PlayAnimation cLIP_PlayAnimation7;
				object obj7;
				CLIP_PlayAnimation cLIP_PlayAnimation2;
				object obj3;
				object obj5;
				CLIP_PlayAnimation cLIP_PlayAnimation10;
				Unit unit3;
				CLIP_PlayAnimation cLIP_PlayAnimation11;
				object obj9;
				switch (num)
				{
				case 6:
					cLIP_PlayAnimation.cachedMoveComp = (SimpleMoveComponent)obj2;
					return;
				case 16:
					cLIP_PlayAnimation3 = cLIP_PlayAnimation4;
					obj4 = null;
					goto IL_023c;
				case 7:
					cLIP_PlayAnimation9.cachedUnit = unit2;
					if (unit == null)
					{
						cLIP_PlayAnimation4 = clip;
						num = 16;
					}
					else
					{
						cLIP_PlayAnimation4 = clip;
						num = 10;
					}
					continue;
				case 4:
					cLIP_PlayAnimation7 = cLIP_PlayAnimation8;
					obj7 = obj8;
					if (TraceRt.On)
					{
						obj6 = obj7;
						cLIP_PlayAnimation5 = cLIP_PlayAnimation7;
						num = 0;
						continue;
					}
					goto IL_025a;
				case 13:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation12;
					obj3 = obj10;
					if (TraceRt.On)
					{
						obj2 = obj3;
						cLIP_PlayAnimation = cLIP_PlayAnimation2;
						num = 11;
						continue;
					}
					goto IL_02a1;
				case 1:
					obj5 = ((IActor)(actor2)).Parent();
					goto IL_01f8;
				case 12:
					cLIP_PlayAnimation10 = cLIP_PlayAnimation9;
					unit3 = unit2;
					TraceRt.WO((unit3), (425880003));
					goto IL_0213;
				case 2:
					cLIP_PlayAnimation11 = cLIP_PlayAnimation6;
					obj9 = null;
					goto IL_0283;
				case 0:
					cLIP_PlayAnimation7 = cLIP_PlayAnimation5;
					obj7 = obj6;
					TraceRt.WO((obj7), (0x1F07F5F7 ^ 294094819));
					goto IL_025a;
				case 17:
					cLIP_PlayAnimation11 = cLIP_PlayAnimation6;
					obj9 = ((Entity)(unit)).GetComponent<SimpleMoveComponent>();
					goto IL_0283;
				case 3:
					cLIP_PlayAnimation10 = clip;
					unit3 = unit;
					if (TraceRt.On)
					{
						unit2 = unit3;
						cLIP_PlayAnimation9 = cLIP_PlayAnimation10;
						num = 12;
						continue;
					}
					goto IL_0213;
				case 15:
				{
					IActor actor = ((ActionClip)(clip)).actor;
					if (actor == null)
					{
						actor2 = actor;
						num = 5;
					}
					else
					{
						actor2 = actor;
						num = 1;
					}
					continue;
				}
				case 8:
					cLIP_PlayAnimation5.cachedSkillComp = (SkillComponent)obj6;
					if (unit == null)
					{
						cLIP_PlayAnimation6 = clip;
						num = 2;
					}
					else
					{
						cLIP_PlayAnimation6 = clip;
						num = 17;
					}
					continue;
				case 11:
					cLIP_PlayAnimation2 = cLIP_PlayAnimation;
					obj3 = obj2;
					TraceRt.WO((obj3), (362294205));
					goto IL_02a1;
				case 5:
					obj5 = null;
					goto IL_01f8;
				case 10:
					cLIP_PlayAnimation3 = cLIP_PlayAnimation4;
					obj4 = ((Entity)(unit)).GetComponent<SkillComponent>();
					goto IL_023c;
				case 14:
					{
						unit = obj as Unit;
						if (clip.cachedUnit != unit)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_02a1:
					obj2 = obj3;
					cLIP_PlayAnimation = cLIP_PlayAnimation2;
					num = 6;
					continue;
					IL_025a:
					obj6 = obj7;
					cLIP_PlayAnimation5 = cLIP_PlayAnimation7;
					num = 8;
					continue;
					IL_023c:
					obj8 = obj4;
					cLIP_PlayAnimation8 = cLIP_PlayAnimation3;
					num = 4;
					continue;
					IL_0283:
					obj10 = obj9;
					cLIP_PlayAnimation12 = cLIP_PlayAnimation11;
					num = 13;
					continue;
					IL_0213:
					unit2 = unit3;
					cLIP_PlayAnimation9 = cLIP_PlayAnimation10;
					num = 7;
					continue;
					IL_01f8:
					obj = obj5;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((322767518));
			goto IL_007c;
		}

		public void SkillPoseRange_Enter(AnimSkillPoseRange skillPoseRange, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((SkillComponent)(clip.cachedSkillComp)).PoseDirection = (EPoseDirection)((int)skillPoseRange.poseDirection);
					return;
				case 0:
					if (clip.cachedSkillComp != null && skillPoseRange != null)
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((265648763));
			goto IL_0024;
		}

		public void SkillPoseRange_Exit(AnimSkillPoseRange skillPoseRange, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			KeyValuePair<AnimSkillPoseRange, bool> current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (clip.cachedSkillComp != null)
					{
						goto IL_001c;
					}
					return;
				case 2:
				{
					bool flag = (byte)(0) != 0;
					Dictionary<AnimSkillPoseRange, bool>.Enumerator enumerator = clip.skillPoseTriggeredStates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ad:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (current.Value)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto end_IL_0082;
								default:
									current = enumerator.Current;
									if (current.Key != skillPoseRange)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0082;
								}
								goto IL_00ad;
								continue;
								end_IL_0082:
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
					if (!flag)
					{
						switch (0)
						{
						}
						((SkillComponent)(clip.cachedSkillComp)).PoseDirection = (EPoseDirection)(0);
					}
					return;
				}
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((70815241));
			goto IL_0051;
		}

		public void AgainstOffset_Enter(AnimSetAgainstOffset againstOffsetOffset, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.cachedMoveComp != null && againstOffsetOffset != null)
					{
						goto IL_001c;
					}
					return;
				case 1:
					((SimpleMoveComponent)(clip.cachedMoveComp)).SelfAgainstOffset = (againstOffsetOffset.AgainstOffset);
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((318287045));
			goto IL_0054;
		}

		public void AgainstOffset_Exit(AnimSetAgainstOffset againstOffsetOffset, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 0;
			goto IL_0008;
			IL_0008:
			KeyValuePair<AnimSetAgainstOffset, bool> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (clip.cachedMoveComp != null)
					{
						goto IL_005a;
					}
					return;
				case 2:
				{
					bool flag = (byte)(0) != 0;
					Dictionary<AnimSetAgainstOffset, bool>.Enumerator enumerator = clip.againstOffsetTriggeredStates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009a:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0082;
									}
									num = 2;
									continue;
								default:
									current = enumerator.Current;
									if (current.Key != againstOffsetOffset)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (current.Value)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									flag = (byte)(1) != 0;
									goto end_IL_0082;
								}
								goto IL_009a;
								continue;
								end_IL_0082:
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
					if (!flag)
					{
						switch (0)
						{
						}
						((SimpleMoveComponent)(clip.cachedMoveComp)).SelfAgainstOffset = (TSVector.zero);
					}
					return;
				}
				}
				break;
				IL_005a:
				num = 2;
			}
			TraceRt.E0((34005253));
			goto IL_0052;
		}

		public void MotionWarpOffset_Enter(AnimSetWarpTargetOffset motionWarpOffset, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (clip.cachedMoveComp != null && motionWarpOffset != null)
					{
						goto IL_001c;
					}
					return;
				case 0:
					((SimpleMoveComponent)(clip.cachedMoveComp)).SelfPosOffset = (motionWarpOffset.MotionWarpOffset);
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((437993304));
			goto IL_0024;
		}

		public void MotionWarpOffset_Exit(AnimSetWarpTargetOffset motionWarpOffset, CLIP_PlayAnimation clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			KeyValuePair<AnimSetWarpTargetOffset, bool> current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (clip.cachedMoveComp != null)
					{
						goto IL_004c;
					}
					return;
				case 0:
				{
					bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Dictionary<AnimSetWarpTargetOffset, bool>.Enumerator enumerator = clip.motionWarpTriggeredStates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a5:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									flag = (byte)(1) != 0;
									goto end_IL_0085;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0085;
								default:
									current = enumerator.Current;
									if (current.Key != motionWarpOffset)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (current.Value)
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00a5;
								continue;
								end_IL_0085:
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
					if (!flag)
					{
						switch (0)
						{
						}
						((SimpleMoveComponent)(clip.cachedMoveComp)).SelfPosOffset = (TSVector.zero);
					}
					return;
				}
				}
				break;
				IL_004c:
				num = 0;
			}
			TraceRt.E0((511769646));
			goto IL_0054;
		}

		static CLIP_PlayAnimationHandler()
		{
			string[] array = new string[ExprUtility.Add((2138361805), (-2138361779))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "";
			array[1] = "_B";
			array[2] = "_C";
			array[3] = "_D";
			array[4] = "_E";
			array[5] = "_F";
			array[6] = "_G";
			array[7] = "_H";
			array[8] = "_I";
			array[9] = "_J";
			array[10] = "_K";
			array[11] = "_L";
			array[12] = "_M";
			array[13] = "_N";
			array[14] = "_O";
			array[0x7FE0CA88 ^ 2145438343] = "_P";
			array[16] = "_Q";
			array[17] = "_R";
			array[18] = "_S";
			array[19] = "_T";
			array[20] = "_U";
			array[ExprUtility.Add((-225272162), (225272183))] = "_V";
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = "_W";
			array[23] = "_X";
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = "_Y";
			array[ExprUtility.Xor((1470916642), (1470916667))] = "_Z";
			MorphVariantSuffixes = array;
		}
	}
}
