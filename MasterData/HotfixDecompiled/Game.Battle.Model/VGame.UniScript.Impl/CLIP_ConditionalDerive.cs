namespace VGame.UniScript.Impl
{
	[Name("条件派生", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_ConditionalDerive : DurationActionClip, IMemoryPackable<CLIP_ConditionalDerive>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ConditionalDeriveFormatter : MemoryPackFormatter<CLIP_ConditionalDerive>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionalDerive value)
			{
				CLIP_ConditionalDerive.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionalDerive value)
			{
				CLIP_ConditionalDerive.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		public bool bInit;

		[fsSerializeAs("ConditionList")]
		[MemoryPackOrder(0)]
		public List<int> ConditionList = new List<int>();

		[fsHideInInspector]
		public int regID;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 0;
				goto IL_0008;
				IL_0008:
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 0:
						text = ((ActionClip)(this)).info;
						if (text == null)
						{
							result = text;
							num = 2;
							continue;
						}
						goto IL_006d;
					case 2:
						text = "";
						goto IL_006d;
					case 1:
						{
							return (string)result;
						}
						IL_006d:
						result = text;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((385866886));
				goto IL_0042;
			}
		}

		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static CLIP_ConditionalDerive()
		{
			CLIP_ConditionalDerive.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2329_default;
			__obf_state_2329_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionalDerive[]>)(new ArrayFormatter<CLIP_ConditionalDerive>()));
				goto IL_0098;
			__obf_state_2329_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionalDerive>())
				{
					goto __obf_state_2329_4;
				}
				goto IL_00b1;
			__obf_state_2329_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2329_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionalDerive>)(new CLIP_ConditionalDeriveFormatter()));
				goto IL_00b1;
			__obf_state_2329_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2329_1;
				}
				return;
			__obf_state_2329_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionalDerive[]>())
					{
						goto __obf_state_2329_3;
					}
					goto IL_0098;
				}
			IL_00b1:
				goto __obf_state_2329_0;
			IL_0098:
				goto __obf_state_2329_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionalDerive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteValue(in value.ConditionList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionalDerive? value)
		{
			int num = 4;
			byte b = default;
			int uid = default;
			List<int> conditionList = default;
			bool enable = default;
			FP fP = default;
			FP fP2 = default;
			byte b2 = default;
			int id = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_076d;
				case 27:
					value._uid = uid;
					goto IL_00f3;
				case 12:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05ee;
				case 42:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_06a8;
				case 17:
					value.ConditionList = conditionList;
					return;
				case 48:
					value._enable = enable;
					goto IL_05ee;
				case 35:
					value._enable = enable;
					goto IL_076d;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_0588;
				case 8:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 25:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 26:
					value._length = fP;
					goto IL_056d;
				case 38:
					value._startTime = fP2;
					goto IL_047e;
				case 7:
					value = null;
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ConditionalDerive)), ((b2)), ((b)));
					return;
				case 40:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_01d3;
				case 11:
					value._id = id;
					goto IL_01d3;
				case 29:
					value._uid = uid;
					goto IL_06a8;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0588;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0718;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 32;
						break;
					}
					goto IL_0588;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0588;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0588;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_056d;
				case 0:
					if (value != null)
					{
						goto IL_00e7;
					}
					goto IL_07eb;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0588;
				case 28:
					num = ((b <= b2) ? 33 : 6);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 7;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 16;
					break;
				case 13:
					num = ((value != null) ? 10 : 31);
					break;
				case 1:
					value.ConditionList = conditionList;
					return;
				case 18:
					value._id = id;
					value._startTime = fP2;
					value._enable = enable;
					value._length = fP;
					value._uid = uid;
					value.ConditionList = conditionList;
					return;
				case 15:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					conditionList = value.ConditionList;
					goto IL_02c0;
				case 33:
					num = ((value == null) ? 39 : 15);
					break;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_07df;
				case 19:
					value._startTime = fP2;
					goto IL_01eb;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP2, out enable, out fP, out uid);
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_07eb;
				case 43:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_047e;
				case 16:
					b2 = (byte)num2;
					num = ((b != b2) ? 28 : 13);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0588;
				case 10:
					id = value._id;
					fP2 = value._startTime;
					enable = value._enable;
					fP = value._length;
					uid = value._uid;
					conditionList = value.ConditionList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionList);
					goto IL_00e7;
				case 20:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_01eb;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0588;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_0588;
				case 21:
					value = new CLIP_ConditionalDerive();
					num = ((!MemoryPackSerializer.release) ? 40 : 41);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionList);
					if (b != 6)
					{
					}
					goto IL_0588;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0588;
				case 39:
					id = 0;
					fP2 = default;
					enable = (byte)(0) != 0;
					fP = default;
					uid = 0;
					conditionList = null;
					goto IL_02c0;
				case 14:
					value._id = id;
					goto IL_0718;
				case 37:
					value._length = fP;
					goto IL_07df;
				case 44:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_00f3;
				case 2:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionList);
						_ = 6;
						goto IL_0588;
					}
					IL_06a8:
					num = 8;
					break;
					IL_0718:
					num = 43;
					break;
					IL_01eb:
					num = 49;
					break;
					IL_076d:
					num = 46;
					break;
					IL_07df:
					num = 44;
					break;
					IL_01d3:
					num = 20;
					break;
					IL_02c0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 3);
						break;
					}
					goto IL_0588;
					IL_047e:
					num = 12;
					break;
					IL_056d:
					num = 42;
					break;
					IL_05ee:
					num = 45;
					break;
					IL_00f3:
					num = 25;
					break;
					IL_0588:
					num = 0;
					break;
					IL_00e7:
					num = 18;
					break;
					IL_07eb:
					num = 21;
					break;
				}
			}
		}
	}
}
