namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放特效", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayEffect : SimpleTask, IResourceMapping, IMemoryPackable<AT_PlayEffect>, IMemoryPackFormatterRegister
	{
		[ViewScript]
		public enum EEffectPosMode
		{
			World,
			Point,
			Camera,
			Material,
			BattleItem,
			Current,
			AgainstMidPoint,
			EnemyPoint
		}

		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayEffectFormatter : MemoryPackFormatter<AT_PlayEffect>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayEffect value)
			{
				AT_PlayEffect.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayEffect value)
			{
				AT_PlayEffect.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ueid")]
		[MemoryPackOrder(14)]
		public bool useEffectId;

		[fsSerializeAs("eid")]
		[MemoryPackOrder(13)]
		public int effectId;

		[fsSerializeAs("res")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Effect, 0)]
		public string res;

		[fsSerializeAs("up")]
		[MemoryPackOrder(1)]
		public EEffectPosMode mode;

		[fsSerializeAs("p")]
		[MemoryPackOrder(2)]
		public int pointID;

		[fsSerializeAs("ground")]
		[MemoryPackOrder(15)]
		public bool treatTargetYAsGround;

		[fsSerializeAs("pos")]
		[MemoryPackOrder(3)]
		public TSVector pos;

		[fsSerializeAs("rot")]
		[MemoryPackOrder(4)]
		public TSVector rot;

		[fsSerializeAs("scale")]
		[MemoryPackOrder(7)]
		public TSVector scale = TSVector.one;

		[fsSerializeAs("follow")]
		[MemoryPackOrder(5)]
		public bool follow;

		[fsSerializeAs("lockYPos")]
		[MemoryPackOrder(10)]
		public bool lockYPos;

		[fsSerializeAs("lockRot")]
		[MemoryPackOrder(11)]
		public bool lockRot;

		[fsSerializeAs("effectKey")]
		[MemoryPackOrder(6)]
		public string effectKey;

		public bool ignorePause;

		[fsSerializeAs("needPause")]
		[MemoryPackOrder(12)]
		public bool needPause;

		static AT_PlayEffect()
		{
			AT_PlayEffect.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_736_default;
			__obf_state_736_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayEffect[]>())
				{
					goto __obf_state_736_2;
				}
				goto IL_0034;
			__obf_state_736_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayEffect>())
				{
					goto __obf_state_736_0;
				}
				goto IL_00a0;
			__obf_state_736_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayEffect[]>)(new ArrayFormatter<AT_PlayEffect>()));
				goto IL_0034;
			__obf_state_736_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayEffect.EEffectPosMode>)(new UnmanagedFormatter<EEffectPosMode>()));
				return;
			__obf_state_736_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayEffect>)(new AT_PlayEffectFormatter()));
				goto IL_00a0;
			__obf_state_736_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayEffect.EEffectPosMode>())
					{
						goto __obf_state_736_5;
					}
					return;
				}
			IL_0034:
				goto __obf_state_736_4;
			IL_00a0:
				goto __obf_state_736_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayEffect? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (0x7FE0CA88 ^ 2145438343) : (0x7FE0CA88 ^ 2145438343));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.mode, in value.pointID, in value.pos, in value.rot, in value.follow);
			writer.WriteString(value.effectKey);
			writer.WriteUnmanaged(in value.scale, in value.lockYPos, in value.lockRot, in value.needPause, in value.effectId, in value.useEffectId, in value.treatTargetYAsGround);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayEffect? value)
		{
			int num = 8;
			byte b = default;
			bool flag5 = default;
			TSVector tSVector = default;
			EEffectPosMode eEffectPosMode = default;
			AT_PlayEffect aT_PlayEffect = default;
			bool flag3 = default;
			bool isUserDisabled = default;
			bool flag6 = default;
			bool flag4 = default;
			byte b2 = default;
			TSVector tSVector2 = default;
			int num2 = default;
			TSVector tSVector3 = default;
			bool flag = default;
			bool flag2 = default;
			int num3 = default;
			int num5 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 108:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 37;
						break;
					}
					goto IL_05dd;
				case 4:
					value.effectKey = text;
					goto IL_0500;
				case 11:
					if (13 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0f84;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 31;
						break;
					}
					goto IL_05f5;
				case 87:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0500;
				case 3:
					value.pos = tSVector;
					goto IL_049b;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_PlayEffect.EEffectPosMode>(out *(AT_PlayEffect.EEffectPosMode*)((UIntPtr)(&eEffectPosMode)));
					if (b != 3)
					{
						num = 89;
						break;
					}
					goto IL_05f5;
				case 56:
					value.res = text2;
					goto IL_126a;
				case 94:
				{
					AT_PlayEffect? obj = value;
					if (obj == null)
					{
						aT_PlayEffect = obj;
						num = 91;
					}
					else
					{
						aT_PlayEffect = obj;
						num = 20;
					}
					break;
				}
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_05f5;
				case 45:
					if (13 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0ae4;
				case 42:
					if (3 <= b)
					{
						num = 105;
						break;
					}
					goto IL_0245;
				case 62:
					value.lockRot = flag3;
					goto IL_0d56;
				case 82:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 62;
						break;
					}
					goto IL_0d56;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_05f5;
				case 106:
					value.lockRot = flag3;
					goto IL_04e8;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 79;
						break;
					}
					goto IL_05f5;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_05f5;
				case 55:
					if (14 <= b)
					{
						num = 10;
						break;
					}
					goto IL_06ed;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					ExprUtility.Xor((2145438344), (2145438343));
					goto IL_05f5;
				case 14:
					if (5 <= b)
					{
						num = 102;
						break;
					}
					goto IL_0c3c;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 7)
					{
						num = 73;
						break;
					}
					goto IL_05f5;
				case 105:
					value.mode = eEffectPosMode;
					goto IL_0245;
				case 76:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_08df;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_05f5;
				case 2:
					value.mode = eEffectPosMode;
					goto IL_091f;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayEffect)), ((b2)), ((b)));
					goto IL_05dd;
				case 10:
					value.useEffectId = flag5;
					goto IL_06ed;
				case 85:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_126a;
				case 98:
					value.scale = tSVector2;
					goto IL_08d3;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 11)
					{
						num = 90;
						break;
					}
					goto IL_05f5;
				case 63:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0526;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 93;
						break;
					}
					goto IL_05f5;
				case 13:
					value = new AT_PlayEffect();
					num = ((!MemoryPackSerializer.release) ? 95 : 22);
					break;
				case 57:
					num = ((value == null) ? 38 : 80);
					break;
				case 37:
					value.treatTargetYAsGround = flag6;
					goto IL_05dd;
				case 107:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 75;
						break;
					}
					goto IL_05f5;
				case 97:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_05dd;
				case 49:
					value.effectKey = text;
					goto IL_085b;
				case 93:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_05f5;
				case 96:
					if (11 <= b)
					{
						num = 106;
						break;
					}
					goto IL_04e8;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 4)
					{
						num = 81;
						break;
					}
					goto IL_05f5;
				case 59:
					if (7 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0a2c;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_PlayEffect.EEffectPosMode, int, TSVector, TSVector, bool>(out *(AT_PlayEffect.EEffectPosMode*)((UIntPtr)(&eEffectPosMode)), out *(int*)((UIntPtr)(&num2)), out *(TSVector*)((UIntPtr)(&tSVector)), out *(TSVector*)((UIntPtr)(&tSVector3)), out *(bool*)((UIntPtr)(&flag4)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector, bool, bool, bool, int, bool, bool>(out *(TSVector*)((UIntPtr)(&tSVector2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag6)));
					goto IL_0591;
				case 38:
					isUserDisabled = (byte)(0) != 0;
					text2 = null;
					eEffectPosMode = (EEffectPosMode)(0);
					num2 = 0;
					tSVector = default;
					tSVector3 = default;
					flag4 = (byte)(0) != 0;
					text = null;
					tSVector2 = default;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num3 = 0;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag6 = (byte)(0) != 0;
					goto IL_0914;
				case 44:
					value.needPause = flag2;
					goto IL_0cb6;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 13)
					{
						num = 86;
						break;
					}
					goto IL_05f5;
				case 102:
					value.pos = tSVector;
					goto IL_0c3c;
				case 66:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					goto IL_085b;
				case 41:
					value.treatTargetYAsGround = flag6;
					goto IL_05dd;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_PlayEffect.EEffectPosMode>(out *(AT_PlayEffect.EEffectPosMode*)((UIntPtr)(&eEffectPosMode)));
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_05f5;
				case 19:
					value.pointID = num2;
					goto IL_04d0;
				case 64:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04d0;
				case 29:
					b2 = (byte)num5;
					num = ((b == b2) ? 7 : 77);
					break;
				case 5:
					value.rot = tSVector3;
					goto IL_106d;
				case 30:
					value.lockYPos = flag;
					goto IL_0d94;
				case 16:
					value.needPause = flag2;
					goto IL_0a86;
				case 80:
					isUserDisabled = value._isUserDisabled;
					text2 = value.res;
					eEffectPosMode = value.mode;
					num2 = value.pointID;
					tSVector = value.pos;
					tSVector3 = value.rot;
					flag4 = value.follow;
					text = value.effectKey;
					tSVector2 = value.scale;
					flag = value.lockYPos;
					flag3 = value.lockRot;
					flag2 = value.needPause;
					num3 = value.effectId;
					flag5 = value.useEffectId;
					flag6 = value.treatTargetYAsGround;
					goto IL_0914;
				case 21:
					value.useEffectId = flag5;
					goto IL_03dc;
				case 58:
					num4 = 0x7FE0CA88 ^ 2145438343;
					goto IL_12e2;
				case 28:
					if (9 <= b)
					{
						num = 98;
						break;
					}
					goto IL_08d3;
				case 6:
					value.lockYPos = flag;
					goto IL_0d6e;
				case 65:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0bb6;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 60;
						break;
					}
					goto IL_05f5;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
					}
					goto IL_05f5;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_0d4a;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != 9)
					{
						num = 15;
						break;
					}
					goto IL_05f5;
				case 61:
					value.scale = tSVector2;
					goto IL_0526;
				case 104:
					value = null;
					goto IL_05dd;
				case 101:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_091f;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 13)
					{
						num = 70;
						break;
					}
					goto IL_05f5;
				case 12:
					if (10 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0d6e;
				case 22:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0aaa;
				case 92:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_1170;
				case 69:
					value.follow = flag4;
					goto IL_0a2c;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector3)));
					if (b != 6)
					{
						num = 67;
						break;
					}
					goto IL_05f5;
				case 0:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0a86;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 7)
					{
						num = 107;
						break;
					}
					goto IL_05f5;
				case 36:
					value._isUserDisabled = isUserDisabled;
					goto IL_0aaa;
				case 78:
					if (14 <= b)
					{
						num = 21;
						break;
					}
					goto IL_03dc;
				case 74:
					value.rot = tSVector3;
					goto IL_1170;
				case 99:
					value.effectId = num3;
					goto IL_0f84;
				case 18:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_049b;
				case 77:
					num = ((b <= b2) ? 57 : 43);
					break;
				case 71:
					value.pointID = num2;
					goto IL_026e;
				case 7:
					num = ((value != null) ? 26 : 68);
					break;
				case 95:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0d4a;
				case 1:
					value.follow = flag4;
					goto IL_08df;
				case 26:
					isUserDisabled = value._isUserDisabled;
					text2 = value.res;
					eEffectPosMode = value.mode;
					num2 = value.pointID;
					tSVector = value.pos;
					tSVector3 = value.rot;
					flag4 = value.follow;
					text = value.effectKey;
					tSVector2 = value.scale;
					flag = value.lockYPos;
					flag3 = value.lockRot;
					flag2 = value.needPause;
					num3 = value.effectId;
					flag5 = value.useEffectId;
					flag6 = value.treatTargetYAsGround;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_PlayEffect.EEffectPosMode>(out *(AT_PlayEffect.EEffectPosMode*)((UIntPtr)(&eEffectPosMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					goto IL_02eb;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 14)
					{
						num = 32;
						break;
					}
					goto IL_05f5;
				case 83:
					value._isUserDisabled = isUserDisabled;
					value.res = text2;
					value.mode = eEffectPosMode;
					value.pointID = num2;
					value.pos = tSVector;
					value.rot = tSVector3;
					value.follow = flag4;
					value.effectKey = text;
					value.scale = tSVector2;
					value.lockYPos = flag;
					value.lockRot = flag3;
					value.needPause = flag2;
					value.effectId = num3;
					value.useEffectId = flag5;
					value.treatTargetYAsGround = flag6;
					goto IL_05dd;
				case 103:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_106d;
				case 50:
					num4 = ExprUtility.Xor((2145438344), (2145438343));
					goto IL_12e2;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 84;
						break;
					}
					goto IL_05f5;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector3)));
					if (b != 6)
					{
						num = 72;
						break;
					}
					goto IL_05f5;
				case 53:
					if (10 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0d94;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 50 : 58);
					}
					else
					{
						num = 104;
					}
					break;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (12))
					{
						num = 35;
						break;
					}
					goto IL_05f5;
				case 88:
					value.effectId = num3;
					goto IL_0ae4;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != 9)
					{
						num = 46;
						break;
					}
					goto IL_05f5;
				case 100:
					if (4 <= b)
					{
						num = 71;
						break;
					}
					goto IL_026e;
				case 27:
					if ((12) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0cb6;
				case 34:
					if (value != null)
					{
						goto IL_02eb;
					}
					goto IL_0591;
				case 40:
					value.res = text2;
					goto IL_0bb6;
				case 91:
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_05f5;
				case 73:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 23;
						break;
					}
					goto IL_05f5;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 24;
						break;
					}
					goto IL_05f5;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayEffect)).OnAfterDeserialize();
						return;
					}
					IL_05f5:
					num = 34;
					break;
					IL_0ae4:
					num = 78;
					break;
					IL_0526:
					num = 53;
					break;
					IL_05dd:
					num = 94;
					break;
					IL_08d3:
					num = 12;
					break;
					IL_0f84:
					num = 55;
					break;
					IL_02eb:
					num = 83;
					break;
					IL_026e:
					num = 18;
					break;
					IL_091f:
					num = 100;
					break;
					IL_126a:
					num = 101;
					break;
					IL_08df:
					num = 66;
					break;
					IL_1170:
					num = 76;
					break;
					IL_0aaa:
					num = 65;
					break;
					IL_0c3c:
					num = 92;
					break;
					IL_0d4a:
					num = 85;
					break;
					IL_0bb6:
					num = 42;
					break;
					IL_0d6e:
					num = 96;
					break;
					IL_06ed:
					num = 97;
					break;
					IL_12e2:
					num5 = num4;
					num = 29;
					break;
					IL_03dc:
					num = 108;
					break;
					IL_0a86:
					num = 11;
					break;
					IL_0d94:
					num = 82;
					break;
					IL_106d:
					num = 59;
					break;
					IL_049b:
					num = 103;
					break;
					IL_04d0:
					num = 14;
					break;
					IL_04e8:
					num = 0;
					break;
					IL_0cb6:
					num = 45;
					break;
					IL_0914:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 54 : 25);
						break;
					}
					goto IL_05f5;
					IL_0500:
					num = 63;
					break;
					IL_0591:
					num = 13;
					break;
					IL_0a2c:
					num = 87;
					break;
					IL_0d56:
					num = 27;
					break;
					IL_085b:
					num = 28;
					break;
					IL_0245:
					num = 64;
					break;
				}
			}
		}
	}
}
