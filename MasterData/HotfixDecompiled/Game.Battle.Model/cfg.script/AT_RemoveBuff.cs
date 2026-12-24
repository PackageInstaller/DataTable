namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("删除Buff", 0)]
	public class AT_RemoveBuff : CActionTask, IMemoryPackable<AT_RemoveBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_RemoveBuffFormatter : MemoryPackFormatter<AT_RemoveBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RemoveBuff value)
			{
				AT_RemoveBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_RemoveBuff value)
			{
				cfg.script.AT_RemoveBuff.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("buffId")]
		[LubanName("buffId")]
		[MemoryPackOrder(0)]
		public int BuffId;

		public const int __ID__ = 1090732736;

		[MemoryPackConstructor]
		public AT_RemoveBuff()
		{
		}

		public AT_RemoveBuff(ByteBuf _buf)
			: base(_buf)
		{
			BuffId = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_RemoveBuff DeserializeAT_RemoveBuff(ByteBuf _buf)
		{
			return new AT_RemoveBuff(_buf);
		}

		public override int GetTypeId()
		{
			return 1090732736;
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
			return "{ BuffId:" + BuffId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_RemoveBuff()
		{
			cfg.script.AT_RemoveBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1998_default;
			__obf_state_1998_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_RemoveBuff>)(new AT_RemoveBuffFormatter()));
				goto IL_0048;
			__obf_state_1998_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_RemoveBuff[]>)(new ArrayFormatter<AT_RemoveBuff>()));
				return;
			__obf_state_1998_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_RemoveBuff[]>())
				{
					goto __obf_state_1998_0;
				}
				return;
			__obf_state_1998_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_RemoveBuff>())
					{
						goto __obf_state_1998_2;
					}
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_1998_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RemoveBuff? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.BuffId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_RemoveBuff? value)
		{
			int num = 28;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int buffId = default;
			int num2 = default;
			AT_RemoveBuff aT_RemoveBuff = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((b > b2) ? 12 : 8);
					break;
				case 15:
					num = ((value != null) ? 21 : 4);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.BuffId = buffId;
					goto IL_02aa;
				case 27:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02aa;
				case 19:
					value = null;
					goto IL_02aa;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					buffId = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029b;
				case 21:
					isUserDisabled = value._isUserDisabled;
					buffId = value.BuffId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					goto IL_0316;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_026e;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_00b3;
				case 24:
					if (value != null)
					{
						goto IL_0316;
					}
					goto IL_03d1;
				case 11:
					value.BuffId = buffId;
					goto IL_02aa;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 0);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					if (b != 2)
					{
					}
					goto IL_00b3;
				case 2:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_02aa;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_026e;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 20;
					}
					else
					{
						num = 19;
					}
					break;
				case 8:
					num = ((value != null) ? 9 : 18);
					break;
				case 6:
					return;
				case 7:
					value.BuffId = buffId;
					goto IL_02aa;
				case 10:
					value = new AT_RemoveBuff();
					num = (MemoryPackSerializer.release ? 3 : 25);
					break;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_02e2;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out buffId);
					goto IL_03d1;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					_ = 2;
					goto IL_00b3;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_RemoveBuff)), ((b2)), ((b)));
					goto IL_02aa;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 22;
						break;
					}
					goto IL_00b3;
				case 9:
					isUserDisabled = value._isUserDisabled;
					buffId = value.BuffId;
					goto IL_029b;
				case 26:
				{
					AT_RemoveBuff? obj = value;
					if (obj == null)
					{
						aT_RemoveBuff = obj;
						num = 6;
					}
					else
					{
						aT_RemoveBuff = obj;
						num = 5;
					}
					break;
				}
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_RemoveBuff)).OnAfterDeserialize();
						return;
					}
					IL_03d1:
					num = 10;
					break;
					IL_026e:
					num = 2;
					break;
					IL_0316:
					num = 16;
					break;
					IL_02aa:
					num = 26;
					break;
					IL_029b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 13 : 1);
						break;
					}
					goto IL_00b3;
					IL_02e2:
					num = 27;
					break;
					IL_00b3:
					num = 24;
					break;
				}
			}
		}
	}
}
