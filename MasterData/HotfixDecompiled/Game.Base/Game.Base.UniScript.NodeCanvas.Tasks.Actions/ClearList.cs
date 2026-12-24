namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class ClearList : ActionTask, IMemoryPackable<ClearList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ClearListFormatter : MemoryPackFormatter<ClearList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearList value)
			{
				ClearList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ClearList value)
			{
				ClearList.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ClearList?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<IList> targetList;

		protected override string info => ZString.Format((string)("Clear List {0}"), (BBParameter<IList>)(targetList));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 1;
			goto IL_0008;
			IL_0008:
			IList list = default;
			while (true)
			{
				IList list2;
				switch (num)
				{
				case 2:
					list2 = list;
					TraceRt.WS((321397701));
					goto IL_007f;
				case 1:
					list2 = ((BBParameter<IList>)(targetList)).value;
					if (TraceRt.On)
					{
						list = list2;
						num = 2;
						continue;
					}
					goto IL_007f;
				case 3:
					{
						list.Clear();
						((ActionTask)(this)).EndAction((((byte)(1))) != 0);
						return;
					}
					IL_007f:
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((355851229));
			goto IL_0065;
		}

		static ClearList()
		{
			ClearList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_34_default;
			__obf_state_34_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ClearList[]>())
				{
					goto __obf_state_34_0;
				}
				return;
			__obf_state_34_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearList[]>)(new ArrayFormatter<ClearList>()));
				return;
			__obf_state_34_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearList>)(new ClearListFormatter()));
				goto IL_001e;
			__obf_state_34_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ClearList>())
					{
						goto __obf_state_34_2;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_34_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ClearList? value)
		{
			int num = 6;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			ClearList clearList = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num = ((value == null) ? 0 : 24);
					break;
				case 3:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_020a;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0103;
				case 9:
					if (value != null)
					{
						goto IL_0259;
					}
					goto IL_0264;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0103;
				case 22:
					return;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0188;
				case 23:
					value = null;
					goto IL_0103;
				case 16:
					num = ((b > b2) ? 17 : 4);
					break;
				case 13:
					isUserDisabled = value._isUserDisabled;
					goto IL_020a;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 16 : 5);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0103;
				case 24:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0259;
				case 18:
					value = new ClearList();
					num = (MemoryPackSerializer.release ? 11 : 12);
					break;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0188;
				case 14:
				{
					ClearList? obj = value;
					if (obj == null)
					{
						clearList = obj;
						num = 22;
					}
					else
					{
						clearList = obj;
						num = 21;
					}
					break;
				}
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0103;
				case 4:
					num = ((value != null) ? 13 : 3);
					break;
				case 20:
					num2 = 1;
					goto IL_033f;
				case 7:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_033f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 7);
					}
					else
					{
						num = 23;
					}
					break;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ClearList)), ((b2)), ((b)));
					goto IL_0103;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0264;
				case 11:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0103;
				case 21:
					{
						((Task)(clearList)).OnAfterDeserialize();
						return;
					}
					IL_0188:
					num = 9;
					break;
					IL_033f:
					num3 = num2;
					num = 15;
					break;
					IL_0259:
					num = 8;
					break;
					IL_0264:
					num = 18;
					break;
					IL_0103:
					num = 14;
					break;
					IL_020a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 2);
						break;
					}
					goto IL_0188;
				}
			}
		}
	}
}
