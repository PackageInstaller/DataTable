namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("判断当日日程节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckScheduleIDNode : TriggerNode, IMemoryPackable<CheckScheduleIDNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CheckScheduleIDNodeFormatter : MemoryPackFormatter<CheckScheduleIDNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckScheduleIDNode value)
			{
				CheckScheduleIDNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckScheduleIDNode value)
			{
				CheckScheduleIDNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput TrueOutput;

		[NonSerialized]
		public FlowOutput FalseOutput;

		[fsSerializeAs("scheduleIDs")]
		[MemoryPackOrder(1)]
		[ListInspectorOption(true, true, false)]
		public List<int> ScheduleIDs = new List<int>();

		static CheckScheduleIDNode()
		{
			CheckScheduleIDNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_900_default;
			__obf_state_900_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_900_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0077;
			__obf_state_900_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_900_4;
				}
				return;
			__obf_state_900_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckScheduleIDNode>)(new CheckScheduleIDNodeFormatter()));
				goto IL_00c2;
			__obf_state_900_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckScheduleIDNode[]>)(new ArrayFormatter<CheckScheduleIDNode>()));
				goto IL_0090;
			__obf_state_900_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_900_1;
				}
				goto IL_0077;
			__obf_state_900_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckScheduleIDNode[]>())
				{
					goto __obf_state_900_5;
				}
				goto IL_0090;
			__obf_state_900_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CheckScheduleIDNode>())
					{
						goto __obf_state_900_6;
					}
					goto IL_00c2;
				}
			IL_0077:
				goto __obf_state_900_0;
			IL_0090:
				goto __obf_state_900_3;
			IL_00c2:
				goto __obf_state_900_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckScheduleIDNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.ScheduleIDs);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckScheduleIDNode? value)
		{
			int num = 58;
			byte b = default;
			byte b2 = default;
			int iD = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string grouptag = default;
			string text2 = default;
			List<int> scheduleIDs = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04f9;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckScheduleIDNode)), ((b2)), ((b)));
					return;
				case 41:
					value._ID = iD;
					goto IL_0545;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0712;
				case 44:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_07d1;
				case 52:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_073a;
				case 13:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0413;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_04c4;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0712;
				case 45:
					value._UID = uID;
					goto IL_07d1;
				case 55:
					value._grouptag = grouptag;
					goto IL_0133;
				case 6:
					value._UID = uID;
					goto IL_0469;
				case 16:
					num = ((value != null) ? 4 : 42);
					break;
				case 46:
					value._ID = iD;
					goto IL_06ea;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0712;
				case 25:
					if (value != null)
					{
						goto IL_0287;
					}
					goto IL_084d;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0712;
				case 40:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scheduleIDs = value.ScheduleIDs;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIDs)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0287;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0712;
				case 14:
					value._tag = text2;
					goto IL_0539;
				case 32:
					num = ((b > b2) ? 19 : 16);
					break;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scheduleIDs = value.ScheduleIDs;
					num2 = value.nodeIndex;
					goto IL_0231;
				case 23:
					value.nodeIndex = num2;
					return;
				case 54:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_023c;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0712;
				case 0:
					value._tag = text2;
					goto IL_0225;
				case 2:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0133;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0712;
				case 8:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0225;
				case 11:
					value._grouptag = grouptag;
					goto IL_049f;
				case 36:
					value._name = text;
					goto IL_023c;
				case 27:
					value = new CheckScheduleIDNode();
					num = ((!MemoryPackSerializer.release) ? 22 : 44);
					break;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					scheduleIDs = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_084d;
				case 7:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScheduleIDs = scheduleIDs;
					value.nodeIndex = num2;
					return;
				case 43:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_04c4;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_0859;
				case 31:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0859;
				case 12:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 21:
					value.nodeIndex = num2;
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 48;
						break;
					}
					goto IL_0712;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_0712;
				case 3:
					value.ScheduleIDs = scheduleIDs;
					goto IL_04f9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 60;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 49;
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIDs)));
					if (b != 7)
					{
						num = 37;
						break;
					}
					goto IL_0712;
				case 47:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_049f;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_0712;
				case 30:
					num = ((value != null) ? 35 : 24);
					break;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0712;
				case 1:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_06ea;
				case 61:
					value.ScheduleIDs = scheduleIDs;
					goto IL_073a;
				case 56:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0539;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIDs)));
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_0712;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0469;
				case 49:
					b2 = (byte)num3;
					num = ((b != b2) ? 32 : 30);
					break;
				case 38:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0545;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0712;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0712;
				case 57:
					value._name = text;
					goto IL_0413;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0712;
				case 42:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					scheduleIDs = null;
					num2 = 0;
					goto IL_0231;
				case 60:
					{
						value = null;
						return;
					}
					IL_073a:
					num = 40;
					break;
					IL_0539:
					num = 1;
					break;
					IL_04f9:
					num = 12;
					break;
					IL_07d1:
					num = 54;
					break;
					IL_0287:
					num = 7;
					break;
					IL_084d:
					num = 27;
					break;
					IL_06ea:
					num = 31;
					break;
					IL_0712:
					num = 25;
					break;
					IL_0469:
					num = 13;
					break;
					IL_0859:
					num = 33;
					break;
					IL_0133:
					num = 8;
					break;
					IL_049f:
					num = 56;
					break;
					IL_0545:
					num = 43;
					break;
					IL_0225:
					num = 38;
					break;
					IL_04c4:
					num = 52;
					break;
					IL_023c:
					num = 47;
					break;
					IL_0231:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 53);
						break;
					}
					goto IL_0712;
					IL_0413:
					num = 2;
					break;
				}
			}
		}
	}
}
