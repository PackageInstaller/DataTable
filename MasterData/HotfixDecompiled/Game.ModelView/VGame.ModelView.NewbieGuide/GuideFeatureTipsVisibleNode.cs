namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("芯盒-控制心得卡详情显隐", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideFeatureTipsVisibleNode : GuideFlowNodeBase, IMemoryPackable<GuideFeatureTipsVisibleNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideFeatureTipsVisibleNodeFormatter : MemoryPackFormatter<GuideFeatureTipsVisibleNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFeatureTipsVisibleNode value)
			{
				GuideFeatureTipsVisibleNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideFeatureTipsVisibleNode value)
			{
				GuideFeatureTipsVisibleNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("格子坐标", 0)]
		[fsSerializeAs("Cells")]
		[MemoryPackOrder(1)]
		public string Cells;

		[Game.Base.UniScript.CanvasCore.Design.Name("是否显示", 0)]
		[fsSerializeAs("Show")]
		[MemoryPackOrder(2)]
		public bool Show = (byte)(1) != 0;

		static GuideFeatureTipsVisibleNode()
		{
			GuideFeatureTipsVisibleNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1223_default;
			__obf_state_1223_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFeatureTipsVisibleNode[]>())
				{
					goto __obf_state_1223_1;
				}
				goto IL_0060;
			__obf_state_1223_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFeatureTipsVisibleNode>())
				{
					goto __obf_state_1223_0;
				}
				goto IL_0068;
			__obf_state_1223_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1223_5;
				}
				return;
			__obf_state_1223_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1223_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFeatureTipsVisibleNode>)(new GuideFeatureTipsVisibleNodeFormatter()));
				goto IL_0068;
			__obf_state_1223_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFeatureTipsVisibleNode[]>)(new ArrayFormatter<GuideFeatureTipsVisibleNode>()));
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_1223_4;
			IL_0068:
				goto __obf_state_1223_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFeatureTipsVisibleNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.Cells);
			writer.WriteUnmanaged(in value.Show, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideFeatureTipsVisibleNode? value)
		{
			int num = 33;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool show = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num4 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string cells = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 20:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, int>(out *(bool*)((UIntPtr)(&show)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num4)));
					goto IL_066c;
				case 46:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cells = value.Cells;
					show = value.Show;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num4 = value.nodeIndex;
					goto IL_0da5;
				case 70:
					if (value == null)
					{
						goto IL_066c;
					}
					goto IL_08f5;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0a0e;
				case 66:
					if (10 <= b)
					{
						num = 77;
						break;
					}
					goto IL_023c;
				case 69:
					value._name = text2;
					goto IL_0997;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 10)
					{
						num = 27;
						break;
					}
					goto IL_0a0e;
				case 18:
					if (9 <= b)
					{
						num = 3;
						break;
					}
					goto IL_08b6;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0a0e;
				case 71:
					num = ((value == null) ? 1 : 46);
					break;
				case 49:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0b5e;
				case 50:
					if (4 <= b)
					{
						num = 67;
						break;
					}
					goto IL_09c5;
				case 42:
					if (9 <= b)
					{
						num = 53;
						break;
					}
					goto IL_049e;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&show)));
					if (b != 8)
					{
						num = 78;
						break;
					}
					goto IL_0a0e;
				case 54:
					value._ID = iD;
					goto IL_0492;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0a0e;
				case 5:
					if (11 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 1:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					cells = null;
					show = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0da5;
				case 64:
					if (11 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideFeatureTipsVisibleNode)), ((b2)), ((b)));
					return;
				case 81:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cells = value.Cells;
					show = value.Show;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&show)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_08f5;
				case 65:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0b81;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_0a0e;
				case 67:
					value._tag = text;
					goto IL_09c5;
				case 3:
					value.CheckpointStepId = checkpointStepId;
					goto IL_08b6;
				case 35:
					num2 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e00;
				case 76:
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 62;
						break;
					}
					goto IL_0a0e;
				case 79:
					value._name = text2;
					goto IL_02ac;
				case 48:
					value.Cells = cells;
					goto IL_0b81;
				case 60:
					value.Cells = cells;
					goto IL_0346;
				case 25:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06b1;
				case 37:
					if (10 <= b)
					{
						num = 72;
						break;
					}
					goto IL_02a0;
				case 77:
					value.IsCheckpoint = isCheckpoint;
					goto IL_023c;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0248;
				case 28:
					value._tag = text;
					goto IL_09de;
				case 21:
					value._grouptag = grouptag;
					goto IL_0bba;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 35 : 55);
					}
					else
					{
						num = 45;
					}
					break;
				case 0:
					if (2 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0997;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0a0e;
				case 22:
					num = ((b <= b2) ? 71 : 34);
					break;
				case 74:
					b2 = (byte)num3;
					num = ((b != b2) ? 22 : 8);
					break;
				case 32:
					value._UID = uID;
					goto IL_06a5;
				case 31:
					value.Show = show;
					goto IL_06b1;
				case 30:
					if (2 <= b)
					{
						num = 79;
						break;
					}
					goto IL_02ac;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 39;
						break;
					}
					goto IL_0a0e;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&show)));
					if (b != 8)
					{
						num = 14;
						break;
					}
					goto IL_0a0e;
				case 41:
					if (8 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0362;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0a0e;
				case 75:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0bba;
				case 73:
					value = new GuideFeatureTipsVisibleNode();
					num = ((!MemoryPackSerializer.release) ? 61 : 68);
					break;
				case 2:
					value._UID = uID;
					goto IL_042e;
				case 55:
					num2 = 11;
					goto IL_0e00;
				case 57:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0346;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 80;
						break;
					}
					goto IL_0a0e;
				case 45:
					value = null;
					return;
				case 12:
					value.nodeIndex = num4;
					return;
				case 11:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_09b9;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 58;
						break;
					}
					goto IL_0a0e;
				case 8:
					num = ((value == null) ? 20 : 81);
					break;
				case 19:
					value.nodeIndex = num4;
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0a0e;
				case 44:
					value._grouptag = grouptag;
					goto IL_0b5e;
				case 53:
					value.CheckpointStepId = checkpointStepId;
					goto IL_049e;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 76;
						break;
					}
					goto IL_0a0e;
				case 4:
					value._ID = iD;
					goto IL_0bc6;
				case 15:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0492;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 24;
						break;
					}
					goto IL_0a0e;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0a0e;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_09b9;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Cells = cells;
					value.Show = show;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num4;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0a0e;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 11)
					{
					}
					goto IL_0a0e;
				case 56:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0bc6;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_09de;
				case 68:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_06a5;
				case 17:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0248;
				case 72:
					value.IsCheckpoint = isCheckpoint;
					goto IL_02a0;
				case 61:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_042e;
				case 26:
					value.Show = show;
					goto IL_0362;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0a0e;
				case 58:
					cells = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_0a0e;
				case 29:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
						if (b != ExprUtility.Add((-201418147), (201418157)))
						{
							num = 63;
							break;
						}
						goto IL_0a0e;
					}
					IL_08b6:
					num = 66;
					break;
					IL_0e00:
					num3 = num2;
					num = 74;
					break;
					IL_0a0e:
					num = 70;
					break;
					IL_0b81:
					num = 25;
					break;
					IL_0bc6:
					num = 17;
					break;
					IL_0997:
					num = 49;
					break;
					IL_09b9:
					num = 65;
					break;
					IL_042e:
					num = 0;
					break;
					IL_0492:
					num = 11;
					break;
					IL_0362:
					num = 18;
					break;
					IL_023c:
					num = 64;
					break;
					IL_049e:
					num = 37;
					break;
					IL_06a5:
					num = 30;
					break;
					IL_09c5:
					num = 15;
					break;
					IL_066c:
					num = 73;
					break;
					IL_0b5e:
					num = 23;
					break;
					IL_08f5:
					num = 16;
					break;
					IL_0bba:
					num = 50;
					break;
					IL_09de:
					num = 56;
					break;
					IL_0248:
					num = 57;
					break;
					IL_02a0:
					num = 5;
					break;
					IL_0da5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 43);
						break;
					}
					goto IL_0a0e;
					IL_06b1:
					num = 42;
					break;
					IL_0346:
					num = 41;
					break;
					IL_02ac:
					num = 75;
					break;
				}
			}
		}
	}
}
