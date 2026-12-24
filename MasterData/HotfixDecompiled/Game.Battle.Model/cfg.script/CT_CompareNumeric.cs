namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较数值", 0)]
	public class CT_CompareNumeric : CConditionTask, IMemoryPackable<CT_CompareNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareNumericFormatter : MemoryPackFormatter<CT_CompareNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareNumeric value)
			{
				CT_CompareNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareNumeric value)
			{
				cfg.script.CT_CompareNumeric.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[LubanName("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId Nid;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(2)]
		public FP Value;

		[fsSerializeAs("ist")]
		[LubanName("isTeam")]
		[MemoryPackOrder(3)]
		public bool IsTeam;

		[fsSerializeAs("ise")]
		[LubanName("isEnemy")]
		[MemoryPackOrder(4)]
		public bool IsEnemy;

		public const int __ID__ = -1143983693;

		[MemoryPackConstructor]
		public CT_CompareNumeric()
		{
		}

		public CT_CompareNumeric(ByteBuf _buf)
			: base(_buf)
		{
			Nid = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadFP64();
			IsTeam = ((ByteBuf)(_buf)).ReadBool();
			IsEnemy = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CompareNumeric DeserializeCT_CompareNumeric(ByteBuf _buf)
		{
			return new CT_CompareNumeric(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-709357108), (1852317823));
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
			string[] array = new string[13];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Nid:";
			array[3] = Nid.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			int num = 7;
			FP value = Value;
			array[num] = value.ToString();
			array[8] = ",IsTeam:";
			array[9] = IsTeam.ToString();
			array[10] = ",IsEnemy:";
			array[11] = IsEnemy.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareNumeric()
		{
			cfg.script.CT_CompareNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2031_default;
			__obf_state_2031_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2031_0;
				}
				return;
			__obf_state_2031_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareNumeric[]>)(new ArrayFormatter<CT_CompareNumeric>()));
				goto IL_003f;
			__obf_state_2031_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareNumeric[]>())
				{
					goto __obf_state_2031_2;
				}
				goto IL_003f;
			__obf_state_2031_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				goto IL_004f;
			__obf_state_2031_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareNumeric>())
				{
					goto __obf_state_2031_4;
				}
				goto IL_0047;
			__obf_state_2031_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareNumeric>)(new CT_CompareNumericFormatter()));
				goto IL_0047;
			__obf_state_2031_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2031_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
					{
						goto __obf_state_2031_7;
					}
					goto IL_004f;
				}
			IL_003f:
				goto __obf_state_2031_3;
			IL_0047:
				goto __obf_state_2031_6;
			IL_004f:
				goto __obf_state_2031_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Nid, in value.CmpType, in value.Value, in value.IsTeam, in value.IsEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareNumeric? value)
		{
			int num = 27;
			bool isUserDisabled = default;
			byte b = default;
			bool invert = default;
			cfg.numeric.ENumericId nid = default;
			ENumericCmpType cmpType = default;
			FP value2 = default;
			bool isTeam = default;
			bool isEnemy = default;
			byte b2 = default;
			CT_CompareNumeric cT_CompareNumeric = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_0265;
				case 47:
					value = null;
					goto IL_04cb;
				case 36:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08dd;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.numeric.ENumericId, cfg.script.ENumericCmpType, FP, bool, bool>(out isUserDisabled, out invert, out nid, out cmpType, out value2, out isTeam, out isEnemy);
					goto IL_081f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0265;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0265;
				case 6:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_050f;
				case 2:
					value.IsEnemy = isEnemy;
					goto IL_04cb;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_0265;
				case 53:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_03f3;
				case 51:
					return;
				case 31:
					if (value != null)
					{
						goto IL_0188;
					}
					goto IL_081f;
				case 3:
					value.IsTeam = isTeam;
					goto IL_076e;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 44;
						break;
					}
					goto IL_0265;
				case 29:
					value.CmpType = cmpType;
					goto IL_013a;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_010b;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_0265;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareNumeric)), ((b2)), ((b)));
					goto IL_04cb;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f3;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_036f;
				case 1:
					value.Nid = nid;
					goto IL_0322;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_013a;
				case 58:
					value._isUserDisabled = isUserDisabled;
					goto IL_036f;
				case 32:
					num = ((value != null) ? 8 : 11);
					break;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Nid = nid;
					value.CmpType = cmpType;
					value.Value = value2;
					value.IsTeam = isTeam;
					value.IsEnemy = isEnemy;
					goto IL_04cb;
				case 57:
				{
					CT_CompareNumeric? obj = value;
					if (obj == null)
					{
						cT_CompareNumeric = obj;
						num = 51;
					}
					else
					{
						cT_CompareNumeric = obj;
						num = 54;
					}
					break;
				}
				case 30:
					value = new CT_CompareNumeric();
					num = ((!MemoryPackSerializer.release) ? 53 : 39);
					break;
				case 12:
					value.Invert = invert;
					goto IL_037b;
				case 50:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04cb;
				case 14:
					value.CmpType = cmpType;
					goto IL_010b;
				case 16:
					value.Invert = invert;
					goto IL_08dd;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_0265;
				case 34:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_04cb;
				case 43:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					isTeam = value.IsTeam;
					isEnemy = value.IsEnemy;
					goto IL_0424;
				case 23:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_01bd;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0265;
				case 8:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					isTeam = value.IsTeam;
					isEnemy = value.IsEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					goto IL_0188;
				case 56:
					value.IsTeam = isTeam;
					goto IL_01bd;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0265;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					if (b != 7)
					{
					}
					goto IL_0265;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 47;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 49;
					break;
				case 19:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0322;
				case 5:
					num = ((value == null) ? 37 : 43);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0265;
				case 24:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_037b;
				case 0:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_00ff;
				case 9:
					value.Nid = nid;
					goto IL_033a;
				case 17:
					value.Value = value2;
					goto IL_050f;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0265;
				case 37:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					nid = (cfg.numeric.ENumericId)(0);
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					value2 = default;
					isTeam = (byte)(0) != 0;
					isEnemy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0424;
				case 33:
					num = ((b > b2) ? 18 : 5);
					break;
				case 45:
					value.Value = value2;
					goto IL_00ff;
				case 49:
					b2 = (byte)num2;
					num = ((b != b2) ? 33 : 32);
					break;
				case 22:
					value.IsEnemy = isEnemy;
					goto IL_04cb;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					_ = 7;
					goto IL_0265;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0265;
				case 35:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_033a;
				case 41:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_076e;
				case 54:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareNumeric)).OnAfterDeserialize();
						return;
					}
					IL_0322:
					num = 28;
					break;
					IL_036f:
					num = 24;
					break;
					IL_033a:
					num = 20;
					break;
					IL_00ff:
					num = 23;
					break;
					IL_081f:
					num = 30;
					break;
					IL_010b:
					num = 6;
					break;
					IL_013a:
					num = 0;
					break;
					IL_076e:
					num = 34;
					break;
					IL_01bd:
					num = 50;
					break;
					IL_0424:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 42);
						break;
					}
					goto IL_0265;
					IL_0188:
					num = 4;
					break;
					IL_0265:
					num = 31;
					break;
					IL_03f3:
					num = 36;
					break;
					IL_08dd:
					num = 35;
					break;
					IL_037b:
					num = 19;
					break;
					IL_050f:
					num = 41;
					break;
					IL_04cb:
					num = 57;
					break;
				}
			}
		}
	}
}
