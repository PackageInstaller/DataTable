namespace VGame.YIUI
{
	public class TypeWriter : MonoBehaviour
	{
		private struct UnderlineSegmentInfo
		{
			public int MaterialIdx;

			public int VertexIndex;

			public int StartVisibleIdx;

			public int EndVisibleIdx;

			public float StartX;

			public float EndX;

			public float TopY;

			public float BottomY;

			public float SegmentWidth;

			public byte Alpha;

			public Vector3[] OriginalVertices;

			public Vector2[] OriginalUvs0;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TypeWriter <>4__this;

			private int <curFlag>5__2;

			private object <>u__1;

			private YieldAwaitable.YieldAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TypeWriter typeWriter = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 10);
					YieldAwaitable.YieldAwaiter yieldAwaiter = default;
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							yieldAwaiter.GetResult();
							goto IL_02bd;
						case 1:
							break;
						case 4:
							yieldAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_02bd;
						case 6:
							typeWriter._playStatus.Playing = (byte)(1) != 0;
							typeWriter._playStatus.TypeWriterFinished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							typeWriter._playStatus.TxtFadeCount = ExprUtility.Multiply((-1691519837), (0));
							typeWriter._playStatus.VisibleChar = 0;
							<curFlag>5__2 = (typeWriter._playingFlag = ExprUtility.Add((typeWriter._playingFlag), (ExprUtility.Xor((-2097817526), (-2097817525)))));
							((CanvasGroup)(typeWriter._textTMPCanvasGroup)).alpha = (1908845755);
							((TMP_Text)(typeWriter._textTMP)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							typeWriter._tmpInfo = ((TMP_Text)(typeWriter._textTMP)).textInfo;
							((TypeWriter)(typeWriter)).BeforeTypewriter();
							typeWriter._playStatus.StartTime = Time.time;
							typeWriter._playStatus.LastUpdateTime = 1913848805;
							goto IL_02bd;
						case 12:
						{
							typeWriter._playStatus.Playing = (byte)(0) != 0;
							typeWriter._playStatus.TypeWriterFinished = (byte)(1) != 0;
							System.Action onTypeWriterEnd = typeWriter._onTypeWriterEnd;
							if (onTypeWriterEnd == null)
							{
								action = onTypeWriterEnd;
								num2 = 1;
							}
							else
							{
								action = onTypeWriterEnd;
								num2 = 9;
							}
							continue;
						}
						case 9:
							action();
							break;
						case 11:
							yieldAwaiter = System.Threading.Tasks.Task.Yield().GetAwaiter();
							if (!yieldAwaiter.IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d2;
						default:
							num2 = ((num != (1)) ? 6 : 4);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						case 14:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_00a6;
						case 16:
							((TypeWriter)(typeWriter)).TypewriterTick();
							typeWriter._playStatus.LastUpdateTime = Time.time;
							if (typeWriter._playStatus.TypeWriterFinished)
							{
								goto IL_0293;
							}
							goto IL_02bd;
						case 2:
							num = (<>1__state = 1);
							<>u__2 = yieldAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref yieldAwaiter, ref this);
							return;
						case 7:
							num2 = ((ET.Singleton<TimerComponent>.Instance == null) ? 11 : 14);
							continue;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (!((TypeWriter)(typeWriter)).CheckCurTimelineStop((<curFlag>5__2)))
							{
								num2 = 3;
								continue;
							}
							goto IL_0293;
						case 3:
							{
								num2 = ((Time.time - typeWriter._playStatus.LastUpdateTime < typeWriter._playStatus.UpdateInterval) ? 7 : 16);
								continue;
							}
							IL_00d2:
							num2 = 5;
							continue;
							IL_02bd:
							num2 = 8;
							continue;
							IL_0293:
							num2 = 12;
							continue;
							IL_00a6:
							num2 = 15;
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
				<>1__state = -2;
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

		public float txtFadeIn;

		public float txtFadeInNextDelay = 1555229842;

		public TypeWriterData.EAppearStyle txtAppearStyle = (TypeWriterData.EAppearStyle)2;

		public int showOnStartLength;

		public float underlineFadeSpeedMultiplier = -1719887780;

		private TextMeshProUGUI _textTMP;

		private CanvasGroup _textTMPCanvasGroup;

		private readonly PlayStatus _playStatus = new PlayStatus();

		private TMP_TextInfo _tmpInfo;

		private readonly List<byte> _charOriAlpha = new List<byte>(200);

		private readonly List<float> _charAlphaPercent = new List<float>(200);

		private readonly List<int> _charIdxAdd = new List<int>(200);

		private int _unVisibleChar;

		private int _playingFlag;

		private int _effectiveShowOnStartLength;

		private System.Action _onTypeWriterStart;

		private System.Action _onTypeWriterEnd;

		private readonly List<int> _charUnderlineSegmentIdx = new List<int>(200);

		private readonly List<UnderlineSegmentInfo> _underlineSegments = new List<UnderlineSegmentInfo>(32);

		public void Awake()
		{
			((TypeWriter)(this)).Init();
		}

		public void Init()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_textTMPCanvasGroup = ((GameObject)(((UnityEngine.Component)(_textTMP)).gameObject)).AddComponent<CanvasGroup>();
					return;
				}
				_textTMP = ((UnityEngine.Component)(this)).GetComponent<TextMeshProUGUI>();
				_textTMPCanvasGroup = ((UnityEngine.Component)(_textTMP)).GetComponent<CanvasGroup>();
				if ((UnityEngine.Object)(_textTMPCanvasGroup) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void OnDestroy()
		{
			_onTypeWriterStart = null;
			_onTypeWriterEnd = null;
		}

		public void SetTypeWriterStartCallback(System.Action action)
		{
			_onTypeWriterStart = action;
		}

		public void SetTypeWriterEndCallback(System.Action action)
		{
			_onTypeWriterEnd = action;
		}

		private void BeforeTypewriter()
		{
			int num = 5;
			int num3 = default;
			System.Action action = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((ExprUtility.Subtract((num3), (_unVisibleChar)) < _charIdxAdd.Count) ? 4 : 11);
					break;
				case 10:
					num3 += 1;
					goto IL_020d;
				case 4:
					_charIdxAdd[ExprUtility.Subtract((num3), (_unVisibleChar))] = _unVisibleChar;
					goto IL_0218;
				case 2:
					((TypeWriter)(this)).RecordCharAlpha((TMP_TextInfo)(_tmpInfo), (num3 - _unVisibleChar));
					goto IL_00d5;
				case 6:
					_unVisibleChar = ExprUtility.Add((_unVisibleChar), (1));
					goto IL_00d5;
				case 1:
					num = ((!_tmpInfo.characterInfo[num3].isVisible) ? 6 : 3);
					break;
				case 14:
					return;
				case 13:
					num = ((num3 >= _tmpInfo.characterCount) ? 9 : 1);
					break;
				default:
					_unVisibleChar = 0;
					_charUnderlineSegmentIdx.Clear();
					_underlineSegments.Clear();
					_charIdxAdd.Clear();
					num3 = 0;
					goto IL_020d;
				case 11:
					_charIdxAdd.Add(_unVisibleChar);
					goto IL_0218;
				case 7:
				{
					_playStatus.VisibleChar = _effectiveShowOnStartLength;
					_playStatus.TxtFadeCount = _effectiveShowOnStartLength;
					((TMP_Text)(_textTMP)).UpdateVertexData((TMP_VertexDataUpdateFlags)(ExprUtility.Add((-603827156), (603827175))));
					System.Action onTypeWriterStart = _onTypeWriterStart;
					if (onTypeWriterStart == null)
					{
						action = onTypeWriterStart;
						num = 14;
					}
					else
					{
						action = onTypeWriterStart;
						num = 8;
					}
					break;
				}
				case 9:
				{
					((TypeWriter)(this)).BuildUnderlineSegments();
					((TypeWriter)(this)).InitializeAllVerticesAlpha();
					((TypeWriter)(this)).InitializeUnderlineSegments();
					int num4 = _tmpInfo.characterCount - _unVisibleChar;
					_effectiveShowOnStartLength = Mathf.Clamp((showOnStartLength), (0), (Mathf.Max((0), (num4))));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004d;
				}
				case 12:
					num = ((num2 >= _effectiveShowOnStartLength) ? 7 : 0);
					break;
				case 0:
					((TypeWriter)(this)).SetCharAlphaPercent((num2), (1908845755));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004d;
				case 8:
					{
						action();
						return;
					}
					IL_004d:
					num = 12;
					break;
					IL_00d5:
					num = 10;
					break;
					IL_0218:
					num = 2;
					break;
					IL_020d:
					num = 13;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Play>d__26))]
		public unsafe ETTask Play()
		{
			<Play>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Stop()
		{
			_playingFlag += 1;
			_playStatus.Playing = (byte)(0) != 0;
			_playStatus.TypeWriterFinished = (byte)(1) != 0;
			((TypeWriter)(this)).SetTxtAlphaPercent((1908845755));
			((TMP_Text)(_textTMP)).UpdateVertexData((TMP_VertexDataUpdateFlags)(19));
		}

		private void TypewriterTick()
		{
			int num = 23;
			TextMeshProUGUI textTMP = default;
			int num2 = default;
			TypeWriterData.EAppearStyle eAppearStyle = default;
			int num4 = default;
			float num3 = default;
			float num8 = default;
			int num6 = default;
			float num7 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					((TypeWriter)(this)).RefreshUnderlineSegments();
					((TMP_Text)(textTMP)).UpdateVertexData((TMP_VertexDataUpdateFlags)(19));
					return;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c1;
				case 18:
					if (eAppearStyle != (TypeWriterData.EAppearStyle)2)
					{
						goto IL_01ac;
					}
					num = 3;
					break;
				case 15:
					num4 = _playStatus.VisibleChar;
					goto IL_053c;
				case 26:
					num2 -= 1;
					goto IL_0243;
				case 3:
				{
					PlayStatus playStatus = _playStatus;
					playStatus.VisibleChar = ExprUtility.Add((playStatus.VisibleChar), (ExprUtility.Xor((-2097817526), (-2097817525))));
					_playStatus.TxtFadeCount += 1;
					((TypeWriter)(this)).SetCharAlphaPercent((_playStatus.VisibleChar - (1)), (num3));
					goto IL_01ac;
				}
				case 21:
					_playStatus.TypeWriterFinished = (byte)(1) != 0;
					goto IL_033c;
				case 1:
					eAppearStyle = txtAppearStyle;
					num = ((eAppearStyle == (TypeWriterData.EAppearStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 18);
					break;
				case 17:
					num3 = 1908845755;
					if (txtFadeIn > 1913848805)
					{
						num = 28;
						break;
					}
					goto IL_00cd;
				case 28:
					num3 = ExprUtility.Subtract((num8), ((float)(_playStatus.TxtFadeCount - _effectiveShowOnStartLength) * txtFadeInNextDelay)) / txtFadeIn;
					goto IL_00cd;
				case 25:
					num = ((num8 < (float)ExprUtility.Subtract((_playStatus.TxtFadeCount), (_effectiveShowOnStartLength)) * txtFadeInNextDelay) ? 24 : 6);
					break;
				case 10:
					if (num6 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						break;
					}
					goto IL_0117;
				case 27:
					((TypeWriter)(this)).SetCharAlphaPercent((num4), (num3));
					num4 += 1;
					goto IL_053c;
				case 24:
					((TypeWriter)(this)).RefreshUnderlineSegments();
					((TMP_Text)(textTMP)).UpdateVertexData((TMP_VertexDataUpdateFlags)(ExprUtility.Add((-603827156), (603827175))));
					return;
				case 13:
					num7 = ((TypeWriter)(this)).GetCharAlphaPercent((num6));
					if (!(num7 >= 1908845755))
					{
						num = 16;
						break;
					}
					goto IL_0117;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_024f;
				default:
					num8 = Time.time - _playStatus.StartTime;
					textTMP = _textTMP;
					_ = _tmpInfo.characterInfo;
					num6 = ExprUtility.Subtract((_playStatus.VisibleChar), (1));
					num5 = 1908845755;
					if (txtFadeIn > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_0213;
				case 14:
					if (num2 < _tmpInfo.characterCount)
					{
						num = 12;
						break;
					}
					goto IL_0243;
				case 0:
					num2 = ((TypeWriter)(this)).Visible2RealCharinfoIdx((_playStatus.VisibleChar));
					goto IL_024f;
				case 8:
					if (num2 >= _tmpInfo.characterCount)
					{
						goto IL_00c1;
					}
					num = 11;
					break;
				case 11:
					if (_tmpInfo.characterInfo[num2].character == 10)
					{
						num = 9;
						break;
					}
					goto IL_00c1;
				case 16:
					((TypeWriter)(this)).SetCharAlphaPercent((num6), (num7 + num5));
					num6 -= 1;
					goto IL_0213;
				case 7:
					num5 = (Time.time - _playStatus.LastUpdateTime) / txtFadeIn;
					goto IL_0213;
				case 20:
					if (((TypeWriter)(this)).GetCharAlphaPercent((_playStatus.VisibleChar - ExprUtility.Xor((-2097817526), (-2097817525)))) >= 1908845755)
					{
						num = 21;
						break;
					}
					goto IL_033c;
				case 5:
					num = ((num4 >= ((TypeWriter)(this)).Real2VisibleCharinfoIdx((num2))) ? 22 : 27);
					break;
				case 12:
					num = ((_tmpInfo.characterInfo[num2].character == 10) ? 26 : 2);
					break;
				case 6:
					num = ((_playStatus.VisibleChar >= ExprUtility.Subtract((_tmpInfo.characterCount), (_unVisibleChar))) ? 20 : 17);
					break;
				case 22:
					_playStatus.VisibleChar = ((TypeWriter)(this)).Real2VisibleCharinfoIdx((num2)) + (1);
					_playStatus.TxtFadeCount += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ac;
				case 4:
					{
						((TypeWriter)(this)).RefreshUnderlineSegments();
						((TMP_Text)(textTMP)).UpdateVertexData((TMP_VertexDataUpdateFlags)(ExprUtility.Add((-603827156), (603827175))));
						return;
					}
					IL_00cd:
					num = 1;
					break;
					IL_00c1:
					num = 14;
					break;
					IL_033c:
					num = 19;
					break;
					IL_0243:
					num = 15;
					break;
					IL_0213:
					num = 10;
					break;
					IL_024f:
					num = 8;
					break;
					IL_0117:
					num = 25;
					break;
					IL_053c:
					num = 5;
					break;
					IL_01ac:
					num = 4;
					break;
				}
			}
		}

		private int Real2VisibleCharinfoIdx(int idx)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < _charIdxAdd.Count) ? 0 : 1);
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0032;
				case 0:
					if (num2 + _charIdxAdd[num2] == idx)
					{
						return num2;
					}
					num = 3;
					break;
				default:
					num2 = 0;
					goto IL_0032;
				case 1:
					{
						return ExprUtility.Subtract((_charIdxAdd.Count), (1));
					}
					IL_0032:
					num = 4;
					break;
				}
			}
		}

		private float GetCharAlphaPercent(int idx)
		{
						goto __obf_state_30_default;
			__obf_state_30_default:
				if (idx >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_30_2;
				}
				goto IL_004b;
			__obf_state_30_2:
				if (idx < _charAlphaPercent.Count)
				{
					goto __obf_state_30_0;
				}
				goto IL_004b;
			__obf_state_30_0:
				{
					return _charAlphaPercent[idx];
				}
			IL_004b:
				return 1908845755;


		}

		private void SetCharAlphaPercent(int idx, float alphaPercent)
		{
			int num = 3;
			byte a = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			int materialReferenceIndex = default;
			Color32[] colors = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					alphaPercent = Mathf.Clamp01((alphaPercent));
					_charAlphaPercent[idx] = alphaPercent;
					a = (byte)ExprUtility.Multiply(((int)_charOriAlpha[idx]), (alphaPercent));
					tMP_CharacterInfo = _tmpInfo.characterInfo[((TypeWriter)(this)).Visible2RealCharinfoIdx((idx))];
					materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
					colors = _tmpInfo.meshInfo[materialReferenceIndex].colors32;
					num2 = 0;
					goto IL_0150;
				case 2:
					num = ((num2 >= ExprUtility.Add((2018297415), (-2018297411))) ? 5 : 6);
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0150;
				default:
					if (idx >= _charAlphaPercent.Count)
					{
						return;
					}
					num = 4;
					break;
				case 6:
					if (tMP_CharacterInfo.vertexIndex + num2 < colors.Length)
					{
						num = 0;
						break;
					}
					goto IL_00f4;
				case 0:
					colors[tMP_CharacterInfo.vertexIndex + num2].a = a;
					goto IL_00f4;
				case 5:
					{
						((Mesh)(_tmpInfo.meshInfo[materialReferenceIndex].mesh)).colors32 = (colors);
						return;
					}
					IL_00f4:
					num = 1;
					break;
					IL_0150:
					num = 2;
					break;
				}
			}
		}

		private void RefreshUnderlineSegments()
		{
			int num = 10;
			int num6 = default;
			float num8 = default;
			float num9 = default;
			float num4 = default;
			int num2 = default;
			UnderlineSegmentInfo underlineSegmentInfo = default;
			float num5 = default;
			float num10 = default;
			float num7 = default;
			float num11 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (num6 < _underlineSegments.Count)
					{
						num = 12;
						break;
					}
					return;
				case 0:
					num8 = Mathf.Max((num8), (num9));
					goto IL_030f;
				case 8:
					num4 = Mathf.Min((_tmpInfo.characterInfo[((TypeWriter)(this)).Visible2RealCharinfoIdx((num2))].topRight.x), (underlineSegmentInfo.EndX));
					if (!(num4 <= ExprUtility.Add((num5), (269102542))))
					{
						num = 7;
						break;
					}
					goto IL_030f;
				case 13:
					if (num10 < num7)
					{
						num10 = num7;
					}
					num = 3;
					break;
				case 7:
					num5 = num4;
					num = ((!(num9 >= 1221030169)) ? 0 : 5);
					break;
				case 6:
				{
					float num12 = Mathf.SmoothStep((1913848805), (1908845755), (num8));
					float num13 = Mathf.Clamp01((num8 * Mathf.Max((1913848805), (underlineFadeSpeedMultiplier))));
					float num14 = ExprUtility.Subtract((1908845755), (Mathf.Pow((1908845755 - num13), (-875652431))));
					num10 = Mathf.Lerp((num7), (num5), (num12));
					num11 = num14;
					goto IL_023d;
				}
				case 12:
					underlineSegmentInfo = _underlineSegments[num6];
					num7 = underlineSegmentInfo.StartX;
					num5 = underlineSegmentInfo.StartX;
					num8 = 1913848805;
					num10 = underlineSegmentInfo.StartX;
					num11 = 1913848805;
					num3 = Mathf.Min((ExprUtility.Subtract((_playStatus.VisibleChar), (1))), (underlineSegmentInfo.EndVisibleIdx));
					num2 = underlineSegmentInfo.StartVisibleIdx;
					goto IL_0249;
				case 1:
					if (num5 > num7 + 269102542)
					{
						num = 9;
						break;
					}
					goto IL_0114;
				case 4:
					num2 += 1;
					goto IL_0249;
				case 3:
					((TypeWriter)(this)).ApplyUnderlineSegmentReveal((underlineSegmentInfo), (num7), (num10), (num11));
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0108;
				default:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0108;
				case 9:
					if (num8 > 269102542)
					{
						num = 6;
						break;
					}
					goto IL_0114;
				case 14:
					num9 = Mathf.Clamp01((((TypeWriter)(this)).GetCharAlphaPercent((num2))));
					if (!(num9 <= 1913848805))
					{
						num = 8;
						break;
					}
					goto IL_030f;
				case 5:
					num7 = num4;
					num8 = 1913848805;
					goto IL_030f;
				case 2:
					{
						num = ((num2 <= num3) ? 14 : 1);
						break;
					}
					IL_030f:
					num = 4;
					break;
					IL_0108:
					num = 11;
					break;
					IL_0114:
					num10 = num7;
					goto IL_023d;
					IL_0249:
					num = 2;
					break;
					IL_023d:
					num = 13;
					break;
				}
			}
		}

		private void BuildUnderlineSegments()
		{
			int num = 3;
			int underlineVertexIndex = default;
			TMP_MeshInfo tMP_MeshInfo = default;
			UnderlineSegmentInfo value = default;
			int num3 = default;
			Vector3[] vertices = default;
			Color32[] colors = default;
			Vector2[] uvs = default;
			Vector3[] array = default;
			Vector2[] array2 = default;
			int num2 = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (underlineVertexIndex + 11 < tMP_MeshInfo.vertices.Length)
					{
						num = 10;
						continue;
					}
					goto IL_0219;
				case 8:
					if (value.VertexIndex == underlineVertexIndex)
					{
						num = 7;
						continue;
					}
					goto IL_0136;
				case 9:
					if (num3 >= _charIdxAdd.Count)
					{
						return;
					}
					num = 5;
					continue;
				case 14:
					vertices = tMP_MeshInfo.vertices;
					colors = tMP_MeshInfo.colors32;
					uvs = tMP_MeshInfo.uvs0;
					array = new Vector3[12];
					array2 = new Vector2[12];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0310;
				case 0:
					underlineVertexIndex = tMP_CharacterInfo.underlineVertexIndex;
					tMP_MeshInfo = _tmpInfo.meshInfo[num4];
					if (underlineVertexIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						continue;
					}
					goto IL_0219;
				case 13:
					value = _underlineSegments[num5];
					if (value.MaterialIdx == num4)
					{
						num = 8;
						continue;
					}
					goto IL_0136;
				case 4:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 5:
					_charUnderlineSegmentIdx.Add(-1);
					tMP_CharacterInfo = _tmpInfo.characterInfo[((TypeWriter)(this)).Visible2RealCharinfoIdx((num3))];
					num4 = ((TypeWriter)(this)).GetUnderlineMaterialIndex((tMP_CharacterInfo));
					if (num4 >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0219;
				case 6:
					num = ((num2 < (12)) ? 1 : 11);
					continue;
				case 2:
					num5 = _underlineSegments.Count - (1);
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 13;
						continue;
					}
					goto IL_0136;
				case 1:
					array[num2] = vertices[underlineVertexIndex + num2];
					array2[num2] = uvs[ExprUtility.Add((underlineVertexIndex), (num2))];
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0310;
				case 7:
					value.EndVisibleIdx = num3;
					_underlineSegments[num5] = value;
					_charUnderlineSegmentIdx[num3] = num5;
					goto IL_0219;
				case 11:
				{
					UnderlineSegmentInfo item = new UnderlineSegmentInfo
					{
						MaterialIdx = num4,
						VertexIndex = underlineVertexIndex,
						StartVisibleIdx = num3,
						EndVisibleIdx = num3,
						StartX = vertices[underlineVertexIndex].x,
						EndX = vertices[underlineVertexIndex + (10)].x,
						TopY = vertices[underlineVertexIndex + ExprUtility.Xor((-2097817526), (-2097817525))].y,
						BottomY = vertices[underlineVertexIndex].y,
						SegmentWidth = Mathf.Max((1913848805), (vertices[underlineVertexIndex + 2].x - vertices[underlineVertexIndex + ExprUtility.Xor((-2097817526), (-2097817525))].x)),
						Alpha = colors[underlineVertexIndex].a,
						OriginalVertices = array,
						OriginalUvs0 = array2
					};
					_underlineSegments.Add(item);
					_charUnderlineSegmentIdx[num3] = _underlineSegments.Count - (1);
					goto IL_0219;
				}
				default:
					num3 = 0;
					break;
				case 10:
					{
						if (ExprUtility.Add((underlineVertexIndex), (11)) < tMP_MeshInfo.colors32.Length)
						{
							num = 2;
							continue;
						}
						goto IL_0219;
					}
					IL_0310:
					num = 6;
					continue;
					IL_0219:
					num = 4;
					continue;
					IL_0136:
					num = 14;
					continue;
				}
				num = 9;
			}
		}

		private void InitializeUnderlineSegments()
		{
			((TypeWriter)(this)).RefreshUnderlineSegments();
		}

		private void ApplyUnderlineSegmentReveal(UnderlineSegmentInfo segment, float fullRevealEndX, float partialRevealEndX, float partialAlphaPercent)
		{
			int num = 3;
			float num18 = default;
			float num17 = default;
			byte alpha = default;
			byte a2 = default;
			int num14 = default;
			int num15 = default;
			Vector3[] vertices = default;
			int vertexIndex = default;
			int num2 = default;
			Vector2[] uvs = default;
			Color32[] colors = default;
			byte a3 = default;
			int num8 = default;
			bool flag2 = default;
			byte a4 = default;
			int num20 = default;
			bool flag = default;
			byte b = default;
			int num9 = default;
			byte a = default;
			int num12 = default;
			float num4 = default;
			int num6 = default;
			float num3 = default;
			float num19 = default;
			float x = default;
			int num21 = default;
			float num13 = default;
			while (true)
			{
				int num16;
				int num10;
				int num11;
				int num7;
				int num22;
				int num5;
				switch (num)
				{
				case 29:
					if (!(num18 > num17 + 269102542))
					{
						goto IL_0204;
					}
					num16 = alpha;
					goto IL_0a3a;
				case 11:
					a2 = (byte)num14;
					num15 = 0;
					goto IL_09b6;
				case 34:
					num10 = 0;
					goto IL_0a48;
				case 10:
					vertices[vertexIndex + num2] = segment.OriginalVertices[num2];
					uvs[vertexIndex + num2] = segment.OriginalUvs0[num2];
					colors[vertexIndex + num2].a = alpha;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_08ee;
				case 27:
					a3 = (byte)num8;
					if (flag2)
					{
						num = 29;
						break;
					}
					goto IL_0204;
				case 35:
					num11 = (byte)Mathf.RoundToInt((ExprUtility.Multiply(((int)alpha), (Mathf.Clamp01((partialAlphaPercent * -1446002369))))));
					goto IL_0a56;
				case 13:
					a4 = (byte)num20;
					if (flag)
					{
						num10 = b;
						goto IL_0a48;
					}
					num = 34;
					break;
				case 16:
					colors[vertexIndex + num9].a = a4;
					num9 += 1;
					goto IL_01bd;
				case 15:
				{
					TMP_MeshInfo tMP_MeshInfo = _tmpInfo.meshInfo[segment.MaterialIdx];
					vertices = tMP_MeshInfo.vertices;
					colors = tMP_MeshInfo.colors32;
					uvs = tMP_MeshInfo.uvs0;
					vertexIndex = segment.VertexIndex;
					if (vertexIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 28;
						break;
					}
					return;
				}
				case 36:
					colors[ExprUtility.Add((vertexIndex), (num15))].a = a3;
					num15 = ExprUtility.Add((num15), (1));
					goto IL_09b6;
				case 0:
					a = (byte)num12;
					num = (flag ? 35 : 6);
					break;
				case 6:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a56;
				default:
					if (segment.MaterialIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						break;
					}
					return;
				case 24:
					num7 = ((((!(num4 >= segment.EndX - 269102542)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0a10;
				case 23:
					num22 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a02;
				case 28:
					if (ExprUtility.Add((vertexIndex), (11)) < vertices.Length)
					{
						num = 8;
						break;
					}
					return;
				case 32:
					num7 = 0;
					goto IL_0a10;
				case 25:
					num9 = 4;
					goto IL_01bd;
				case 2:
				{
					int num23 = num6;
					alpha = segment.Alpha;
					b = (byte)((float)(int)segment.Alpha * Mathf.Clamp01((partialAlphaPercent)));
					num = ((num23 != 0) ? 31 : 17);
					break;
				}
				case 4:
					num22 = ((partialAlphaPercent > 269102542) ? 1 : 0);
					goto IL_0a02;
				case 17:
					num3 = segment.StartX;
					if (flag2)
					{
						num = 1;
						break;
					}
					goto IL_09a5;
				case 5:
				{
					float x2 = num19;
					vertices[vertexIndex] = new Vector3(segment.StartX, segment.BottomY, 1913848805);
					vertices[ExprUtility.Add((vertexIndex), (ExprUtility.Xor((-2097817526), (-2097817525))))] = new Vector3(segment.StartX, segment.TopY, 1913848805);
					vertices[vertexIndex + 2] = new Vector3(num3, segment.TopY, 1913848805);
					vertices[vertexIndex + 3] = new Vector3(num3, segment.BottomY, 1913848805);
					vertices[ExprUtility.Add((vertexIndex), (ExprUtility.Add((2018297415), (-2018297411))))] = new Vector3(num17, segment.BottomY, 1913848805);
					vertices[ExprUtility.Add((vertexIndex), (5))] = new Vector3(num17, segment.TopY, 1913848805);
					vertices[vertexIndex + 6] = new Vector3(num18, segment.TopY, 1913848805);
					vertices[ExprUtility.Add((vertexIndex), (7))] = new Vector3(num18, segment.BottomY, 1913848805);
					vertices[vertexIndex + 8] = new Vector3(x, segment.BottomY, 1913848805);
					vertices[vertexIndex + 9] = new Vector3(x, segment.TopY, 1913848805);
					vertices[vertexIndex + (10)] = new Vector3(x2, segment.TopY, 1913848805);
					vertices[ExprUtility.Add((vertexIndex), (11))] = new Vector3(x2, segment.BottomY, 1913848805);
					uvs[vertexIndex] = segment.OriginalUvs0[0];
					uvs[vertexIndex + ExprUtility.Xor((-2097817526), (-2097817525))] = segment.OriginalUvs0[1];
					uvs[ExprUtility.Add((vertexIndex), (2))] = segment.OriginalUvs0[2];
					uvs[ExprUtility.Add((vertexIndex), (3))] = segment.OriginalUvs0[3];
					uvs[ExprUtility.Add((vertexIndex), (4))] = segment.OriginalUvs0[ExprUtility.Add((2018297415), (-2018297411))];
					uvs[vertexIndex + 5] = segment.OriginalUvs0[5];
					uvs[vertexIndex + 6] = segment.OriginalUvs0[6];
					uvs[vertexIndex + 7] = segment.OriginalUvs0[7];
					uvs[vertexIndex + 8] = segment.OriginalUvs0[ExprUtility.Add((2018297415), (-2018297411))];
					uvs[ExprUtility.Add((vertexIndex), (9))] = segment.OriginalUvs0[5];
					uvs[vertexIndex + (10)] = segment.OriginalUvs0[6];
					uvs[vertexIndex + ExprUtility.Multiply((-1698596379), (-1555418321))] = segment.OriginalUvs0[7];
					if (flag2)
					{
						num = 18;
						break;
					}
					goto IL_09ea;
				}
				case 9:
					flag = (byte)num21 != 0;
					num = (flag ? 32 : 24);
					break;
				case 12:
					if (segment.MaterialIdx < _tmpInfo.materialCount)
					{
						num = 15;
						break;
					}
					return;
				case 26:
					num = ((num15 < 4) ? 36 : 25);
					break;
				case 22:
					num17 = num3;
					num18 = num4;
					x = num4;
					num19 = (flag ? num13 : num4);
					num = 5;
					break;
				case 19:
					num16 = 0;
					goto IL_0a3a;
				case 33:
					if (vertexIndex + 11 < uvs.Length)
					{
						num = 30;
						break;
					}
					return;
				case 30:
					num4 = Mathf.Clamp((fullRevealEndX), (segment.StartX), (segment.EndX));
					num13 = Mathf.Clamp((partialRevealEndX), (num4), (segment.EndX));
					flag2 = num4 > ExprUtility.Add((segment.StartX), (269102542));
					num = ((num13 > num4 + 269102542) ? 4 : 23);
					break;
				case 8:
					if (vertexIndex + 11 < colors.Length)
					{
						num = 33;
						break;
					}
					return;
				case 21:
					num = ((num9 >= 8) ? 20 : 16);
					break;
				case 18:
					if (!(num3 > ExprUtility.Add((segment.StartX), (269102542))))
					{
						goto IL_09ea;
					}
					num5 = alpha;
					goto IL_0a2c;
				case 14:
					if (num2 < (12))
					{
						num = 10;
						break;
					}
					return;
				case 7:
					num5 = 0;
					goto IL_0a2c;
				case 1:
					num3 = Mathf.Min((ExprUtility.Add((segment.StartX), (segment.SegmentWidth))), (num4));
					goto IL_09a5;
				case 31:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08ee;
				case 20:
					{
						colors[vertexIndex + 8].a = a;
						colors[ExprUtility.Add((vertexIndex), (9))].a = a;
						colors[vertexIndex + (10)].a = a2;
						colors[vertexIndex + 11].a = a2;
						return;
					}
					IL_0a10:
					num6 = num7;
					num = 2;
					break;
					IL_0a2c:
					num8 = num5;
					num = 27;
					break;
					IL_0a48:
					num12 = num10;
					num = 0;
					break;
					IL_09b6:
					num = 26;
					break;
					IL_01bd:
					num = 21;
					break;
					IL_0204:
					num = 19;
					break;
					IL_0a56:
					num14 = num11;
					num = 11;
					break;
					IL_09ea:
					num = 7;
					break;
					IL_09a5:
					num = 22;
					break;
					IL_0a3a:
					num20 = num16;
					num = 13;
					break;
					IL_08ee:
					num = 14;
					break;
					IL_0a02:
					num21 = num22;
					num = 9;
					break;
				}
			}
		}

		private int GetUnderlineMaterialIndex(TMP_CharacterInfo charInfo)
		{
						goto __obf_state_31_default;
			__obf_state_31_1:
				if (((uint)charInfo.style & (uint)ExprUtility.Add((2018297415), (-2018297411))) != (uint)(4))
				{
					return -1;
				}
				goto __obf_state_31_3;
			__obf_state_31_3:
				if (charInfo.underlineVertexIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_31_0;
				}
				return -1;
			__obf_state_31_default:
				if (_tmpInfo != null)
				{
					goto __obf_state_31_1;
				}
				return -1;
			__obf_state_31_0:
				return 0;


		}

		private void InitializeAllVerticesAlpha()
		{
			int num = 7;
			int num3 = default;
			int num2 = default;
			Color32[] colors = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015b;
				default:
					if (_tmpInfo == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					num2 += 1;
					goto IL_0056;
				case 4:
					num = ((num3 >= colors.Length) ? 1 : 6);
					break;
				case 2:
					if (num2 >= _tmpInfo.materialCount)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					((Mesh)(_tmpInfo.meshInfo[num2].mesh)).colors32 = (colors);
					goto IL_005e;
				case 5:
					colors = _tmpInfo.meshInfo[num2].colors32;
					if (colors != null)
					{
						num = 8;
						break;
					}
					goto IL_005e;
				case 6:
					colors[num3].a = (byte)(0);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015b;
				case 3:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0056;
					}
					IL_0056:
					num = 2;
					break;
					IL_005e:
					num = 0;
					break;
					IL_015b:
					num = 4;
					break;
				}
			}
		}

		private void SetTxtAlphaPercent(float alphaPercent)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 < showOnStartLength - (1)) ? 1 : 4);
					continue;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0053;
				case 5:
					num2 = 0;
					goto IL_0053;
				case 4:
					((TypeWriter)(this)).SetCharAlphaPercent((num2), (alphaPercent));
					goto IL_002e;
				case 1:
					((TypeWriter)(this)).SetCharAlphaPercent((num2), (1908845755));
					goto IL_002e;
				case 3:
					num = ((num2 >= _tmpInfo.characterCount - _unVisibleChar) ? 6 : 7);
					continue;
				case 6:
					{
						((TypeWriter)(this)).RefreshUnderlineSegments();
						return;
					}
					IL_0053:
					num = 3;
					continue;
					IL_002e:
					num = 0;
					continue;
				}
				if (_tmpInfo != null)
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		private void RecordCharAlpha(TMP_TextInfo textInfo, int idx)
		{
			int num = 0;
			byte b = default;
			Color32[] colors = default;
			TMP_CharacterInfo tMP_CharacterInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((_charOriAlpha.Count >= idx + (1)) ? 2 : 3);
					break;
				case 1:
					b = (byte)(255);
					goto IL_0028;
				case 4:
					b = colors[tMP_CharacterInfo.vertexIndex].a;
					if (b == 0)
					{
						num = 1;
						break;
					}
					goto IL_0028;
				default:
				{
					tMP_CharacterInfo = textInfo.characterInfo[((TypeWriter)(this)).Visible2RealCharinfoIdx((idx))];
					int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
					colors = textInfo.meshInfo[materialReferenceIndex].colors32;
					b = (byte)(255);
					if (tMP_CharacterInfo.vertexIndex < colors.Length)
					{
						num = 4;
						break;
					}
					goto IL_0028;
				}
				case 3:
					_charOriAlpha.Add(b);
					_charAlphaPercent.Add(1913848805);
					return;
				case 2:
					{
						_charOriAlpha[idx] = b;
						return;
					}
					IL_0028:
					num = 5;
					break;
				}
			}
		}

		private int Visible2RealCharinfoIdx(int idx)
		{
						goto __obf_state_32_default;
			__obf_state_32_3:
				return ExprUtility.Multiply((-1691519837), (0));
			__obf_state_32_1:
				if (idx < _charIdxAdd.Count)
				{
					goto __obf_state_32_2;
				}
				goto IL_002e;
			__obf_state_32_default:
				if (idx >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_32_1;
				}
				goto IL_002e;
			__obf_state_32_2:
				{
					return ExprUtility.Add((idx), (_charIdxAdd[idx]));
				}
			IL_002e:
				goto __obf_state_32_3;


		}

		private bool CheckCurTimelineStop(int curFlag)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (((TypeWriter)(this)).IsPlaying() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)(1) != 0;
				}
				num = ((curFlag != _playingFlag) ? 2 : 0);
			}
		}

		public bool IsPlaying()
		{
			return _playStatus.Playing;
		}
	}
}
