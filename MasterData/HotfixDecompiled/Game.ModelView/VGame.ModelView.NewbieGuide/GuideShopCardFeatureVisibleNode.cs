namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("芯盒-控制商店心得卡详情显隐", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideShopCardFeatureVisibleNode : GuideFlowNodeBase, IMemoryPackable<GuideShopCardFeatureVisibleNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideShopCardFeatureVisibleNodeFormatter : MemoryPackFormatter<GuideShopCardFeatureVisibleNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideShopCardFeatureVisibleNode value)
			{
				GuideShopCardFeatureVisibleNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideShopCardFeatureVisibleNode value)
			{
				GuideShopCardFeatureVisibleNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("第几个item", 0)]
		[fsSerializeAs("N")]
		[MemoryPackOrder(1)]
		public int N = 1;

		[Game.Base.UniScript.CanvasCore.Design.Name("显示特性", 0)]
		[fsSerializeAs("ShowFeature")]
		[MemoryPackOrder(2)]
		public bool ShowFeature = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static GuideShopCardFeatureVisibleNode()
		{
			GuideShopCardFeatureVisibleNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideShopCardFeatureVisibleNode[]>)(new ArrayFormatter<GuideShopCardFeatureVisibleNode>()));
					break;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideShopCardFeatureVisibleNode[]>())
					{
						num = 4;
						continue;
					}
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideShopCardFeatureVisibleNode>())
					{
						num = 5;
						continue;
					}
					goto IL_006c;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 5:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideShopCardFeatureVisibleNode>)(new GuideShopCardFeatureVisibleNodeFormatter()));
						goto IL_006c;
					}
					IL_006c:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideShopCardFeatureVisibleNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1698596379), (-1555418321)) : (11));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.N, in value.ShowFeature, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideShopCardFeatureVisibleNode? value)
		{
			int num = 6;
			byte b = default;
			int iD = default;
			bool isCheckpoint = default;
			byte b2 = default;
			int checkpointStepId = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int n = default;
			bool showFeature = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 56:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 62;
						break;
					}
					goto IL_092c;
				case 4:
					value._grouptag = grouptag;
					goto IL_0a9e;
				case 55:
					value._ID = iD;
					goto IL_0944;
				case 38:
					value.IsCheckpoint = isCheckpoint;
					goto IL_09e2;
				case 58:
					value._tag = text2;
					goto IL_0273;
				case 71:
					if (7 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0692;
				case 27:
					num = ((b <= b2) ? 69 : 7);
					break;
				case 50:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					goto IL_045b;
				case 36:
					if (4 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0273;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideShopCardFeatureVisibleNode)), ((b2)), ((b)));
					return;
				case 63:
					value._ID = iD;
					goto IL_02c3;
				case 35:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0338;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_058c;
				case 0:
					value._name = text;
					goto IL_0894;
				case 3:
					value.nodeIndex = num2;
					return;
				case 62:
					value._UID = uID;
					goto IL_092c;
				case 66:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					n = 0;
					showFeature = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_02e7;
				case 60:
					if (9 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0db5;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_058c;
				case 10:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0944;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&n)));
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_058c;
				case 75:
					value = null;
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_07b2;
				case 15:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0b2a;
				case 73:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int>(out *(int*)((UIntPtr)(&n)), out *(bool*)((UIntPtr)(&showFeature)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0397;
				case 1:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					goto IL_087c;
				case 33:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.N = n;
					value.ShowFeature = showFeature;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 34:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0dfc;
				case 25:
					if (5 <= b)
					{
						num = 63;
						break;
					}
					goto IL_02c3;
				case 59:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0c4d;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 74;
						break;
					}
					goto IL_058c;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 45;
						break;
					}
					goto IL_058c;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_058c;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 53;
						break;
					}
					goto IL_058c;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showFeature)));
					if (b != 8)
					{
						num = 81;
						break;
					}
					goto IL_058c;
				case 78:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					n = value.N;
					showFeature = value.ShowFeature;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_02e7;
				case 11:
					value._tag = text2;
					goto IL_0b2a;
				case 48:
					value._name = text;
					goto IL_0c4d;
				case 26:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_038b;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_058c;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
					}
					goto IL_058c;
				case 29:
					value._UID = uID;
					goto IL_038b;
				case 77:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 3;
						break;
					}
					return;
				case 44:
					value.N = n;
					goto IL_04e0;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&n)));
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_058c;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_058c;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_058c;
				case 51:
					if (10 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0cc7;
				case 76:
					num = ((value != null) ? 72 : 73);
					break;
				case 69:
					num = ((value == null) ? 66 : 78);
					break;
				case 70:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_058c;
				case 17:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0cc7;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0320;
				case 20:
					value.nodeIndex = num2;
					return;
				case 40:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0894;
				case 52:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0338;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_058c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 31);
					}
					else
					{
						num = 75;
					}
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 10)
					{
						num = 47;
						break;
					}
					goto IL_058c;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_024a;
				case 22:
					b2 = (byte)num4;
					num = ((b != b2) ? 27 : 76);
					break;
				case 54:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_024a;
				case 79:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_04e0;
				case 64:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_09e2;
				case 67:
					value.N = n;
					goto IL_0692;
				case 31:
					num3 = 11;
					goto IL_0dfc;
				case 65:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_07b2;
				case 8:
					if (value == null)
					{
						goto IL_0397;
					}
					goto IL_0686;
				case 72:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					n = value.N;
					showFeature = value.ShowFeature;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&n)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showFeature)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0686;
				case 9:
					value.ShowFeature = showFeature;
					goto IL_087c;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showFeature)));
					if (b != 8)
					{
						num = 23;
						break;
					}
					goto IL_058c;
				case 80:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0a9e;
				case 12:
					if (11 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 11;
					goto IL_058c;
				case 61:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0320;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_058c;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_058c;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_058c;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_058c;
				case 43:
					value = new GuideShopCardFeatureVisibleNode();
					num = ((!MemoryPackSerializer.release) ? 56 : 26);
					break;
				case 49:
					value.ShowFeature = showFeature;
					goto IL_045b;
				case 68:
					{
						value.CheckpointStepId = checkpointStepId;
						goto IL_0db5;
					}
					IL_0a9e:
					num = 15;
					break;
					IL_087c:
					num = 52;
					break;
					IL_0397:
					num = 43;
					break;
					IL_0b2a:
					num = 25;
					break;
					IL_07b2:
					num = 36;
					break;
					IL_0686:
					num = 33;
					break;
					IL_092c:
					num = 59;
					break;
					IL_024a:
					num = 79;
					break;
					IL_0692:
					num = 1;
					break;
					IL_0db5:
					num = 51;
					break;
					IL_02e7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 70);
						break;
					}
					goto IL_058c;
					IL_0273:
					num = 10;
					break;
					IL_0320:
					num = 71;
					break;
					IL_09e2:
					num = 12;
					break;
					IL_0894:
					num = 80;
					break;
					IL_0cc7:
					num = 77;
					break;
					IL_058c:
					num = 8;
					break;
					IL_04e0:
					num = 50;
					break;
					IL_0338:
					num = 64;
					break;
					IL_02c3:
					num = 61;
					break;
					IL_038b:
					num = 40;
					break;
					IL_0944:
					num = 54;
					break;
					IL_045b:
					num = 60;
					break;
					IL_0c4d:
					num = 65;
					break;
					IL_0dfc:
					num4 = num3;
					num = 22;
					break;
				}
			}
		}
	}
}
