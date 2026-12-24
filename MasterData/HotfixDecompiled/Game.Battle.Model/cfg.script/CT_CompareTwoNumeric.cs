namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较数值与数值", 0)]
	public class CT_CompareTwoNumeric : CConditionTask, IMemoryPackable<CT_CompareTwoNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareTwoNumericFormatter : MemoryPackFormatter<CT_CompareTwoNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTwoNumeric value)
			{
				CT_CompareTwoNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareTwoNumeric value)
			{
				cfg.script.CT_CompareTwoNumeric.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(0)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("nid")]
		[LubanName("nid1")]
		[MemoryPackOrder(1)]
		public cfg.numeric.ENumericId Nid1;

		[fsSerializeAs("ist")]
		[LubanName("isTeam1")]
		[MemoryPackOrder(2)]
		public bool IsTeam1;

		[fsSerializeAs("ise")]
		[LubanName("isEnemy1")]
		[MemoryPackOrder(3)]
		public bool IsEnemy1;

		[fsSerializeAs("nid2")]
		[LubanName("nid2")]
		[MemoryPackOrder(4)]
		public cfg.numeric.ENumericId Nid2;

		[fsSerializeAs("ist2")]
		[LubanName("isTeam2")]
		[MemoryPackOrder(5)]
		public bool IsTeam2;

		[fsSerializeAs("ise2")]
		[LubanName("isEnemy2")]
		[MemoryPackOrder(6)]
		public bool IsEnemy2;

		public const int __ID__ = -9067845;

		[MemoryPackConstructor]
		public CT_CompareTwoNumeric()
		{
		}

		public CT_CompareTwoNumeric(ByteBuf _buf)
			: base(_buf)
		{
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Nid1 = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			IsTeam1 = ((ByteBuf)(_buf)).ReadBool();
			IsEnemy1 = ((ByteBuf)(_buf)).ReadBool();
			Nid2 = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			IsTeam2 = ((ByteBuf)(_buf)).ReadBool();
			IsEnemy2 = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CompareTwoNumeric DeserializeCT_CompareTwoNumeric(ByteBuf _buf)
		{
			return new CT_CompareTwoNumeric(_buf);
		}

		public override int GetTypeId()
		{
			return -9067845;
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
			string[] array = new string[17];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CmpType:";
			array[3] = CmpType.ToString();
			array[4] = ",Nid1:";
			array[5] = Nid1.ToString();
			array[6] = ",IsTeam1:";
			array[7] = IsTeam1.ToString();
			array[8] = ",IsEnemy1:";
			array[9] = IsEnemy1.ToString();
			array[10] = ",Nid2:";
			array[11] = Nid2.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",IsTeam2:";
			array[13] = IsTeam2.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",IsEnemy2:";
			array[0x7FE0CA88 ^ 2145438343] = IsEnemy2.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareTwoNumeric()
		{
			cfg.script.CT_CompareTwoNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2033_default;
			__obf_state_2033_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTwoNumeric[]>)(new ArrayFormatter<CT_CompareTwoNumeric>()));
				goto IL_00ab;
			__obf_state_2033_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTwoNumeric>())
				{
					goto __obf_state_2033_7;
				}
				goto IL_0081;
			__obf_state_2033_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2033_6;
				}
				return;
			__obf_state_2033_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2033_4;
				}
				goto IL_00d8;
			__obf_state_2033_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				goto IL_00d8;
			__obf_state_2033_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTwoNumeric>)(new CT_CompareTwoNumericFormatter()));
				goto IL_0081;
			__obf_state_2033_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTwoNumeric[]>())
				{
					goto __obf_state_2033_1;
				}
				goto IL_00ab;
			__obf_state_2033_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
					return;
				}
			IL_00ab:
				goto __obf_state_2033_5;
			IL_0081:
				goto __obf_state_2033_2;
			IL_00d8:
				goto __obf_state_2033_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTwoNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CmpType, in value.Nid1, in value.IsTeam1, in value.IsEnemy1, in value.Nid2, in value.IsTeam2, in value.IsEnemy2);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareTwoNumeric? value)
		{
			int num = 33;
			bool isUserDisabled = default;
			bool invert = default;
			ENumericCmpType cmpType = default;
			cfg.numeric.ENumericId nid = default;
			bool isTeam = default;
			bool isEnemy2 = default;
			cfg.numeric.ENumericId nid2 = default;
			bool isTeam2 = default;
			bool isEnemy = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			CT_CompareTwoNumeric cT_CompareTwoNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 62:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					nid = (cfg.numeric.ENumericId)(0);
					isTeam = (byte)(0) != 0;
					isEnemy2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					nid2 = (cfg.numeric.ENumericId)(0);
					isTeam2 = (byte)(0) != 0;
					isEnemy = (byte)(0) != 0;
					goto IL_086c;
				case 52:
					value.IsTeam1 = isTeam;
					goto IL_0891;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid2);
					if (b2 != 7)
					{
						num = 36;
						break;
					}
					goto IL_0a5e;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam2);
					if (b2 != 8)
					{
						num = 16;
						break;
					}
					goto IL_0a5e;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ENumericCmpType, cfg.numeric.ENumericId, bool, bool, cfg.numeric.ENumericId, bool, bool>(out isUserDisabled, out invert, out cmpType, out nid, out isTeam, out isEnemy2, out nid2, out isTeam2, out isEnemy);
					goto IL_0b6a;
				case 40:
					value.Invert = invert;
					goto IL_0b05;
				case 22:
					num = ((value != null) ? 39 : 62);
					break;
				case 64:
					if ((1) <= b2)
					{
						num = 20;
						break;
					}
					goto IL_0b76;
				case 14:
					if (5 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0315;
				case 45:
					if (2 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_0b05;
				case 17:
					if (4 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0340;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 9 : 9);
						num = 25;
					}
					else
					{
						num = 30;
					}
					break;
				case 47:
					value.IsTeam2 = isTeam2;
					goto IL_0b1d;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 8;
						break;
					}
					goto IL_03f7;
				case 18:
					value.CmpType = cmpType;
					goto IL_0b29;
				case 1:
					if (9 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_02fb;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 6;
						break;
					}
					goto IL_0a5e;
				case 26:
					if (6 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_0200;
				case 37:
					value.CmpType = cmpType;
					goto IL_08c2;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					if (b2 != 5)
					{
						num = 2;
						break;
					}
					goto IL_0a5e;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b2 != 4)
					{
						num = 19;
						break;
					}
					goto IL_0a5e;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 65;
						break;
					}
					goto IL_0a5e;
				case 29:
					if (8 <= b2)
					{
						num = 46;
						break;
					}
					goto IL_03ae;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid2);
					if (b2 != 7)
					{
						num = 43;
						break;
					}
					goto IL_0a5e;
				case 34:
					value.IsEnemy2 = isEnemy;
					goto IL_02fb;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 61;
						break;
					}
					goto IL_0a5e;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 35;
						break;
					}
					goto IL_03d2;
				case 55:
					if (6 <= b2)
					{
						num = 70;
						break;
					}
					goto IL_0aed;
				case 67:
					value.Nid2 = nid2;
					goto IL_023b;
				case 46:
					value.IsTeam2 = isTeam2;
					goto IL_03ae;
				case 30:
					value = null;
					goto IL_02fb;
				case 44:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					nid = value.Nid1;
					isTeam = value.IsTeam1;
					isEnemy2 = value.IsEnemy1;
					nid2 = value.Nid2;
					isTeam2 = value.IsTeam2;
					isEnemy = value.IsEnemy2;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					goto IL_06e7;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy2);
					if (b2 != 6)
					{
						num = 11;
						break;
					}
					goto IL_0a5e;
				case 54:
					value.Invert = invert;
					goto IL_04e8;
				case 35:
					value.Nid1 = nid;
					goto IL_03d2;
				case 57:
					num = ((value == null) ? 60 : 44);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b2 != 3)
					{
						num = 58;
						break;
					}
					goto IL_0a5e;
				case 50:
					value.IsEnemy1 = isEnemy2;
					goto IL_0200;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareTwoNumeric)), ((b)), ((b2)));
					goto IL_02fb;
				case 68:
					if (7 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_03de;
				case 49:
					value.IsEnemy2 = isEnemy;
					goto IL_02fb;
				case 69:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CmpType = cmpType;
					value.Nid1 = nid;
					value.IsTeam1 = isTeam;
					value.IsEnemy1 = isEnemy2;
					value.Nid2 = nid2;
					value.IsTeam2 = isTeam2;
					value.IsEnemy2 = isEnemy;
					goto IL_02fb;
				case 13:
					value.Nid1 = nid;
					goto IL_0340;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 12;
						break;
					}
					goto IL_0a5e;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b2 != 3)
					{
						num = 7;
						break;
					}
					goto IL_0a5e;
				case 59:
					value.Nid2 = nid2;
					goto IL_03de;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					if (b2 != 9)
					{
					}
					goto IL_0a5e;
				case 32:
					num = ((b2 > b) ? 53 : 22);
					break;
				case 5:
					value.IsTeam1 = isTeam;
					goto IL_0315;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f7;
				case 9:
					if (2 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_04e8;
				case 15:
					if (3 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_0b29;
				case 27:
					if (3 <= b2)
					{
						num = 37;
						break;
					}
					goto IL_08c2;
				case 23:
				{
					CT_CompareTwoNumeric? obj = value;
					if (obj == null)
					{
						cT_CompareTwoNumeric = obj;
						num = 48;
					}
					else
					{
						cT_CompareTwoNumeric = obj;
						num = 41;
					}
					break;
				}
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					if (b2 != 5)
					{
						num = 56;
						break;
					}
					goto IL_0a5e;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0b76;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam2);
					if (b2 != 8)
					{
						num = 10;
						break;
					}
					goto IL_0a5e;
				case 24:
					if (9 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_02fb;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 63;
						break;
					}
					goto IL_0a5e;
				case 51:
					if (value != null)
					{
						goto IL_06e7;
					}
					goto IL_0b6a;
				case 4:
					value = new CT_CompareTwoNumeric();
					num = (MemoryPackSerializer.release ? 28 : 64);
					break;
				case 0:
					if (5 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_0891;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy2);
					if (b2 != 6)
					{
						num = 42;
						break;
					}
					goto IL_0a5e;
				case 21:
					if (7 <= b2)
					{
						num = 67;
						break;
					}
					goto IL_023b;
				case 48:
					return;
				case 31:
					if (8 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0b1d;
				case 39:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					nid = value.Nid1;
					isTeam = value.IsTeam1;
					isEnemy2 = value.IsEnemy1;
					nid2 = value.Nid2;
					isTeam2 = value.IsTeam2;
					isEnemy = value.IsEnemy2;
					goto IL_086c;
				case 70:
					value.IsEnemy1 = isEnemy2;
					goto IL_0aed;
				case 25:
					b = (byte)num2;
					num = ((b2 != b) ? 32 : 57);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					_ = 9;
					goto IL_0a5e;
				case 41:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareTwoNumeric)).OnAfterDeserialize();
						return;
					}
					IL_08c2:
					num = 3;
					break;
					IL_0b76:
					num = 45;
					break;
					IL_0200:
					num = 21;
					break;
					IL_0891:
					num = 26;
					break;
					IL_02fb:
					num = 23;
					break;
					IL_0b29:
					num = 17;
					break;
					IL_03f7:
					num = 9;
					break;
					IL_0b1d:
					num = 1;
					break;
					IL_0b05:
					num = 27;
					break;
					IL_0b6a:
					num = 4;
					break;
					IL_03de:
					num = 31;
					break;
					IL_04e8:
					num = 15;
					break;
					IL_086c:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 38 : 66);
						break;
					}
					goto IL_0a5e;
					IL_06e7:
					num = 69;
					break;
					IL_023b:
					num = 29;
					break;
					IL_0340:
					num = 14;
					break;
					IL_0aed:
					num = 68;
					break;
					IL_03d2:
					num = 0;
					break;
					IL_0a5e:
					num = 51;
					break;
					IL_03ae:
					num = 24;
					break;
					IL_0315:
					num = 55;
					break;
				}
			}
		}
	}
}
