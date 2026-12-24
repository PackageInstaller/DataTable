namespace VGame
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CutsceneEffectInfo : IfsSerializationCallbackReceiver, IMemoryPackable<CutsceneEffectInfo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CutsceneEffectInfoFormatter : MemoryPackFormatter<CutsceneEffectInfo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectInfo value)
			{
				CutsceneEffectInfo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectInfo value)
			{
				CutsceneEffectInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("groups")]
		[MemoryPackOrder(0)]
		public List<CutsceneEffectGroup> groups = new List<CutsceneEffectGroup>();

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		static CutsceneEffectInfo()
		{
			CutsceneEffectInfo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_699_default;
			__obf_state_699_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectInfo>())
				{
					goto __obf_state_699_3;
				}
				goto IL_0044;
			__obf_state_699_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectInfo[]>())
				{
					goto __obf_state_699_1;
				}
				goto IL_0092;
			__obf_state_699_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectInfo>)(new CutsceneEffectInfoFormatter()));
				goto IL_0044;
			__obf_state_699_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CutsceneEffectGroup>>())
				{
					goto __obf_state_699_2;
				}
				return;
			__obf_state_699_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectInfo[]>)(new ArrayFormatter<CutsceneEffectInfo>()));
				goto IL_0092;
			__obf_state_699_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CutsceneEffectGroup>>)(new ListFormatter<CutsceneEffectGroup>()));
					return;
				}
			IL_0044:
				goto __obf_state_699_4;
			IL_0092:
				goto __obf_state_699_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.groups);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectInfo? value)
		{
			int num = 12;
			List<CutsceneEffectGroup> list = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					list = value.groups;
					goto IL_0254;
				case 14:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					return;
				case 15:
					list = null;
					goto IL_0254;
				case 5:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					return;
				case 11:
					if (value == null)
					{
						goto IL_00c4;
					}
					goto IL_0249;
				case 8:
					list = ListFormatter.DeserializePackable<CutsceneEffectGroup>(ref reader);
					goto IL_00c4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 2 : 16);
					}
					else
					{
						num = 1;
					}
					break;
				case 21:
					value = new CutsceneEffectInfo();
					num = ((!MemoryPackSerializer.release) ? 14 : 5);
					break;
				case 7:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 18);
					break;
				case 4:
					value.groups = list;
					return;
				case 3:
					value.groups = list;
					return;
				case 13:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectGroup?>?*)((UIntPtr)(&list)));
					if (b != (1))
					{
					}
					goto IL_012a;
				case 9:
					value.groups = list;
					return;
				case 0:
					list = value.groups;
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectGroup?>?*)((UIntPtr)(&list)));
					goto IL_0249;
				case 18:
					num = ((value != null) ? 0 : 8);
					break;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CutsceneEffectInfo)), ((b2)), ((b)));
					return;
				case 1:
					value = null;
					return;
				case 20:
					num = ((b <= b2) ? 19 : 17);
					break;
				case 2:
					num2 = 1;
					goto IL_02db;
				case 19:
					num = ((value != null) ? 6 : 15);
					break;
				case 10:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectGroup?>?*)((UIntPtr)(&list)));
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012a;
				case 16:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_02db;
					}
					IL_02db:
					num3 = num2;
					num = 7;
					break;
					IL_012a:
					num = 11;
					break;
					IL_0249:
					num = 9;
					break;
					IL_00c4:
					num = 21;
					break;
					IL_0254:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 10);
						break;
					}
					goto IL_012a;
				}
			}
		}
	}
}
