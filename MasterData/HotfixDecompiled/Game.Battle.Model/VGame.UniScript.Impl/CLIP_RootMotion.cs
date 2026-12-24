namespace VGame.UniScript.Impl
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("Root Motion")]
	[Name("Root Motion", 0)]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_RootMotion : ActionClip, IResourceMapping, IMemoryPackable<CLIP_RootMotion>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_RootMotionFormatter : MemoryPackFormatter<CLIP_RootMotion>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RootMotion value)
			{
				CLIP_RootMotion.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_RootMotion value)
			{
				CLIP_RootMotion.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length;

		[fsSerializeAs("custom")]
		[MemoryPackOrder(7)]
		public bool enableCustom;

		[fsSerializeAs("aid")]
		[MemoryPackOrder(6)]
		public int animId = -1;

		[fsSerializeAs("rootMotionAssetKey")]
		[MemoryPackOrder(1)]
		public string rootMotionAssetKey;

		[fsSerializeAs("sf")]
		[MemoryPackOrder(2)]
		public int startCutFrame;

		[fsSerializeAs("motionWarping")]
		[MemoryPackOrder(3)]
		public bool motionWarping;

		[fsSerializeAs("motionWarppingData")]
		[MemoryPackOrder(4)]
		public MotionWarpingData motionWarppingData;

		[fsSerializeAs("humanScale")]
		[MemoryPackOrder(5)]
		public FP humanScale = FP.One;

		[fsSerializeAs("rootScale")]
		[MemoryPackOrder(6)]
		public FP rootScale = FP.One;

		[fsSerializeAs("applyInWarp")]
		[MemoryPackOrder(7)]
		public bool applyInWarp;

		public RootMotionData rootMotionData;

		public FP lastTime = FP.Zero;

		[NonSerialized]
		[fsHideInInspector]
		public bool bEnter;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				FP fP = default;
				CLIP_RootMotion cLIP_RootMotion = default;
				while (true)
				{
					CLIP_RootMotion cLIP_RootMotion2;
					FP fP2;
					switch (num)
					{
					case 3:
						cLIP_RootMotion2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							cLIP_RootMotion = cLIP_RootMotion2;
							num = 2;
							continue;
						}
						goto IL_0094;
					case 2:
						cLIP_RootMotion2 = cLIP_RootMotion;
						fP2 = __TraceHelpers.W_FP((fP), (50099792));
						goto IL_0094;
					case 1:
						{
							cLIP_RootMotion._length = fP;
							return;
						}
						IL_0094:
						fP = fP2;
						cLIP_RootMotion = cLIP_RootMotion2;
						num = 1;
						continue;
					}
					break;
				}
				int num2 = 471342785;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
				goto IL_0020;
			}
		}

		public override bool preSample => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public CAnimationPrefix animPrefixConf
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_001e;
				IL_001e:
				num = 2;
				goto IL_0008;
				IL_0008:
				SerializableUnit serializableUnit = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						serializableUnit = ((ActionClip)(this)).actor as SerializableUnit;
						if (serializableUnit != null)
						{
							goto IL_006e;
						}
						return null;
					case 1:
						return ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((((SerializableUnit)(serializableUnit)).ConfigId));
					}
					break;
					IL_006e:
					num = 1;
				}
				TraceRt.E0((ExprUtility.Add((-650087088), (895037479))));
				goto IL_001e;
			}
		}

		public string RootMotionPath => PathUtil.GetRootMotionPath((string)(rootMotionAssetKey));

		[ResourceMapping(EResourceMappingType.Json, 1)]
		public string RootMotionResourceMappingPath
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return PathUtil.GetRootMotionPath((string)(((CLIP_RootMotion)(this)).UpdateDynamicKey()));
				}
				TraceRt.E0((317235058));
				goto IL_0040;
			}
		}

		public string UpdateDynamicKey()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0111;
			IL_0111:
			num = 2;
			goto IL_000b;
			IL_000b:
			CAnimation cAnimation = default;
			CLIP_RootMotion cLIP_RootMotion5 = default;
			CLIP_RootMotion cLIP_RootMotion = default;
			object obj = default;
			CLIP_RootMotion cLIP_RootMotion3 = default;
			string result = default;
			object obj3 = default;
			while (true)
			{
				CLIP_RootMotion cLIP_RootMotion4;
				string text;
				CLIP_RootMotion cLIP_RootMotion2;
				object obj2;
				switch (num)
				{
				case 7:
					cAnimation = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId));
					if (cAnimation == null)
					{
						cLIP_RootMotion5 = this;
						num = 4;
					}
					else
					{
						cLIP_RootMotion5 = this;
						num = 6;
					}
					continue;
				case 6:
					cLIP_RootMotion4 = cLIP_RootMotion5;
					text = ((CAnimation)(cAnimation)).GetAnimFinalKey((CAnimationPrefix)(((CLIP_RootMotion)(this)).animPrefixConf));
					goto IL_0148;
				case 4:
					cLIP_RootMotion4 = cLIP_RootMotion5;
					text = string.Empty;
					goto IL_0148;
				case 3:
					return rootMotionAssetKey;
				case 5:
					cLIP_RootMotion2 = cLIP_RootMotion;
					obj2 = obj;
					TraceRt.WO((obj2), (399126272));
					goto IL_0166;
				case 2:
					num = ((((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animId)) == null) ? 3 : 7);
					continue;
				case 1:
					cLIP_RootMotion2 = cLIP_RootMotion3;
					obj2 = (result = (string)obj3);
					if (TraceRt.On)
					{
						obj = obj2;
						cLIP_RootMotion = cLIP_RootMotion2;
						num = 5;
						continue;
					}
					goto IL_0166;
				case 0:
					{
						cLIP_RootMotion.rootMotionAssetKey = (string)obj;
						return result;
					}
					IL_0148:
					obj3 = text;
					cLIP_RootMotion3 = cLIP_RootMotion4;
					num = 1;
					continue;
					IL_0166:
					obj = obj2;
					cLIP_RootMotion = cLIP_RootMotion2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((429256181));
			goto IL_0111;
		}

		public unsafe void GetSampleData(FP time, ref TSVector displacement, ref TSQuaternion rotation)
		{
			int num = 4;
			ref TSVector reference = default;
			TSVector tSVector2 = default;
			ref TSVector reference3 = default;
			TSVector tSVector4 = default;
			FP fP = default;
			while (true)
			{
				ref TSVector reference2;
				TSVector tSVector3;
				FP one;
				switch (num)
				{
				case 0:
					if (rootMotionData != null)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					reference2 = ref reference;
					tSVector3 = tSVector2;
					one = humanScale;
					goto IL_00bb;
				case 1:
					reference3 = (tSVector4) * (fP);
					return;
				default:
					if (_enable)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					reference2 = ref reference;
					tSVector3 = tSVector2;
					one = FP.One;
					goto IL_00bb;
				case 2:
					{
						((RootMotionData)(rootMotionData)).GetSampleData((time), ref displacement, ref rotation);
						TSVector tSVector = displacement;
						if (!RuntimeSettings.UseAnimStream)
						{
							tSVector2 = tSVector;
							reference = ref displacement;
							num = 5;
						}
						else
						{
							tSVector2 = tSVector;
							reference = ref displacement;
							num = 3;
						}
						break;
					}
					IL_00bb:
					fP = one;
					tSVector4 = tSVector3;
					reference3 = ref reference2;
					num = 1;
					break;
				}
			}
		}

		static CLIP_RootMotion()
		{
			CLIP_RootMotion.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2357_default;
			__obf_state_2357_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RootMotion[]>)(new ArrayFormatter<CLIP_RootMotion>()));
				return;
			__obf_state_2357_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RootMotion>)(new CLIP_RootMotionFormatter()));
				goto IL_0048;
			__obf_state_2357_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RootMotion>())
				{
					goto __obf_state_2357_0;
				}
				goto IL_0048;
			__obf_state_2357_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RootMotion[]>())
					{
						goto __obf_state_2357_2;
					}
					return;
				}
			IL_0048:
				goto __obf_state_2357_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RootMotion? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (14) : (14));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteString(value.rootMotionAssetKey);
			writer.WriteUnmanaged(in value.startCutFrame, in value.motionWarping);
			writer.WritePackable(in value.motionWarppingData);
			writer.WriteUnmanaged(in value.humanScale, in value.animId, in value.rootScale, in value.enableCustom, in value.applyInWarp);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_RootMotion? value)
		{
			int num = 57;
			byte b = default;
			bool enable = default;
			MotionWarpingData motionWarpingData = default;
			int id = default;
			int num3 = default;
			int num2 = default;
			FP fP3 = default;
			bool flag2 = default;
			int uid = default;
			FP fP4 = default;
			bool flag3 = default;
			bool flag = default;
			FP fP2 = default;
			FP fP = default;
			byte b2 = default;
			int num5 = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 51:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 65;
						break;
					}
					goto IL_0f9c;
				case 10:
					value._enable = enable;
					goto IL_032b;
				case 6:
					num4 = 14;
					goto IL_1184;
				case 76:
					value.motionWarppingData = motionWarpingData;
					goto IL_05e6;
				case 20:
					if (6 <= b)
					{
						num = 99;
						break;
					}
					goto IL_044e;
				case 95:
					if (4 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0c46;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_03b3;
				case 65:
					value.animId = num3;
					goto IL_0f9c;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 36;
						break;
					}
					goto IL_03b3;
				case 42:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 72;
						break;
					}
					return;
				case 3:
					value.startCutFrame = num2;
					goto IL_0a5e;
				case 67:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0929;
				case 93:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06bc;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_03b3;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 10)
					{
						num = 12;
						break;
					}
					goto IL_03b3;
				case 53:
					value.motionWarping = flag2;
					goto IL_068e;
				case 60:
					value._uid = uid;
					goto IL_0c46;
				case 96:
					if (9 <= b)
					{
						num = 76;
						break;
					}
					goto IL_05e6;
				case 71:
					value.motionWarping = flag2;
					goto IL_0478;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != (12))
					{
						num = 33;
						break;
					}
					goto IL_03b3;
				case 8:
					if (10 <= b)
					{
						num = 87;
						break;
					}
					goto IL_0a8b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					_ = 14;
					goto IL_03b3;
				case 46:
					value.humanScale = fP3;
					goto IL_01cf;
				case 48:
					num = ((value == null) ? 79 : 27);
					break;
				case 74:
					if (7 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03da;
				case 77:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_03b3;
				case 52:
					value.enableCustom = flag;
					goto IL_0434;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 34;
						break;
					}
					goto IL_03b3;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_03b3;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_03b3;
				case 1:
					value._enable = enable;
					goto IL_03bf;
				case 15:
					value.motionWarppingData = motionWarpingData;
					goto IL_08fb;
				case 98:
					value.enableCustom = flag;
					goto IL_0ebc;
				case 81:
					value._length = fP2;
					goto IL_051a;
				case 88:
					if (14 <= b)
					{
						num = 92;
						break;
					}
					return;
				case 7:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_032b;
				case 82:
					if (2 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0e9a;
				case 59:
					value.animId = num3;
					goto IL_0666;
				case 41:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03bf;
				case 94:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					text = value.rootMotionAssetKey;
					num2 = value.startCutFrame;
					flag2 = value.motionWarping;
					motionWarpingData = value.motionWarppingData;
					fP3 = value.humanScale;
					num3 = value.animId;
					fP4 = value.rootScale;
					flag = value.enableCustom;
					flag3 = value.applyInWarp;
					goto IL_0400;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 56;
						break;
					}
					goto IL_03b3;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 31;
						break;
					}
					goto IL_03b3;
				case 5:
					value._uid = uid;
					goto IL_0c22;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
						num = 63;
						break;
					}
					goto IL_03b3;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref motionWarpingData);
					if (b != 9)
					{
						num = 58;
						break;
					}
					goto IL_03b3;
				case 28:
					b2 = (byte)num5;
					num = ((b == b2) ? 48 : 91);
					break;
				case 35:
					value.rootScale = fP4;
					goto IL_072a;
				case 39:
					value.startCutFrame = num2;
					goto IL_03da;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref motionWarpingData);
					if (b != 9)
					{
						num = 40;
						break;
					}
					goto IL_03b3;
				case 90:
					if (10 <= b)
					{
						num = 46;
						break;
					}
					goto IL_01cf;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0c22;
				case 92:
					value.applyInWarp = flag3;
					return;
				case 91:
					num = ((b > b2) ? 24 : 83);
					break;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 14)
					{
					}
					goto IL_03b3;
				case 21:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					fP2 = default;
					text = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag2 = (byte)(0) != 0;
					motionWarpingData = null;
					fP3 = default;
					num3 = 0;
					fP4 = default;
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					goto IL_0400;
				case 97:
					if (8 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0478;
				case 37:
					value._id = id;
					goto IL_0929;
				case 44:
					value = null;
					return;
				case 19:
					num4 = 14;
					goto IL_1184;
				case 54:
					if ((12) <= b)
					{
						num = 2;
						break;
					}
					goto IL_055a;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_RootMotion)), ((b2)), ((b)));
					return;
				case 72:
					value.applyInWarp = flag3;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 61;
						break;
					}
					goto IL_03b3;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					if (b != 10)
					{
						num = 45;
						break;
					}
					goto IL_03b3;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 13;
						break;
					}
					goto IL_03b3;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out id, out fP, out enable, out uid, out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out num2, out flag2);
					motionWarpingData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<MotionWarpingData>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, int, FP, bool, bool>(out fP3, out num3, out fP4, out flag, out flag3);
					goto IL_0500;
				case 86:
					value._id = id;
					goto IL_06d8;
				case 55:
					if (value == null)
					{
						goto IL_0500;
					}
					goto IL_0976;
				case 17:
					if (13 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0ebc;
				case 38:
					value._length = fP2;
					goto IL_031f;
				case 27:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					text = value.rootMotionAssetKey;
					num2 = value.startCutFrame;
					flag2 = value.motionWarping;
					motionWarpingData = value.motionWarppingData;
					fP3 = value.humanScale;
					num3 = value.animId;
					fP4 = value.rootScale;
					flag = value.enableCustom;
					flag3 = value.applyInWarp;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref motionWarpingData);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					goto IL_0976;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_03b3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 19);
					}
					else
					{
						num = 44;
					}
					break;
				case 43:
					if ((1) <= b)
					{
						num = 86;
						break;
					}
					goto IL_06d8;
				case 87:
					value.humanScale = fP3;
					goto IL_0a8b;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP4);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 18;
						break;
					}
					goto IL_03b3;
				case 22:
					value.rootMotionAssetKey = text;
					goto IL_0397;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 77;
						break;
					}
					goto IL_03b3;
				case 23:
					value = new CLIP_RootMotion();
					num = (MemoryPackSerializer.release ? 67 : 43);
					break;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 73;
						break;
					}
					goto IL_03b3;
				case 9:
					value._startTime = fP;
					goto IL_06bc;
				case 29:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					goto IL_068e;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_03b3;
				case 83:
					num = ((value == null) ? 21 : 94);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 11)
					{
						num = 70;
						break;
					}
					goto IL_03b3;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_03b3;
				case 89:
					if (11 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0666;
				case 85:
					if (9 <= b)
					{
						num = 15;
						break;
					}
					goto IL_08fb;
				case 50:
					if ((12) <= b)
					{
						num = 35;
						break;
					}
					goto IL_072a;
				case 69:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_031f;
				case 62:
					if (5 <= b)
					{
						num = 81;
						break;
					}
					goto IL_051a;
				case 2:
					value.rootScale = fP4;
					goto IL_055a;
				case 64:
					if (13 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0434;
				case 68:
					value._startTime = fP;
					goto IL_0e9a;
				case 99:
					value.rootMotionAssetKey = text;
					goto IL_044e;
				case 78:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value.rootMotionAssetKey = text;
					value.startCutFrame = num2;
					value.motionWarping = flag2;
					value.motionWarppingData = motionWarpingData;
					value.humanScale = fP3;
					value.animId = num3;
					value.rootScale = fP4;
					value.enableCustom = flag;
					value.applyInWarp = flag3;
					return;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 75;
						break;
					}
					goto IL_03b3;
				case 26:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0a5e;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 13)
					{
						num = 80;
						break;
					}
					goto IL_03b3;
				case 16:
					{
						if (6 <= b)
						{
							num = 22;
							break;
						}
						goto IL_0397;
					}
					IL_0ebc:
					num = 88;
					break;
					IL_08fb:
					num = 8;
					break;
					IL_03bf:
					num = 14;
					break;
					IL_0434:
					num = 42;
					break;
					IL_032b:
					num = 95;
					break;
					IL_03b3:
					num = 55;
					break;
					IL_03da:
					num = 97;
					break;
					IL_0397:
					num = 26;
					break;
					IL_01cf:
					num = 51;
					break;
					IL_0c46:
					num = 69;
					break;
					IL_0a8b:
					num = 89;
					break;
					IL_031f:
					num = 16;
					break;
					IL_0976:
					num = 78;
					break;
					IL_06d8:
					num = 93;
					break;
					IL_0500:
					num = 23;
					break;
					IL_0478:
					num = 85;
					break;
					IL_055a:
					num = 17;
					break;
					IL_0f9c:
					num = 54;
					break;
					IL_068e:
					num = 96;
					break;
					IL_044e:
					num = 74;
					break;
					IL_072a:
					num = 64;
					break;
					IL_05e6:
					num = 90;
					break;
					IL_0c22:
					num = 62;
					break;
					IL_06bc:
					num = 7;
					break;
					IL_0400:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 84);
						break;
					}
					goto IL_03b3;
					IL_0929:
					num = 82;
					break;
					IL_0a5e:
					num = 29;
					break;
					IL_0666:
					num = 50;
					break;
					IL_0e9a:
					num = 41;
					break;
					IL_1184:
					num5 = num4;
					num = 28;
					break;
					IL_051a:
					num = 20;
					break;
				}
			}
		}
	}
}
