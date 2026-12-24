namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("立即关闭大拼刀开场UI", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("立即隐藏大拼刀开场界面，停止阶段流程，不等待剩余动画。未打开时不执行任何操作。", "")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CloseBattleAgainstOpening : SimpleTask, IMemoryPackable<AT_CloseBattleAgainstOpening>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_CloseBattleAgainstOpeningFormatter : MemoryPackFormatter<AT_CloseBattleAgainstOpening>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseBattleAgainstOpening value)
			{
				AT_CloseBattleAgainstOpening.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CloseBattleAgainstOpening value)
			{
				AT_CloseBattleAgainstOpening.Deserialize(ref reader, ref value);
			}
		}

		static AT_CloseBattleAgainstOpening()
		{
			AT_CloseBattleAgainstOpening.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseBattleAgainstOpening[]>)(new ArrayFormatter<AT_CloseBattleAgainstOpening>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseBattleAgainstOpening[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseBattleAgainstOpening>)(new AT_CloseBattleAgainstOpeningFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseBattleAgainstOpening>())
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseBattleAgainstOpening? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CloseBattleAgainstOpening? value)
		{
			int num = 7;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			AT_CloseBattleAgainstOpening aT_CloseBattleAgainstOpening = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					isUserDisabled = value._isUserDisabled;
					goto IL_0311;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0125;
				case 13:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0311;
				case 5:
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0183;
				case 18:
					value = null;
					goto IL_0306;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0306;
				case 16:
					if (value == null)
					{
						goto IL_0183;
					}
					goto IL_02e5;
				case 2:
					value = new AT_CloseBattleAgainstOpening();
					num = (MemoryPackSerializer.release ? 8 : 9);
					break;
				case 17:
					num = ((value == null) ? 13 : 12);
					break;
				case 20:
					num = ((b <= b2) ? 17 : 24);
					break;
				case 8:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0306;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_02e5;
				case 4:
					num2 = 1;
					goto IL_0327;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CloseBattleAgainstOpening)), ((b2)), ((b)));
					goto IL_0306;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0306;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0306;
				case 19:
					b2 = (byte)num3;
					num = ((b == b2) ? 22 : 20);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0125;
				case 22:
					num = ((value == null) ? 6 : 15);
					break;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_0306;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 4 : 23);
					}
					else
					{
						num = 18;
					}
					break;
				case 10:
				{
					AT_CloseBattleAgainstOpening? obj = value;
					if (obj == null)
					{
						aT_CloseBattleAgainstOpening = obj;
						num = 5;
					}
					else
					{
						aT_CloseBattleAgainstOpening = obj;
						num = 11;
					}
					break;
				}
				case 23:
					num2 = 1;
					goto IL_0327;
				case 11:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CloseBattleAgainstOpening)).OnAfterDeserialize();
						return;
					}
					IL_0311:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 0);
						break;
					}
					goto IL_0125;
					IL_0125:
					num = 16;
					break;
					IL_02e5:
					num = 21;
					break;
					IL_0306:
					num = 10;
					break;
					IL_0327:
					num3 = num2;
					num = 19;
					break;
					IL_0183:
					num = 2;
					break;
				}
			}
		}
	}
}
