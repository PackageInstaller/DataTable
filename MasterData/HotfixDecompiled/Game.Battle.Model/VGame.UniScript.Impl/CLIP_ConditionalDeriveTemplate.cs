namespace VGame.UniScript.Impl
{
	[Name("条件派生模板", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CLIP_ConditionalDeriveTemplate : DurationActionClip, IMemoryPackable<CLIP_ConditionalDeriveTemplate>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_ConditionalDeriveTemplateFormatter : MemoryPackFormatter<CLIP_ConditionalDeriveTemplate>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionalDeriveTemplate value)
			{
				CLIP_ConditionalDeriveTemplate.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionalDeriveTemplate value)
			{
				CLIP_ConditionalDeriveTemplate.Deserialize(ref reader, ref value);
			}
		}

		[fsHideInInspector]
		public bool bInit;

		[fsSerializeAs("ConditionTemplateList")]
		[MemoryPackOrder(0)]
		public List<int> ConditionTemplateList = new List<int>();

		[fsHideInInspector]
		public int regID;

		[fsHideInInspector]
		public List<int> ConditionList = new List<int>();

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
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
							num = 3;
							continue;
						}
						goto IL_007c;
					case 3:
						text = "";
						goto IL_007c;
					case 2:
						{
							return (string)result;
						}
						IL_007c:
						result = text;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((371044991), (1456861092))));
				goto IL_0020;
			}
		}

		public override bool isValid => (byte)(1) != 0;

		static CLIP_ConditionalDeriveTemplate()
		{
			CLIP_ConditionalDeriveTemplate.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2330_default;
			__obf_state_2330_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionalDeriveTemplate>())
				{
					goto __obf_state_2330_3;
				}
				goto IL_0052;
			__obf_state_2330_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2330_4;
				}
				return;
			__obf_state_2330_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionalDeriveTemplate[]>)(new ArrayFormatter<CLIP_ConditionalDeriveTemplate>()));
				goto IL_005a;
			__obf_state_2330_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2330_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ConditionalDeriveTemplate[]>())
				{
					goto __obf_state_2330_1;
				}
				goto IL_005a;
			__obf_state_2330_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ConditionalDeriveTemplate>)(new CLIP_ConditionalDeriveTemplateFormatter()));
					goto IL_0052;
				}
			IL_005a:
				goto __obf_state_2330_5;
			IL_0052:
				goto __obf_state_2330_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ConditionalDeriveTemplate? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteValue(in value.ConditionTemplateList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ConditionalDeriveTemplate? value)
		{
			int num = 43;
			int uid = default;
			byte b = default;
			FP fP = default;
			bool enable = default;
			int id = default;
			FP fP2 = default;
			List<int> conditionTemplateList = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					value._uid = uid;
					goto IL_03c5;
				case 46:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05d6;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0672;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0672;
				case 3:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					conditionTemplateList = value.ConditionTemplateList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTemplateList);
					goto IL_0426;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0612;
				case 27:
					value._enable = enable;
					goto IL_039b;
				case 10:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0760;
				case 19:
					value._id = id;
					goto IL_0612;
				case 7:
					value._length = fP2;
					goto IL_063c;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0672;
				case 5:
					value._startTime = fP;
					goto IL_0222;
				case 28:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_073d;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_0672;
				case 2:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0222;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP, out enable, out fP2, out uid);
					conditionTemplateList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_03a7;
				case 29:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_02c9;
				case 4:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					fP2 = default;
					uid = ExprUtility.Multiply((-1691519837), (0));
					conditionTemplateList = null;
					goto IL_0466;
				case 6:
					b2 = (byte)num2;
					num = ((b == b2) ? 35 : 17);
					break;
				case 15:
					value._length = fP2;
					goto IL_0328;
				case 1:
					value._startTime = fP;
					goto IL_05d6;
				case 24:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.ConditionTemplateList = conditionTemplateList;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTemplateList);
					_ = 6;
					goto IL_0672;
				case 33:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_03c5;
				case 20:
					value._id = id;
					goto IL_02c9;
				case 47:
					value.ConditionTemplateList = conditionTemplateList;
					return;
				case 14:
					value._uid = uid;
					goto IL_0760;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTemplateList);
					if (b != 6)
					{
					}
					goto IL_0672;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0672;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0672;
				case 21:
					value._enable = enable;
					goto IL_073d;
				case 36:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					conditionTemplateList = value.ConditionTemplateList;
					goto IL_0466;
				case 0:
					if (value == null)
					{
						goto IL_03a7;
					}
					goto IL_0426;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0672;
				case 34:
					value = null;
					return;
				case 12:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_039b;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0672;
				case 31:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 17:
					num = ((b > b2) ? 30 : 42);
					break;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0328;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ConditionalDeriveTemplate)), ((b2)), ((b)));
					return;
				case 42:
					num = ((value != null) ? 36 : 4);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_0672;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 6;
					}
					else
					{
						num = 34;
					}
					break;
				case 41:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_063c;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0672;
				case 45:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 35:
					num = ((value == null) ? 48 : 3);
					break;
				case 39:
					value = new CLIP_ConditionalDeriveTemplate();
					num = (MemoryPackSerializer.release ? 38 : 29);
					break;
				case 37:
					{
						value.ConditionTemplateList = conditionTemplateList;
						return;
					}
					IL_0426:
					num = 24;
					break;
					IL_02c9:
					num = 46;
					break;
					IL_03a7:
					num = 39;
					break;
					IL_05d6:
					num = 12;
					break;
					IL_073d:
					num = 18;
					break;
					IL_0222:
					num = 28;
					break;
					IL_0672:
					num = 0;
					break;
					IL_063c:
					num = 10;
					break;
					IL_0760:
					num = 45;
					break;
					IL_039b:
					num = 41;
					break;
					IL_0328:
					num = 33;
					break;
					IL_03c5:
					num = 31;
					break;
					IL_0466:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 13);
						break;
					}
					goto IL_0672;
					IL_0612:
					num = 2;
					break;
				}
			}
		}
	}
}
