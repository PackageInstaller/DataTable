namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较队伍人数", 0)]
	public class CT_CompareTeamMemberNum : CConditionTask, IMemoryPackable<CT_CompareTeamMemberNum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareTeamMemberNumFormatter : MemoryPackFormatter<CT_CompareTeamMemberNum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNum value)
			{
				CT_CompareTeamMemberNum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNum value)
			{
				cfg.script.CT_CompareTeamMemberNum.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(0)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(1)]
		public int Value;

		public const int __ID__ = 574792405;

		[MemoryPackConstructor]
		public CT_CompareTeamMemberNum()
		{
		}

		public CT_CompareTeamMemberNum(ByteBuf _buf)
			: base(_buf)
		{
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CompareTeamMemberNum DeserializeCT_CompareTeamMemberNum(ByteBuf _buf)
		{
			return new CT_CompareTeamMemberNum(_buf);
		}

		public override int GetTypeId()
		{
			return 574792405;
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
			string[] array = new string[7];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",CmpType:";
			array[3] = CmpType.ToString();
			array[4] = ",Value:";
			array[5] = Value.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareTeamMemberNum()
		{
			cfg.script.CT_CompareTeamMemberNum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNum>())
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNum[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNum>)(new CT_CompareTeamMemberNumFormatter()));
					goto IL_0050;
				case 3:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNum[]>)(new ArrayFormatter<CT_CompareTeamMemberNum>()));
						break;
					}
					IL_0050:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNum? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.CmpType, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNum? value)
		{
			int num = 9;
			bool isUserDisabled = default;
			bool invert = default;
			ENumericCmpType cmpType = default;
			int value2 = default;
			byte b = default;
			CT_CompareTeamMemberNum cT_CompareTeamMemberNum = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_032d;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_0265;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 38 : 21);
					}
					else
					{
						num = 1;
					}
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 4;
					goto IL_0575;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0575;
				case 22:
					num = ((value == null) ? 40 : 30);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0575;
				case 16:
				{
					CT_CompareTeamMemberNum? obj = value;
					if (obj == null)
					{
						cT_CompareTeamMemberNum = obj;
						num = 25;
					}
					else
					{
						cT_CompareTeamMemberNum = obj;
						num = 19;
					}
					break;
				}
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0605;
				case 17:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0259;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					value2 = 0;
					goto IL_032d;
				case 13:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04a5;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0575;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareTeamMemberNum)), ((b2)), ((b)));
					goto IL_0605;
				case 27:
					value.Invert = invert;
					goto IL_04c2;
				case 39:
					value.CmpType = cmpType;
					goto IL_04a5;
				case 32:
					value.CmpType = cmpType;
					goto IL_0259;
				case 15:
					if (value != null)
					{
						goto IL_0544;
					}
					goto IL_0569;
				case 3:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 22);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out cmpType, out value2);
					goto IL_0569;
				case 30:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_0544;
				case 36:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04c2;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_0605;
				case 10:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_067c;
				case 42:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0605;
				case 0:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0265;
				case 35:
					value.Value = value2;
					goto IL_0605;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0575;
				case 25:
					return;
				case 20:
					num = ((b <= b2) ? 11 : 24);
					break;
				case 21:
					num2 = 4;
					goto IL_0688;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0575;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0575;
				case 1:
					value = null;
					goto IL_0605;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_067c;
				case 29:
					value.Value = value2;
					goto IL_0605;
				case 23:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_04ce;
				case 38:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0688;
				case 11:
					num = ((value == null) ? 28 : 18);
					break;
				case 6:
					value.Invert = invert;
					goto IL_04ce;
				case 7:
					value = new CT_CompareTeamMemberNum();
					num = (MemoryPackSerializer.release ? 10 : 0);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 4)
					{
					}
					goto IL_0575;
				case 19:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareTeamMemberNum)).OnAfterDeserialize();
						return;
					}
					IL_04a5:
					num = 12;
					break;
					IL_04ce:
					num = 17;
					break;
					IL_0259:
					num = 42;
					break;
					IL_0688:
					num3 = num2;
					num = 3;
					break;
					IL_0605:
					num = 16;
					break;
					IL_0265:
					num = 23;
					break;
					IL_067c:
					num = 36;
					break;
					IL_032d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 8);
						break;
					}
					goto IL_0575;
					IL_0544:
					num = 5;
					break;
					IL_0569:
					num = 7;
					break;
					IL_04c2:
					num = 13;
					break;
					IL_0575:
					num = 15;
					break;
				}
			}
		}
	}
}
