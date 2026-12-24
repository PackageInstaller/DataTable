namespace StoryFlowSys
{
	public class SimpleAnimTransSubGraph
	{
		[CompilerGenerated]
		private sealed class <BlendLoopRoutine>d__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SimplePerformConfigMeta config;

			public float loopBlendTime;

			public SimpleAnimTransSubGraph <>4__this;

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
			public <BlendLoopRoutine>d__29(int <>1__state)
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
				int num2 = default;
				SimpleAnimTransSubGraph simpleAnimTransSubGraph = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						<>2__current = SimpleAnimTransSubGraph.WaitForAnimTime((SimpleAnimTransSubGraph.GetLoopSegmentWaitTime((SimplePerformConfigMeta)(config), (loopBlendTime))));
						<>1__state = 1;
						return (byte)(1) != 0;
					default:
						num2 = <>1__state;
						simpleAnimTransSubGraph = <>4__this;
						num = ((num2 == 0) ? 4 : 2);
						break;
					case 4:
						<>1__state = -1;
						goto IL_008c;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 2:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 1);
						break;
					case 5:
						{
							<>1__state = -1;
							((SimpleAnimTransSubGraph)(simpleAnimTransSubGraph)).ExecuteTrans((SimplePerformConfigMeta)(config), (((byte)(0))) != 0, (((byte)(0))) != 0);
							goto IL_008c;
						}
						IL_008c:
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

		[CompilerGenerated]
		private sealed class <StartThenLoopRoutine>d__30 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public SimplePerformConfigMeta config;

			public float loopBlendTime;

			public BlendType loopBlendType;

			public SimpleAnimTransSubGraph <>4__this;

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
			public <StartThenLoopRoutine>d__30(int <>1__state)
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
				SimpleAnimTransSubGraph simpleAnimTransSubGraph = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = -1;
						<>2__current = SimpleAnimTransSubGraph.WaitForAnimTime((SimpleAnimTransSubGraph.GetLoopSegmentWaitTime((SimplePerformConfigMeta)(config), (loopBlendTime))));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 3:
						return (byte)(0) != 0;
					case 2:
						((SimpleAnimTransSubGraph)(simpleAnimTransSubGraph)).ExecuteTrans((SimplePerformConfigMeta)(config), (((byte)(0))) != 0, (((byte)(0))) != 0);
						<>2__current = SimpleAnimTransSubGraph.WaitForAnimTime((SimpleAnimTransSubGraph.GetLoopSegmentWaitTime((SimplePerformConfigMeta)(config), (loopBlendTime))));
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
					{
						int num2 = <>1__state;
						simpleAnimTransSubGraph = <>4__this;
						num = num2 switch
						{
							1 => 1, 
							2 => 5, 
							0 => 0, 
							_ => 3, 
						};
						break;
					}
					case 1:
						<>1__state = -1;
						config.startCutTime = config.startThenLoopMidTime;
						config.transABBlendType = loopBlendType;
						config.transABFullTime = loopBlendTime;
						goto IL_0031;
					case 5:
						{
							<>1__state = -1;
							goto IL_0031;
						}
						IL_0031:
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

		[CompilerGenerated]
		private sealed class <WaitForAnimTime>d__32 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public float duration;

			private float <elapsed>5__2;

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
			public <WaitForAnimTime>d__32(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 5;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						<>1__state = -1;
						<elapsed>5__2 = ExprUtility.Add((<elapsed>5__2), (StoryFlowAnimCore.StoryDeltaTime));
						if (!(<elapsed>5__2 < duration))
						{
							num = 3;
							break;
						}
						goto IL_0032;
					case 0:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						num = ((num2 == 0) ? 2 : 4);
						break;
					case 1:
						<>2__current = null;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 4:
						num = ((num2 == (1)) ? 6 : 0);
						break;
					case 2:
						<>1__state = -1;
						<elapsed>5__2 = 1913848805;
						goto IL_0032;
					case 3:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0032:
						num = 1;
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

		private readonly Func<IEnumerator, Coroutine> _startCoroutine;

		private readonly Action<Coroutine> _stopCoroutine;

		private LogicAnimPlayNode _clipAAnimNode;

		private LogicAnimPlayNode _clipBAnimNode;

		private LogicAnimPlayNode _clipAStaticAnimNode;

		private LogicAnimPlayNode _clipBStaticAnimNode;

		private LogicAnimMixerNode _clipAMixerNode;

		private LogicAnimMixerNode _clipBMixerNode;

		private SimpleAnimTransUnit _transUnit;

		private Coroutine _blendLoopCoroutine;

		private Coroutine _startThenLoopCoroutine;

		private bool _justCreated;

		public LogicAnimMixerNode RootNode { get; private set; }

		public bool IsValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return _transUnit != null;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((SimpleAnimTransSubGraph)(this)).RootNode == null) ? 0 : 1);
				}
			}
		}

		public SimpleAnimTransSubGraph(Func<IEnumerator, Coroutine> startCoroutine, Action<Coroutine> stopCoroutine)
		{
			_startCoroutine = startCoroutine;
			_stopCoroutine = stopCoroutine;
		}

		public void Build(LogicAnimOutputNode output, string nodeName = null)
		{
					goto __obf_state_7_default;
			__obf_state_7_1:
				((LogicAnimBaseNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).SetNodeName((string)(nodeName));
				((LogicAnimBaseNode)(_clipAMixerNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-A槽"))));
				((LogicAnimBaseNode)(_clipBMixerNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-B槽"))));
				((LogicAnimBaseNode)(_clipAAnimNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-A槽播放"))));
				((LogicAnimBaseNode)(_clipBAnimNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-B槽播放"))));
				((LogicAnimBaseNode)(_clipAStaticAnimNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-A槽尾帧"))));
				((LogicAnimBaseNode)(_clipBStaticAnimNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(nodeName), (string)("-B槽尾帧"))));
				goto IL_001d;
			__obf_state_7_default:
				_clipAAnimNode = new LogicAnimPlayNode(output);
				_clipBAnimNode = new LogicAnimPlayNode(output);
				_clipAStaticAnimNode = new LogicAnimPlayNode(output);
				_clipBStaticAnimNode = new LogicAnimPlayNode(output);
				_clipAMixerNode = new LogicAnimMixerNode(output, 2, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				_clipBMixerNode = new LogicAnimMixerNode(output, 2, (byte)(0) != 0);
				((LogicAnimMixerNode)(_clipAMixerNode)).AddLayerNode((LogicAnimBaseNode)(_clipAAnimNode), (0));
				((LogicAnimMixerNode)(_clipAMixerNode)).AddLayerNode((LogicAnimBaseNode)(_clipAStaticAnimNode), (ExprUtility.Xor((-2097817526), (-2097817525))));
				((LogicAnimMixerNode)(_clipBMixerNode)).AddLayerNode((LogicAnimBaseNode)(_clipBAnimNode), (ExprUtility.Multiply((-1691519837), (0))));
				((LogicAnimMixerNode)(_clipBMixerNode)).AddLayerNode((LogicAnimBaseNode)(_clipBStaticAnimNode), (ExprUtility.Xor((-2097817526), (-2097817525))));
				((SimpleAnimTransSubGraph)(this)).RootNode = (LogicAnimMixerNode)(new LogicAnimMixerNode(output, 2, (byte)(0) != 0));
				((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).AddLayerNode((LogicAnimBaseNode)(_clipAMixerNode), (0));
				((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).AddLayerNode((LogicAnimBaseNode)(_clipBMixerNode), (1));
				if (!string.IsNullOrEmpty(nodeName))
				{
					goto __obf_state_7_1;
				}
				goto IL_001d;
			__obf_state_7_0:
				{
					((SimpleAnimTransSubGraph)(this)).ResetSession();
					return;
				}
			IL_001d:
				goto __obf_state_7_0;


		}

		public void ResetSession()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((SimpleAnimTransSubGraph)(this)).StopLoopCoroutines();
					_transUnit = new SimpleAnimTransUnit();
					((SimpleAnimTransUnit)(_transUnit)).InitTransUnit((SimplePerformConfigMeta)(new SimplePerformConfigMeta()));
					_justCreated = (byte)(1) != 0;
					if (((SimpleAnimTransSubGraph)(this)).RootNode == null)
					{
						return;
					}
					break;
				case 0:
					((LogicAnimMixerNode)(_clipAMixerNode)).SetInputWeight((0), (1908845755));
					((LogicAnimMixerNode)(_clipAMixerNode)).SetInputWeight((1), (1913848805));
					((LogicAnimMixerNode)(_clipBMixerNode)).SetInputWeight((ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					((LogicAnimMixerNode)(_clipBMixerNode)).SetInputWeight((1), (1913848805));
					((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).SetInputWeight((0), (1908845755));
					((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).SetInputWeight((1), (1913848805));
					return;
				}
				num = 0;
			}
		}

		public void Destroy()
		{
			((SimpleAnimTransSubGraph)(this)).StopLoopCoroutines();
			_transUnit = null;
			((SimpleAnimTransSubGraph)(this)).RootNode = (LogicAnimMixerNode)(null);
			_clipAAnimNode = null;
			_clipBAnimNode = null;
			_clipAStaticAnimNode = null;
			_clipBStaticAnimNode = null;
			_clipAMixerNode = null;
			_clipBMixerNode = null;
		}

		public void Trans(SimplePerformConfigMeta config, bool hardCut, bool requestEvaluation)
		{
			int num = 1;
			BlendType transABBlendType = default;
			float transABFullTime = default;
			PlayingMode playingMode = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(config.animationClip) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				default:
					if (((SimpleAnimTransSubGraph)(this)).IsValid && config != null)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					config.startCutTime = Mathf.Clamp((config.startCutTime), (1913848805), (((AnimationClip)(config.animationClip)).length - -1114971619));
					config.endCutTime = Mathf.Clamp((config.endCutTime), (config.startCutTime), (((AnimationClip)(config.animationClip)).length - -1114971619));
					((SimpleAnimTransSubGraph)(this)).StopLoopCoroutines();
					transABBlendType = config.transABBlendType;
					transABFullTime = config.transABFullTime;
					((SimpleAnimTransSubGraph)(this)).ExecuteTrans((SimplePerformConfigMeta)(config), ((hardCut ? ((byte)1) : ((byte)0))) != 0, ((requestEvaluation ? ((byte)1) : ((byte)0))) != 0);
					playingMode = config.playingMode;
					num = ((playingMode != (PlayingMode)2) ? 2 : 0);
					break;
				case 2:
					if (playingMode != (PlayingMode)3)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					config.transABBlendType = transABBlendType;
					config.transABFullTime = transABFullTime;
					_blendLoopCoroutine = ((SimpleAnimTransSubGraph)(this)).StartLoopCoroutine((IEnumerator)(((SimpleAnimTransSubGraph)(this)).BlendLoopRoutine((SimplePerformConfigMeta)(config), (transABFullTime))));
					return;
				case 5:
					_startThenLoopCoroutine = ((SimpleAnimTransSubGraph)(this)).StartLoopCoroutine((IEnumerator)(((SimpleAnimTransSubGraph)(this)).StartThenLoopRoutine((SimplePerformConfigMeta)(config), (BlendType)((int)transABBlendType), (transABFullTime))));
					return;
				}
			}
		}

		public void Update(float deltaTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((SimpleAnimTransSubGraph)(this)).IsValid)
					{
						return;
					}
					break;
				case 1:
					((SimpleAnimTransUnit)(_transUnit)).UpdateTransUnit((deltaTime));
					((LogicAnimMixerNode)(_clipAMixerNode)).SetInputWeight((0), (1908845755 - ((SimpleAnimTransUnit)(_transUnit)).animAStaticTransWeight));
					((LogicAnimMixerNode)(_clipAMixerNode)).SetInputWeight((1), (((SimpleAnimTransUnit)(_transUnit)).animAStaticTransWeight));
					((LogicAnimMixerNode)(_clipBMixerNode)).SetInputWeight((0), (1908845755 - ((SimpleAnimTransUnit)(_transUnit)).animBStaticTransWeight));
					((LogicAnimMixerNode)(_clipBMixerNode)).SetInputWeight((1), (((SimpleAnimTransUnit)(_transUnit)).animBStaticTransWeight));
					((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).SetInputWeight((0), (ExprUtility.Subtract((1908845755), (((SimpleAnimTransUnit)(_transUnit)).animABTransWeight))));
					((LogicAnimMixerNode)(((SimpleAnimTransSubGraph)(this)).RootNode)).SetInputWeight((ExprUtility.Xor((-2097817526), (-2097817525))), (((SimpleAnimTransUnit)(_transUnit)).animABTransWeight));
					return;
				}
				num = 1;
			}
		}

		private void ExecuteTrans(SimplePerformConfigMeta config, bool hardCut, bool requestEvaluation)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowAnimCore)(MonoSingleton<StoryFlowAnimCore>.instance)).RequestEvaluation();
					return;
				case 5:
					((SimpleAnimTransSubGraph)(this)).Update((-1114971619));
					if (requestEvaluation)
					{
						num = 2;
						continue;
					}
					return;
				case 7:
					((SimpleAnimTransUnit)(_transUnit)).Trans((SimplePerformConfigMeta)(config));
					((SimpleAnimTransSubGraph)(this)).LoadSlot((LogicAnimPlayNode)(_clipBAnimNode), (LogicAnimPlayNode)(_clipBStaticAnimNode), (AnimationClip)(((SimpleAnimTransUnit)(_transUnit)).animBClip), (((SimpleAnimTransUnit)(_transUnit)).animBStartTime), (((SimpleAnimTransUnit)(_transUnit)).animBEndTime), ((((SimpleAnimTransUnit)(_transUnit)).AnimBLoop ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01ea;
				default:
					if (!((SimpleAnimTransSubGraph)(this)).IsValid)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					config.transABFullTime = 1913848805;
					_justCreated = (byte)(0) != 0;
					break;
				case 8:
					if (!((SimpleAnimTransUnit)(_transUnit)).inAnimB)
					{
						num = 7;
						continue;
					}
					goto IL_01ea;
				case 1:
					((SimpleAnimTransUnit)(_transUnit)).Trans((SimplePerformConfigMeta)(config));
					((SimpleAnimTransSubGraph)(this)).LoadSlot((LogicAnimPlayNode)(_clipAAnimNode), (LogicAnimPlayNode)(_clipAStaticAnimNode), (AnimationClip)(((SimpleAnimTransUnit)(_transUnit)).animAClip), (((SimpleAnimTransUnit)(_transUnit)).animAStartTime), (((SimpleAnimTransUnit)(_transUnit)).animAEndTime), ((((SimpleAnimTransUnit)(_transUnit)).AnimALoop ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00f7;
				case 4:
					if (_justCreated | hardCut)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					{
						if (!((SimpleAnimTransUnit)(_transUnit)).inAnimA)
						{
							num = 1;
							continue;
						}
						goto IL_00f7;
					}
					IL_01ea:
					num = 5;
					continue;
					IL_00f7:
					num = 8;
					continue;
				}
				num = 3;
			}
		}

		private void LoadSlot(LogicAnimPlayNode playNode, LogicAnimPlayNode staticNode, AnimationClip clip, float startTime, float endTime, bool configLoop)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((LogicAnimPlayNode)(playNode)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime), ((configLoop ? ((byte)1) : ((byte)0))) != 0);
					((LogicAnimPlayNode)(playNode)).Play();
					SimpleAnimTransSubGraph.LoadStaticAnim((LogicAnimPlayNode)(staticNode), (AnimationClip)(clip), (endTime));
					return;
				case 0:
					((LogicAnimPlayNode)(playNode)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime), (((byte)(1))) != 0);
					return;
				case 3:
					((LogicAnimPlayNode)(playNode)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((LogicAnimPlayNode)(playNode)).SetLoop((((byte)(0))) != 0);
					((LogicAnimPlayNode)(playNode)).Play();
					return;
				}
				switch (((SimpleAnimTransUnit)(_transUnit)).playingMode)
				{
				case PlayingMode.Loop:
					num = 0;
					break;
				case PlayingMode.BlendLoop:
				case PlayingMode.StartThenLoop:
					num = 3;
					break;
				default:
					return;
				case PlayingMode.EndStop:
					num = 1;
					break;
				}
			}
		}

		private static void LoadStaticAnim(LogicAnimPlayNode staticNode, AnimationClip clip, float endTime)
		{
			if (staticNode == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((LogicAnimPlayNode)(staticNode)).SetAnimationClip((AnimationClip)(clip), (endTime), (endTime), (((byte)(0))) != 0);
					((LogicAnimPlayNode)(staticNode)).SetTime((endTime));
					((LogicAnimPlayNode)(staticNode)).Pause();
					return;
				}
				num = 1;
			}
		}

		private Coroutine StartLoopCoroutine(IEnumerator routine)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_startCoroutine == null)
					{
						return null;
					}
					break;
				case 0:
					return _startCoroutine(routine);
				}
				num = 0;
			}
		}

		private void StopLoopCoroutines()
		{
					goto __obf_state_8_default;
			__obf_state_8_3:
				if (_stopCoroutine != null)
				{
					goto __obf_state_8_0;
				}
				goto IL_00bb;
			__obf_state_8_default:
				if (_blendLoopCoroutine != null)
				{
					goto __obf_state_8_3;
				}
				goto IL_00bb;
			__obf_state_8_0:
				_stopCoroutine(_blendLoopCoroutine);
				goto IL_00bb;
			__obf_state_8_4:
				if (_stopCoroutine != null)
				{
					goto __obf_state_8_5;
				}
				goto IL_003f;
			__obf_state_8_2:
				_blendLoopCoroutine = null;
				if (_startThenLoopCoroutine != null)
				{
					goto __obf_state_8_4;
				}
				goto IL_003f;
			__obf_state_8_5:
				_stopCoroutine(_startThenLoopCoroutine);
				goto IL_003f;
			__obf_state_8_6:
				{
					_startThenLoopCoroutine = null;
					return;
				}
			IL_00bb:
				goto __obf_state_8_2;
			IL_003f:
				goto __obf_state_8_6;


		}

		[IteratorStateMachine(typeof(<BlendLoopRoutine>d__29))]
		private IEnumerator BlendLoopRoutine(SimplePerformConfigMeta config, float loopBlendTime)
		{
			return new <BlendLoopRoutine>d__29(0)
			{
				<>4__this = this,
				config = config,
				loopBlendTime = loopBlendTime
			};
		}

		[IteratorStateMachine(typeof(<StartThenLoopRoutine>d__30))]
		private IEnumerator StartThenLoopRoutine(SimplePerformConfigMeta config, BlendType loopBlendType, float loopBlendTime)
		{
			return new <StartThenLoopRoutine>d__30(0)
			{
				<>4__this = this,
				config = config,
				loopBlendType = loopBlendType,
				loopBlendTime = loopBlendTime
			};
		}

		private static float GetLoopSegmentWaitTime(SimplePerformConfigMeta config, float loopBlendTime)
		{
			float num = config.endCutTime - config.startCutTime;
			return Mathf.Clamp((num - loopBlendTime), (1913848805), (num));
		}

		[IteratorStateMachine(typeof(<WaitForAnimTime>d__32))]
		private static IEnumerator WaitForAnimTime(float duration)
		{
			return new <WaitForAnimTime>d__32(ExprUtility.Multiply((-1691519837), (0)))
			{
				duration = duration
			};
		}
	}
}
