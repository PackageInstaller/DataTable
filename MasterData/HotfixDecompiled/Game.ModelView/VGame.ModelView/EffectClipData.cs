namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class EffectClipData : IMemoryPackable<EffectClipData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EffectClipDataFormatter : MemoryPackFormatter<EffectClipData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectClipData value)
			{
				EffectClipData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EffectClipData value)
			{
				EffectClipData.Deserialize(ref reader, ref value);
			}
		}

		[FormerlySerializedAs("enterTime")]
		[fsSerializeAs("EnterTime")]
		[MemoryPackOrder(0)]
		public float EnterTime;

		[FormerlySerializedAs("enterFrame")]
		[fsSerializeAs("EnterFrame")]
		[MemoryPackOrder(1)]
		public int EnterFrame;

		[FormerlySerializedAs("duration")]
		[fsSerializeAs("Duration")]
		[MemoryPackOrder(2)]
		public float Duration;

		[fsSerializeAs("addressablePath")]
		[MemoryPackOrder(3)]
		public string addressablePath;

		[fsSerializeAs("effectPosMode")]
		[MemoryPackOrder(4)]
		public EffectPosMode effectPosMode;

		[fsSerializeAs("joint")]
		[MemoryPackOrder(5)]
		public string joint;

		[fsSerializeAs("lockMask")]
		[MemoryPackOrder(6)]
		public LockMask lockMask;

		[fsSerializeAs("birthPosition")]
		[MemoryPackOrder(7)]
		public Vector3 birthPosition;

		[fsSerializeAs("birthRotation")]
		[MemoryPackOrder(8)]
		public Vector3 birthRotation;

		[fsSerializeAs("birthScale")]
		[MemoryPackOrder(9)]
		public Vector3 birthScale;

		[fsSerializeAs("cameraJointVfx")]
		[MemoryPackOrder(10)]
		public bool cameraJointVfx;

		[FormerlySerializedAs("leaveFrameWhenUnLockAxis")]
		[fsSerializeAs("LeaveFrameWhenUnLockAxis")]
		[MemoryPackOrder(11)]
		public int LeaveFrameWhenUnLockAxis;

		[fsSerializeAs("uiJointVfx")]
		[MemoryPackOrder(12)]
		public bool uiJointVfx;

		[fsSerializeAs("ClipInTime")]
		[MemoryPackOrder(13)]
		public float ClipInTime;

		[fsSerializeAs("ClipInFrame")]
		[MemoryPackOrder(14)]
		public int ClipInFrame;

		static EffectClipData()
		{
			EffectClipData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1057_default;
			__obf_state_1057_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LockMask>)(new UnmanagedFormatter<LockMask>()));
				return;
			__obf_state_1057_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectPosMode>)(new UnmanagedFormatter<EffectPosMode>()));
				goto IL_00e4;
			__obf_state_1057_5:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectPosMode>())
				{
					goto __obf_state_1057_1;
				}
				goto IL_00e4;
			__obf_state_1057_0:
				if (!MemoryPackFormatterProvider.IsRegistered<LockMask>())
				{
					goto __obf_state_1057_7;
				}
				return;
			__obf_state_1057_6:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectClipData[]>())
				{
					goto __obf_state_1057_3;
				}
				goto IL_00c0;
			__obf_state_1057_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectClipData>)(new EffectClipDataFormatter()));
				goto IL_0100;
			__obf_state_1057_default:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectClipData>())
				{
					goto __obf_state_1057_4;
				}
				goto IL_0100;
			__obf_state_1057_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectClipData[]>)(new ArrayFormatter<EffectClipData>()));
					goto IL_00c0;
				}
			IL_0100:
				goto __obf_state_1057_6;
			IL_00c0:
				goto __obf_state_1057_5;
			IL_00e4:
				goto __obf_state_1057_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectClipData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (0x7FE0CA88 ^ 2145438343) : (0x7FE0CA88 ^ 2145438343));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.EnterTime, in value.EnterFrame, in value.Duration);
			writer.WriteString(value.addressablePath);
			writer.WriteUnmanaged(in value.effectPosMode);
			writer.WriteString(value.joint);
			writer.WriteUnmanaged(in value.lockMask, in value.birthPosition, in value.birthRotation, in value.birthScale, in value.cameraJointVfx, in value.LeaveFrameWhenUnLockAxis, in value.uiJointVfx, in value.ClipInTime, in value.ClipInFrame);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EffectClipData? value)
		{
			int num = 29;
			byte b = default;
			byte b2 = default;
			Vector3 vector = default;
			bool flag = default;
			int leaveFrameWhenUnLockAxis = default;
			int enterFrame = default;
			EffectPosMode effectPosMode = default;
			Vector3 vector3 = default;
			float enterTime = default;
			float duration = default;
			LockMask lockMask = default;
			Vector3 vector2 = default;
			bool flag2 = default;
			float clipInTime = default;
			int clipInFrame = default;
			int num3 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 63:
					if ((1) <= b)
					{
						num = 104;
						break;
					}
					goto IL_114c;
				case 101:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EffectClipData)), ((b2)), ((b)));
					return;
				case 22:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0c1f;
				case 88:
					value.birthRotation = vector;
					goto IL_1088;
				case 14:
					value.uiJointVfx = flag;
					goto IL_0f84;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&leaveFrameWhenUnLockAxis)));
					if (b != (12))
					{
						num = 51;
						break;
					}
					goto IL_0602;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0602;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 23 : 54);
					}
					else
					{
						num = 13;
					}
					break;
				case 85:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_1049;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EffectPosMode>(out *(EffectPosMode*)((UIntPtr)(&effectPosMode)));
					if (b != 5)
					{
						num = 96;
						break;
					}
					goto IL_0602;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EffectPosMode>(out *(EffectPosMode*)((UIntPtr)(&effectPosMode)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0602;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 48;
						break;
					}
					goto IL_0602;
				case 2:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_03cb;
				case 96:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0602;
				case 17:
					value.EnterTime = enterTime;
					goto IL_0c1f;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0602;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 9)
					{
						num = 11;
						break;
					}
					goto IL_0602;
				case 82:
					if (13 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0521;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0602;
				case 91:
					value.EnterTime = enterTime;
					value.EnterFrame = enterFrame;
					value.Duration = duration;
					value.addressablePath = text;
					value.effectPosMode = effectPosMode;
					value.joint = text2;
					value.lockMask = lockMask;
					value.birthPosition = vector2;
					value.birthRotation = vector;
					value.birthScale = vector3;
					value.cameraJointVfx = flag2;
					value.LeaveFrameWhenUnLockAxis = leaveFrameWhenUnLockAxis;
					value.uiJointVfx = flag;
					value.ClipInTime = clipInTime;
					value.ClipInFrame = clipInFrame;
					return;
				case 57:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_037d;
				case 23:
					num2 = ExprUtility.Xor((2145438344), (2145438343));
					goto IL_12a4;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&clipInFrame)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
					}
					goto IL_0602;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, int, float>(out *(float*)((UIntPtr)(&enterTime)), out *(int*)((UIntPtr)(&enterFrame)), out *(float*)((UIntPtr)(&duration)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EffectPosMode>(out *(EffectPosMode*)((UIntPtr)(&effectPosMode)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LockMask, Vector3, Vector3, Vector3, bool, int, bool, float, int>(out *(LockMask*)((UIntPtr)(&lockMask)), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector3)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&leaveFrameWhenUnLockAxis)), out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&clipInTime)), out *(int*)((UIntPtr)(&clipInFrame)));
					goto IL_10dc;
				case 69:
					num = ((value == null) ? 84 : 65);
					break;
				case 74:
					value.joint = text2;
					goto IL_1049;
				case 89:
					value.addressablePath = text;
					goto IL_0823;
				case 102:
					if (value != null)
					{
						goto IL_03e3;
					}
					goto IL_10dc;
				case 35:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0e1b;
				case 41:
					if (7 <= b)
					{
						num = 103;
						break;
					}
					goto IL_0389;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&clipInTime)));
					if (b != 14)
					{
						num = 99;
						break;
					}
					goto IL_0602;
				case 73:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 105;
						break;
					}
					goto IL_0bfd;
				case 61:
					value.LeaveFrameWhenUnLockAxis = leaveFrameWhenUnLockAxis;
					goto IL_03cb;
				case 25:
					b2 = (byte)num3;
					num = ((b == b2) ? 66 : 31);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LockMask>(out *(LockMask*)((UIntPtr)(&lockMask)));
					if (b != 7)
					{
						num = 68;
						break;
					}
					goto IL_0602;
				case 95:
					value.birthScale = vector3;
					goto IL_07da;
				case 86:
					value = new EffectClipData();
					num = ((!MemoryPackSerializer.release) ? 63 : 22);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 11)
					{
						num = 27;
						break;
					}
					goto IL_0602;
				case 16:
					value.effectPosMode = effectPosMode;
					goto IL_1001;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0602;
				case 3:
					if (9 <= b)
					{
						num = 88;
						break;
					}
					goto IL_1088;
				case 42:
					value.effectPosMode = effectPosMode;
					goto IL_037d;
				case 104:
					value.EnterTime = enterTime;
					goto IL_114c;
				case 76:
					value.birthPosition = vector2;
					goto IL_02d7;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_0602;
				case 44:
					value.ClipInTime = clipInTime;
					goto IL_0272;
				case 19:
					value.cameraJointVfx = flag2;
					goto IL_0626;
				case 28:
					value.birthRotation = vector;
					goto IL_0da6;
				case 10:
					value.lockMask = lockMask;
					goto IL_1234;
				case 98:
					value.birthPosition = vector2;
					goto IL_080b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 10)
					{
						num = 6;
						break;
					}
					goto IL_0602;
				case 39:
					value.birthScale = vector3;
					goto IL_0fdc;
				case 49:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					goto IL_1234;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&clipInTime)));
					if (b != 14)
					{
						num = 93;
						break;
					}
					goto IL_0602;
				case 64:
					value.ClipInFrame = clipInFrame;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 8)
					{
						num = 77;
						break;
					}
					goto IL_0602;
				case 66:
					num = ((value != null) ? 53 : 0);
					break;
				case 71:
					if (4 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0823;
				case 13:
					value = null;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 15;
						break;
					}
					goto IL_0602;
				case 62:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 95;
						break;
					}
					goto IL_07da;
				case 65:
					enterTime = value.EnterTime;
					enterFrame = value.EnterFrame;
					duration = value.Duration;
					text = value.addressablePath;
					effectPosMode = value.effectPosMode;
					text2 = value.joint;
					lockMask = value.lockMask;
					vector2 = value.birthPosition;
					vector = value.birthRotation;
					vector3 = value.birthScale;
					flag2 = value.cameraJointVfx;
					leaveFrameWhenUnLockAxis = value.LeaveFrameWhenUnLockAxis;
					flag = value.uiJointVfx;
					clipInTime = value.ClipInTime;
					clipInFrame = value.ClipInFrame;
					goto IL_022a;
				case 75:
					value.joint = text2;
					goto IL_067a;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 20;
						break;
					}
					goto IL_0602;
				case 84:
					enterTime = 1913848805;
					enterFrame = 0;
					duration = 1913848805;
					text = null;
					effectPosMode = (EffectPosMode)ExprUtility.Multiply((-1691519837), (0));
					text2 = null;
					lockMask = (LockMask)(0);
					vector2 = default;
					vector = default;
					vector3 = default;
					flag2 = (byte)(0) != 0;
					leaveFrameWhenUnLockAxis = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					clipInTime = 1913848805;
					clipInFrame = ExprUtility.Multiply((-1691519837), (0));
					goto IL_022a;
				case 18:
					if (4 <= b)
					{
						num = 97;
						break;
					}
					goto IL_0e83;
				case 58:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0fdc;
				case 53:
					enterTime = value.EnterTime;
					enterFrame = value.EnterFrame;
					duration = value.Duration;
					text = value.addressablePath;
					effectPosMode = value.effectPosMode;
					text2 = value.joint;
					lockMask = value.lockMask;
					vector2 = value.birthPosition;
					vector = value.birthRotation;
					vector3 = value.birthScale;
					flag2 = value.cameraJointVfx;
					leaveFrameWhenUnLockAxis = value.LeaveFrameWhenUnLockAxis;
					flag = value.uiJointVfx;
					clipInTime = value.ClipInTime;
					clipInFrame = value.ClipInFrame;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EffectPosMode>(out *(EffectPosMode*)((UIntPtr)(&effectPosMode)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LockMask>(out *(LockMask*)((UIntPtr)(&lockMask)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&leaveFrameWhenUnLockAxis)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&clipInTime)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&clipInFrame)));
					goto IL_03e3;
				case 94:
					if (8 <= b)
					{
						num = 98;
						break;
					}
					goto IL_080b;
				case 56:
					value.ClipInFrame = clipInFrame;
					return;
				case 81:
					value.Duration = duration;
					goto IL_0717;
				case 100:
					value.cameraJointVfx = flag2;
					goto IL_06e2;
				case 87:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 100;
						break;
					}
					goto IL_06e2;
				case 105:
					value.LeaveFrameWhenUnLockAxis = leaveFrameWhenUnLockAxis;
					goto IL_0bfd;
				case 31:
					num = ((b <= b2) ? 69 : 101);
					break;
				case 103:
					value.lockMask = lockMask;
					goto IL_0389;
				case 38:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_1001;
				case 97:
					value.addressablePath = text;
					goto IL_0e83;
				case 80:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 72;
						break;
					}
					goto IL_0602;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LockMask>(out *(LockMask*)((UIntPtr)(&lockMask)));
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_0602;
				case 24:
					if (13 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0f84;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 8)
					{
						num = 9;
						break;
					}
					goto IL_0602;
				case 55:
					if (2 <= b)
					{
						num = 90;
						break;
					}
					goto IL_08a2;
				case 54:
					num2 = ExprUtility.Xor((2145438344), (2145438343));
					goto IL_12a4;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&clipInFrame)));
					_ = 0x7FE0CA88 ^ 2145438343;
					goto IL_0602;
				case 59:
					if (3 <= b)
					{
						num = 79;
						break;
					}
					goto IL_11d1;
				case 90:
					value.EnterFrame = enterFrame;
					goto IL_08a2;
				case 78:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_11a8;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_0602;
				case 32:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 56;
						break;
					}
					return;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 92;
						break;
					}
					goto IL_0602;
				case 79:
					value.Duration = duration;
					goto IL_11d1;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0602;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&leaveFrameWhenUnLockAxis)));
					if (b != (12))
					{
						num = 8;
						break;
					}
					goto IL_0602;
				case 21:
					value.EnterFrame = enterFrame;
					goto IL_0e1b;
				case 43:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0272;
				case 70:
					if (6 <= b)
					{
						num = 75;
						break;
					}
					goto IL_067a;
				case 67:
					if (3 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0717;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 37;
						break;
					}
					goto IL_0602;
				case 36:
					value.ClipInTime = clipInTime;
					goto IL_11a8;
				case 33:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0da6;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 9)
					{
						num = 1;
						break;
					}
					goto IL_0602;
				case 4:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 64;
						break;
					}
					return;
				case 52:
					if (8 <= b)
					{
						num = 76;
						break;
					}
					goto IL_02d7;
				case 40:
					if (11 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0626;
				case 7:
					{
						value.uiJointVfx = flag;
						goto IL_0521;
					}
					IL_0f84:
					num = 78;
					break;
					IL_0bfd:
					num = 24;
					break;
					IL_0389:
					num = 52;
					break;
					IL_1049:
					num = 41;
					break;
					IL_0e1b:
					num = 67;
					break;
					IL_03e3:
					num = 91;
					break;
					IL_11a8:
					num = 4;
					break;
					IL_11d1:
					num = 71;
					break;
					IL_0823:
					num = 57;
					break;
					IL_08a2:
					num = 59;
					break;
					IL_1088:
					num = 58;
					break;
					IL_10dc:
					num = 86;
					break;
					IL_06e2:
					num = 2;
					break;
					IL_0717:
					num = 18;
					break;
					IL_12a4:
					num3 = num2;
					num = 25;
					break;
					IL_0e83:
					num = 38;
					break;
					IL_037d:
					num = 85;
					break;
					IL_067a:
					num = 49;
					break;
					IL_022a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 83 : 47);
						break;
					}
					goto IL_0602;
					IL_114c:
					num = 35;
					break;
					IL_0c1f:
					num = 55;
					break;
					IL_0521:
					num = 43;
					break;
					IL_0fdc:
					num = 40;
					break;
					IL_080b:
					num = 3;
					break;
					IL_1234:
					num = 94;
					break;
					IL_0da6:
					num = 62;
					break;
					IL_0626:
					num = 73;
					break;
					IL_0272:
					num = 32;
					break;
					IL_02d7:
					num = 33;
					break;
					IL_1001:
					num = 70;
					break;
					IL_03cb:
					num = 82;
					break;
					IL_0602:
					num = 102;
					break;
					IL_07da:
					num = 87;
					break;
				}
			}
		}
	}
}
