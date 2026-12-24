namespace RedBlueGames.Tools.TextTyper
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public sealed class TextTyper : MonoBehaviour
	{
		[Serializable]
		public class CharacterPrintedEvent : UnityEvent<string>
		{
		}

		private class TypableCharacter
		{
			public char Char { get; set; }

			public float Delay { get; set; }

			public bool IsSprite { get; set; }

			public override string ToString()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((TextTyper.TypableCharacter)(this)).Char.ToString();
					}
					if (!((TextTyper.TypableCharacter)(this)).IsSprite)
					{
						num = 1;
						continue;
					}
					return "Sprite";
				}
			}
		}

		[CompilerGenerated]
		private sealed class <TypeTextCharByChar>d__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TextTyper <>4__this;

			private int <numPrintedCharacters>5__2;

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
			public <TypeTextCharByChar>d__22(int <>1__state)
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
				TextTyper textTyper = default;
				Action action2 = default;
				TypableCharacter typableCharacter = default;
				Action<string> action = default;
				while (true)
				{
					switch (num)
					{
					case 16:
						num = ((<numPrintedCharacters>5__2 >= textTyper.charactersToType.Count) ? 4 : 6);
						break;
					case 12:
						num = (textTyper.useUnscaledTime ? 14 : 15);
						break;
					case 5:
						num = 13;
						break;
					case 4:
					{
						textTyper.typeTextCoroutine = null;
						Action printCompleted = textTyper.PrintCompleted;
						if (printCompleted == null)
						{
							action2 = printCompleted;
							num = 5;
						}
						else
						{
							action2 = printCompleted;
							num = 11;
						}
						break;
					}
					case 2:
						<>1__state = -1;
						goto IL_016d;
					case 7:
						<>1__state = -1;
						<numPrintedCharacters>5__2 = 0;
						goto IL_00d6;
					case 3:
					{
						int num3 = <numPrintedCharacters>5__2 + (1);
						<numPrintedCharacters>5__2 = num3;
						goto IL_00d6;
					}
					case 11:
						action2();
						goto case 5;
					case 9:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 10:
						num = 12;
						break;
					case 8:
						<>1__state = -1;
						goto IL_016d;
					default:
					{
						int num2 = <>1__state;
						textTyper = <>4__this;
						num = num2 switch
						{
							1 => 2, 
							0 => 7, 
							2 => 8, 
							_ => 9, 
						};
						break;
					}
					case 14:
						<>2__current = new WaitForSecondsRealtime(((TextTyper.TypableCharacter)(typableCharacter)).Delay);
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 15:
						<>2__current = new WaitForSeconds(((TextTyper.TypableCharacter)(typableCharacter)).Delay);
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 1:
						action(typableCharacter.ToString());
						goto case 10;
					case 6:
					{
						((TMP_Text)(((TextTyper)(textTyper)).TextComponent)).maxVisibleCharacters = (<numPrintedCharacters>5__2 + ExprUtility.Xor((-2097817526), (-2097817525)));
						((TextTyper)(textTyper)).UpdateMeshAndAnims();
						typableCharacter = textTyper.charactersToType[<numPrintedCharacters>5__2];
						Action<string> characterPrinted = textTyper.CharacterPrinted;
						if (characterPrinted == null)
						{
							action = characterPrinted;
							num = 10;
						}
						else
						{
							action = characterPrinted;
							num = 1;
						}
						break;
					}
					case 13:
						{
							return (byte)(0) != 0;
						}
						IL_00d6:
						num = 16;
						break;
						IL_016d:
						num = 3;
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

		private const float PrintDelaySetting = 0.02f;

		private const float PunctuationDelayMultiplier = 8f;

		private static readonly List<char> punctutationCharacters = new List<char>
		{
			(char)ExprUtility.Xor((-1358065151), (-1358065105)),
			(char)(44),
			(char)(33),
			(char)(63)
		};

		[SerializeField]
		[Tooltip("The library of ShakePreset animations that can be used by this component.")]
		private ShakeLibrary shakeLibrary;

		[SerializeField]
		[Tooltip("The library of CurvePreset animations that can be used by this component.")]
		private CurveLibrary curveLibrary;

		[SerializeField]
		[Tooltip("If set, the typer will type text even if the game is paused (Time.timeScale = 0)")]
		private bool useUnscaledTime;

		public Action PrintCompleted;

		[Tooltip("Event called when a character is printed. Inteded for audio callbacks.")]
		public Action<string> CharacterPrinted;

		private TextMeshProUGUI textComponent;

		private float defaultPrintDelay;

		private List<TypableCharacter> charactersToType;

		private List<TextAnimation> animations;

		private Coroutine typeTextCoroutine;

		public bool IsTyping => typeTextCoroutine != null;

		private TextMeshProUGUI TextComponent
		{
			get
			{
								goto __obf_state_22_default;
				__obf_state_22_2:
					textComponent = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
					goto IL_0052;
				__obf_state_22_default:
					if ((UnityEngine.Object)(textComponent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_22_2;
					}
					goto IL_0052;
				__obf_state_22_1:
					{
						return textComponent;
					}
				IL_0052:
					goto __obf_state_22_1;


			}
		}

		public void TypeText(string text, float printDelay = -1f, ET.Scene clientScene = null)
		{
			int num = 7;
			TextTyper textTyper3 = default;
			float num4 = default;
			TextTyper textTyper2 = default;
			TextAnimation[] array = default;
			int num2 = default;
			while (true)
			{
				TextTyper textTyper;
				float num3;
				switch (num)
				{
				case 5:
					typeTextCoroutine = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((TextTyper)(this)).TypeTextCharByChar((string)(text), (ET.Scene)(clientScene))));
					return;
				case 3:
					textTyper3.defaultPrintDelay = num4;
					((TextTyper)(this)).ProcessTags((string)(text), (ET.Scene)(clientScene));
					((TMP_TextInfo)(((TMP_Text)(((TextTyper)(this)).TextComponent)).textInfo)).ClearMeshInfo((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((TextTyper)(this)).TextComponent)).text = (string)(TextTagParser.RemoveCustomTags((string)(TextTagParser.ReplaceContextWithCustomTags((string)(text), (ET.Scene)(clientScene)))));
					num = ((!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy) ? 4 : 5);
					break;
				case 1:
					textTyper = textTyper2;
					num3 = 365246041;
					goto IL_01ba;
				case 0:
					if (!(printDelay > 1913848805))
					{
						textTyper2 = this;
						num = 1;
					}
					else
					{
						textTyper2 = this;
						num = 8;
					}
					break;
				default:
					((TextTyper)(this)).CleanupCoroutine();
					array = ((UnityEngine.Component)(this)).GetComponents<TextAnimation>();
					num2 = 0;
					goto IL_0054;
				case 8:
					textTyper = textTyper2;
					num3 = printDelay;
					goto IL_01ba;
				case 2:
					num = ((num2 < array.Length) ? 6 : 0);
					break;
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(array[num2]));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0054;
				case 4:
					{
						((TMP_Text)(((TextTyper)(this)).TextComponent)).maxVisibleCharacters = (2147483647);
						return;
					}
					IL_01ba:
					num4 = num3;
					textTyper3 = textTyper;
					num = 3;
					break;
					IL_0054:
					num = 2;
					break;
				}
			}
		}

		public void TypeTextImmediately(string text, ET.Scene clientScene)
		{
			int num = 3;
			TextAnimation[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(array[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0044;
				case 0:
					num = ((num2 < array.Length) ? 1 : 2);
					break;
				default:
					((TextTyper)(this)).CleanupCoroutine();
					array = ((UnityEngine.Component)(this)).GetComponents<TextAnimation>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0044;
				case 2:
					{
						((TextTyper)(this)).ProcessTags((string)(text), (ET.Scene)(clientScene));
						((TMP_TextInfo)(((TMP_Text)(((TextTyper)(this)).TextComponent)).textInfo)).ClearMeshInfo((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((TMP_Text)(((TextTyper)(this)).TextComponent)).text = (string)(TextTagParser.RemoveCustomTags((string)(TextTagParser.ReplaceContextWithCustomTags((string)(text), (ET.Scene)(clientScene)))));
						((TMP_Text)(((TextTyper)(this)).TextComponent)).maxVisibleCharacters = (ExprUtility.Multiply((1818923289), (1456587991)));
						return;
					}
					IL_0044:
					num = 0;
					break;
				}
			}
		}

		public void Skip()
		{
			int num = 1;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				((TextTyper)(this)).CleanupCoroutine();
				((TMP_Text)(((TextTyper)(this)).TextComponent)).maxVisibleCharacters = (ExprUtility.Multiply((1818923289), (1456587991)));
				((TextTyper)(this)).UpdateMeshAndAnims();
				Action printCompleted = PrintCompleted;
				if (printCompleted == null)
				{
					action = printCompleted;
					num = 0;
				}
				else
				{
					action = printCompleted;
					num = 2;
				}
			}
		}

		public bool IsSkippable()
		{
			return ((TextTyper)(this)).IsTyping;
		}

		private void CleanupCoroutine()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(typeTextCoroutine));
					typeTextCoroutine = null;
					return;
				}
				if (typeTextCoroutine != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[IteratorStateMachine(typeof(<TypeTextCharByChar>d__22))]
		private IEnumerator TypeTextCharByChar(string text, ET.Scene clientScene)
		{
			return new <TypeTextCharByChar>d__22(0)
			{
				<>4__this = this
			};
		}

		private void UpdateMeshAndAnims()
		{
			int num2 = default;
						goto __obf_state_23_default;
			__obf_state_23_2:
				((TextAnimation)(animations[num2])).AnimateAllChars();
				num2 += 1;
				goto IL_009f;
			__obf_state_23_default:
				((TMP_Text)(((TextTyper)(this)).TextComponent)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_009f;
			__obf_state_23_1:
				{
					if (num2 >= animations.Count)
					{
						return;
					}
					goto __obf_state_23_2;
				}
			IL_009f:
				goto __obf_state_23_1;


		}

		private void ProcessTags(string text, ET.Scene clientScene)
		{
			switch (0)
			{
			default:
			{
				charactersToType = new List<TypableCharacter>();
				animations = new List<TextAnimation>();
				List<TextTagParser.TextSymbol> list = TextTagParser.CreateSymbolListFromText((string)(text));
				int num = 0;
				int num2 = 0;
				string text2 = "";
				float num3 = defaultPrintDelay;
				List<TextTagParser.TextSymbol>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					string text3 = default;
					int num5 = default;
					TextTagParser.TextSymbol current = default;
					TypableCharacter typableCharacter = default;
					TextAnimation textAnimation = default;
					while (true)
					{
						int num4 = 22;
						while (true)
						{
							switch (num4)
							{
							case 2:
								text3 = ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_GetPlayerName, string>((new Evt_GetPlayerName
								{
									clientScene = clientScene
								}));
								num5 = 0;
								goto IL_033c;
							default:
								current = enumerator.Current;
								if (((TextTagParser.TextSymbol)(current)).IsTag)
								{
									num4 = 23;
									continue;
								}
								goto IL_0442;
							case 6:
								((TextTyper.TypableCharacter)(typableCharacter)).Char = (char)((((TextTagParser.TextSymbol)(current)).Character));
								goto IL_0596;
							case 14:
								num2 = num;
								text2 = ((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).Parameter;
								break;
							case 0:
								if (num5 >= text3.Length)
								{
									break;
								}
								num4 = 7;
								continue;
							case 5:
								if (((TextTagParser.TextSymbol)(current)).IsReplacedWithSprite)
								{
									num4 = 4;
									continue;
								}
								goto IL_018f;
							case 19:
								num4 = ((!((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).IsClosingTag) ? 27 : 21);
								continue;
							case 8:
								textAnimation = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<ShakeAnimation>();
								((ShakeAnimation)((ShakeAnimation)textAnimation)).LoadPreset((ShakeLibrary)(shakeLibrary), (string)(text2));
								goto IL_0412;
							case 16:
								((TextAnimation)(textAnimation)).UseUnscaledTime = ((useUnscaledTime ? ((byte)1) : ((byte)0))) != 0;
								((TextAnimation)(textAnimation)).SetCharsToAnimate((num2), (ExprUtility.Subtract((num), (1))));
								((Behaviour)(textAnimation)).enabled = (((byte)(1))) != 0;
								animations.Add(textAnimation);
								break;
							case 11:
								num4 = ((!(((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).TagType == "delay")) ? 9 : 19);
								continue;
							case 10:
								textAnimation = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CurveAnimation>();
								((CurveAnimation)((CurveAnimation)textAnimation)).LoadPreset((CurveLibrary)(curveLibrary), (string)(text2));
								goto IL_0412;
							case 20:
								num += ExprUtility.Xor((-2097817526), (-2097817525));
								typableCharacter = new TypableCharacter();
								if (((TextTagParser.TextSymbol)(current)).IsTag)
								{
									num4 = 5;
									continue;
								}
								goto IL_018f;
							case 18:
								if (((TextTyper)(this)).IsAnimationCurve((string)(text2)))
								{
									num4 = 10;
									continue;
								}
								goto IL_0412;
							case 15:
								textAnimation = null;
								num4 = ((!((TextTyper)(this)).IsAnimationShake((string)(text2))) ? 18 : 8);
								continue;
							case 9:
								if (!(((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).TagType == "anim"))
								{
									num4 = 26;
									continue;
								}
								goto IL_058a;
							case 12:
								charactersToType.Add(typableCharacter);
								break;
							case 23:
								if (!((TextTagParser.TextSymbol)(current)).IsReplacedWithSprite)
								{
									num4 = 11;
									continue;
								}
								goto IL_0442;
							case 22:
								if (enumerator.MoveNext())
								{
									num4 = 17;
									continue;
								}
								return;
							case 3:
							{
								TypableCharacter typableCharacter3 = typableCharacter;
								((TextTyper.TypableCharacter)(typableCharacter3)).Delay = (((TextTyper.TypableCharacter)(typableCharacter3)).Delay * -2021744766);
								goto IL_044e;
							}
							case 27:
								num3 = ((TextTagParser.TextSymbol)(current)).GetFloatParameter((defaultPrintDelay));
								break;
							case 26:
								if (((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).TagType == "animation")
								{
									goto IL_058a;
								}
								num4 = 13;
								continue;
							case 1:
								((TextTyper.TypableCharacter)(typableCharacter)).Delay = (num3);
								if (punctutationCharacters.Contains(((TextTagParser.TextSymbol)(current)).Character))
								{
									num4 = 3;
									continue;
								}
								goto IL_044e;
							case 21:
								num3 = defaultPrintDelay;
								break;
							case 13:
								if (!(((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).TagType == "pn"))
								{
									num4 = 24;
									continue;
								}
								if (clientScene != null)
								{
									num4 = 2;
									continue;
								}
								break;
							case 4:
								((TextTyper.TypableCharacter)(typableCharacter)).IsSprite = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								goto IL_0596;
							case 7:
							{
								num = ExprUtility.Add((num), (1));
								TypableCharacter typableCharacter2 = new TypableCharacter();
								((TextTyper.TypableCharacter)(typableCharacter2)).Char = (char)((text3[num5]));
								((TextTyper.TypableCharacter)(typableCharacter2)).Delay = (num3);
								charactersToType.Add(typableCharacter2);
								num5 += 1;
								goto IL_033c;
							}
							case 25:
								num4 = (((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).IsClosingTag ? 15 : 14);
								continue;
							case 24:
								{
									if (!(((RichTextTag)(((TextTagParser.TextSymbol)(current)).Tag)).TagType == "numeric"))
									{
									}
									break;
								}
								IL_0596:
								num4 = 1;
								continue;
								IL_0412:
								num4 = 16;
								continue;
								IL_044e:
								num4 = 12;
								continue;
								IL_033c:
								num4 = 0;
								continue;
								IL_0442:
								num4 = 20;
								continue;
								IL_058a:
								num4 = 25;
								continue;
								IL_018f:
								num4 = 6;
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
		}

		private bool IsAnimationShake(string animName)
		{
			return ((ShakeLibrary)(shakeLibrary)).ContainsKey((string)(animName));
		}

		private bool IsAnimationCurve(string animName)
		{
			return ((CurveLibrary)(curveLibrary)).ContainsKey((string)(animName));
		}
	}
}
