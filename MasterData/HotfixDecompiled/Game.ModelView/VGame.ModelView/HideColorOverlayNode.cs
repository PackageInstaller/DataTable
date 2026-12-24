namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("关闭纯色遮罩", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("FFE4C4", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class HideColorOverlayNode : TriggerNode, IMemoryPackable<HideColorOverlayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class HideColorOverlayNodeFormatter : MemoryPackFormatter<HideColorOverlayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref HideColorOverlayNode value)
			{
				HideColorOverlayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref HideColorOverlayNode value)
			{
				HideColorOverlayNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("fadeOut")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡出时间", 0)]
		[MemoryPackOrder(0)]
		public float fadeOut = 1671585825;

		[fsSerializeAs("delay")]
		[Game.Base.UniScript.CanvasCore.Design.Name("延迟关闭", 0)]
		[MemoryPackOrder(1)]
		public float delay;

		public override bool blockOnPrepare
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((!(fadeOut <= 1913848805)) ? 1 : 0) == 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!(delay <= 1913848805)) ? 0 : 2);
				}
			}
		}

		static HideColorOverlayNode()
		{
			HideColorOverlayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_904_default;
			__obf_state_904_0:
				if (!MemoryPackFormatterProvider.IsRegistered<HideColorOverlayNode[]>())
				{
					goto __obf_state_904_1;
				}
				goto IL_00a6;
			__obf_state_904_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<HideColorOverlayNode>)(new HideColorOverlayNodeFormatter()));
				goto IL_009b;
			__obf_state_904_default:
				if (!MemoryPackFormatterProvider.IsRegistered<HideColorOverlayNode>())
				{
					goto __obf_state_904_4;
				}
				goto IL_009b;
			__obf_state_904_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_904_2;
				}
				return;
			__obf_state_904_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<HideColorOverlayNode[]>)(new ArrayFormatter<HideColorOverlayNode>()));
				goto IL_00a6;
			__obf_state_904_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a6:
				goto __obf_state_904_3;
			IL_009b:
				goto __obf_state_904_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref HideColorOverlayNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.fadeOut, in value.delay, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref HideColorOverlayNode? value)
		{
			int num = 18;
			byte b = default;
			float num5 = default;
			Dictionary<string, object> inputPortValues = default;
			float num4 = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0681;
				case 56:
					value._grouptag = grouptag;
					goto IL_05bb;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 8)
					{
						num = 35;
						break;
					}
					goto IL_06b1;
				case 27:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0133;
				case 59:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_02f8;
				case 46:
					value._grouptag = grouptag;
					goto IL_0264;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_06b1;
				case 55:
					value._name = text;
					goto IL_0133;
				case 24:
					value.fadeOut = num4;
					goto IL_021c;
				case 52:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 53:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02b5;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 62;
						break;
					}
					goto IL_06b1;
				case 37:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0477;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.fadeOut;
					num5 = value.delay;
					num2 = value.nodeIndex;
					goto IL_0889;
				case 10:
					value._name = text;
					goto IL_02b5;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_06b1;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_06b1;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(HideColorOverlayNode)), ((b2)), ((b)));
					return;
				case 1:
					if (value != null)
					{
						goto IL_0571;
					}
					goto IL_0637;
				case 40:
					value = new HideColorOverlayNode();
					num = (MemoryPackSerializer.release ? 20 : 64);
					break;
				case 29:
					value._tag = text2;
					goto IL_0477;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_06b1;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_06b1;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_04ee;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 8)
					{
						num = 33;
						break;
					}
					goto IL_06b1;
				case 22:
					num = ((b <= b2) ? 14 : 13);
					break;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_06b1;
				case 62:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_06b1;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_06b1;
				case 64:
					if ((1) <= b)
					{
						num = 67;
						break;
					}
					goto IL_087d;
				case 8:
					value._tag = text2;
					goto IL_05df;
				case 34:
					value._ID = iD;
					goto IL_0597;
				case 65:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0264;
				case 9:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_05bb;
				case 31:
					value.delay = num5;
					goto IL_0972;
				case 41:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0a2e;
				case 44:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_021c;
				case 23:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 30:
					value.delay = num5;
					goto IL_0681;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 47;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 63;
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_06b1;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_06b1;
				case 66:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_06b1;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num4 = value.fadeOut;
					num5 = value.delay;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0571;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float, int>(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0637;
				case 57:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 58;
						break;
					}
					goto IL_06b1;
				case 20:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0a22;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_06b1;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_06b1;
				case 25:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_05df;
				case 14:
					num = ((value != null) ? 12 : 17);
					break;
				case 54:
					value._ID = iD;
					goto IL_02f8;
				case 38:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0972;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_06b1;
				case 3:
					value._UID = uID;
					goto IL_0a22;
				case 45:
					num = ((value == null) ? 39 : 43);
					break;
				case 21:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0597;
				case 16:
					value.nodeIndex = num2;
					return;
				case 0:
					value.fadeOut = num4;
					goto IL_02cd;
				case 67:
					value._UID = uID;
					goto IL_087d;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num4 = 1913848805;
					num5 = 1913848805;
					num2 = 0;
					goto IL_0889;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.fadeOut = num4;
					value.delay = num5;
					value.nodeIndex = num2;
					return;
				case 47:
					value = null;
					return;
				case 63:
					b2 = (byte)num3;
					num = ((b != b2) ? 22 : 45);
					break;
				case 6:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_04ee;
				case 61:
					value.nodeIndex = num2;
					return;
				case 2:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02cd;
				case 28:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0a2e;
					}
					IL_02cd:
					num = 36;
					break;
					IL_0264:
					num = 25;
					break;
					IL_0571:
					num = 5;
					break;
					IL_0637:
					num = 40;
					break;
					IL_0a22:
					num = 27;
					break;
					IL_05bb:
					num = 37;
					break;
					IL_0889:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 66);
						break;
					}
					goto IL_06b1;
					IL_02f8:
					num = 41;
					break;
					IL_0133:
					num = 9;
					break;
					IL_0477:
					num = 59;
					break;
					IL_0a2e:
					num = 2;
					break;
					IL_0972:
					num = 23;
					break;
					IL_0681:
					num = 52;
					break;
					IL_0597:
					num = 6;
					break;
					IL_05df:
					num = 21;
					break;
					IL_02b5:
					num = 65;
					break;
					IL_087d:
					num = 53;
					break;
					IL_06b1:
					num = 1;
					break;
					IL_021c:
					num = 38;
					break;
					IL_04ee:
					num = 44;
					break;
				}
			}
		}
	}
}
