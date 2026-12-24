namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("获取角色日程数据节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CharacterScheduleDataNode : AGlobalScriptBase, IMemoryPackable<CharacterScheduleDataNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterScheduleDataNodeFormatter : MemoryPackFormatter<CharacterScheduleDataNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterScheduleDataNode value)
			{
				CharacterScheduleDataNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterScheduleDataNode value)
			{
				CharacterScheduleDataNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("BeginDate")]
		[Game.Base.UniScript.CanvasCore.Design.Name("开始日期", 0)]
		[MemoryPackOrder(1)]
		public int BeginDate;

		[fsSerializeAs("EndDate")]
		[Game.Base.UniScript.CanvasCore.Design.Name("结束日期", 0)]
		[MemoryPackOrder(2)]
		public int EndDate;

		[fsSerializeAs("Position")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队伍站位", 0)]
		[MemoryPackOrder(3)]
		[HideInInspector]
		public Position Position = (Position)(4);

		[fsSerializeAs("CharacterIP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色名称", 0)]
		[MemoryPackOrder(4)]
		[HideInInspector]
		public IPCharacterEnum CharacterIP;

		[fsSerializeAs("ScheduleType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("行程大类", 0)]
		[MemoryPackOrder(5)]
		[HideInInspector]
		public ECharacterScheduleType ScheduleType = (ECharacterScheduleType)(1);

		[fsSerializeAs("ScheduleChildType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("行程小类", 0)]
		[MemoryPackOrder(6)]
		[HideInInspector]
		public int ScheduleChildType;

		[HideInInspector]
		public ETrainingType TrainingType;

		[HideInInspector]
		public ELiveType LiveType;

		private void RestoreEnumFromInt()
		{
			int num = 0;
			ECharacterScheduleType scheduleType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					TrainingType = (ETrainingType)ScheduleChildType;
					return;
				case 2:
					if (Enum.IsDefined(typeof(ELiveType), ScheduleChildType))
					{
						num = 4;
						break;
					}
					return;
				case 5:
					if (scheduleType != (ECharacterScheduleType)(4))
					{
						return;
					}
					num = 3;
					break;
				default:
					scheduleType = ScheduleType;
					num = ((scheduleType != (ECharacterScheduleType)2) ? 5 : 2);
					break;
				case 3:
					if (Enum.IsDefined(typeof(ETrainingType), ScheduleChildType))
					{
						num = 1;
						break;
					}
					return;
				case 4:
					LiveType = (ELiveType)ScheduleChildType;
					return;
				}
			}
		}

		static CharacterScheduleDataNode()
		{
			CharacterScheduleDataNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_928_default;
			__obf_state_928_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterScheduleDataNode[]>)(new ArrayFormatter<CharacterScheduleDataNode>()));
				goto IL_00a5;
			__obf_state_928_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterScheduleDataNode>)(new CharacterScheduleDataNodeFormatter()));
				goto IL_00e8;
			__obf_state_928_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterScheduleDataNode>())
				{
					goto __obf_state_928_10;
				}
				goto IL_00e8;
			__obf_state_928_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECharacterScheduleType>)(new UnmanagedFormatter<ECharacterScheduleType>()));
				return;
			__obf_state_928_6:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_928_9;
				}
				goto IL_011a;
			__obf_state_928_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ECharacterScheduleType>())
				{
					goto __obf_state_928_11;
				}
				return;
			__obf_state_928_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Position>())
				{
					goto __obf_state_928_1;
				}
				goto IL_00f3;
			__obf_state_928_7:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterScheduleDataNode[]>())
				{
					goto __obf_state_928_0;
				}
				goto IL_00a5;
			__obf_state_928_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_928_8;
				}
				goto IL_0141;
			__obf_state_928_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Position>)(new UnmanagedFormatter<Position>()));
				goto IL_00f3;
			__obf_state_928_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_011a;
			__obf_state_928_8:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0141;
				}
			IL_0141:
				goto __obf_state_928_2;
			IL_00a5:
				goto __obf_state_928_3;
			IL_00f3:
				goto __obf_state_928_6;
			IL_00e8:
				goto __obf_state_928_7;
			IL_011a:
				goto __obf_state_928_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterScheduleDataNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.BeginDate, in value.EndDate, in value.Position, in value.CharacterIP, in value.ScheduleType, in value.ScheduleChildType, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterScheduleDataNode? value)
		{
			int num = 40;
			byte b = default;
			int num2 = default;
			int beginDate = default;
			Dictionary<string, object> inputPortValues = default;
			IPCharacterEnum characterIP = default;
			int iD = default;
			int endDate = default;
			Position position = default;
			ECharacterScheduleType scheduleType = default;
			int scheduleChildType = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0a0c;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 13)
					{
					}
					goto IL_0f8a;
				case 18:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0b73;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&beginDate)));
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0f8a;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 13;
					goto IL_0f8a;
				case 89:
					value._inputPortValues = inputPortValues;
					goto IL_0c25;
				case 8:
					value.CharacterIP = characterIP;
					goto IL_0325;
				case 67:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05f6;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, Position, IPCharacterEnum, ECharacterScheduleType, int, int>(out *(int*)((UIntPtr)(&beginDate)), out *(int*)((UIntPtr)(&endDate)), out *(Position*)((UIntPtr)(&position)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(ECharacterScheduleType*)((UIntPtr)(&scheduleType)), out *(int*)((UIntPtr)(&scheduleChildType)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0ab4;
				case 43:
					num = ((value != null) ? 23 : 85);
					break;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0f8a;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_09ac;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0f8a;
				case 48:
					value._grouptag = grouptag;
					goto IL_05f6;
				case 47:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0bee;
				case 5:
					b2 = (byte)num3;
					num = ((b == b2) ? 49 : 30);
					break;
				case 82:
					value._name = text;
					goto IL_09ea;
				case 10:
					if (2 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0331;
				case 80:
					value.BeginDate = beginDate;
					goto IL_0dca;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.BeginDate = beginDate;
					value.EndDate = endDate;
					value.Position = position;
					value.CharacterIP = characterIP;
					value.ScheduleType = scheduleType;
					value.ScheduleChildType = scheduleChildType;
					value.nodeIndex = num2;
					return;
				case 68:
					if (10 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0325;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&beginDate)));
					if (b != 7)
					{
						num = 76;
						break;
					}
					goto IL_0f8a;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0f8a;
				case 9:
					value.Position = position;
					goto IL_0288;
				case 49:
					num = ((value == null) ? 24 : 74);
					break;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 10)
					{
						num = 7;
						break;
					}
					goto IL_0f8a;
				case 27:
					if (13 <= b)
					{
						num = 87;
						break;
					}
					return;
				case 17:
					if ((12) <= b)
					{
						num = 70;
						break;
					}
					goto IL_0cce;
				case 71:
					value._grouptag = grouptag;
					goto IL_0802;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scheduleChildType)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 83;
						break;
					}
					goto IL_0f8a;
				case 12:
					value._UID = uID;
					goto IL_0429;
				case 0:
					value.Position = position;
					goto IL_02a4;
				case 60:
					value._ID = iD;
					goto IL_0bee;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 79;
						break;
					}
					goto IL_0f8a;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endDate)));
					if (b != 8)
					{
						num = 51;
						break;
					}
					goto IL_0f8a;
				case 57:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterScheduleDataNode)), ((b2)), ((b)));
					return;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					beginDate = value.BeginDate;
					endDate = value.EndDate;
					position = value.Position;
					characterIP = value.CharacterIP;
					scheduleType = value.ScheduleType;
					scheduleChildType = value.ScheduleChildType;
					num2 = value.nodeIndex;
					goto IL_0d06;
				case 88:
					if (10 <= b)
					{
						num = 1;
						break;
					}
					goto IL_022e;
				case 4:
					if (6 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0c25;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scheduleChildType)));
					if (b != (12))
					{
						num = 22;
						break;
					}
					goto IL_0f8a;
				case 20:
					if (3 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0802;
				case 78:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03f4;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterScheduleType>(out *(ECharacterScheduleType*)((UIntPtr)(&scheduleType)));
					if (b != 11)
					{
						num = 34;
						break;
					}
					goto IL_0f8a;
				case 30:
					num = ((b > b2) ? 57 : 43);
					break;
				case 11:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0487;
				case 66:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 64;
						break;
					}
					goto IL_0f8a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0f8a;
				case 90:
					if (7 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0dca;
				case 28:
					if (11 <= b)
					{
						num = 73;
						break;
					}
					goto IL_05ea;
				case 54:
					if (value != null)
					{
						goto IL_0a18;
					}
					goto IL_0ab4;
				case 84:
					value._name = text;
					goto IL_0331;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0f8a;
				case 32:
					value.ScheduleChildType = scheduleChildType;
					goto IL_05ce;
				case 75:
					if ((12) <= b)
					{
						num = 32;
						break;
					}
					goto IL_05ce;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 13 : 13);
						num = 5;
					}
					else
					{
						num = 45;
					}
					break;
				case 41:
					if (13 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 35:
					value._tag = text2;
					goto IL_0487;
				case 61:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0462;
				case 77:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0f8a;
				case 62:
					if (2 <= b)
					{
						num = 82;
						break;
					}
					goto IL_09ea;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endDate)));
					if (b != 8)
					{
						num = 58;
						break;
					}
					goto IL_0f8a;
				case 3:
					value.BeginDate = beginDate;
					goto IL_03f4;
				case 16:
					value.EndDate = endDate;
					goto IL_0462;
				case 45:
					value = null;
					return;
				case 72:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06fc;
				case 53:
					value = new CharacterScheduleDataNode();
					num = (MemoryPackSerializer.release ? 52 : 2);
					break;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 66;
						break;
					}
					goto IL_0f8a;
				case 86:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0675;
				case 81:
					if (9 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0288;
				case 59:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_09ac;
				case 13:
					value._tag = text2;
					goto IL_0675;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0f8a;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 10)
					{
						num = 63;
						break;
					}
					goto IL_0f8a;
				case 87:
					value.nodeIndex = num2;
					return;
				case 14:
					value.EndDate = endDate;
					goto IL_06fc;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0f8a;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 77;
						break;
					}
					goto IL_0f8a;
				case 52:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0429;
				case 85:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					beginDate = 0;
					endDate = 0;
					position = (Position)(0);
					characterIP = (IPCharacterEnum)(0);
					scheduleType = (ECharacterScheduleType)(0);
					scheduleChildType = 0;
					num2 = 0;
					goto IL_0d06;
				case 26:
					value.nodeIndex = num2;
					return;
				case 69:
					value.ScheduleType = scheduleType;
					goto IL_0b73;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterScheduleType>(out *(ECharacterScheduleType*)((UIntPtr)(&scheduleType)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 44;
						break;
					}
					goto IL_0f8a;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 65;
						break;
					}
					goto IL_0f8a;
				case 74:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					beginDate = value.BeginDate;
					endDate = value.EndDate;
					position = value.Position;
					characterIP = value.CharacterIP;
					scheduleType = value.ScheduleType;
					scheduleChildType = value.ScheduleChildType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&beginDate)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endDate)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Position>(out *(Position*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECharacterScheduleType>(out *(ECharacterScheduleType*)((UIntPtr)(&scheduleType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scheduleChildType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a18;
				case 91:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0f70;
				case 73:
					value.ScheduleType = scheduleType;
					goto IL_05ea;
				case 42:
					value._UID = uID;
					goto IL_0a0c;
				case 1:
					value.CharacterIP = characterIP;
					goto IL_022e;
				case 56:
					if (9 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02a4;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0f8a;
				case 50:
					value._ID = iD;
					goto IL_0f70;
				case 70:
					{
						value.ScheduleChildType = scheduleChildType;
						goto IL_0cce;
					}
					IL_0429:
					num = 62;
					break;
					IL_0f70:
					num = 4;
					break;
					IL_0802:
					num = 11;
					break;
					IL_0cce:
					num = 27;
					break;
					IL_0ab4:
					num = 53;
					break;
					IL_0675:
					num = 47;
					break;
					IL_0f8a:
					num = 54;
					break;
					IL_05f6:
					num = 86;
					break;
					IL_06fc:
					num = 56;
					break;
					IL_0288:
					num = 88;
					break;
					IL_0462:
					num = 81;
					break;
					IL_0325:
					num = 18;
					break;
					IL_0dca:
					num = 61;
					break;
					IL_05ce:
					num = 41;
					break;
					IL_0c25:
					num = 90;
					break;
					IL_0a18:
					num = 38;
					break;
					IL_0331:
					num = 67;
					break;
					IL_05ea:
					num = 75;
					break;
					IL_09ea:
					num = 20;
					break;
					IL_0487:
					num = 91;
					break;
					IL_0bee:
					num = 59;
					break;
					IL_03f4:
					num = 72;
					break;
					IL_022e:
					num = 28;
					break;
					IL_0d06:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 19);
						break;
					}
					goto IL_0f8a;
					IL_09ac:
					num = 78;
					break;
					IL_0a0c:
					num = 10;
					break;
					IL_0b73:
					num = 17;
					break;
					IL_02a4:
					num = 68;
					break;
				}
			}
		}
	}
}
