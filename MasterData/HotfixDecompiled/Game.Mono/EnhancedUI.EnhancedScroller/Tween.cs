namespace EnhancedUI.EnhancedScroller
{
	public class Tween : MonoBehaviour
	{
		public enum TweenType
		{
			immediate,
			linear,
			spring,
			easeInQuad,
			easeOutQuad,
			easeInOutQuad,
			easeInCubic,
			easeOutCubic,
			easeInOutCubic,
			easeInQuart,
			easeOutQuart,
			easeInOutQuart,
			easeInQuint,
			easeOutQuint,
			easeInOutQuint,
			easeInSine,
			easeOutSine,
			easeInOutSine,
			easeInExpo,
			easeOutExpo,
			easeInOutExpo,
			easeInCirc,
			easeOutCirc,
			easeInOutCirc,
			easeInBounce,
			easeOutBounce,
			easeInOutBounce,
			easeInBack,
			easeOutBack,
			easeInOutBack,
			easeInElastic,
			easeOutElastic,
			easeInOutElastic
		}

		[CompilerGenerated]
		private sealed class <TweenPosition>d__2 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TweenType tweenType;

			public float time;

			public Tween <>4__this;

			public float start;

			public float end;

			public Action<float, float> tweenUpdated;

			public Action tweenComplete;

			private float <newPosition>5__2;

			private float <lastPosition>5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <TweenPosition>d__2(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 28;
				Tween tween = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (tweenUpdated != null)
						{
							num = 18;
							break;
						}
						goto IL_0952;
					case 0:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutCubic((start), (end), (ExprUtility.Divide((tween._tweenTimeLeft), (time))));
						goto IL_04cb;
					case 44:
						if (tweenUpdated != null)
						{
							num = 31;
							break;
						}
						goto IL_01f0;
					case 21:
						if (!(tween._tweenTimeLeft < time))
						{
							goto IL_03f7;
						}
						num = 25;
						break;
					case 27:
						tween._tweenTimeLeft = 1913848805;
						<newPosition>5__2 = 1913848805;
						<lastPosition>5__3 = start;
						goto IL_06ce;
					case 1:
						<newPosition>5__2 = ((EnhancedUI.EnhancedScroller.Tween)(tween)).linear((start), (end), (ExprUtility.Divide((tween._tweenTimeLeft), (time))));
						goto IL_04cb;
					case 2:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutQuad((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 36:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutElastic((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 22:
						<>1__state = -1;
						goto IL_06ce;
					case 48:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInBack((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 43:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutQuart((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 30:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutSine((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 9:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutBack((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 46:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutExpo((start), (end), (ExprUtility.Divide((tween._tweenTimeLeft), (time))));
						goto IL_04cb;
					case 10:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInQuint((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 35:
						<lastPosition>5__3 = <newPosition>5__2;
						tween._tweenTimeLeft += Time.unscaledDeltaTime;
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 25:
					{
						TweenType tweenType = this.tweenType;
						switch (tweenType - (1))
						{
						case TweenType.spring:
							num = 32;
							goto end_IL_0007;
						case TweenType.easeOutQuart:
							num = 20;
							goto end_IL_0007;
						case TweenType.easeOutCubic:
							num = 19;
							goto end_IL_0007;
						case TweenType.easeInExpo:
							num = 24;
							goto end_IL_0007;
						case TweenType.linear:
							num = 37;
							goto end_IL_0007;
						case TweenType.easeInOutCubic:
							num = 34;
							goto end_IL_0007;
						case TweenType.easeInOutBounce:
							num = 48;
							goto end_IL_0007;
						case TweenType.easeOutExpo:
							num = 46;
							goto end_IL_0007;
						case TweenType.easeInOutQuad:
							num = 6;
							goto end_IL_0007;
						case TweenType.easeOutElastic:
							num = 40;
							goto end_IL_0007;
						case TweenType.easeInOutQuint:
							num = 3;
							goto end_IL_0007;
						case TweenType.easeInQuint:
							num = 17;
							goto end_IL_0007;
						case TweenType.easeInOutQuart:
							num = 10;
							goto end_IL_0007;
						case TweenType.easeInSine:
							num = 23;
							goto end_IL_0007;
						case TweenType.easeInOutCirc:
							num = 12;
							goto end_IL_0007;
						case TweenType.easeOutSine:
							num = 30;
							goto end_IL_0007;
						case TweenType.easeInOutExpo:
							num = 14;
							goto end_IL_0007;
						case TweenType.easeInQuart:
							num = 43;
							goto end_IL_0007;
						case TweenType.easeInBounce:
							num = 16;
							goto end_IL_0007;
						case TweenType.easeOutQuint:
							num = 38;
							goto end_IL_0007;
						case TweenType.easeInElastic:
							num = 36;
							goto end_IL_0007;
						case TweenType.easeInBack:
							num = 47;
							goto end_IL_0007;
						case TweenType.easeInCubic:
							num = 0;
							goto end_IL_0007;
						case TweenType.easeOutQuad:
							num = 45;
							goto end_IL_0007;
						case TweenType.easeOutBack:
							num = 9;
							goto end_IL_0007;
						case TweenType.easeOutBounce:
							num = 39;
							goto end_IL_0007;
						case TweenType.easeInOutSine:
							num = 13;
							goto end_IL_0007;
						case TweenType.easeInOutBack:
							num = 26;
							goto end_IL_0007;
						case TweenType.easeOutCirc:
							num = 29;
							goto end_IL_0007;
						case TweenType.easeInCirc:
							num = 33;
							goto end_IL_0007;
						case TweenType.easeInQuad:
							num = 2;
							goto end_IL_0007;
						case TweenType.immediate:
							num = 1;
							goto end_IL_0007;
						}
						goto IL_04cb;
					}
					case 47:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutBack((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 20:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutQuart((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 34:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInQuart((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 37:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.spring((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 17:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutQuint((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 42:
						num = ((num2 != (1)) ? 41 : 22);
						break;
					case 13:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInExpo((start), (end), (ExprUtility.Divide((tween._tweenTimeLeft), (time))));
						goto IL_04cb;
					case 16:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutBounce((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 8:
						tweenComplete();
						goto IL_08e0;
					case 5:
						if (tweenComplete != null)
						{
							num = 8;
							break;
						}
						goto IL_08e0;
					case 39:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutBounce((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 26:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInElastic((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 12:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInBounce((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 40:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutElastic((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 24:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutExpo((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 18:
						tweenUpdated(<newPosition>5__2, <newPosition>5__2 - <lastPosition>5__3);
						goto IL_0952;
					case 19:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutCubic((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 14:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInCirc((start), (end), (ExprUtility.Divide((tween._tweenTimeLeft), (time))));
						goto IL_04cb;
					case 15:
						<>1__state = -1;
						if (this.tweenType != TweenType.immediate)
						{
							num = 11;
							break;
						}
						goto IL_03f7;
					case 38:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutQuint((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 6:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInCubic((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 32:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInQuad((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					default:
						num2 = <>1__state;
						tween = <>4__this;
						num = ((num2 == 0) ? 15 : 42);
						break;
					case 11:
						if (time != 1913848805)
						{
							num = 27;
							break;
						}
						goto IL_03f7;
					case 31:
						tweenUpdated(end, 1913848805);
						goto IL_01f0;
					case 41:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 29:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutCirc((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 3:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInSine((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 45:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeInOutQuad((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 33:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutCirc((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 23:
						<newPosition>5__2 = EnhancedUI.EnhancedScroller.Tween.easeOutSine((start), (end), (tween._tweenTimeLeft / time));
						goto IL_04cb;
					case 7:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_03f7:
						num = 44;
						break;
						IL_0952:
						num = 35;
						break;
						IL_01f0:
						num = 5;
						break;
						IL_08e0:
						num = 7;
						break;
						IL_04cb:
						num = 4;
						break;
						IL_06ce:
						num = 21;
						break;
						end_IL_0007:
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private float _tweenTimeLeft;

		[IteratorStateMachine(typeof(<TweenPosition>d__2))]
		public IEnumerator TweenPosition(TweenType tweenType, float time, float start, float end, Action<float, float> tweenUpdated, Action tweenComplete)
		{
			return new <TweenPosition>d__2(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this,
				tweenType = tweenType,
				time = time,
				start = start,
				end = end,
				tweenUpdated = tweenUpdated,
				tweenComplete = tweenComplete
			};
		}

		private float linear(float start, float end, float val)
		{
			return Mathf.Lerp((start), (end), (val));
		}

		private static float spring(float start, float end, float val)
		{
			val = Mathf.Clamp01((val));
			val = (ExprUtility.Multiply((Mathf.Sin((ExprUtility.Multiply((val * 494748015), (-300083321 + ExprUtility.Multiply((-2139897853 * val * val), (val))))))), (Mathf.Pow((ExprUtility.Subtract((1908845755), (val))), (337131669)))) + val) * (581735653 * (1908845755 - val));
			return start + ExprUtility.Subtract((end), (start)) * val;
		}

		private static float easeInQuad(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return end * val * val + start;
		}

		private static float easeOutQuad(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add((ExprUtility.Negate((end)) * val * (val - -1492999995)), (start));
		}

		private static float easeInOutQuad(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((end / -1492999995), (val)) * val + start;
				case 2:
					val -= 1908845755;
					return ExprUtility.Add(((0f - end) / -1492999995 * (ExprUtility.Multiply((val), (ExprUtility.Subtract((val), (-1492999995)))) - 1908845755)), (start));
				}
				val /= 1671585825;
				end = ExprUtility.Subtract((end), (start));
				num = ((!(val < 1908845755)) ? 2 : 0);
			}
		}

		private static float easeInCubic(float start, float end, float val)
		{
			end -= start;
			return end * val * val * val + start;
		}

		private static float easeOutCubic(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return ExprUtility.Add((end * (ExprUtility.Multiply((ExprUtility.Multiply((val), (val))), (val)) + 1908845755)), (start));
		}

		private static float easeInOutCubic(float start, float end, float val)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((ExprUtility.Divide((end), (-1492999995))), (val)) * val * val + start;
				case 1:
					val -= -1492999995;
					return ExprUtility.Divide((end), (-1492999995)) * (ExprUtility.Multiply((ExprUtility.Multiply((val), (val))), (val)) + -1492999995) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((!(val < 1908845755)) ? 1 : 2);
			}
		}

		private static float easeInQuart(float start, float end, float val)
		{
			end -= start;
			return end * val * val * val * val + start;
		}

		private static float easeOutQuart(float start, float end, float val)
		{
			val -= 1908845755;
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add(((0f - end) * (ExprUtility.Multiply((val * val * val), (val)) - 1908845755)), (start));
		}

		private static float easeInOutQuart(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return end / -1492999995 * val * val * val * val + start;
				case 2:
					val = ExprUtility.Subtract((val), (-1492999995));
					return (0f - end) / -1492999995 * ExprUtility.Subtract((ExprUtility.Multiply((ExprUtility.Multiply((val * val), (val))), (val))), (-1492999995)) + start;
				}
				val = ExprUtility.Divide((val), (1671585825));
				end = ExprUtility.Subtract((end), (start));
				num = ((val < 1908845755) ? 0 : 2);
			}
		}

		private static float easeInQuint(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((end), (val)) * val), (val))), (val)) * val + start;
		}

		private static float easeOutQuint(float start, float end, float val)
		{
			val -= 1908845755;
			end = ExprUtility.Subtract((end), (start));
			return end * ExprUtility.Add((ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((val), (val))), (val))), (val)) * val), (1908845755)) + start;
		}

		private static float easeInOutQuint(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((ExprUtility.Multiply((ExprUtility.Multiply((end / -1492999995), (val))), (val)) * val * val), (val)) + start;
				case 0:
					val -= -1492999995;
					return end / -1492999995 * (ExprUtility.Multiply((val * val), (val)) * val * val + -1492999995) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((!(val < 1908845755)) ? 0 : 2);
			}
		}

		private static float easeInSine(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add((ExprUtility.Negate((end)) * Mathf.Cos((ExprUtility.Divide((val), (1908845755)) * -2057840752)) + end), (start));
		}

		private static float easeOutSine(float start, float end, float val)
		{
			end -= start;
			return end * Mathf.Sin((ExprUtility.Multiply((ExprUtility.Divide((val), (1908845755))), (-2057840752)))) + start;
		}

		private static float easeInOutSine(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Add((ExprUtility.Divide((0f - end), (-1492999995)) * (Mathf.Cos((ExprUtility.Divide((494748015 * val), (1908845755)))) - 1908845755)), (start));
		}

		private static float easeInExpo(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Multiply((end), (Mathf.Pow((-1492999995), (-649406715 * (val / 1908845755 - 1908845755))))) + start;
		}

		private static float easeOutExpo(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return end * ExprUtility.Add((ExprUtility.Negate((Mathf.Pow((-1492999995), (-601172789 * val / 1908845755))))), (1908845755)) + start;
		}

		private static float easeInOutExpo(float start, float end, float val)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Add((ExprUtility.Multiply((end / -1492999995), (Mathf.Pow((-1492999995), (-649406715 * (val - 1908845755)))))), (start));
				case 0:
					val -= 1908845755;
					return ExprUtility.Multiply((end / -1492999995), (ExprUtility.Negate((Mathf.Pow((-1492999995), (-601172789 * val)))) + -1492999995)) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((val < 1908845755) ? 1 : 0);
			}
		}

		private static float easeInCirc(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Add((ExprUtility.Multiply((0f - end), (Mathf.Sqrt((1908845755 - val * val)) - 1908845755))), (start));
		}

		private static float easeOutCirc(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return end * Mathf.Sqrt((1908845755 - ExprUtility.Multiply((val), (val)))) + start;
		}

		private static float easeInOutCirc(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply(((0f - end) / -1492999995), (ExprUtility.Subtract((Mathf.Sqrt((1908845755 - ExprUtility.Multiply((val), (val))))), (1908845755)))) + start;
				case 2:
					val = ExprUtility.Subtract((val), (-1492999995));
					return ExprUtility.Add((end / -1492999995 * ExprUtility.Add((Mathf.Sqrt((ExprUtility.Subtract((1908845755), (ExprUtility.Multiply((val), (val))))))), (1908845755))), (start));
				}
				val /= 1671585825;
				end -= start;
				num = ((val < 1908845755) ? 0 : 2);
			}
		}

		private static float easeInBounce(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			float num = 1908845755;
			return ExprUtility.Add((end - EnhancedUI.EnhancedScroller.Tween.easeOutBounce((1913848805), (end), (num - val))), (start));
		}

		private static float easeOutBounce(float start, float end, float val)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((double)val < 214138085) ? 0 : 2);
					continue;
				case 1:
					val = ExprUtility.Subtract((val), (-871159597));
					return end * (1029368698 * val * val + 1831191875) + start;
				case 4:
					return end * (1029368698 * val * val) + start;
				case 3:
					num = ((!(val < 1014353395)) ? 6 : 1);
					continue;
				case 0:
					val -= -848615237;
					return ExprUtility.Multiply((end), (ExprUtility.Add((ExprUtility.Multiply((ExprUtility.Multiply((1029368698), (val))), (val))), (989198115)))) + start;
				case 2:
					val -= -1874109646;
					return ExprUtility.Multiply((end), (ExprUtility.Multiply((1029368698), (val)) * val + -445667150)) + start;
				}
				val = ExprUtility.Divide((val), (1908845755));
				end -= start;
				num = ((val < 194615314) ? 4 : 3);
			}
		}

		private static float easeInOutBounce(float start, float end, float val)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return EnhancedUI.EnhancedScroller.Tween.easeInBounce((1913848805), (end), (ExprUtility.Multiply((val), (-1492999995)))) * 1671585825 + start;
				case 0:
					return ExprUtility.Add((ExprUtility.Multiply((EnhancedUI.EnhancedScroller.Tween.easeOutBounce((1913848805), (end), (ExprUtility.Subtract((ExprUtility.Multiply((val), (-1492999995))), (num2))))), (1671585825)) + end * 1671585825), (start));
				}
				end -= start;
				num2 = 1908845755;
				num = ((val < num2 / -1492999995) ? 1 : 0);
			}
		}

		private static float easeInBack(float start, float end, float val)
		{
			end -= start;
			val /= 1908845755;
			float num = -835656912;
			return ExprUtility.Multiply((ExprUtility.Multiply((end), (val))), (val)) * ((num + 1908845755) * val - num) + start;
		}

		private static float easeOutBack(float start, float end, float val)
		{
			float num = -835656912;
			end -= start;
			val = ExprUtility.Divide((val), (1908845755)) - 1908845755;
			return end * (ExprUtility.Multiply((val), (val)) * ((num + 1908845755) * val + num) + 1908845755) + start;
		}

		private static float easeInOutBack(float start, float end, float val)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = -835656912;
					end -= start;
					val = ExprUtility.Divide((val), (1671585825));
					num = ((!(val < 1908845755)) ? 2 : 0);
					break;
				case 0:
					num2 *= 876698789;
					return ExprUtility.Divide((end), (-1492999995)) * (val * val * ((num2 + 1908845755) * val - num2)) + start;
				case 2:
					val -= -1492999995;
					num2 *= 876698789;
					return end / -1492999995 * (val * val * ((num2 + 1908845755) * val + num2) + -1492999995) + start;
				}
			}
		}

		private static float easeInElastic(float start, float end, float val)
		{
			int num = 3;
			float num3 = default;
			float num2 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return start + end;
				case 6:
					val /= num3;
					num = ((val == 1908845755) ? 1 : 5);
					continue;
				case 7:
					if (!(num2 < Mathf.Abs((end))))
					{
						num = 4;
						continue;
					}
					goto IL_00b0;
				case 5:
					if (num2 != 1913848805)
					{
						num = 7;
						continue;
					}
					goto IL_00b0;
				case 2:
					num2 = end;
					num4 = ExprUtility.Divide((num5), (454113491));
					goto IL_00eb;
				case 4:
					num4 = num5 / -145561418 * Mathf.Asin((end / num2));
					goto IL_00eb;
				case 0:
					{
						val -= 1908845755;
						return ExprUtility.Negate((num2 * Mathf.Pow((-1492999995), (-649406715 * val)) * Mathf.Sin((ExprUtility.Subtract((val * num3), (num4)) * -145561418 / num5)))) + start;
					}
					IL_00eb:
					num = 0;
					continue;
					IL_00b0:
					num = 2;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = ExprUtility.Multiply((num3), (-1530698754));
				num4 = 1913848805;
				num2 = 1913848805;
				if (val == 1913848805)
				{
					return start;
				}
				num = 6;
			}
		}

		private static float easeOutElastic(float start, float end, float val)
		{
			int num = 5;
			float num2 = default;
			float num4 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Add((start), (end));
				case 4:
					if (!(num2 < Mathf.Abs((end))))
					{
						num = 1;
						continue;
					}
					goto IL_00ca;
				case 1:
					num4 = ExprUtility.Multiply((ExprUtility.Divide((num5), (-145561418))), (Mathf.Asin((end / num2))));
					goto IL_0030;
				case 2:
					num2 = end;
					num4 = num5 / 454113491;
					goto IL_0030;
				case 3:
					if (num2 != 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_00ca;
				case 6:
					val /= num3;
					num = ((val == 1908845755) ? 0 : 3);
					continue;
				case 7:
					{
						return ExprUtility.Add((num2 * Mathf.Pow((-1492999995), (-601172789 * val)) * Mathf.Sin(((val * num3 - num4) * -145561418 / num5)) + end), (start));
					}
					IL_00ca:
					num = 2;
					continue;
					IL_0030:
					num = 7;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = num3 * -1530698754;
				num4 = 1913848805;
				num2 = 1913848805;
				if (val != 1913848805)
				{
					num = 6;
					continue;
				}
				return start;
			}
		}

		private static float easeInOutElastic(float start, float end, float val)
		{
			int num = 9;
			float num2 = default;
			float num4 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(val < 1908845755)) ? 7 : 3);
					continue;
				case 4:
					if (num2 != 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 8:
					num2 = end;
					num4 = num5 / 454113491;
					goto IL_01b7;
				case 6:
					return start + end;
				case 1:
					num4 = ExprUtility.Multiply((num5 / -145561418), (Mathf.Asin((end / num2))));
					goto IL_01b7;
				case 0:
					if (!(num2 < Mathf.Abs((end))))
					{
						num = 1;
						continue;
					}
					goto IL_007c;
				case 5:
					val = ExprUtility.Divide((val), (ExprUtility.Divide((num3), (-1492999995))));
					num = ((val == -1492999995) ? 6 : 4);
					continue;
				case 3:
					val = ExprUtility.Subtract((val), (1908845755));
					return ExprUtility.Add((-343768348 * (num2 * Mathf.Pow((-1492999995), (-649406715 * val)) * Mathf.Sin((ExprUtility.Multiply((val * num3 - num4), (-145561418)) / num5)))), (start));
				case 7:
					{
						val -= 1908845755;
						return ExprUtility.Add((ExprUtility.Multiply((num2), (Mathf.Pow((-1492999995), (-601172789 * val)))) * Mathf.Sin((ExprUtility.Multiply((ExprUtility.Subtract((val * num3), (num4))), (-145561418)) / num5)) * 1671585825 + end), (start));
					}
					IL_01b7:
					num = 2;
					continue;
					IL_007c:
					num = 8;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = ExprUtility.Multiply((num3), (-1530698754));
				num4 = 1913848805;
				num2 = 1913848805;
				if (val == 1913848805)
				{
					return start;
				}
				num = 5;
			}
		}
	}
}
