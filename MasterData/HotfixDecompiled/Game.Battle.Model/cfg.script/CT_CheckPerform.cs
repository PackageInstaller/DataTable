namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测表演回合", 0)]
	public class CT_CheckPerform : CConditionTask, IMemoryPackable<CT_CheckPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckPerformFormatter : MemoryPackFormatter<CT_CheckPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPerform value)
			{
				CT_CheckPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckPerform value)
			{
				cfg.script.CT_CheckPerform.Deserialize(ref reader, ref value);
			}
		}

		[ExcelInLine(";")]
		[fsSerializeAs("v")]
		[LubanName("PerformIDs")]
		[MemoryPackOrder(0)]
		public List<cfg.Perform.EPerformType> PerformIDs;

		public const int __ID__ = -457650364;

		[MemoryPackConstructor]
		public CT_CheckPerform()
		{
		}

		public CT_CheckPerform(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_2015_default;
			__obf_state_2015_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				PerformIDs = new List<cfg.Perform.EPerformType>(num3);
				num2 = 0;
				goto IL_001a;
			__obf_state_2015_1:
				{
					cfg.Perform.EPerformType item = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					PerformIDs.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			__obf_state_2015_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_2015_1;
					}
					return;
				}
			IL_001a:
				goto __obf_state_2015_2;


		}

		public static CT_CheckPerform DeserializeCT_CheckPerform(ByteBuf _buf)
		{
			return new CT_CheckPerform(_buf);
		}

		public override int GetTypeId()
		{
			return -457650364;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",PerformIDs:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EPerformType>)(PerformIDs));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckPerform()
		{
			cfg.script.CT_CheckPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2016_default;
			__obf_state_2016_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckPerform[]>())
				{
					goto __obf_state_2016_6;
				}
				goto IL_002e;
			__obf_state_2016_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
				{
					goto __obf_state_2016_3;
				}
				return;
			__obf_state_2016_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2016_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckPerform[]>)(new ArrayFormatter<CT_CheckPerform>()));
				goto IL_002e;
			__obf_state_2016_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckPerform>())
				{
					goto __obf_state_2016_0;
				}
				goto IL_00bf;
			__obf_state_2016_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Perform.EPerformType>>)(new ListFormatter<cfg.Perform.EPerformType>()));
				goto IL_006c;
			__obf_state_2016_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckPerform>)(new CT_CheckPerformFormatter()));
				goto IL_00bf;
			__obf_state_2016_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Perform.EPerformType>>())
					{
						goto __obf_state_2016_2;
					}
					goto IL_006c;
				}
			IL_002e:
				goto __obf_state_2016_4;
			IL_006c:
				goto __obf_state_2016_5;
			IL_00bf:
				goto __obf_state_2016_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPerform? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteValue(in value.PerformIDs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckPerform? value)
		{
			int num = 9;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			List<cfg.Perform.EPerformType> performIDs = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckPerform cT_CheckPerform = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02d2;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					performIDs = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Perform.EPerformType>>();
					goto IL_02bd;
				case 25:
					num = ((value == null) ? 0 : 12);
					break;
				case 29:
					return;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_04f0;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performIDs);
					_ = 3;
					goto IL_010a;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performIDs);
					if (b != 3)
					{
					}
					goto IL_010a;
				case 1:
					value.PerformIDs = performIDs;
					goto IL_0226;
				case 18:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0226;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_010a;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_010a;
				case 10:
					value.Invert = invert;
					goto IL_01cb;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckPerform)), ((b2)), ((b)));
					goto IL_0226;
				case 28:
					num = ((value != null) ? 15 : 30);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_010a;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					performIDs = null;
					goto IL_0471;
				case 11:
					value = null;
					goto IL_0226;
				case 15:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					performIDs = value.PerformIDs;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref performIDs);
					goto IL_0489;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 28);
					break;
				case 27:
					num = ((b <= b2) ? 25 : 16);
					break;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.PerformIDs = performIDs;
					goto IL_0226;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_010a;
				case 21:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0232;
				case 26:
					value = new CT_CheckPerform();
					num = (MemoryPackSerializer.release ? 7 : 21);
					break;
				case 23:
					if (value == null)
					{
						goto IL_02bd;
					}
					goto IL_0489;
				case 22:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_01cb;
				case 19:
				{
					CT_CheckPerform? obj = value;
					if (obj == null)
					{
						cT_CheckPerform = obj;
						num = 29;
					}
					else
					{
						cT_CheckPerform = obj;
						num = 6;
					}
					break;
				}
				case 20:
					value.PerformIDs = performIDs;
					goto IL_0226;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 31;
					}
					else
					{
						num = 11;
					}
					break;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0232;
				case 4:
					value.Invert = invert;
					goto IL_02d2;
				case 7:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_04f0;
				case 17:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0226;
				case 12:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					performIDs = value.PerformIDs;
					goto IL_0471;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckPerform)).OnAfterDeserialize();
						return;
					}
					IL_04f0:
					num = 22;
					break;
					IL_01cb:
					num = 18;
					break;
					IL_02d2:
					num = 17;
					break;
					IL_0232:
					num = 33;
					break;
					IL_02bd:
					num = 26;
					break;
					IL_0226:
					num = 19;
					break;
					IL_0489:
					num = 14;
					break;
					IL_0471:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 34);
						break;
					}
					goto IL_010a;
					IL_010a:
					num = 23;
					break;
				}
			}
		}
	}
}
