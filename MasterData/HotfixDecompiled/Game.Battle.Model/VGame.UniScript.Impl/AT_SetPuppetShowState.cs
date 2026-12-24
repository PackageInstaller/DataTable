namespace VGame.UniScript.Impl
{
	[Name("设置傀儡显示_隐藏", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPuppetShowState : SimpleTask, IMemoryPackable<AT_SetPuppetShowState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetPuppetShowStateFormatter : MemoryPackFormatter<AT_SetPuppetShowState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPuppetShowState value)
			{
				AT_SetPuppetShowState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPuppetShowState value)
			{
				AT_SetPuppetShowState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bs")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public bool bSelf = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("k")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public string key = "Def";

		[fsSerializeAs("b")]
		[MemoryPackOrder(2)]
		[ArgIndex(2)]
		public bool bShow;

		static AT_SetPuppetShowState()
		{
			AT_SetPuppetShowState.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPuppetShowState[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPuppetShowState>)(new AT_SetPuppetShowStateFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPuppetShowState[]>)(new ArrayFormatter<AT_SetPuppetShowState>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPuppetShowState>())
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPuppetShowState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bSelf);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.bShow);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPuppetShowState? value)
		{
			int num = 2;
			AT_SetPuppetShowState aT_SetPuppetShowState = default;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			bool flag2 = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 35:
				{
					AT_SetPuppetShowState? obj = value;
					if (obj == null)
					{
						aT_SetPuppetShowState = obj;
						num = 42;
					}
					else
					{
						aT_SetPuppetShowState = obj;
						num = 9;
					}
					break;
				}
				case 39:
					num = ((b > b2) ? 31 : 29);
					break;
				case 42:
					return;
				case 22:
					isUserDisabled = value._isUserDisabled;
					flag = value.bSelf;
					text = value.key;
					flag2 = value.bShow;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_05a1;
				case 30:
					num = ((value == null) ? 4 : 22);
					break;
				case 13:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03b3;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0241;
				case 28:
					value = null;
					goto IL_03b3;
				case 0:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_00cb;
				case 1:
					value.bSelf = flag;
					goto IL_028b;
				case 5:
					value.bShow = flag2;
					goto IL_03b3;
				case 12:
					value.key = text;
					goto IL_00cb;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0241;
				case 41:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_028b;
				case 25:
					num2 = 4;
					goto IL_069f;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_039b;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0241;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0241;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_039b;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_0241;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0205;
				case 10:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02cc;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0205;
				case 17:
					value.key = text;
					goto IL_02cc;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.bSelf = flag;
					value.key = text;
					value.bShow = flag2;
					goto IL_03b3;
				case 8:
					if (value == null)
					{
						goto IL_033e;
					}
					goto IL_05a1;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 4)
					{
					}
					goto IL_0241;
				case 6:
					value.bSelf = flag;
					goto IL_01eb;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0241;
				case 34:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 39);
					break;
				case 26:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_069f;
				case 15:
					value = new AT_SetPuppetShowState();
					num = ((!MemoryPackSerializer.release) ? 23 : 18);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 26 : 25);
					}
					else
					{
						num = 28;
					}
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_033e;
				case 37:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01eb;
				case 40:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03b3;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPuppetShowState)), ((b2)), ((b)));
					goto IL_03b3;
				case 27:
					value.bShow = flag2;
					goto IL_03b3;
				case 36:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					text = null;
					flag2 = (byte)(0) != 0;
					goto IL_0283;
				case 29:
					num = ((value == null) ? 36 : 21);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0241;
				case 21:
					isUserDisabled = value._isUserDisabled;
					flag = value.bSelf;
					text = value.key;
					flag2 = value.bShow;
					goto IL_0283;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPuppetShowState)).OnAfterDeserialize();
						return;
					}
					IL_039b:
					num = 37;
					break;
					IL_0283:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 3);
						break;
					}
					goto IL_0241;
					IL_069f:
					num3 = num2;
					num = 34;
					break;
					IL_028b:
					num = 0;
					break;
					IL_00cb:
					num = 40;
					break;
					IL_01eb:
					num = 10;
					break;
					IL_033e:
					num = 15;
					break;
					IL_02cc:
					num = 13;
					break;
					IL_0205:
					num = 41;
					break;
					IL_0241:
					num = 8;
					break;
					IL_05a1:
					num = 16;
					break;
					IL_03b3:
					num = 35;
					break;
				}
			}
		}
	}
}
