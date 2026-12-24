namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("触发特效事件", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_EffectEvent : SimpleTask, IMemoryPackable<AT_EffectEvent>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_EffectEventFormatter : MemoryPackFormatter<AT_EffectEvent>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EffectEvent value)
			{
				AT_EffectEvent.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_EffectEvent value)
			{
				AT_EffectEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("effectKey")]
		[MemoryPackOrder(0)]
		public string effectKey;

		[fsSerializeAs("eventName")]
		[MemoryPackOrder(1)]
		public string eventName;

		[fsSerializeAs("del")]
		[MemoryPackOrder(2)]
		public bool delEffect;

		[fsSerializeAs("checkUnit")]
		[MemoryPackOrder(3)]
		public bool checkUnit;

		[fsSerializeAs("stopGhost")]
		[MemoryPackOrder(4)]
		public bool stopGhost;

		static AT_EffectEvent()
		{
			AT_EffectEvent.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_727_default;
			__obf_state_727_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EffectEvent>)(new AT_EffectEventFormatter()));
				goto IL_0037;
			__obf_state_727_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_EffectEvent>())
				{
					goto __obf_state_727_0;
				}
				goto IL_0037;
			__obf_state_727_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_EffectEvent[]>)(new ArrayFormatter<AT_EffectEvent>()));
				return;
			__obf_state_727_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_EffectEvent[]>())
					{
						goto __obf_state_727_2;
					}
					return;
				}
			IL_0037:
				goto __obf_state_727_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_EffectEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.effectKey);
			writer.WriteString(value.eventName);
			writer.WriteUnmanaged(in value.delEffect, in value.checkUnit, in value.stopGhost);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_EffectEvent? value)
		{
			int num = 7;
			bool flag3 = default;
			bool flag = default;
			byte b = default;
			bool isUserDisabled = default;
			bool flag2 = default;
			byte b2 = default;
			int num2 = default;
			string text2 = default;
			string text = default;
			AT_EffectEvent aT_EffectEvent = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					value.checkUnit = flag3;
					goto IL_0435;
				case 9:
					value.delEffect = flag;
					goto IL_0385;
				case 36:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0251;
				case 3:
					isUserDisabled = value._isUserDisabled;
					text2 = value.effectKey;
					text = value.eventName;
					flag = value.delEffect;
					flag3 = value.checkUnit;
					flag2 = value.stopGhost;
					goto IL_0589;
				case 23:
					num = ((value == null) ? 4 : 2);
					break;
				case 5:
					value = new AT_EffectEvent();
					num = ((!MemoryPackSerializer.release) ? 38 : 0);
					break;
				case 12:
					b2 = (byte)num2;
					num = ((b == b2) ? 23 : 1);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_02e7;
				case 29:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0435;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 24;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 12;
					break;
				case 41:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0465;
				case 50:
					value.effectKey = text2;
					goto IL_0251;
				case 18:
					value.stopGhost = flag2;
					goto IL_0465;
				case 22:
					value.delEffect = flag;
					goto IL_06ef;
				case 34:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0647;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_02e7;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_02e7;
				case 10:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0465;
				case 6:
					return;
				case 20:
					value.stopGhost = flag2;
					goto IL_0465;
				case 1:
					num = ((b <= b2) ? 19 : 17);
					break;
				case 51:
					value._isUserDisabled = isUserDisabled;
					goto IL_044d;
				case 39:
					if (value != null)
					{
						goto IL_028f;
					}
					goto IL_03d7;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_06e3;
				case 24:
					value = null;
					goto IL_0465;
				case 48:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_01a9;
				case 27:
					value.checkUnit = flag3;
					goto IL_01a9;
				case 35:
					value.eventName = text;
					goto IL_0647;
				case 21:
					value._isUserDisabled = isUserDisabled;
					value.effectKey = text2;
					value.eventName = text;
					value.delEffect = flag;
					value.checkUnit = flag3;
					value.stopGhost = flag2;
					goto IL_0465;
				case 40:
					value.effectKey = text2;
					goto IL_0631;
				case 19:
					num = ((value != null) ? 3 : 26);
					break;
				case 26:
					isUserDisabled = (byte)(0) != 0;
					text2 = null;
					text = null;
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_0589;
				case 0:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_044d;
				case 49:
					value.eventName = text;
					goto IL_02f3;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 45;
						break;
					}
					goto IL_02e7;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_02e7;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_03d7;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_EffectEvent)), ((b2)), ((b)));
					goto IL_0465;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_02e7;
				case 2:
					isUserDisabled = value._isUserDisabled;
					text2 = value.effectKey;
					text = value.eventName;
					flag = value.delEffect;
					flag3 = value.checkUnit;
					flag2 = value.stopGhost;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_028f;
				case 15:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0385;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_02e7;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 6;
					goto IL_02e7;
				case 38:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_06e3;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_02e7;
				case 30:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02f3;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_02e7;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 6)
					{
					}
					goto IL_02e7;
				case 37:
				{
					AT_EffectEvent? obj = value;
					if (obj == null)
					{
						aT_EffectEvent = obj;
						num = 6;
					}
					else
					{
						aT_EffectEvent = obj;
						num = 16;
					}
					break;
				}
				case 46:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0631;
				case 28:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_06ef;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_02e7;
				case 16:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_EffectEvent)).OnAfterDeserialize();
						return;
					}
					IL_0647:
					num = 28;
					break;
					IL_06ef:
					num = 29;
					break;
					IL_02e7:
					num = 39;
					break;
					IL_0465:
					num = 37;
					break;
					IL_0251:
					num = 34;
					break;
					IL_02f3:
					num = 15;
					break;
					IL_0435:
					num = 10;
					break;
					IL_0631:
					num = 30;
					break;
					IL_0589:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 52);
						break;
					}
					goto IL_02e7;
					IL_01a9:
					num = 41;
					break;
					IL_06e3:
					num = 36;
					break;
					IL_028f:
					num = 21;
					break;
					IL_03d7:
					num = 5;
					break;
					IL_044d:
					num = 46;
					break;
					IL_0385:
					num = 48;
					break;
				}
			}
		}
	}
}
