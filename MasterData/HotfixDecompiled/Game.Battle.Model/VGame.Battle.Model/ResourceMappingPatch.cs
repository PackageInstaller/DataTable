namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ResourceMappingPatch : IMemoryPackable<ResourceMappingPatch>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ResourceMappingPatchFormatter : MemoryPackFormatter<ResourceMappingPatch>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ResourceMappingPatch value)
			{
				ResourceMappingPatch.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ResourceMappingPatch value)
			{
				ResourceMappingPatch.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("sg")]
		[MemoryPackOrder(1)]
		public List<int> skillGraphs = new List<int>();

		[fsSerializeAs("csp")]
		[MemoryPackOrder(2)]
		public List<string> cameraShakeProfile = new List<string>();

		[fsSerializeAs("ef")]
		[MemoryPackOrder(3)]
		public List<string> effects = new List<string>();

		[fsSerializeAs("bi")]
		[MemoryPackOrder(4)]
		public List<int> battleItems = new List<int>();

		[fsSerializeAs("esg")]
		[MemoryPackOrder(5)]
		public List<int> enemySkillGraphs = new List<int>();

		[fsSerializeAs("css")]
		[MemoryPackOrder(6)]
		public List<string> cutscenes = new List<string>();

		[fsSerializeAs("dep")]
		[MemoryPackOrder(7)]
		public List<RMDependency> dependencies = new List<RMDependency>();

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_0173;
			IL_0173:
			num = 2;
			goto IL_000b;
			IL_000b:
			List<int> list11 = default;
			List<string> list8 = default;
			List<int> list6 = default;
			List<int> list3 = default;
			List<string> list12 = default;
			List<RMDependency> list = default;
			List<string> list4 = default;
			while (true)
			{
				List<string> list7;
				List<int> list5;
				List<string> list14;
				List<int> list10;
				List<RMDependency> list13;
				List<string> list9;
				List<int> list2;
				switch (num)
				{
				case 5:
					list11.Clear();
					list7 = cameraShakeProfile;
					if (TraceRt.On)
					{
						list8 = list7;
						num = 9;
						continue;
					}
					goto IL_023b;
				case 3:
					list5 = list6;
					TraceRt.WS((118997583));
					goto IL_0286;
				case 6:
					list3.Clear();
					list5 = enemySkillGraphs;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 3;
						continue;
					}
					goto IL_0286;
				case 14:
					list14 = list12;
					TraceRt.WS((272879100));
					goto IL_02a0;
				case 10:
					list6.Clear();
					list14 = cutscenes;
					if (TraceRt.On)
					{
						list12 = list14;
						num = 14;
						continue;
					}
					goto IL_02a0;
				case 8:
					list10 = list11;
					TraceRt.WS((ExprUtility.Xor((986399588), (1015772655))));
					goto IL_0223;
				case 1:
					list13 = list;
					TraceRt.WS((274041813));
					goto IL_02ba;
				case 13:
					list12.Clear();
					list13 = dependencies;
					if (TraceRt.On)
					{
						list = list13;
						num = 1;
						continue;
					}
					goto IL_02ba;
				case 4:
					list8.Clear();
					list9 = effects;
					if (TraceRt.On)
					{
						list4 = list9;
						num = 7;
						continue;
					}
					goto IL_0253;
				case 2:
					list10 = skillGraphs;
					if (TraceRt.On)
					{
						list11 = list10;
						num = 8;
						continue;
					}
					goto IL_0223;
				case 7:
					list9 = list4;
					TraceRt.WS((373840193));
					goto IL_0253;
				case 9:
					list7 = list8;
					TraceRt.WS((491536680));
					goto IL_023b;
				case 11:
					list4.Clear();
					list2 = battleItems;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 15;
						continue;
					}
					goto IL_026c;
				case 15:
					list2 = list3;
					TraceRt.WS((ExprUtility.Add((-420683471), (582761869))));
					goto IL_026c;
				case 0:
					{
						list.Clear();
						return;
					}
					IL_026c:
					list3 = list2;
					num = 6;
					continue;
					IL_023b:
					list8 = list7;
					num = 4;
					continue;
					IL_0253:
					list4 = list9;
					num = 11;
					continue;
					IL_0286:
					list6 = list5;
					num = 10;
					continue;
					IL_02ba:
					list = list13;
					num = 0;
					continue;
					IL_0223:
					list11 = list10;
					num = 5;
					continue;
					IL_02a0:
					list12 = list14;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1662689972), (1814700431))));
			goto IL_0173;
		}

		static ResourceMappingPatch()
		{
			ResourceMappingPatch.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2433_default;
			__obf_state_2433_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_011e;
			__obf_state_2433_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2433_8;
				}
				goto IL_011e;
			__obf_state_2433_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<RMDependency>>())
				{
					goto __obf_state_2433_7;
				}
				return;
			__obf_state_2433_6:
				if (!MemoryPackFormatterProvider.IsRegistered<ResourceMappingPatch[]>())
				{
					goto __obf_state_2433_9;
				}
				goto IL_00ca;
			__obf_state_2433_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_009d;
			__obf_state_2433_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ResourceMappingPatch[]>)(new ArrayFormatter<ResourceMappingPatch>()));
				goto IL_00ca;
			__obf_state_2433_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<RMDependency>>)(new ListFormatter<RMDependency>()));
				return;
			__obf_state_2433_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_2433_1;
				}
				goto IL_009d;
			__obf_state_2433_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ResourceMappingPatch>)(new ResourceMappingPatchFormatter()));
				goto IL_0055;
			__obf_state_2433_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ResourceMappingPatch>())
					{
						goto __obf_state_2433_2;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2433_6;
			IL_009d:
				goto __obf_state_2433_0;
			IL_011e:
				goto __obf_state_2433_3;
			IL_00ca:
				goto __obf_state_2433_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ResourceMappingPatch? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value.skillGraphs);
			writer.WriteValue(in value.cameraShakeProfile);
			writer.WriteValue(in value.effects);
			writer.WriteValue(in value.battleItems);
			writer.WriteValue(in value.enemySkillGraphs);
			writer.WriteValue(in value.cutscenes);
			ListFormatter.SerializePackable(ref writer, value.dependencies);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ResourceMappingPatch? value)
		{
			int num = 14;
			List<int> list = default;
			List<string> list3 = default;
			List<int> list6 = default;
			byte b2 = default;
			List<string> list4 = default;
			List<string> list2 = default;
			List<int> list7 = default;
			List<RMDependency> list5 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value.battleItems = list;
					goto IL_08e0;
				case 36:
					value.cutscenes = list3;
					goto IL_07eb;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list6);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0177;
				case 7:
					if (2 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_00f3;
				case 8:
					list6 = null;
					list4 = null;
					list2 = null;
					list = null;
					list7 = null;
					list3 = null;
					list5 = null;
					goto IL_0746;
				case 2:
					value.dependencies = list5;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b2 != 4)
					{
						num = 43;
						break;
					}
					goto IL_0177;
				case 38:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					_ = 7;
					goto IL_0177;
				case 41:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_00ff;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list7);
					if (b2 != 5)
					{
						num = 51;
						break;
					}
					goto IL_0177;
				case 27:
					if (7 <= b2)
					{
						num = 2;
						break;
					}
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list6);
					if (b2 != (1))
					{
						num = 54;
						break;
					}
					goto IL_0177;
				case 34:
					value.cutscenes = list3;
					goto IL_077a;
				case 25:
					value.cameraShakeProfile = list4;
					goto IL_00f3;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b2 != 2)
					{
						num = 11;
						break;
					}
					goto IL_0177;
				case 18:
					if (value != null)
					{
						goto IL_0277;
					}
					goto IL_0600;
				case 55:
					ListFormatter.DeserializePackable(ref reader, ref list5);
					if (b2 != 7)
					{
					}
					goto IL_0177;
				case 23:
					value.cameraShakeProfile = list4;
					goto IL_0232;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b2 != 3)
					{
						num = 22;
						break;
					}
					goto IL_0177;
				case 6:
					value.battleItems = list;
					goto IL_0134;
				case 3:
					if (4 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_08e0;
				case 42:
					if (6 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_07eb;
				case 47:
					num = ((value != null) ? 0 : 8);
					break;
				case 45:
					value.effects = list2;
					goto IL_0318;
				case 48:
					if (5 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0730;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list7);
					if (b2 != 5)
					{
						num = 32;
						break;
					}
					goto IL_0177;
				case 19:
					if (6 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_077a;
				case 0:
					list6 = value.skillGraphs;
					list4 = value.cameraShakeProfile;
					list2 = value.effects;
					list = value.battleItems;
					list7 = value.enemySkillGraphs;
					list3 = value.cutscenes;
					list5 = value.dependencies;
					goto IL_0746;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b2 != 6)
					{
						num = 55;
						break;
					}
					goto IL_0177;
				case 21:
					b = (byte)num2;
					num = ((b2 == b) ? 24 : 39);
					break;
				case 13:
					value.skillGraphs = list6;
					goto IL_0283;
				case 10:
					if ((1) <= b2)
					{
						num = 13;
						break;
					}
					goto IL_0283;
				case 46:
					list6 = value.skillGraphs;
					list4 = value.cameraShakeProfile;
					list2 = value.effects;
					list = value.battleItems;
					list7 = value.enemySkillGraphs;
					list3 = value.cutscenes;
					list5 = value.dependencies;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list6);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list7);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					ListFormatter.DeserializePackable(ref reader, ref list5);
					goto IL_0277;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b2 != 6)
					{
						num = 38;
						break;
					}
					goto IL_0177;
				case 26:
					value.enemySkillGraphs = list7;
					goto IL_05bf;
				case 53:
					value.dependencies = list5;
					return;
				case 15:
					value = null;
					return;
				case 28:
					if (5 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_05bf;
				case 29:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0134;
				case 9:
					value = new ResourceMappingPatch();
					num = ((!MemoryPackSerializer.release) ? 10 : 41);
					break;
				case 49:
					if (2 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0232;
				case 5:
					list6 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list7 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list5 = ListFormatter.DeserializePackable<RMDependency>(ref reader);
					goto IL_0600;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0177;
				case 44:
					value.enemySkillGraphs = list7;
					goto IL_0730;
				case 4:
					value.effects = list2;
					goto IL_0786;
				case 35:
					if (3 <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0786;
				case 12:
					if (3 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_0318;
				case 30:
					if (7 <= b2)
					{
						num = 53;
						break;
					}
					return;
				case 24:
					num = ((value != null) ? 46 : 5);
					break;
				case 17:
					value.skillGraphs = list6;
					goto IL_00ff;
				case 33:
					value.skillGraphs = list6;
					value.cameraShakeProfile = list4;
					value.effects = list2;
					value.battleItems = list;
					value.enemySkillGraphs = list7;
					value.cutscenes = list3;
					value.dependencies = list5;
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list4);
					if (b2 != 2)
					{
						num = 52;
						break;
					}
					goto IL_0177;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b2 != 3)
					{
						num = 37;
						break;
					}
					goto IL_0177;
				case 39:
					num = ((b2 <= b) ? 47 : 50);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 15;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 21;
					break;
				case 50:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ResourceMappingPatch)), ((b)), ((b2)));
						return;
					}
					IL_0177:
					num = 18;
					break;
					IL_0134:
					num = 48;
					break;
					IL_0232:
					num = 12;
					break;
					IL_0277:
					num = 33;
					break;
					IL_0600:
					num = 9;
					break;
					IL_07eb:
					num = 30;
					break;
					IL_0786:
					num = 29;
					break;
					IL_077a:
					num = 27;
					break;
					IL_05bf:
					num = 42;
					break;
					IL_00f3:
					num = 35;
					break;
					IL_0283:
					num = 7;
					break;
					IL_00ff:
					num = 49;
					break;
					IL_08e0:
					num = 28;
					break;
					IL_0730:
					num = 19;
					break;
					IL_0318:
					num = 3;
					break;
					IL_0746:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 31);
						break;
					}
					goto IL_0177;
				}
			}
		}
	}
}
