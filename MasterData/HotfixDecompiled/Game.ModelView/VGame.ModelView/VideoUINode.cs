namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("视频节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class VideoUINode : TriggerNode, ISkipableNode, IMemoryPackable<VideoUINode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class VideoUINodeFormatter : MemoryPackFormatter<VideoUINode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VideoUINode value)
			{
				VideoUINode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref VideoUINode value)
			{
				VideoUINode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAssetAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoUINode videoUINode = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask<VideoClip> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							videoUINode.videoClip = null;
							goto IL_015e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<VideoClip>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<VideoClip>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						default:
							if (videoUINode.videoSource == VideoSource.VideoClip)
							{
								num2 = 1;
								continue;
							}
							goto IL_013a;
						case 6:
							eTTask = ((ETTask<VideoClip>)(ResUtils.LoadOneAssetAsync<VideoClip>((string)(videoUINode.Video), (string)(((VideoUINode)(videoUINode)).LoaderName)))).GetAwaiter();
							if (!((ETTask<VideoClip>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_006c;
						case 1:
							if (!string.IsNullOrEmpty(videoUINode.Video))
							{
								num2 = 6;
								continue;
							}
							goto IL_013a;
						case 0:
						{
							VideoClip videoClip = ((ETTask<VideoClip>)(eTTask)).GetResult();
							videoUINode.videoClip = videoClip;
							goto IL_015e;
						}
						case 7:
							{
								videoUINode.lastVideoClip = videoUINode.videoClip;
								break;
							}
							IL_015e:
							num2 = 7;
							continue;
							IL_013a:
							num2 = 5;
							continue;
							IL_006c:
							num2 = 0;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public FlowOutput skipOutput;

		[fsSerializeAs("videoSource")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频类型", 0)]
		[MemoryPackOrder(2)]
		public VideoSource videoSource = (VideoSource)(1);

		[fsSerializeAs("videoClip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 0)]
		public VideoClip videoClip;

		public VideoClip lastVideoClip;

		[fsSerializeAs("Video")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频索引", 0)]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 0)]
		public string Video;

		[fsSerializeAs("videoUrl")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频索引", 0)]
		[MemoryPackOrder(4)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 1)]
		public string videoUrl;

		[fsSerializeAs("delayClose")]
		[Game.Base.UniScript.CanvasCore.Design.Name("遇到下个dialogue再关闭", 0)]
		[MemoryPackOrder(5)]
		public bool DelayClose;

		[fsSerializeAs("canSkip")]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可跳过", 0)]
		public bool canSkip;

		[fsSerializeAs("fadeIn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡入时长(秒)", 0)]
		[MemoryPackOrder(7)]
		public float fadeIn;

		[fsSerializeAs("fadeOut")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡出时长(秒)", 0)]
		[MemoryPackOrder(8)]
		public float fadeOut;

		[fsSerializeAs("fadeMode")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡入淡出计时方式", 0)]
		[MemoryPackOrder(9)]
		public EVideoFadeMode fadeMode;

		[fsSerializeAs("triggerOutOnFadeOutStart")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡出开始时触发继续节点", 0)]
		[MemoryPackOrder(10)]
		public bool triggerOutOnFadeOutStart;

		private bool _initFlag;

		public bool hasEnter;

		[NonSerialized]
		public bool outputCalled;

		[NonSerialized]
		private VideoFadeData _fadeData;

		[NonSerialized]
		public string waitPanelCloseName;

		[NonSerialized]
		public ETTask waitPanelCloseTcs;

		private EventDispatcherComponent _eventDispatcherComp;

		public string LoaderName
		{
			get
			{
				int num = 2;
				ALoader aLoader = default;
				ET.Scene scene = default;
				object obj5 = default;
				Story story = default;
				object obj4 = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					object obj;
					switch (num)
					{
					case 1:
						obj3 = null;
						goto IL_00d6;
					case 3:
						return aLoader.Name;
					default:
					{
						ET.Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 0;
						}
						else
						{
							scene = clientScene;
							num = 7;
						}
						break;
					}
					case 4:
					{
						object obj6 = obj5;
						story = ((Node)(this)).GraphAgent<Story>();
						if (obj6 == null)
						{
							obj4 = obj6;
							num = 1;
						}
						else
						{
							obj4 = obj6;
							num = 5;
						}
						break;
					}
					case 0:
						obj = null;
						goto IL_00af;
					case 5:
						obj3 = ((StoryComponent)(obj4)).GetActiveStoryLoader((Story)(story));
						goto IL_00d6;
					case 6:
						aLoader = (ALoader)obj2;
						if (aLoader != null)
						{
							num = 3;
							break;
						}
						return "VideoUINode";
					case 7:
						{
							obj = ((Entity)(scene)).GetComponent<StoryComponent>();
							goto IL_00af;
						}
						IL_00af:
						obj5 = obj;
						num = 4;
						break;
						IL_00d6:
						obj2 = obj3;
						num = 6;
						break;
					}
				}
			}
		}

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		bool ISkipableNode.canSkip => canSkip;

		FlowOutput ISkipableNode.skipOutput => skipOutput;

		Flow ISkipableNode.cachedFlow => cachedFlow;

		string ISkipableNode.waitPanelCloseName
		{
			get
			{
				return waitPanelCloseName;
			}
			set
			{
				waitPanelCloseName = value;
			}
		}

		ETTask ISkipableNode.waitPanelCloseTcs
		{
			get
			{
				return waitPanelCloseTcs;
			}
			set
			{
				waitPanelCloseTcs = value;
			}
		}

		public EventDispatcherComponent eventDispatcherComp
		{
			get
			{
				int num = 2;
				EventDispatcherComponent result = default;
				while (true)
				{
					EventDispatcherComponent eventDispatcherComponent;
					switch (num)
					{
					case 1:
						eventDispatcherComponent = (_eventDispatcherComp = ((Entity)(((Node)(this)).ClientScene())).GetComponent<EventDispatcherComponent>());
						goto IL_0058;
					default:
						eventDispatcherComponent = _eventDispatcherComp;
						if (eventDispatcherComponent == null)
						{
							result = eventDispatcherComponent;
							num = 1;
							break;
						}
						goto IL_0058;
					case 0:
						{
							return result;
						}
						IL_0058:
						result = eventDispatcherComponent;
						num = 0;
						break;
					}
				}
			}
		}

		public VideoFadeData GetFadeData()
		{
						goto __obf_state_1031_default;
			__obf_state_1031_default:
				if (_fadeData == null)
				{
					goto __obf_state_1031_0;
				}
				goto IL_0041;
			__obf_state_1031_0:
				_fadeData = new VideoFadeData();
				goto IL_0041;
			__obf_state_1031_1:
				{
					_fadeData.FadeIn = Mathf.Max((1913848805), (fadeIn));
					_fadeData.FadeOut = Mathf.Max((1913848805), (fadeOut));
					_fadeData.Mode = fadeMode;
					return _fadeData;
				}
			IL_0041:
				goto __obf_state_1031_1;


		}

		[AsyncStateMachine(typeof(<LoadAssetAsync>d__39))]
		public unsafe ETTask LoadAssetAsync()
		{
			<LoadAssetAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINode.<LoadAssetAsync>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnPostGraphStoped()
		{
						goto __obf_state_1032_default;
			__obf_state_1032_default:
				if (hasEnter)
				{
					goto __obf_state_1032_0;
				}
				return;
			__obf_state_1032_0:
				hasEnter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (!DelayClose)
				{
					goto __obf_state_1032_1;
				}
				return;
			__obf_state_1032_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = "FullScreenVideoPanel"
					};
					TraceRt.ViewEnter((ExprUtility.Add((-1304269401), (1642717117))));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					return;
				}


		}

		public override void OnValidate(Graph assignedGraph)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((VideoUINode)(this)).LoadAssetAsync())).Coroutine();
					_initFlag = (byte)(1) != 0;
					return;
				}
				TraceRt.ViewEnter((474832507));
				((FlowNode)(this)).OnValidate((Graph)(assignedGraph));
				TraceRt.ViewExit();
				if (!_initFlag)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		static VideoUINode()
		{
			VideoUINode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1033_default;
			__obf_state_1033_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EVideoFadeMode>)(new UnmanagedFormatter<EVideoFadeMode>()));
				return;
			__obf_state_1033_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VideoSource>)(new UnmanagedFormatter<VideoSource>()));
				goto IL_0051;
			__obf_state_1033_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VideoUINode[]>())
				{
					goto __obf_state_1033_9;
				}
				goto IL_0039;
			__obf_state_1033_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0049;
			__obf_state_1033_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VideoUINode>)(new VideoUINodeFormatter()));
				goto IL_0137;
			__obf_state_1033_5:
				if (!MemoryPackFormatterProvider.IsRegistered<EVideoFadeMode>())
				{
					goto __obf_state_1033_0;
				}
				return;
			__obf_state_1033_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1033_3;
				}
				goto IL_0049;
			__obf_state_1033_4:
				if (!MemoryPackFormatterProvider.IsRegistered<VideoSource>())
				{
					goto __obf_state_1033_6;
				}
				goto IL_0051;
			__obf_state_1033_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VideoUINode[]>)(new ArrayFormatter<VideoUINode>()));
				goto IL_0039;
			__obf_state_1033_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<VideoUINode>())
					{
						goto __obf_state_1033_7;
					}
					goto IL_0137;
				}
			IL_0039:
				goto __obf_state_1033_2;
			IL_0051:
				goto __obf_state_1033_5;
			IL_0137:
				goto __obf_state_1033_1;
			IL_0049:
				goto __obf_state_1033_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref VideoUINode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.videoSource);
			writer.WriteString(value.Video);
			writer.WriteString(value.videoUrl);
			writer.WriteUnmanaged(in value.DelayClose, in value.canSkip, in value.fadeIn, in value.fadeOut, in value.fadeMode, in value.triggerOutOnFadeOutStart, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref VideoUINode? value)
		{
			int num = 84;
			byte b = default;
			float num2 = default;
			VideoSource videoSource = default;
			bool flag2 = default;
			int iD = default;
			bool flag = default;
			bool delayClose = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text3 = default;
			string video = default;
			string text2 = default;
			float num3 = default;
			EVideoFadeMode eVideoFadeMode = default;
			int num4 = default;
			string text = default;
			int num5 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 83;
						break;
					}
					goto IL_0ff8;
				case 19:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0ccc;
				case 60:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0ff8;
				case 40:
					if (3 <= b)
					{
						num = 99;
						break;
					}
					goto IL_046d;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (12))
					{
						num = 72;
						break;
					}
					goto IL_0ff8;
				case 16:
					num = ((value == null) ? 14 : 51);
					break;
				case 63:
					value.videoSource = videoSource;
					goto IL_10ce;
				case 61:
					value.canSkip = flag2;
					goto IL_0d89;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 81;
						break;
					}
					goto IL_0ff8;
				case 10:
					if (7 <= b)
					{
						num = 63;
						break;
					}
					goto IL_10ce;
				case 3:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_02a4;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
						num = 106;
						break;
					}
					goto IL_0ff8;
				case 38:
					if (11 <= b)
					{
						num = 102;
						break;
					}
					goto IL_040e;
				case 7:
					value.videoUrl = text2;
					goto IL_0edf;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 15;
						break;
					}
					goto IL_0ff8;
				case 102:
					value.canSkip = flag2;
					goto IL_040e;
				case 64:
					value._UID = uID;
					goto IL_1116;
				case 99:
					value._grouptag = grouptag;
					goto IL_046d;
				case 35:
					value = null;
					return;
				case 39:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_02d8;
				case 44:
					if (8 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0f89;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&delayClose)));
					if (b != 10)
					{
						num = 4;
						break;
					}
					goto IL_0ff8;
				case 98:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 95;
						break;
					}
					goto IL_0ff8;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_117b;
				case 27:
					value._UID = uID;
					goto IL_02a4;
				case 8:
					if ((12) <= b)
					{
						num = 71;
						break;
					}
					goto IL_0c1e;
				case 30:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0c92;
				case 67:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 98;
						break;
					}
					goto IL_0ff8;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					videoSource = value.videoSource;
					video = value.Video;
					text2 = value.videoUrl;
					delayClose = value.DelayClose;
					flag2 = value.canSkip;
					num2 = value.fadeIn;
					num3 = value.fadeOut;
					eVideoFadeMode = value.fadeMode;
					flag = value.triggerOutOnFadeOutStart;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&delayClose)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVideoFadeMode>(out *(EVideoFadeMode*)((UIntPtr)(&eVideoFadeMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0939;
				case 12:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_08ea;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVideoFadeMode>(out *(EVideoFadeMode*)((UIntPtr)(&eVideoFadeMode)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 36;
						break;
					}
					goto IL_0ff8;
				case 92:
					if (8 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0402;
				case 89:
					value.DelayClose = delayClose;
					goto IL_0512;
				case 77:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_117b;
				case 96:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0fa1;
				case 83:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 91;
						break;
					}
					goto IL_0ff8;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 78;
						break;
					}
					goto IL_0ff8;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0ff8;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					videoSource = value.videoSource;
					video = value.Video;
					text2 = value.videoUrl;
					delayClose = value.DelayClose;
					flag2 = value.canSkip;
					num2 = value.fadeIn;
					num3 = value.fadeOut;
					eVideoFadeMode = value.fadeMode;
					flag = value.triggerOutOnFadeOutStart;
					num4 = value.nodeIndex;
					goto IL_0ff0;
				case 101:
					value._tag = text3;
					goto IL_0caa;
				case 53:
					if (9 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0edf;
				case 103:
					value._tag = text3;
					goto IL_11c5;
				case 79:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 64;
						break;
					}
					goto IL_1116;
				case 68:
					if (value != null)
					{
						goto IL_0939;
					}
					goto IL_12ad;
				case 1:
					if (7 <= b)
					{
						num = 104;
						break;
					}
					goto IL_0ce4;
				case 33:
					value._ID = iD;
					goto IL_0fa1;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 13)
					{
						num = 74;
						break;
					}
					goto IL_0ff8;
				case 94:
					value._name = text;
					goto IL_0254;
				case 50:
					if (16 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 45:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.videoSource = videoSource;
					value.Video = video;
					value.videoUrl = text2;
					value.DelayClose = delayClose;
					value.canSkip = flag2;
					value.fadeIn = num2;
					value.fadeOut = num3;
					value.fadeMode = eVideoFadeMode;
					value.triggerOutOnFadeOutStart = flag;
					value.nodeIndex = num4;
					return;
				case 46:
					if ((12) <= b)
					{
						num = 90;
						break;
					}
					goto IL_0739;
				case 22:
					value.fadeOut = num3;
					goto IL_0a2a;
				case 107:
					value.nodeIndex = num4;
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
						num = 88;
						break;
					}
					goto IL_0ff8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 35;
						break;
					}
					num5 = (MemoryPackSerializer.release ? 16 : 16);
					num = 97;
					break;
				case 105:
					if (16 <= b)
					{
						num = 107;
						break;
					}
					return;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 13)
					{
						num = 108;
						break;
					}
					goto IL_0ff8;
				case 87:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, float, float, EVideoFadeMode, bool, int>(out *(bool*)((UIntPtr)(&delayClose)), out *(bool*)((UIntPtr)(&flag2)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(EVideoFadeMode*)((UIntPtr)(&eVideoFadeMode)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)));
					goto IL_12ad;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0ff8;
				case 69:
					value.triggerOutOnFadeOutStart = flag;
					goto IL_0a95;
				case 47:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0582;
				case 97:
					b2 = (byte)num5;
					num = ((b == b2) ? 57 : 66);
					break;
				case 25:
					if (14 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0a66;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 16;
					goto IL_0ff8;
				case 41:
					value._ID = iD;
					goto IL_08ea;
				case 11:
					value = new VideoUINode();
					num = ((!MemoryPackSerializer.release) ? 3 : 79);
					break;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 67;
						break;
					}
					goto IL_0ff8;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 16)
					{
					}
					goto IL_0ff8;
				case 24:
					if (14 <= b)
					{
						num = 85;
						break;
					}
					goto IL_12b9;
				case 80:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0a95;
				case 56:
					if (13 <= b)
					{
						num = 21;
						break;
					}
					goto IL_034b;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 7)
					{
						num = 82;
						break;
					}
					goto IL_0ff8;
				case 32:
					if (11 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0d89;
				case 109:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0ff8;
				case 18:
					value.Video = video;
					goto IL_0f89;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text3 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					videoSource = (VideoSource)(0);
					video = null;
					text2 = null;
					delayClose = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num2 = 1913848805;
					num3 = 1913848805;
					eVideoFadeMode = (EVideoFadeMode)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = 0;
					goto IL_0ff0;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0ff8;
				case 55:
					value.triggerOutOnFadeOutStart = flag;
					goto IL_02d8;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_0ff8;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(VideoUINode)), ((b2)), ((b)));
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 100;
						break;
					}
					goto IL_0ff8;
				case 42:
					value.videoUrl = text2;
					goto IL_0c92;
				case 59:
					if (2 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0254;
				case 66:
					num = ((b > b2) ? 54 : 16);
					break;
				case 76:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 103;
						break;
					}
					goto IL_11c5;
				case 17:
					value.nodeIndex = num4;
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0ff8;
				case 82:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 28;
						break;
					}
					goto IL_0ff8;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 43;
						break;
					}
					goto IL_0ff8;
				case 57:
					num = ((value != null) ? 2 : 87);
					break;
				case 52:
					value.DelayClose = delayClose;
					goto IL_0582;
				case 0:
					value.fadeMode = eVideoFadeMode;
					goto IL_0a66;
				case 75:
					if (10 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0512;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (12))
					{
						num = 93;
						break;
					}
					goto IL_0ff8;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_0ff8;
				case 23:
					if (2 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0d08;
				case 85:
					value.fadeMode = eVideoFadeMode;
					goto IL_12b9;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0455;
				case 73:
					value.Video = video;
					goto IL_0402;
				case 65:
					value._name = text;
					goto IL_0d08;
				case 21:
					value.fadeOut = num3;
					goto IL_034b;
				case 86:
					if (13 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0a2a;
				case 71:
					value.fadeIn = num2;
					goto IL_0c1e;
				case 13:
					value._grouptag = grouptag;
					goto IL_0ccc;
				case 104:
					value.videoSource = videoSource;
					goto IL_0ce4;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVideoFadeMode>(out *(EVideoFadeMode*)((UIntPtr)(&eVideoFadeMode)));
					if (b != 14)
					{
						num = 37;
						break;
					}
					goto IL_0ff8;
				case 62:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0455;
				case 90:
					value.fadeIn = num2;
					goto IL_0739;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&delayClose)));
					if (b != 10)
					{
						num = 70;
						break;
					}
					goto IL_0ff8;
				case 58:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 101;
							break;
						}
						goto IL_0caa;
					}
					IL_0ccc:
					num = 58;
					break;
					IL_02a4:
					num = 23;
					break;
					IL_0fa1:
					num = 62;
					break;
					IL_0455:
					num = 1;
					break;
					IL_0d08:
					num = 19;
					break;
					IL_0512:
					num = 32;
					break;
					IL_046d:
					num = 76;
					break;
					IL_0402:
					num = 30;
					break;
					IL_08ea:
					num = 77;
					break;
					IL_0939:
					num = 45;
					break;
					IL_0d89:
					num = 46;
					break;
					IL_0c92:
					num = 75;
					break;
					IL_034b:
					num = 25;
					break;
					IL_0c1e:
					num = 56;
					break;
					IL_12b9:
					num = 39;
					break;
					IL_117b:
					num = 10;
					break;
					IL_10ce:
					num = 92;
					break;
					IL_0a66:
					num = 80;
					break;
					IL_0582:
					num = 38;
					break;
					IL_0a95:
					num = 50;
					break;
					IL_0f89:
					num = 53;
					break;
					IL_02d8:
					num = 105;
					break;
					IL_1116:
					num = 59;
					break;
					IL_0a2a:
					num = 24;
					break;
					IL_0739:
					num = 86;
					break;
					IL_0254:
					num = 40;
					break;
					IL_0ce4:
					num = 44;
					break;
					IL_12ad:
					num = 11;
					break;
					IL_0edf:
					num = 47;
					break;
					IL_11c5:
					num = 96;
					break;
					IL_0caa:
					num = 12;
					break;
					IL_0ff0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 109 : 48);
						break;
					}
					goto IL_0ff8;
					IL_0ff8:
					num = 68;
					break;
					IL_040e:
					num = 8;
					break;
				}
			}
		}
	}
}
