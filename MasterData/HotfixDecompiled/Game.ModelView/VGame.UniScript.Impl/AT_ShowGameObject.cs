namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("GameObject显隐开关", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowGameObject : SimpleTask, IMemoryPackable<AT_ShowGameObject>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowGameObjectFormatter : MemoryPackFormatter<AT_ShowGameObject>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowGameObject value)
			{
				AT_ShowGameObject.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowGameObject value)
			{
				AT_ShowGameObject.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("path")]
		[MemoryPackOrder(0)]
		public string path;

		[fsSerializeAs("bActive")]
		[MemoryPackOrder(1)]
		public bool bActive;

		static AT_ShowGameObject()
		{
			AT_ShowGameObject.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_753_default;
			__obf_state_753_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowGameObject>)(new AT_ShowGameObjectFormatter()));
				goto IL_0074;
			__obf_state_753_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowGameObject[]>())
				{
					goto __obf_state_753_1;
				}
				return;
			__obf_state_753_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowGameObject>())
				{
					goto __obf_state_753_3;
				}
				goto IL_0074;
			__obf_state_753_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowGameObject[]>)(new ArrayFormatter<AT_ShowGameObject>()));
					return;
				}
			IL_0074:
				goto __obf_state_753_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowGameObject? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.path);
			writer.WriteUnmanaged(in value.bActive);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowGameObject? value)
		{
			int num = 33;
			AT_ShowGameObject aT_ShowGameObject = default;
			bool isUserDisabled = default;
			bool flag = default;
			string text = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
				{
					AT_ShowGameObject? obj = value;
					if (obj == null)
					{
						aT_ShowGameObject = obj;
						num = 29;
					}
					else
					{
						aT_ShowGameObject = obj;
						num = 10;
					}
					break;
				}
				case 16:
					if (value == null)
					{
						goto IL_0259;
					}
					goto IL_03ef;
				case 32:
					isUserDisabled = value._isUserDisabled;
					text = value.path;
					flag = value.bActive;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_03ef;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
					}
					goto IL_0156;
				case 8:
					value.bActive = flag;
					goto IL_0241;
				case 1:
					num = ((b > b2) ? 23 : 3);
					break;
				case 12:
					value.bActive = flag;
					goto IL_0241;
				case 29:
					return;
				case 11:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0241;
				case 19:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					flag = (byte)(0) != 0;
					goto IL_03e4;
				case 7:
					value.path = text;
					goto IL_04e2;
				case 6:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_02ba;
				case 28:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0241;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowGameObject)), ((b2)), ((b)));
					goto IL_0241;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0156;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0156;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0259;
				case 4:
					value = null;
					goto IL_0241;
				case 34:
					isUserDisabled = value._isUserDisabled;
					text = value.path;
					flag = value.bActive;
					goto IL_03e4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 9;
					}
					else
					{
						num = 4;
					}
					break;
				case 26:
					value = new AT_ShowGameObject();
					num = (MemoryPackSerializer.release ? 17 : 27);
					break;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 15);
					break;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0156;
				case 15:
					num = ((value == null) ? 31 : 32);
					break;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_0515;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d2;
				case 21:
					value.path = text;
					goto IL_02ba;
				case 17:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0515;
				case 2:
					value._isUserDisabled = isUserDisabled;
					value.path = text;
					value.bActive = flag;
					goto IL_0241;
				case 27:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_01d2;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 3;
					goto IL_0156;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0156;
				case 3:
					num = ((value != null) ? 34 : 19);
					break;
				case 20:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_04e2;
				case 10:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowGameObject)).OnAfterDeserialize();
						return;
					}
					IL_0241:
					num = 14;
					break;
					IL_02ba:
					num = 28;
					break;
					IL_01d2:
					num = 20;
					break;
					IL_0515:
					num = 6;
					break;
					IL_04e2:
					num = 11;
					break;
					IL_03e4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 30);
						break;
					}
					goto IL_0156;
					IL_0156:
					num = 16;
					break;
					IL_03ef:
					num = 2;
					break;
					IL_0259:
					num = 26;
					break;
				}
			}
		}
	}
}
