namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitBeHurt : ActionTask, IMemoryPackable<WaitBeHurt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitBeHurtFormatter : MemoryPackFormatter<WaitBeHurt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitBeHurt value)
			{
				WaitBeHurt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitBeHurt value)
			{
				WaitBeHurt.Deserialize(ref reader, ref value);
			}
		}

		public BattleScriptComponent battleSpt;

		public bool bSpIdel;

		public EInputKey fakeAtkKey;

		public CompactStatus finishStatus = (CompactStatus)(1);

		public TeamEntity target;

		public TeamEntity team;

		protected override string info => "Input : Wait Be Hurt.";

		static WaitBeHurt()
		{
			WaitBeHurt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2318_default;
			__obf_state_2318_0:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitBeHurt[]>())
				{
					goto __obf_state_2318_1;
				}
				return;
			__obf_state_2318_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitBeHurt[]>)(new ArrayFormatter<WaitBeHurt>()));
				return;
			__obf_state_2318_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitBeHurt>())
				{
					goto __obf_state_2318_2;
				}
				goto IL_0034;
			__obf_state_2318_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitBeHurt>)(new WaitBeHurtFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_2318_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitBeHurt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitBeHurt? value)
		{
			int num = 21;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			WaitBeHurt waitBeHurt = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 10:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0327;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ab;
				case 3:
					value = null;
					goto IL_02ab;
				case 15:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0327;
				case 5:
					num = ((value == null) ? 0 : 19);
					break;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(WaitBeHurt)), ((b2)), ((b)));
					goto IL_02ab;
				case 14:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02ca;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					goto IL_019e;
				case 22:
					if (value == null)
					{
						goto IL_0193;
					}
					goto IL_02ca;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_02ab;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0193;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 15);
					}
					else
					{
						num = 3;
					}
					break;
				case 16:
					value = new WaitBeHurt();
					num = (MemoryPackSerializer.release ? 7 : 13);
					break;
				case 18:
					return;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_00b1;
				case 7:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_02ab;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_00b1;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 17);
					break;
				case 17:
					num = ((b > b2) ? 6 : 5);
					break;
				case 19:
					isUserDisabled = value._isUserDisabled;
					goto IL_019e;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ab;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_02ab;
				case 9:
				{
					WaitBeHurt? obj = value;
					if (obj == null)
					{
						waitBeHurt = obj;
						num = 18;
					}
					else
					{
						waitBeHurt = obj;
						num = 8;
					}
					break;
				}
				case 12:
					num = ((value != null) ? 14 : 4);
					break;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(waitBeHurt)).OnAfterDeserialize();
						return;
					}
					IL_0193:
					num = 16;
					break;
					IL_019e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 23);
						break;
					}
					goto IL_00b1;
					IL_02ab:
					num = 9;
					break;
					IL_00b1:
					num = 22;
					break;
					IL_02ca:
					num = 1;
					break;
					IL_0327:
					num3 = num2;
					num = 20;
					break;
				}
			}
		}
	}
}
