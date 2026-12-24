namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("替换角色材质", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("按材质部位(MaterialType)在 Owner 身上找到对应的 Renderer 再替换其材质。\n模式一 ReplaceAll：用 MaterialPaths 依次替换 Renderer 的所有材质槽。\n模式二 ByIndex：只替换 IndexMaterials 里配置的那些槽位(key=槽位序号,value=材质路径)，其他槽保持原样。\n同一部位若命中多个 Renderer(如多套 LOD)会一起处理。", "")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeCharMaterial : SimpleTask, IMemoryPackable<AT_ChangeCharMaterial>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ChangeCharMaterialFormatter : MemoryPackFormatter<AT_ChangeCharMaterial>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeCharMaterial value)
			{
				AT_ChangeCharMaterial.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeCharMaterial value)
			{
				AT_ChangeCharMaterial.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("MaterialType")]
		[MemoryPackOrder(0)]
		public CharMaterialController.MaterialType MaterialType;

		[fsSerializeAs("OnlyCurrentLod")]
		[MemoryPackOrder(1)]
		public bool OnlyCurrentLod;

		[fsSerializeAs("Mode")]
		[MemoryPackOrder(3)]
		public EChangeCharMaterialMode Mode;

		[fsSerializeAs("MaterialPaths")]
		[MemoryPackOrder(2)]
		public List<string> MaterialPaths = new List<string>();

		[fsSerializeAs("SlotMaterials")]
		[MemoryPackOrder(4)]
		public Dictionary<int, string> IndexMaterials = new Dictionary<int, string>();

		static AT_ChangeCharMaterial()
		{
			AT_ChangeCharMaterial.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_721_default;
			__obf_state_721_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00ec;
			__obf_state_721_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EChangeCharMaterialMode>)(new UnmanagedFormatter<EChangeCharMaterialMode>()));
				goto IL_00d6;
			__obf_state_721_8:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, string>>())
				{
					goto __obf_state_721_5;
				}
				return;
			__obf_state_721_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeCharMaterial>())
				{
					goto __obf_state_721_6;
				}
				goto IL_00bd;
			__obf_state_721_10:
				if (!MemoryPackFormatterProvider.IsRegistered<CharMaterialController.MaterialType>())
				{
					goto __obf_state_721_9;
				}
				goto IL_016f;
			__obf_state_721_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, string>>)(new DictionaryFormatter<int, string>()));
				return;
			__obf_state_721_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EChangeCharMaterialMode>())
				{
					goto __obf_state_721_4;
				}
				goto IL_00d6;
			__obf_state_721_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeCharMaterial>)(new AT_ChangeCharMaterialFormatter()));
				goto IL_00bd;
			__obf_state_721_7:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeCharMaterial[]>())
				{
					goto __obf_state_721_2;
				}
				goto IL_00f7;
			__obf_state_721_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_721_11;
				}
				goto IL_00ec;
			__obf_state_721_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeCharMaterial[]>)(new ArrayFormatter<AT_ChangeCharMaterial>()));
				goto IL_00f7;
			__obf_state_721_9:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharMaterialController.MaterialType>)(new UnmanagedFormatter<CharMaterialController.MaterialType>()));
					goto IL_016f;
				}
			IL_00ec:
				goto __obf_state_721_0;
			IL_00f7:
				goto __obf_state_721_10;
			IL_00d6:
				goto __obf_state_721_8;
			IL_016f:
				goto __obf_state_721_3;
			IL_00bd:
				goto __obf_state_721_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeCharMaterial? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.MaterialType, in value.OnlyCurrentLod);
			writer.WriteValue(in value.MaterialPaths);
			writer.WriteUnmanaged(in value.Mode);
			writer.WriteValue(in value.IndexMaterials);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeCharMaterial? value)
		{
			int num = 24;
			bool isUserDisabled = default;
			byte b = default;
			CharMaterialController.MaterialType materialType = default;
			bool onlyCurrentLod = default;
			List<string> materialPaths = default;
			EChangeCharMaterialMode mode = default;
			Dictionary<int, string> indexMaterials = default;
			byte b2 = default;
			int num2 = default;
			AT_ChangeCharMaterial aT_ChangeCharMaterial = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					value = null;
					goto IL_021c;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_05d3;
				case 14:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0344;
				case 36:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0436;
				case 31:
					value._isUserDisabled = isUserDisabled;
					value.MaterialType = materialType;
					value.OnlyCurrentLod = onlyCurrentLod;
					value.MaterialPaths = materialPaths;
					value.Mode = mode;
					value.IndexMaterials = indexMaterials;
					goto IL_021c;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EChangeCharMaterialMode>(out *(EChangeCharMaterialMode*)((UIntPtr)(&mode)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_05d3;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, string>?*)((UIntPtr)(&indexMaterials)));
					if (b != 6)
					{
					}
					goto IL_05d3;
				case 21:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0514;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_061a;
				case 34:
					isUserDisabled = value._isUserDisabled;
					materialType = value.MaterialType;
					onlyCurrentLod = value.OnlyCurrentLod;
					materialPaths = value.MaterialPaths;
					mode = value.Mode;
					indexMaterials = value.IndexMaterials;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.MaterialType>(out *(CharMaterialController.MaterialType*)((UIntPtr)(&materialType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&onlyCurrentLod)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&materialPaths)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EChangeCharMaterialMode>(out *(EChangeCharMaterialMode*)((UIntPtr)(&mode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, string>?*)((UIntPtr)(&indexMaterials)));
					goto IL_05ff;
				case 18:
					value.Mode = mode;
					goto IL_0514;
				case 42:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					materialType = (CharMaterialController.MaterialType)ExprUtility.Multiply((-1691519837), (0));
					onlyCurrentLod = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					materialPaths = null;
					mode = (EChangeCharMaterialMode)(0);
					indexMaterials = null;
					goto IL_0321;
				case 2:
					isUserDisabled = value._isUserDisabled;
					materialType = value.MaterialType;
					onlyCurrentLod = value.OnlyCurrentLod;
					materialPaths = value.MaterialPaths;
					mode = value.Mode;
					indexMaterials = value.IndexMaterials;
					goto IL_0321;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, CharMaterialController.MaterialType, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(CharMaterialController.MaterialType*)((UIntPtr)(&materialType)), out *(bool*)((UIntPtr)(&onlyCurrentLod)));
					materialPaths = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EChangeCharMaterialMode>(out *(EChangeCharMaterialMode*)((UIntPtr)(&mode)));
					indexMaterials = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, string>>();
					goto IL_0840;
				case 35:
					value.IndexMaterials = indexMaterials;
					goto IL_021c;
				case 43:
					value.OnlyCurrentLod = onlyCurrentLod;
					goto IL_06ce;
				case 30:
					value.MaterialPaths = materialPaths;
					goto IL_0195;
				case 44:
					value.Mode = mode;
					goto IL_01ec;
				case 9:
					value.OnlyCurrentLod = onlyCurrentLod;
					goto IL_0436;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&onlyCurrentLod)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_05d3;
				case 38:
					num = ((value != null) ? 2 : 42);
					break;
				case 49:
					num = ((b > b2) ? 16 : 38);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.MaterialType>(out *(CharMaterialController.MaterialType*)((UIntPtr)(&materialType)));
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_05d3;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&onlyCurrentLod)));
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_05d3;
				case 26:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05f3;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CharMaterialController.MaterialType>(out *(CharMaterialController.MaterialType*)((UIntPtr)(&materialType)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_05d3;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&materialPaths)));
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_05d3;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0251;
				case 15:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_021c;
				case 28:
					return;
				case 39:
					b2 = (byte)num2;
					num = ((b == b2) ? 3 : 49);
					break;
				case 1:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_06ce;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_05d3;
				case 52:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0195;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeCharMaterial)), ((b2)), ((b)));
					goto IL_021c;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_0684;
				case 51:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_01ec;
				case 22:
					if (value != null)
					{
						goto IL_05ff;
					}
					goto IL_0840;
				case 45:
					value.IndexMaterials = indexMaterials;
					goto IL_021c;
				case 12:
					value.MaterialType = materialType;
					goto IL_05f3;
				case 10:
				{
					AT_ChangeCharMaterial? obj = value;
					if (obj == null)
					{
						aT_ChangeCharMaterial = obj;
						num = 28;
					}
					else
					{
						aT_ChangeCharMaterial = obj;
						num = 33;
					}
					break;
				}
				case 3:
					num = ((value != null) ? 34 : 17);
					break;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0684;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 19;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 39;
					break;
				case 5:
					value = new AT_ChangeCharMaterial();
					num = ((!MemoryPackSerializer.release) ? 13 : 46);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&materialPaths)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_05d3;
				case 0:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_021c;
				case 4:
					value.MaterialType = materialType;
					goto IL_0344;
				case 46:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0251;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EChangeCharMaterialMode>(out *(EChangeCharMaterialMode*)((UIntPtr)(&mode)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_05d3;
				case 6:
					value.MaterialPaths = materialPaths;
					goto IL_061a;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<int, string>?*)((UIntPtr)(&indexMaterials)));
					_ = 6;
					goto IL_05d3;
				case 33:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeCharMaterial)).OnAfterDeserialize();
						return;
					}
					IL_05d3:
					num = 22;
					break;
					IL_01ec:
					num = 15;
					break;
					IL_0195:
					num = 51;
					break;
					IL_06ce:
					num = 23;
					break;
					IL_0840:
					num = 5;
					break;
					IL_0321:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 48);
						break;
					}
					goto IL_05d3;
					IL_0436:
					num = 52;
					break;
					IL_0684:
					num = 26;
					break;
					IL_05ff:
					num = 31;
					break;
					IL_0344:
					num = 1;
					break;
					IL_0251:
					num = 14;
					break;
					IL_061a:
					num = 21;
					break;
					IL_05f3:
					num = 36;
					break;
					IL_0514:
					num = 0;
					break;
					IL_021c:
					num = 10;
					break;
				}
			}
		}
	}
}
