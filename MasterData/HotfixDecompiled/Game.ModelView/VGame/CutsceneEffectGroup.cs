namespace VGame
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CutsceneEffectGroup : IMemoryPackable<CutsceneEffectGroup>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CutsceneEffectGroupFormatter : MemoryPackFormatter<CutsceneEffectGroup>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectGroup value)
			{
				CutsceneEffectGroup.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectGroup value)
			{
				CutsceneEffectGroup.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("animationClipData")]
		[MemoryPackOrder(0)]
		public EffectAnimationClipData animationClipData;

		[fsSerializeAs("effectClipDatas")]
		[MemoryPackOrder(1)]
		public List<CutsceneEffectClipData> effectClipDatas = new List<CutsceneEffectClipData>();

		[fsSerializeAs("sceneClipData")]
		[MemoryPackOrder(2)]
		public EffectSceneClipData sceneClipData = new EffectSceneClipData();

		static CutsceneEffectGroup()
		{
			CutsceneEffectGroup.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_700_default;
			__obf_state_700_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CutsceneEffectClipData>>)(new ListFormatter<CutsceneEffectClipData>()));
				return;
			__obf_state_700_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectGroup[]>)(new ArrayFormatter<CutsceneEffectGroup>()));
				goto IL_0076;
			__obf_state_700_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CutsceneEffectClipData>>())
				{
					goto __obf_state_700_0;
				}
				return;
			__obf_state_700_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectGroup[]>())
				{
					goto __obf_state_700_5;
				}
				goto IL_0076;
			__obf_state_700_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CutsceneEffectGroup>())
				{
					goto __obf_state_700_2;
				}
				goto IL_0066;
			__obf_state_700_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CutsceneEffectGroup>)(new CutsceneEffectGroupFormatter()));
					goto IL_0066;
				}
			IL_0066:
				goto __obf_state_700_3;
			IL_0076:
				goto __obf_state_700_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CutsceneEffectGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			writer.WritePackable(in value.animationClipData);
			ListFormatter.SerializePackable(ref writer, value.effectClipDatas);
			writer.WritePackable(in value.sceneClipData);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CutsceneEffectGroup? value)
		{
			int num = 3;
			EffectSceneClipData effectSceneClipData = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			EffectAnimationClipData effectAnimationClipData = default;
			List<CutsceneEffectClipData> list = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					if (b != 3)
					{
					}
					goto IL_0254;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 8);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 10;
					}
					else
					{
						num = 13;
					}
					break;
				case 1:
					effectAnimationClipData = value.animationClipData;
					list = value.effectClipDatas;
					effectSceneClipData = value.sceneClipData;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectClipData?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					goto IL_03e6;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_0254;
				case 5:
					value.animationClipData = effectAnimationClipData;
					value.effectClipDatas = list;
					value.sceneClipData = effectSceneClipData;
					return;
				case 26:
					value.effectClipDatas = list;
					goto IL_02f5;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectSceneClipData?*)((UIntPtr)(&effectSceneClipData)));
					_ = 3;
					goto IL_0254;
				case 13:
					value = null;
					return;
				case 23:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 12:
					num = ((value == null) ? 11 : 14);
					break;
				case 24:
					value.sceneClipData = effectSceneClipData;
					return;
				case 8:
					num = ((value == null) ? 6 : 1);
					break;
				case 21:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectClipData?>?*)((UIntPtr)(&list)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0254;
				case 28:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0223;
				case 18:
					if (value == null)
					{
						goto IL_0248;
					}
					goto IL_03e6;
				case 0:
					value.sceneClipData = effectSceneClipData;
					return;
				case 25:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02f5;
				case 6:
					effectAnimationClipData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<EffectAnimationClipData>();
					list = ListFormatter.DeserializePackable<CutsceneEffectClipData>(ref reader);
					effectSceneClipData = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<EffectSceneClipData>();
					goto IL_0248;
				case 11:
					effectAnimationClipData = null;
					list = null;
					effectSceneClipData = null;
					goto IL_03f2;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(EffectAnimationClipData?*)((UIntPtr)(&effectAnimationClipData)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0254;
				case 29:
					value.effectClipDatas = list;
					goto IL_0223;
				case 15:
					value.animationClipData = effectAnimationClipData;
					goto IL_0193;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0193;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CutsceneEffectGroup)), ((b2)), ((b)));
					return;
				case 14:
					effectAnimationClipData = value.animationClipData;
					list = value.effectClipDatas;
					effectSceneClipData = value.sceneClipData;
					goto IL_03f2;
				case 27:
					num = ((b <= b2) ? 12 : 7);
					break;
				case 30:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0149;
				case 2:
					value = new CutsceneEffectGroup();
					num = (MemoryPackSerializer.release ? 22 : 31);
					break;
				case 20:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CutsceneEffectClipData?>?*)((UIntPtr)(&list)));
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0254;
				case 16:
					{
						value.animationClipData = effectAnimationClipData;
						goto IL_0149;
					}
					IL_03e6:
					num = 5;
					break;
					IL_0149:
					num = 25;
					break;
					IL_0254:
					num = 18;
					break;
					IL_0193:
					num = 28;
					break;
					IL_03f2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 4);
						break;
					}
					goto IL_0254;
					IL_02f5:
					num = 23;
					break;
					IL_0248:
					num = 2;
					break;
					IL_0223:
					num = 30;
					break;
				}
			}
		}
	}
}
