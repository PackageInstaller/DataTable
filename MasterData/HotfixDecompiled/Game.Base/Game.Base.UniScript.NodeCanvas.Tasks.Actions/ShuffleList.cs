namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class ShuffleList : ActionTask, IMemoryPackable<ShuffleList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ShuffleListFormatter : MemoryPackFormatter<ShuffleList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShuffleList value)
			{
				ShuffleList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShuffleList value)
			{
				ShuffleList.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ShuffleList?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<IList> targetList;

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_00f3;
			IL_00f3:
			num = 4;
			goto IL_0009;
			IL_0009:
			IList list4 = default;
			int num5 = default;
			object obj4 = default;
			IList list3 = default;
			int num6 = default;
			IList list = default;
			int num2 = default;
			object obj = default;
			int num4 = default;
			object obj3 = default;
			while (true)
			{
				IList list2;
				int num3;
				object obj2;
				IList list5;
				int num7;
				object obj5;
				switch (num)
				{
				case 5:
					list2 = list4;
					num3 = num5;
					obj2 = obj4;
					TraceRt.WS((3087527));
					goto IL_0224;
				case 4:
					list3 = ((BBParameter<IList>)(targetList)).value;
					num6 = list3.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ab;
				case 1:
					num = ((num6 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 2);
					continue;
				case 8:
					list4[num5] = obj4;
					num6 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ab;
				case 7:
					list5 = list;
					num7 = num2;
					obj5 = obj;
					TraceRt.WS((366325674));
					goto IL_0200;
				case 3:
				{
					TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
					TraceRt.Rand((ExprUtility.Add((-1326756012), (1851281031))));
					num4 = (int)(long)(TSMath.Floor(((((TSRandom)(tSRandom)).NextFP()) * ((FP)(num6 + (1))))));
					obj3 = list3[num6];
					list5 = list3;
					num7 = num6;
					obj5 = list3[num4];
					if (TraceRt.On)
					{
						obj = obj5;
						num2 = num7;
						list = list5;
						num = 7;
						continue;
					}
					goto IL_0200;
				}
				case 6:
					list[num2] = obj;
					list2 = list3;
					num3 = num4;
					obj2 = obj3;
					if (TraceRt.On)
					{
						obj4 = obj2;
						num5 = num3;
						list4 = list2;
						num = 5;
						continue;
					}
					goto IL_0224;
				case 2:
					{
						((ActionTask)(this)).EndAction();
						return;
					}
					IL_00ab:
					num = 1;
					continue;
					IL_0200:
					obj = obj5;
					num2 = num7;
					list = list5;
					num = 6;
					continue;
					IL_0224:
					obj4 = obj2;
					num5 = num3;
					list4 = list2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((336587697));
			goto IL_00f3;
		}

		static ShuffleList()
		{
			ShuffleList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_36_default;
			__obf_state_36_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ShuffleList>())
				{
					goto __obf_state_36_0;
				}
				goto IL_0063;
			__obf_state_36_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ShuffleList[]>())
				{
					goto __obf_state_36_2;
				}
				return;
			__obf_state_36_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShuffleList[]>)(new ArrayFormatter<ShuffleList>()));
				return;
			__obf_state_36_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShuffleList>)(new ShuffleListFormatter()));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_36_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShuffleList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShuffleList? value)
		{
			int num = 19;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			ShuffleList shuffleList = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					goto IL_01ca;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 10 : 5);
					}
					else
					{
						num = 3;
					}
					break;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_024c;
				case 5:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031e;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_00a6;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_01a5;
				case 23:
					num = ((value != null) ? 21 : 18);
					break;
				case 8:
					if (value != null)
					{
						goto IL_0164;
					}
					goto IL_01a5;
				case 17:
					return;
				case 24:
					num = ((b > b2) ? 16 : 23);
					break;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a6;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ShuffleList)), ((b2)), ((b)));
					goto IL_024c;
				case 21:
					isUserDisabled = value._isUserDisabled;
					goto IL_01ca;
				case 3:
					value = null;
					goto IL_024c;
				case 9:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_024c;
				case 20:
					value = new ShuffleList();
					num = ((!MemoryPackSerializer.release) ? 13 : 9);
					break;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0164;
				case 0:
					b2 = (byte)num3;
					num = ((b != b2) ? 24 : 22);
					break;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 12:
				{
					ShuffleList? obj = value;
					if (obj == null)
					{
						shuffleList = obj;
						num = 17;
					}
					else
					{
						shuffleList = obj;
						num = 1;
					}
					break;
				}
				case 10:
					num2 = 1;
					goto IL_031e;
				case 22:
					num = ((value != null) ? 15 : 2);
					break;
				case 1:
					{
						((Task)(shuffleList)).OnAfterDeserialize();
						return;
					}
					IL_01a5:
					num = 20;
					break;
					IL_031e:
					num3 = num2;
					num = 0;
					break;
					IL_01ca:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 4);
						break;
					}
					goto IL_00a6;
					IL_00a6:
					num = 8;
					break;
					IL_0164:
					num = 14;
					break;
					IL_024c:
					num = 12;
					break;
				}
			}
		}
	}
}
