namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class EffectGroup : IMemoryPackable<EffectGroup>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EffectGroupFormatter : MemoryPackFormatter<EffectGroup>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectGroup value)
			{
				EffectGroup.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EffectGroup value)
			{
				EffectGroup.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("animationClipData")]
		[MemoryPackOrder(0)]
		public EffectAnimationClipData animationClipData;

		[fsSerializeAs("effectClipDatas")]
		[MemoryPackOrder(1)]
		public List<EffectClipData> effectClipDatas = new List<EffectClipData>();

		[fsSerializeAs("sceneClipData")]
		[MemoryPackOrder(2)]
		public EffectSceneClipData sceneClipData = new EffectSceneClipData();

		[fsSerializeAs("materialClipDatas")]
		[MemoryPackOrder(3)]
		public List<MaterialClipData> materialClipDatas = new List<MaterialClipData>();

		[fsSerializeAs("carrierEffectDatas")]
		[MemoryPackOrder(4)]
		public List<CarrierEffectData> carrierEffectDatas = new List<CarrierEffectData>();

		static EffectGroup()
		{
			EffectGroup.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1054_default;
			__obf_state_1054_default:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectGroup>())
				{
					goto __obf_state_1054_5;
				}
				goto IL_0102;
			__obf_state_1054_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectGroup>)(new EffectGroupFormatter()));
				goto IL_0102;
			__obf_state_1054_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<EffectClipData>>())
				{
					goto __obf_state_1054_4;
				}
				goto IL_0071;
			__obf_state_1054_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CarrierEffectData>>)(new ListFormatter<CarrierEffectData>()));
				return;
			__obf_state_1054_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CarrierEffectData>>())
				{
					goto __obf_state_1054_0;
				}
				return;
			__obf_state_1054_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EffectGroup[]>())
				{
					goto __obf_state_1054_6;
				}
				goto IL_00ec;
			__obf_state_1054_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EffectGroup[]>)(new ArrayFormatter<EffectGroup>()));
				goto IL_00ec;
			__obf_state_1054_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<MaterialClipData>>)(new ListFormatter<MaterialClipData>()));
				goto IL_012c;
			__obf_state_1054_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<EffectClipData>>)(new ListFormatter<EffectClipData>()));
				goto IL_0071;
			__obf_state_1054_8:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<MaterialClipData>>())
					{
						goto __obf_state_1054_3;
					}
					goto IL_012c;
				}
			IL_0071:
				goto __obf_state_1054_8;
			IL_012c:
				goto __obf_state_1054_7;
			IL_00ec:
				goto __obf_state_1054_9;
			IL_0102:
				goto __obf_state_1054_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EffectGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WritePackable(in value.animationClipData);
			ListFormatter.SerializePackable(ref writer, value.effectClipDatas);
			writer.WritePackable(in value.sceneClipData);
			ListFormatter.SerializePackable(ref writer, value.materialClipDatas);
			ListFormatter.SerializePackable(ref writer, value.carrierEffectDatas);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EffectGroup? value)
		{
			int num = 10;
			List<MaterialClipData> list2 = default;
			byte b = default;
			EffectAnimationClipData effectAnimationClipData = default;
			List<EffectClipData> list3 = default;
			EffectSceneClipData effectSceneClipData = default;
			List<CarrierEffectData> list = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list2)));
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_04cd;
				case 35:
					effectAnimationClipData = value.animationClipData;
					list3 = value.effectClipDatas;
					effectSceneClipData = value.sceneClipData;
					list2 = value.materialClipDatas;
					list = value.carrierEffectDatas;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list2)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<CarrierEffectData?>?*)((UIntPtr)(&list)));
					goto IL_02eb;
				case 25:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0658;
				case 39:
					value.sceneClipData = effectSceneClipData;
					goto IL_064c;
				case 5:
					num = ((value == null) ? 13 : 35);
					break;
				case 8:
					effectAnimationClipData = null;
					list3 = null;
					effectSceneClipData = null;
					list2 = null;
					list = null;
					goto IL_01df;
				case 3:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0332;
				case 40:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0326;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_04cd;
				case 14:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 20:
					effectAnimationClipData = value.animationClipData;
					list3 = value.effectClipDatas;
					effectSceneClipData = value.sceneClipData;
					list2 = value.materialClipDatas;
					list = value.carrierEffectDatas;
					goto IL_01df;
				case 9:
					value.sceneClipData = effectSceneClipData;
					goto IL_05b7;
				case 15:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0273;
				case 33:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_064c;
				case 41:
					num = ((value != null) ? 20 : 8);
					break;
				case 37:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_045f;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EffectGroup)), ((b2)), ((b)));
					return;
				case 24:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list3)));
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_04cd;
				case 28:
					num = ((b > b2) ? 34 : 41);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_04cd;
				case 22:
					value.animationClipData = effectAnimationClipData;
					goto IL_0658;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_04cd;
				case 36:
					value.effectClipDatas = list3;
					goto IL_045f;
				case 26:
					if (value != null)
					{
						goto IL_02eb;
					}
					goto IL_0670;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_04cd;
				case 18:
					ListFormatter.DeserializePackable(ref reader, ref *(List<EffectClipData?>?*)((UIntPtr)(&list3)));
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_04cd;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 5 : 28);
					break;
				case 23:
					value.materialClipDatas = list2;
					goto IL_0332;
				case 0:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CarrierEffectData?>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
					}
					goto IL_04cd;
				case 13:
					effectAnimationClipData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<EffectAnimationClipData>();
					list3 = ListFormatter.DeserializePackable<EffectClipData>(ref reader);
					effectSceneClipData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<EffectSceneClipData>();
					list2 = ListFormatter.DeserializePackable<MaterialClipData>(ref reader);
					list = ListFormatter.DeserializePackable<CarrierEffectData>(ref reader);
					goto IL_0670;
				case 30:
					value.animationClipData = effectAnimationClipData;
					value.effectClipDatas = list3;
					value.sceneClipData = effectSceneClipData;
					value.materialClipDatas = list2;
					value.carrierEffectDatas = list;
					return;
				case 6:
					value.effectClipDatas = list3;
					goto IL_0273;
				case 31:
					value.carrierEffectDatas = list;
					return;
				case 21:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05b7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 2;
					}
					else
					{
						num = 38;
					}
					break;
				case 7:
					value.materialClipDatas = list2;
					goto IL_0326;
				case 12:
					value.animationClipData = effectAnimationClipData;
					goto IL_034a;
				case 11:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CarrierEffectData?>?*)((UIntPtr)(&list)));
					_ = 5;
					goto IL_04cd;
				case 38:
					value = null;
					return;
				case 4:
					ListFormatter.DeserializePackable(ref reader, ref *(List<MaterialClipData?>?*)((UIntPtr)(&list2)));
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_04cd;
				case 32:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 1:
					value = new EffectGroup();
					num = ((!MemoryPackSerializer.release) ? 25 : 42);
					break;
				case 42:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_034a;
				case 27:
					{
						value.carrierEffectDatas = list;
						return;
					}
					IL_02eb:
					num = 30;
					break;
					IL_0273:
					num = 21;
					break;
					IL_034a:
					num = 15;
					break;
					IL_05b7:
					num = 40;
					break;
					IL_064c:
					num = 3;
					break;
					IL_0326:
					num = 32;
					break;
					IL_0670:
					num = 1;
					break;
					IL_0332:
					num = 14;
					break;
					IL_01df:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 29);
						break;
					}
					goto IL_04cd;
					IL_04cd:
					num = 26;
					break;
					IL_045f:
					num = 33;
					break;
					IL_0658:
					num = 37;
					break;
				}
			}
		}
	}
}
