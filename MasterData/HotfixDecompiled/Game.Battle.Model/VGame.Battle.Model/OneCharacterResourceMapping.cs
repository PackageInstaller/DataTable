namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class OneCharacterResourceMapping : IMemoryPackable<OneCharacterResourceMapping>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OneCharacterResourceMappingFormatter : MemoryPackFormatter<OneCharacterResourceMapping>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneCharacterResourceMapping value)
			{
				OneCharacterResourceMapping.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OneCharacterResourceMapping value)
			{
				OneCharacterResourceMapping.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int characterId;

		[fsSerializeAs("pbp")]
		[MemoryPackOrder(1)]
		public ResourceMappingPatch preBattlePatch = new ResourceMappingPatch();

		[fsSerializeAs("arp")]
		[MemoryPackOrder(2)]
		public ResourceMappingPatch allResPatch = new ResourceMappingPatch();

		[fsSerializeAs("orp")]
		[MemoryPackOrder(3)]
		public Dictionary<int, ResourceMappingPatch> otherResPatch = new Dictionary<int, ResourceMappingPatch>();

		[fsSerializeAs("pp")]
		[MemoryPackOrder(5)]
		public List<int> puppets = new List<int>();

		[fsSerializeAs("ab")]
		[MemoryPackOrder(6)]
		public string animBlend = "";

		[fsSerializeAs("am")]
		[MemoryPackOrder(8)]
		public string animMeta = "";

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00cb;
			IL_00cb:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<int> list2 = default;
			Dictionary<int, ResourceMappingPatch> dictionary = default;
			while (true)
			{
				List<int> list;
				Dictionary<int, ResourceMappingPatch> dictionary2;
				switch (num)
				{
				case 1:
					list = puppets;
					if (TraceRt.On)
					{
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_00e2;
				case 0:
					list2.Clear();
					((ResourceMappingPatch)(preBattlePatch)).Clear();
					((ResourceMappingPatch)(allResPatch)).Clear();
					dictionary2 = otherResPatch;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 4;
						continue;
					}
					goto IL_00fa;
				case 3:
					list = list2;
					TraceRt.WS((208547208));
					goto IL_00e2;
				case 4:
					dictionary2 = dictionary;
					TraceRt.WS((245961390));
					goto IL_00fa;
				case 2:
					{
						dictionary.Clear();
						return;
					}
					IL_00e2:
					list2 = list;
					num = 0;
					continue;
					IL_00fa:
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((515997736));
			goto IL_00cb;
		}

		static OneCharacterResourceMapping()
		{
			OneCharacterResourceMapping.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2434_default;
			__obf_state_2434_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2434_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OneCharacterResourceMapping>())
				{
					goto __obf_state_2434_0;
				}
				goto IL_002e;
			__obf_state_2434_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2434_1;
				}
				return;
			__obf_state_2434_3:
				if (!MemoryPackFormatterProvider.IsRegistered<OneCharacterResourceMapping[]>())
				{
					goto __obf_state_2434_4;
				}
				goto IL_0058;
			__obf_state_2434_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, ResourceMappingPatch>>)(new DictionaryFormatter<int, ResourceMappingPatch>()));
				goto IL_0079;
			__obf_state_2434_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, ResourceMappingPatch>>())
				{
					goto __obf_state_2434_5;
				}
				goto IL_0079;
			__obf_state_2434_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneCharacterResourceMapping[]>)(new ArrayFormatter<OneCharacterResourceMapping>()));
				goto IL_0058;
			__obf_state_2434_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneCharacterResourceMapping>)(new OneCharacterResourceMappingFormatter()));
					goto IL_002e;
				}
			IL_0079:
				goto __obf_state_2434_7;
			IL_0058:
				goto __obf_state_2434_2;
			IL_002e:
				goto __obf_state_2434_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneCharacterResourceMapping? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.characterId);
			writer.WritePackable(in value.preBattlePatch);
			writer.WritePackable(in value.allResPatch);
			writer.WriteValue(in value.otherResPatch);
			writer.WriteValue(in value.puppets);
			writer.WriteString(value.animBlend);
			writer.WriteString(value.animMeta);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OneCharacterResourceMapping? value)
		{
			int num = 36;
			byte b = default;
			Dictionary<int, ResourceMappingPatch> dictionary = default;
			byte b2 = default;
			int num3 = default;
			List<int> list = default;
			int num2 = default;
			ResourceMappingPatch resourceMappingPatch = default;
			ResourceMappingPatch resourceMappingPatch2 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04a8;
				case 24:
					num = ((value == null) ? 52 : 40);
					break;
				case 45:
					value.otherResPatch = dictionary;
					goto IL_0490;
				case 21:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_02d6;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 24 : 38);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_02d6;
				case 40:
					num2 = value.characterId;
					resourceMappingPatch = value.preBattlePatch;
					resourceMappingPatch2 = value.allResPatch;
					dictionary = value.otherResPatch;
					list = value.puppets;
					text = value.animBlend;
					text2 = value.animMeta;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0873;
				case 14:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0141;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_02d6;
				case 1:
					value.characterId = num2;
					goto IL_0315;
				case 7:
					value.otherResPatch = dictionary;
					goto IL_065d;
				case 28:
					value.animBlend = text;
					goto IL_049c;
				case 47:
					value.preBattlePatch = resourceMappingPatch;
					goto IL_04c0;
				case 50:
					value.allResPatch = resourceMappingPatch2;
					goto IL_019e;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_02d6;
				case 10:
					num2 = value.characterId;
					resourceMappingPatch = value.preBattlePatch;
					resourceMappingPatch2 = value.allResPatch;
					dictionary = value.otherResPatch;
					list = value.puppets;
					text = value.animBlend;
					text2 = value.animMeta;
					goto IL_07ff;
				case 19:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0490;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
					}
					goto IL_02d6;
				case 16:
					value.animMeta = text2;
					return;
				case 11:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 31:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_07e7;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					resourceMappingPatch = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ResourceMappingPatch>();
					resourceMappingPatch2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ResourceMappingPatch>();
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, ResourceMappingPatch>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0631;
				case 4:
					value = null;
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch2);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_02d6;
				case 53:
					value.characterId = num2;
					value.preBattlePatch = resourceMappingPatch;
					value.allResPatch = resourceMappingPatch2;
					value.otherResPatch = dictionary;
					value.puppets = list;
					value.animBlend = text;
					value.animMeta = text2;
					return;
				case 46:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_015d;
				case 27:
					value.puppets = list;
					goto IL_0141;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 4;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 2;
					break;
				case 54:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_04c0;
				case 15:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_019e;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_02d6;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_02d6;
				case 48:
					value.animMeta = text2;
					return;
				case 25:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0315;
				case 42:
					num = ((value == null) ? 44 : 10);
					break;
				case 39:
					value.allResPatch = resourceMappingPatch2;
					goto IL_015d;
				case 12:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_065d;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 7;
					goto IL_02d6;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OneCharacterResourceMapping)), ((b2)), ((b)));
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch2);
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_02d6;
				case 55:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0542;
				case 9:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_084e;
				case 3:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_02d6;
				case 22:
					value.puppets = list;
					goto IL_084e;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_02d6;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_02d6;
				case 51:
					value = new OneCharacterResourceMapping();
					num = (MemoryPackSerializer.release ? 25 : 31);
					break;
				case 18:
					if (value == null)
					{
						goto IL_0631;
					}
					goto IL_0873;
				case 30:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_049c;
				case 35:
					value.preBattlePatch = resourceMappingPatch;
					goto IL_04a8;
				case 38:
					num = ((b <= b2) ? 42 : 23);
					break;
				case 43:
					value.characterId = num2;
					goto IL_07e7;
				case 44:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					resourceMappingPatch = null;
					resourceMappingPatch2 = null;
					dictionary = null;
					list = null;
					text = null;
					text2 = null;
					goto IL_07ff;
				case 17:
					value.animBlend = text;
					goto IL_0542;
				case 5:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref resourceMappingPatch);
						if (b != 2)
						{
							num = 6;
							break;
						}
						goto IL_02d6;
					}
					IL_0490:
					num = 9;
					break;
					IL_07ff:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 41);
						break;
					}
					goto IL_02d6;
					IL_02d6:
					num = 18;
					break;
					IL_084e:
					num = 55;
					break;
					IL_019e:
					num = 12;
					break;
					IL_0542:
					num = 21;
					break;
					IL_04c0:
					num = 46;
					break;
					IL_049c:
					num = 11;
					break;
					IL_065d:
					num = 14;
					break;
					IL_0315:
					num = 26;
					break;
					IL_0141:
					num = 30;
					break;
					IL_04a8:
					num = 15;
					break;
					IL_0873:
					num = 53;
					break;
					IL_015d:
					num = 19;
					break;
					IL_0631:
					num = 51;
					break;
					IL_07e7:
					num = 54;
					break;
				}
			}
		}
	}
}
