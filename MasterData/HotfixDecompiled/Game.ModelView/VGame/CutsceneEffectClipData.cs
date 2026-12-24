namespace VGame
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CutsceneEffectClipData : IMemoryPackable<CutsceneEffectClipData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CutsceneEffectClipDataFormatter : MemoryPackFormatter<CutsceneEffectClipData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectClipData value)
			{
				CutsceneEffectClipData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectClipData value)
			{
				CutsceneEffectClipData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("EnterTime")]
		[MemoryPackOrder(0)]
		public float enterTime;

		[fsSerializeAs("EnterFrame")]
		[MemoryPackOrder(1)]
		public int enterFrame;

		[fsSerializeAs("Duration")]
		[MemoryPackOrder(2)]
		public float duration;

		[fsSerializeAs("addressablePath")]
		[MemoryPackOrder(3)]
		public string addressablePath;

		[fsSerializeAs("effectPosMode")]
		[MemoryPackOrder(4)]
		public int effectPosMode;

		[fsSerializeAs("joint")]
		[MemoryPackOrder(5)]
		public string joint;

		[fsSerializeAs("lockMask")]
		[MemoryPackOrder(6)]
		public int lockMask;

		[fsSerializeAs("birthPosition")]
		[MemoryPackOrder(7)]
		public Vector3 birthPosition;

		[fsSerializeAs("birthRotation")]
		[MemoryPackOrder(8)]
		public Vector3 birthRotation;

		[fsSerializeAs("birthScale")]
		[MemoryPackOrder(9)]
		public Vector3 birthScale;

		[fsSerializeAs("uiJointVfx")]
		[MemoryPackOrder(10)]
		public bool uiJointVfx;

		[fsSerializeAs("cameraJointVfx")]
		[MemoryPackOrder(11)]
		public bool cameraJointVfx;

		[fsSerializeAs("LeaveFrameWhenUnLockAxis")]
		[MemoryPackOrder(12)]
		public int leaveFrameWhenUnLockAxis;

		[fsSerializeAs("attactCharacterId")]
		[MemoryPackOrder(13)]
		public int attactCharacterId;

		[fsSerializeAs("effectOwnerType")]
		[MemoryPackOrder(14)]
		public int effectOwnerType;

		static CutsceneEffectClipData()
		{
			CutsceneEffectClipData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_701_default;
			__obf_state_701_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectClipData[]>())
				{
					goto __obf_state_701_3;
				}
				return;
			__obf_state_701_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectClipData>())
				{
					goto __obf_state_701_2;
				}
				goto IL_005b;
			__obf_state_701_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectClipData>)(new CutsceneEffectClipDataFormatter()));
				goto IL_005b;
			__obf_state_701_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectClipData[]>)(new ArrayFormatter<CutsceneEffectClipData>()));
					return;
				}
			IL_005b:
				goto __obf_state_701_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectClipData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (0x7FE0CA88 ^ 2145438343) : (0x7FE0CA88 ^ 2145438343));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.enterTime, in value.enterFrame, in value.duration);
			writer.WriteString(value.addressablePath);
			writer.WriteUnmanaged(in value.effectPosMode);
			writer.WriteString(value.joint);
			writer.WriteUnmanaged(in value.lockMask, in value.birthPosition, in value.birthRotation, in value.birthScale, in value.uiJointVfx, in value.cameraJointVfx, in value.leaveFrameWhenUnLockAxis, in value.attactCharacterId, in value.effectOwnerType);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectClipData? value)
		{
			int num = 28;
			int num6 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			bool flag2 = default;
			float num7 = default;
			float num2 = default;
			int num8 = default;
			int num5 = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			Vector3 vector = default;
			bool flag = default;
			int num9 = default;
			int num3 = default;
			int num11 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num10;
				switch (num)
				{
				case 66:
					value.enterFrame = num6;
					goto IL_0727;
				case 45:
					num = ((b <= b2) ? 73 : 92);
					break;
				case 26:
					value.attactCharacterId = num4;
					goto IL_04bb;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 14)
					{
						num = 40;
						break;
					}
					goto IL_07a7;
				case 42:
					value.addressablePath = text;
					goto IL_112a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
						num = 6;
						break;
					}
					goto IL_07a7;
				case 71:
					value = null;
					return;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 3)
					{
						num = 76;
						break;
					}
					goto IL_07a7;
				case 3:
					value.enterTime = num2;
					value.enterFrame = num6;
					value.duration = num7;
					value.addressablePath = text;
					value.effectPosMode = num8;
					value.joint = text2;
					value.lockMask = num5;
					value.birthPosition = vector2;
					value.birthRotation = vector3;
					value.birthScale = vector;
					value.uiJointVfx = flag2;
					value.cameraJointVfx = flag;
					value.leaveFrameWhenUnLockAxis = num9;
					value.attactCharacterId = num4;
					value.effectOwnerType = num3;
					return;
				case 47:
					value.duration = num7;
					goto IL_04ef;
				case 35:
					if (8 <= b)
					{
						num = 82;
						break;
					}
					goto IL_01e1;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 20;
						break;
					}
					goto IL_07a7;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 3)
					{
						num = 89;
						break;
					}
					goto IL_07a7;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 13)
					{
						num = 37;
						break;
					}
					goto IL_07a7;
				case 54:
					if (value != null)
					{
						goto IL_0283;
					}
					goto IL_0596;
				case 75:
					value.enterFrame = num6;
					goto IL_06c2;
				case 34:
					value.enterTime = num2;
					goto IL_06aa;
				case 1:
					if (9 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0efb;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 77;
						break;
					}
					goto IL_07a7;
				case 0:
					value.leaveFrameWhenUnLockAxis = num9;
					goto IL_0a95;
				case 101:
					value.effectPosMode = num8;
					goto IL_0be4;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 13)
					{
						num = 57;
						break;
					}
					goto IL_07a7;
				case 39:
					if (11 <= b)
					{
						num = 59;
						break;
					}
					goto IL_1197;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 102 : 97);
					}
					else
					{
						num = 71;
					}
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 2)
					{
						num = 94;
						break;
					}
					goto IL_07a7;
				case 9:
					value.addressablePath = text;
					goto IL_0917;
				case 4:
					value.birthRotation = vector3;
					goto IL_0efb;
				case 55:
					if (2 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0727;
				case 87:
					num = ((value != null) ? 53 : 46);
					break;
				case 73:
					num = ((value == null) ? 2 : 61);
					break;
				case 59:
					value.uiJointVfx = flag2;
					goto IL_1197;
				case 80:
					if (6 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0f79;
				case 76:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_07a7;
				case 17:
					value.effectPosMode = num8;
					goto IL_08ff;
				case 90:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0b3f;
				case 13:
					value.joint = text2;
					goto IL_05e2;
				case 7:
					if (11 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0aa1;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_07a7;
				case 69:
					b2 = (byte)num11;
					num = ((b == b2) ? 87 : 45);
					break;
				case 68:
					value.attactCharacterId = num4;
					goto IL_06b6;
				case 92:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CutsceneEffectClipData)), ((b2)), ((b)));
					return;
				case 60:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0917;
				case 85:
					value.lockMask = num5;
					goto IL_09dd;
				case 53:
					num2 = value.enterTime;
					num6 = value.enterFrame;
					num7 = value.duration;
					text = value.addressablePath;
					num8 = value.effectPosMode;
					text2 = value.joint;
					num5 = value.lockMask;
					vector2 = value.birthPosition;
					vector3 = value.birthRotation;
					vector = value.birthScale;
					flag2 = value.uiJointVfx;
					flag = value.cameraJointVfx;
					num9 = value.leaveFrameWhenUnLockAxis;
					num4 = value.attactCharacterId;
					num3 = value.effectOwnerType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0283;
				case 95:
					value.uiJointVfx = flag2;
					goto IL_0aa1;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_07a7;
				case 84:
					value.birthScale = vector;
					goto IL_09b9;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 8;
						break;
					}
					goto IL_07a7;
				case 27:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_112a;
				case 33:
					if (7 <= b)
					{
						num = 79;
						break;
					}
					goto IL_028f;
				case 89:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_07a7;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_07a7;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 10)
					{
						num = 88;
						break;
					}
					goto IL_07a7;
				case 97:
					num10 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1298;
				case 62:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 84;
						break;
					}
					goto IL_09b9;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_07a7;
				case 41:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_06aa;
				case 104:
					value.effectOwnerType = num3;
					return;
				case 82:
					value.birthPosition = vector2;
					goto IL_01e1;
				case 24:
					value.duration = num7;
					goto IL_0b3f;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 103;
						break;
					}
					goto IL_07a7;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0db6;
				case 52:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08ff;
				case 43:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05e2;
				case 56:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_09dd;
				case 67:
					if (5 <= b)
					{
						num = 101;
						break;
					}
					goto IL_0be4;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 19;
						break;
					}
					goto IL_07a7;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 8)
					{
						num = 50;
						break;
					}
					goto IL_07a7;
				case 102:
					num10 = ExprUtility.Xor((2145438344), (2145438343));
					goto IL_1298;
				case 98:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0614;
				case 63:
					value.cameraJointVfx = flag;
					goto IL_0b11;
				case 10:
					value.birthPosition = vector2;
					goto IL_0614;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 7)
					{
						num = 74;
						break;
					}
					goto IL_07a7;
				case 72:
					value.birthRotation = vector3;
					goto IL_1211;
				case 29:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_04bb;
				case 79:
					value.lockMask = num5;
					goto IL_028f;
				case 105:
					value.effectOwnerType = num3;
					return;
				case 83:
					if (14 <= b)
					{
						num = 68;
						break;
					}
					goto IL_06b6;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 9)
					{
						num = 64;
						break;
					}
					goto IL_07a7;
				case 96:
					value = new CutsceneEffectClipData();
					num = ((!MemoryPackSerializer.release) ? 15 : 41);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_07a7;
				case 22:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 93;
						break;
					}
					goto IL_090b;
				case 61:
					num2 = value.enterTime;
					num6 = value.enterFrame;
					num7 = value.duration;
					text = value.addressablePath;
					num8 = value.effectPosMode;
					text2 = value.joint;
					num5 = value.lockMask;
					vector2 = value.birthPosition;
					vector3 = value.birthRotation;
					vector = value.birthScale;
					flag2 = value.uiJointVfx;
					flag = value.cameraJointVfx;
					num9 = value.leaveFrameWhenUnLockAxis;
					num4 = value.attactCharacterId;
					num3 = value.effectOwnerType;
					goto IL_118c;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 8)
					{
						num = 5;
						break;
					}
					goto IL_07a7;
				case 93:
					value.birthScale = vector;
					goto IL_090b;
				case 86:
					if ((12) <= b)
					{
						num = 63;
						break;
					}
					goto IL_0b11;
				case 38:
					if (13 <= b)
					{
						num = 31;
						break;
					}
					goto IL_05ee;
				case 31:
					value.leaveFrameWhenUnLockAxis = num9;
					goto IL_05ee;
				case 2:
					num2 = 1913848805;
					num6 = 0;
					num7 = 1913848805;
					text = null;
					num8 = 0;
					text2 = null;
					num5 = 0;
					vector2 = default;
					vector3 = default;
					vector = default;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					num9 = 0;
					num4 = 0;
					num3 = 0;
					goto IL_118c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 0x7FE0CA88 ^ 2145438343;
					goto IL_07a7;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_07a7;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, int, float>(out *(float*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num6)), out *(float*)((UIntPtr)(&num7)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Vector3, Vector3, Vector3, bool, bool, int, int, int>(out *(int*)((UIntPtr)(&num5)), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector3)), out *(Vector3*)((UIntPtr)(&vector)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num9)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0596;
				case 58:
					if (13 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0a95;
				case 14:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 65;
						break;
					}
					goto IL_0f07;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 7)
					{
						num = 78;
						break;
					}
					goto IL_07a7;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 14)
					{
						num = 70;
						break;
					}
					goto IL_07a7;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
						num = 18;
						break;
					}
					goto IL_07a7;
				case 48:
					if (9 <= b)
					{
						num = 72;
						break;
					}
					goto IL_1211;
				case 99:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04ef;
				case 16:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 105;
						break;
					}
					return;
				case 81:
					value.joint = text2;
					goto IL_0f79;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
					}
					goto IL_07a7;
				case 100:
					if (2 <= b)
					{
						num = 75;
						break;
					}
					goto IL_06c2;
				case 65:
					value.cameraJointVfx = flag;
					goto IL_0f07;
				case 23:
					value.enterTime = num2;
					goto IL_0db6;
				case 49:
					{
						if ((0x7FE0CA88 ^ 2145438343) <= b)
						{
							num = 104;
							break;
						}
						return;
					}
					IL_08ff:
					num = 43;
					break;
					IL_0f79:
					num = 56;
					break;
					IL_0f07:
					num = 58;
					break;
					IL_04bb:
					num = 16;
					break;
					IL_01e1:
					num = 1;
					break;
					IL_05ee:
					num = 29;
					break;
					IL_118c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 91 : 21);
						break;
					}
					goto IL_07a7;
					IL_04ef:
					num = 60;
					break;
					IL_0917:
					num = 67;
					break;
					IL_090b:
					num = 7;
					break;
					IL_1211:
					num = 62;
					break;
					IL_0b11:
					num = 38;
					break;
					IL_0614:
					num = 48;
					break;
					IL_1197:
					num = 86;
					break;
					IL_0be4:
					num = 80;
					break;
					IL_0db6:
					num = 100;
					break;
					IL_0a95:
					num = 83;
					break;
					IL_112a:
					num = 52;
					break;
					IL_1298:
					num11 = num10;
					num = 69;
					break;
					IL_0efb:
					num = 22;
					break;
					IL_06aa:
					num = 55;
					break;
					IL_028f:
					num = 98;
					break;
					IL_06c2:
					num = 99;
					break;
					IL_09b9:
					num = 39;
					break;
					IL_09dd:
					num = 35;
					break;
					IL_0283:
					num = 3;
					break;
					IL_06b6:
					num = 49;
					break;
					IL_0596:
					num = 96;
					break;
					IL_0727:
					num = 90;
					break;
					IL_0aa1:
					num = 14;
					break;
					IL_05e2:
					num = 33;
					break;
					IL_07a7:
					num = 54;
					break;
					IL_0b3f:
					num = 27;
					break;
				}
			}
		}
	}
}
