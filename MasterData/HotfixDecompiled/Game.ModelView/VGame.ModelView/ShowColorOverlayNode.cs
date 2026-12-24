namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示纯色遮罩", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ShowColorOverlayNode : TriggerNode, IMemoryPackable<ShowColorOverlayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ShowColorOverlayNodeFormatter : MemoryPackFormatter<ShowColorOverlayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowColorOverlayNode value)
			{
				ShowColorOverlayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShowColorOverlayNode value)
			{
				ShowColorOverlayNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("red")]
		[Game.Base.UniScript.CanvasCore.Design.Name("R(0-1)", 0)]
		[MemoryPackOrder(0)]
		public float red;

		[fsSerializeAs("green")]
		[Game.Base.UniScript.CanvasCore.Design.Name("G(0-1)", 0)]
		[MemoryPackOrder(1)]
		public float green;

		[fsSerializeAs("blue")]
		[Game.Base.UniScript.CanvasCore.Design.Name("B(0-1)", 0)]
		[MemoryPackOrder(2)]
		public float blue;

		[fsSerializeAs("fadeIn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("淡入时间", 0)]
		[MemoryPackOrder(3)]
		public float fadeIn;

		[fsSerializeAs("fadeOut")]
		[Game.Base.UniScript.CanvasCore.Design.Name("默认淡出时间", 0)]
		[MemoryPackOrder(4)]
		public float fadeOut = 1671585825;

		[fsSerializeAs("waitOpen")]
		[Game.Base.UniScript.CanvasCore.Design.Name("等待打开完毕", 0)]
		[MemoryPackOrder(5)]
		public bool waitOpen;

		public override bool blockOnPrepare => waitOpen;

		static ShowColorOverlayNode()
		{
			ShowColorOverlayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_903_default;
			__obf_state_903_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ShowColorOverlayNode[]>())
				{
					goto __obf_state_903_1;
				}
				goto IL_0026;
			__obf_state_903_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ShowColorOverlayNode>())
				{
					goto __obf_state_903_2;
				}
				goto IL_007c;
			__obf_state_903_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowColorOverlayNode>)(new ShowColorOverlayNodeFormatter()));
				goto IL_007c;
			__obf_state_903_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_903_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowColorOverlayNode[]>)(new ArrayFormatter<ShowColorOverlayNode>()));
				goto IL_0026;
			__obf_state_903_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_903_5;
					}
					return;
				}
			IL_0026:
				goto __obf_state_903_3;
			IL_007c:
				goto __obf_state_903_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowColorOverlayNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.red, in value.green, in value.blue, in value.fadeIn, in value.fadeOut, in value.waitOpen, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShowColorOverlayNode? value)
		{
			int num = 75;
			byte b = default;
			float num3 = default;
			byte b2 = default;
			int num4 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			float num7 = default;
			float num5 = default;
			float num8 = default;
			float num2 = default;
			bool flag = default;
			int num6 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_039a;
				case 54:
					value.red = num3;
					goto IL_01ad;
				case 40:
					value._grouptag = grouptag;
					goto IL_0a38;
				case 14:
					value._name = text2;
					goto IL_039a;
				case 47:
					b2 = (byte)num4;
					num = ((b == b2) ? 6 : 72);
					break;
				case 78:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.red = num3;
					value.green = num7;
					value.blue = num5;
					value.fadeIn = num8;
					value.fadeOut = num2;
					value.waitOpen = flag;
					value.nodeIndex = num6;
					return;
				case 76:
					if (6 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0903;
				case 43:
					value = new ShowColorOverlayNode();
					num = ((!MemoryPackSerializer.release) ? 50 : 15);
					break;
				case 61:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_02fa;
				case 33:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a38;
				case 1:
					value.fadeIn = num8;
					goto IL_0219;
				case 86:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0225;
				case 38:
					value._UID = uID;
					goto IL_046e;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_02fa;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_02fa;
				case 73:
					num = ((value != null) ? 82 : 16);
					break;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_02fa;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, float, float, float, float, bool, int>(out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num7)), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num8)), out *(float*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num6)));
					goto IL_0c99;
				case 42:
					value._ID = iD;
					goto IL_047a;
				case 67:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_02fa;
				case 50:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_08eb;
				case 15:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_046e;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.red;
					num7 = value.green;
					num5 = value.blue;
					num8 = value.fadeIn;
					num2 = value.fadeOut;
					flag = value.waitOpen;
					num6 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					goto IL_0ee7;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_02fa;
				case 34:
					if (13 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 62:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_047a;
				case 90:
					if (5 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0f08;
				case 85:
					value.waitOpen = flag;
					goto IL_0a2c;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 69;
						break;
					}
					goto IL_02fa;
				case 68:
					value.red = num3;
					goto IL_0a82;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 8)
					{
						num = 11;
						break;
					}
					goto IL_02fa;
				case 83:
					value.fadeIn = num8;
					goto IL_07fa;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 19;
						break;
					}
					goto IL_02fa;
				case 5:
					value.green = num7;
					goto IL_0402;
				case 56:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_01ad;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 60;
						break;
					}
					goto IL_02fa;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 18;
						break;
					}
					goto IL_02fa;
				case 36:
					if (9 <= b)
					{
						num = 84;
						break;
					}
					goto IL_06ee;
				case 29:
					if (13 <= b)
					{
						num = 70;
						break;
					}
					return;
				case 74:
					value._inputPortValues = inputPortValues;
					goto IL_0903;
				case 64:
					value = null;
					return;
				case 71:
					value._tag = text;
					goto IL_0231;
				case 77:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_02fa;
				case 87:
					if (7 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0a82;
				case 32:
					value.green = num7;
					goto IL_09e2;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_02fa;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					_ = 13;
					goto IL_02fa;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 10)
					{
						num = 66;
						break;
					}
					goto IL_02fa;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 77;
						break;
					}
					goto IL_02fa;
				case 21:
					value.fadeOut = num2;
					goto IL_0929;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 13)
					{
					}
					goto IL_02fa;
				case 6:
					num = ((value != null) ? 27 : 26);
					break;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_03f6;
				case 30:
					value._name = text2;
					goto IL_0b2c;
				case 53:
					value._grouptag = grouptag;
					goto IL_096c;
				case 88:
					value._ID = iD;
					goto IL_0f08;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num8)));
					if (b != 10)
					{
						num = 13;
						break;
					}
					goto IL_02fa;
				case 59:
					value._UID = uID;
					goto IL_08eb;
				case 7:
					value.fadeOut = num2;
					goto IL_01c5;
				case 20:
					if ((12) <= b)
					{
						num = 85;
						break;
					}
					goto IL_0a2c;
				case 9:
					value.waitOpen = flag;
					goto IL_03d4;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ShowColorOverlayNode)), ((b2)), ((b)));
					return;
				case 84:
					value.blue = num5;
					goto IL_06ee;
				case 51:
					value._tag = text;
					goto IL_0225;
				case 82:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.red;
					num7 = value.green;
					num5 = value.blue;
					num8 = value.fadeIn;
					num2 = value.fadeOut;
					flag = value.waitOpen;
					num6 = value.nodeIndex;
					goto IL_027f;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 91;
						break;
					}
					goto IL_02fa;
				case 37:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_01ea;
				case 81:
					if (11 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0929;
				case 72:
					num = ((b > b2) ? 0 : 73);
					break;
				case 23:
					if (11 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01c5;
				case 10:
					value.nodeIndex = num6;
					return;
				case 41:
					if (4 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0231;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_02fa;
				case 35:
					if (10 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0219;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 3;
						break;
					}
					goto IL_02fa;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 89;
						break;
					}
					goto IL_02fa;
				case 65:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0402;
				case 49:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03f6;
				case 80:
					if ((12) <= b)
					{
						num = 9;
						break;
					}
					goto IL_03d4;
				case 31:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_096c;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num7)));
					if (b != 8)
					{
						num = 12;
						break;
					}
					goto IL_02fa;
				case 16:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 1913848805;
					num7 = 1913848805;
					num5 = 1913848805;
					num8 = 1913848805;
					num2 = 1913848805;
					flag = (byte)(0) != 0;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_027f;
				case 70:
					value.nodeIndex = num6;
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 79;
						break;
					}
					goto IL_02fa;
				case 63:
					if (10 <= b)
					{
						num = 83;
						break;
					}
					goto IL_07fa;
				case 22:
					if (value == null)
					{
						goto IL_0c99;
					}
					goto IL_0ee7;
				case 57:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0b2c;
				case 58:
					value.blue = num5;
					goto IL_01ea;
				case 17:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					goto IL_09e2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 47;
					}
					else
					{
						num = 64;
					}
					break;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 45;
						break;
					}
					goto IL_02fa;
				case 3:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != (12))
						{
							num = 55;
							break;
						}
						goto IL_02fa;
					}
					IL_0a82:
					num = 65;
					break;
					IL_0a2c:
					num = 34;
					break;
					IL_0f08:
					num = 49;
					break;
					IL_02fa:
					num = 22;
					break;
					IL_0ee7:
					num = 78;
					break;
					IL_0a38:
					num = 86;
					break;
					IL_08eb:
					num = 48;
					break;
					IL_01ea:
					num = 35;
					break;
					IL_047a:
					num = 76;
					break;
					IL_027f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 67 : 8);
						break;
					}
					goto IL_02fa;
					IL_0c99:
					num = 43;
					break;
					IL_03d4:
					num = 29;
					break;
					IL_01ad:
					num = 17;
					break;
					IL_01c5:
					num = 80;
					break;
					IL_096c:
					num = 41;
					break;
					IL_0b2c:
					num = 31;
					break;
					IL_03f6:
					num = 87;
					break;
					IL_0903:
					num = 56;
					break;
					IL_0929:
					num = 20;
					break;
					IL_09e2:
					num = 36;
					break;
					IL_0231:
					num = 90;
					break;
					IL_046e:
					num = 57;
					break;
					IL_06ee:
					num = 63;
					break;
					IL_039a:
					num = 33;
					break;
					IL_0225:
					num = 62;
					break;
					IL_0402:
					num = 37;
					break;
					IL_0219:
					num = 81;
					break;
					IL_07fa:
					num = 23;
					break;
				}
			}
		}
	}
}
