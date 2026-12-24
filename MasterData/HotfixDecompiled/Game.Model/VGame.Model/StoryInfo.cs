namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class StoryInfo : IMemoryPackable<StoryInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class StoryInfoFormatter : MemoryPackFormatter<StoryInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryInfo value)
			{
				StoryInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryInfo value)
			{
				StoryInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int id;

		[fsSerializeAs("desc")]
		[MemoryPackOrder(1)]
		public string desc;

		[fsHideInInspector]
		[fsSerializeAs("groups")]
		[MemoryPackOrder(2)]
		public List<TriggerGroupInfo> triggerGroups;

		[fsHideInInspector]
		[fsSerializeAs("bb")]
		[MemoryPackOrder(3)]
		public BlackboardSource localBlackboard = new BlackboardSource();

		[fsHideInInspector]
		[fsSerializeAs("currentGroupId")]
		[DevOnly]
		[MemoryPackOrder(4)]
		public int currentGroupId;

		[fsHideInInspector]
		[fsSerializeAs("currentGraphId")]
		[DevOnly]
		[MemoryPackOrder(5)]
		public int currentGraphId;

		[fsHideInInspector]
		[fsSerializeAs("storytype")]
		[MemoryPackOrder(6)]
		public EStorytype storytype;

		[fsIgnore]
		[MemoryPackIgnore]
		public int dirty;

		[fsIgnore]
		[MemoryPackIgnore]
		[fsHideInInspector]
		public int pendingCategoryId = -1;

		public TriggerGroupInfo GetTriggerGroupInfo(int index)
		{
						goto __obf_state_1202_default;
			__obf_state_1202_0:
				if (index < triggerGroups.Count)
				{
					goto __obf_state_1202_2;
				}
				goto IL_0042;
			__obf_state_1202_default:
				if (triggerGroups != null)
				{
					goto __obf_state_1202_0;
				}
				goto IL_0042;
			__obf_state_1202_2:
				{
					return triggerGroups[index];
				}
			IL_0042:
				return null;


		}

		static StoryInfo()
		{
			StoryInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1203_default;
			__obf_state_1203_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TriggerGroupInfo>>)(new ListFormatter<TriggerGroupInfo>()));
				goto IL_0084;
			__obf_state_1203_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<TriggerGroupInfo>>())
				{
					goto __obf_state_1203_5;
				}
				goto IL_0084;
			__obf_state_1203_1:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryInfo[]>())
				{
					goto __obf_state_1203_2;
				}
				goto IL_00a0;
			__obf_state_1203_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryInfo>())
				{
					goto __obf_state_1203_0;
				}
				goto IL_00b6;
			__obf_state_1203_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryInfo[]>)(new ArrayFormatter<StoryInfo>()));
				goto IL_00a0;
			__obf_state_1203_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryInfo>)(new StoryInfoFormatter()));
				goto IL_00b6;
			__obf_state_1203_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EStorytype>)(new UnmanagedFormatter<EStorytype>()));
				return;
			__obf_state_1203_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<EStorytype>())
					{
						goto __obf_state_1203_4;
					}
					return;
				}
			IL_0084:
				goto __obf_state_1203_6;
			IL_00b6:
				goto __obf_state_1203_1;
			IL_00a0:
				goto __obf_state_1203_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id);
			writer.WriteString(value.desc);
			ListFormatter.SerializePackable(ref writer, value.triggerGroups);
			writer.WritePackable(in value.localBlackboard);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.currentGroupId);
			}
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value.currentGraphId);
			}
			writer.WriteUnmanaged(in value.storytype);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryInfo? value)
		{
			int num = 1;
			BlackboardSource blackboardSource = default;
			byte b = default;
			EStorytype eStorytype = default;
			int num3 = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			string text = default;
			List<TriggerGroupInfo> list = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					if (b == 4)
					{
						goto IL_0271;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 27;
						break;
					}
					goto IL_0a71;
				case 3:
					value.storytype = eStorytype;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 54;
						break;
					}
					goto IL_0271;
				case 68:
					value.id = num3;
					goto IL_03ed;
				case 49:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_033e;
				case 26:
					value.currentGroupId = num2;
					goto IL_0253;
				case 40:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_0b04;
				case 65:
					num = ((b <= b2) ? 34 : 63);
					break;
				case 30:
					num4 = 0;
					goto IL_02eb;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_0271;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0271;
				case 37:
					value.triggerGroups = list;
					goto IL_01e9;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_07fd;
				case 42:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 63:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(StoryInfo)), ((b2)), ((b)));
					return;
				case 52:
					value.id = num3;
					goto IL_0316;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0abb;
				case 36:
					eStorytype = value.storytype;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGroupInfo?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BlackboardSource?*)((UIntPtr)(&blackboardSource)));
					if (!MemoryPackSerializer.release)
					{
						num = 41;
						break;
					}
					goto IL_0b66;
				case 62:
					num = ((value != null) ? 47 : 6);
					break;
				case 28:
					value.id = num3;
					value.desc = text;
					value.triggerGroups = list;
					value.localBlackboard = blackboardSource;
					if (MemoryPackSerializer.release)
					{
						num = 26;
						break;
					}
					goto IL_0253;
				case 33:
					num2 = 0;
					goto IL_060a;
				case 47:
					num3 = value.id;
					text = value.desc;
					list = value.triggerGroups;
					blackboardSource = value.localBlackboard;
					num = (MemoryPackSerializer.release ? 31 : 33);
					break;
				case 70:
					value.currentGroupId = num2;
					goto IL_0809;
				case 8:
					if (7 <= b)
					{
						num = 64;
						break;
					}
					return;
				case 31:
					num2 = value.currentGroupId;
					goto IL_060a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_0271;
				case 7:
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGroupInfo?>?*)((UIntPtr)(&list)));
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0271;
				case 50:
					if (5 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0809;
				case 51:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0b10;
				case 24:
					eStorytype = value.storytype;
					goto IL_0a22;
				case 48:
					value.currentGraphId = num4;
					goto IL_033e;
				case 15:
					value = new StoryInfo();
					num = (MemoryPackSerializer.release ? 58 : 72);
					break;
				case 21:
					value.desc = text;
					goto IL_0b1c;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ListFormatter.DeserializePackable<TriggerGroupInfo>(ref reader);
					blackboardSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<BlackboardSource>();
					num = ((!MemoryPackSerializer.release) ? 59 : 46);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_0332;
				case 35:
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0271;
				case 5:
					num3 = 0;
					text = null;
					list = null;
					blackboardSource = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					eStorytype = (EStorytype)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a22;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStorytype>(out *(EStorytype*)((UIntPtr)(&eStorytype)));
					if (b != 7)
					{
					}
					goto IL_0271;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0a71;
				case 67:
					num4 = value.currentGraphId;
					goto IL_04f5;
				case 0:
					b2 = (byte)num5;
					num = ((b != b2) ? 65 : 62);
					break;
				case 20:
					num4 = 0;
					goto IL_04f5;
				case 64:
					value.storytype = eStorytype;
					return;
				case 29:
					num3 = value.id;
					text = value.desc;
					list = value.triggerGroups;
					blackboardSource = value.localBlackboard;
					num = (MemoryPackSerializer.release ? 13 : 53);
					break;
				case 4:
					value = null;
					return;
				case 53:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0627;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0271;
				case 56:
					value.triggerGroups = list;
					goto IL_0a16;
				case 2:
					value.desc = text;
					goto IL_04d1;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStorytype>(out *(EStorytype*)((UIntPtr)(&eStorytype)));
					goto IL_0166;
				case 43:
					if (value == null)
					{
						goto IL_0166;
					}
					goto IL_0aed;
				case 46:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_022b;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStorytype>(out *(EStorytype*)((UIntPtr)(&eStorytype)));
					_ = 5;
					goto IL_0271;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_03ed;
				case 17:
					num4 = value.currentGraphId;
					goto IL_02eb;
				case 69:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0b1c;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EStorytype>(out *(EStorytype*)((UIntPtr)(&eStorytype)));
					goto IL_0aed;
				case 60:
					if (b == 5)
					{
						goto IL_0271;
					}
					if (!MemoryPackSerializer.release)
					{
						num = 19;
						break;
					}
					goto IL_0332;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num5 = (MemoryPackSerializer.release ? 5 : 7);
						num = 0;
					}
					else
					{
						num = 4;
					}
					break;
				case 38:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0abb;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0b66;
				case 11:
					value.currentGraphId = num4;
					goto IL_0559;
				case 39:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_01e9;
				case 13:
					num2 = value.currentGroupId;
					goto IL_0627;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_022b;
				case 12:
					value.storytype = eStorytype;
					return;
				case 14:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a16;
				case 66:
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGroupInfo?>?*)((UIntPtr)(&list)));
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0271;
				case 61:
					value.localBlackboard = blackboardSource;
					goto IL_0b04;
				case 9:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04d1;
				case 72:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0316;
				case 55:
					value.localBlackboard = blackboardSource;
					goto IL_0b10;
				case 34:
					{
						num = ((value == null) ? 5 : 29);
						break;
					}
					IL_0809:
					num = 49;
					break;
					IL_060a:
					num = (MemoryPackSerializer.release ? 67 : 20);
					break;
					IL_0b04:
					num = 42;
					break;
					IL_0253:
					if (MemoryPackSerializer.release)
					{
						num = 11;
						break;
					}
					goto IL_0559;
					IL_0559:
					num = 3;
					break;
					IL_022b:
					num = (MemoryPackSerializer.release ? 38 : 71);
					break;
					IL_0b66:
					if (!MemoryPackSerializer.release)
					{
						num = 23;
						break;
					}
					goto IL_07fd;
					IL_0a71:
					num = 60;
					break;
					IL_0aed:
					num = 28;
					break;
					IL_0166:
					num = 15;
					break;
					IL_04d1:
					num = 14;
					break;
					IL_0a16:
					num = 51;
					break;
					IL_0627:
					num = ((!MemoryPackSerializer.release) ? 30 : 17);
					break;
					IL_0abb:
					num = 16;
					break;
					IL_0316:
					num = 9;
					break;
					IL_033e:
					num = 8;
					break;
					IL_04f5:
					num = 36;
					break;
					IL_0332:
					num = 35;
					break;
					IL_07fd:
					num = 32;
					break;
					IL_0b1c:
					num = 39;
					break;
					IL_01e9:
					num = 40;
					break;
					IL_0a22:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 57 : 10);
						break;
					}
					goto IL_0271;
					IL_03ed:
					num = 69;
					break;
					IL_0b10:
					num = 50;
					break;
					IL_02eb:
					num = 24;
					break;
					IL_0271:
					num = 43;
					break;
				}
			}
		}
	}
}
