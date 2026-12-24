namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CarrierEffectData : IMemoryPackable<CarrierEffectData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CarrierEffectDataFormatter : MemoryPackFormatter<CarrierEffectData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CarrierEffectData value)
			{
				CarrierEffectData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CarrierEffectData value)
			{
				CarrierEffectData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("carrierName")]
		[MemoryPackOrder(0)]
		public string carrierName;

		[fsSerializeAs("addressablePath")]
		[MemoryPackOrder(1)]
		public string addressablePath;

		[fsSerializeAs("animationClipData")]
		[MemoryPackOrder(2)]
		public EffectAnimationClipData animationClipData;

		[fsSerializeAs("effectClipDatas")]
		[MemoryPackOrder(3)]
		public List<EffectClipData> effectClipDatas = new List<EffectClipData>();

		[fsSerializeAs("materialClipDatas")]
		[MemoryPackOrder(4)]
		public List<MaterialClipData> materialClipDatas = new List<MaterialClipData>();

		static CarrierEffectData()
		{
			CarrierEffectData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1055_default;
			__obf_state_1055_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<MaterialClipData>>)(new ListFormatter<MaterialClipData>()));
				return;
			__obf_state_1055_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CarrierEffectData>)(new CarrierEffectDataFormatter()));
				goto IL_008d;
			__obf_state_1055_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<EffectClipData>>())
				{
					goto __obf_state_1055_0;
				}
				goto IL_00d3;
			__obf_state_1055_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CarrierEffectData[]>())
				{
					goto __obf_state_1055_4;
				}
				goto IL_00e9;
			__obf_state_1055_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<MaterialClipData>>())
				{
					goto __obf_state_1055_6;
				}
				return;
			__obf_state_1055_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CarrierEffectData[]>)(new ArrayFormatter<CarrierEffectData>()));
				goto IL_00e9;
			__obf_state_1055_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CarrierEffectData>())
				{
					goto __obf_state_1055_7;
				}
				goto IL_008d;
			__obf_state_1055_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<EffectClipData>>)(new ListFormatter<EffectClipData>()));
					goto IL_00d3;
				}
			IL_00d3:
				goto __obf_state_1055_3;
			IL_008d:
				goto __obf_state_1055_1;
			IL_00e9:
				goto __obf_state_1055_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CarrierEffectData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.carrierName);
			writer.WriteString(value.addressablePath);
			writer.WritePackable(in value.animationClipData);
			ListFormatter.SerializePackable(ref writer, value.effectClipDatas);
			ListFormatter.SerializePackable(ref writer, value.materialClipDatas);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CarrierEffectData? value)
		{
			int num = 20;
			byte b = default;
			EffectAnimationClipData effectAnimationClipData = default;
			List<EffectClipData> list2 = default;
			List<MaterialClipData> list = default;
			byte b2 = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 16:
					text2 = null;
					text = null;
					effectAnimationClipData = null;
					list2 = null;
					list = null;
					goto IL_06e1;
				case 2:
					num = ((value != null) ? 3 : 16);
					break;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 22:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list2)));
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_00f3;
				case 12:
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list)));
					_ = 5;
					goto IL_00f3;
				case 27:
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
					}
					goto IL_00f3;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0430;
				case 36:
					b2 = (byte)num2;
					num = ((b == b2) ? 24 : 19);
					break;
				case 4:
					value = new CarrierEffectData();
					num = ((!MemoryPackSerializer.release) ? 14 : 33);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_00f3;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					effectAnimationClipData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<EffectAnimationClipData>();
					list2 = ListFormatter.DeserializePackable<EffectClipData>(ref reader);
					list = ListFormatter.DeserializePackable<MaterialClipData>(ref reader);
					goto IL_0629;
				case 42:
					value.effectClipDatas = list2;
					goto IL_0430;
				case 23:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 1:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_05ef;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_00f3;
				case 24:
					num = ((value != null) ? 25 : 35);
					break;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CarrierEffectData)), ((b2)), ((b)));
					return;
				case 34:
					value.materialClipDatas = list;
					return;
				case 3:
					text2 = value.carrierName;
					text = value.addressablePath;
					effectAnimationClipData = value.animationClipData;
					list2 = value.effectClipDatas;
					list = value.materialClipDatas;
					goto IL_06e1;
				case 21:
					value.carrierName = text2;
					value.addressablePath = text;
					value.animationClipData = effectAnimationClipData;
					value.effectClipDatas = list2;
					value.materialClipDatas = list;
					return;
				case 38:
					value.carrierName = text2;
					goto IL_02d9;
				case 29:
					value.materialClipDatas = list;
					return;
				case 0:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list2)));
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_00f3;
				case 11:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_01bd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 13;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 36;
					break;
				case 9:
					value.animationClipData = effectAnimationClipData;
					goto IL_064e;
				case 40:
					value.animationClipData = effectAnimationClipData;
					goto IL_0688;
				case 26:
					if (value == null)
					{
						goto IL_0629;
					}
					goto IL_0715;
				case 32:
					value.effectClipDatas = list2;
					goto IL_05ef;
				case 31:
					value.addressablePath = text;
					goto IL_0239;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_00f3;
				case 39:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0688;
				case 18:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0239;
				case 25:
					text2 = value.carrierName;
					text = value.addressablePath;
					effectAnimationClipData = value.animationClipData;
					list2 = value.effectClipDatas;
					list = value.materialClipDatas;
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list2)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list)));
					goto IL_0715;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_00f3;
				case 14:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_02d9;
				case 5:
					value.carrierName = text2;
					goto IL_0448;
				case 33:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0448;
				case 19:
					num = ((b > b2) ? 43 : 2);
					break;
				case 7:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_064e;
				case 13:
					value = null;
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_00f3;
				case 15:
					{
						value.addressablePath = text;
						goto IL_01bd;
					}
					IL_05ef:
					num = 23;
					break;
					IL_0448:
					num = 18;
					break;
					IL_0629:
					num = 4;
					break;
					IL_0239:
					num = 7;
					break;
					IL_0715:
					num = 21;
					break;
					IL_0688:
					num = 10;
					break;
					IL_064e:
					num = 1;
					break;
					IL_06e1:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 28);
						break;
					}
					goto IL_00f3;
					IL_01bd:
					num = 39;
					break;
					IL_02d9:
					num = 11;
					break;
					IL_00f3:
					num = 26;
					break;
					IL_0430:
					num = 6;
					break;
				}
			}
		}
	}
}
