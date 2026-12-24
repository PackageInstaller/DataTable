namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("拍脸图", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideFacePopNode : GuideFlowNodeBase, IMemoryPackable<GuideFacePopNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideFacePopNodeFormatter : MemoryPackFormatter<GuideFacePopNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFacePopNode value)
			{
				GuideFacePopNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideFacePopNode value)
			{
				GuideFacePopNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("引导图配置ID(TipsID)", 0)]
		[fsSerializeAs("TipsID")]
		[MemoryPackOrder(1)]
		public int TipsID;

		[NonSerialized]
		public Flow cachedFlow;

		static GuideFacePopNode()
		{
			GuideFacePopNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1222_default;
			__obf_state_1222_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFacePopNode[]>)(new ArrayFormatter<GuideFacePopNode>()));
				goto IL_0061;
			__obf_state_1222_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1222_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFacePopNode>)(new GuideFacePopNodeFormatter()));
				goto IL_0069;
			__obf_state_1222_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFacePopNode[]>())
				{
					goto __obf_state_1222_5;
				}
				goto IL_0061;
			__obf_state_1222_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFacePopNode>())
				{
					goto __obf_state_1222_0;
				}
				goto IL_0069;
			__obf_state_1222_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1222_1;
					}
					return;
				}
			IL_0061:
				goto __obf_state_1222_3;
			IL_0069:
				goto __obf_state_1222_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFacePopNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.TipsID, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideFacePopNode? value)
		{
			int num = 44;
			byte b = default;
			bool isCheckpoint = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			int tipsID = default;
			int checkpointStepId = default;
			int num2 = default;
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
				case 15:
					if (8 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0320;
				case 42:
					value = null;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 69;
						break;
					}
					goto IL_05d3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 48 : 75);
					}
					else
					{
						num = 42;
					}
					break;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_08bd;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_05d3;
				case 10:
					num = ((b <= b2) ? 18 : 45);
					break;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					tipsID = ExprUtility.Multiply((-1691519837), (0));
					checkpointStepId = ExprUtility.Multiply((-1691519837), (0));
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_041f;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 8;
						break;
					}
					goto IL_05d3;
				case 28:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06a1;
				case 40:
					value.nodeIndex = num2;
					return;
				case 62:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0884;
				case 20:
					value.nodeIndex = num2;
					return;
				case 64:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0397;
				case 38:
					value._ID = iD;
					goto IL_0473;
				case 33:
					if (2 <= b)
					{
						num = 71;
						break;
					}
					goto IL_02e3;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 66;
						break;
					}
					goto IL_05d3;
				case 57:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0473;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_05d3;
				case 14:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_067d;
				case 60:
					if (9 <= b)
					{
						num = 55;
						break;
					}
					goto IL_06ad;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 8)
					{
						num = 26;
						break;
					}
					goto IL_05d3;
				case 23:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0b8e;
				case 22:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0c9d;
				case 55:
					value.IsCheckpoint = isCheckpoint;
					goto IL_06ad;
				case 9:
					if ((1) <= b)
					{
						num = 72;
						break;
					}
					goto IL_020d;
				case 5:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0c85;
				case 35:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0342;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 70;
						break;
					}
					goto IL_05d3;
				case 74:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_0843;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool, int>(out *(int*)((UIntPtr)(&tipsID)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_02ef;
				case 11:
					value._name = text;
					goto IL_0c85;
				case 43:
					if (9 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0788;
				case 53:
					b2 = (byte)num4;
					num = ((b != b2) ? 10 : 36);
					break;
				case 68:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					tipsID = value.TipsID;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_041f;
				case 75:
					num3 = 10;
					goto IL_0cd1;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_05d3;
				case 0:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0b8e;
				case 25:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08bd;
				case 2:
					value.TipsID = tipsID;
					goto IL_0342;
				case 16:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_037e;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_05d3;
				case 63:
					value._tag = text2;
					goto IL_0843;
				case 3:
					value._grouptag = grouptag;
					goto IL_0912;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 9)
					{
						num = 73;
						break;
					}
					goto IL_05d3;
				case 18:
					num = ((value != null) ? 68 : 7);
					break;
				case 71:
					value._name = text;
					goto IL_02e3;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_05d3;
				case 48:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cd1;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideFacePopNode)), ((b2)), ((b)));
					return;
				case 36:
					num = ((value != null) ? 41 : 39);
					break;
				case 34:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0912;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_0c9d;
				case 72:
					value._UID = uID;
					goto IL_020d;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					if (b != 7)
					{
						num = 17;
						break;
					}
					goto IL_05d3;
				case 31:
					value._tag = text2;
					goto IL_067d;
				case 6:
					value._ID = iD;
					goto IL_0397;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					if (b != 7)
					{
						num = 65;
						break;
					}
					goto IL_05d3;
				case 67:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 40;
						break;
					}
					return;
				case 49:
					value._grouptag = grouptag;
					goto IL_06a1;
				case 30:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0788;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					tipsID = value.TipsID;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0195;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_05d3;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_05d3;
				case 13:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TipsID = tipsID;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 12:
					if (10 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 59:
					if (value != null)
					{
						goto IL_0195;
					}
					goto IL_02ef;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_05d3;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_05d3;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_05d3;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_05d3;
				case 47:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0320;
				case 19:
					value = new GuideFacePopNode();
					num = ((!MemoryPackSerializer.release) ? 62 : 9);
					break;
				case 51:
					value._UID = uID;
					goto IL_0884;
				case 52:
					value.TipsID = tipsID;
					goto IL_037e;
				case 1:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 61;
							break;
						}
						goto IL_05d3;
					}
					IL_0320:
					num = 43;
					break;
					IL_06ad:
					num = 67;
					break;
					IL_05d3:
					num = 59;
					break;
					IL_067d:
					num = 64;
					break;
					IL_0195:
					num = 13;
					break;
					IL_02e3:
					num = 28;
					break;
					IL_0473:
					num = 22;
					break;
					IL_0912:
					num = 14;
					break;
					IL_0397:
					num = 25;
					break;
					IL_037e:
					num = 0;
					break;
					IL_0cd1:
					num4 = num3;
					num = 53;
					break;
					IL_0884:
					num = 5;
					break;
					IL_0788:
					num = 12;
					break;
					IL_02ef:
					num = 19;
					break;
					IL_0843:
					num = 57;
					break;
					IL_06a1:
					num = 74;
					break;
					IL_0342:
					num = 15;
					break;
					IL_08bd:
					num = 16;
					break;
					IL_0c85:
					num = 34;
					break;
					IL_020d:
					num = 33;
					break;
					IL_041f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 50);
						break;
					}
					goto IL_05d3;
					IL_0c9d:
					num = 35;
					break;
					IL_0b8e:
					num = 60;
					break;
				}
			}
		}
	}
}
