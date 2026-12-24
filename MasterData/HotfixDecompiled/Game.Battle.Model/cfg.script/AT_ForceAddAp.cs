namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("增加AP", 0)]
	public class AT_ForceAddAp : CActionTask, IMemoryPackable<AT_ForceAddAp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ForceAddApFormatter : MemoryPackFormatter<AT_ForceAddAp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceAddAp value)
			{
				AT_ForceAddAp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ForceAddAp value)
			{
				cfg.script.AT_ForceAddAp.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ap")]
		[LubanName("ap")]
		[MemoryPackOrder(0)]
		public int Ap;

		public const int __ID__ = 99279950;

		[MemoryPackConstructor]
		public AT_ForceAddAp()
		{
		}

		public AT_ForceAddAp(ByteBuf _buf)
			: base(_buf)
		{
			Ap = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_ForceAddAp DeserializeAT_ForceAddAp(ByteBuf _buf)
		{
			return new AT_ForceAddAp(_buf);
		}

		public override int GetTypeId()
		{
			return 99279950;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Ap:" + Ap + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_ForceAddAp()
		{
			cfg.script.AT_ForceAddAp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1997_default;
			__obf_state_1997_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ForceAddAp[]>)(new ArrayFormatter<AT_ForceAddAp>()));
				return;
			__obf_state_1997_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ForceAddAp>)(new AT_ForceAddApFormatter()));
				goto IL_002f;
			__obf_state_1997_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ForceAddAp[]>())
				{
					goto __obf_state_1997_1;
				}
				return;
			__obf_state_1997_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ForceAddAp>())
					{
						goto __obf_state_1997_0;
					}
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_1997_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceAddAp? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Ap);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ForceAddAp? value)
		{
			int num = 14;
			byte b2 = default;
			int ap = default;
			bool isUserDisabled = default;
			byte b = default;
			AT_ForceAddAp aT_ForceAddAp = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((value == null) ? 20 : 2);
					break;
				case 1:
					if (2 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_03a7;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0300;
				case 24:
					value = null;
					goto IL_03a7;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					if (b2 != 2)
					{
					}
					goto IL_00d3;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 15;
						break;
					}
					goto IL_00d3;
				case 26:
					value.Ap = ap;
					goto IL_03a7;
				case 2:
					isUserDisabled = value._isUserDisabled;
					ap = value.Ap;
					goto IL_018b;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 19;
						break;
					}
					goto IL_00d3;
				case 8:
					return;
				case 12:
					value.Ap = ap;
					goto IL_03a7;
				case 5:
					num = ((b2 <= b) ? 7 : 17);
					break;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.Ap = ap;
					goto IL_03a7;
				case 10:
					isUserDisabled = value._isUserDisabled;
					ap = value.Ap;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					goto IL_01dc;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_024c;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out ap);
					goto IL_00a9;
				case 21:
					if (2 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_03a7;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0300;
				case 6:
					num = ((value != null) ? 10 : 28);
					break;
				case 9:
				{
					AT_ForceAddAp? obj = value;
					if (obj == null)
					{
						aT_ForceAddAp = obj;
						num = 8;
					}
					else
					{
						aT_ForceAddAp = obj;
						num = 18;
					}
					break;
				}
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					_ = 2;
					goto IL_00d3;
				case 4:
					if (value == null)
					{
						goto IL_00a9;
					}
					goto IL_01dc;
				case 22:
					b = (byte)num2;
					num = ((b2 != b) ? 5 : 6);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 24;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 22;
					break;
				case 16:
					if ((1) <= b2)
					{
						num = 13;
						break;
					}
					goto IL_024c;
				case 20:
					isUserDisabled = (byte)(0) != 0;
					ap = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018b;
				case 3:
					value = new AT_ForceAddAp();
					num = (MemoryPackSerializer.release ? 16 : 11);
					break;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ForceAddAp)), ((b)), ((b2)));
					goto IL_03a7;
				case 18:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ForceAddAp)).OnAfterDeserialize();
						return;
					}
					IL_00d3:
					num = 4;
					break;
					IL_018b:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 27);
						break;
					}
					goto IL_00d3;
					IL_03a7:
					num = 9;
					break;
					IL_0300:
					num = 21;
					break;
					IL_00a9:
					num = 3;
					break;
					IL_024c:
					num = 1;
					break;
					IL_01dc:
					num = 0;
					break;
				}
			}
		}
	}
}
