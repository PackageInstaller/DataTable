namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class MaterialClipData : IMemoryPackable<MaterialClipData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class MaterialClipDataFormatter : MemoryPackFormatter<MaterialClipData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MaterialClipData value)
			{
				MaterialClipData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MaterialClipData value)
			{
				MaterialClipData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("EnterTime")]
		[MemoryPackOrder(0)]
		public float EnterTime;

		[fsSerializeAs("EnterFrame")]
		[MemoryPackOrder(1)]
		public int EnterFrame;

		[fsSerializeAs("Duration")]
		[MemoryPackOrder(2)]
		public float Duration;

		[fsSerializeAs("addressablePath")]
		[MemoryPackOrder(3)]
		public string addressablePath;

		static MaterialClipData()
		{
			MaterialClipData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<MaterialClipData[]>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<MaterialClipData>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MaterialClipData>)(new MaterialClipDataFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MaterialClipData[]>)(new ArrayFormatter<MaterialClipData>()));
					return;
				}
				num = 2;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MaterialClipData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.EnterTime, in value.EnterFrame, in value.Duration);
			writer.WriteString(value.addressablePath);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MaterialClipData? value)
		{
			int num = 13;
			byte b = default;
			byte b2 = default;
			int enterFrame = default;
			float duration = default;
			float enterTime = default;
			int num3 = default;
			string text = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 24:
					num = ((b <= b2) ? 17 : 26);
					break;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					return;
				case 16:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_05bb;
				case 6:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_060e;
				case 5:
					value = null;
					return;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
					}
					goto IL_0185;
				case 33:
					value.EnterFrame = enterFrame;
					goto IL_05bb;
				case 29:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0500;
				case 14:
					value.Duration = duration;
					goto IL_01e8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, int, float>(out *(float*)((UIntPtr)(&enterTime)), out *(int*)((UIntPtr)(&enterFrame)), out *(float*)((UIntPtr)(&duration)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0417;
				case 19:
					value.EnterTime = enterTime;
					goto IL_019e;
				case 30:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_019e;
				case 8:
					if (value == null)
					{
						goto IL_0417;
					}
					goto IL_0439;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_0185;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0185;
				case 36:
					value = new MaterialClipData();
					num = (MemoryPackSerializer.release ? 30 : 6);
					break;
				case 12:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0632;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0185;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0185;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0185;
				case 15:
					b2 = (byte)num3;
					num = ((b == b2) ? 28 : 24);
					break;
				case 4:
					value.Duration = duration;
					goto IL_0500;
				case 9:
					enterTime = value.EnterTime;
					enterFrame = value.EnterFrame;
					duration = value.Duration;
					text = value.addressablePath;
					goto IL_0121;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0185;
				case 1:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05af;
				case 39:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 35:
					value.addressablePath = text;
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0185;
				case 27:
					value.addressablePath = text;
					return;
				case 37:
					enterTime = value.EnterTime;
					enterFrame = value.EnterFrame;
					duration = value.Duration;
					text = value.addressablePath;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&enterTime)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&enterFrame)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0439;
				case 34:
					enterTime = 1913848805;
					enterFrame = 0;
					duration = 1913848805;
					text = null;
					goto IL_0121;
				case 0:
					num2 = 4;
					goto IL_0632;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(MaterialClipData)), ((b2)), ((b)));
					return;
				case 17:
					num = ((value != null) ? 9 : 34);
					break;
				case 10:
					value.EnterTime = enterTime;
					value.EnterFrame = enterFrame;
					value.Duration = duration;
					value.addressablePath = text;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 0);
					}
					else
					{
						num = 5;
					}
					break;
				case 3:
					value.EnterTime = enterTime;
					goto IL_060e;
				case 22:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01e8;
				case 32:
					value.EnterFrame = enterFrame;
					goto IL_05af;
				case 28:
					{
						num = ((value == null) ? 23 : 37);
						break;
					}
					IL_0439:
					num = 10;
					break;
					IL_019e:
					num = 16;
					break;
					IL_0417:
					num = 36;
					break;
					IL_05af:
					num = 29;
					break;
					IL_01e8:
					num = 39;
					break;
					IL_0121:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 2);
						break;
					}
					goto IL_0185;
					IL_05bb:
					num = 22;
					break;
					IL_0500:
					num = 18;
					break;
					IL_0185:
					num = 8;
					break;
					IL_0632:
					num3 = num2;
					num = 15;
					break;
					IL_060e:
					num = 1;
					break;
				}
			}
		}
	}
}
