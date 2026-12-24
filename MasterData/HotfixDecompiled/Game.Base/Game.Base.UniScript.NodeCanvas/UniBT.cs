namespace Game.Base.UniScript.NodeCanvas
{
	[MemoryPackable(GenerateType.Object)]
	public class UniBT : BehaviourTree, IMemoryPackable<UniBT>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UniBTFormatter : MemoryPackFormatter<UniBT>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UniBT value)
			{
				UniBT.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UniBT value)
			{
				UniBT.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(UniBT?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static UniBT()
		{
			UniBT.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_16_default;
			__obf_state_16_0:
				if (!MemoryPackFormatterProvider.IsRegistered<UniBT[]>())
				{
					goto __obf_state_16_1;
				}
				return;
			__obf_state_16_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UniBT[]>)(new ArrayFormatter<UniBT>()));
				return;
			__obf_state_16_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UniBT>())
				{
					goto __obf_state_16_2;
				}
				goto IL_001e;
			__obf_state_16_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<UniBT>)(new UniBTFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_16_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UniBT? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			UniBT? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UniBT? value)
		{
			int num = 1;
			GraphSource graphSource = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int graphCurIndex = default;
			int nodeCurIndex = default;
			string text = default;
			byte b = default;
			UniBT uniBT = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					if (value == null)
					{
						goto IL_0232;
					}
					goto IL_05ee;
				case 11:
					return;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b2 != 2)
					{
						num = 27;
						break;
					}
					goto IL_0300;
				case 32:
					num = ((value != null) ? 25 : 21);
					break;
				case 13:
					if (3 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_0200;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 16;
					}
					else
					{
						num = 39;
					}
					break;
				case 21:
					text = null;
					graphSource = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					graphCurIndex = ExprUtility.Multiply((-1691519837), (0));
					nodeCurIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0731;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_0300;
				case 20:
					if (5 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_010f;
				case 37:
					value._graphId = num2;
					goto IL_0200;
				case 19:
					if (2 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0174;
				case 14:
					value.name = text;
					goto IL_0335;
				case 36:
					if (5 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_010f;
				case 43:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 18;
						break;
					}
					goto IL_0300;
				case 8:
					if (3 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_02bb;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_0300;
				case 45:
					if ((1) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0335;
				case 35:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_05ee;
				case 6:
					value._graphCurIndex = graphCurIndex;
					goto IL_0754;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0754;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b2 != 2)
					{
						num = 29;
						break;
					}
					goto IL_0300;
				case 46:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010f;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 3)
					{
						num = 26;
						break;
					}
					goto IL_0300;
				case 31:
					value = new UniBT();
					num = ((!MemoryPackSerializer.release) ? 45 : 7);
					break;
				case 9:
					value._graphSource = graphSource;
					goto IL_0174;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b2 != 5)
					{
					}
					goto IL_0300;
				case 4:
					value._graphCurIndex = graphCurIndex;
					goto IL_0610;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b2 != 4)
					{
						num = 5;
						break;
					}
					goto IL_0300;
				case 39:
					value = null;
					goto IL_010f;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 3)
					{
						num = 41;
						break;
					}
					goto IL_0300;
				case 10:
					num = ((value == null) ? 23 : 35);
					break;
				case 34:
					if (4 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0610;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(UniBT)), ((b)), ((b2)));
					goto IL_010f;
				case 3:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010f;
				case 30:
				{
					UniBT? obj = value;
					if (obj == null)
					{
						uniBT = obj;
						num = 11;
					}
					else
					{
						uniBT = obj;
						num = 15;
					}
					break;
				}
				case 23:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_0232;
				case 17:
					value.name = text;
					goto IL_0670;
				case 24:
					num = ((b2 > b) ? 2 : 32);
					break;
				case 25:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_0731;
				case 7:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0670;
				case 22:
					if (2 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0604;
				case 12:
					value._graphSource = graphSource;
					goto IL_0604;
				case 0:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 44;
						break;
					}
					goto IL_0300;
				case 16:
					b = (byte)num3;
					num = ((b2 == b) ? 10 : 24);
					break;
				case 33:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_010f;
				case 40:
					value._graphId = num2;
					goto IL_02bb;
				case 15:
					{
						((Graph)(uniBT)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_02bb:
					num = 34;
					break;
					IL_0604:
					num = 13;
					break;
					IL_0335:
					num = 19;
					break;
					IL_0670:
					num = 22;
					break;
					IL_0232:
					num = 31;
					break;
					IL_0174:
					num = 8;
					break;
					IL_05ee:
					num = 3;
					break;
					IL_010f:
					num = 30;
					break;
					IL_0610:
					num = 20;
					break;
					IL_0731:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 0);
						break;
					}
					goto IL_0300;
					IL_0300:
					num = 42;
					break;
					IL_0754:
					num = 36;
					break;
					IL_0200:
					num = 38;
					break;
				}
			}
		}
	}
}
