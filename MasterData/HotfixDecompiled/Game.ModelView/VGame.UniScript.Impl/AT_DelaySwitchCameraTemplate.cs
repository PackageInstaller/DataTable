namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("延迟切换相机机位", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DelaySwitchCameraTemplate : SimpleTask, IMemoryPackable<AT_DelaySwitchCameraTemplate>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_DelaySwitchCameraTemplateFormatter : MemoryPackFormatter<AT_DelaySwitchCameraTemplate>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DelaySwitchCameraTemplate value)
			{
				AT_DelaySwitchCameraTemplate.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DelaySwitchCameraTemplate value)
			{
				AT_DelaySwitchCameraTemplate.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("delayframe")]
		[MemoryPackOrder(0)]
		public int delayframe = 1;

		[fsSerializeAs("Type")]
		[MemoryPackOrder(1)]
		public ECameraTemplateType Type;

		[fsSerializeAs("CameraPosType")]
		[MemoryPackOrder(2)]
		public ECameraTargetType CameraPosType;

		[fsSerializeAs("bLockPriority")]
		[MemoryPackOrder(3)]
		public bool bLockPriority;

		[fsSerializeAs("priority")]
		[MemoryPackOrder(4)]
		public int priority = 10;

		[fsSerializeAs("bChangeMinLen")]
		[MemoryPackOrder(5)]
		public bool bChangeMinLen;

		[fsSerializeAs("minLen")]
		[MemoryPackOrder(6)]
		public float minLen;

		[fsSerializeAs("bChangeMinAngle")]
		[MemoryPackOrder(7)]
		public bool bChangeMinAngle;

		[fsSerializeAs("minAngle")]
		[MemoryPackOrder(8)]
		public float minAngle;

		[fsSerializeAs("bChangeFollowOffset")]
		[MemoryPackOrder(9)]
		public bool bChangeFollowOffset;

		[fsSerializeAs("followOffset")]
		[MemoryPackOrder(10)]
		public Vector3 followOffset;

		[fsSerializeAs("bChangeDamping")]
		[MemoryPackOrder(11)]
		public bool bChangeDamping;

		[fsSerializeAs("damping")]
		[MemoryPackOrder(12)]
		public Vector3 damping = Vector3.zero;

		[fsSerializeAs("bChangeDutch")]
		[MemoryPackOrder(13)]
		public bool bChangeDutch;

		[fsSerializeAs("dutch")]
		[MemoryPackOrder(14)]
		public float dutch;

		[fsSerializeAs("bChangeTrackObjOffset")]
		[MemoryPackOrder(15)]
		public bool bChangeTrackObjOffset;

		[fsSerializeAs("trackObjOffset")]
		[MemoryPackOrder(16)]
		public Vector3 trackObjOffset;

		[fsSerializeAs("bChangeScreenX")]
		[MemoryPackOrder(17)]
		public bool bChangeScreenX;

		[fsSerializeAs("screenX")]
		[MemoryPackOrder(18)]
		public float screenX;

		[fsSerializeAs("bChangeSoftZoneWidth")]
		[MemoryPackOrder(19)]
		public bool bChangeSoftZoneWidth;

		[fsSerializeAs("SoftZoneWidth")]
		[MemoryPackOrder(20)]
		public float SoftZoneWidth;

		[fsSerializeAs("bChangeFOV")]
		[MemoryPackOrder(21)]
		public bool bChangeFOV;

		[fsSerializeAs("fovMin")]
		[MemoryPackOrder(22)]
		public float fovMin;

		[fsSerializeAs("fovMax")]
		[MemoryPackOrder(23)]
		public float fovMax;

		[fsSerializeAs("bChangeBlend")]
		[MemoryPackOrder(24)]
		public bool bChangeBlend;

		[fsSerializeAs("blendStyle")]
		[MemoryPackOrder(25)]
		public CinemachineBlendDefinition.Style blendStyle;

		[fsSerializeAs("blendTime")]
		[MemoryPackOrder(26)]
		public float blendTime;

		[fsSerializeAs("bfeac")]
		[MemoryPackOrder(27)]
		public bool bForceExitAnimCam;

		static AT_DelaySwitchCameraTemplate()
		{
			AT_DelaySwitchCameraTemplate.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_725_default;
			__obf_state_725_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_725_2;
				}
				return;
			__obf_state_725_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DelaySwitchCameraTemplate>())
				{
					goto __obf_state_725_9;
				}
				goto IL_0121;
			__obf_state_725_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DelaySwitchCameraTemplate[]>)(new ArrayFormatter<AT_DelaySwitchCameraTemplate>()));
				goto IL_007f;
			__obf_state_725_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTemplateType>)(new UnmanagedFormatter<ECameraTemplateType>()));
				goto IL_004a;
			__obf_state_725_8:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTemplateType>())
				{
					goto __obf_state_725_6;
				}
				goto IL_004a;
			__obf_state_725_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTargetType>)(new UnmanagedFormatter<ECameraTargetType>()));
				goto IL_0052;
			__obf_state_725_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DelaySwitchCameraTemplate[]>())
				{
					goto __obf_state_725_7;
				}
				goto IL_007f;
			__obf_state_725_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTargetType>())
				{
					goto __obf_state_725_4;
				}
				goto IL_0052;
			__obf_state_725_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DelaySwitchCameraTemplate>)(new AT_DelaySwitchCameraTemplateFormatter()));
				goto IL_0121;
			__obf_state_725_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
					return;
				}
			IL_0052:
				goto __obf_state_725_5;
			IL_0121:
				goto __obf_state_725_3;
			IL_004a:
				goto __obf_state_725_1;
			IL_007f:
				goto __obf_state_725_8;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DelaySwitchCameraTemplate? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((886044102), (886044123)) : (29));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.delayframe, in value.Type, in value.CameraPosType, in value.bLockPriority, in value.priority, in value.bChangeMinLen, in value.minLen, in value.bChangeMinAngle, in value.minAngle, in value.bChangeFollowOffset, in value.followOffset, in value.bChangeDamping, in value.damping, in value.bChangeDutch);
			writer.WriteUnmanaged(in value.dutch, in value.bChangeTrackObjOffset, in value.trackObjOffset, in value.bChangeScreenX, in value.screenX, in value.bChangeSoftZoneWidth, in value.SoftZoneWidth, in value.bChangeFOV, in value.fovMin, in value.fovMax, in value.bChangeBlend, in value.blendStyle, in value.blendTime, in value.bForceExitAnimCam);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DelaySwitchCameraTemplate? value)
		{
			int num = 16;
			bool flag4 = default;
			bool flag11 = default;
			byte b2 = default;
			bool flag12 = default;
			float num6 = default;
			bool flag7 = default;
			bool isUserDisabled = default;
			Vector3 vector3 = default;
			float num12 = default;
			float num10 = default;
			byte b = default;
			bool flag3 = default;
			AT_DelaySwitchCameraTemplate aT_DelaySwitchCameraTemplate = default;
			int num11 = default;
			ECameraTemplateType eCameraTemplateType = default;
			ECameraTargetType cameraPosType = default;
			bool flag2 = default;
			int num7 = default;
			bool flag10 = default;
			float num4 = default;
			Vector3 vector = default;
			bool flag6 = default;
			Vector3 vector2 = default;
			bool flag = default;
			float num3 = default;
			bool flag5 = default;
			float softZoneWidth = default;
			float num8 = default;
			bool flag9 = default;
			CinemachineBlendDefinition.Style style = default;
			float num5 = default;
			bool flag8 = default;
			int num2 = default;
			while (true)
			{
				int num9;
				switch (num)
				{
				case 83:
					value.bChangeTrackObjOffset = flag4;
					goto IL_1c58;
				case 156:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					if (b2 != 11)
					{
						num = 131;
						break;
					}
					goto IL_1ecb;
				case 49:
					value.bChangeFOV = flag12;
					goto IL_1aa9;
				case 73:
					if (5 <= b2)
					{
						num = 146;
						break;
					}
					goto IL_15eb;
				case 21:
					value.minLen = num6;
					goto IL_2164;
				case 64:
					num = ((value == null) ? 55 : 153);
					break;
				case 91:
					if ((25) <= b2)
					{
						num = 100;
						break;
					}
					goto IL_1d91;
				case 182:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b2 != 9)
					{
						num = 187;
						break;
					}
					goto IL_1ecb;
				case 135:
					value._isUserDisabled = isUserDisabled;
					goto IL_1fdb;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b2 != 18)
					{
						num = 22;
						break;
					}
					goto IL_1ecb;
				case 139:
					if (23 <= b2)
					{
						num = 170;
						break;
					}
					goto IL_1c64;
				case 150:
					if (ExprUtility.Add((-201418147), (201418157)) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_06c2;
				case 191:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					if (b2 != 16)
					{
						num = 151;
						break;
					}
					goto IL_1ecb;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b2 != (24))
					{
						num = 154;
						break;
					}
					goto IL_1ecb;
				case 176:
					if (13 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_1d6d;
				case 79:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DelaySwitchCameraTemplate)), ((b)), ((b2)));
					goto IL_1ce3;
				case 41:
					value.minLen = num6;
					goto IL_1d85;
				case 34:
					if (7 <= b2)
					{
						num = 192;
						break;
					}
					goto IL_03f0;
				case 20:
					value.bChangeScreenX = flag3;
					goto IL_0dbd;
				case 46:
				{
					AT_DelaySwitchCameraTemplate? obj = value;
					if (obj == null)
					{
						aT_DelaySwitchCameraTemplate = obj;
						num = 172;
					}
					else
					{
						aT_DelaySwitchCameraTemplate = obj;
						num = 70;
					}
					break;
				}
				case 134:
					value.bChangeFollowOffset = flag11;
					goto IL_0c7f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, ECameraTemplateType, ECameraTargetType, bool, int, bool, float, bool, float, bool, Vector3, bool, Vector3, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&num11)), out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)), out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num7)), out *(bool*)((UIntPtr)(&flag10)), out *(float*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag7)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag11)), out *(Vector3*)((UIntPtr)(&vector)), out *(bool*)((UIntPtr)(&flag6)), out *(Vector3*)((UIntPtr)(&vector2)), out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, bool, Vector3, bool, float, bool, float, bool, float, float, bool, CinemachineBlendDefinition.Style, float, bool>(out *(float*)((UIntPtr)(&num12)), out *(bool*)((UIntPtr)(&flag4)), out *(Vector3*)((UIntPtr)(&vector3)), out *(bool*)((UIntPtr)(&flag3)), out *(float*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag5)), out *(float*)((UIntPtr)(&softZoneWidth)), out *(bool*)((UIntPtr)(&flag12)), out *(float*)((UIntPtr)(&num10)), out *(float*)((UIntPtr)(&num8)), out *(bool*)((UIntPtr)(&flag9)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag8)));
					goto IL_160d;
				case 56:
					value.bLockPriority = flag2;
					goto IL_165e;
				case 120:
					if (6 <= b2)
					{
						num = 141;
						break;
					}
					goto IL_0805;
				case 0:
					if (ExprUtility.Add((-603827156), (603827175)) <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0dbd;
				case 26:
					value.bChangeDamping = flag6;
					goto IL_1d6d;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b2 != 8)
					{
						num = 19;
						break;
					}
					goto IL_1ecb;
				case 51:
					value.SoftZoneWidth = softZoneWidth;
					goto IL_20a8;
				case 164:
					num9 = 29;
					goto IL_2294;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num11)));
					if (b2 != 2)
					{
						num = 169;
						break;
					}
					goto IL_1ecb;
				case 153:
					isUserDisabled = value._isUserDisabled;
					num11 = value.delayframe;
					eCameraTemplateType = value.Type;
					cameraPosType = value.CameraPosType;
					flag2 = value.bLockPriority;
					num7 = value.priority;
					flag10 = value.bChangeMinLen;
					num6 = value.minLen;
					flag7 = value.bChangeMinAngle;
					num4 = value.minAngle;
					flag11 = value.bChangeFollowOffset;
					vector = value.followOffset;
					flag6 = value.bChangeDamping;
					vector2 = value.damping;
					flag = value.bChangeDutch;
					num12 = value.dutch;
					flag4 = value.bChangeTrackObjOffset;
					vector3 = value.trackObjOffset;
					flag3 = value.bChangeScreenX;
					num3 = value.screenX;
					flag5 = value.bChangeSoftZoneWidth;
					softZoneWidth = value.SoftZoneWidth;
					flag12 = value.bChangeFOV;
					num10 = value.fovMin;
					num8 = value.fovMax;
					flag9 = value.bChangeBlend;
					style = value.blendStyle;
					num5 = value.blendTime;
					flag8 = value.bForceExitAnimCam;
					goto IL_0de1;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b2 != 8)
					{
						num = 182;
						break;
					}
					goto IL_1ecb;
				case 149:
					value.dutch = num12;
					goto IL_0e57;
				case 189:
					if (8 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_1d85;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 164 : 143);
					}
					else
					{
						num = 138;
					}
					break;
				case 11:
					if (23 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_1aa9;
				case 178:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					if (b2 != 3)
					{
						num = 40;
						break;
					}
					goto IL_1ecb;
				case 105:
					if ((0x7FE0CA88 ^ 2145438343) <= b2)
					{
						num = 107;
						break;
					}
					goto IL_2194;
				case 132:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 190;
						break;
					}
					goto IL_090b;
				case 102:
					if (18 <= b2)
					{
						num = 184;
						break;
					}
					goto IL_224c;
				case 137:
					if (6 <= b2)
					{
						num = 108;
						break;
					}
					goto IL_217c;
				case 50:
					value._isUserDisabled = isUserDisabled;
					value.delayframe = num11;
					value.Type = eCameraTemplateType;
					value.CameraPosType = cameraPosType;
					value.bLockPriority = flag2;
					value.priority = num7;
					value.bChangeMinLen = flag10;
					value.minLen = num6;
					value.bChangeMinAngle = flag7;
					value.minAngle = num4;
					value.bChangeFollowOffset = flag11;
					value.followOffset = vector;
					value.bChangeDamping = flag6;
					value.damping = vector2;
					value.bChangeDutch = flag;
					value.dutch = num12;
					value.bChangeTrackObjOffset = flag4;
					value.trackObjOffset = vector3;
					value.bChangeScreenX = flag3;
					value.screenX = num3;
					value.bChangeSoftZoneWidth = flag5;
					value.SoftZoneWidth = softZoneWidth;
					value.bChangeFOV = flag12;
					value.fovMin = num10;
					value.fovMax = num8;
					value.bChangeBlend = flag9;
					value.blendStyle = style;
					value.blendTime = num5;
					value.bForceExitAnimCam = flag8;
					goto IL_1ce3;
				case 4:
					if (11 <= b2)
					{
						num = 134;
						break;
					}
					goto IL_0c7f;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					if (b2 != 3)
					{
						num = 32;
						break;
					}
					goto IL_1ecb;
				case 165:
					value.damping = vector2;
					goto IL_1d79;
				case 103:
					value.bChangeMinAngle = flag7;
					goto IL_1fff;
				case 33:
					if (28 <= b2)
					{
						num = 28;
						break;
					}
					goto IL_1fe7;
				case 188:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b2 != 21)
					{
						num = 89;
						break;
					}
					goto IL_1ecb;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b2 != 5)
					{
						num = 31;
						break;
					}
					goto IL_1ecb;
				case 65:
					value.followOffset = vector;
					goto IL_1cc9;
				case 92:
					num = ((b2 <= b) ? 64 : 79);
					break;
				case 133:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b2 != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 160;
						break;
					}
					goto IL_1ecb;
				case 159:
					value.SoftZoneWidth = softZoneWidth;
					goto IL_1b0e;
				case 148:
					if ((0x663CB294 ^ 1715253903) <= b2)
					{
						num = 35;
						break;
					}
					goto IL_1068;
				case 66:
					b = (byte)num2;
					num = ((b2 == b) ? 25 : 92);
					break;
				case 3:
					if ((25) <= b2)
					{
						num = 106;
						break;
					}
					goto IL_1cb0;
				case 154:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b2 != (25))
					{
						num = 77;
						break;
					}
					goto IL_1ecb;
				case 75:
					value.fovMin = num10;
					goto IL_0c8b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					if (b2 != 4)
					{
						num = 90;
						break;
					}
					goto IL_1ecb;
				case 157:
					value.followOffset = vector;
					goto IL_1a7d;
				case 28:
					value.blendTime = num5;
					goto IL_1fe7;
				case 72:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b2)
					{
						num = 152;
						break;
					}
					goto IL_15ac;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b2 != (12))
					{
						num = 1;
						break;
					}
					goto IL_1ecb;
				case 88:
					if (ExprUtility.Add((-201418147), (201418157)) <= b2)
					{
						num = 67;
						break;
					}
					goto IL_1988;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					if (b2 != 7)
					{
						num = 61;
						break;
					}
					goto IL_1ecb;
				case 170:
					value.bChangeFOV = flag12;
					goto IL_1c64;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					if (b2 != 4)
					{
						num = 81;
						break;
					}
					goto IL_1ecb;
				case 140:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b2 != 6)
					{
						num = 174;
						break;
					}
					goto IL_1ecb;
				case 161:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b2 != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 156;
						break;
					}
					goto IL_1ecb;
				case 186:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b2 != (12))
					{
						num = 99;
						break;
					}
					goto IL_1ecb;
				case 7:
					value.dutch = num12;
					goto IL_1106;
				case 35:
					value.blendStyle = style;
					goto IL_1068;
				case 124:
					if (ExprUtility.Add((-225272162), (225272183)) <= b2)
					{
						num = 43;
						break;
					}
					goto IL_0b30;
				case 76:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b2)
					{
						num = 65;
						break;
					}
					goto IL_1cc9;
				case 179:
					if (5 <= b2)
					{
						num = 56;
						break;
					}
					goto IL_165e;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b2 != 21)
					{
						num = 112;
						break;
					}
					goto IL_1ecb;
				case 128:
					if (13 <= b2)
					{
						num = 130;
						break;
					}
					goto IL_102e;
				case 127:
					value.bChangeScreenX = flag3;
					goto IL_14eb;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num11)));
					if (b2 != 2)
					{
						num = 178;
						break;
					}
					goto IL_1ecb;
				case 192:
					value.bChangeMinLen = flag10;
					goto IL_03f0;
				case 147:
					if (3 <= b2)
					{
						num = 80;
						break;
					}
					goto IL_0878;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					if (b2 != 22)
					{
						num = 104;
						break;
					}
					goto IL_1ecb;
				case 126:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b2)
					{
						num = 51;
						break;
					}
					goto IL_20a8;
				case 78:
					if ((1) <= b2)
					{
						num = 135;
						break;
					}
					goto IL_1fdb;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b2 != 13)
					{
						num = 183;
						break;
					}
					goto IL_1ecb;
				case 106:
					value.fovMax = num8;
					goto IL_1cb0;
				case 181:
					value.bChangeBlend = flag9;
					goto IL_15a0;
				case 100:
					value.fovMax = num8;
					goto IL_1d91;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					if (b2 != 16)
					{
						num = 113;
						break;
					}
					goto IL_1ecb;
				case 62:
					if ((0x663CB294 ^ 1715253903) <= b2)
					{
						num = 52;
						break;
					}
					goto IL_2135;
				case 13:
					if ((1) <= b2)
					{
						num = 119;
						break;
					}
					goto IL_0846;
				case 174:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					if (b2 != 7)
					{
						num = 71;
						break;
					}
					goto IL_1ecb;
				case 52:
					value.blendStyle = style;
					goto IL_2135;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					if (b2 != 23)
					{
						num = 118;
						break;
					}
					goto IL_1ecb;
				case 30:
					if (17 <= b2)
					{
						num = 83;
						break;
					}
					goto IL_1c58;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b2 != (24))
					{
						num = 115;
						break;
					}
					goto IL_1ecb;
				case 116:
					if (26 <= b2)
					{
						num = 181;
						break;
					}
					goto IL_15a0;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					if (b2 != 23)
					{
						num = 97;
						break;
					}
					goto IL_1ecb;
				case 93:
					value.bChangeFollowOffset = flag11;
					goto IL_05b2;
				case 53:
					value.bChangeMinLen = flag10;
					goto IL_1003;
				case 122:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b2 != ExprUtility.Xor((1715253908), (1715253903)))
					{
						num = 142;
						break;
					}
					goto IL_1ecb;
				case 110:
					isUserDisabled = value._isUserDisabled;
					num11 = value.delayframe;
					eCameraTemplateType = value.Type;
					cameraPosType = value.CameraPosType;
					flag2 = value.bLockPriority;
					num7 = value.priority;
					flag10 = value.bChangeMinLen;
					num6 = value.minLen;
					flag7 = value.bChangeMinAngle;
					num4 = value.minAngle;
					flag11 = value.bChangeFollowOffset;
					vector = value.followOffset;
					flag6 = value.bChangeDamping;
					vector2 = value.damping;
					flag = value.bChangeDutch;
					num12 = value.dutch;
					flag4 = value.bChangeTrackObjOffset;
					vector3 = value.trackObjOffset;
					flag3 = value.bChangeScreenX;
					num3 = value.screenX;
					flag5 = value.bChangeSoftZoneWidth;
					softZoneWidth = value.SoftZoneWidth;
					flag12 = value.bChangeFOV;
					num10 = value.fovMin;
					num8 = value.fovMax;
					flag9 = value.bChangeBlend;
					style = value.blendStyle;
					num5 = value.blendTime;
					flag8 = value.bForceExitAnimCam;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num11)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num12)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					goto IL_1539;
				case 177:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b2 != 20)
					{
						num = 29;
						break;
					}
					goto IL_1ecb;
				case 74:
					if (2 <= b2)
					{
						num = 121;
						break;
					}
					goto IL_0c73;
				case 141:
					value.priority = num7;
					goto IL_0805;
				case 185:
					if ((29) <= b2)
					{
						num = 162;
						break;
					}
					goto IL_1ce3;
				case 98:
					if (14 <= b2)
					{
						num = 165;
						break;
					}
					goto IL_1d79;
				case 175:
					value.screenX = num3;
					goto IL_1d28;
				case 183:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b2 != 14)
					{
						num = 114;
						break;
					}
					goto IL_1ecb;
				case 14:
					if (7 <= b2)
					{
						num = 53;
						break;
					}
					goto IL_1003;
				case 111:
					if (22 <= b2)
					{
						num = 159;
						break;
					}
					goto IL_1b0e;
				case 85:
					if (17 <= b2)
					{
						num = 60;
						break;
					}
					goto IL_0933;
				case 80:
					value.Type = eCameraTemplateType;
					goto IL_0878;
				case 24:
					if (18 <= b2)
					{
						num = 125;
						break;
					}
					goto IL_0543;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b2 != (0x663CB294 ^ 1715253903))
					{
						num = 87;
						break;
					}
					goto IL_1ecb;
				case 144:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b2)
					{
						num = 175;
						break;
					}
					goto IL_1d28;
				case 55:
					isUserDisabled = (byte)(0) != 0;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					eCameraTemplateType = (ECameraTemplateType)(0);
					cameraPosType = (ECameraTargetType)(0);
					flag2 = (byte)(0) != 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					flag10 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num6 = 1913848805;
					flag7 = (byte)(0) != 0;
					num4 = 1913848805;
					flag11 = (byte)(0) != 0;
					vector = default;
					flag6 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					vector2 = default;
					flag = (byte)(0) != 0;
					num12 = 1913848805;
					flag4 = (byte)(0) != 0;
					vector3 = default;
					flag3 = (byte)(0) != 0;
					num3 = 1913848805;
					flag5 = (byte)(0) != 0;
					softZoneWidth = 1913848805;
					flag12 = (byte)(0) != 0;
					num10 = 1913848805;
					num8 = 1913848805;
					flag9 = (byte)(0) != 0;
					style = (CinemachineBlendDefinition.Style)(0);
					num5 = 1913848805;
					flag8 = (byte)(0) != 0;
					goto IL_0de1;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					if (b2 != 11)
					{
						num = 186;
						break;
					}
					goto IL_1ecb;
				case 158:
					if (20 <= b2)
					{
						num = 68;
						break;
					}
					goto IL_0b8c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					if (b2 != ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 122;
						break;
					}
					goto IL_1ecb;
				case 121:
					value.delayframe = num11;
					goto IL_0c73;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					if (b2 != ExprUtility.Xor((886044102), (886044123)))
					{
					}
					goto IL_1ecb;
				case 39:
					value.damping = vector2;
					goto IL_099e;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					if (b2 != 26)
					{
						num = 101;
						break;
					}
					goto IL_1ecb;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b2 != 18)
					{
						num = 133;
						break;
					}
					goto IL_1ecb;
				case 171:
					if ((12) <= b2)
					{
						num = 157;
						break;
					}
					goto IL_1a7d;
				case 117:
					if (ExprUtility.Add((2138361805), (-2138361779)) <= b2)
					{
						num = 36;
						break;
					}
					goto IL_180c;
				case 172:
					return;
				case 17:
					if ((24) <= b2)
					{
						num = 166;
						break;
					}
					goto IL_1c4c;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b2 != 6)
					{
						num = 69;
						break;
					}
					goto IL_1ecb;
				case 119:
					value._isUserDisabled = isUserDisabled;
					goto IL_0846;
				case 125:
					value.trackObjOffset = vector3;
					goto IL_0543;
				case 190:
					value.CameraPosType = cameraPosType;
					goto IL_090b;
				case 180:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					_ = 29;
					goto IL_1ecb;
				case 162:
					value.bForceExitAnimCam = flag8;
					goto IL_1ce3;
				case 95:
					value.blendTime = num5;
					goto IL_1869;
				case 63:
					value.delayframe = num11;
					goto IL_1ff3;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b2 != 19)
					{
						num = 177;
						break;
					}
					goto IL_1ecb;
				case 60:
					value.bChangeTrackObjOffset = flag4;
					goto IL_0933;
				case 2:
					if (ExprUtility.Xor((886044102), (886044123)) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_1ce3;
				case 167:
					if ((24) <= b2)
					{
						num = 75;
						break;
					}
					goto IL_0c8b;
				case 155:
					if (28 <= b2)
					{
						num = 95;
						break;
					}
					goto IL_1869;
				case 45:
					if (21 <= b2)
					{
						num = 86;
						break;
					}
					goto IL_1dcc;
				case 36:
					value.bChangeBlend = flag9;
					goto IL_180c;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b2 != 17)
					{
						num = 10;
						break;
					}
					goto IL_1ecb;
				case 129:
					if (value != null)
					{
						goto IL_1539;
					}
					goto IL_160d;
				case 184:
					value.trackObjOffset = vector3;
					goto IL_224c;
				case 23:
					value.bForceExitAnimCam = flag8;
					goto IL_1ce3;
				case 47:
					if (2 <= b2)
					{
						num = 63;
						break;
					}
					goto IL_1ff3;
				case 8:
					if (ExprUtility.Add((-603827156), (603827175)) <= b2)
					{
						num = 127;
						break;
					}
					goto IL_14eb;
				case 38:
					if (9 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_19d5;
				case 168:
					value.Type = eCameraTemplateType;
					goto IL_2103;
				case 166:
					value.fovMin = num10;
					goto IL_1c4c;
				case 130:
					value.bChangeDamping = flag6;
					goto IL_102e;
				case 146:
					value.bLockPriority = flag2;
					goto IL_15eb;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b2 != 28)
					{
						num = 180;
						break;
					}
					goto IL_1ecb;
				case 107:
					value.bChangeDutch = flag;
					goto IL_2194;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b2 != 9)
					{
						num = 161;
						break;
					}
					goto IL_1ecb;
				case 43:
					value.bChangeSoftZoneWidth = flag5;
					goto IL_0b30;
				case 145:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b2 != 14)
					{
						num = 163;
						break;
					}
					goto IL_1ecb;
				case 84:
					if (8 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_2164;
				case 187:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b2 != 10)
					{
						num = 123;
						break;
					}
					goto IL_1ecb;
				case 163:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != (0x7FE0CA88 ^ 2145438343))
					{
						num = 191;
						break;
					}
					goto IL_1ecb;
				case 138:
					value = null;
					goto IL_1ce3;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_1ecb;
				case 160:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b2 != 20)
					{
						num = 188;
						break;
					}
					goto IL_1ecb;
				case 6:
					value.CameraPosType = cameraPosType;
					goto IL_105c;
				case 67:
					value.minAngle = num4;
					goto IL_1988;
				case 59:
					value.bChangeMinAngle = flag7;
					goto IL_19d5;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b2 != 13)
					{
						num = 145;
						break;
					}
					goto IL_1ecb;
				case 86:
					value.bChangeSoftZoneWidth = flag5;
					goto IL_1dcc;
				case 143:
					num9 = 29;
					goto IL_2294;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b2 != (25))
					{
						num = 12;
						break;
					}
					goto IL_1ecb;
				case 96:
					if (16 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_1106;
				case 151:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b2 != 17)
					{
						num = 48;
						break;
					}
					goto IL_1ecb;
				case 173:
					if (9 <= b2)
					{
						num = 103;
						break;
					}
					goto IL_1fff;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					if (b2 != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 54;
						break;
					}
					goto IL_1ecb;
				case 108:
					value.priority = num7;
					goto IL_217c;
				case 82:
					if (11 <= b2)
					{
						num = 93;
						break;
					}
					goto IL_05b2;
				case 15:
					if (3 <= b2)
					{
						num = 168;
						break;
					}
					goto IL_2103;
				case 136:
					if (16 <= b2)
					{
						num = 149;
						break;
					}
					goto IL_0e57;
				case 142:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b2 != 28)
					{
						num = 42;
						break;
					}
					goto IL_1ecb;
				case 44:
					if (4 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_105c;
				case 18:
					value.minAngle = num4;
					goto IL_06c2;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != (0x7FE0CA88 ^ 2145438343))
					{
						num = 109;
						break;
					}
					goto IL_1ecb;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b2 != 5)
					{
						num = 140;
						break;
					}
					goto IL_1ecb;
				case 68:
					value.screenX = num3;
					goto IL_0b8c;
				case 25:
					num = ((value != null) ? 110 : 5);
					break;
				case 37:
					if (14 <= b2)
					{
						num = 39;
						break;
					}
					goto IL_099e;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 94;
						break;
					}
					goto IL_1ecb;
				case 152:
					value.bChangeDutch = flag;
					goto IL_15ac;
				case 58:
					value = new AT_DelaySwitchCameraTemplate();
					num = (MemoryPackSerializer.release ? 13 : 78);
					break;
				case 70:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DelaySwitchCameraTemplate)).OnAfterDeserialize();
						return;
					}
					IL_1cb0:
					num = 117;
					break;
					IL_0dbd:
					num = 144;
					break;
					IL_1ecb:
					num = 129;
					break;
					IL_1068:
					num = 155;
					break;
					IL_1b0e:
					num = 139;
					break;
					IL_03f0:
					num = 189;
					break;
					IL_1d85:
					num = 38;
					break;
					IL_1cc9:
					num = 128;
					break;
					IL_105c:
					num = 179;
					break;
					IL_1ce3:
					num = 46;
					break;
					IL_1fe7:
					num = 185;
					break;
					IL_1fff:
					num = 150;
					break;
					IL_1d79:
					num = 105;
					break;
					IL_2103:
					num = 44;
					break;
					IL_19d5:
					num = 88;
					break;
					IL_1d6d:
					num = 37;
					break;
					IL_1dcc:
					num = 126;
					break;
					IL_217c:
					num = 34;
					break;
					IL_1ff3:
					num = 15;
					break;
					IL_1869:
					num = 2;
					break;
					IL_2164:
					num = 173;
					break;
					IL_224c:
					num = 0;
					break;
					IL_1c4c:
					num = 91;
					break;
					IL_180c:
					num = 62;
					break;
					IL_090b:
					num = 73;
					break;
					IL_099e:
					num = 72;
					break;
					IL_2194:
					num = 96;
					break;
					IL_0b8c:
					num = 124;
					break;
					IL_0543:
					num = 8;
					break;
					IL_0933:
					num = 102;
					break;
					IL_06c2:
					num = 82;
					break;
					IL_15eb:
					num = 137;
					break;
					IL_1d28:
					num = 45;
					break;
					IL_1c64:
					num = 167;
					break;
					IL_0c73:
					num = 147;
					break;
					IL_1539:
					num = 50;
					break;
					IL_0e57:
					num = 85;
					break;
					IL_1003:
					num = 84;
					break;
					IL_05b2:
					num = 76;
					break;
					IL_0de1:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 57);
						break;
					}
					goto IL_1ecb;
					IL_1fdb:
					num = 74;
					break;
					IL_0846:
					num = 47;
					break;
					IL_2135:
					num = 33;
					break;
					IL_1aa9:
					num = 17;
					break;
					IL_15a0:
					num = 148;
					break;
					IL_2294:
					num2 = num9;
					num = 66;
					break;
					IL_20a8:
					num = 11;
					break;
					IL_0878:
					num = 132;
					break;
					IL_14eb:
					num = 158;
					break;
					IL_102e:
					num = 98;
					break;
					IL_1d91:
					num = 116;
					break;
					IL_0b30:
					num = 111;
					break;
					IL_1106:
					num = 30;
					break;
					IL_0805:
					num = 14;
					break;
					IL_165e:
					num = 120;
					break;
					IL_160d:
					num = 58;
					break;
					IL_1988:
					num = 4;
					break;
					IL_0c7f:
					num = 171;
					break;
					IL_15ac:
					num = 136;
					break;
					IL_1a7d:
					num = 176;
					break;
					IL_0c8b:
					num = 3;
					break;
					IL_1c58:
					num = 24;
					break;
				}
			}
		}
	}
}
