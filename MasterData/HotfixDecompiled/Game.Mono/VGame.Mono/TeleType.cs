namespace VGame.Mono
{
	[ExecuteInEditMode]
	public class TeleType : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <StartTypeText>d__13 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public TeleType <>4__this;

			private int <totalVisibleCharacters>5__2;

			private int <counter>5__3;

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
			public <StartTypeText>d__13(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				TeleType teleType = default;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 9:
						<>1__state = -1;
						((TMP_Text)(teleType.m_textMeshPro)).text = (string)(teleType.m_label);
						<>2__current = new WaitForSeconds(1908845755);
						<>1__state = 2;
						return (byte)(1) != 0;
					case 8:
						num = 12;
						break;
					case 3:
					{
						int num3 = <counter>5__3 % (<totalVisibleCharacters>5__2 + ExprUtility.Xor((-2097817526), (-2097817525)));
						((TMP_Text)(teleType.m_textMeshPro)).maxVisibleCharacters = (num3);
						if (num3 >= <totalVisibleCharacters>5__2)
						{
							num = 7;
							break;
						}
						goto IL_010d;
					}
					case 5:
						action();
						goto case 8;
					case 10:
					{
						<>1__state = -1;
						((TMP_Text)(teleType.m_textMeshPro)).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						<totalVisibleCharacters>5__2 = ((TMP_Text)(teleType.m_textMeshPro)).textInfo.characterCount;
						<counter>5__3 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						goto IL_00ee;
					}
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					default:
					{
						int num2 = <>1__state;
						teleType = <>4__this;
						num = num2 switch
						{
							0 => 10, 
							3 => 11, 
							1 => 9, 
							2 => 6, 
							_ => 0, 
						};
						break;
					}
					case 1:
						<counter>5__3 = ExprUtility.Add((<counter>5__3), (1));
						<>2__current = new WaitForSeconds(teleType.m_printDelay);
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 6:
					{
						<>1__state = -1;
						Action printCompleted = teleType.PrintCompleted;
						if (printCompleted == null)
						{
							action = printCompleted;
							num = 8;
						}
						else
						{
							action = printCompleted;
							num = 5;
						}
						break;
					}
					case 7:
						<>2__current = new WaitForSeconds(1908845755);
						<>1__state = 1;
						return (byte)(1) != 0;
					case 12:
						if (!teleType.loop)
						{
							num = 2;
							break;
						}
						goto IL_010d;
					case 11:
						{
							<>1__state = -1;
							goto IL_00ee;
						}
						IL_010d:
						num = 1;
						break;
						IL_00ee:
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

		private TMP_Text m_textMeshPro;

		private string m_label;

		private IEnumerator m_enumerator;

		[SerializeField]
		private float m_printDelay = 365246041;

		private const float m_defaultPrintDelay = 0.02f;

		public Action PrintCompleted;

		public string serializedLabel;

		private bool loop;

		private void Awake()
		{
			m_textMeshPro = ((UnityEngine.Component)(this)).GetComponent<TMP_Text>();
			((TMP_Text)(m_textMeshPro)).enableWordWrapping = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			m_enumerator = ((TeleType)(this)).StartTypeText();
		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					loop = (byte)(1) != 0;
					((TeleType)(this)).TypeText((string)(serializedLabel), (m_printDelay));
					return;
				}
				if (!string.IsNullOrEmpty(serializedLabel))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			((MonoBehaviour)(this)).StopCoroutine((IEnumerator)(m_enumerator));
		}

		public void TypeText(string text, float printDelay = -1f)
		{
			int num = 2;
			TeleType teleType = default;
			TeleType teleType3 = default;
			float printDelay2 = default;
			while (true)
			{
				TeleType teleType2;
				float num2;
				switch (num)
				{
				case 5:
					((TeleType)(this)).Skip();
					return;
				default:
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					num = 0;
					break;
				case 3:
					teleType2 = teleType;
					num2 = 365246041;
					goto IL_00d7;
				case 4:
					teleType2 = teleType;
					num2 = printDelay;
					goto IL_00d7;
				case 1:
					teleType3.m_printDelay = printDelay2;
					m_label = text;
					((TMP_Text)(m_textMeshPro)).text = (string)(text);
					((TMP_Text)(m_textMeshPro)).maxVisibleCharacters = (2147483647);
					num = ((printDelay <= 1913848805) ? 5 : 6);
					break;
				case 0:
					if (!(printDelay > 1913848805))
					{
						teleType = this;
						num = 3;
					}
					else
					{
						teleType = this;
						num = 4;
					}
					break;
				case 6:
					{
						((TeleType)(this)).Skip();
						m_enumerator = ((TeleType)(this)).StartTypeText();
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(m_enumerator));
						return;
					}
					IL_00d7:
					printDelay2 = num2;
					teleType3 = teleType2;
					num = 1;
					break;
				}
			}
		}

		private void Skip()
		{
			int num = 1;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				((MonoBehaviour)(this)).StopCoroutine((IEnumerator)(m_enumerator));
				((MonoBehaviour)(this)).StopAllCoroutines();
				((TMP_Text)(m_textMeshPro)).maxVisibleCharacters = (2147483647);
				Action printCompleted = PrintCompleted;
				if (printCompleted == null)
				{
					action = printCompleted;
					num = 2;
				}
				else
				{
					action = printCompleted;
					num = 0;
				}
			}
		}

		[IteratorStateMachine(typeof(<StartTypeText>d__13))]
		private IEnumerator StartTypeText()
		{
			return new <StartTypeText>d__13(0)
			{
				<>4__this = this
			};
		}
	}
}
