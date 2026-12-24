namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断敌方当前角色", 0)]
	public class CT_CheckEnemyCurMemberConfigID : CConditionTask, IMemoryPackable<CT_CheckEnemyCurMemberConfigID>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckEnemyCurMemberConfigIDFormatter : MemoryPackFormatter<CT_CheckEnemyCurMemberConfigID>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckEnemyCurMemberConfigID value)
			{
				CT_CheckEnemyCurMemberConfigID.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckEnemyCurMemberConfigID value)
			{
				cfg.script.CT_CheckEnemyCurMemberConfigID.Deserialize(ref reader, ref value);
			}
		}

		[ExcelInLine(";")]
		[fsSerializeAs("v")]
		[LubanName("configID")]
		[MemoryPackOrder(0)]
		public List<int> ConfigID;

		public const int __ID__ = -23577076;

		[MemoryPackConstructor]
		public CT_CheckEnemyCurMemberConfigID()
		{
		}

		public CT_CheckEnemyCurMemberConfigID(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_2009_default;
			__obf_state_2009_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					ConfigID.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004b;
				}
			__obf_state_2009_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_2009_2;
			__obf_state_2009_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					ConfigID = new List<int>(num2);
					num3 = 0;
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_2009_1;


		}

		public static CT_CheckEnemyCurMemberConfigID DeserializeCT_CheckEnemyCurMemberConfigID(ByteBuf _buf)
		{
			return new CT_CheckEnemyCurMemberConfigID(_buf);
		}

		public override int GetTypeId()
		{
			return -23577076;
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
			array[1] = Invert.ToString();
			array[2] = ",ConfigID:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(ConfigID));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckEnemyCurMemberConfigID()
		{
			cfg.script.CT_CheckEnemyCurMemberConfigID.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2010_default;
			__obf_state_2010_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckEnemyCurMemberConfigID>)(new CT_CheckEnemyCurMemberConfigIDFormatter()));
				goto IL_0079;
			__obf_state_2010_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2010_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckEnemyCurMemberConfigID[]>)(new ArrayFormatter<CT_CheckEnemyCurMemberConfigID>()));
				goto IL_0081;
			__obf_state_2010_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2010_1;
				}
				return;
			__obf_state_2010_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckEnemyCurMemberConfigID>())
				{
					goto __obf_state_2010_0;
				}
				goto IL_0079;
			__obf_state_2010_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckEnemyCurMemberConfigID[]>())
					{
						goto __obf_state_2010_5;
					}
					goto IL_0081;
				}
			IL_0079:
				goto __obf_state_2010_2;
			IL_0081:
				goto __obf_state_2010_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckEnemyCurMemberConfigID? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteValue(in value.ConfigID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckEnemyCurMemberConfigID? value)
		{
			int num = 10;
			bool isUserDisabled = default;
			bool invert = default;
			List<int> configID = default;
			CT_CheckEnemyCurMemberConfigID cT_CheckEnemyCurMemberConfigID = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (value != null)
					{
						goto IL_01d7;
					}
					goto IL_0401;
				case 19:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					configID = null;
					goto IL_04f4;
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.ConfigID = configID;
					goto IL_01ac;
				case 15:
					num = ((value != null) ? 16 : 31);
					break;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					configID = value.ConfigID;
					goto IL_04f4;
				case 16:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					configID = value.ConfigID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref configID);
					goto IL_01d7;
				case 6:
					value = new CT_CheckEnemyCurMemberConfigID();
					num = ((!MemoryPackSerializer.release) ? 27 : 11);
					break;
				case 13:
					value.Invert = invert;
					goto IL_00fa;
				case 25:
					value.ConfigID = configID;
					goto IL_01ac;
				case 32:
				{
					CT_CheckEnemyCurMemberConfigID? obj = value;
					if (obj == null)
					{
						cT_CheckEnemyCurMemberConfigID = obj;
						num = 29;
					}
					else
					{
						cT_CheckEnemyCurMemberConfigID = obj;
						num = 33;
					}
					break;
				}
				case 5:
					value.Invert = invert;
					goto IL_0208;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 14;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 24;
					break;
				case 27:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_02f5;
				case 28:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_01ac;
				case 9:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_01ac;
				case 3:
					value.ConfigID = configID;
					goto IL_01ac;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_03ba;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					configID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0401;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckEnemyCurMemberConfigID)), ((b2)), ((b)));
					goto IL_01ac;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f5;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_03ba;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref configID);
					if (b != 3)
					{
					}
					goto IL_03ba;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 20 : 15);
					break;
				case 1:
					num = ((value == null) ? 19 : 18);
					break;
				case 20:
					num = ((b <= b2) ? 1 : 12);
					break;
				case 7:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0208;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref configID);
					_ = 3;
					goto IL_03ba;
				case 34:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_00fa;
				case 14:
					value = null;
					goto IL_01ac;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_0347;
				case 11:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0347;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_03ba;
				case 29:
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_03ba;
				case 33:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckEnemyCurMemberConfigID)).OnAfterDeserialize();
						return;
					}
					IL_01ac:
					num = 32;
					break;
					IL_03ba:
					num = 8;
					break;
					IL_0347:
					num = 7;
					break;
					IL_0208:
					num = 28;
					break;
					IL_04f4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 30);
						break;
					}
					goto IL_03ba;
					IL_00fa:
					num = 9;
					break;
					IL_01d7:
					num = 22;
					break;
					IL_02f5:
					num = 34;
					break;
					IL_0401:
					num = 6;
					break;
				}
			}
		}
	}
}
