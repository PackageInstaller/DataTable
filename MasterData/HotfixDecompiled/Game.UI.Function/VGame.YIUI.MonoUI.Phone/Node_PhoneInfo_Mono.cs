namespace VGame.YIUI.MonoUI.Phone
{
	public class Node_PhoneInfo_Mono : VGameMonoUIBase
	{
		[CompilerGenerated]
		private sealed class <DisplayTextCoroutine>d__21 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public Node_PhoneInfo_Mono <>4__this;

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
			public <DisplayTextCoroutine>d__21(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 14;
				DialogueText dialogueText = default;
				Node_PhoneInfo_Mono node_PhoneInfo_Mono = default;
				ulong num2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
					{
						string currentFullText = EscapeCharUtil.ToEscape((string)(((DialogueText)(dialogueText)).Dialogue));
						node_PhoneInfo_Mono._currentFullText = currentFullText;
						if (node_PhoneInfo_Mono._playContent != null)
						{
							num = 1;
							break;
						}
						goto IL_01ef;
					}
					case 10:
					{
						TextMeshProUGUI u_ComText_DuringContentTextMeshProUGUI = node_PhoneInfo_Mono.u_ComText_DuringContentTextMeshProUGUI;
						((TMP_Text)(u_ComText_DuringContentTextMeshProUGUI)).text = (string)(((TMP_Text)(u_ComText_DuringContentTextMeshProUGUI)).text + node_PhoneInfo_Mono._currentFullText[<i>5__2]);
						<>2__current = Timing.WaitForSeconds((279876685));
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					default:
					{
						int num3 = <>1__state;
						node_PhoneInfo_Mono = <>4__this;
						num = num3 switch
						{
							2 => 12, 
							1 => 6, 
							0 => 11, 
							_ => 13, 
						};
						break;
					}
					case 11:
						<>1__state = -1;
						node_PhoneInfo_Mono._isDisplaying = (byte)(1) != 0;
						((TMP_Text)(node_PhoneInfo_Mono.u_ComText_DuringContentTextMeshProUGUI)).text = (string)("");
						node_PhoneInfo_Mono._currentDialogId = dialogId;
						dialogueText = ((TbDialogue)(((Tables)(CfgManager.tables)).TbDialogue)).Get((dialogId), (cfg.ip_character.IPCharacterEnum)(0));
						((Node_PhoneInfo_Mono)(node_PhoneInfo_Mono)).StopSoundInsList((((byte)(1))) != 0);
						if (!string.IsNullOrEmpty(((DialogueText)(dialogueText)).WwiseID))
						{
							num = 7;
							break;
						}
						goto IL_038d;
					case 0:
						<i>5__2 = 0;
						goto IL_03bd;
					case 6:
						<>1__state = -1;
						num = (node_PhoneInfo_Mono._isDisplaying ? 4 : 5);
						break;
					case 4:
					{
						int num4 = <i>5__2;
						<i>5__2 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_03bd;
					}
					case 8:
						((VGameAudioManager)(VGameAudioManager.Instance)).RegisterCompleteCallback((num2), (System.Action)(new System.Action(node_PhoneInfo_Mono.<DisplayTextCoroutine>b__21_0)));
						node_PhoneInfo_Mono._sndInstanceList.Add(num2);
						goto IL_038d;
					case 2:
						num = ((<i>5__2 >= node_PhoneInfo_Mono._currentFullText.Length) ? 9 : 10);
						break;
					case 9:
						node_PhoneInfo_Mono._isDisplaying = (byte)(0) != 0;
						<>2__current = Timing.WaitForSeconds((1908845755));
						<>1__state = 2;
						return (byte)(1) != 0;
					case 5:
						((Node_PhoneInfo_Mono)(node_PhoneInfo_Mono)).CompleteCurrentText();
						return (byte)(0) != 0;
					case 7:
						num2 = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((DialogueText)(dialogueText)).WwiseID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
						if (num2 != 0L)
						{
							num = 8;
							break;
						}
						goto IL_038d;
					case 1:
						node_PhoneInfo_Mono._playContent(dialogId);
						goto IL_01ef;
					case 13:
						return (byte)(0) != 0;
					case 12:
						{
							<>1__state = -1;
							return (byte)(0) != 0;
						}
						IL_01ef:
						num = 0;
						break;
						IL_038d:
						num = 3;
						break;
						IL_03bd:
						num = 2;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/Node_PhoneInfo_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "Node_PhoneInfo";

		public TextMeshProUGUI u_ComText_DuringContentTextMeshProUGUI;

		private List<int> _content;

		private int _contentIndex;

		private CoroutineHandle _displayCoroutine;

		private bool _isDisplaying;

		private System.Action _finishCall;

		private Action<int> _playContent;

		private string _currentFullText = string.Empty;

		private int _currentDialogId;

		private List<ulong> _sndInstanceList = new List<ulong>();

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
		}

		protected override void OnDestroy()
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
					IL_0063:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((current));
							break;
						default:
							current = enumerator.Current;
							if (current != 0L)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_002e;
						}
						goto IL_0063;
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
			((VGameMonoUIBase)(this)).OnDestroy();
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_content.Count > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					_displayCoroutine = Timing.RunCoroutine((IEnumerator<float>)(((Node_PhoneInfo_Mono)(this)).DisplayTextCoroutine((_content[0]))), (GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject));
					return;
				}
				_content = content;
				_contentIndex = 0;
				((Node_PhoneInfo_Mono)(this)).StopCurCoroutine();
				if (_content != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void CloseDuring()
		{
			((Node_PhoneInfo_Mono)(this)).SetContent((List<int>)(null));
			((Node_PhoneInfo_Mono)(this)).StopSoundInsList((((byte)(1))) != 0);
			((Node_PhoneInfo_Mono)(this)).FinishContent();
			((Node_PhoneInfo_Mono)(this)).ClearText();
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
					IL_0094:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							goto end_IL_002e;
						default:
							current = enumerator.Current;
							if (current == 0L)
							{
								break;
							}
							if (clearCallback)
							{
								num = 1;
								continue;
							}
							goto IL_0073;
						case 1:
							((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((current));
							goto IL_0073;
						case 2:
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((current), (((byte)(1))) != 0);
								break;
							}
							IL_0073:
							num = 2;
							continue;
						}
						goto IL_0094;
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

		[IteratorStateMachine(typeof(<DisplayTextCoroutine>d__21))]
		private IEnumerator<float> DisplayTextCoroutine(int dialogId)
		{
			return new <DisplayTextCoroutine>d__21(0)
			{
				<>4__this = this,
				dialogId = dialogId
			};
		}

		private void CompleteCurrentText()
		{
			((Node_PhoneInfo_Mono)(this)).StopCurCoroutine();
			((TMP_Text)(u_ComText_DuringContentTextMeshProUGUI)).text = (string)(_currentFullText);
		}

		private void PlayContent(int contentIndex)
		{
						goto __obf_state_1176_default;
			__obf_state_1176_3:
				if (contentIndex < 0)
				{
					return;
				}
				goto __obf_state_1176_2;
			__obf_state_1176_2:
				if (contentIndex >= _content.Count)
				{
					return;
				}
				goto __obf_state_1176_1;
			__obf_state_1176_default:
				if (_content != null)
				{
					goto __obf_state_1176_3;
				}
				return;
			__obf_state_1176_1:
				_contentIndex = contentIndex;
				((Node_PhoneInfo_Mono)(this)).StopCurCoroutine();
				_displayCoroutine = Timing.RunCoroutine((IEnumerator<float>)(((Node_PhoneInfo_Mono)(this)).DisplayTextCoroutine((_content[contentIndex]))), (GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject));
				return;


		}

		public void PlayNextContent()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					_contentIndex += ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((_contentIndex < _content.Count) ? 0 : 1);
					break;
				default:
					num = (_isDisplaying ? 3 : 4);
					break;
				case 0:
					((Node_PhoneInfo_Mono)(this)).PlayContent((_contentIndex));
					return;
				case 3:
					((Node_PhoneInfo_Mono)(this)).CompleteCurrentText();
					return;
				case 1:
					((Node_PhoneInfo_Mono)(this)).FinishContent();
					return;
				}
			}
		}

		private void FinishContent()
		{
			int num = 1;
			System.Action action = default;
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
				_isDisplaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				System.Action finishCall = _finishCall;
				if (finishCall == null)
				{
					action = finishCall;
					num = 0;
				}
				else
				{
					action = finishCall;
					num = 2;
				}
			}
		}

		private void ClearText()
		{
			((TMP_Text)(u_ComText_DuringContentTextMeshProUGUI)).text = (string)(string.Empty);
		}

		public void StopAndReset()
		{
			((Node_PhoneInfo_Mono)(this)).StopCurCoroutine();
			_contentIndex = 0;
			_currentFullText = string.Empty;
			((Node_PhoneInfo_Mono)(this)).ClearText();
		}

		public void StopCurCoroutine()
		{
						goto __obf_state_1177_default;
			__obf_state_1177_1:
				Timing.KillCoroutines((_displayCoroutine));
				goto IL_0035;
			__obf_state_1177_default:
				if (_isDisplaying)
				{
					goto __obf_state_1177_1;
				}
				goto IL_0035;
			__obf_state_1177_0:
				{
					_isDisplaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_0035:
				goto __obf_state_1177_0;


		}
	}
}
