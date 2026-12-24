namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("物体隐藏", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("GameObject")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_GameObjectHide : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_GameObjectHide>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_GameObjectHideFormatter : MemoryPackFormatter<CLIP_GameObjectHide>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectHide value)
			{
				CLIP_GameObjectHide.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectHide value)
			{
				CLIP_GameObjectHide.Deserialize(ref reader, ref value);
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
				int num = 1;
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
					case 0:
						return ((Effect)(effect)).EffectPrefab;
					}
					num = 0;
				}
			}
		}

		static CLIP_GameObjectHide()
		{
			CLIP_GameObjectHide.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_777_default;
			__obf_state_777_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectHide>)(new CLIP_GameObjectHideFormatter()));
				goto IL_007d;
			__obf_state_777_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectHide[]>())
				{
					goto __obf_state_777_3;
				}
				goto IL_009e;
			__obf_state_777_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_777_4;
				}
				return;
			__obf_state_777_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_777_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_GameObjectHide[]>)(new ArrayFormatter<CLIP_GameObjectHide>()));
				goto IL_009e;
			__obf_state_777_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_GameObjectHide>())
					{
						goto __obf_state_777_2;
					}
					goto IL_007d;
				}
			IL_009e:
				goto __obf_state_777_5;
			IL_007d:
				goto __obf_state_777_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_GameObjectHide? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_GameObjectHide? value)
		{
			int num = 18;
			int num2 = default;
			bool enable = default;
			byte b = default;
			FP fP = default;
			int id = default;
			int num3 = default;
			List<string> list = default;
			int uid = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					value.pointId = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_05bf;
				case 7:
					value._startTime = fP;
					goto IL_06d2;
				case 46:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 42:
					value.pointId = num2;
					return;
				case 35:
					value._startTime = fP;
					goto IL_063f;
				case 8:
					value._id = id;
					goto IL_04a5;
				case 19:
					value.effectId = num3;
					goto IL_04b1;
				case 20:
					value.pathList = list;
					goto IL_0405;
				case 1:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0292;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_05bf;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_05bf;
				case 54:
					value._id = id;
					goto IL_06ea;
				case 40:
					value.effectId = num3;
					goto IL_035f;
				case 38:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0405;
				case 4:
					value._uid = uid;
					goto IL_0867;
				case 28:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06d2;
				case 34:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.pathList = list;
					value.effectId = num3;
					value.pointId = num2;
					return;
				case 3:
					value._enable = enable;
					goto IL_04bd;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_04a5;
				case 5:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04bd;
				case 44:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_04f3;
				case 27:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_035f;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_05bf;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_05bf;
				case 24:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0867;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_05bf;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_05bf;
				case 22:
					value = new CLIP_GameObjectHide();
					num = (MemoryPackSerializer.release ? 17 : 49);
					break;
				case 39:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_04b1;
				case 49:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_06ea;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_05bf;
				case 43:
					num = ((b <= b2) ? 36 : 31);
					break;
				case 50:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.pathList;
					num3 = value.effectId;
					num2 = value.pointId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_015e;
				case 36:
					num = ((value != null) ? 52 : 10);
					break;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_GameObjectHide)), ((b2)), ((b)));
					return;
				case 51:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_063f;
				case 30:
					b2 = (byte)num4;
					num = ((b == b2) ? 53 : 43);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_05bf;
				case 53:
					num = ((value != null) ? 50 : 47);
					break;
				case 6:
					value._uid = uid;
					goto IL_04f3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 30;
					}
					else
					{
						num = 16;
					}
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_01a9;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_05bf;
				case 37:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0737;
				case 26:
					value.pathList = list;
					goto IL_0292;
				case 10:
					id = 0;
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					list = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_060b;
				case 52:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.pathList;
					num3 = value.effectId;
					num2 = value.pointId;
					goto IL_060b;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_05bf;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_05bf;
				case 12:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 16:
					value = null;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_05bf;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_05bf;
				case 32:
					if (value != null)
					{
						goto IL_015e;
					}
					goto IL_01a9;
				case 23:
					{
						value._enable = enable;
						goto IL_0737;
					}
					IL_063f:
					num = 37;
					break;
					IL_04f3:
					num = 1;
					break;
					IL_060b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 11);
						break;
					}
					goto IL_05bf;
					IL_05bf:
					num = 32;
					break;
					IL_0737:
					num = 44;
					break;
					IL_04bd:
					num = 24;
					break;
					IL_01a9:
					num = 22;
					break;
					IL_0867:
					num = 38;
					break;
					IL_06d2:
					num = 5;
					break;
					IL_035f:
					num = 46;
					break;
					IL_06ea:
					num = 28;
					break;
					IL_015e:
					num = 34;
					break;
					IL_0292:
					num = 39;
					break;
					IL_0405:
					num = 27;
					break;
					IL_04b1:
					num = 12;
					break;
					IL_04a5:
					num = 51;
					break;
				}
			}
		}
	}
}
