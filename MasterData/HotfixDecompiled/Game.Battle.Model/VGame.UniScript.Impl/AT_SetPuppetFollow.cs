namespace VGame.UniScript.Impl
{
	[Name("傀儡登场切换", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetPuppetFollow : SimpleTask, IMemoryPackable<AT_SetPuppetFollow>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetPuppetFollowFormatter : MemoryPackFormatter<AT_SetPuppetFollow>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPuppetFollow value)
			{
				AT_SetPuppetFollow.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetPuppetFollow value)
			{
				AT_SetPuppetFollow.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key;

		[fsSerializeAs("m")]
		[MemoryPackOrder(1)]
		public EPuppetFollowMode mode;

		static AT_SetPuppetFollow()
		{
			AT_SetPuppetFollow.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2304_default;
			__obf_state_2304_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPuppetFollow[]>)(new ArrayFormatter<AT_SetPuppetFollow>()));
				goto IL_008a;
			__obf_state_2304_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetPuppetFollow>)(new AT_SetPuppetFollowFormatter()));
				goto IL_0069;
			__obf_state_2304_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EPuppetFollowMode>())
				{
					goto __obf_state_2304_0;
				}
				return;
			__obf_state_2304_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPuppetFollow[]>())
				{
					goto __obf_state_2304_4;
				}
				goto IL_008a;
			__obf_state_2304_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EPuppetFollowMode>)(new UnmanagedFormatter<EPuppetFollowMode>()));
				return;
			__obf_state_2304_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetPuppetFollow>())
					{
						goto __obf_state_2304_5;
					}
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_2304_2;
			IL_008a:
				goto __obf_state_2304_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetPuppetFollow? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.mode);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetPuppetFollow? value)
		{
			int num = 3;
			bool isUserDisabled = default;
			byte b = default;
			EPuppetFollowMode ePuppetFollowMode = default;
			byte b2 = default;
			int num2 = default;
			AT_SetPuppetFollow aT_SetPuppetFollow = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_04dc;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_04dc;
				case 24:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0389;
				case 16:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0389;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_04d0;
				case 13:
					value.key = text;
					goto IL_045e;
				case 10:
					return;
				case 31:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					ePuppetFollowMode = (EPuppetFollowMode)(0);
					goto IL_02b5;
				case 32:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_045e;
				case 12:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_04d0;
				case 14:
					num = ((value != null) ? 5 : 31);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_04dc;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPuppetFollowMode>(out ePuppetFollowMode);
					if (b != 3)
					{
					}
					goto IL_04dc;
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 18 : 33);
					break;
				case 30:
				{
					AT_SetPuppetFollow? obj = value;
					if (obj == null)
					{
						aT_SetPuppetFollow = obj;
						num = 10;
					}
					else
					{
						aT_SetPuppetFollow = obj;
						num = 17;
					}
					break;
				}
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_04dc;
				case 9:
					value.mode = ePuppetFollowMode;
					goto IL_0389;
				case 4:
					value = new AT_SetPuppetFollow();
					num = ((!MemoryPackSerializer.release) ? 7 : 12);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPuppetFollowMode>(out ePuppetFollowMode);
					goto IL_01dd;
				case 18:
					num = ((b > b2) ? 29 : 14);
					break;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_00e4;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					value.mode = ePuppetFollowMode;
					goto IL_0389;
				case 27:
					value.mode = ePuppetFollowMode;
					goto IL_0389;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetPuppetFollow)), ((b2)), ((b)));
					goto IL_0389;
				case 28:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					ePuppetFollowMode = value.mode;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPuppetFollowMode>(out ePuppetFollowMode);
					goto IL_0227;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPuppetFollowMode>(out ePuppetFollowMode);
					_ = 3;
					goto IL_04dc;
				case 6:
					value = null;
					goto IL_0389;
				case 8:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0180;
				case 5:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					ePuppetFollowMode = value.mode;
					goto IL_02b5;
				case 7:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_00e4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 11;
					}
					else
					{
						num = 6;
					}
					break;
				case 21:
					if (value == null)
					{
						goto IL_01dd;
					}
					goto IL_0227;
				case 33:
					num = ((value == null) ? 19 : 28);
					break;
				case 1:
					value.key = text;
					goto IL_0180;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetPuppetFollow)).OnAfterDeserialize();
						return;
					}
					IL_045e:
					num = 24;
					break;
					IL_04d0:
					num = 8;
					break;
					IL_04dc:
					num = 21;
					break;
					IL_0180:
					num = 16;
					break;
					IL_0227:
					num = 23;
					break;
					IL_00e4:
					num = 32;
					break;
					IL_01dd:
					num = 4;
					break;
					IL_02b5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 22);
						break;
					}
					goto IL_04dc;
					IL_0389:
					num = 30;
					break;
				}
			}
		}
	}
}
