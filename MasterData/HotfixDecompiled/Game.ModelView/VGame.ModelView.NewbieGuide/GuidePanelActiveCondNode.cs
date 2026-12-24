namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("面板开启判断", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuidePanelActiveCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuidePanelActiveCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuidePanelActiveCondNodeFormatter : MemoryPackFormatter<GuidePanelActiveCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePanelActiveCondNode value)
			{
				GuidePanelActiveCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuidePanelActiveCondNode value)
			{
				GuidePanelActiveCondNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("PanelName")]
		[MemoryPackOrder(1)]
		public string PanelName = "";

		[fsSerializeAs("ActiveRequired")]
		[MemoryPackOrder(2)]
		public bool ActiveRequired = (byte)(1) != 0;

		static GuidePanelActiveCondNode()
		{
			GuidePanelActiveCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1228_default;
			__obf_state_1228_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuidePanelActiveCondNode>())
				{
					goto __obf_state_1228_0;
				}
				goto IL_0063;
			__obf_state_1228_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1228_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1228_1;
				}
				return;
			__obf_state_1228_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePanelActiveCondNode[]>)(new ArrayFormatter<GuidePanelActiveCondNode>()));
				goto IL_0045;
			__obf_state_1228_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePanelActiveCondNode>)(new GuidePanelActiveCondNodeFormatter()));
				goto IL_0063;
			__obf_state_1228_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuidePanelActiveCondNode[]>())
					{
						goto __obf_state_1228_5;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_1228_4;
			IL_0063:
				goto __obf_state_1228_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePanelActiveCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.PanelName);
			writer.WriteUnmanaged(in value.ActiveRequired, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuidePanelActiveCondNode? value)
		{
			int num = 1;
			int iD = default;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string panelName = default;
			bool activeRequired = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_0404;
				case 39:
					value = null;
					return;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0404;
				case 59:
					value._UID = uID;
					goto IL_05da;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0404;
				case 30:
					value._tag = text2;
					goto IL_0249;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0404;
				case 13:
					num = ((b > b2) ? 10 : 56);
					break;
				case 24:
					value._ID = iD;
					goto IL_0ae8;
				case 20:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 18:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_083f;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0404;
				case 2:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_07c0;
				case 54:
					if (2 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0905;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0404;
				case 3:
					if (8 <= b)
					{
						num = 63;
						break;
					}
					goto IL_08f9;
				case 34:
					value._grouptag = grouptag;
					goto IL_07cc;
				case 61:
					b2 = (byte)num3;
					num = ((b == b2) ? 48 : 13);
					break;
				case 33:
					if (value != null)
					{
						goto IL_0304;
					}
					goto IL_0857;
				case 48:
					num = ((value == null) ? 7 : 16);
					break;
				case 19:
					value._UID = uID;
					goto IL_0a31;
				case 35:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02c2;
				case 6:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0450;
				case 26:
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0404;
				case 57:
					value.PanelName = panelName;
					goto IL_0450;
				case 56:
					num = ((value == null) ? 62 : 38);
					break;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_0404;
				case 64:
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_0404;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					panelName = value.PanelName;
					activeRequired = value.ActiveRequired;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&activeRequired)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0304;
				case 67:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0ae8;
				case 58:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_014c;
				case 15:
					value._name = text;
					goto IL_031c;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0404;
				case 4:
					value.ActiveRequired = activeRequired;
					goto IL_02c2;
				case 14:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_07cc;
				case 50:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_031c;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					panelName = value.PanelName;
					activeRequired = value.ActiveRequired;
					num2 = value.nodeIndex;
					goto IL_0863;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0404;
				case 17:
					value = new GuidePanelActiveCondNode();
					num = (MemoryPackSerializer.release ? 51 : 55);
					break;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_071a;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_06b9;
				case 62:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					panelName = null;
					activeRequired = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0863;
				case 0:
					value._ID = iD;
					goto IL_083f;
				case 63:
					value.ActiveRequired = activeRequired;
					goto IL_08f9;
				case 25:
					value._tag = text2;
					goto IL_07c0;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&activeRequired)));
					if (b != 8)
					{
						num = 47;
						break;
					}
					goto IL_0404;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0404;
				case 66:
					value._name = text;
					goto IL_0905;
				case 42:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 39;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 61;
					break;
				case 41:
					value._grouptag = grouptag;
					goto IL_014c;
				case 28:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0249;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_0404;
				case 11:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 55:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0a31;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0404;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_05da;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0404;
				case 49:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06b9;
				case 27:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_071a;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_0404;
				case 60:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0703;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.PanelName = panelName;
					value.ActiveRequired = activeRequired;
					value.nodeIndex = num2;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuidePanelActiveCondNode)), ((b2)), ((b)));
					return;
				case 40:
					value.nodeIndex = num2;
					return;
				case 52:
					value.PanelName = panelName;
					goto IL_0703;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&activeRequired)));
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0404;
				case 7:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&activeRequired)), out *(int*)((UIntPtr)(&num2)));
						goto IL_0857;
					}
					IL_0703:
					num = 35;
					break;
					IL_02c2:
					num = 11;
					break;
					IL_0a31:
					num = 50;
					break;
					IL_0404:
					num = 33;
					break;
					IL_0304:
					num = 44;
					break;
					IL_0857:
					num = 17;
					break;
					IL_07cc:
					num = 28;
					break;
					IL_06b9:
					num = 60;
					break;
					IL_071a:
					num = 6;
					break;
					IL_08f9:
					num = 20;
					break;
					IL_0863:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 29);
						break;
					}
					goto IL_0404;
					IL_0249:
					num = 18;
					break;
					IL_0905:
					num = 14;
					break;
					IL_07c0:
					num = 67;
					break;
					IL_031c:
					num = 58;
					break;
					IL_014c:
					num = 2;
					break;
					IL_083f:
					num = 49;
					break;
					IL_05da:
					num = 54;
					break;
					IL_0ae8:
					num = 27;
					break;
					IL_0450:
					num = 3;
					break;
				}
			}
		}
	}
}
