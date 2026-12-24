namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class EffectSceneClipData : IMemoryPackable<EffectSceneClipData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EffectSceneClipDataFormatter : MemoryPackFormatter<EffectSceneClipData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectSceneClipData value)
			{
				EffectSceneClipData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EffectSceneClipData value)
			{
				EffectSceneClipData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("EnterTime")]
		[MemoryPackOrder(0)]
		public float enterTime;

		[fsSerializeAs("timelineName")]
		[MemoryPackOrder(1)]
		public string timelineName;

		static EffectSceneClipData()
		{
			EffectSceneClipData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<EffectSceneClipData[]>())
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<EffectSceneClipData>())
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectSceneClipData[]>)(new ArrayFormatter<EffectSceneClipData>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectSceneClipData>)(new EffectSceneClipDataFormatter()));
					break;
				}
				num = 1;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectSceneClipData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.enterTime);
			writer.WriteString(value.timelineName);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EffectSceneClipData? value)
		{
			int num = 20;
			float num2 = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = value.enterTime;
					text = value.timelineName;
					goto IL_037d;
				case 16:
					value.timelineName = text;
					return;
				case 13:
					b2 = (byte)num3;
					num = ((b == b2) ? 8 : 24);
					continue;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EffectSceneClipData)), ((b2)), ((b)));
					return;
				case 14:
					value = new EffectSceneClipData();
					num = (MemoryPackSerializer.release ? 9 : 17);
					continue;
				case 12:
					num2 = 1913848805;
					text = null;
					goto IL_037d;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02da;
				case 25:
					num = ((value == null) ? 12 : 1);
					continue;
				case 5:
					if (2 <= b)
					{
						num = 16;
						continue;
					}
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 3;
						continue;
					}
					goto IL_0099;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 0;
						continue;
					}
					goto IL_0099;
				case 4:
					value.enterTime = num2;
					goto IL_0253;
				case 17:
					if ((1) <= b)
					{
						num = 4;
						continue;
					}
					goto IL_0253;
				case 15:
					value.timelineName = text;
					return;
				case 22:
					value.enterTime = num2;
					goto IL_0334;
				case 9:
					if ((1) <= b)
					{
						num = 22;
						continue;
					}
					goto IL_0334;
				case 8:
					num = ((value != null) ? 19 : 6);
					continue;
				case 19:
					num2 = value.enterTime;
					text = value.timelineName;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_00d8;
				case 10:
					value.enterTime = num2;
					value.timelineName = text;
					return;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_0099;
				case 23:
					if (value != null)
					{
						goto IL_00d8;
					}
					goto IL_02da;
				case 7:
					if (2 <= b)
					{
						num = 15;
						continue;
					}
					return;
				case 24:
					num = ((b > b2) ? 21 : 25);
					continue;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
					}
					goto IL_0099;
				case 11:
					{
						value = null;
						return;
					}
					IL_00d8:
					num = 10;
					continue;
					IL_037d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 18);
						continue;
					}
					goto IL_0099;
					IL_0334:
					num = 7;
					continue;
					IL_0099:
					num = 23;
					continue;
					IL_0253:
					num = 5;
					continue;
					IL_02da:
					num = 14;
					continue;
				}
				if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
				{
					num = 11;
					continue;
				}
				num3 = (MemoryPackSerializer.release ? 2 : 2);
				num = 13;
			}
		}
	}
}
