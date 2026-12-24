namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("强化格子角色数量", 0)]
	public class CT_CheckBuffCharacterCnt : CConditionTask, IMemoryPackable<CT_CheckBuffCharacterCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBuffCharacterCntFormatter : MemoryPackFormatter<CT_CheckBuffCharacterCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffCharacterCnt value)
			{
				CT_CheckBuffCharacterCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffCharacterCnt value)
			{
				cfg.script.CT_CheckBuffCharacterCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(0)]
		public cfg.Board.ECellBuff BuffType;

		[fsSerializeAs("ip")]
		[LubanName("Ipid")]
		[MemoryPackOrder(1)]
		public cfg.ip_character.IPCharacterEnum Ipid;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(2)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(3)]
		public int Value;

		public const int __ID__ = -298116880;

		[MemoryPackConstructor]
		public CT_CheckBuffCharacterCnt()
		{
		}

		public CT_CheckBuffCharacterCnt(ByteBuf _buf)
			: base(_buf)
		{
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			Ipid = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckBuffCharacterCnt DeserializeCT_CheckBuffCharacterCnt(ByteBuf _buf)
		{
			return new CT_CheckBuffCharacterCnt(_buf);
		}

		public override int GetTypeId()
		{
			return -298116880;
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
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",BuffType:";
			array[3] = BuffType.ToString();
			array[4] = ",Ipid:";
			array[5] = Ipid.ToString();
			array[6] = ",CmpType:";
			array[7] = CmpType.ToString();
			array[8] = ",Value:";
			array[9] = Value.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckBuffCharacterCnt()
		{
			cfg.script.CT_CheckBuffCharacterCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2002_default;
			__obf_state_2002_6:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
				{
					goto __obf_state_2002_1;
				}
				return;
			__obf_state_2002_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffCharacterCnt[]>())
				{
					goto __obf_state_2002_0;
				}
				goto IL_009e;
			__obf_state_2002_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
				{
					goto __obf_state_2002_2;
				}
				goto IL_0108;
			__obf_state_2002_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2002_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				goto IL_004d;
			__obf_state_2002_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBuffCharacterCnt>())
				{
					goto __obf_state_2002_5;
				}
				goto IL_007f;
			__obf_state_2002_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffCharacterCnt[]>)(new ArrayFormatter<CT_CheckBuffCharacterCnt>()));
				goto IL_009e;
			__obf_state_2002_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2002_3;
				}
				goto IL_004d;
			__obf_state_2002_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_0108;
			__obf_state_2002_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBuffCharacterCnt>)(new CT_CheckBuffCharacterCntFormatter()));
					goto IL_007f;
				}
			IL_007f:
				goto __obf_state_2002_9;
			IL_004d:
				goto __obf_state_2002_4;
			IL_009e:
				goto __obf_state_2002_7;
			IL_0108:
				goto __obf_state_2002_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBuffCharacterCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.BuffType, in value.Ipid, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBuffCharacterCnt? value)
		{
			int num = 3;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.Board.ECellBuff buffType = default;
			cfg.ip_character.IPCharacterEnum ipid = default;
			ENumericCmpType cmpType = default;
			int value2 = default;
			int num2 = default;
			CT_CheckBuffCharacterCnt cT_CheckBuffCharacterCnt = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_084f;
				case 42:
					num = ((b <= b2) ? 22 : 30);
					break;
				case 41:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					ipid = value.Ipid;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_03e7;
				case 45:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_02e6;
				case 31:
					if (value != null)
					{
						goto IL_01ca;
					}
					goto IL_07b4;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0750;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBuffCharacterCnt)), ((b2)), ((b)));
					goto IL_085b;
				case 48:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					buffType = value.BuffType;
					ipid = value.Ipid;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_01ca;
				case 39:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_085b;
				case 25:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0843;
				case 15:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_05d7;
				case 6:
					value.Value = value2;
					goto IL_085b;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.Board.ECellBuff, cfg.ip_character.IPCharacterEnum, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out buffType, out ipid, out cmpType, out value2);
					goto IL_07b4;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_039c;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0750;
				case 18:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_039c;
				case 27:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06e9;
				case 1:
					value.Ipid = ipid;
					goto IL_084f;
				case 19:
					value.Invert = invert;
					goto IL_05d7;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.BuffType = buffType;
					value.Ipid = ipid;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_085b;
				case 52:
					value.CmpType = cmpType;
					goto IL_0843;
				case 7:
					value.Invert = invert;
					goto IL_03f2;
				case 38:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					buffType = (cfg.Board.ECellBuff)(0);
					ipid = (cfg.ip_character.IPCharacterEnum)(0);
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					value2 = 0;
					goto IL_03e7;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_0750;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0750;
				case 23:
					value = null;
					goto IL_085b;
				case 32:
					value.BuffType = buffType;
					goto IL_06e9;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 6)
					{
					}
					goto IL_0750;
				case 0:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03f2;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e6;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0750;
				case 51:
					value = new CT_CheckBuffCharacterCnt();
					num = ((!MemoryPackSerializer.release) ? 18 : 45);
					break;
				case 40:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_085b;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0750;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 14;
					}
					else
					{
						num = 23;
					}
					break;
				case 34:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_075c;
				case 35:
					value.CmpType = cmpType;
					goto IL_075c;
				case 12:
					num = ((value == null) ? 10 : 48);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0750;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0750;
				case 17:
				{
					CT_CheckBuffCharacterCnt? obj = value;
					if (obj == null)
					{
						cT_CheckBuffCharacterCnt = obj;
						num = 44;
					}
					else
					{
						cT_CheckBuffCharacterCnt = obj;
						num = 33;
					}
					break;
				}
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0750;
				case 14:
					b2 = (byte)num2;
					num = ((b != b2) ? 42 : 12);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0750;
				case 44:
					return;
				case 46:
					value.BuffType = buffType;
					goto IL_03b7;
				case 47:
					value.Value = value2;
					goto IL_085b;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 6;
					goto IL_0750;
				case 43:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0109;
				case 22:
					num = ((value != null) ? 41 : 38);
					break;
				case 50:
					value.Ipid = ipid;
					goto IL_0109;
				case 26:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_03b7;
				case 33:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBuffCharacterCnt)).OnAfterDeserialize();
						return;
					}
					IL_0750:
					num = 31;
					break;
					IL_06e9:
					num = 43;
					break;
					IL_0109:
					num = 25;
					break;
					IL_03b7:
					num = 11;
					break;
					IL_02e6:
					num = 15;
					break;
					IL_039c:
					num = 0;
					break;
					IL_03e7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 20);
						break;
					}
					goto IL_0750;
					IL_05d7:
					num = 26;
					break;
					IL_075c:
					num = 39;
					break;
					IL_0843:
					num = 40;
					break;
					IL_085b:
					num = 17;
					break;
					IL_084f:
					num = 34;
					break;
					IL_01ca:
					num = 5;
					break;
					IL_07b4:
					num = 51;
					break;
					IL_03f2:
					num = 27;
					break;
				}
			}
		}
	}
}
