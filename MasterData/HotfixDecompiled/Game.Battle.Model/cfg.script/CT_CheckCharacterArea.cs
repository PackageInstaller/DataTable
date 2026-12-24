namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("角色卡放置位置", 0)]
	public class CT_CheckCharacterArea : CConditionTask, IMemoryPackable<CT_CheckCharacterArea>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCharacterAreaFormatter : MemoryPackFormatter<CT_CheckCharacterArea>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterArea value)
			{
				CT_CheckCharacterArea.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterArea value)
			{
				cfg.script.CT_CheckCharacterArea.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ip")]
		[LubanName("Ipid")]
		[MemoryPackOrder(0)]
		public cfg.ip_character.IPCharacterEnum Ipid;

		[fsSerializeAs("b")]
		[LubanName("BuffType")]
		[MemoryPackOrder(1)]
		public cfg.Board.ECellBuff BuffType;

		[fsSerializeAs("type")]
		[LubanName("type")]
		[MemoryPackOrder(2)]
		public EBoardArea Type;

		public const int __ID__ = 798192889;

		[MemoryPackConstructor]
		public CT_CheckCharacterArea()
		{
		}

		public CT_CheckCharacterArea(ByteBuf _buf)
			: base(_buf)
		{
			Ipid = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
			BuffType = (cfg.Board.ECellBuff)((ByteBuf)(_buf)).ReadInt();
			Type = (EBoardArea)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckCharacterArea DeserializeCT_CheckCharacterArea(ByteBuf _buf)
		{
			return new CT_CheckCharacterArea(_buf);
		}

		public override int GetTypeId()
		{
			return 798192889;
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",Ipid:";
			array[3] = Ipid.ToString();
			array[4] = ",BuffType:";
			array[5] = BuffType.ToString();
			array[6] = ",Type:";
			array[7] = Type.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCharacterArea()
		{
			cfg.script.CT_CheckCharacterArea.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2004_default;
			__obf_state_2004_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.ip_character.IPCharacterEnum>)(new UnmanagedFormatter<cfg.ip_character.IPCharacterEnum>()));
				goto IL_0127;
			__obf_state_2004_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
				{
					goto __obf_state_2004_9;
				}
				goto IL_00fd;
			__obf_state_2004_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				goto IL_00fd;
			__obf_state_2004_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.EBoardArea>)(new UnmanagedFormatter<EBoardArea>()));
				return;
			__obf_state_2004_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterArea[]>())
				{
					goto __obf_state_2004_7;
				}
				goto IL_00d6;
			__obf_state_2004_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.EBoardArea>())
				{
					goto __obf_state_2004_2;
				}
				return;
			__obf_state_2004_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterArea[]>)(new ArrayFormatter<CT_CheckCharacterArea>()));
				goto IL_00d6;
			__obf_state_2004_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCharacterArea>())
				{
					goto __obf_state_2004_6;
				}
				goto IL_0055;
			__obf_state_2004_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCharacterArea>)(new CT_CheckCharacterAreaFormatter()));
				goto IL_0055;
			__obf_state_2004_8:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.ip_character.IPCharacterEnum>())
					{
						goto __obf_state_2004_4;
					}
					goto IL_0127;
				}
			IL_0127:
				goto __obf_state_2004_1;
			IL_0055:
				goto __obf_state_2004_5;
			IL_00fd:
				goto __obf_state_2004_3;
			IL_00d6:
				goto __obf_state_2004_8;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCharacterArea? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Ipid, in value.BuffType, in value.Type);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCharacterArea? value)
		{
			int num = 30;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.ip_character.IPCharacterEnum ipid = default;
			cfg.Board.ECellBuff buffType = default;
			EBoardArea eBoardArea = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckCharacterArea cT_CheckCharacterArea = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.ip_character.IPCharacterEnum, cfg.Board.ECellBuff, cfg.script.EBoardArea>(out isUserDisabled, out invert, out ipid, out buffType, out eBoardArea);
					goto IL_060d;
				case 31:
					value = new CT_CheckCharacterArea();
					num = (MemoryPackSerializer.release ? 17 : 6);
					break;
				case 25:
					value.Invert = invert;
					goto IL_04ce;
				case 17:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0101;
				case 6:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0689;
				case 41:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0641;
				case 5:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_01c7;
				case 14:
					b2 = (byte)num2;
					num = ((b != b2) ? 2 : 18);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0195;
				case 13:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_074e;
				case 18:
					num = ((value != null) ? 40 : 4);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0195;
				case 38:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					eBoardArea = value.Type;
					goto IL_06a5;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0195;
				case 9:
					value.Type = eBoardArea;
					goto IL_01c7;
				case 34:
					value.BuffType = buffType;
					goto IL_0601;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 39;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 14;
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0195;
				case 44:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0601;
				case 10:
				{
					CT_CheckCharacterArea? obj = value;
					if (obj == null)
					{
						cT_CheckCharacterArea = obj;
						num = 16;
					}
					else
					{
						cT_CheckCharacterArea = obj;
						num = 28;
					}
					break;
				}
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0195;
				case 33:
					if (value != null)
					{
						goto IL_0442;
					}
					goto IL_060d;
				case 40:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					ipid = value.Ipid;
					buffType = value.BuffType;
					eBoardArea = value.Type;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out eBoardArea);
					goto IL_0442;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out eBoardArea);
					_ = 5;
					goto IL_0195;
				case 3:
					value.Type = eBoardArea;
					goto IL_01c7;
				case 20:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Ipid = ipid;
					value.BuffType = buffType;
					value.Type = eBoardArea;
					goto IL_01c7;
				case 16:
					return;
				case 27:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04c2;
				case 24:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01c7;
				case 42:
					num = ((value == null) ? 8 : 38);
					break;
				case 2:
					num = ((b > b2) ? 21 : 42);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.EBoardArea>(out eBoardArea);
					if (b != 5)
					{
					}
					goto IL_0195;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.ip_character.IPCharacterEnum>(out ipid);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_0195;
				case 12:
					value.BuffType = buffType;
					goto IL_074e;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0689;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 45;
						break;
					}
					goto IL_0195;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					ipid = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					buffType = (cfg.Board.ECellBuff)(0);
					eBoardArea = (EBoardArea)(0);
					goto IL_06a5;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCharacterArea)), ((b2)), ((b)));
					goto IL_01c7;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out buffType);
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0195;
				case 43:
					value._isUserDisabled = isUserDisabled;
					goto IL_0101;
				case 15:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_04ce;
				case 39:
					value = null;
					goto IL_01c7;
				case 29:
					value.Ipid = ipid;
					goto IL_0641;
				case 22:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06ea;
				case 26:
					value.Invert = invert;
					goto IL_04c2;
				case 32:
					value.Ipid = ipid;
					goto IL_06ea;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCharacterArea)).OnAfterDeserialize();
						return;
					}
					IL_06ea:
					num = 44;
					break;
					IL_06a5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 11);
						break;
					}
					goto IL_0195;
					IL_0641:
					num = 13;
					break;
					IL_0689:
					num = 15;
					break;
					IL_04c2:
					num = 41;
					break;
					IL_0442:
					num = 20;
					break;
					IL_074e:
					num = 24;
					break;
					IL_060d:
					num = 31;
					break;
					IL_0195:
					num = 33;
					break;
					IL_0101:
					num = 27;
					break;
					IL_04ce:
					num = 22;
					break;
					IL_0601:
					num = 5;
					break;
					IL_01c7:
					num = 10;
					break;
				}
			}
		}
	}
}
