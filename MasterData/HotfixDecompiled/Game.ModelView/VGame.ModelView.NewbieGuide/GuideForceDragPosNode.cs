namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("芯盒-强制控制拖拽放入位置", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideForceDragPosNode : GuideFlowNodeBase, IMemoryPackable<GuideForceDragPosNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideForceDragPosNodeFormatter : MemoryPackFormatter<GuideForceDragPosNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideForceDragPosNode value)
			{
				GuideForceDragPosNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideForceDragPosNode value)
			{
				GuideForceDragPosNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("是否强制", 0)]
		[fsSerializeAs("Force")]
		[MemoryPackOrder(1)]
		public bool Force = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Game.Base.UniScript.CanvasCore.Design.Name("左上角x", 0)]
		[fsSerializeAs("X")]
		[MemoryPackOrder(2)]
		public int X;

		[Game.Base.UniScript.CanvasCore.Design.Name("左上角y", 0)]
		[fsSerializeAs("Y")]
		[MemoryPackOrder(3)]
		public int Y;

		static GuideForceDragPosNode()
		{
			GuideForceDragPosNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1225_default;
			__obf_state_1225_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideForceDragPosNode>())
				{
					goto __obf_state_1225_3;
				}
				goto IL_0098;
			__obf_state_1225_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1225_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideForceDragPosNode[]>)(new ArrayFormatter<GuideForceDragPosNode>()));
				goto IL_004d;
			__obf_state_1225_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideForceDragPosNode[]>())
				{
					goto __obf_state_1225_1;
				}
				goto IL_004d;
			__obf_state_1225_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideForceDragPosNode>)(new GuideForceDragPosNodeFormatter()));
				goto IL_0098;
			__obf_state_1225_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1225_0;
					}
					return;
				}
			IL_0098:
				goto __obf_state_1225_4;
			IL_004d:
				goto __obf_state_1225_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideForceDragPosNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (12) : ExprUtility.Xor((-2121671537), (-2121671549)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.Force, in value.X, in value.Y, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideForceDragPosNode? value)
		{
			int num = 36;
			byte b = default;
			int iD = default;
			bool force = default;
			Dictionary<string, object> inputPortValues = default;
			int x = default;
			int y = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 79;
						break;
					}
					goto IL_0836;
				case 70:
					value._ID = iD;
					goto IL_0bb6;
				case 30:
					value.Force = force;
					goto IL_06df;
				case 59:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					force = value.Force;
					x = value.X;
					y = value.Y;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_01f0;
				case 60:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0eba;
				case 46:
					if (11 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0621;
				case 11:
					value.Y = y;
					goto IL_0e07;
				case 42:
					value._grouptag = grouptag;
					goto IL_03d1;
				case 63:
					value._inputPortValues = inputPortValues;
					goto IL_032f;
				case 74:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_074c;
				case 29:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 12;
						break;
					}
					return;
				case 78:
					if (11 <= b)
					{
						num = 8;
						break;
					}
					goto IL_05fb;
				case 19:
					num4 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f48;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, int, bool, int>(out *(bool*)((UIntPtr)(&force)), out *(int*)((UIntPtr)(&x)), out *(int*)((UIntPtr)(&y)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0e13;
				case 82:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Force = force;
					value.X = x;
					value.Y = y;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 77:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideForceDragPosNode)), ((b2)), ((b)));
					return;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0836;
				case 21:
					value.nodeIndex = num2;
					return;
				case 4:
					value._grouptag = grouptag;
					goto IL_0efd;
				case 26:
					value._UID = uID;
					goto IL_06ad;
				case 41:
					num = ((value != null) ? 59 : 9);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0836;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 19);
					}
					else
					{
						num = 52;
					}
					break;
				case 27:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 50);
					break;
				case 71:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0836;
				case 0:
					value.Y = y;
					goto IL_035f;
				case 5:
					value = new GuideForceDragPosNode();
					num = ((!MemoryPackSerializer.release) ? 17 : 23);
					break;
				case 83:
					value.X = x;
					goto IL_0dc3;
				case 73:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_03d1;
				case 55:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01e4;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_01c9;
				case 8:
					value.IsCheckpoint = isCheckpoint;
					goto IL_05fb;
				case 39:
					if ((12) <= b)
					{
						num = 21;
						break;
					}
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&x)));
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_0836;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 71;
						break;
					}
					goto IL_0836;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&force)));
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_0836;
				case 50:
					num = ((value != null) ? 20 : 48);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&force)));
					if (b != 7)
					{
						num = 43;
						break;
					}
					goto IL_0836;
				case 22:
					value._name = text2;
					goto IL_01e4;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0836;
				case 87:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0cec;
				case 49:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0c83;
				case 20:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					force = value.Force;
					x = value.X;
					y = value.Y;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&force)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&x)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&y)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06c7;
				case 52:
					value = null;
					return;
				case 62:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0621;
				case 53:
					if (7 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0bfc;
				case 51:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 87;
						break;
					}
					goto IL_0cec;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0836;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 84;
						break;
					}
					goto IL_0836;
				case 6:
					num = ((b <= b2) ? 41 : 77);
					break;
				case 58:
					if (5 <= b)
					{
						num = 64;
						break;
					}
					goto IL_03a0;
				case 1:
					if (9 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0e07;
				case 33:
					num4 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f48;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0836;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&x)));
					if (b != 8)
					{
						num = 86;
						break;
					}
					goto IL_0836;
				case 56:
					if (10 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0eba;
				case 38:
					value._tag = text;
					goto IL_06d3;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 25;
						break;
					}
					goto IL_0836;
				case 81:
					value.Force = force;
					goto IL_0bfc;
				case 9:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					force = (byte)(0) != 0;
					x = ExprUtility.Multiply((-1691519837), (0));
					y = 0;
					checkpointStepId = 0;
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_01f0;
				case 65:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06d3;
				case 34:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					goto IL_06df;
				case 72:
					value.X = x;
					goto IL_05ef;
				case 79:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0836;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&y)));
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_0836;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
					}
					goto IL_0836;
				case 24:
					value._UID = uID;
					goto IL_01c9;
				case 68:
					if (value != null)
					{
						goto IL_06c7;
					}
					goto IL_0e13;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_0836;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 12;
					goto IL_0836;
				case 67:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0a23;
				case 64:
					value._ID = iD;
					goto IL_03a0;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&y)));
					if (b != 9)
					{
						num = 66;
						break;
					}
					goto IL_0836;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 10)
					{
						num = 16;
						break;
					}
					goto IL_0836;
				case 3:
					value._name = text2;
					goto IL_074c;
				case 75:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0efd;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0a23;
				case 76:
					if (8 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0dc3;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_06ad;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 10)
					{
						num = 45;
						break;
					}
					goto IL_0836;
				case 14:
					value._tag = text;
					goto IL_0c83;
				case 54:
					if (5 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0bb6;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 11)
					{
						num = 47;
						break;
					}
					goto IL_0836;
				case 28:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_032f;
				case 61:
					if (9 <= b)
					{
						num = 0;
						break;
					}
					goto IL_035f;
				case 12:
					value.nodeIndex = num2;
					return;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 85;
						break;
					}
					goto IL_0836;
				case 7:
					{
						if (8 <= b)
						{
							num = 72;
							break;
						}
						goto IL_05ef;
					}
					IL_03d1:
					num = 65;
					break;
					IL_035f:
					num = 56;
					break;
					IL_0e07:
					num = 51;
					break;
					IL_0621:
					num = 39;
					break;
					IL_0a23:
					num = 34;
					break;
					IL_0eba:
					num = 46;
					break;
					IL_05ef:
					num = 61;
					break;
					IL_01f0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 15);
						break;
					}
					goto IL_0836;
					IL_0bb6:
					num = 28;
					break;
					IL_06d3:
					num = 58;
					break;
					IL_06ad:
					num = 74;
					break;
					IL_0efd:
					num = 49;
					break;
					IL_03a0:
					num = 67;
					break;
					IL_0e13:
					num = 5;
					break;
					IL_0bfc:
					num = 76;
					break;
					IL_06c7:
					num = 82;
					break;
					IL_0c83:
					num = 54;
					break;
					IL_0cec:
					num = 78;
					break;
					IL_0f48:
					num3 = num4;
					num = 27;
					break;
					IL_0836:
					num = 68;
					break;
					IL_05fb:
					num = 29;
					break;
					IL_06df:
					num = 7;
					break;
					IL_074c:
					num = 75;
					break;
					IL_01c9:
					num = 55;
					break;
					IL_01e4:
					num = 73;
					break;
					IL_032f:
					num = 53;
					break;
					IL_0dc3:
					num = 1;
					break;
				}
			}
		}
	}
}
