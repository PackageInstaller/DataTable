namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成全局镜头", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationDisplayGlobalNode : CutsceneNodeBase, IMemoryPackable<CultivationDisplayGlobalNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationDisplayGlobalNodeFormatter : MemoryPackFormatter<CultivationDisplayGlobalNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayGlobalNode value)
			{
				CultivationDisplayGlobalNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayGlobalNode value)
			{
				CultivationDisplayGlobalNode.Deserialize(ref reader, ref value);
			}
		}

		public string GetGlobalCutscenePath()
		{
			return "Dialogues/8004/8004_DialogueNode-1.prefab";
		}

		static CultivationDisplayGlobalNode()
		{
			CultivationDisplayGlobalNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_910_default;
			__obf_state_910_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_910_0;
				}
				goto IL_00f7;
			__obf_state_910_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00f7;
			__obf_state_910_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_910_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayGlobalNode>())
				{
					goto __obf_state_910_1;
				}
				goto IL_002e;
			__obf_state_910_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayGlobalNode>)(new CultivationDisplayGlobalNodeFormatter()));
				goto IL_002e;
			__obf_state_910_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayGlobalNode[]>)(new ArrayFormatter<CultivationDisplayGlobalNode>()));
				goto IL_0036;
			__obf_state_910_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayGlobalNode[]>())
				{
					goto __obf_state_910_6;
				}
				goto IL_0036;
			__obf_state_910_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						goto __obf_state_910_7;
					}
					return;
				}
			IL_0036:
				goto __obf_state_910_3;
			IL_00f7:
				goto __obf_state_910_4;
			IL_002e:
				goto __obf_state_910_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayGlobalNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayGlobalNode? value)
		{
			int num = 58;
			List<string> hideGoList = default;
			byte b = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int graphIndex = default;
			List<string> showGoList = default;
			string text3 = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 32:
					value._tag = text2;
					goto IL_070d;
				case 40:
					value._UID = uID;
					goto IL_09d0;
				case 67:
					value.HideGoList = hideGoList;
					goto IL_067a;
				case 72:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0c00;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0bb8;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0bb8;
				case 71:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 62;
						break;
					}
					return;
				case 35:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0cf4;
				case 59:
					value._name = text;
					goto IL_0618;
				case 43:
					if (7 <= b)
					{
						num = 81;
						break;
					}
					goto IL_06cc;
				case 13:
					if (value != null)
					{
						goto IL_0ad5;
					}
					goto IL_0b7e;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 10)
					{
						num = 70;
						break;
					}
					goto IL_0bb8;
				case 79:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					num3 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_0ad5;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_0bb8;
				case 68:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0889;
				case 53:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0618;
				case 9:
					if (10 <= b)
					{
						num = 67;
						break;
					}
					goto IL_067a;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 11;
					goto IL_0bb8;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 10)
					{
						num = 24;
						break;
					}
					goto IL_0bb8;
				case 50:
					value.nodeIndex = num3;
					goto IL_0b72;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_0bb8;
				case 16:
					num2 = 11;
					goto IL_0dde;
				case 28:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0d0c;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_0bb8;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_0d0c;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 73;
						break;
					}
					goto IL_0bb8;
				case 14:
					value = null;
					return;
				case 74:
					value._ID = iD;
					goto IL_04f3;
				case 36:
					value.ShowGoList = showGoList;
					return;
				case 20:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0169;
				case 17:
					value.res = text3;
					goto IL_084e;
				case 51:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text3 = null;
					num3 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_019d;
				case 37:
					num = ((value != null) ? 75 : 51);
					break;
				case 23:
					value.GraphIndex = graphIndex;
					goto IL_0889;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0bb8;
				case 27:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0c89;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_0bb8;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_0bb8;
				case 29:
					value._name = text;
					goto IL_01d8;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 11)
					{
					}
					goto IL_0bb8;
				case 49:
					b2 = (byte)num4;
					num = ((b == b2) ? 46 : 61);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 47 : 16);
					}
					else
					{
						num = 14;
					}
					break;
				case 45:
					value._ID = iD;
					goto IL_06c0;
				case 64:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0bb8;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0cf4;
				case 0:
					value.HideGoList = hideGoList;
					goto IL_03dd;
				case 54:
					if (5 <= b)
					{
						num = 74;
						break;
					}
					goto IL_04f3;
				case 46:
					num = ((value != null) ? 79 : 5);
					break;
				case 7:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0826;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_0bb8;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_0bb8;
				case 10:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 65;
						break;
					}
					goto IL_0bb8;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0b7e;
				case 30:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01d8;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0bb8;
				case 60:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b72;
				case 77:
					value._UID = uID;
					goto IL_02b1;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_0bb8;
				case 34:
					value.nodeIndex = num3;
					goto IL_0c00;
				case 25:
					value.GraphIndex = graphIndex;
					goto IL_0755;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationDisplayGlobalNode)), ((b2)), ((b)));
					return;
				case 78:
					if (10 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03dd;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0bb8;
				case 31:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 36;
						break;
					}
					return;
				case 57:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_09d0;
				case 69:
					value = new CultivationDisplayGlobalNode();
					num = (MemoryPackSerializer.release ? 26 : 57);
					break;
				case 8:
					value._tag = text2;
					goto IL_0826;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.nodeIndex = num3;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 62:
					value.ShowGoList = showGoList;
					return;
				case 81:
					value.res = text3;
					goto IL_06cc;
				case 26:
					if ((1) <= b)
					{
						num = 77;
						break;
					}
					goto IL_02b1;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_0bb8;
				case 21:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					goto IL_084e;
				case 75:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					num3 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_019d;
				case 52:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_070d;
				case 61:
					num = ((b <= b2) ? 37 : 6);
					break;
				case 73:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0bb8;
				case 63:
					value._grouptag = grouptag;
					goto IL_0169;
				case 47:
					num2 = 11;
					goto IL_0dde;
				case 76:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_06c0;
				case 48:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0755;
				case 3:
					{
						value._grouptag = grouptag;
						goto IL_0c89;
					}
					IL_04f3:
					num = 28;
					break;
					IL_0d0c:
					num = 43;
					break;
					IL_0dde:
					num4 = num2;
					num = 49;
					break;
					IL_09d0:
					num = 53;
					break;
					IL_0755:
					num = 78;
					break;
					IL_02b1:
					num = 30;
					break;
					IL_0b72:
					num = 68;
					break;
					IL_0826:
					num = 76;
					break;
					IL_0bb8:
					num = 13;
					break;
					IL_03dd:
					num = 71;
					break;
					IL_0889:
					num = 9;
					break;
					IL_06c0:
					num = 35;
					break;
					IL_070d:
					num = 54;
					break;
					IL_0c00:
					num = 48;
					break;
					IL_01d8:
					num = 20;
					break;
					IL_0ad5:
					num = 39;
					break;
					IL_0b7e:
					num = 69;
					break;
					IL_0c89:
					num = 52;
					break;
					IL_06cc:
					num = 72;
					break;
					IL_019d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 56);
						break;
					}
					goto IL_0bb8;
					IL_0618:
					num = 27;
					break;
					IL_067a:
					num = 31;
					break;
					IL_084e:
					num = 60;
					break;
					IL_0cf4:
					num = 21;
					break;
					IL_0169:
					num = 7;
					break;
				}
			}
		}
	}
}
