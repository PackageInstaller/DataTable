namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("加载AdditiveObject", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LoadAdditiveObjectNode : TriggerNode, IMemoryPackable<LoadAdditiveObjectNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LoadAdditiveObjectNodeFormatter : MemoryPackFormatter<LoadAdditiveObjectNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LoadAdditiveObjectNode value)
			{
				LoadAdditiveObjectNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LoadAdditiveObjectNode value)
			{
				LoadAdditiveObjectNode.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("res")]
		[Game.Base.UniScript.CanvasCore.Design.Name("资源路径", 0)]
		[MemoryPackOrder(0)]
		public string res;

		[BlackboardOnly]
		[fsSerializeAs("load")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否加载", 0)]
		[MemoryPackOrder(1)]
		public bool load;

		public GameObject obj;

		static LoadAdditiveObjectNode()
		{
			LoadAdditiveObjectNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LoadAdditiveObjectNode[]>)(new ArrayFormatter<LoadAdditiveObjectNode>()));
					goto IL_0066;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<LoadAdditiveObjectNode>())
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<LoadAdditiveObjectNode[]>())
					{
						num = 4;
						continue;
					}
					goto IL_0066;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<LoadAdditiveObjectNode>)(new LoadAdditiveObjectNodeFormatter()));
						break;
					}
					IL_0066:
					num = 3;
					continue;
				}
				num = 5;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LoadAdditiveObjectNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.load, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LoadAdditiveObjectNode? value)
		{
			int num = 38;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string text3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value = new LoadAdditiveObjectNode();
					num = ((!MemoryPackSerializer.release) ? 46 : 19);
					break;
				case 58:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0721;
				case 16:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					flag = value.load;
					num3 = value.nodeIndex;
					goto IL_0a58;
				case 66:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_02bb;
				case 2:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.load = flag;
					value.nodeIndex = num3;
					return;
				case 48:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_01b7;
				case 31:
					value.load = flag;
					goto IL_04c2;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_083c;
				case 52:
					value.load = flag;
					goto IL_07e4;
				case 44:
					if (value != null)
					{
						goto IL_02ed;
					}
					goto IL_02f9;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_083c;
				case 49:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					text3 = null;
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_0a58;
				case 25:
					value._UID = uID;
					goto IL_0953;
				case 22:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0260;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LoadAdditiveObjectNode)), ((b2)), ((b)));
					return;
				case 19:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_049e;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_083c;
				case 57:
					value._name = text2;
					goto IL_02bb;
				case 32:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 63;
						break;
					}
					goto IL_083c;
				case 11:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04c2;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_0721;
				case 56:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_083c;
				case 60:
					value._tag = text;
					goto IL_068e;
				case 67:
					if (4 <= b)
					{
						num = 60;
						break;
					}
					goto IL_068e;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num3)));
					goto IL_02f9;
				case 0:
					value.res = text3;
					goto IL_0947;
				case 28:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					flag = value.load;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_02ed;
				case 37:
					value.res = text3;
					goto IL_06e9;
				case 10:
					value._ID = iD;
					goto IL_08b1;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_083c;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_083c;
				case 20:
					value.nodeIndex = num3;
					return;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_083c;
				case 23:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0453;
				case 6:
					value._name = text2;
					goto IL_07d8;
				case 12:
					value = null;
					return;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 53 : 17);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 9;
					goto IL_083c;
				case 15:
					value._ID = iD;
					goto IL_01b7;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 64;
						break;
					}
					goto IL_083c;
				case 9:
					value.nodeIndex = num3;
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_083c;
				case 36:
					num = ((value == null) ? 49 : 16);
					break;
				case 55:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_099f;
				case 29:
					if (9 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_083c;
				case 61:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_04aa;
				case 17:
					num = ((b > b2) ? 42 : 36);
					break;
				case 7:
					value._tag = text;
					goto IL_04aa;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
					}
					goto IL_083c;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0260;
				case 51:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07d8;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_083c;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 65;
						break;
					}
					goto IL_083c;
				case 46:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0953;
				case 62:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0947;
				case 21:
					value._grouptag = grouptag;
					goto IL_0453;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 59;
						break;
					}
					goto IL_083c;
				case 53:
					num = ((value != null) ? 28 : 24);
					break;
				case 5:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07e4;
				case 1:
					if (9 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 33:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_06e9;
				case 50:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_08b1;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_083c;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 27;
						break;
					}
					goto IL_083c;
				case 45:
					value._UID = uID;
					goto IL_049e;
				case 54:
					value._grouptag = grouptag;
					goto IL_099f;
				default:
					{
						if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num2 = (MemoryPackSerializer.release ? 9 : 9);
							num = 4;
						}
						else
						{
							num = 12;
						}
						break;
					}
					IL_068e:
					num = 50;
					break;
					IL_083c:
					num = 44;
					break;
					IL_02bb:
					num = 23;
					break;
					IL_049e:
					num = 66;
					break;
					IL_0a58:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 14);
						break;
					}
					goto IL_083c;
					IL_0260:
					num = 62;
					break;
					IL_0953:
					num = 51;
					break;
					IL_04aa:
					num = 48;
					break;
					IL_099f:
					num = 61;
					break;
					IL_02ed:
					num = 2;
					break;
					IL_02f9:
					num = 3;
					break;
					IL_07e4:
					num = 29;
					break;
					IL_07d8:
					num = 55;
					break;
					IL_0453:
					num = 67;
					break;
					IL_04c2:
					num = 1;
					break;
					IL_0721:
					num = 33;
					break;
					IL_08b1:
					num = 58;
					break;
					IL_06e9:
					num = 5;
					break;
					IL_0947:
					num = 11;
					break;
					IL_01b7:
					num = 22;
					break;
				}
			}
		}
	}
}
