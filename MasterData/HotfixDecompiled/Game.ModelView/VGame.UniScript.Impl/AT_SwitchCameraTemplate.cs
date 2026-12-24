namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("切换相机机位", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchCameraTemplate : SimpleTask, IMemoryPackable<AT_SwitchCameraTemplate>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchCameraTemplateFormatter : MemoryPackFormatter<AT_SwitchCameraTemplate>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCameraTemplate value)
			{
				AT_SwitchCameraTemplate.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCameraTemplate value)
			{
				AT_SwitchCameraTemplate.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("Type")]
		public ECameraTemplateType Type;

		[fsSerializeAs("CameraPosType")]
		[MemoryPackOrder(1)]
		public ECameraTargetType CameraPosType;

		[fsSerializeAs("bLockPriority")]
		[MemoryPackOrder(2)]
		public bool bLockPriority;

		[fsSerializeAs("priority")]
		[MemoryPackOrder(3)]
		public int priority = ExprUtility.Add((-201418147), (201418157));

		[fsSerializeAs("bChangeMinLen")]
		[MemoryPackOrder(4)]
		public bool bChangeMinLen;

		[fsSerializeAs("minLen")]
		[MemoryPackOrder(5)]
		public float minLen;

		[fsSerializeAs("bChangeMinAngle")]
		[MemoryPackOrder(6)]
		public bool bChangeMinAngle;

		[fsSerializeAs("minAngle")]
		[MemoryPackOrder(7)]
		public float minAngle;

		[fsSerializeAs("bChangeFollowOffset")]
		[MemoryPackOrder(8)]
		public bool bChangeFollowOffset;

		[fsSerializeAs("followOffset")]
		[MemoryPackOrder(9)]
		public Vector3 followOffset;

		[fsSerializeAs("bChangeDamping")]
		[MemoryPackOrder(10)]
		public bool bChangeDamping;

		[fsSerializeAs("damping")]
		[MemoryPackOrder(11)]
		public Vector3 damping = Vector3.zero;

		[fsSerializeAs("bChangeDutch")]
		[MemoryPackOrder(12)]
		public bool bChangeDutch;

		[fsSerializeAs("dutch")]
		[MemoryPackOrder(13)]
		public float dutch;

		[fsSerializeAs("bChangeTrackObjOffset")]
		[MemoryPackOrder(14)]
		public bool bChangeTrackObjOffset;

		[fsSerializeAs("trackObjOffset")]
		[MemoryPackOrder(15)]
		public Vector3 trackObjOffset;

		[fsSerializeAs("bChangeScreenX")]
		[MemoryPackOrder(16)]
		public bool bChangeScreenX;

		[fsSerializeAs("screenX")]
		[MemoryPackOrder(17)]
		public float screenX;

		[fsSerializeAs("bChangeSoftZoneWidth")]
		[MemoryPackOrder(18)]
		public bool bChangeSoftZoneWidth;

		[fsSerializeAs("SoftZoneWidth")]
		[MemoryPackOrder(19)]
		public float SoftZoneWidth;

		[fsSerializeAs("bChangeFOV")]
		[MemoryPackOrder(20)]
		public bool bChangeFOV;

		[fsSerializeAs("fovMin")]
		[MemoryPackOrder(21)]
		public float fovMin;

		[fsSerializeAs("fovMax")]
		[MemoryPackOrder(22)]
		public float fovMax;

		[fsSerializeAs("bChangeBlend")]
		[MemoryPackOrder(23)]
		public bool bChangeBlend;

		[fsSerializeAs("blendStyle")]
		[MemoryPackOrder(24)]
		public CinemachineBlendDefinition.Style blendStyle;

		[fsSerializeAs("blendTime")]
		[MemoryPackOrder(25)]
		public float blendTime;

		[fsSerializeAs("bfeac")]
		[MemoryPackOrder(27)]
		public bool bForceExitAnimCam;

		static AT_SwitchCameraTemplate()
		{
			AT_SwitchCameraTemplate.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_759_default;
			__obf_state_759_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTemplateType>)(new UnmanagedFormatter<ECameraTemplateType>()));
				goto IL_0091;
			__obf_state_759_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCameraTemplate>)(new AT_SwitchCameraTemplateFormatter()));
				goto IL_004a;
			__obf_state_759_9:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTemplateType>())
				{
					goto __obf_state_759_3;
				}
				goto IL_0091;
			__obf_state_759_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraTargetType>())
				{
					goto __obf_state_759_2;
				}
				goto IL_00aa;
			__obf_state_759_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchCameraTemplate[]>)(new ArrayFormatter<AT_SwitchCameraTemplate>()));
				goto IL_00ea;
			__obf_state_759_8:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCameraTemplate[]>())
				{
					goto __obf_state_759_5;
				}
				goto IL_00ea;
			__obf_state_759_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraTargetType>)(new UnmanagedFormatter<ECameraTargetType>()));
				goto IL_00aa;
			__obf_state_759_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_759_7:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_759_0;
				}
				return;
			__obf_state_759_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchCameraTemplate>())
					{
						goto __obf_state_759_6;
					}
					goto IL_004a;
				}
			IL_0091:
				goto __obf_state_759_4;
			IL_004a:
				goto __obf_state_759_8;
			IL_00ea:
				goto __obf_state_759_9;
			IL_00aa:
				goto __obf_state_759_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchCameraTemplate? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 28 : 28);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Type, in value.CameraPosType, in value.bLockPriority, in value.priority, in value.bChangeMinLen, in value.minLen, in value.bChangeMinAngle, in value.minAngle, in value.bChangeFollowOffset, in value.followOffset, in value.bChangeDamping, in value.damping, in value.bChangeDutch, in value.dutch);
			writer.WriteUnmanaged(in value.bChangeTrackObjOffset, in value.trackObjOffset, in value.bChangeScreenX, in value.screenX, in value.bChangeSoftZoneWidth, in value.SoftZoneWidth, in value.bChangeFOV, in value.fovMin, in value.fovMax, in value.bChangeBlend, in value.blendStyle, in value.blendTime, in value.bForceExitAnimCam);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchCameraTemplate? value)
		{
			int num = 68;
			byte b = default;
			bool isUserDisabled = default;
			float num5 = default;
			ECameraTemplateType eCameraTemplateType = default;
			float num9 = default;
			bool flag6 = default;
			bool flag3 = default;
			bool flag7 = default;
			float num6 = default;
			byte b2 = default;
			bool flag8 = default;
			bool flag10 = default;
			float num4 = default;
			float softZoneWidth = default;
			bool flag4 = default;
			Vector3 vector2 = default;
			int num7 = default;
			bool flag = default;
			bool flag11 = default;
			float num8 = default;
			ECameraTargetType cameraPosType = default;
			int num3 = default;
			bool flag2 = default;
			bool flag9 = default;
			float num10 = default;
			Vector3 vector3 = default;
			Vector3 vector = default;
			bool flag5 = default;
			float num2 = default;
			bool flag12 = default;
			CinemachineBlendDefinition.Style style = default;
			AT_SwitchCameraTemplate aT_SwitchCameraTemplate = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					if (5 <= b)
					{
						num = 105;
						break;
					}
					goto IL_1d24;
				case 70:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0431;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 106;
						break;
					}
					goto IL_04a0;
				case 128:
					value.dutch = num5;
					goto IL_154e;
				case 119:
					if (23 <= b)
					{
						num = 35;
						break;
					}
					goto IL_2064;
				case 162:
					num = ((value != null) ? 86 : 20);
					break;
				case 96:
					if (value != null)
					{
						goto IL_074b;
					}
					goto IL_1fca;
				case 13:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 89;
						break;
					}
					goto IL_038a;
				case 64:
					value.Type = eCameraTemplateType;
					goto IL_06a6;
				case 104:
					value.minLen = num9;
					goto IL_0c6a;
				case 125:
					value.bChangeScreenX = flag6;
					goto IL_146d;
				case 143:
					value.bChangeMinLen = flag3;
					goto IL_1f63;
				case 33:
					value.bChangeSoftZoneWidth = flag7;
					goto IL_1e64;
				case 4:
					value.fovMax = num6;
					goto IL_0494;
				case 151:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 114;
						break;
					}
					goto IL_120d;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 18)
					{
						num = 134;
						break;
					}
					goto IL_04a0;
				case 0:
					num = ((b <= b2) ? 175 : 32);
					break;
				case 145:
					value.bChangeDamping = flag8;
					goto IL_1e93;
				case 142:
					if (8 <= b)
					{
						num = 176;
						break;
					}
					goto IL_13cb;
				case 156:
					if (16 <= b)
					{
						num = 93;
						break;
					}
					goto IL_1005;
				case 39:
					value.bChangeDutch = flag10;
					goto IL_20b6;
				case 60:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 145;
						break;
					}
					goto IL_1e93;
				case 181:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 148;
						break;
					}
					goto IL_04a0;
				case 97:
					value.SoftZoneWidth = softZoneWidth;
					goto IL_0d72;
				case 84:
					return;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 6)
					{
						num = 109;
						break;
					}
					goto IL_04a0;
				case 114:
					value.bChangeFollowOffset = flag4;
					goto IL_120d;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 17)
					{
						num = 7;
						break;
					}
					goto IL_04a0;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					if (b != 14)
					{
						num = 137;
						break;
					}
					goto IL_04a0;
				case 126:
					if (18 <= b)
					{
						num = 125;
						break;
					}
					goto IL_146d;
				case 52:
					b2 = (byte)num7;
					num = ((b != b2) ? 0 : 162);
					break;
				case 116:
					value.bForceExitAnimCam = flag;
					goto IL_1415;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_04a0;
				case 150:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_1fb2;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 182;
						break;
					}
					goto IL_04a0;
				case 165:
					if (11 <= b)
					{
						num = 139;
						break;
					}
					goto IL_065f;
				case 89:
					value.bChangeFOV = flag11;
					goto IL_038a;
				case 58:
					if (16 <= b)
					{
						num = 77;
						break;
					}
					goto IL_1225;
				case 78:
					value.screenX = num8;
					goto IL_1919;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 20)
					{
						num = 15;
						break;
					}
					goto IL_04a0;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchCameraTemplate)), ((b2)), ((b)));
					goto IL_1415;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 155;
						break;
					}
					goto IL_04a0;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					if (b != 3)
					{
						num = 87;
						break;
					}
					goto IL_04a0;
				case 82:
					value.priority = num3;
					goto IL_20ce;
				case 2:
					value = new AT_SwitchCameraTemplate();
					num = ((!MemoryPackSerializer.release) ? 26 : 70);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, ECameraTemplateType, ECameraTargetType, bool, int, bool, float, bool, float, bool, Vector3, bool, Vector3, bool, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)), out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag3)), out *(float*)((UIntPtr)(&num9)), out *(bool*)((UIntPtr)(&flag9)), out *(float*)((UIntPtr)(&num10)), out *(bool*)((UIntPtr)(&flag4)), out *(Vector3*)((UIntPtr)(&vector3)), out *(bool*)((UIntPtr)(&flag8)), out *(Vector3*)((UIntPtr)(&vector)), out *(bool*)((UIntPtr)(&flag10)), out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, Vector3, bool, float, bool, float, bool, float, float, bool, CinemachineBlendDefinition.Style, float, bool>(out *(bool*)((UIntPtr)(&flag5)), out *(Vector3*)((UIntPtr)(&vector2)), out *(bool*)((UIntPtr)(&flag6)), out *(float*)((UIntPtr)(&num8)), out *(bool*)((UIntPtr)(&flag7)), out *(float*)((UIntPtr)(&softZoneWidth)), out *(bool*)((UIntPtr)(&flag11)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag12)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_1fca;
				case 34:
					value.blendStyle = style;
					goto IL_057f;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 10)
					{
						num = 23;
						break;
					}
					goto IL_04a0;
				case 16:
					if (14 <= b)
					{
						num = 39;
						break;
					}
					goto IL_20b6;
				case 177:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 18)
					{
						num = 18;
						break;
					}
					goto IL_04a0;
				case 108:
					if (28 <= b)
					{
						num = 154;
						break;
					}
					goto IL_1415;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_0431;
				case 115:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 159;
						break;
					}
					goto IL_203f;
				case 101:
					value = null;
					goto IL_1415;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num7 = ((!MemoryPackSerializer.release) ? 28 : 28);
						num = 52;
					}
					else
					{
						num = 101;
					}
					break;
				case 81:
					value.fovMax = num6;
					goto IL_1201;
				case 80:
					value.CameraPosType = cameraPosType;
					goto IL_0a2a;
				case 73:
					if (6 <= b)
					{
						num = 143;
						break;
					}
					goto IL_1f63;
				case 154:
					value.bForceExitAnimCam = flag;
					goto IL_1415;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 181;
						break;
					}
					goto IL_04a0;
				case 133:
					value.blendStyle = style;
					goto IL_0afa;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != 9)
					{
						num = 30;
						break;
					}
					goto IL_04a0;
				case 136:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_12ef;
				case 11:
					if (2 <= b)
					{
						num = 64;
						break;
					}
					goto IL_06a6;
				case 85:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 172;
						break;
					}
					goto IL_12cd;
				case 147:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 57;
						break;
					}
					goto IL_161a;
				case 141:
					if (26 <= b)
					{
						num = 34;
						break;
					}
					goto IL_057f;
				case 66:
					isUserDisabled = value._isUserDisabled;
					eCameraTemplateType = value.Type;
					cameraPosType = value.CameraPosType;
					flag2 = value.bLockPriority;
					num3 = value.priority;
					flag3 = value.bChangeMinLen;
					num9 = value.minLen;
					flag9 = value.bChangeMinAngle;
					num10 = value.minAngle;
					flag4 = value.bChangeFollowOffset;
					vector3 = value.followOffset;
					flag8 = value.bChangeDamping;
					vector = value.damping;
					flag10 = value.bChangeDutch;
					num5 = value.dutch;
					flag5 = value.bChangeTrackObjOffset;
					vector2 = value.trackObjOffset;
					flag6 = value.bChangeScreenX;
					num8 = value.screenX;
					flag7 = value.bChangeSoftZoneWidth;
					softZoneWidth = value.SoftZoneWidth;
					flag11 = value.bChangeFOV;
					num2 = value.fovMin;
					num6 = value.fovMax;
					flag12 = value.bChangeBlend;
					style = value.blendStyle;
					num4 = value.blendTime;
					flag = value.bForceExitAnimCam;
					goto IL_1d68;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 161;
						break;
					}
					goto IL_04a0;
				case 173:
					if (7 <= b)
					{
						num = 104;
						break;
					}
					goto IL_0c6a;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					if (b != 21)
					{
						num = 88;
						break;
					}
					goto IL_04a0;
				case 166:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_04a0;
				case 149:
					value.bChangeSoftZoneWidth = flag7;
					goto IL_03c7;
				case 53:
					value.minLen = num9;
					goto IL_1fb2;
				case 72:
					if (17 <= b)
					{
						num = 71;
						break;
					}
					goto IL_031f;
				case 1:
					if (3 <= b)
					{
						num = 169;
						break;
					}
					goto IL_0303;
				case 161:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 16)
					{
						num = 65;
						break;
					}
					goto IL_04a0;
				case 75:
				{
					AT_SwitchCameraTemplate? obj = value;
					if (obj == null)
					{
						aT_SwitchCameraTemplate = obj;
						num = 84;
					}
					else
					{
						aT_SwitchCameraTemplate = obj;
						num = 3;
					}
					break;
				}
				case 21:
					if (13 <= b)
					{
						num = 132;
						break;
					}
					goto IL_1d99;
				case 50:
					value.bLockPriority = flag2;
					goto IL_12ef;
				case 130:
					if ((24) <= b)
					{
						num = 81;
						break;
					}
					goto IL_1201;
				case 124:
					value._isUserDisabled = isUserDisabled;
					value.Type = eCameraTemplateType;
					value.CameraPosType = cameraPosType;
					value.bLockPriority = flag2;
					value.priority = num3;
					value.bChangeMinLen = flag3;
					value.minLen = num9;
					value.bChangeMinAngle = flag9;
					value.minAngle = num10;
					value.bChangeFollowOffset = flag4;
					value.followOffset = vector3;
					value.bChangeDamping = flag8;
					value.damping = vector;
					value.bChangeDutch = flag10;
					value.dutch = num5;
					value.bChangeTrackObjOffset = flag5;
					value.trackObjOffset = vector2;
					value.bChangeScreenX = flag6;
					value.screenX = num8;
					value.bChangeSoftZoneWidth = flag7;
					value.SoftZoneWidth = softZoneWidth;
					value.bChangeFOV = flag11;
					value.fovMin = num2;
					value.fovMax = num6;
					value.bChangeBlend = flag12;
					value.blendStyle = style;
					value.blendTime = num4;
					value.bForceExitAnimCam = flag;
					goto IL_1415;
				case 62:
					value.fovMin = num2;
					goto IL_1fa6;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					if (b != (25))
					{
						num = 22;
						break;
					}
					goto IL_04a0;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 178;
						break;
					}
					goto IL_04a0;
				case 171:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 135;
						break;
					}
					goto IL_04a0;
				case 168:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					if (b != 7)
					{
						num = 131;
						break;
					}
					goto IL_04a0;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 11)
					{
						num = 46;
						break;
					}
					goto IL_04a0;
				case 59:
					value.bChangeBlend = flag12;
					goto IL_0647;
				case 107:
					value.damping = vector;
					goto IL_05fe;
				case 94:
					value._isUserDisabled = isUserDisabled;
					goto IL_1f06;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					if (b != 22)
					{
						num = 174;
						break;
					}
					goto IL_04a0;
				case 169:
					value.CameraPosType = cameraPosType;
					goto IL_0303;
				case 127:
					value.bChangeDutch = flag10;
					goto IL_0e40;
				case 38:
					if (26 <= b)
					{
						num = 133;
						break;
					}
					goto IL_0afa;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					if (b != 14)
					{
						num = 92;
						break;
					}
					goto IL_04a0;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 28)
					{
					}
					goto IL_04a0;
				case 100:
					if (20 <= b)
					{
						num = 149;
						break;
					}
					goto IL_03c7;
				case 10:
					if (9 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0b60;
				case 9:
					value.minAngle = num10;
					goto IL_0b60;
				case 175:
					num = ((value == null) ? 122 : 66);
					break;
				case 47:
					if (3 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0a2a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					if (b != 8)
					{
						num = 27;
						break;
					}
					goto IL_04a0;
				case 48:
					if (22 <= b)
					{
						num = 183;
						break;
					}
					goto IL_20da;
				case 99:
					if (19 <= b)
					{
						num = 78;
						break;
					}
					goto IL_1919;
				case 71:
					value.trackObjOffset = vector2;
					goto IL_031f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 146;
						break;
					}
					goto IL_04a0;
				case 146:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 6)
					{
						num = 168;
						break;
					}
					goto IL_04a0;
				case 55:
					value.bChangeScreenX = flag6;
					goto IL_2070;
				case 45:
					value.bChangeBlend = flag12;
					goto IL_0cd5;
				case 83:
					if (13 <= b)
					{
						num = 107;
						break;
					}
					goto IL_05fe;
				case 178:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					if (b != (25))
					{
						num = 117;
						break;
					}
					goto IL_04a0;
				case 176:
					value.bChangeMinAngle = flag9;
					goto IL_13cb;
				case 102:
					if ((24) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0494;
				case 49:
					if (23 <= b)
					{
						num = 62;
						break;
					}
					goto IL_1fa6;
				case 180:
					value.Type = eCameraTemplateType;
					goto IL_062d;
				case 111:
					if (28 <= b)
					{
						num = 116;
						break;
					}
					goto IL_1415;
				case 167:
					if (9 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0d5a;
				case 153:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 128;
						break;
					}
					goto IL_154e;
				case 163:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					if (b != 22)
					{
						num = 118;
						break;
					}
					goto IL_04a0;
				case 160:
					if (21 <= b)
					{
						num = 97;
						break;
					}
					goto IL_0d72;
				case 37:
					if ((25) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0cd5;
				case 140:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 16)
					{
						num = 29;
						break;
					}
					goto IL_04a0;
				case 57:
					value.blendTime = num4;
					goto IL_161a;
				case 98:
					value.SoftZoneWidth = softZoneWidth;
					goto IL_0fab;
				case 182:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 11)
					{
						num = 171;
						break;
					}
					goto IL_04a0;
				case 112:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0543;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 163;
						break;
					}
					goto IL_04a0;
				case 183:
					value.bChangeFOV = flag11;
					goto IL_20da;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_04a0;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 42;
						break;
					}
					goto IL_04a0;
				case 93:
					value.bChangeTrackObjOffset = flag5;
					goto IL_1005;
				case 158:
					if (21 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0fab;
				case 31:
					value.dutch = num5;
					goto IL_1a14;
				case 74:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 31;
						break;
					}
					goto IL_1a14;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_04a0;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					if (b != 17)
					{
						num = 177;
						break;
					}
					goto IL_04a0;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 19)
					{
						num = 103;
						break;
					}
					goto IL_04a0;
				case 26:
					if ((1) <= b)
					{
						num = 94;
						break;
					}
					goto IL_1f06;
				case 105:
					value.priority = num3;
					goto IL_1d24;
				case 12:
					if (10 <= b)
					{
						num = 14;
						break;
					}
					goto IL_1959;
				case 122:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eCameraTemplateType = (ECameraTemplateType)(0);
					cameraPosType = (ECameraTargetType)(0);
					flag2 = (byte)(0) != 0;
					num3 = 0;
					flag3 = (byte)(0) != 0;
					num9 = 1913848805;
					flag9 = (byte)(0) != 0;
					num10 = 1913848805;
					flag4 = (byte)(0) != 0;
					vector3 = default;
					flag8 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					vector = default;
					flag10 = (byte)(0) != 0;
					num5 = 1913848805;
					flag5 = (byte)(0) != 0;
					vector2 = default;
					flag6 = (byte)(0) != 0;
					num8 = 1913848805;
					flag7 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					softZoneWidth = 1913848805;
					flag11 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 1913848805;
					num6 = 1913848805;
					flag12 = (byte)(0) != 0;
					style = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0));
					num4 = 1913848805;
					flag = (byte)(0) != 0;
					goto IL_1d68;
				case 170:
					if (5 <= b)
					{
						num = 82;
						break;
					}
					goto IL_20ce;
				case 113:
					value.bChangeMinAngle = flag9;
					goto IL_1273;
				case 40:
					value.screenX = num8;
					goto IL_0aee;
				case 36:
					value.bChangeDamping = flag8;
					goto IL_051e;
				case 54:
					value.minAngle = num10;
					goto IL_0d5a;
				case 8:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 127;
						break;
					}
					goto IL_0e40;
				case 132:
					value.damping = vector;
					goto IL_1d99;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					if (b != 8)
					{
						num = 43;
						break;
					}
					goto IL_04a0;
				case 174:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 23)
					{
						num = 144;
						break;
					}
					goto IL_04a0;
				case 86:
					isUserDisabled = value._isUserDisabled;
					eCameraTemplateType = value.Type;
					cameraPosType = value.CameraPosType;
					flag2 = value.bLockPriority;
					num3 = value.priority;
					flag3 = value.bChangeMinLen;
					num9 = value.minLen;
					flag9 = value.bChangeMinAngle;
					num10 = value.minAngle;
					flag4 = value.bChangeFollowOffset;
					vector3 = value.followOffset;
					flag8 = value.bChangeDamping;
					vector = value.damping;
					flag10 = value.bChangeDutch;
					num5 = value.dutch;
					flag5 = value.bChangeTrackObjOffset;
					vector2 = value.trackObjOffset;
					flag6 = value.bChangeScreenX;
					num8 = value.screenX;
					flag7 = value.bChangeSoftZoneWidth;
					softZoneWidth = value.SoftZoneWidth;
					flag11 = value.bChangeFOV;
					num2 = value.fovMin;
					num6 = value.fovMax;
					flag12 = value.bChangeBlend;
					style = value.blendStyle;
					num4 = value.blendTime;
					flag = value.bForceExitAnimCam;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTargetType>(out *(ECameraTargetType*)((UIntPtr)(&cameraPosType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&softZoneWidth)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag11)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag12)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_074b;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 23)
					{
						num = 120;
						break;
					}
					goto IL_04a0;
				case 69:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06b2;
				case 121:
					if (8 <= b)
					{
						num = 113;
						break;
					}
					goto IL_1273;
				case 91:
					if (17 <= b)
					{
						num = 152;
						break;
					}
					goto IL_1525;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					if (b != 2)
					{
						num = 95;
						break;
					}
					goto IL_04a0;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag8)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 56;
						break;
					}
					goto IL_04a0;
				case 164:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 28;
					goto IL_04a0;
				case 135:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 13)
					{
						num = 138;
						break;
					}
					goto IL_04a0;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 67;
						break;
					}
					goto IL_04a0;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 26)
					{
						num = 61;
						break;
					}
					goto IL_04a0;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 140;
						break;
					}
					goto IL_04a0;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 19)
					{
						num = 63;
						break;
					}
					goto IL_04a0;
				case 6:
					if (2 <= b)
					{
						num = 180;
						break;
					}
					goto IL_062d;
				case 90:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_051e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 110;
						break;
					}
					goto IL_04a0;
				case 77:
					value.bChangeTrackObjOffset = flag5;
					goto IL_1225;
				case 159:
					value.followOffset = vector3;
					goto IL_203f;
				case 14:
					value.bChangeFollowOffset = flag4;
					goto IL_1959;
				case 172:
					value.blendTime = num4;
					goto IL_12cd;
				case 155:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraTemplateType>(out *(ECameraTemplateType*)((UIntPtr)(&eCameraTemplateType)));
					if (b != 2)
					{
						num = 166;
						break;
					}
					goto IL_04a0;
				case 184:
					if (19 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0aee;
				case 139:
					value.followOffset = vector3;
					goto IL_065f;
				case 152:
					value.trackObjOffset = vector2;
					goto IL_1525;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector)));
					if (b != 13)
					{
						num = 129;
						break;
					}
					goto IL_04a0;
				case 28:
					value.bChangeMinLen = flag3;
					goto IL_06b2;
				case 157:
					if (18 <= b)
					{
						num = 55;
						break;
					}
					goto IL_2070;
				case 24:
					value.bLockPriority = flag2;
					goto IL_0543;
				case 179:
					if (20 <= b)
					{
						num = 33;
						break;
					}
					goto IL_1e64;
				case 76:
					if ((25) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0647;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 164;
						break;
					}
					goto IL_04a0;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_04a0;
				case 35:
					value.fovMin = num2;
					goto IL_2064;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchCameraTemplate)).OnAfterDeserialize();
						return;
					}
					IL_0a2a:
					num = 136;
					break;
					IL_1201:
					num = 37;
					break;
					IL_154e:
					num = 156;
					break;
					IL_120d:
					num = 115;
					break;
					IL_203f:
					num = 90;
					break;
					IL_1525:
					num = 126;
					break;
					IL_06b2:
					num = 150;
					break;
					IL_0494:
					num = 76;
					break;
					IL_051e:
					num = 83;
					break;
					IL_0aee:
					num = 179;
					break;
					IL_1273:
					num = 10;
					break;
					IL_1e64:
					num = 160;
					break;
					IL_1959:
					num = 165;
					break;
					IL_057f:
					num = 85;
					break;
					IL_1f63:
					num = 173;
					break;
					IL_1a14:
					num = 58;
					break;
					IL_20ce:
					num = 73;
					break;
					IL_0543:
					num = 41;
					break;
					IL_146d:
					num = 99;
					break;
					IL_0fab:
					num = 48;
					break;
					IL_1919:
					num = 100;
					break;
					IL_0d5a:
					num = 12;
					break;
					IL_0c6a:
					num = 121;
					break;
					IL_062d:
					num = 47;
					break;
					IL_1225:
					num = 72;
					break;
					IL_0cd5:
					num = 38;
					break;
					IL_2070:
					num = 184;
					break;
					IL_065f:
					num = 60;
					break;
					IL_06a6:
					num = 1;
					break;
					IL_20da:
					num = 49;
					break;
					IL_1fb2:
					num = 142;
					break;
					IL_04a0:
					num = 96;
					break;
					IL_0b60:
					num = 151;
					break;
					IL_1415:
					num = 75;
					break;
					IL_038a:
					num = 119;
					break;
					IL_0e40:
					num = 74;
					break;
					IL_1f06:
					num = 6;
					break;
					IL_05fe:
					num = 8;
					break;
					IL_0647:
					num = 141;
					break;
					IL_074b:
					num = 124;
					break;
					IL_1fca:
					num = 2;
					break;
					IL_1fa6:
					num = 130;
					break;
					IL_1d99:
					num = 16;
					break;
					IL_0d72:
					num = 13;
					break;
					IL_0303:
					num = 112;
					break;
					IL_031f:
					num = 157;
					break;
					IL_03c7:
					num = 158;
					break;
					IL_1d24:
					num = 69;
					break;
					IL_1d68:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 123);
						break;
					}
					goto IL_04a0;
					IL_20b6:
					num = 153;
					break;
					IL_0431:
					num = 11;
					break;
					IL_1005:
					num = 91;
					break;
					IL_161a:
					num = 108;
					break;
					IL_2064:
					num = 102;
					break;
					IL_12cd:
					num = 111;
					break;
					IL_13cb:
					num = 167;
					break;
					IL_12ef:
					num = 170;
					break;
					IL_1e93:
					num = 21;
					break;
					IL_0afa:
					num = 147;
					break;
				}
			}
		}
	}
}
