namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class SerializableBundleItem : IMemoryPackable<SerializableBundleItem>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SerializableBundleItemFormatter : MemoryPackFormatter<SerializableBundleItem>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializableBundleItem value)
			{
				SerializableBundleItem.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SerializableBundleItem value)
			{
				SerializableBundleItem.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AddressableKey")]
		[MemoryPackOrder(0)]
		public string AddressableKey;

		[fsSerializeAs("UnityAssetType")]
		[MemoryPackOrder(1)]
		public System.Type UnityAssetType;

		static SerializableBundleItem()
		{
			SerializableBundleItem.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2516_default;
			__obf_state_2516_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializableBundleItem[]>())
				{
					goto __obf_state_2516_3;
				}
				return;
			__obf_state_2516_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SerializableBundleItem>())
				{
					goto __obf_state_2516_2;
				}
				goto IL_006c;
			__obf_state_2516_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializableBundleItem>)(new SerializableBundleItemFormatter()));
				goto IL_006c;
			__obf_state_2516_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SerializableBundleItem[]>)(new ArrayFormatter<SerializableBundleItem>()));
					return;
				}
			IL_006c:
				goto __obf_state_2516_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SerializableBundleItem? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.AddressableKey);
			writer.WriteValue(in value.UnityAssetType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SerializableBundleItem? value)
		{
			int num = 0;
			byte b = default;
			System.Type unityAssetType = default;
			byte b2 = default;
			int num2 = default;
			string addressableKey = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					if (value == null)
					{
						goto IL_01bd;
					}
					goto IL_02dc;
				case 2:
					if ((1) <= b)
					{
						num = 12;
						continue;
					}
					goto IL_03c1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref unityAssetType);
					_ = 2;
					goto IL_01a5;
				case 3:
					value.UnityAssetType = unityAssetType;
					return;
				case 16:
					value = new SerializableBundleItem();
					num = (MemoryPackSerializer.release ? 2 : 8);
					continue;
				case 11:
					value.AddressableKey = addressableKey;
					goto IL_0242;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref unityAssetType);
					if (b != 2)
					{
					}
					goto IL_01a5;
				case 9:
					addressableKey = null;
					unityAssetType = null;
					goto IL_02b4;
				case 19:
					addressableKey = value.AddressableKey;
					unityAssetType = value.UnityAssetType;
					goto IL_02b4;
				case 15:
					num = ((value == null) ? 21 : 14);
					continue;
				case 17:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 22);
					continue;
				case 5:
					num = ((value != null) ? 19 : 9);
					continue;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						continue;
					}
					goto IL_0242;
				case 1:
					value.UnityAssetType = unityAssetType;
					return;
				case 14:
					addressableKey = value.AddressableKey;
					unityAssetType = value.UnityAssetType;
					addressableKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref unityAssetType);
					goto IL_02dc;
				case 4:
					addressableKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						continue;
					}
					goto IL_01a5;
				case 20:
					value.AddressableKey = addressableKey;
					value.UnityAssetType = unityAssetType;
					return;
				case 22:
					num = ((b <= b2) ? 5 : 10);
					continue;
				case 23:
					if (2 <= b)
					{
						num = 3;
						continue;
					}
					return;
				case 21:
					addressableKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					unityAssetType = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<System.Type>();
					goto IL_01bd;
				case 18:
					value = null;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SerializableBundleItem)), ((b2)), ((b)));
					return;
				case 13:
					addressableKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						continue;
					}
					goto IL_01a5;
				case 7:
					if (2 <= b)
					{
						num = 1;
						continue;
					}
					return;
				case 12:
					{
						value.AddressableKey = addressableKey;
						goto IL_03c1;
					}
					IL_01a5:
					num = 25;
					continue;
					IL_02b4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 13);
						continue;
					}
					goto IL_01a5;
					IL_01bd:
					num = 16;
					continue;
					IL_03c1:
					num = 7;
					continue;
					IL_0242:
					num = 23;
					continue;
					IL_02dc:
					num = 20;
					continue;
				}
				if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
				{
					num = 18;
					continue;
				}
				num2 = (MemoryPackSerializer.release ? 2 : 2);
				num = 17;
			}
		}
	}
}
