namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画相机")]
	[Game.Base.UniScript.CanvasCore.Design.Name("相机分段动画", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CameraSegmentAnim : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_CameraSegmentAnim>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_CameraSegmentAnimFormatter : MemoryPackFormatter<CLIP_CameraSegmentAnim>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraSegmentAnim value)
			{
				CLIP_CameraSegmentAnim.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraSegmentAnim value)
			{
				CLIP_CameraSegmentAnim.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		[fsSerializeAs("_camAnimeCruveKey")]
		[MemoryPackOrder(1)]
		[ResourceMapping(EResourceMappingType.Asset, 0)]
		public string _camAnimeCruveKey;

		public string _camAnimePath;

		[fsSerializeAs("type")]
		[MemoryPackOrder(2)]
		public ECameraAnimationType type;

		[fsSerializeAs("ignoreMidpointLookAtHeight")]
		[MemoryPackInclude]
		[MemoryPackOrder(12)]
		private bool ignoreMidpointLookAtHeight;

		[fsSerializeAs("midpointYOffset")]
		[MemoryPackOrder(13)]
		[Tooltip("以世界 Y = 0 为基准。负值降低镜头基准高度。")]
		public float midpointYOffset;

		[fsSerializeAs("reverseMidpointSide")]
		[MemoryPackOrder(14)]
		public bool reverseMidpointSide;

		[fsSerializeAs("modifiedTargetTransform")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("type", 1)]
		public bool modifiedTargetTransform = (byte)(1) != 0;

		[fsSerializeAs("bExitOnStop")]
		[MemoryPackOrder(4)]
		public bool bExitOnStop = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("bChangeBlendIn")]
		[MemoryPackOrder(5)]
		public bool bChangeBlendIn;

		[fsSerializeAs("blendInStyle")]
		[MemoryPackOrder(6)]
		public CinemachineBlendDefinition.Style blendInStyle;

		[fsSerializeAs("blendInTime")]
		[MemoryPackOrder(7)]
		public float blendInTime;

		[fsSerializeAs("bSetNextCam")]
		[MemoryPackOrder(8)]
		public bool bSetNextCam;

		[fsSerializeAs("NextCamConf")]
		[MemoryPackOrder(9)]
		public SwitchVCamDetailConf NextCamConf;

		[fsSerializeAs("bIsPvpOpening")]
		[MemoryPackOrder(10)]
		public bool bIsPvpOpening;

		[fsSerializeAs("startCutFrame")]
		[MemoryPackOrder(11)]
		public int startCutFrame;

		public int regID;

		[fsHideInInspector]
		public FP startPlayTime;

		private CameraAnimationCruve _CamAnimeCruve;

		private bool _CamAnimeCruveChecked;

		[MemoryPackIgnore]
		[Tooltip("关闭时，Midpoint 的基准高度由 Y 偏移决定。")]
		public bool UseMidpointLookAtHeight
		{
			get
			{
				return (ignoreMidpointLookAtHeight ? 1 : 0) == 0;
			}
			set
			{
				ignoreMidpointLookAtHeight = (value ? 1 : 0) == 0;
			}
		}

		private bool ShowMidpointYOffset
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (((CLIP_CameraSegmentAnim)(this)).UseMidpointLookAtHeight ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((type != (ECameraAnimationType)2) ? 0 : 2);
				}
			}
		}

		public int endCutFrame { get; set; }

		public bool bSceneCamera { get; set; } = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool bStart { get; set; }

		public string CamAnimeCruveKey => _camAnimeCruveKey;

		public CameraAnimationCruve CamAnimeCruve
		{
			get
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((UnityEngine.Object)(_CamAnimeCruve) != (UnityEngine.Object)(null) ? 3 : 4);
						break;
					case 3:
						return _CamAnimeCruve;
					case 0:
						_CamAnimeCruveChecked = (byte)(1) != 0;
						return null;
					case 1:
						num = (string.IsNullOrEmpty(((CLIP_CameraSegmentAnim)(this)).CamAnimeCruveKey) ? 0 : 2);
						break;
					case 4:
						if (_CamAnimeCruveChecked)
						{
							return null;
						}
						num = 1;
						break;
					case 2:
						_CamAnimeCruve = AssetCache.GetCachedAsset<CameraAnimationCruve>((string)(((CLIP_CameraSegmentAnim)(this)).CamAnimeCruveKey));
						_CamAnimeCruveChecked = (UnityEngine.Object)(_CamAnimeCruve) == (UnityEngine.Object)(null);
						return _CamAnimeCruve;
					}
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CLIP_CameraSegmentAnim)(this)).CamAnimeCruve) != (UnityEngine.Object)(null);

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						TraceRt.ViewEnter((0xD951ADD ^ 68790615));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						if (!flag)
						{
							return "0";
						}
						break;
					}
					case 1:
						return ZString.Concat((string)("Camera ["), (string)(((CLIP_CameraSegmentAnim)(this)).CamAnimeCruveKey), (string)("]\nLength="), ((((FP)(TSMath.CeilToInt((((FP)(((CameraAnimationCruve)(((CLIP_CameraSegmentAnim)(this)).CamAnimeCruve)).length)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal)) - ((FP)(240918158))));
					}
					num = 1;
				}
			}
		}

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		static CLIP_CameraSegmentAnim()
		{
			CLIP_CameraSegmentAnim.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_774_default;
			__obf_state_774_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraAnimationType>)(new UnmanagedFormatter<ECameraAnimationType>()));
				goto IL_0088;
			__obf_state_774_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_774_6;
				}
				return;
			__obf_state_774_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraAnimationType>())
				{
					goto __obf_state_774_4;
				}
				goto IL_0088;
			__obf_state_774_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraSegmentAnim>())
				{
					goto __obf_state_774_7;
				}
				goto IL_0093;
			__obf_state_774_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraSegmentAnim>)(new CLIP_CameraSegmentAnimFormatter()));
				goto IL_0093;
			__obf_state_774_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_774_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraSegmentAnim[]>())
				{
					goto __obf_state_774_1;
				}
				goto IL_00de;
			__obf_state_774_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraSegmentAnim[]>)(new ArrayFormatter<CLIP_CameraSegmentAnim>()));
					goto IL_00de;
				}
			IL_00de:
				goto __obf_state_774_2;
			IL_0088:
				goto __obf_state_774_3;
			IL_0093:
				goto __obf_state_774_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraSegmentAnim? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-603827156), (603827175)) : (19));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteString(value._camAnimeCruveKey);
			writer.WriteUnmanaged(in value.type, in value.modifiedTargetTransform, in value.bExitOnStop, in value.bChangeBlendIn, in value.blendInStyle, in value.blendInTime, in value.bSetNextCam, in value.NextCamConf, in value.bIsPvpOpening, in value.startCutFrame, in value.ignoreMidpointLookAtHeight, in value.midpointYOffset, in value.reverseMidpointSide);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraSegmentAnim? value)
		{
			int num = 126;
			bool flag4 = default;
			byte b = default;
			int id = default;
			FP fP2 = default;
			bool enable = default;
			int uid = default;
			FP fP = default;
			ECameraAnimationType eCameraAnimationType = default;
			bool flag = default;
			bool flag3 = default;
			bool flag6 = default;
			CinemachineBlendDefinition.Style style = default;
			float num4 = default;
			bool flag7 = default;
			SwitchVCamDetailConf nextCamConf = default;
			int num5 = default;
			bool flag5 = default;
			float num6 = default;
			bool flag2 = default;
			byte b2 = default;
			string camAnimeCruveKey = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 89:
					value.bIsPvpOpening = flag4;
					goto IL_0efd;
				case 90:
					if (16 <= b)
					{
						num = 14;
						break;
					}
					goto IL_14d0;
				case 120:
					id = 0;
					fP2 = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					fP = default;
					camAnimeCruveKey = null;
					eCameraAnimationType = (ECameraAnimationType)(0);
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					style = (CinemachineBlendDefinition.Style)(0);
					num4 = 1913848805;
					flag7 = (byte)(0) != 0;
					nextCamConf = default;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					flag5 = (byte)(0) != 0;
					num6 = 1913848805;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_1216;
				case 40:
					if (16 <= b)
					{
						num = 88;
						break;
					}
					goto IL_139f;
				case 60:
					if (18 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0f29;
				case 124:
					value.bExitOnStop = flag3;
					goto IL_0906;
				case 9:
					value.bSetNextCam = flag7;
					goto IL_0c94;
				case 8:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 94;
						break;
					}
					goto IL_06e3;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 43;
						break;
					}
					goto IL_0eb5;
				case 94:
					value.blendInStyle = style;
					goto IL_06e3;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_0eb5;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 13)
					{
						num = 117;
						break;
					}
					goto IL_0eb5;
				case 118:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_13f3;
				case 88:
					value.startCutFrame = num5;
					goto IL_139f;
				case 112:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 129;
						break;
					}
					goto IL_098d;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 11)
					{
						num = 114;
						break;
					}
					goto IL_0eb5;
				case 14:
					value.startCutFrame = num5;
					goto IL_14d0;
				case 93:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 110;
						break;
					}
					goto IL_149b;
				case 67:
					value._length = fP;
					goto IL_0fc4;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 64;
						break;
					}
					goto IL_0eb5;
				case 71:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._uid = uid;
					value._length = fP;
					value._camAnimeCruveKey = camAnimeCruveKey;
					value.type = eCameraAnimationType;
					value.modifiedTargetTransform = flag;
					value.bExitOnStop = flag3;
					value.bChangeBlendIn = flag6;
					value.blendInStyle = style;
					value.blendInTime = num4;
					value.bSetNextCam = flag7;
					value.NextCamConf = nextCamConf;
					value.bIsPvpOpening = flag4;
					value.startCutFrame = num5;
					value.ignoreMidpointLookAtHeight = flag5;
					value.midpointYOffset = num6;
					value.reverseMidpointSide = flag2;
					return;
				case 66:
					if (7 <= b)
					{
						num = 105;
						break;
					}
					goto IL_11d6;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 7)
					{
						num = 57;
						break;
					}
					goto IL_0eb5;
				case 2:
					value._startTime = fP2;
					goto IL_086e;
				case 37:
					value.ignoreMidpointLookAtHeight = flag5;
					goto IL_0ea9;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 61;
						break;
					}
					goto IL_0eb5;
				case 76:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0791;
				case 127:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_086e;
				case 35:
					if (13 <= b)
					{
						num = 73;
						break;
					}
					goto IL_120a;
				case 74:
					if (value == null)
					{
						goto IL_0f9b;
					}
					goto IL_15c0;
				case 73:
					value.bSetNextCam = flag7;
					goto IL_120a;
				case 100:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0e6d;
				case 4:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_1434;
				case 26:
					value.bExitOnStop = flag3;
					goto IL_16bb;
				case 129:
					value.blendInStyle = style;
					goto IL_098d;
				case 10:
					value.reverseMidpointSide = flag2;
					return;
				case 49:
					if (18 <= b)
					{
						num = 91;
						break;
					}
					goto IL_0658;
				case 122:
					num2 = 19;
					goto IL_16df;
				case 13:
					value.modifiedTargetTransform = flag;
					goto IL_1471;
				case 1:
					if ((12) <= b)
					{
						num = 108;
						break;
					}
					goto IL_13b7;
				case 30:
					if (10 <= b)
					{
						num = 85;
						break;
					}
					goto IL_13ff;
				case 23:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_038e;
				case 36:
					value.NextCamConf = nextCamConf;
					goto IL_1263;
				case 58:
					value._uid = uid;
					goto IL_136a;
				case 121:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CameraSegmentAnim)), ((b2)), ((b)));
					return;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_0eb5;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 16)
					{
						num = 46;
						break;
					}
					goto IL_0eb5;
				case 108:
					value.blendInTime = num4;
					goto IL_13b7;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_0eb5;
				case 78:
					value.modifiedTargetTransform = flag;
					goto IL_10da;
				case 123:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					camAnimeCruveKey = value._camAnimeCruveKey;
					eCameraAnimationType = value.type;
					flag = value.modifiedTargetTransform;
					flag3 = value.bExitOnStop;
					flag6 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num4 = value.blendInTime;
					flag7 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag4 = value.bIsPvpOpening;
					num5 = value.startCutFrame;
					flag5 = value.ignoreMidpointLookAtHeight;
					num6 = value.midpointYOffset;
					flag2 = value.reverseMidpointSide;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_15c0;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 19;
					goto IL_0eb5;
				case 62:
					if (8 <= b)
					{
						num = 78;
						break;
					}
					goto IL_10da;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 10)
					{
						num = 68;
						break;
					}
					goto IL_0eb5;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 48 : 104);
					break;
				case 109:
					if (9 <= b)
					{
						num = 26;
						break;
					}
					goto IL_16bb;
				case 32:
					value = null;
					return;
				case 85:
					value.bChangeBlendIn = flag6;
					goto IL_13ff;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 17)
					{
						num = 53;
						break;
					}
					goto IL_0eb5;
				case 55:
					value._id = id;
					goto IL_10b4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 122 : 38);
					}
					else
					{
						num = 32;
					}
					break;
				case 91:
					value.midpointYOffset = num6;
					goto IL_0658;
				case 51:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 89;
						break;
					}
					goto IL_0efd;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 18)
					{
						num = 75;
						break;
					}
					goto IL_0eb5;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != 14)
					{
						num = 80;
						break;
					}
					goto IL_0eb5;
				case 79:
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 113;
						break;
					}
					goto IL_0eb5;
				case 31:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP = value._length;
					camAnimeCruveKey = value._camAnimeCruveKey;
					eCameraAnimationType = value.type;
					flag = value.modifiedTargetTransform;
					flag3 = value.bExitOnStop;
					flag6 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num4 = value.blendInTime;
					flag7 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag4 = value.bIsPvpOpening;
					num5 = value.startCutFrame;
					flag5 = value.ignoreMidpointLookAtHeight;
					num6 = value.midpointYOffset;
					flag2 = value.reverseMidpointSide;
					goto IL_1216;
				case 63:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_136a;
				case 111:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					goto IL_1471;
				case 28:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0f35;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 19)
					{
					}
					goto IL_0eb5;
				case 104:
					num = ((b > b2) ? 121 : 128);
					break;
				case 20:
					value.midpointYOffset = num6;
					goto IL_0f29;
				case 65:
					if (19 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 17)
					{
						num = 83;
						break;
					}
					goto IL_0eb5;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 10)
					{
						num = 125;
						break;
					}
					goto IL_0eb5;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 87;
						break;
					}
					goto IL_0eb5;
				case 50:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 69;
						break;
					}
					goto IL_107d;
				case 47:
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 81;
						break;
					}
					goto IL_0eb5;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 9)
					{
						num = 86;
						break;
					}
					goto IL_0eb5;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 16)
					{
						num = 82;
						break;
					}
					goto IL_0eb5;
				case 15:
					if (5 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0fc4;
				case 34:
					if (17 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0ea9;
				case 3:
					if (17 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04d5;
				case 45:
					value = new CLIP_CameraSegmentAnim();
					num = (MemoryPackSerializer.release ? 102 : 118);
					break;
				case 101:
					if (7 <= b)
					{
						num = 119;
						break;
					}
					goto IL_1465;
				case 103:
					if (13 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0c94;
				case 33:
					value.bIsPvpOpening = flag4;
					goto IL_0e6d;
				case 21:
					value.NextCamConf = nextCamConf;
					goto IL_0cc3;
				case 119:
					value.type = eCameraAnimationType;
					goto IL_1465;
				case 52:
					value._camAnimeCruveKey = camAnimeCruveKey;
					goto IL_0791;
				case 22:
					value._enable = enable;
					goto IL_038e;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 7)
					{
						num = 24;
						break;
					}
					goto IL_0eb5;
				case 95:
					value._uid = uid;
					goto IL_1519;
				case 27:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0251;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 18)
					{
						num = 16;
						break;
					}
					goto IL_0eb5;
				case 7:
					if (19 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0eb5;
				case 99:
					if (5 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0bf1;
				case 42:
					value._startTime = fP2;
					goto IL_0251;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 13)
					{
						num = 107;
						break;
					}
					goto IL_0eb5;
				case 110:
					value.bChangeBlendIn = flag6;
					goto IL_149b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0eb5;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 96;
						break;
					}
					goto IL_0eb5;
				case 105:
					value.type = eCameraAnimationType;
					goto IL_11d6;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (12))
					{
						num = 115;
						break;
					}
					goto IL_0eb5;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP)));
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType, bool, bool, bool, CinemachineBlendDefinition.Style, float, bool, SwitchVCamDetailConf, bool, int, bool, float, bool>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag6)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag7)), out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)), out *(bool*)((UIntPtr)(&flag4)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag5)), out *(float*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0f9b;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 9)
					{
						num = 98;
						break;
					}
					goto IL_0eb5;
				case 41:
					value.reverseMidpointSide = flag2;
					return;
				case 69:
					value.blendInTime = num4;
					goto IL_107d;
				case 39:
					value._id = id;
					goto IL_13f3;
				case 102:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_10b4;
				case 44:
					value._enable = enable;
					goto IL_0f35;
				case 11:
					value.ignoreMidpointLookAtHeight = flag5;
					goto IL_04d5;
				case 18:
					if (9 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0906;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 77;
						break;
					}
					goto IL_0eb5;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (12))
					{
						num = 116;
						break;
					}
					goto IL_0eb5;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0eb5;
				case 19:
					value._camAnimeCruveKey = camAnimeCruveKey;
					goto IL_1434;
				case 38:
					num2 = 19;
					goto IL_16df;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 95;
						break;
					}
					goto IL_1519;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 70;
						break;
					}
					goto IL_0eb5;
				case 56:
					value._length = fP;
					goto IL_0bf1;
				case 48:
					num = ((value != null) ? 123 : 72);
					break;
				case 12:
					if (14 <= b)
					{
						num = 36;
						break;
					}
					goto IL_1263;
				case 6:
					if (14 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0cc3;
				case 125:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 84;
						break;
					}
					goto IL_0eb5;
				case 128:
					num = ((value != null) ? 31 : 120);
					break;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 106;
						break;
					}
					goto IL_0eb5;
				case 5:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
						if (b != 4)
						{
							num = 97;
							break;
						}
						goto IL_0eb5;
					}
					IL_14d0:
					num = 34;
					break;
					IL_13b7:
					num = 103;
					break;
					IL_1471:
					num = 109;
					break;
					IL_16df:
					num3 = num2;
					num = 29;
					break;
					IL_0658:
					num = 7;
					break;
					IL_16bb:
					num = 93;
					break;
					IL_1434:
					num = 101;
					break;
					IL_06e3:
					num = 50;
					break;
					IL_0e6d:
					num = 90;
					break;
					IL_15c0:
					num = 71;
					break;
					IL_0bf1:
					num = 76;
					break;
					IL_0f9b:
					num = 45;
					break;
					IL_120a:
					num = 12;
					break;
					IL_0251:
					num = 23;
					break;
					IL_1519:
					num = 15;
					break;
					IL_0cc3:
					num = 100;
					break;
					IL_0c94:
					num = 6;
					break;
					IL_1465:
					num = 62;
					break;
					IL_0791:
					num = 66;
					break;
					IL_04d5:
					num = 49;
					break;
					IL_0906:
					num = 30;
					break;
					IL_0ea9:
					num = 60;
					break;
					IL_086e:
					num = 28;
					break;
					IL_107d:
					num = 35;
					break;
					IL_0eb5:
					num = 74;
					break;
					IL_11d6:
					num = 111;
					break;
					IL_0f29:
					num = 65;
					break;
					IL_0f35:
					num = 63;
					break;
					IL_0fc4:
					num = 4;
					break;
					IL_149b:
					num = 8;
					break;
					IL_139f:
					num = 3;
					break;
					IL_10b4:
					num = 127;
					break;
					IL_098d:
					num = 1;
					break;
					IL_13f3:
					num = 27;
					break;
					IL_10da:
					num = 18;
					break;
					IL_1216:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 92);
						break;
					}
					goto IL_0eb5;
					IL_0efd:
					num = 40;
					break;
					IL_136a:
					num = 99;
					break;
					IL_1263:
					num = 51;
					break;
					IL_038e:
					num = 59;
					break;
					IL_13ff:
					num = 112;
					break;
				}
			}
		}
	}
}
