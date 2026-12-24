namespace VGame.YIUI.Phone
{
	public sealed class Node_PhoneInfo : Node_PhoneInfoBase
	{
		[CompilerGenerated]
		private sealed class <DisplayTextCoroutine>d__19 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Node_PhoneInfo <>4__this;

			public int dialogId;

			private int <i>5__2;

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
			public <DisplayTextCoroutine>d__19(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 8;
				Node_PhoneInfo node_PhoneInfo = default;
				ulong num2 = default;
				DialogueText dialogueText = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((<i>5__2 >= node_PhoneInfo._currentFullText.Length) ? 3 : 9);
						break;
					case 2:
						<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_022c;
					default:
					{
						int num4 = <>1__state;
						node_PhoneInfo = <>4__this;
						num = num4 switch
						{
							2 => 1, 
							1 => 11, 
							0 => 14, 
							_ => 6, 
						};
						break;
					}
					case 9:
					{
						TextMeshProUGUI textMeshProUGUI = ((Node_PhoneInfoBase)(node_PhoneInfo)).u_ComText_DuringContentTextMeshProUGUI;
						((TMP_Text)(textMeshProUGUI)).text = (string)(((TMP_Text)(textMeshProUGUI)).text + node_PhoneInfo._currentFullText[<i>5__2]);
						<>2__current = Timing.WaitForSeconds((279876685));
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					case 4:
						((Node_PhoneInfo)(node_PhoneInfo)).CompleteCurrentText();
						return (byte)(0) != 0;
					case 10:
						num2 = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((DialogueText)(dialogueText)).WwiseID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
						if (num2 != 0L)
						{
							num = 0;
							break;
						}
						goto IL_0250;
					case 12:
					{
						string currentFullText = EscapeCharUtil.ToEscape((string)(((DialogueText)(dialogueText)).Dialogue));
						node_PhoneInfo._currentFullText = currentFullText;
						if (node_PhoneInfo._playContent != null)
						{
							num = 13;
							break;
						}
						goto IL_0244;
					}
					case 11:
						<>1__state = -1;
						num = (node_PhoneInfo._isDisplaying ? 7 : 4);
						break;
					case 7:
					{
						int num3 = <i>5__2;
						<i>5__2 = num3 + (1);
						goto IL_022c;
					}
					case 6:
						return (byte)(0) != 0;
					case 14:
						<>1__state = -1;
						node_PhoneInfo._isDisplaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((TMP_Text)(((Node_PhoneInfoBase)(node_PhoneInfo)).u_ComText_DuringContentTextMeshProUGUI)).text = (string)("");
						node_PhoneInfo._currentDialogId = dialogId;
						dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((dialogId), (cfg.ip_character.IPCharacterEnum)(0));
						((Node_PhoneInfo)(node_PhoneInfo)).StopSoundInsList((((byte)(1))) != 0);
						if (!string.IsNullOrEmpty(((DialogueText)(dialogueText)).WwiseID))
						{
							num = 10;
							break;
						}
						goto IL_0250;
					case 3:
						node_PhoneInfo._isDisplaying = (byte)(0) != 0;
						<>2__current = Timing.WaitForSeconds((1908845755));
						<>1__state = 2;
						return (byte)(1) != 0;
					case 0:
						((VGameAudioManager)(VGameAudioManager.Instance)).RegisterCompleteCallback((num2), (System.Action)(new System.Action(node_PhoneInfo.<DisplayTextCoroutine>b__19_0)));
						node_PhoneInfo._sndInstanceList.Add(num2);
						goto IL_0250;
					case 13:
						node_PhoneInfo._playContent(dialogId);
						goto IL_0244;
					case 1:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_022c:
						num = 5;
						break;
						IL_0244:
						num = 2;
						break;
						IL_0250:
						num = 12;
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

		private List<int> _content;

		private int _contentIndex;

		private CoroutineHandle _displayCoroutine;

		private bool _isDisplaying;

		private System.Action _finishCall;

		private Action<int> _playContent;

		private string _currentFullText = string.Empty;

		private int _currentDialogId;

		private List<ulong> _sndInstanceList = new List<ulong>();

		protected override void Initialize()
		{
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
			switch (0)
			{
			default:
			{
				List<ulong>.Enumerator enumerator = _sndInstanceList.GetEnumerator();
				try
				{
					ulong current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((current));
								break;
							default:
								current = enumerator.Current;
								if (current != 0L)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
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

		public void InitPhoneInfo(System.Action finishCall, Action<int> playContent)
		{
			_finishCall = finishCall;
			_playContent = playContent;
		}

		public void UnInitPhoneInfo()
		{
			_finishCall = null;
			_playContent = null;
		}

		public void SetContent(List<int> content)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					_displayCoroutine = Timing.RunCoroutine((IEnumerator<float>)(((Node_PhoneInfo)(this)).DisplayTextCoroutine((_content[ExprUtility.Multiply((-1691519837), (0))]))), (GameObject)(OwnerGameObject));
					return;
				case 0:
					if (_content.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				_content = content;
				_contentIndex = 0;
				((Node_PhoneInfo)(this)).StopCurCoroutine();
				if (_content != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void CloseDuring()
		{
			((Node_PhoneInfo)(this)).SetContent((List<int>)(null));
			((Node_PhoneInfo)(this)).StopSoundInsList((((byte)(1))) != 0);
			((Node_PhoneInfo)(this)).FinishContent();
			((Node_PhoneInfo)(this)).ClearText();
		}

		public void StopSoundInsList(bool clearCallback = false)
		{
			switch (0)
			{
			}
			List<ulong>.Enumerator enumerator = _sndInstanceList.GetEnumerator();
			try
			{
				ulong current = default;
				while (true)
				{
					IL_00ae:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							current = enumerator.Current;
							if (current == 0L)
							{
								break;
							}
							if (clearCallback)
							{
								num = 3;
								continue;
							}
							goto IL_00b9;
						case 3:
							((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((current));
							goto IL_00b9;
						case 2:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((current), (((byte)(1))) != 0);
							break;
						case 0:
							{
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							}
							IL_00b9:
							num = 2;
							continue;
						}
						goto IL_00ae;
						continue;
						end_IL_002e:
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
			switch (0)
			{
			}
			_sndInstanceList.Clear();
		}

		[IteratorStateMachine(typeof(<DisplayTextCoroutine>d__19))]
		private IEnumerator<float> DisplayTextCoroutine(int dialogId)
		{
			return new <DisplayTextCoroutine>d__19(0)
			{
				<>4__this = this,
				dialogId = dialogId
			};
		}

		private void CompleteCurrentText()
		{
			((Node_PhoneInfo)(this)).StopCurCoroutine();
			((TMP_Text)(((Node_PhoneInfoBase)(this)).u_ComText_DuringContentTextMeshProUGUI)).text = (string)(_currentFullText);
		}

		private void PlayContent(int contentIndex)
		{
						goto __obf_state_409_default;
			__obf_state_409_default:
				if (_content != null)
				{
					goto __obf_state_409_2;
				}
				return;
			__obf_state_409_2:
				if (contentIndex < 0)
				{
					return;
				}
				goto __obf_state_409_3;
			__obf_state_409_3:
				if (contentIndex >= _content.Count)
				{
					return;
				}
				goto __obf_state_409_0;
			__obf_state_409_0:
				_contentIndex = contentIndex;
				((Node_PhoneInfo)(this)).StopCurCoroutine();
				_displayCoroutine = Timing.RunCoroutine((IEnumerator<float>)(((Node_PhoneInfo)(this)).DisplayTextCoroutine((_content[contentIndex]))), (GameObject)(OwnerGameObject));
				return;


		}

		public void PlayNextContent()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Node_PhoneInfo)(this)).PlayContent((_contentIndex));
					return;
				default:
					num = ((!_isDisplaying) ? 4 : 1);
					break;
				case 1:
					((Node_PhoneInfo)(this)).CompleteCurrentText();
					return;
				case 4:
					_contentIndex = ExprUtility.Add((_contentIndex), (1));
					num = ((_contentIndex < _content.Count) ? 2 : 3);
					break;
				case 3:
					((Node_PhoneInfo)(this)).FinishContent();
					return;
				}
			}
		}

		private void FinishContent()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action();
					return;
				}
				_isDisplaying = (byte)(0) != 0;
				System.Action finishCall = _finishCall;
				if (finishCall == null)
				{
					action = finishCall;
					num = 1;
				}
				else
				{
					action = finishCall;
					num = 0;
				}
			}
		}

		private void ClearText()
		{
			((TMP_Text)(((Node_PhoneInfoBase)(this)).u_ComText_DuringContentTextMeshProUGUI)).text = (string)(string.Empty);
		}

		public void StopAndReset()
		{
			((Node_PhoneInfo)(this)).StopCurCoroutine();
			_contentIndex = 0;
			_currentFullText = string.Empty;
			((Node_PhoneInfo)(this)).ClearText();
		}

		public void StopCurCoroutine()
		{
						goto __obf_state_410_default;
			__obf_state_410_0:
				Timing.KillCoroutines((_displayCoroutine));
				goto IL_0047;
			__obf_state_410_default:
				if (_isDisplaying)
				{
					goto __obf_state_410_0;
				}
				goto IL_0047;
			__obf_state_410_2:
				{
					_isDisplaying = (byte)(0) != 0;
					return;
				}
			IL_0047:
				goto __obf_state_410_2;


		}
	}
}
