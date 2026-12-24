namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("切换区域", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SwitchRegionNode : TriggerNode, IMemoryPackable<SwitchRegionNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SwitchRegionNodeFormatter : MemoryPackFormatter<SwitchRegionNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchRegionNode value)
			{
				SwitchRegionNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchRegionNode value)
			{
				SwitchRegionNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("RegionID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("目标区域ID", 0)]
		[MemoryPackOrder(0)]
		public int RegionID;

		static SwitchRegionNode()
		{
			SwitchRegionNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchRegionNode[]>)(new ArrayFormatter<SwitchRegionNode>()));
					goto IL_0050;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchRegionNode>)(new SwitchRegionNodeFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchRegionNode>())
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<SwitchRegionNode[]>())
						{
							num = 5;
							continue;
						}
						goto IL_0050;
					}
					IL_0050:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchRegionNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.RegionID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchRegionNode? value)
		{
			int num = 17;
			byte b = default;
			int num2 = default;
			int regionID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 58:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_066d;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_066d;
				case 5:
					value.nodeIndex = num2;
					return;
				case 46:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01c8;
				case 43:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_08f5;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 58;
						break;
					}
					goto IL_066d;
				case 61:
					value._name = text;
					goto IL_0767;
				case 55:
					value = null;
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&regionID)));
					if (b != 7)
					{
						num = 3;
						break;
					}
					goto IL_066d;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					regionID = value.RegionID;
					num2 = value.nodeIndex;
					goto IL_012f;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_066d;
				case 60:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05e1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 55;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 1;
					break;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_066d;
				case 31:
					value._grouptag = grouptag;
					goto IL_03b5;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_066d;
				case 34:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0117;
				case 44:
					value._tag = text2;
					goto IL_056b;
				case 30:
					value = new SwitchRegionNode();
					num = (MemoryPackSerializer.release ? 49 : 28);
					break;
				case 15:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03b5;
				case 49:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_016b;
				case 56:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0123;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_066d;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_066d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_066d;
				case 1:
					b2 = (byte)num3;
					num = ((b != b2) ? 27 : 39);
					break;
				case 52:
					num = ((value == null) ? 10 : 42);
					break;
				case 59:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03cb;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_066d;
				case 37:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					value.RegionID = regionID;
					goto IL_0685;
				case 22:
					value._UID = uID;
					goto IL_01f1;
				case 50:
					value._name = text;
					goto IL_0529;
				case 41:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0685;
				case 45:
					value.nodeIndex = num2;
					return;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.RegionID = regionID;
					value.nodeIndex = num2;
					return;
				case 27:
					num = ((b <= b2) ? 52 : 47);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&regionID)));
					if (b != 7)
					{
						num = 9;
						break;
					}
					goto IL_066d;
				case 13:
					value._tag = text2;
					goto IL_0117;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchRegionNode)), ((b2)), ((b)));
					return;
				case 23:
					value._UID = uID;
					goto IL_016b;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_05e1;
				case 19:
					value._grouptag = grouptag;
					goto IL_0123;
				case 11:
					value._ID = iD;
					goto IL_01c8;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&regionID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0583;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_066d;
				case 12:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_066d;
				case 16:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0529;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_066d;
				case 0:
					value._ID = iD;
					goto IL_03cb;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					regionID = 0;
					num2 = 0;
					goto IL_012f;
				case 4:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_056b;
				case 39:
					num = ((value != null) ? 2 : 14);
					break;
				case 57:
					if (value == null)
					{
						goto IL_0583;
					}
					goto IL_0622;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_08de;
				case 28:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_01f1;
				case 53:
					value.RegionID = regionID;
					goto IL_08f5;
				case 18:
					if (2 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0767;
				case 25:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08de;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_066d;
				case 2:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						regionID = value.RegionID;
						num2 = value.nodeIndex;
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&regionID)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						goto IL_0622;
					}
					IL_01c8:
					num = 60;
					break;
					IL_08de:
					num = 43;
					break;
					IL_0622:
					num = 29;
					break;
					IL_056b:
					num = 46;
					break;
					IL_0117:
					num = 59;
					break;
					IL_03b5:
					num = 34;
					break;
					IL_0583:
					num = 30;
					break;
					IL_0767:
					num = 56;
					break;
					IL_0529:
					num = 15;
					break;
					IL_01f1:
					num = 16;
					break;
					IL_0685:
					num = 12;
					break;
					IL_03cb:
					num = 25;
					break;
					IL_066d:
					num = 57;
					break;
					IL_08f5:
					num = 37;
					break;
					IL_05e1:
					num = 41;
					break;
					IL_012f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 35);
						break;
					}
					goto IL_066d;
					IL_0123:
					num = 4;
					break;
					IL_016b:
					num = 18;
					break;
				}
			}
		}
	}
}
