namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测芯盒逻辑", 0)]
	public class CT_CheckBoardLogic : CConditionTask, IMemoryPackable<CT_CheckBoardLogic>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckBoardLogicFormatter : MemoryPackFormatter<CT_CheckBoardLogic>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBoardLogic value)
			{
				CT_CheckBoardLogic.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckBoardLogic value)
			{
				cfg.script.CT_CheckBoardLogic.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ct")]
		[LubanName("cmpType")]
		[MemoryPackOrder(0)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(1)]
		public int Value;

		public const int __ID__ = -1926997675;

		[MemoryPackConstructor]
		public CT_CheckBoardLogic()
		{
		}

		public CT_CheckBoardLogic(ByteBuf _buf)
			: base(_buf)
		{
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckBoardLogic DeserializeCT_CheckBoardLogic(ByteBuf _buf)
		{
			return new CT_CheckBoardLogic(_buf);
		}

		public override int GetTypeId()
		{
			return -1926997675;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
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

		static CT_CheckBoardLogic()
		{
			cfg.script.CT_CheckBoardLogic.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBoardLogic>())
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckBoardLogic[]>())
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBoardLogic>)(new CT_CheckBoardLogicFormatter()));
					goto IL_0055;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckBoardLogic[]>)(new ArrayFormatter<CT_CheckBoardLogic>()));
						break;
					}
					IL_0055:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckBoardLogic? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckBoardLogic? value)
		{
			int num = 4;
			byte b = default;
			ENumericCmpType cmpType = default;
			bool isUserDisabled = default;
			bool invert = default;
			int value2 = default;
			byte b2 = default;
			CT_CheckBoardLogic cT_CheckBoardLogic = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02b0;
				case 20:
					value.CmpType = cmpType;
					goto IL_028c;
				case 11:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_0298;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0464;
				case 34:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_01cf;
				case 2:
					if (value != null)
					{
						goto IL_0298;
					}
					goto IL_03dd;
				case 12:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_019f;
				case 41:
					num = ((b > b2) ? 27 : 0);
					break;
				case 29:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_028c;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_04ea;
				case 30:
					value = null;
					goto IL_01cf;
				case 14:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_066d;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0464;
				case 25:
					value.Value = value2;
					goto IL_01cf;
				case 36:
					num2 = 4;
					goto IL_066d;
				case 5:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					cmpType = (ENumericCmpType)(0);
					value2 = 0;
					goto IL_0429;
				case 19:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02da;
				case 7:
				{
					CT_CheckBoardLogic? obj = value;
					if (obj == null)
					{
						cT_CheckBoardLogic = obj;
						num = 28;
					}
					else
					{
						cT_CheckBoardLogic = obj;
						num = 8;
					}
					break;
				}
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0464;
				case 32:
					value.Invert = invert;
					goto IL_02b0;
				case 38:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					cmpType = value.CmpType;
					value2 = value.Value;
					goto IL_0429;
				case 0:
					num = ((value == null) ? 5 : 38);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 4;
					goto IL_0464;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0464;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckBoardLogic)), ((b2)), ((b)));
					goto IL_01cf;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 14);
					}
					else
					{
						num = 30;
					}
					break;
				case 37:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_01cf;
				case 21:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_01c3;
				case 17:
					value = new CT_CheckBoardLogic();
					num = ((!MemoryPackSerializer.release) ? 21 : 13);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.CmpType = cmpType;
					value.Value = value2;
					goto IL_01cf;
				case 35:
					value.CmpType = cmpType;
					goto IL_02da;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0464;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0464;
				case 6:
					value.Invert = invert;
					goto IL_019f;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0464;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 42 : 41);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ENumericCmpType, int>(out isUserDisabled, out invert, out cmpType, out value2);
					goto IL_03dd;
				case 42:
					num = ((value != null) ? 11 : 23);
					break;
				case 13:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_04ea;
				case 15:
					value.Value = value2;
					goto IL_01cf;
				case 28:
					return;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c3;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckBoardLogic)).OnAfterDeserialize();
						return;
					}
					IL_02b0:
					num = 29;
					break;
					IL_0464:
					num = 2;
					break;
					IL_066d:
					num3 = num2;
					num = 1;
					break;
					IL_04ea:
					num = 12;
					break;
					IL_01c3:
					num = 10;
					break;
					IL_0298:
					num = 16;
					break;
					IL_028c:
					num = 37;
					break;
					IL_019f:
					num = 19;
					break;
					IL_03dd:
					num = 17;
					break;
					IL_02da:
					num = 34;
					break;
					IL_0429:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 22);
						break;
					}
					goto IL_0464;
					IL_01cf:
					num = 7;
					break;
				}
			}
		}
	}
}
