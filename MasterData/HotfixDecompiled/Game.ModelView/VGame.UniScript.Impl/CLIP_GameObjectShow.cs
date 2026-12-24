namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("物体显示", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("GameObject")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_GameObjectShow : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_GameObjectShow>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_GameObjectShowFormatter : MemoryPackFormatter<CLIP_GameObjectShow>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectShow value)
			{
				CLIP_GameObjectShow.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectShow value)
			{
				CLIP_GameObjectShow.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pl")]
		[MemoryPackOrder(0)]
		public List<string> pathList = new List<string>();

		[fsSerializeAs("eid")]
		[MemoryPackOrder(1)]
		public int effectId;

		[fsSerializeAs("p")]
		[MemoryPackOrder(2)]
		public int pointId;

		[UsedImplicitly]
		[ResourceMapping(EResourceMappingType.Effect, 0)]
		private string _res
		{
			get
			{
				int num = 0;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					default:
						effect = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((pointId));
						if (effect != null)
						{
							break;
						}
						return string.Empty;
					case 1:
						return ((Effect)(effect)).EffectPrefab;
					}
					num = 1;
				}
			}
		}

		static CLIP_GameObjectShow()
		{
			CLIP_GameObjectShow.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_778_default;
			__obf_state_778_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectShow[]>())
				{
					goto __obf_state_778_1;
				}
				goto IL_0026;
			__obf_state_778_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectShow>)(new CLIP_GameObjectShowFormatter()));
				goto IL_003c;
			__obf_state_778_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_778_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectShow>())
				{
					goto __obf_state_778_5;
				}
				goto IL_003c;
			__obf_state_778_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectShow[]>)(new ArrayFormatter<CLIP_GameObjectShow>()));
				goto IL_0026;
			__obf_state_778_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						goto __obf_state_778_4;
					}
					return;
				}
			IL_0026:
				goto __obf_state_778_0;
			IL_003c:
				goto __obf_state_778_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectShow? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteValue(in value.pathList);
			writer.WriteUnmanaged(in value.effectId, in value.pointId);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectShow? value)
		{
			int num = 11;
			int num2 = default;
			byte b = default;
			bool enable = default;
			int id = default;
			int num3 = default;
			int uid = default;
			FP fP = default;
			List<string> list = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_06e9;
				case 30:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0918;
				case 53:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04b3;
				case 10:
					value = null;
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_06e9;
				case 20:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0884;
				case 50:
					value._id = id;
					goto IL_0614;
				case 39:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_01e4;
				case 43:
					value.pointId = num3;
					return;
				case 26:
					num = ((value != null) ? 29 : 48);
					break;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_06e9;
				case 31:
					num = ((value != null) ? 22 : 13);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_06e9;
				case 29:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.pathList;
					num2 = value.effectId;
					num3 = value.pointId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0646;
				case 9:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 40:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_071b;
				case 4:
					num = ((b <= b2) ? 31 : 0);
					break;
				case 24:
					value.effectId = num2;
					goto IL_01e4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 10;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 15;
					break;
				case 35:
					value.pathList = list;
					goto IL_01b3;
				case 13:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_027e;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_GameObjectShow)), ((b2)), ((b)));
					return;
				case 54:
					if (value == null)
					{
						goto IL_025a;
					}
					goto IL_0646;
				case 49:
					value._enable = enable;
					goto IL_071b;
				case 27:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 1:
					value._enable = enable;
					goto IL_0110;
				case 15:
					b2 = (byte)num4;
					num = ((b == b2) ? 26 : 4);
					break;
				case 22:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.pathList;
					num2 = value.effectId;
					num3 = value.pointId;
					goto IL_027e;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_06e9;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_06e9;
				case 55:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.pathList = list;
					value.effectId = num2;
					value.pointId = num3;
					return;
				case 23:
					value.pointId = num3;
					return;
				case 42:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0110;
				case 21:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0614;
				case 3:
					value.effectId = num2;
					goto IL_015e;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_025a;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_06e9;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_06e9;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_06e9;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_06e9;
				case 45:
					value._startTime = fP;
					goto IL_07d0;
				case 52:
					value._id = id;
					goto IL_0918;
				case 36:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01d8;
				case 33:
					value._startTime = fP;
					goto IL_04b3;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0544;
				case 47:
					value = new CLIP_GameObjectShow();
					num = ((!MemoryPackSerializer.release) ? 30 : 21);
					break;
				case 7:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_015e;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_06e9;
				case 34:
					value._uid = uid;
					goto IL_0544;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_06e9;
				case 28:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_07d0;
				case 32:
					value._uid = uid;
					goto IL_0884;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_06e9;
				case 8:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01b3;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_06e9;
				case 17:
					{
						value.pathList = list;
						goto IL_01d8;
					}
					IL_0614:
					num = 28;
					break;
					IL_06e9:
					num = 54;
					break;
					IL_071b:
					num = 20;
					break;
					IL_0544:
					num = 36;
					break;
					IL_01d8:
					num = 39;
					break;
					IL_07d0:
					num = 42;
					break;
					IL_0884:
					num = 8;
					break;
					IL_0646:
					num = 55;
					break;
					IL_015e:
					num = 27;
					break;
					IL_0918:
					num = 53;
					break;
					IL_0110:
					num = 19;
					break;
					IL_025a:
					num = 47;
					break;
					IL_027e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 51 : 16);
						break;
					}
					goto IL_06e9;
					IL_04b3:
					num = 40;
					break;
					IL_01b3:
					num = 7;
					break;
					IL_01e4:
					num = 9;
					break;
				}
			}
		}
	}
}
