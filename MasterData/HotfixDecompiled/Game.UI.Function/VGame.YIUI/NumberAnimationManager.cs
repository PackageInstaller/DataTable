namespace VGame.YIUI
{
	public static class NumberAnimationManager
	{
		private class AnimationData
		{
			public float currentValue;

			public float targetValue;

			public float speed;

			public string format;

			public Coroutine coroutine;
		}

		[CompilerGenerated]
		private sealed class <AnimationCoroutine>d__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TextMeshProUGUI textComponent;

			public AnimationData data;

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
			public <AnimationCoroutine>d__4(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 6;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						num = ((num2 != 0) ? 8 : 4);
						break;
					case 2:
						NumberAnimationManager.RemoveAnimation((TextMeshProUGUI)(textComponent));
						return (byte)(0) != 0;
					case 3:
					{
						float num3 = data.speed * Time.deltaTime;
						data.currentValue = Mathf.MoveTowards((data.currentValue), (data.targetValue), (num3));
						NumberAnimationManager.UpdateTextDisplay((TextMeshProUGUI)(textComponent), (data.currentValue), (string)(data.format));
						<>2__current = null;
						<>1__state = 1;
						return (byte)(1) != 0;
					}
					case 9:
						num = ((!(UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null)) ? 3 : 2);
						break;
					case 4:
						<>1__state = -1;
						goto IL_004a;
					case 8:
						num = ((num2 != (1)) ? 1 : 7);
						break;
					case 0:
						num = (Mathf.Approximately((data.currentValue), (data.targetValue)) ? 5 : 9);
						break;
					case 7:
						<>1__state = -1;
						goto IL_004a;
					case 5:
						{
							data.currentValue = data.targetValue;
							NumberAnimationManager.UpdateTextDisplay((TextMeshProUGUI)(textComponent), (data.currentValue), (string)(data.format));
							NumberAnimationManager.RemoveAnimation((TextMeshProUGUI)(textComponent));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_004a:
						num = 0;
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

		private static Dictionary<TextMeshProUGUI, AnimationData> animationDict = new Dictionary<TextMeshProUGUI, AnimationData>();

		public static void StartNumberAnimation(TextMeshProUGUI textComponent, float startValue, float targetValue, float speed, string format = "F0")
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (animationDict.ContainsKey(textComponent))
					{
						num = 0;
						break;
					}
					goto IL_00a4;
				case 3:
					if (((GameObject)(((UnityEngine.Component)(textComponent)).gameObject)).activeInHierarchy)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					UnityEngine.Debug.LogError(("TextMeshProUGUI组件不能为空！"));
					return;
				case 0:
					NumberAnimationManager.StopAnimation((TextMeshProUGUI)(textComponent));
					goto IL_00a4;
				default:
					num = ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null) ? 4 : 3);
					break;
				case 1:
					{
						AnimationData animationData = new AnimationData
						{
							currentValue = startValue,
							targetValue = targetValue,
							speed = speed,
							format = format
						};
						NumberAnimationManager.UpdateTextDisplay((TextMeshProUGUI)(textComponent), (animationData.currentValue), (string)(animationData.format));
						animationData.coroutine = ((MonoBehaviour)(textComponent)).StartCoroutine((IEnumerator)(NumberAnimationManager.AnimationCoroutine((TextMeshProUGUI)(textComponent), (NumberAnimationManager.AnimationData)(animationData))));
						animationDict.Add(textComponent, animationData);
						return;
					}
					IL_00a4:
					num = 1;
					break;
				}
			}
		}

		public static void StartNumberAnimationWithDuration(TextMeshProUGUI textComponent, float startValue, float targetValue, float duration, string format = "F0")
		{
			int num = 1;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((duration <= 1913848805) ? 4 : 3);
					break;
				case 0:
					((TMP_Text)(textComponent)).text = (string)(targetValue.ToString(format));
					return;
				case 6:
					if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					num3 = Mathf.Abs((ExprUtility.Subtract((targetValue), (startValue))));
					num = ((!(num3 <= 1913848805)) ? 5 : 6);
					break;
				case 2:
					((TMP_Text)(textComponent)).text = (string)(targetValue.ToString(format));
					return;
				case 4:
					UnityEngine.Debug.LogError(("持续时间必须大于0！"));
					if (!(UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 5:
				{
					float num2 = num3 / duration;
					NumberAnimationManager.StartNumberAnimation((TextMeshProUGUI)(textComponent), (startValue), (targetValue), (num2), (string)(format));
					return;
				}
				}
			}
		}

		[IteratorStateMachine(typeof(<AnimationCoroutine>d__4))]
		private static IEnumerator AnimationCoroutine(TextMeshProUGUI textComponent, AnimationData data)
		{
			return new <AnimationCoroutine>d__4(0)
			{
				textComponent = textComponent,
				data = data
			};
		}

		public static void EndAnimationImmediately(TextMeshProUGUI textComponent)
		{
			AnimationData value = default;
						goto __obf_state_11_default;
			__obf_state_11_2:
				if (animationDict.TryGetValue(textComponent, out value))
				{
					goto __obf_state_11_0;
				}
				return;
			__obf_state_11_0:
				value.currentValue = value.targetValue;
				NumberAnimationManager.UpdateTextDisplay((TextMeshProUGUI)(textComponent), (value.currentValue), (string)(value.format));
				NumberAnimationManager.StopAnimation((TextMeshProUGUI)(textComponent));
				return;
			__obf_state_11_default:
				if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_11_2;
				}
				return;


		}

		private static void StopAnimation(TextMeshProUGUI textComponent)
		{
			AnimationData value = default;
						goto __obf_state_12_default;
			__obf_state_12_4:
				if (animationDict.TryGetValue(textComponent, out value))
				{
					goto __obf_state_12_0;
				}
				return;
			__obf_state_12_1:
				((MonoBehaviour)(textComponent)).StopCoroutine((Coroutine)(value.coroutine));
				goto IL_0086;
			__obf_state_12_3:
				animationDict.Remove(textComponent);
				return;
			__obf_state_12_0:
				if (value.coroutine != null)
				{
					goto __obf_state_12_1;
				}
				goto IL_0086;
			__obf_state_12_default:
				{
					if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
					{
						goto __obf_state_12_4;
					}
					return;
				}
			IL_0086:
				goto __obf_state_12_3;


		}

		private static void RemoveAnimation(TextMeshProUGUI textComponent)
		{
						goto __obf_state_13_default;
			__obf_state_13_1:
				if (animationDict.ContainsKey(textComponent))
				{
					goto __obf_state_13_2;
				}
				return;
			__obf_state_13_default:
				if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_13_1;
				}
				return;
			__obf_state_13_2:
				animationDict.Remove(textComponent);
				return;


		}

		private static void UpdateTextDisplay(TextMeshProUGUI textComponent, float value, string format)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(textComponent)).text = (string)(value.ToString(format));
					return;
				}
				if ((UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool IsAnimating(TextMeshProUGUI textComponent)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return animationDict.ContainsKey(textComponent);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!(UnityEngine.Object)(textComponent) != (UnityEngine.Object)(null)) ? 1 : 2);
			}
		}
	}
}
