namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	[Name("傀儡攻击状态", 0)]
	public class PuppetAttackStateAction : ActionTask, IMemoryPackable<PuppetAttackStateAction>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PuppetAttackStateActionFormatter : MemoryPackFormatter<PuppetAttackStateAction>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PuppetAttackStateAction value)
			{
				PuppetAttackStateAction.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PuppetAttackStateAction value)
			{
				PuppetAttackStateAction.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("tid")]
		[MemoryPackOrder(0)]
		public int templateID;

		static PuppetAttackStateAction()
		{
			PuppetAttackStateAction.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2405_default;
			__obf_state_2405_3:
				if (!MemoryPackFormatterProvider.IsRegistered<PuppetAttackStateAction[]>())
				{
					goto __obf_state_2405_0;
				}
				return;
			__obf_state_2405_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PuppetAttackStateAction>)(new PuppetAttackStateActionFormatter()));
				goto IL_0034;
			__obf_state_2405_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PuppetAttackStateAction[]>)(new ArrayFormatter<PuppetAttackStateAction>()));
				return;
			__obf_state_2405_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<PuppetAttackStateAction>())
					{
						goto __obf_state_2405_2;
					}
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_2405_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PuppetAttackStateAction? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.templateID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PuppetAttackStateAction? value)
		{
			int num = 23;
			bool isUserDisabled = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			PuppetAttackStateAction puppetAttackStateAction = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 4;
						break;
					}
					goto IL_013f;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out num3);
					goto IL_033f;
				case 11:
					value.templateID = num3;
					goto IL_0122;
				case 2:
					value = null;
					goto IL_0122;
				case 21:
					num = ((value == null) ? 17 : 28);
					break;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_0157;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 1;
						break;
					}
					goto IL_013f;
				case 25:
					if (2 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0122;
				case 6:
					if (value != null)
					{
						goto IL_01d9;
					}
					goto IL_033f;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 2;
					goto IL_013f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 26;
					}
					else
					{
						num = 2;
					}
					break;
				case 5:
					value._isUserDisabled = isUserDisabled;
					value.templateID = num3;
					goto IL_0122;
				case 28:
					isUserDisabled = value._isUserDisabled;
					num3 = value.templateID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_01d9;
				case 0:
				{
					PuppetAttackStateAction? obj = value;
					if (obj == null)
					{
						puppetAttackStateAction = obj;
						num = 20;
					}
					else
					{
						puppetAttackStateAction = obj;
						num = 22;
					}
					break;
				}
				case 26:
					b = (byte)num2;
					num = ((b2 == b) ? 21 : 3);
					break;
				case 8:
					value = new PuppetAttackStateAction();
					num = ((!MemoryPackSerializer.release) ? 27 : 15);
					break;
				case 27:
					if ((1) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0091;
				case 16:
					num = ((value == null) ? 10 : 18);
					break;
				case 20:
					return;
				case 15:
					if ((1) <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0157;
				case 24:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0122;
				case 18:
					isUserDisabled = value._isUserDisabled;
					num3 = value.templateID;
					goto IL_00a9;
				case 9:
					value.templateID = num3;
					goto IL_0122;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 2)
					{
					}
					goto IL_013f;
				case 10:
					isUserDisabled = (byte)(0) != 0;
					num3 = 0;
					goto IL_00a9;
				case 3:
					num = ((b2 <= b) ? 16 : 13);
					break;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_0091;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PuppetAttackStateAction)), ((b)), ((b2)));
					goto IL_0122;
				case 22:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(puppetAttackStateAction)).OnAfterDeserialize();
						return;
					}
					IL_00a9:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 19);
						break;
					}
					goto IL_013f;
					IL_013f:
					num = 6;
					break;
					IL_0122:
					num = 0;
					break;
					IL_01d9:
					num = 5;
					break;
					IL_0091:
					num = 24;
					break;
					IL_033f:
					num = 8;
					break;
					IL_0157:
					num = 25;
					break;
				}
			}
		}
	}
}
