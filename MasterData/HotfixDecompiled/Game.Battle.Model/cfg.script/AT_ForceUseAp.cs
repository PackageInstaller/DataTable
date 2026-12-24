namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("消耗AP", 0)]
	public class AT_ForceUseAp : CActionTask, IMemoryPackable<AT_ForceUseAp>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ForceUseApFormatter : MemoryPackFormatter<AT_ForceUseAp>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceUseAp value)
			{
				AT_ForceUseAp.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ForceUseAp value)
			{
				cfg.script.AT_ForceUseAp.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ap")]
		[LubanName("ap")]
		[MemoryPackOrder(0)]
		public int Ap;

		public const int __ID__ = 118198196;

		[MemoryPackConstructor]
		public AT_ForceUseAp()
		{
		}

		public AT_ForceUseAp(ByteBuf _buf)
			: base(_buf)
		{
			Ap = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_ForceUseAp DeserializeAT_ForceUseAp(ByteBuf _buf)
		{
			return new AT_ForceUseAp(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1821108887), (-1702910691));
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

		static AT_ForceUseAp()
		{
			cfg.script.AT_ForceUseAp.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ForceUseAp[]>)(new ArrayFormatter<AT_ForceUseAp>()));
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ForceUseAp[]>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ForceUseAp>())
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ForceUseAp>)(new AT_ForceUseApFormatter()));
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceUseAp? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ForceUseAp? value)
		{
			int num = 27;
			int ap = default;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			AT_ForceUseAp aT_ForceUseAp = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					if (b != 2)
					{
					}
					goto IL_0121;
				case 16:
					isUserDisabled = value._isUserDisabled;
					ap = value.Ap;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					goto IL_038c;
				case 18:
					num = ((b > b2) ? 3 : 25);
					break;
				case 7:
					value.Ap = ap;
					goto IL_0298;
				case 21:
					value.Ap = ap;
					goto IL_0298;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out ap);
					_ = 2;
					goto IL_0121;
				case 12:
					if (value == null)
					{
						goto IL_00e0;
					}
					goto IL_038c;
				case 22:
					num = ((value != null) ? 16 : 5);
					break;
				case 4:
					value = new AT_ForceUseAp();
					num = (MemoryPackSerializer.release ? 23 : 17);
					break;
				case 9:
					isUserDisabled = (byte)(0) != 0;
					ap = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020c;
				case 2:
					isUserDisabled = value._isUserDisabled;
					ap = value.Ap;
					goto IL_020c;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b0;
				case 23:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_02b0;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 0;
					break;
				case 17:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_027f;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.Ap = ap;
					goto IL_0298;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out ap);
					goto IL_00e0;
				case 10:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0298;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0121;
				case 25:
					num = ((value != null) ? 2 : 9);
					break;
				case 19:
				{
					AT_ForceUseAp? obj = value;
					if (obj == null)
					{
						aT_ForceUseAp = obj;
						num = 1;
					}
					else
					{
						aT_ForceUseAp = obj;
						num = 11;
					}
					break;
				}
				case 26:
					value = null;
					goto IL_0298;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ForceUseAp)), ((b2)), ((b)));
					goto IL_0298;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_027f;
				case 0:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 18);
					break;
				case 28:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0298;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0121;
				case 11:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ForceUseAp)).OnAfterDeserialize();
						return;
					}
					IL_02b0:
					num = 28;
					break;
					IL_020c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 14);
						break;
					}
					goto IL_0121;
					IL_0298:
					num = 19;
					break;
					IL_0121:
					num = 12;
					break;
					IL_027f:
					num = 10;
					break;
					IL_038c:
					num = 6;
					break;
					IL_00e0:
					num = 4;
					break;
				}
			}
		}
	}
}
