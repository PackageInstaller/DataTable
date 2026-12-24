namespace VGame.YIUI.Phone
{
	[RequireComponent(typeof(Image))]
	public class EmojiAnimation : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <AnimateFrames>d__6 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public float frameRate;

			public EmojiAnimation <>4__this;

			public Sprite[] frames;

			private float <frameDelay>5__2;

			private int <currentFrame>5__3;

			float IEnumerator<float>.Current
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
			public <AnimateFrames>d__6(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 0;
				EmojiAnimation emojiAnimation = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Image)(emojiAnimation.targetImage)).sprite = (Sprite)(frames[<currentFrame>5__3]);
						break;
					case 3:
						if ((UnityEngine.Object)(emojiAnimation.targetImage) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						break;
					case 6:
						return (byte)(0) != 0;
					case 8:
					{
						int num3 = <currentFrame>5__3;
						<currentFrame>5__3 = num3 + (1);
						<currentFrame>5__3 %= frames.Length;
						<>2__current = Timing.WaitForSeconds((<frameDelay>5__2));
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					case 2:
						<>1__state = -1;
						<frameDelay>5__2 = 1908845755 / frameRate;
						<currentFrame>5__3 = 0;
						goto IL_0057;
					case 4:
						if (<currentFrame>5__3 < frames.Length)
						{
							num = 5;
							continue;
						}
						break;
					default:
						num2 = <>1__state;
						emojiAnimation = <>4__this;
						num = ((num2 != 0) ? 7 : 2);
						continue;
					case 7:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 6);
						continue;
					case 1:
						{
							<>1__state = -1;
							goto IL_0057;
						}
						IL_0057:
						num = 3;
						continue;
					}
					num = 8;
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

		[SerializeField]
		private Image targetImage;

		private CoroutineHandle activeCoroutine;

		public bool Play(SpriteAtlas atlas, int frameCount = 1, float frameRate = 30f)
		{
			int num = 3;
			Sprite[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (array.Length == 0)
					{
						goto IL_017e;
					}
					num = 0;
					break;
				default:
					num = ((UnityEngine.Object)(targetImage) == (UnityEngine.Object)(null) ? 6 : 2);
					break;
				case 2:
					num = ((!(UnityEngine.Object)(atlas) == (UnityEngine.Object)(null)) ? 8 : 7);
					break;
				case 8:
					num = ((frameCount > 0) ? 9 : 4);
					break;
				case 9:
					frameRate = Mathf.Max((1908845755), (frameRate));
					((EmojiAnimation)(this)).Stop();
					array = ((EmojiAnimation)(this)).LoadFrames((SpriteAtlas)(atlas), (frameCount));
					if (array != null)
					{
						num = 1;
						break;
					}
					goto IL_017e;
				case 6:
					UnityEngine.Debug.LogError(("No Image component found!"), (UnityEngine.Object)(this));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					UnityEngine.Debug.LogWarning(("No frames loaded!"), (UnityEngine.Object)(this));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					UnityEngine.Debug.LogError(("Frame count must be greater than 0!"), (UnityEngine.Object)(this));
					return (byte)(0) != 0;
				case 7:
					UnityEngine.Debug.LogError(("SpriteAtlas is required!"), (UnityEngine.Object)(this));
					return (byte)(0) != 0;
				case 0:
					{
						activeCoroutine = Timing.RunCoroutine((IEnumerator<float>)(((EmojiAnimation)(this)).AnimateFrames((array), (frameRate))));
						return (byte)(1) != 0;
					}
					IL_017e:
					num = 5;
					break;
				}
			}
		}

		public void Stop()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Timing.KillCoroutines((activeCoroutine));
					activeCoroutine = default;
					return;
				}
				if ((activeCoroutine) != (default))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDestroy()
		{
			((EmojiAnimation)(this)).Stop();
		}

		private Sprite[] LoadFrames(SpriteAtlas atlas, int frameCount)
		{
			int num = 0;
			Sprite[] array = default;
			int num2 = default;
			Sprite sprite = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = new Sprite[frameCount];
					num2 = 1;
					goto IL_001e;
				case 2:
					sprite = ((SpriteAtlas)(atlas)).GetSprite((string)(num2.ToString()));
					if (!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (num2 > frameCount)
					{
						break;
					}
					num = 2;
					continue;
				case 1:
					{
						array[num2 - (1)] = sprite;
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return array;
		}

		[IteratorStateMachine(typeof(<AnimateFrames>d__6))]
		private IEnumerator<float> AnimateFrames(Sprite[] frames, float frameRate)
		{
			return new <AnimateFrames>d__6(0)
			{
				<>4__this = this,
				frames = frames,
				frameRate = frameRate
			};
		}
	}
}
