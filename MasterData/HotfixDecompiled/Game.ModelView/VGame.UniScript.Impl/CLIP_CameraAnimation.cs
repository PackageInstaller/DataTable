namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画相机")]
	[Game.Base.UniScript.CanvasCore.Design.Name("动画相机", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CameraAnimation : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_CameraAnimation>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_CameraAnimationFormatter : MemoryPackFormatter<CLIP_CameraAnimation>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraAnimation value)
			{
				CLIP_CameraAnimation.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraAnimation value)
			{
				CLIP_CameraAnimation.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("_camAnimeCruveKey_enemy")]
		[MemoryPackOrder(-1)]
		[ResourceMapping(EResourceMappingType.Asset, 0)]
		public string _camAnimeCruveKey_enemy;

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
		public bool bExitOnStop = (byte)(1) != 0;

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

		[fsSerializeAs("sf")]
		[MemoryPackOrder(11)]
		public int startCutFrame;

		public int regID;

		[fsHideInInspector]
		public FP startPlayTime;

		public CameraAnimationCruve FinalCamAnimeCruve;

		[MemoryPackIgnore]
		[Tooltip("关闭时，Midpoint 的基准高度由 Y 偏移决定。")]
		public bool UseMidpointLookAtHeight
		{
			get
			{
				return (ignoreMidpointLookAtHeight ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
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
					case 0:
						return (((CLIP_CameraAnimation)(this)).UseMidpointLookAtHeight ? 1 : 0) == 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((type != (ECameraAnimationType)2) ? 2 : 0);
				}
			}
		}

		public bool bSceneCamera { get; set; } = (byte)(1) != 0;

		public bool bStart { get; set; }

		public string CamAnimeCruveKey_Enmey => _camAnimeCruveKey_enemy;

		public string CamAnimeCruveKey => _camAnimeCruveKey;

		public CameraAnimationCruve CamAnimeCruve
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(((CLIP_CameraAnimation)(this)).CamAnimeCruveKey))
						{
							return null;
						}
						break;
					case 0:
						return AssetCache.GetCachedAssetAutoLoad<CameraAnimationCruve>((string)(((CLIP_CameraAnimation)(this)).CamAnimeCruveKey));
					}
					num = 0;
				}
			}
		}

		public CameraAnimationCruve CamAnimeCruve_Enemy
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (string.IsNullOrEmpty(((CLIP_CameraAnimation)(this)).CamAnimeCruveKey_Enmey))
						{
							return null;
						}
						break;
					case 1:
						return AssetCache.GetCachedAssetAutoLoad<CameraAnimationCruve>((string)(((CLIP_CameraAnimation)(this)).CamAnimeCruveKey_Enmey));
					}
					num = 1;
				}
			}
		}

		public override bool isValid => (UnityEngine.Object)(((CLIP_CameraAnimation)(this)).CamAnimeCruve) != (UnityEngine.Object)(null);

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
						TraceRt.ViewEnter((302278332));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						if (!flag)
						{
							return "0";
						}
						break;
					}
					case 1:
						return ZString.Concat((string)("Camera ["), (string)(((CLIP_CameraAnimation)(this)).CamAnimeCruveKey), (string)("]\nLength="), ((((FP)(TSMath.CeilToInt((((FP)(((CameraAnimationCruve)(((CLIP_CameraAnimation)(this)).CamAnimeCruve)).length)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal)) - ((FP)(240918158))));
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

		static CLIP_CameraAnimation()
		{
			CLIP_CameraAnimation.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_771_default;
			__obf_state_771_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraAnimationType>())
				{
					goto __obf_state_771_4;
				}
				goto IL_00d6;
			__obf_state_771_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraAnimation[]>)(new ArrayFormatter<CLIP_CameraAnimation>()));
				goto IL_00e1;
			__obf_state_771_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraAnimation>)(new CLIP_CameraAnimationFormatter()));
				goto IL_006f;
			__obf_state_771_6:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraAnimation[]>())
				{
					goto __obf_state_771_7;
				}
				goto IL_00e1;
			__obf_state_771_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_771_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_771_3;
				}
				return;
			__obf_state_771_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraAnimationType>)(new UnmanagedFormatter<ECameraAnimationType>()));
				goto IL_00d6;
			__obf_state_771_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraAnimation>())
					{
						goto __obf_state_771_2;
					}
					goto IL_006f;
				}
			IL_00e1:
				goto __obf_state_771_5;
			IL_00d6:
				goto __obf_state_771_1;
			IL_006f:
				goto __obf_state_771_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraAnimation? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (20) : (20));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteString(value._camAnimeCruveKey_enemy);
			writer.WriteUnmanaged(in value._length);
			writer.WriteString(value._camAnimeCruveKey);
			writer.WriteUnmanaged(in value.type, in value.modifiedTargetTransform, in value.bExitOnStop, in value.bChangeBlendIn, in value.blendInStyle, in value.blendInTime, in value.bSetNextCam, in value.NextCamConf, in value.bIsPvpOpening, in value.startCutFrame, in value.ignoreMidpointLookAtHeight, in value.midpointYOffset, in value.reverseMidpointSide);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraAnimation? value)
		{
			int num = 29;
			bool flag4 = default;
			byte b = default;
			bool flag5 = default;
			FP fP = default;
			bool flag6 = default;
			bool flag = default;
			float num6 = default;
			float num4 = default;
			int id = default;
			bool enable = default;
			int uid = default;
			FP fP2 = default;
			ECameraAnimationType eCameraAnimationType = default;
			bool flag3 = default;
			CinemachineBlendDefinition.Style style = default;
			SwitchVCamDetailConf nextCamConf = default;
			int num5 = default;
			bool flag7 = default;
			bool flag2 = default;
			byte b2 = default;
			string camAnimeCruveKey_enemy = default;
			string camAnimeCruveKey = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 9)
					{
						num = 91;
						break;
					}
					goto IL_077f;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 130;
						break;
					}
					goto IL_077f;
				case 125:
					value._startTime = fP;
					goto IL_086e;
				case 20:
					value.bSetNextCam = flag6;
					goto IL_1454;
				case 107:
					value.bIsPvpOpening = flag;
					goto IL_0b28;
				case 11:
					if (11 <= b)
					{
						num = 61;
						break;
					}
					goto IL_08a6;
				case 48:
					if (7 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0b04;
				case 7:
					if (20 <= b)
					{
						num = 93;
						break;
					}
					return;
				case 68:
					if (6 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0440;
				case 76:
					value.midpointYOffset = num6;
					goto IL_05a7;
				case 52:
					value.blendInTime = num4;
					goto IL_16b3;
				case 121:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._camAnimeCruveKey_enemy = camAnimeCruveKey_enemy;
					value._length = fP2;
					value._camAnimeCruveKey = camAnimeCruveKey;
					value.type = eCameraAnimationType;
					value.modifiedTargetTransform = flag4;
					value.bExitOnStop = flag3;
					value.bChangeBlendIn = flag5;
					value.blendInStyle = style;
					value.blendInTime = num4;
					value.bSetNextCam = flag6;
					value.NextCamConf = nextCamConf;
					value.bIsPvpOpening = flag;
					value.startCutFrame = num5;
					value.ignoreMidpointLookAtHeight = flag7;
					value.midpointYOffset = num6;
					value.reverseMidpointSide = flag2;
					return;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 17)
					{
						num = 118;
						break;
					}
					goto IL_077f;
				case 27:
					if (9 <= b)
					{
						num = 79;
						break;
					}
					goto IL_074d;
				case 105:
					if (17 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0b34;
				case 40:
					if (10 <= b)
					{
						num = 18;
						break;
					}
					goto IL_044c;
				case 72:
					if (10 <= b)
					{
						num = 99;
						break;
					}
					goto IL_16fb;
				case 35:
					value.type = eCameraAnimationType;
					goto IL_0bfa;
				case 8:
					num = ((value != null) ? 13 : 65);
					break;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 16)
					{
						num = 85;
						break;
					}
					goto IL_077f;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_077f;
				case 64:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0a5c;
				case 104:
					if (16 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0b28;
				case 131:
					if (9 <= b)
					{
						num = 88;
						break;
					}
					goto IL_1422;
				case 106:
					if (11 <= b)
					{
						num = 111;
						break;
					}
					goto IL_0735;
				case 63:
					if (17 <= b)
					{
						num = 119;
						break;
					}
					goto IL_0b1c;
				case 4:
					value._id = id;
					goto IL_169b;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != (12))
					{
						num = 16;
						break;
					}
					goto IL_077f;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != (12))
					{
						num = 41;
						break;
					}
					goto IL_077f;
				case 94:
					value._camAnimeCruveKey = camAnimeCruveKey;
					goto IL_0b04;
				case 119:
					value.startCutFrame = num5;
					goto IL_0b1c;
				case 69:
					if (value == null)
					{
						goto IL_0cf3;
					}
					goto IL_1613;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 77;
						break;
					}
					goto IL_077f;
				case 17:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0366;
				case 75:
					camAnimeCruveKey_enemy = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 112;
						break;
					}
					goto IL_077f;
				case 97:
					value.blendInStyle = style;
					goto IL_13ee;
				case 45:
					value.blendInStyle = style;
					goto IL_1251;
				case 36:
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 100;
						break;
					}
					goto IL_077f;
				case 123:
					value._enable = enable;
					goto IL_152b;
				case 55:
					value._uid = uid;
					goto IL_0582;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 33;
						break;
					}
					goto IL_077f;
				case 87:
					num3 = 20;
					goto IL_181f;
				case 110:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 97;
						break;
					}
					goto IL_13ee;
				case 61:
					value.bChangeBlendIn = flag5;
					goto IL_08a6;
				case 2:
					if (2 <= b)
					{
						num = 133;
						break;
					}
					goto IL_0965;
				case 129:
					num3 = 20;
					goto IL_181f;
				case 0:
					value._length = fP2;
					goto IL_0b69;
				case 23:
					value.startCutFrame = num5;
					goto IL_0b34;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 70;
						break;
					}
					goto IL_077f;
				case 128:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0582;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 10;
						break;
					}
					goto IL_077f;
				case 73:
					value._length = fP2;
					goto IL_0440;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 101;
						break;
					}
					goto IL_077f;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 6)
					{
						num = 81;
						break;
					}
					goto IL_077f;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					camAnimeCruveKey_enemy = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType, bool, bool, bool, CinemachineBlendDefinition.Style, float, bool, SwitchVCamDetailConf, bool, int, bool, float, bool>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)), out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag5)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag6)), out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag7)), out *(float*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0cf3;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 17)
					{
						num = 74;
						break;
					}
					goto IL_077f;
				case 5:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 3;
						break;
					}
					goto IL_1391;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 49;
						break;
					}
					goto IL_077f;
				case 126:
					if (2 <= b)
					{
						num = 125;
						break;
					}
					goto IL_086e;
				case 86:
					value.type = eCameraAnimationType;
					goto IL_16a7;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 9)
					{
						num = 54;
						break;
					}
					goto IL_077f;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 18)
					{
						num = 15;
						break;
					}
					goto IL_077f;
				case 92:
					if (13 <= b)
					{
						num = 52;
						break;
					}
					goto IL_16b3;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_077f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 11)
					{
						num = 56;
						break;
					}
					goto IL_077f;
				case 30:
					if (13 <= b)
					{
						num = 19;
						break;
					}
					goto IL_02f7;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 14)
					{
						num = 57;
						break;
					}
					goto IL_077f;
				case 60:
					num = ((b > b2) ? 84 : 132);
					break;
				case 135:
					if (14 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0280;
				case 133:
					value._startTime = fP;
					goto IL_0965;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 67;
						break;
					}
					goto IL_077f;
				case 122:
					if ((1) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0e9d;
				case 134:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_1454;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_077f;
				case 28:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					camAnimeCruveKey_enemy = null;
					fP2 = default;
					camAnimeCruveKey = null;
					eCameraAnimationType = (ECameraAnimationType)ExprUtility.Multiply((-1691519837), (0));
					flag4 = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag5 = (byte)(0) != 0;
					style = (CinemachineBlendDefinition.Style)(0);
					num4 = 1913848805;
					flag6 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					nextCamConf = default;
					flag = (byte)(0) != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					flag7 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num6 = 1913848805;
					flag2 = (byte)(0) != 0;
					goto IL_04ad;
				case 6:
					value.ignoreMidpointLookAtHeight = flag7;
					goto IL_05b3;
				case 1:
					value = null;
					return;
				case 14:
					value._camAnimeCruveKey_enemy = camAnimeCruveKey_enemy;
					goto IL_0366;
				case 18:
					value.bExitOnStop = flag3;
					goto IL_044c;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 31;
						break;
					}
					goto IL_077f;
				case 53:
					value._id = id;
					goto IL_0e9d;
				case 58:
					value.reverseMidpointSide = flag2;
					return;
				case 38:
					value = new CLIP_CameraAnimation();
					num = ((!MemoryPackSerializer.release) ? 62 : 122);
					break;
				case 99:
					value.bExitOnStop = flag3;
					goto IL_16fb;
				case 46:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					camAnimeCruveKey_enemy = value._camAnimeCruveKey_enemy;
					fP2 = value._length;
					camAnimeCruveKey = value._camAnimeCruveKey;
					eCameraAnimationType = value.type;
					flag4 = value.modifiedTargetTransform;
					flag3 = value.bExitOnStop;
					flag5 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num4 = value.blendInTime;
					flag6 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag = value.bIsPvpOpening;
					num5 = value.startCutFrame;
					flag7 = value.ignoreMidpointLookAtHeight;
					num6 = value.midpointYOffset;
					flag2 = value.reverseMidpointSide;
					goto IL_04ad;
				case 98:
					if (3 <= b)
					{
						num = 123;
						break;
					}
					goto IL_152b;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 75;
						break;
					}
					goto IL_077f;
				case 26:
					value.midpointYOffset = num6;
					goto IL_071b;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 109;
						break;
					}
					goto IL_077f;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 18)
					{
						num = 50;
						break;
					}
					goto IL_077f;
				case 13:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					camAnimeCruveKey_enemy = value._camAnimeCruveKey_enemy;
					fP2 = value._length;
					camAnimeCruveKey = value._camAnimeCruveKey;
					eCameraAnimationType = value.type;
					flag4 = value.modifiedTargetTransform;
					flag3 = value.bExitOnStop;
					flag5 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num4 = value.blendInTime;
					flag6 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag = value.bIsPvpOpening;
					num5 = value.startCutFrame;
					flag7 = value.ignoreMidpointLookAtHeight;
					num6 = value.midpointYOffset;
					flag2 = value.reverseMidpointSide;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					camAnimeCruveKey_enemy = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_1613;
				case 120:
					if (7 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0f06;
				case 88:
					value.modifiedTargetTransform = flag4;
					goto IL_1422;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 19)
					{
						num = 34;
						break;
					}
					goto IL_077f;
				case 12:
					value._enable = enable;
					goto IL_0a5c;
				case 42:
					camAnimeCruveKey_enemy = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 117;
						break;
					}
					goto IL_077f;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != 19)
					{
						num = 115;
						break;
					}
					goto IL_077f;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 20;
					goto IL_077f;
				case 90:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 124;
						break;
					}
					goto IL_14c6;
				case 78:
					value._uid = uid;
					goto IL_1416;
				case 79:
					value.modifiedTargetTransform = flag4;
					goto IL_074d;
				case 21:
					b2 = (byte)num2;
					num = ((b != b2) ? 60 : 8);
					break;
				case 124:
					value.NextCamConf = nextCamConf;
					goto IL_14c6;
				case 22:
					if (18 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05b3;
				case 47:
					if (4 <= b)
					{
						num = 78;
						break;
					}
					goto IL_1416;
				case 83:
					if (20 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 127:
					if (8 <= b)
					{
						num = 86;
						break;
					}
					goto IL_16a7;
				case 103:
					value._camAnimeCruveKey_enemy = camAnimeCruveKey_enemy;
					goto IL_0e8d;
				case 3:
					value.NextCamConf = nextCamConf;
					goto IL_1391;
				case 19:
					value.blendInTime = num4;
					goto IL_02f7;
				case 25:
					if (16 <= b)
					{
						num = 51;
						break;
					}
					goto IL_1553;
				case 84:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CameraAnimation)), ((b2)), ((b)));
					return;
				case 24:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0b69;
				case 9:
					if (5 <= b)
					{
						num = 103;
						break;
					}
					goto IL_0e8d;
				case 59:
					if (8 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0bfa;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 20)
					{
					}
					goto IL_077f;
				case 89:
					value._camAnimeCruveKey = camAnimeCruveKey;
					goto IL_0f06;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 129 : 87);
					}
					else
					{
						num = 1;
					}
					break;
				case 132:
					num = ((value == null) ? 28 : 46);
					break;
				case 43:
					if (19 <= b)
					{
						num = 76;
						break;
					}
					goto IL_05a7;
				case 71:
					if (19 <= b)
					{
						num = 26;
						break;
					}
					goto IL_071b;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 80;
						break;
					}
					goto IL_077f;
				case 32:
					value.bSetNextCam = flag6;
					goto IL_0280;
				case 102:
					value.ignoreMidpointLookAtHeight = flag7;
					goto IL_0a44;
				case 51:
					value.bIsPvpOpening = flag;
					goto IL_1553;
				case 111:
					value.bChangeBlendIn = flag5;
					goto IL_0735;
				case 62:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_169b;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_077f;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 114;
						break;
					}
					goto IL_077f;
				case 96:
					if ((12) <= b)
					{
						num = 45;
						break;
					}
					goto IL_1251;
				case 81:
					camAnimeCruveKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 95;
						break;
					}
					goto IL_077f;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 8)
					{
						num = 116;
						break;
					}
					goto IL_077f;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 39;
						break;
					}
					goto IL_077f;
				case 82:
					if (18 <= b)
					{
						num = 102;
						break;
					}
					goto IL_0a44;
				case 93:
					value.reverseMidpointSide = flag2;
					return;
				case 70:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != 16)
						{
							num = 108;
							break;
						}
						goto IL_077f;
					}
					IL_181f:
					num2 = num3;
					num = 21;
					break;
					IL_0582:
					num = 17;
					break;
					IL_152b:
					num = 47;
					break;
					IL_0a44:
					num = 71;
					break;
					IL_1251:
					num = 30;
					break;
					IL_13ee:
					num = 92;
					break;
					IL_16b3:
					num = 134;
					break;
					IL_0366:
					num = 24;
					break;
					IL_05a7:
					num = 83;
					break;
					IL_1613:
					num = 121;
					break;
					IL_1553:
					num = 63;
					break;
					IL_0e8d:
					num = 68;
					break;
					IL_0cf3:
					num = 38;
					break;
					IL_1416:
					num = 9;
					break;
					IL_086e:
					num = 98;
					break;
					IL_14c6:
					num = 104;
					break;
					IL_169b:
					num = 126;
					break;
					IL_0440:
					num = 48;
					break;
					IL_0f06:
					num = 59;
					break;
					IL_0b1c:
					num = 22;
					break;
					IL_071b:
					num = 7;
					break;
					IL_0735:
					num = 110;
					break;
					IL_1422:
					num = 72;
					break;
					IL_05b3:
					num = 43;
					break;
					IL_04ad:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 113 : 44);
						break;
					}
					goto IL_077f;
					IL_077f:
					num = 69;
					break;
					IL_0a5c:
					num = 128;
					break;
					IL_0e9d:
					num = 2;
					break;
					IL_0b04:
					num = 127;
					break;
					IL_0280:
					num = 5;
					break;
					IL_08a6:
					num = 96;
					break;
					IL_02f7:
					num = 135;
					break;
					IL_0bfa:
					num = 27;
					break;
					IL_16fb:
					num = 106;
					break;
					IL_16a7:
					num = 131;
					break;
					IL_0b28:
					num = 105;
					break;
					IL_044c:
					num = 11;
					break;
					IL_1391:
					num = 25;
					break;
					IL_0b34:
					num = 82;
					break;
					IL_1454:
					num = 90;
					break;
					IL_074d:
					num = 40;
					break;
					IL_0b69:
					num = 120;
					break;
					IL_0965:
					num = 64;
					break;
				}
			}
		}
	}
}
