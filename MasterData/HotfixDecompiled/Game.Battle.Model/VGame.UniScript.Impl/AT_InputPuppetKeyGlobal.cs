namespace VGame.UniScript.Impl
{
	[Name("向全局傀儡输入按键", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InputPuppetKeyGlobal : SimpleTask, IMemoryPackable<AT_InputPuppetKeyGlobal>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InputPuppetKeyGlobalFormatter : MemoryPackFormatter<AT_InputPuppetKeyGlobal>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputPuppetKeyGlobal value)
			{
				AT_InputPuppetKeyGlobal.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InputPuppetKeyGlobal value)
			{
				AT_InputPuppetKeyGlobal.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("cid")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int puppetConfigId;

		[fsSerializeAs("t")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public bool isMyTeam = (byte)(1) != 0;

		[fsSerializeAs("vk")]
		[MemoryPackOrder(2)]
		[ArgIndex(2)]
		public EInputKey vKey;

		static AT_InputPuppetKeyGlobal()
		{
			AT_InputPuppetKeyGlobal.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputPuppetKeyGlobal>())
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_InputPuppetKeyGlobal[]>())
					{
						num = 4;
						continue;
					}
					goto IL_008d;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputPuppetKeyGlobal>)(new AT_InputPuppetKeyGlobalFormatter()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InputPuppetKeyGlobal[]>)(new ArrayFormatter<AT_InputPuppetKeyGlobal>()));
					goto IL_008d;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
						return;
					}
					IL_008d:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InputPuppetKeyGlobal? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.puppetConfigId, in value.isMyTeam, in value.vKey);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InputPuppetKeyGlobal? value)
		{
			int num = 0;
			byte b = default;
			bool isUserDisabled = default;
			int num2 = default;
			bool flag = default;
			EInputKey eInputKey = default;
			byte b2 = default;
			int num4 = default;
			AT_InputPuppetKeyGlobal aT_InputPuppetKeyGlobal = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 27:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_03d1;
				case 11:
					num = ((value == null) ? 14 : 24);
					break;
				case 21:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_069d;
				case 7:
					value._isUserDisabled = isUserDisabled;
					value.puppetConfigId = num2;
					value.isMyTeam = flag;
					value.vKey = eInputKey;
					goto IL_0162;
				case 18:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_062f;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0691;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0691;
				case 42:
					if (value == null)
					{
						goto IL_0422;
					}
					goto IL_0663;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0691;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InputPuppetKeyGlobal)), ((b2)), ((b)));
					goto IL_0162;
				case 31:
					num = ((b <= b2) ? 11 : 39);
					break;
				case 15:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_04bd;
				case 40:
					value.isMyTeam = flag;
					goto IL_03d1;
				case 29:
					value = null;
					goto IL_0162;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_00cb;
				case 9:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0162;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0691;
				case 34:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0162;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0691;
				case 1:
					value.isMyTeam = flag;
					goto IL_029f;
				case 30:
					value = new AT_InputPuppetKeyGlobal();
					num = (MemoryPackSerializer.release ? 18 : 13);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0691;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 21 : 16);
					}
					else
					{
						num = 29;
					}
					break;
				case 38:
					value.vKey = eInputKey;
					goto IL_0162;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_062f;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0691;
				case 33:
					value.puppetConfigId = num2;
					goto IL_0515;
				case 24:
					isUserDisabled = value._isUserDisabled;
					num2 = value.puppetConfigId;
					flag = value.isMyTeam;
					eInputKey = value.vKey;
					goto IL_0627;
				case 25:
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0691;
				case 2:
					b2 = (byte)num4;
					num = ((b == b2) ? 6 : 31);
					break;
				case 6:
					num = ((value != null) ? 19 : 28);
					break;
				case 16:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_069d;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, EInputKey>(out isUserDisabled, out num2, out flag, out eInputKey);
					goto IL_0422;
				case 14:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					eInputKey = (EInputKey)(0);
					goto IL_0627;
				case 22:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0515;
				case 19:
					isUserDisabled = value._isUserDisabled;
					num2 = value.puppetConfigId;
					flag = value.isMyTeam;
					eInputKey = value.vKey;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out eInputKey);
					goto IL_0663;
				case 17:
				{
					AT_InputPuppetKeyGlobal? obj = value;
					if (obj == null)
					{
						aT_InputPuppetKeyGlobal = obj;
						num = 25;
					}
					else
					{
						aT_InputPuppetKeyGlobal = obj;
						num = 32;
					}
					break;
				}
				case 3:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_029f;
				case 5:
					value.puppetConfigId = num2;
					goto IL_04bd;
				case 8:
					value.vKey = eInputKey;
					goto IL_0162;
				case 13:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_00cb;
				case 32:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InputPuppetKeyGlobal)).OnAfterDeserialize();
						return;
					}
					IL_00cb:
					num = 22;
					break;
					IL_04bd:
					num = 27;
					break;
					IL_0162:
					num = 17;
					break;
					IL_0627:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 41 : 37);
						break;
					}
					goto IL_0691;
					IL_069d:
					num4 = num3;
					num = 2;
					break;
					IL_0515:
					num = 3;
					break;
					IL_0663:
					num = 7;
					break;
					IL_0422:
					num = 30;
					break;
					IL_0691:
					num = 42;
					break;
					IL_029f:
					num = 34;
					break;
					IL_03d1:
					num = 9;
					break;
					IL_062f:
					num = 15;
					break;
				}
			}
		}
	}
}
