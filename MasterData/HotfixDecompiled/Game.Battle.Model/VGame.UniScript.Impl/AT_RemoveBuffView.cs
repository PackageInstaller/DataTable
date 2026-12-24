namespace VGame.UniScript.Impl
{
	[Name("移除Buff图标", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_RemoveBuffView : SimpleTask, IMemoryPackable<AT_RemoveBuffView>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_RemoveBuffViewFormatter : MemoryPackFormatter<AT_RemoveBuffView>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RemoveBuffView value)
			{
				AT_RemoveBuffView.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_RemoveBuffView value)
			{
				AT_RemoveBuffView.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[MemoryPackOrder(0)]
		public string key = "Default";

		static AT_RemoveBuffView()
		{
			AT_RemoveBuffView.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2289_default;
			__obf_state_2289_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RemoveBuffView[]>)(new ArrayFormatter<AT_RemoveBuffView>()));
				return;
			__obf_state_2289_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_RemoveBuffView>)(new AT_RemoveBuffViewFormatter()));
				goto IL_005e;
			__obf_state_2289_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_RemoveBuffView>())
				{
					goto __obf_state_2289_3;
				}
				goto IL_005e;
			__obf_state_2289_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_RemoveBuffView[]>())
					{
						goto __obf_state_2289_1;
					}
					return;
				}
			IL_005e:
				goto __obf_state_2289_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_RemoveBuffView? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.key);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_RemoveBuffView? value)
		{
			int num = 18;
			byte b2 = default;
			bool isUserDisabled = default;
			string text = default;
			byte b = default;
			int num2 = default;
			AT_RemoveBuffView aT_RemoveBuffView = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if ((1) <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0223;
				case 3:
					if (2 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_011b;
				case 2:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0276;
				case 9:
					num = ((b2 > b) ? 25 : 5);
					break;
				case 6:
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 8;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 28;
					break;
				case 16:
					isUserDisabled = value._isUserDisabled;
					text = value.key;
					goto IL_03ae;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0395;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_033e;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 0;
						break;
					}
					goto IL_033e;
				case 28:
					b = (byte)num2;
					num = ((b2 == b) ? 1 : 9);
					break;
				case 8:
					value = null;
					goto IL_011b;
				case 24:
					value.key = text;
					goto IL_011b;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_0223;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.key = text;
					goto IL_011b;
				case 17:
					value = new AT_RemoveBuffView();
					num = (MemoryPackSerializer.release ? 13 : 19);
					break;
				case 11:
					value.key = text;
					goto IL_011b;
				case 5:
					num = ((value != null) ? 16 : 14);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 15;
						break;
					}
					goto IL_0326;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
					}
					goto IL_033e;
				case 20:
				{
					AT_RemoveBuffView? obj = value;
					if (obj == null)
					{
						aT_RemoveBuffView = obj;
						num = 6;
					}
					else
					{
						aT_RemoveBuffView = obj;
						num = 7;
					}
					break;
				}
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_033e;
				case 22:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_011b;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_0326;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_RemoveBuffView)), ((b)), ((b2)));
					goto IL_011b;
				case 10:
					if (value != null)
					{
						goto IL_0276;
					}
					goto IL_0395;
				case 1:
					num = ((value == null) ? 4 : 2);
					break;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					goto IL_03ae;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_RemoveBuffView)).OnAfterDeserialize();
						return;
					}
					IL_0395:
					num = 17;
					break;
					IL_03ae:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 23);
						break;
					}
					goto IL_033e;
					IL_0276:
					num = 26;
					break;
					IL_0326:
					num = 22;
					break;
					IL_011b:
					num = 20;
					break;
					IL_033e:
					num = 10;
					break;
					IL_0223:
					num = 3;
					break;
				}
			}
		}
	}
}
