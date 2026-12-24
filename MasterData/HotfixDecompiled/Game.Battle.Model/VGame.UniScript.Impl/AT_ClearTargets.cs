namespace VGame.UniScript.Impl
{
	[Name("清空目标", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_ClearTargets : SimpleTask, IMemoryPackable<AT_ClearTargets>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ClearTargetsFormatter : MemoryPackFormatter<AT_ClearTargets>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ClearTargets value)
			{
				AT_ClearTargets.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ClearTargets value)
			{
				AT_ClearTargets.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("clearAttackedTargets")]
		[MemoryPackOrder(0)]
		public bool clearAttackedTargets;

		[fsSerializeAs("clearParryAttackedTargets")]
		[MemoryPackOrder(1)]
		public bool clearParryAttackedTargets;

		[fsSerializeAs("clearFakeAttackedTargets")]
		[MemoryPackOrder(2)]
		public bool clearFakeAttackedTargets;

		static AT_ClearTargets()
		{
			AT_ClearTargets.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2267_default;
			__obf_state_2267_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ClearTargets[]>)(new ArrayFormatter<AT_ClearTargets>()));
				return;
			__obf_state_2267_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ClearTargets>)(new AT_ClearTargetsFormatter()));
				goto IL_0037;
			__obf_state_2267_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ClearTargets[]>())
				{
					goto __obf_state_2267_2;
				}
				return;
			__obf_state_2267_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ClearTargets>())
					{
						goto __obf_state_2267_0;
					}
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_2267_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ClearTargets? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.clearAttackedTargets, in value.clearParryAttackedTargets, in value.clearFakeAttackedTargets);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ClearTargets? value)
		{
			int num = 22;
			byte b = default;
			bool flag3 = default;
			bool flag2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			byte b2 = default;
			int num3 = default;
			AT_ClearTargets aT_ClearTargets = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 31:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0350;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0582;
				case 39:
					value.clearAttackedTargets = flag2;
					goto IL_0525;
				case 17:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_00cf;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_053a;
				case 2:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0496;
				case 37:
					value.clearParryAttackedTargets = flag3;
					goto IL_0496;
				case 5:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_00cf;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0582;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0546;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, bool>(out isUserDisabled, out flag2, out flag3, out flag);
					goto IL_067c;
				case 29:
					num = ((value == null) ? 18 : 12);
					break;
				case 33:
					isUserDisabled = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_03a2;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0582;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0582;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.clearAttackedTargets = flag2;
					value.clearParryAttackedTargets = flag3;
					value.clearFakeAttackedTargets = flag;
					goto IL_00cf;
				case 6:
					value.clearAttackedTargets = flag2;
					goto IL_0350;
				case 11:
					num = ((b <= b2) ? 20 : 41);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 30);
					}
					else
					{
						num = 7;
					}
					break;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ClearTargets)), ((b2)), ((b)));
					goto IL_00cf;
				case 28:
					value.clearFakeAttackedTargets = flag;
					goto IL_00cf;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0546;
				case 34:
					value = new AT_ClearTargets();
					num = (MemoryPackSerializer.release ? 21 : 23);
					break;
				case 20:
					num = ((value != null) ? 8 : 33);
					break;
				case 12:
					isUserDisabled = value._isUserDisabled;
					flag2 = value.clearAttackedTargets;
					flag3 = value.clearParryAttackedTargets;
					flag = value.clearFakeAttackedTargets;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_059e;
				case 0:
					return;
				case 27:
					num2 = 4;
					goto IL_0688;
				case 21:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_053a;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0582;
				case 14:
					b2 = (byte)num3;
					num = ((b == b2) ? 29 : 11);
					break;
				case 7:
					value = null;
					goto IL_00cf;
				case 10:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0525;
				case 3:
					if (value != null)
					{
						goto IL_059e;
					}
					goto IL_067c;
				case 30:
					num2 = 4;
					goto IL_0688;
				case 13:
				{
					AT_ClearTargets? obj = value;
					if (obj == null)
					{
						aT_ClearTargets = obj;
						num = 0;
					}
					else
					{
						aT_ClearTargets = obj;
						num = 1;
					}
					break;
				}
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0582;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0582;
				case 24:
					value.clearParryAttackedTargets = flag3;
					goto IL_0374;
				case 15:
					value.clearFakeAttackedTargets = flag;
					goto IL_00cf;
				case 42:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0374;
				case 8:
					isUserDisabled = value._isUserDisabled;
					flag2 = value.clearAttackedTargets;
					flag3 = value.clearParryAttackedTargets;
					flag = value.clearFakeAttackedTargets;
					goto IL_03a2;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0582;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ClearTargets)).OnAfterDeserialize();
						return;
					}
					IL_03a2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 19);
						break;
					}
					goto IL_0582;
					IL_0374:
					num = 17;
					break;
					IL_053a:
					num = 10;
					break;
					IL_00cf:
					num = 13;
					break;
					IL_067c:
					num = 34;
					break;
					IL_0688:
					num3 = num2;
					num = 14;
					break;
					IL_059e:
					num = 4;
					break;
					IL_0525:
					num = 2;
					break;
					IL_0546:
					num = 31;
					break;
					IL_0350:
					num = 42;
					break;
					IL_0582:
					num = 3;
					break;
					IL_0496:
					num = 5;
					break;
				}
			}
		}
	}
}
