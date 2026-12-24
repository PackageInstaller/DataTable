namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("日程条件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideScheduleCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideScheduleCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideScheduleCondNodeFormatter : MemoryPackFormatter<GuideScheduleCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScheduleCondNode value)
			{
				GuideScheduleCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideScheduleCondNode value)
			{
				GuideScheduleCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("日程ID列表(任一命中)", 0)]
		[fsSerializeAs("ScheduleIds")]
		[MemoryPackOrder(1)]
		public List<int> ScheduleIds = new List<int>();

		[Game.Base.UniScript.CanvasCore.Design.Name("阶段/状态列表(任一命中)", 0)]
		[fsSerializeAs("ScheduleStages")]
		[MemoryPackOrder(2)]
		public List<int> ScheduleStages = new List<int>();

		static GuideScheduleCondNode()
		{
			GuideScheduleCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1229_default;
			__obf_state_1229_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00d0;
			__obf_state_1229_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScheduleCondNode[]>)(new ArrayFormatter<GuideScheduleCondNode>()));
				goto IL_0098;
			__obf_state_1229_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScheduleCondNode[]>())
				{
					goto __obf_state_1229_3;
				}
				goto IL_0098;
			__obf_state_1229_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_1229_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScheduleCondNode>)(new GuideScheduleCondNodeFormatter()));
				goto IL_00f7;
			__obf_state_1229_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1229_2;
				}
				goto IL_00d0;
			__obf_state_1229_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScheduleCondNode>())
				{
					goto __obf_state_1229_1;
				}
				goto IL_00f7;
			__obf_state_1229_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_1229_7;
					}
					return;
				}
			IL_0098:
				goto __obf_state_1229_0;
			IL_00f7:
				goto __obf_state_1229_4;
			IL_00d0:
				goto __obf_state_1229_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScheduleCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.ScheduleIds);
			writer.WriteValue(in value.ScheduleStages);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideScheduleCondNode? value)
		{
			int num = 3;
			byte b = default;
			List<int> scheduleStages = default;
			byte b2 = default;
			int iD = default;
			List<int> scheduleIds = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0a70;
				case 62:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_02ce;
				case 27:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_042b;
				case 22:
					num = ((value != null) ? 47 : 19);
					break;
				case 0:
					value._tag = text2;
					goto IL_0220;
				case 54:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_04ff;
				case 53:
					value._grouptag = grouptag;
					goto IL_03c9;
				case 64:
					if (value == null)
					{
						goto IL_012f;
					}
					goto IL_050b;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleStages)));
					if (b != 8)
					{
						num = 14;
						break;
					}
					goto IL_0246;
				case 55:
					num = ((b > b2) ? 33 : 22);
					break;
				case 18:
					value._UID = uID;
					goto IL_0b14;
				case 37:
					value._ID = iD;
					goto IL_03e1;
				case 63:
					value._ID = iD;
					goto IL_08db;
				case 6:
					value = null;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIds)));
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_0246;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_0246;
				case 38:
					value.ScheduleIds = scheduleIds;
					goto IL_0a70;
				case 60:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 66);
					break;
				case 51:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_03c9;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0246;
				case 1:
					value._name = text;
					goto IL_02ce;
				case 46:
					value._grouptag = grouptag;
					goto IL_042b;
				case 66:
					num = ((value == null) ? 4 : 40);
					break;
				case 49:
					value._tag = text2;
					goto IL_02b8;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideScheduleCondNode)), ((b2)), ((b)));
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0246;
				case 8:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0a10;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					scheduleIds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					scheduleStages = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_012f;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0246;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0246;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					scheduleIds = null;
					scheduleStages = null;
					num2 = 0;
					goto IL_03be;
				case 56:
					value._UID = uID;
					goto IL_06e0;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0246;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIds)));
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_0246;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_05f3;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0246;
				case 48:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0534;
				case 44:
					value = new GuideScheduleCondNode();
					num = ((!MemoryPackSerializer.release) ? 28 : 24);
					break;
				case 50:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0198;
				case 31:
					value.ScheduleStages = scheduleStages;
					goto IL_0198;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0246;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_0246;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0246;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0246;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleStages)));
					if (b != 8)
					{
						num = 36;
						break;
					}
					goto IL_0246;
				case 61:
					value.nodeIndex = num2;
					return;
				case 26:
					if (9 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scheduleIds = value.ScheduleIds;
					scheduleStages = value.ScheduleStages;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleIds)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&scheduleStages)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_050b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
						num = 60;
					}
					else
					{
						num = 6;
					}
					break;
				case 43:
					if (6 <= b)
					{
						num = 65;
						break;
					}
					goto IL_026a;
				case 20:
					value._name = text;
					goto IL_0534;
				case 52:
					value.ScheduleStages = scheduleStages;
					goto IL_0a10;
				case 59:
					value.ScheduleIds = scheduleIds;
					goto IL_04ff;
				case 32:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScheduleIds = scheduleIds;
					value.ScheduleStages = scheduleStages;
					value.nodeIndex = num2;
					return;
				case 47:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scheduleIds = value.ScheduleIds;
					scheduleStages = value.ScheduleStages;
					num2 = value.nodeIndex;
					goto IL_03be;
				case 28:
					if ((1) <= b)
					{
						num = 56;
						break;
					}
					goto IL_06e0;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_0246;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0246;
				case 16:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05f3;
				case 67:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0220;
				case 65:
					value._inputPortValues = inputPortValues;
					goto IL_026a;
				case 24:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0b14;
				case 5:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_03e1;
				case 29:
					value.nodeIndex = num2;
					return;
				case 2:
					if (5 <= b)
					{
						num = 63;
						break;
					}
					goto IL_08db;
				case 42:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0246;
				case 11:
					{
						if (4 <= b)
						{
							num = 49;
							break;
						}
						goto IL_02b8;
					}
					IL_02b8:
					num = 5;
					break;
					IL_04ff:
					num = 8;
					break;
					IL_0220:
					num = 2;
					break;
					IL_026a:
					num = 15;
					break;
					IL_02ce:
					num = 27;
					break;
					IL_0a70:
					num = 50;
					break;
					IL_08db:
					num = 43;
					break;
					IL_03e1:
					num = 16;
					break;
					IL_0b14:
					num = 62;
					break;
					IL_0198:
					num = 26;
					break;
					IL_0534:
					num = 51;
					break;
					IL_05f3:
					num = 54;
					break;
					IL_042b:
					num = 11;
					break;
					IL_0246:
					num = 64;
					break;
					IL_06e0:
					num = 48;
					break;
					IL_03be:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 35);
						break;
					}
					goto IL_0246;
					IL_050b:
					num = 32;
					break;
					IL_012f:
					num = 44;
					break;
					IL_03c9:
					num = 67;
					break;
					IL_0a10:
					num = 42;
					break;
				}
			}
		}
	}
}
