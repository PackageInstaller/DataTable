namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("黑屏长字幕", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LongSubtitleNode : TriggerNode, ICutToNodeBase, IResCollector, IMemoryPackable<LongSubtitleNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LongSubtitleNodeFormatter : MemoryPackFormatter<LongSubtitleNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LongSubtitleNode value)
			{
				LongSubtitleNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LongSubtitleNode value)
			{
				LongSubtitleNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSpriteAsync>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LongSubtitleNode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LongSubtitleNode longSubtitleNode = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<Sprite> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005c;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((!string.IsNullOrEmpty(longSubtitleNode.ImgBg)) ? 6 : 4);
							continue;
						case 5:
						{
							Sprite imgSprite = ((ETTask<Sprite>)(eTTask)).GetResult();
							longSubtitleNode.ImgSprite = imgSprite;
							goto IL_013b;
						}
						case 6:
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadSpriteAsync((string)(longSubtitleNode.ImgBg), (string)(((LongSubtitleNode)(longSubtitleNode)).LoaderName)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005c;
						case 4:
							longSubtitleNode.ImgSprite = null;
							goto IL_013b;
						case 2:
							{
								longSubtitleNode._lastImgSprite = longSubtitleNode.ImgSprite;
								break;
							}
							IL_013b:
							num2 = 2;
							continue;
							IL_005c:
							num2 = 5;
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

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("TxtStyle")]
		[Game.Base.UniScript.CanvasCore.Design.Name("字幕风格", 0)]
		[MemoryPackOrder(0)]
		public LongSubtitlesData.ETxtStyle TxtStyle;

		[fsSerializeAs("AlignmentH")]
		[Game.Base.UniScript.CanvasCore.Design.Name("水平布局", 0)]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public LongSubtitlesData.EAlignmentH AlignmentH = (LongSubtitlesData.EAlignmentH)(1);

		[fsSerializeAs("AlignmentV")]
		[Game.Base.UniScript.CanvasCore.Design.Name("垂直布局", 0)]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public LongSubtitlesData.EAlignmentV AlignmentV = (LongSubtitlesData.EAlignmentV)(1);

		[fsSerializeAs("TxtAlignmentH")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字水平布局", 0)]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public LongSubtitlesData.ETxtAlignmentH TxtAlignmentH = (LongSubtitlesData.ETxtAlignmentH)(1);

		[fsSerializeAs("TxtAlignmentV")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字垂直布局", 0)]
		[MemoryPackOrder(4)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public LongSubtitlesData.ETxtAlignmentV TxtAlignmentV = (LongSubtitlesData.ETxtAlignmentV)ExprUtility.Xor((-2097817526), (-2097817525));

		[fsSerializeAs("TxtOffset")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字偏移", 0)]
		[MemoryPackOrder(5)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public Vector2 TxtOffset = Vector2.zero;

		[fsSerializeAs("FontSize")]
		[Game.Base.UniScript.CanvasCore.Design.Name("字体大小", 0)]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public int FontSize = 38;

		[fsSerializeAs("TxtWidth")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文本宽度", 0)]
		[MemoryPackOrder(7)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("TxtStyle", 2)]
		public int TxtWidth = 500;

		[fsSerializeAs("Txt")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文本内容", 0)]
		[MemoryPackOrder(8)]
		[TextAreaField(3)]
		public string Txt = "";

		[fsSerializeAs("TxtAppearStyle")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字渐入方式", 0)]
		[MemoryPackOrder(9)]
		public LongSubtitlesData.EAppearStyle TxtAppearStyle;

		[fsSerializeAs("TxtFadeIn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字渐入时间", 0)]
		[MemoryPackOrder(10)]
		public float TxtFadeIn = 1908845755;

		[fsSerializeAs("TxtFadeOut")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字渐隐时间", 0)]
		[MemoryPackOrder(11)]
		public float TxtFadeOut = 1908845755;

		[fsSerializeAs("TxtFadeInNextDelay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("渐入间隔", 0)]
		[MemoryPackOrder(12)]
		public float TxtFadeInNextDelay = -300083321;

		[fsSerializeAs("TxtAppearDelay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字出现延迟", 0)]
		[MemoryPackOrder(13)]
		public float TxtAppearDelay = 1908845755;

		[fsSerializeAs("TxtDisAppearDelay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字消失延迟", 0)]
		[MemoryPackOrder(14)]
		public float TxtDisAppearDelay = 1671585825;

		[fsSerializeAs("ChangeTxtColor")]
		[Game.Base.UniScript.CanvasCore.Design.Name("更改文字颜色", 0)]
		[MemoryPackOrder(25)]
		public bool ChangeTxtColor;

		[fsSerializeAs("TxtColor")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字颜色", 0)]
		[MemoryPackOrder(15)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("ChangeTxtColor", 1)]
		public Color TxtColor = Color.black;

		[fsSerializeAs("BgStyle")]
		[Game.Base.UniScript.CanvasCore.Design.Name("背景风格", 0)]
		[MemoryPackOrder(16)]
		public LongSubtitlesData.EBgStyle BgStyle;

		private LongSubtitlesData.EBgStyle _lastBgStyle;

		[fsSerializeAs("ImgSprite")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("BgStyle", 2)]
		public Sprite ImgSprite;

		private Sprite _lastImgSprite;

		[fsSerializeAs("EqualRatio")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景等比拉伸", 0)]
		[MemoryPackOrder(18)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("BgStyle", 2)]
		public bool EqualRatio;

		[fsSerializeAs("ImgBg")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景", 0)]
		[MemoryPackOrder(19)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("BgStyle", 2)]
		public string ImgBg;

		[fsSerializeAs("ImgBgFadeIn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景渐入时间", 0)]
		[MemoryPackOrder(20)]
		public float ImgBgFadeIn = 1908845755;

		[fsSerializeAs("ImgBgFadeOut")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景渐隐时间", 0)]
		[MemoryPackOrder(21)]
		public float ImgBgFadeOut = 1908845755;

		[fsSerializeAs("ImgBgDisappearDelay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景消失延迟", 0)]
		[MemoryPackOrder(22)]
		public float ImgBgDisappearDelay = 1671585825;

		[fsSerializeAs("ImgBgColor")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片颜色", 0)]
		[MemoryPackOrder(24)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("BgStyle", 2)]
		public Color ImgBgColor = Color.white;

		[fsSerializeAs("ShowSkipButton")]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示跳过按钮", 0)]
		[MemoryPackOrder(23)]
		public bool ShowSkipButton = (byte)(1) != 0;

		[fsSerializeAs("AsCutToNode")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视作转场节点", 0)]
		[MemoryPackOrder(23)]
		public bool AsCutToNode = (byte)(1) != 0;

		public const string ResLoadPath = "VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab";

		public string LoaderName
		{
			get
			{
				int num = 0;
				ET.Scene scene = default;
				ALoader aLoader = default;
				object obj4 = default;
				object obj3 = default;
				Story story = default;
				object obj2 = default;
				while (true)
				{
					object obj6;
					object obj5;
					switch (num)
					{
					default:
					{
						ET.Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 7;
						}
						else
						{
							scene = clientScene;
							num = 5;
						}
						continue;
					}
					case 6:
						aLoader = (ALoader)obj4;
						if (aLoader != null)
						{
							num = 3;
							continue;
						}
						return "LongSubtitleNode";
					case 3:
						return aLoader.Name;
					case 5:
						obj6 = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_00ac;
					case 7:
						obj6 = null;
						goto IL_00ac;
					case 1:
						obj5 = ((StoryComponent)(obj3)).GetActiveStoryLoader((Story)(story));
						break;
					case 2:
						obj5 = null;
						break;
					case 4:
						{
							object obj = obj2;
							story = ((Node)(this)).GraphAgent<Story>();
							if (obj == null)
							{
								obj3 = obj;
								num = 2;
							}
							else
							{
								obj3 = obj;
								num = 1;
							}
							continue;
						}
						IL_00ac:
						obj2 = obj6;
						num = 4;
						continue;
					}
					obj4 = obj5;
					num = 6;
				}
			}
		}

		public override bool blockOnPrepare => ImgBgFadeIn == 1913848805;

		public void SetDataTo(LongSubtitlesData d)
		{
			d.TxtStyle = TxtStyle;
			d.AlignmentH = AlignmentH;
			d.AlignmentV = AlignmentV;
			d.TxtAlignmentH = TxtAlignmentH;
			d.TxtAlignmentV = TxtAlignmentV;
			d.FontSize = FontSize;
			d.TxtWidth = TxtWidth;
			d.Txt = Txt;
			d.TxtAppearStyle = TxtAppearStyle;
			d.TxtFadeIn = TxtFadeIn;
			d.TxtFadeOut = TxtFadeOut;
			d.TxtFadeInNextDelay = TxtFadeInNextDelay;
			d.TxtAppearDelay = TxtAppearDelay;
			d.TxtDisAppearDelay = TxtDisAppearDelay;
			d.TxtOffset = TxtOffset;
			d.ChangeTxtColor = ChangeTxtColor;
			d.TxtColor = TxtColor;
			d.BgStyle = BgStyle;
			d.ShowSkipButton = ShowSkipButton;
			d.ImgBg = ImgBg;
			d.EqualRatio = EqualRatio;
			d.ImgSprite = ImgSprite;
			d.ImgBgColor = ImgBgColor;
			d.ImgBgFadeIn = ImgBgFadeIn;
			d.ImgBgFadeOut = ImgBgFadeOut;
			d.ImgBgDisappearDelay = ImgBgDisappearDelay;
		}

		[AsyncStateMachine(typeof(<LoadSpriteAsync>d__35))]
		public unsafe ETTask LoadSpriteAsync()
		{
			<LoadSpriteAsync>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LongSubtitleNode.<LoadSpriteAsync>d__35*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GatherResources(List<string> lstRes)
		{
			lstRes.Add("VGameUI/LongSubtitles/Prefabs/LongSubtitlesPanel.prefab");
		}

		static LongSubtitleNode()
		{
			LongSubtitleNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_970_default;
			__obf_state_970_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.ETxtAlignmentH>)(new UnmanagedFormatter<LongSubtitlesData.ETxtAlignmentH>()));
				goto IL_0196;
			__obf_state_970_19:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_01e4;
			__obf_state_970_1:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.EAppearStyle>())
				{
					goto __obf_state_970_11;
				}
				goto IL_0142;
			__obf_state_970_14:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.EAlignmentV>)(new UnmanagedFormatter<LongSubtitlesData.EAlignmentV>()));
				goto IL_0200;
			__obf_state_970_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.EBgStyle>)(new UnmanagedFormatter<LongSubtitlesData.EBgStyle>()));
				return;
			__obf_state_970_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.EAppearStyle>)(new UnmanagedFormatter<LongSubtitlesData.EAppearStyle>()));
				goto IL_0142;
			__obf_state_970_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.EAlignmentH>)(new UnmanagedFormatter<LongSubtitlesData.EAlignmentH>()));
				goto IL_01a1;
			__obf_state_970_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitleNode[]>)(new ArrayFormatter<LongSubtitleNode>()));
				goto IL_0238;
			__obf_state_970_6:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitleNode[]>())
				{
					goto __obf_state_970_5;
				}
				goto IL_0238;
			__obf_state_970_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitleNode>())
				{
					goto __obf_state_970_13;
				}
				goto IL_018b;
			__obf_state_970_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.ETxtAlignmentV>)(new UnmanagedFormatter<LongSubtitlesData.ETxtAlignmentV>()));
				goto IL_0180;
			__obf_state_970_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_970_19;
				}
				goto IL_01e4;
			__obf_state_970_0:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.EBgStyle>())
				{
					goto __obf_state_970_8;
				}
				return;
			__obf_state_970_2:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.EAlignmentH>())
				{
					goto __obf_state_970_9;
				}
				goto IL_01a1;
			__obf_state_970_16:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.ETxtStyle>())
				{
					goto __obf_state_970_12;
				}
				goto IL_01ac;
			__obf_state_970_18:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.ETxtAlignmentH>())
				{
					goto __obf_state_970_4;
				}
				goto IL_0196;
			__obf_state_970_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitlesData.ETxtStyle>)(new UnmanagedFormatter<LongSubtitlesData.ETxtStyle>()));
				goto IL_01ac;
			__obf_state_970_15:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.ETxtAlignmentV>())
				{
					goto __obf_state_970_3;
				}
				goto IL_0180;
			__obf_state_970_17:
				if (!MemoryPackFormatterProvider.IsRegistered<LongSubtitlesData.EAlignmentV>())
				{
					goto __obf_state_970_14;
				}
				goto IL_0200;
			__obf_state_970_13:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LongSubtitleNode>)(new LongSubtitleNodeFormatter()));
					goto IL_018b;
				}
			IL_0200:
				goto __obf_state_970_18;
			IL_01ac:
				goto __obf_state_970_2;
			IL_0196:
				goto __obf_state_970_15;
			IL_0142:
				goto __obf_state_970_0;
			IL_0180:
				goto __obf_state_970_1;
			IL_01e4:
				goto __obf_state_970_16;
			IL_018b:
				goto __obf_state_970_6;
			IL_0238:
				goto __obf_state_970_7;
			IL_01a1:
				goto __obf_state_970_17;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LongSubtitleNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (33) : ExprUtility.Add((-1712765078), (1712765111)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.TxtStyle, in value.AlignmentH, in value.AlignmentV, in value.TxtAlignmentH, in value.TxtAlignmentV, in value.TxtOffset, in value.FontSize, in value.TxtWidth);
			writer.WriteString(value.Txt);
			writer.WriteUnmanaged(in value.TxtAppearStyle, in value.TxtFadeIn, in value.TxtFadeOut, in value.TxtFadeInNextDelay, in value.TxtAppearDelay, in value.TxtDisAppearDelay, in value.TxtColor, in value.BgStyle, in value.EqualRatio);
			writer.WriteString(value.ImgBg);
			writer.WriteUnmanaged(in value.ImgBgFadeIn, in value.ImgBgFadeOut, in value.ImgBgDisappearDelay, in value.ShowSkipButton, in value.AsCutToNode, in value.ImgBgColor, in value.ChangeTxtColor, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LongSubtitleNode? value)
		{
			int num = 13;
			bool asCutToNode = default;
			Color imgBgColor = default;
			byte b = default;
			float txtAppearDelay = default;
			float txtDisAppearDelay = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			LongSubtitlesData.ETxtStyle txtStyle = default;
			LongSubtitlesData.EAlignmentH alignmentH = default;
			LongSubtitlesData.EAlignmentV alignmentV = default;
			LongSubtitlesData.ETxtAlignmentH txtAlignmentH = default;
			LongSubtitlesData.ETxtAlignmentV txtAlignmentV = default;
			Vector2 txtOffset = default;
			int fontSize = default;
			int txtWidth = default;
			LongSubtitlesData.EAppearStyle txtAppearStyle = default;
			float txtFadeIn = default;
			float txtFadeOut = default;
			float txtFadeInNextDelay = default;
			Color txtColor = default;
			LongSubtitlesData.EBgStyle bgStyle = default;
			bool equalRatio = default;
			float imgBgFadeIn = default;
			float imgBgFadeOut = default;
			float imgBgDisappearDelay = default;
			bool showSkipButton = default;
			bool changeTxtColor = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string txt = default;
			string imgBg = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 106:
					value.AsCutToNode = asCutToNode;
					goto IL_1d8f;
				case 121:
					value.ImgBgColor = imgBgColor;
					goto IL_0c77;
				case 17:
					if ((25) <= b)
					{
						num = 144;
						break;
					}
					goto IL_03fc;
				case 51:
					value.TxtAppearDelay = txtAppearDelay;
					goto IL_0824;
				case 67:
					if (ExprUtility.Add((2138361805), (-2138361779)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_077f;
				case 203:
					value.TxtDisAppearDelay = txtDisAppearDelay;
					goto IL_0385;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TxtStyle = txtStyle;
					value.AlignmentH = alignmentH;
					value.AlignmentV = alignmentV;
					value.TxtAlignmentH = txtAlignmentH;
					value.TxtAlignmentV = txtAlignmentV;
					value.TxtOffset = txtOffset;
					value.FontSize = fontSize;
					value.TxtWidth = txtWidth;
					value.Txt = txt;
					value.TxtAppearStyle = txtAppearStyle;
					value.TxtFadeIn = txtFadeIn;
					value.TxtFadeOut = txtFadeOut;
					value.TxtFadeInNextDelay = txtFadeInNextDelay;
					value.TxtAppearDelay = txtAppearDelay;
					value.TxtDisAppearDelay = txtDisAppearDelay;
					value.TxtColor = txtColor;
					value.BgStyle = bgStyle;
					value.EqualRatio = equalRatio;
					value.ImgBg = imgBg;
					value.ImgBgFadeIn = imgBgFadeIn;
					value.ImgBgFadeOut = imgBgFadeOut;
					value.ImgBgDisappearDelay = imgBgDisappearDelay;
					value.ShowSkipButton = showSkipButton;
					value.AsCutToNode = asCutToNode;
					value.ImgBgColor = imgBgColor;
					value.ChangeTxtColor = changeTxtColor;
					value.nodeIndex = num2;
					return;
				case 192:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentV>(out *(LongSubtitlesData.ETxtAlignmentV*)((UIntPtr)(&txtAlignmentV)));
					if (b != 11)
					{
						num = 162;
						break;
					}
					goto IL_1958;
				case 147:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 48;
						break;
					}
					goto IL_1f50;
				case 100:
					if (5 <= b)
					{
						num = 199;
						break;
					}
					goto IL_0738;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentH>(out *(LongSubtitlesData.EAlignmentH*)((UIntPtr)(&alignmentH)));
					if (b != 8)
					{
						num = 156;
						break;
					}
					goto IL_1958;
				case 60:
					if (value != null)
					{
						goto IL_0744;
					}
					goto IL_1a62;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&asCutToNode)));
					if (b != (0x23965891 ^ 597055631))
					{
						num = 27;
						break;
					}
					goto IL_1958;
				case 68:
					if (32 <= b)
					{
						num = 6;
						break;
					}
					goto IL_1362;
				case 125:
					if (17 <= b)
					{
						num = 4;
						break;
					}
					goto IL_03e4;
				case 34:
					value.TxtFadeInNextDelay = txtFadeInNextDelay;
					goto IL_0391;
				case 174:
					if (16 <= b)
					{
						num = 129;
						break;
					}
					goto IL_1212;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fontSize)));
					if (b != 13)
					{
						num = 23;
						break;
					}
					goto IL_1958;
				case 56:
					value.ImgBgDisappearDelay = imgBgDisappearDelay;
					goto IL_0ff5;
				case 20:
					if (20 <= b)
					{
						num = 209;
						break;
					}
					goto IL_217f;
				case 33:
					value.TxtAlignmentH = txtAlignmentH;
					goto IL_25af;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeOut)));
					if (b != 18)
					{
						num = 165;
						break;
					}
					goto IL_1958;
				case 133:
					value._name = text;
					goto IL_0e33;
				case 122:
					if (ExprUtility.Xor((1470916642), (1470916667)) <= b)
					{
						num = 85;
						break;
					}
					goto IL_223e;
				case 145:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_136e;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 130;
						break;
					}
					goto IL_1958;
				case 136:
					value.TxtWidth = txtWidth;
					goto IL_1271;
				case 54:
					value.BgStyle = bgStyle;
					goto IL_0906;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EBgStyle>(out *(LongSubtitlesData.EBgStyle*)((UIntPtr)(&bgStyle)));
					if (b != 23)
					{
						num = 143;
						break;
					}
					goto IL_1958;
				case 193:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fontSize)));
					if (b != 13)
					{
						num = 105;
						break;
					}
					goto IL_1958;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0acc;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&imgBgColor)));
					if (b != ExprUtility.Add((-883016648), (883016679)))
					{
						num = 46;
						break;
					}
					goto IL_1958;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeInNextDelay)));
					if (b != 19)
					{
						num = 138;
						break;
					}
					goto IL_1958;
				case 98:
					value._tag = text2;
					goto IL_1317;
				case 126:
					num = ((b > b2) ? 141 : 212);
					break;
				case 156:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentV>(out *(LongSubtitlesData.EAlignmentV*)((UIntPtr)(&alignmentV)));
					if (b != 9)
					{
						num = 52;
						break;
					}
					goto IL_1958;
				case 208:
					value.TxtDisAppearDelay = txtDisAppearDelay;
					goto IL_03ab;
				case 103:
					value.ImgBgFadeOut = imgBgFadeOut;
					goto IL_1d23;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&asCutToNode)));
					if (b != (0x23965891 ^ 597055631))
					{
						num = 41;
						break;
					}
					goto IL_1958;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentH>(out *(LongSubtitlesData.ETxtAlignmentH*)((UIntPtr)(&txtAlignmentH)));
					if (b != 10)
					{
						num = 80;
						break;
					}
					goto IL_1958;
				case 24:
					value.TxtFadeOut = txtFadeOut;
					goto IL_1e40;
				case 143:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&equalRatio)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 21;
						break;
					}
					goto IL_1958;
				case 164:
					value.TxtFadeInNextDelay = txtFadeInNextDelay;
					goto IL_25e6;
				case 74:
					b2 = (byte)num4;
					num = ((b != b2) ? 126 : 159);
					break;
				case 72:
					if (13 <= b)
					{
						num = 66;
						break;
					}
					goto IL_224a;
				case 44:
					value._grouptag = grouptag;
					goto IL_203d;
				case 153:
					value._tag = text2;
					goto IL_2303;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtAppearDelay)));
					if (b != 20)
					{
						num = 151;
						break;
					}
					goto IL_1958;
				case 172:
					if (18 <= b)
					{
						num = 186;
						break;
					}
					goto IL_24dc;
				case 190:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 33)
					{
					}
					goto IL_1958;
				case 159:
					num = ((value == null) ? 168 : 167);
					break;
				case 104:
					if (ExprUtility.Xor((1715253908), (1715253903)) <= b)
					{
						num = 132;
						break;
					}
					goto IL_1ca2;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtStyle>(out *(LongSubtitlesData.ETxtStyle*)((UIntPtr)(&txtStyle)));
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_1958;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					txtStyle = (LongSubtitlesData.ETxtStyle)ExprUtility.Multiply((-1691519837), (0));
					alignmentH = (LongSubtitlesData.EAlignmentH)ExprUtility.Multiply((-1691519837), (0));
					alignmentV = (LongSubtitlesData.EAlignmentV)(0);
					txtAlignmentH = (LongSubtitlesData.ETxtAlignmentH)(0);
					txtAlignmentV = (LongSubtitlesData.ETxtAlignmentV)ExprUtility.Multiply((-1691519837), (0));
					txtOffset = default;
					fontSize = 0;
					txtWidth = 0;
					txt = null;
					txtAppearStyle = (LongSubtitlesData.EAppearStyle)ExprUtility.Multiply((-1691519837), (0));
					txtFadeIn = 1913848805;
					txtFadeOut = 1913848805;
					txtFadeInNextDelay = 1913848805;
					txtAppearDelay = 1913848805;
					txtDisAppearDelay = 1913848805;
					txtColor = default;
					bgStyle = (LongSubtitlesData.EBgStyle)(0);
					equalRatio = (byte)(0) != 0;
					imgBg = null;
					imgBgFadeIn = 1913848805;
					imgBgFadeOut = 1913848805;
					imgBgDisappearDelay = 1913848805;
					showSkipButton = (byte)(0) != 0;
					asCutToNode = (byte)(0) != 0;
					imgBgColor = default;
					changeTxtColor = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1f76;
				case 195:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&txtOffset)));
					if (b != (12))
					{
						num = 88;
						break;
					}
					goto IL_1958;
				case 176:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EBgStyle>(out *(LongSubtitlesData.EBgStyle*)((UIntPtr)(&bgStyle)));
					if (b != 23)
					{
						num = 184;
						break;
					}
					goto IL_1958;
				case 200:
					if (10 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0c83;
				case 146:
					value.EqualRatio = equalRatio;
					goto IL_1881;
				case 7:
					value.ImgBgFadeIn = imgBgFadeIn;
					goto IL_12cb;
				case 107:
					value.AlignmentH = alignmentH;
					goto IL_0963;
				case 198:
					value.TxtAlignmentV = txtAlignmentV;
					goto IL_1934;
				case 75:
					value.TxtWidth = txtWidth;
					goto IL_2360;
				case 119:
					value.ImgBgColor = imgBgColor;
					goto IL_25f2;
				case 134:
					if (31 <= b)
					{
						num = 121;
						break;
					}
					goto IL_0c77;
				case 95:
					value._grouptag = grouptag;
					goto IL_119f;
				case 63:
					value.TxtOffset = txtOffset;
					goto IL_07c2;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeOut)));
					if (b != 18)
					{
						num = 73;
						break;
					}
					goto IL_1958;
				case 183:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 103;
						break;
					}
					goto IL_1d23;
				case 188:
					value.TxtOffset = txtOffset;
					goto IL_10b4;
				case 4:
					value.TxtFadeIn = txtFadeIn;
					goto IL_03e4;
				case 185:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentH>(out *(LongSubtitlesData.ETxtAlignmentH*)((UIntPtr)(&txtAlignmentH)));
					if (b != 10)
					{
						num = 192;
						break;
					}
					goto IL_1958;
				case 207:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentH>(out *(LongSubtitlesData.EAlignmentH*)((UIntPtr)(&alignmentH)));
					if (b != 8)
					{
						num = 91;
						break;
					}
					goto IL_1958;
				case 124:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeIn)));
					if (b != 17)
					{
						num = 76;
						break;
					}
					goto IL_1958;
				case 42:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_07c2;
				case 168:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtStyle, LongSubtitlesData.EAlignmentH, LongSubtitlesData.EAlignmentV, LongSubtitlesData.ETxtAlignmentH, LongSubtitlesData.ETxtAlignmentV, Vector2, int, int>(out *(LongSubtitlesData.ETxtStyle*)((UIntPtr)(&txtStyle)), out *(LongSubtitlesData.EAlignmentH*)((UIntPtr)(&alignmentH)), out *(LongSubtitlesData.EAlignmentV*)((UIntPtr)(&alignmentV)), out *(LongSubtitlesData.ETxtAlignmentH*)((UIntPtr)(&txtAlignmentH)), out *(LongSubtitlesData.ETxtAlignmentV*)((UIntPtr)(&txtAlignmentV)), out *(Vector2*)((UIntPtr)(&txtOffset)), out *(int*)((UIntPtr)(&fontSize)), out *(int*)((UIntPtr)(&txtWidth)));
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAppearStyle, float, float, float, float, float, Color, LongSubtitlesData.EBgStyle, bool>(out *(LongSubtitlesData.EAppearStyle*)((UIntPtr)(&txtAppearStyle)), out *(float*)((UIntPtr)(&txtFadeIn)), out *(float*)((UIntPtr)(&txtFadeOut)), out *(float*)((UIntPtr)(&txtFadeInNextDelay)), out *(float*)((UIntPtr)(&txtAppearDelay)), out *(float*)((UIntPtr)(&txtDisAppearDelay)), out *(Color*)((UIntPtr)(&txtColor)), out *(LongSubtitlesData.EBgStyle*)((UIntPtr)(&bgStyle)), out *(bool*)((UIntPtr)(&equalRatio)));
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float, float, bool, bool, Color, bool, int>(out *(float*)((UIntPtr)(&imgBgFadeIn)), out *(float*)((UIntPtr)(&imgBgFadeOut)), out *(float*)((UIntPtr)(&imgBgDisappearDelay)), out *(bool*)((UIntPtr)(&showSkipButton)), out *(bool*)((UIntPtr)(&asCutToNode)), out *(Color*)((UIntPtr)(&imgBgColor)), out *(bool*)((UIntPtr)(&changeTxtColor)), out *(int*)((UIntPtr)(&num2)));
					goto IL_1a62;
				case 61:
					if (21 <= b)
					{
						num = 208;
						break;
					}
					goto IL_03ab;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAppearStyle>(out *(LongSubtitlesData.EAppearStyle*)((UIntPtr)(&txtAppearStyle)));
					if (b != 16)
					{
						num = 124;
						break;
					}
					goto IL_1958;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&txtColor)));
					if (b != 22)
					{
						num = 176;
						break;
					}
					goto IL_1958;
				case 202:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 180;
						break;
					}
					goto IL_1958;
				case 21:
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (25))
					{
						num = 194;
						break;
					}
					goto IL_1958;
				case 197:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0420;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtAppearDelay)));
					if (b != 20)
					{
						num = 179;
						break;
					}
					goto IL_1958;
				case 194:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeIn)));
					if (b != 26)
					{
						num = 28;
						break;
					}
					goto IL_1958;
				case 189:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 106;
						break;
					}
					goto IL_1d8f;
				case 120:
					if (19 <= b)
					{
						num = 164;
						break;
					}
					goto IL_25e6;
				case 66:
					value.FontSize = fontSize;
					goto IL_224a;
				case 210:
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 32;
						break;
					}
					goto IL_1958;
				case 128:
					num3 = 33;
					goto IL_26f1;
				case 148:
					if ((24) <= b)
					{
						num = 90;
						break;
					}
					goto IL_1c39;
				case 171:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgDisappearDelay)));
					if (b != 28)
					{
						num = 150;
						break;
					}
					goto IL_1958;
				case 45:
					if (13 <= b)
					{
						num = 36;
						break;
					}
					goto IL_1d9b;
				case 196:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 188;
						break;
					}
					goto IL_10b4;
				case 97:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0acc;
				case 85:
					value.ImgBg = imgBg;
					goto IL_223e;
				case 141:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LongSubtitleNode)), ((b2)), ((b)));
					return;
				case 39:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_203d;
				case 53:
					if (17 <= b)
					{
						num = 163;
						break;
					}
					goto IL_12d7;
				case 110:
					value.Txt = txt;
					goto IL_22b2;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&txtWidth)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 210;
						break;
					}
					goto IL_1958;
				case 150:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showSkipButton)));
					if (b != (29))
					{
						num = 40;
						break;
					}
					goto IL_1958;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeIn)));
					if (b != 17)
					{
						num = 109;
						break;
					}
					goto IL_1958;
				case 161:
					if (ExprUtility.Xor((597055633), (597055631)) <= b)
					{
						num = 116;
						break;
					}
					goto IL_21e1;
				case 170:
					value.ImgBgDisappearDelay = imgBgDisappearDelay;
					goto IL_0465;
				case 152:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showSkipButton)));
					if (b != ExprUtility.Xor((886044102), (886044123)))
					{
						num = 10;
						break;
					}
					goto IL_1958;
				case 142:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 203;
						break;
					}
					goto IL_0385;
				case 65:
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 99;
						break;
					}
					goto IL_1958;
				case 102:
					if ((24) <= b)
					{
						num = 146;
						break;
					}
					goto IL_1881;
				case 167:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					txtStyle = value.TxtStyle;
					alignmentH = value.AlignmentH;
					alignmentV = value.AlignmentV;
					txtAlignmentH = value.TxtAlignmentH;
					txtAlignmentV = value.TxtAlignmentV;
					txtOffset = value.TxtOffset;
					fontSize = value.FontSize;
					txtWidth = value.TxtWidth;
					txt = value.Txt;
					txtAppearStyle = value.TxtAppearStyle;
					txtFadeIn = value.TxtFadeIn;
					txtFadeOut = value.TxtFadeOut;
					txtFadeInNextDelay = value.TxtFadeInNextDelay;
					txtAppearDelay = value.TxtAppearDelay;
					txtDisAppearDelay = value.TxtDisAppearDelay;
					txtColor = value.TxtColor;
					bgStyle = value.BgStyle;
					equalRatio = value.EqualRatio;
					imgBg = value.ImgBg;
					imgBgFadeIn = value.ImgBgFadeIn;
					imgBgFadeOut = value.ImgBgFadeOut;
					imgBgDisappearDelay = value.ImgBgDisappearDelay;
					showSkipButton = value.ShowSkipButton;
					asCutToNode = value.AsCutToNode;
					imgBgColor = value.ImgBgColor;
					changeTxtColor = value.ChangeTxtColor;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtStyle>(out *(LongSubtitlesData.ETxtStyle*)((UIntPtr)(&txtStyle)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentH>(out *(LongSubtitlesData.EAlignmentH*)((UIntPtr)(&alignmentH)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentV>(out *(LongSubtitlesData.EAlignmentV*)((UIntPtr)(&alignmentV)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentH>(out *(LongSubtitlesData.ETxtAlignmentH*)((UIntPtr)(&txtAlignmentH)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentV>(out *(LongSubtitlesData.ETxtAlignmentV*)((UIntPtr)(&txtAlignmentV)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&txtOffset)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fontSize)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&txtWidth)));
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAppearStyle>(out *(LongSubtitlesData.EAppearStyle*)((UIntPtr)(&txtAppearStyle)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeIn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeOut)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeInNextDelay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtAppearDelay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtDisAppearDelay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&txtColor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EBgStyle>(out *(LongSubtitlesData.EBgStyle*)((UIntPtr)(&bgStyle)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&equalRatio)));
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeIn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeOut)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgDisappearDelay)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showSkipButton)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&asCutToNode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&imgBgColor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&changeTxtColor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0744;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 166;
						break;
					}
					goto IL_1958;
				case 181:
					if (23 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0dc4;
				case 165:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtFadeInNextDelay)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 123;
						break;
					}
					goto IL_1958;
				case 55:
					value._ID = iD;
					goto IL_1265;
				case 2:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_1df9;
				case 6:
					value.ChangeTxtColor = changeTxtColor;
					goto IL_1362;
				case 77:
					if (26 <= b)
					{
						num = 7;
						break;
					}
					goto IL_12cb;
				case 78:
					value.ShowSkipButton = showSkipButton;
					goto IL_1910;
				case 199:
					value._ID = iD;
					goto IL_0738;
				case 11:
					if (14 <= b)
					{
						num = 136;
						break;
					}
					goto IL_1271;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_1958;
				case 112:
					value.nodeIndex = num2;
					return;
				case 81:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 204;
						break;
					}
					goto IL_20b0;
				case 12:
					value.TxtStyle = txtStyle;
					goto IL_136e;
				case 204:
					value.TxtAlignmentV = txtAlignmentV;
					goto IL_20b0;
				case 69:
					value.TxtStyle = txtStyle;
					goto IL_0868;
				case 90:
					value.EqualRatio = equalRatio;
					goto IL_1c39;
				case 162:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&txtOffset)));
					if (b != (12))
					{
						num = 193;
						break;
					}
					goto IL_1958;
				case 117:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					txtStyle = value.TxtStyle;
					alignmentH = value.AlignmentH;
					alignmentV = value.AlignmentV;
					txtAlignmentH = value.TxtAlignmentH;
					txtAlignmentV = value.TxtAlignmentV;
					txtOffset = value.TxtOffset;
					fontSize = value.FontSize;
					txtWidth = value.TxtWidth;
					txt = value.Txt;
					txtAppearStyle = value.TxtAppearStyle;
					txtFadeIn = value.TxtFadeIn;
					txtFadeOut = value.TxtFadeOut;
					txtFadeInNextDelay = value.TxtFadeInNextDelay;
					txtAppearDelay = value.TxtAppearDelay;
					txtDisAppearDelay = value.TxtDisAppearDelay;
					txtColor = value.TxtColor;
					bgStyle = value.BgStyle;
					equalRatio = value.EqualRatio;
					imgBg = value.ImgBg;
					imgBgFadeIn = value.ImgBgFadeIn;
					imgBgFadeOut = value.ImgBgFadeOut;
					imgBgDisappearDelay = value.ImgBgDisappearDelay;
					showSkipButton = value.ShowSkipButton;
					asCutToNode = value.AsCutToNode;
					imgBgColor = value.ImgBgColor;
					changeTxtColor = value.ChangeTxtColor;
					num2 = value.nodeIndex;
					goto IL_1f76;
				case 9:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0651;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&imgBgColor)));
					if (b != ExprUtility.Add((-883016648), (883016679)))
					{
						num = 187;
						break;
					}
					goto IL_1958;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_0651;
				case 118:
					if (8 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0963;
				case 94:
					if (14 <= b)
					{
						num = 75;
						break;
					}
					goto IL_2360;
				case 191:
					value._UID = uID;
					goto IL_1c5b;
				case 47:
					if ((29) <= b)
					{
						num = 78;
						break;
					}
					goto IL_1910;
				case 93:
					value._UID = uID;
					goto IL_1259;
				case 182:
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (25))
					{
						num = 213;
						break;
					}
					goto IL_1958;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 128 : 177);
					}
					else
					{
						num = 140;
					}
					break;
				case 213:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeIn)));
					if (b != 26)
					{
						num = 139;
						break;
					}
					goto IL_1958;
				case 157:
					if (33 <= b)
					{
						num = 112;
						break;
					}
					return;
				case 111:
					if (9 <= b)
					{
						num = 108;
						break;
					}
					goto IL_21b9;
				case 154:
					if (10 <= b)
					{
						num = 33;
						break;
					}
					goto IL_25af;
				case 151:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtDisAppearDelay)));
					if (b != 21)
					{
						num = 169;
						break;
					}
					goto IL_1958;
				case 8:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0391;
				case 1:
					if (3 <= b)
					{
						num = 95;
						break;
					}
					goto IL_119f;
				case 86:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 89;
						break;
					}
					goto IL_1958;
				case 71:
					if (22 <= b)
					{
						num = 57;
						break;
					}
					goto IL_128d;
				case 144:
					value.ImgBg = imgBg;
					goto IL_03fc;
				case 211:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 110;
						break;
					}
					goto IL_22b2;
				case 113:
					if (2 <= b)
					{
						num = 133;
						break;
					}
					goto IL_0e33;
				case 149:
					if ((29) <= b)
					{
						num = 131;
						break;
					}
					goto IL_20d4;
				case 132:
					value.ImgBgFadeOut = imgBgFadeOut;
					goto IL_1ca2;
				case 139:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeOut)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 15;
						break;
					}
					goto IL_1958;
				case 115:
					if (4 <= b)
					{
						num = 153;
						break;
					}
					goto IL_2303;
				case 129:
					value.TxtAppearStyle = txtAppearStyle;
					goto IL_1212;
				case 87:
					if (31 <= b)
					{
						num = 119;
						break;
					}
					goto IL_25f2;
				case 163:
					value.TxtFadeIn = txtFadeIn;
					goto IL_12d7;
				case 206:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 86;
						break;
					}
					goto IL_1958;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&txtWidth)));
					if (b != 14)
					{
						num = 65;
						break;
					}
					goto IL_1958;
				case 178:
					if (20 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0824;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAppearStyle>(out *(LongSubtitlesData.EAppearStyle*)((UIntPtr)(&txtAppearStyle)));
					if (b != 16)
					{
						num = 101;
						break;
					}
					goto IL_1958;
				case 38:
					value.TxtAlignmentH = txtAlignmentH;
					goto IL_0c83;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.EAlignmentV>(out *(LongSubtitlesData.EAlignmentV*)((UIntPtr)(&alignmentV)));
					if (b != 9)
					{
						num = 185;
						break;
					}
					goto IL_1958;
				case 82:
					value.BgStyle = bgStyle;
					goto IL_0dc4;
				case 84:
					value = new LongSubtitleNode();
					num = (MemoryPackSerializer.release ? 49 : 79);
					break;
				case 160:
					if (22 <= b)
					{
						num = 175;
						break;
					}
					goto IL_0702;
				case 96:
					value.AlignmentH = alignmentH;
					goto IL_2687;
				case 180:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 158;
						break;
					}
					goto IL_1958;
				case 135:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 206;
						break;
					}
					goto IL_1958;
				case 16:
					value.ImgBgFadeIn = imgBgFadeIn;
					goto IL_077f;
				case 114:
					if (11 <= b)
					{
						num = 198;
						break;
					}
					goto IL_1934;
				case 30:
					if (28 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0ff5;
				case 35:
					if (16 <= b)
					{
						num = 18;
						break;
					}
					goto IL_19d7;
				case 187:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&changeTxtColor)));
					if (b != 32)
					{
						num = 190;
						break;
					}
					goto IL_1958;
				case 212:
					num = ((value == null) ? 19 : 117);
					break;
				case 127:
					if (33 <= b)
					{
						num = 205;
						break;
					}
					return;
				case 49:
					if ((1) <= b)
					{
						num = 191;
						break;
					}
					goto IL_1c5b;
				case 0:
					value._name = text;
					goto IL_0420;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgFadeOut)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 171;
						break;
					}
					goto IL_1958;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&changeTxtColor)));
					if (b != 32)
					{
						num = 70;
						break;
					}
					goto IL_1958;
				case 140:
					value = null;
					return;
				case 155:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0868;
				case 184:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&equalRatio)));
					if (b != (24))
					{
						num = 182;
						break;
					}
					goto IL_1958;
				case 62:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_1265;
				case 116:
					value.AsCutToNode = asCutToNode;
					goto IL_21e1;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtStyle>(out *(LongSubtitlesData.ETxtStyle*)((UIntPtr)(&txtStyle)));
					if (b != 7)
					{
						num = 207;
						break;
					}
					goto IL_1958;
				case 201:
					if (18 <= b)
					{
						num = 24;
						break;
					}
					goto IL_1e40;
				case 37:
					value.AlignmentV = alignmentV;
					goto IL_1df9;
				case 137:
					if (8 <= b)
					{
						num = 96;
						break;
					}
					goto IL_2687;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LongSubtitlesData.ETxtAlignmentV>(out *(LongSubtitlesData.ETxtAlignmentV*)((UIntPtr)(&txtAlignmentV)));
					if (b != 11)
					{
						num = 195;
						break;
					}
					goto IL_1958;
				case 209:
					value.TxtAppearDelay = txtAppearDelay;
					goto IL_217f;
				case 131:
					value.ShowSkipButton = showSkipButton;
					goto IL_20d4;
				case 158:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_1958;
				case 83:
					if (32 <= b)
					{
						num = 92;
						break;
					}
					goto IL_254f;
				case 48:
					value.Txt = txt;
					goto IL_1f50;
				case 179:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&txtDisAppearDelay)));
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 26;
						break;
					}
					goto IL_1958;
				case 36:
					value.FontSize = fontSize;
					goto IL_1d9b;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_1958;
				case 50:
					if (4 <= b)
					{
						num = 98;
						break;
					}
					goto IL_1317;
				case 31:
					if (28 <= b)
					{
						num = 170;
						break;
					}
					goto IL_0465;
				case 166:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 202;
						break;
					}
					goto IL_1958;
				case 18:
					value.TxtAppearStyle = txtAppearStyle;
					goto IL_19d7;
				case 186:
					value.TxtFadeOut = txtFadeOut;
					goto IL_24dc;
				case 173:
					if (23 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0906;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&txtColor)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 22;
						break;
					}
					goto IL_1958;
				case 57:
					value.TxtColor = txtColor;
					goto IL_128d;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&imgBgDisappearDelay)));
					if (b != 28)
					{
						num = 152;
						break;
					}
					goto IL_1958;
				case 108:
					value.AlignmentV = alignmentV;
					goto IL_21b9;
				case 175:
					value.TxtColor = txtColor;
					goto IL_0702;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 33;
					goto IL_1958;
				case 79:
					if ((1) <= b)
					{
						num = 93;
						break;
					}
					goto IL_1259;
				case 92:
					value.ChangeTxtColor = changeTxtColor;
					goto IL_254f;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 135;
						break;
					}
					goto IL_1958;
				case 177:
					num3 = 33;
					goto IL_26f1;
				case 205:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_25f2:
					num = 83;
					break;
					IL_2360:
					num = 211;
					break;
					IL_1934:
					num = 196;
					break;
					IL_0963:
					num = 111;
					break;
					IL_12cb:
					num = 183;
					break;
					IL_254f:
					num = 127;
					break;
					IL_1881:
					num = 122;
					break;
					IL_077f:
					num = 104;
					break;
					IL_0c83:
					num = 81;
					break;
					IL_1212:
					num = 125;
					break;
					IL_1f76:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 59 : 43);
						break;
					}
					goto IL_1958;
					IL_0391:
					num = 178;
					break;
					IL_03e4:
					num = 172;
					break;
					IL_19d7:
					num = 53;
					break;
					IL_1ca2:
					num = 31;
					break;
					IL_2687:
					num = 2;
					break;
					IL_0824:
					num = 142;
					break;
					IL_0702:
					num = 181;
					break;
					IL_1362:
					num = 157;
					break;
					IL_24dc:
					num = 120;
					break;
					IL_2303:
					num = 62;
					break;
					IL_203d:
					num = 50;
					break;
					IL_20d4:
					num = 189;
					break;
					IL_224a:
					num = 11;
					break;
					IL_128d:
					num = 173;
					break;
					IL_0744:
					num = 5;
					break;
					IL_1a62:
					num = 84;
					break;
					IL_25e6:
					num = 20;
					break;
					IL_21b9:
					num = 154;
					break;
					IL_1e40:
					num = 8;
					break;
					IL_1d8f:
					num = 87;
					break;
					IL_1259:
					num = 197;
					break;
					IL_1c5b:
					num = 113;
					break;
					IL_1d23:
					num = 30;
					break;
					IL_03ab:
					num = 160;
					break;
					IL_0651:
					num = 145;
					break;
					IL_03fc:
					num = 67;
					break;
					IL_0868:
					num = 137;
					break;
					IL_20b0:
					num = 42;
					break;
					IL_0738:
					num = 9;
					break;
					IL_1910:
					num = 161;
					break;
					IL_1317:
					num = 100;
					break;
					IL_1df9:
					num = 200;
					break;
					IL_1265:
					num = 97;
					break;
					IL_0dc4:
					num = 148;
					break;
					IL_1f50:
					num = 174;
					break;
					IL_0acc:
					num = 155;
					break;
					IL_0465:
					num = 47;
					break;
					IL_21e1:
					num = 134;
					break;
					IL_0c77:
					num = 68;
					break;
					IL_22b2:
					num = 35;
					break;
					IL_0906:
					num = 102;
					break;
					IL_12d7:
					num = 201;
					break;
					IL_1271:
					num = 147;
					break;
					IL_1958:
					num = 60;
					break;
					IL_1d9b:
					num = 94;
					break;
					IL_1c39:
					num = 17;
					break;
					IL_26f1:
					num4 = num3;
					num = 74;
					break;
					IL_136e:
					num = 118;
					break;
					IL_223e:
					num = 77;
					break;
					IL_0e33:
					num = 1;
					break;
					IL_0420:
					num = 39;
					break;
					IL_0385:
					num = 71;
					break;
					IL_25af:
					num = 114;
					break;
					IL_217f:
					num = 61;
					break;
					IL_0ff5:
					num = 149;
					break;
					IL_10b4:
					num = 72;
					break;
					IL_07c2:
					num = 45;
					break;
					IL_119f:
					num = 115;
					break;
				}
			}
		}
	}
}
