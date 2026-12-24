namespace VGame.UniScript.Impl
{
	[Name("启用轨道", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_EnableTrack : SimpleTask, IMemoryPackable<AT_EnableTrack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_EnableTrackFormatter : MemoryPackFormatter<AT_EnableTrack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EnableTrack value)
			{
				AT_EnableTrack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_EnableTrack value)
			{
				AT_EnableTrack.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("tid")]
		[MemoryPackOrder(0)]
		public int trackID;

		static AT_EnableTrack()
		{
			AT_EnableTrack.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2271_default;
			__obf_state_2271_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_EnableTrack>())
				{
					goto __obf_state_2271_2;
				}
				goto IL_006c;
			__obf_state_2271_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_EnableTrack[]>())
				{
					goto __obf_state_2271_3;
				}
				return;
			__obf_state_2271_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EnableTrack[]>)(new ArrayFormatter<AT_EnableTrack>()));
				return;
			__obf_state_2271_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EnableTrack>)(new AT_EnableTrackFormatter()));
					goto IL_006c;
				}
			IL_006c:
				goto __obf_state_2271_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EnableTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.trackID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_EnableTrack? value)
		{
			int num = 27;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int num2 = default;
			AT_EnableTrack aT_EnableTrack = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_01c2;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_EnableTrack)), ((b2)), ((b)));
					goto IL_03fb;
				case 12:
					isUserDisabled = value._isUserDisabled;
					num2 = value.trackID;
					goto IL_03cb;
				case 13:
					isUserDisabled = value._isUserDisabled;
					num2 = value.trackID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03d6;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.trackID = num2;
					goto IL_03fb;
				case 20:
					if (value != null)
					{
						goto IL_03d6;
					}
					goto IL_03ef;
				case 8:
					value = new AT_EnableTrack();
					num = ((!MemoryPackSerializer.release) ? 1 : 0);
					break;
				case 25:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03fb;
				case 23:
					num = ((b > b2) ? 28 : 18);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
					}
					goto IL_0304;
				case 15:
				{
					AT_EnableTrack? obj = value;
					if (obj == null)
					{
						aT_EnableTrack = obj;
						num = 5;
					}
					else
					{
						aT_EnableTrack = obj;
						num = 14;
					}
					break;
				}
				case 19:
					value.trackID = num2;
					goto IL_03fb;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0233;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_01c2;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out num2);
					goto IL_03ef;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0233;
				case 18:
					num = ((value != null) ? 12 : 11);
					break;
				case 6:
					value.trackID = num2;
					goto IL_03fb;
				case 7:
					value = null;
					goto IL_03fb;
				case 11:
					isUserDisabled = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03cb;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0304;
				case 17:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 26);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 17;
					}
					else
					{
						num = 7;
					}
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0304;
				case 10:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03fb;
				case 26:
					num = ((value == null) ? 3 : 13);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 2;
					goto IL_0304;
				case 14:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_EnableTrack)).OnAfterDeserialize();
						return;
					}
					IL_03cb:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 22);
						break;
					}
					goto IL_0304;
					IL_03fb:
					num = 15;
					break;
					IL_0304:
					num = 20;
					break;
					IL_01c2:
					num = 25;
					break;
					IL_03ef:
					num = 8;
					break;
					IL_03d6:
					num = 9;
					break;
					IL_0233:
					num = 10;
					break;
				}
			}
		}
	}
}
