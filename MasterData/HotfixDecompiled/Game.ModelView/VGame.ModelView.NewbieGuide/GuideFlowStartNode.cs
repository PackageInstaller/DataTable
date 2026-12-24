namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("流程图开始", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("77C159", "eed9a7")]
	public class GuideFlowStartNode : GuideFlowNodeBase, IMemoryPackable<GuideFlowStartNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideFlowStartNodeFormatter : MemoryPackFormatter<GuideFlowStartNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowStartNode value)
			{
				GuideFlowStartNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideFlowStartNode value)
			{
				GuideFlowStartNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideFlowStartNode()
		{
			GuideFlowStartNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowStartNode>)(new GuideFlowStartNodeFormatter()));
					goto IL_0090;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowStartNode[]>)(new ArrayFormatter<GuideFlowStartNode>()));
					break;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowStartNode[]>())
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowStartNode>())
						{
							num = 2;
							continue;
						}
						goto IL_0090;
					}
					IL_0090:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowStartNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideFlowStartNode? value)
		{
			int num = 60;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0919;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_02de;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideFlowStartNode)), ((b2)), ((b)));
					return;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_02de;
				case 33:
					value._UID = uID;
					goto IL_0a0d;
				case 40:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02fa;
				case 58:
					value._grouptag = grouptag;
					goto IL_025e;
				case 20:
					value._grouptag = grouptag;
					goto IL_0a42;
				case 19:
					value = new GuideFlowStartNode();
					num = (MemoryPackSerializer.release ? 15 : 46);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_02de;
				case 13:
					num = ((b <= b2) ? 12 : 14);
					break;
				case 37:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0209;
				case 30:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0592;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0807;
				case 26:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_025e;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_02de;
				case 46:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0853;
				case 53:
					value._tag = text2;
					goto IL_0919;
				case 39:
					value.nodeIndex = num2;
					return;
				case 31:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_02de;
				case 49:
					value._name = text;
					goto IL_02fa;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 67;
						break;
					}
					goto IL_02de;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 21;
					}
					else
					{
						num = 18;
					}
					break;
				case 1:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0592;
				case 45:
					if (7 <= b)
					{
						num = 64;
						break;
					}
					goto IL_059e;
				case 12:
					num = ((value == null) ? 34 : 5);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_02de;
				case 8:
					value._UID = uID;
					goto IL_0853;
				case 15:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a0d;
				case 66:
					value._ID = iD;
					goto IL_05d3;
				case 18:
					value = null;
					return;
				case 62:
					value.nodeIndex = num2;
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_02de;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_02de;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_02de;
				case 0:
					value._name = text;
					goto IL_0470;
				case 23:
					value.IsCheckpoint = isCheckpoint;
					goto IL_07a8;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 13 : 2);
					break;
				case 3:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0807;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_02de;
				case 7:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0a42;
				case 61:
					if (5 <= b)
					{
						num = 66;
						break;
					}
					goto IL_05d3;
				case 59:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0505;
				case 57:
					value._ID = iD;
					goto IL_0650;
				case 63:
					if (value != null)
					{
						goto IL_0505;
					}
					goto IL_09b5;
				case 9:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0291;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 8)
					{
						num = 35;
						break;
					}
					goto IL_02de;
				case 22:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0291;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_02de;
				case 2:
					num = ((value == null) ? 38 : 59);
					break;
				case 43:
					if (6 <= b)
					{
						num = 65;
						break;
					}
					goto IL_03ce;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					checkpointStepId = 0;
					isCheckpoint = (byte)(0) != 0;
					num2 = 0;
					goto IL_09aa;
				case 17:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0470;
				case 29:
					if (9 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 36:
					value._tag = text2;
					goto IL_0209;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_02de;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_02de;
				case 24:
					if (9 <= b)
					{
						num = 62;
						break;
					}
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_02de;
				case 64:
					value.CheckpointStepId = checkpointStepId;
					goto IL_059e;
				case 65:
					value._inputPortValues = inputPortValues;
					goto IL_03ce;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_02de;
				case 42:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0650;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09b5;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_09aa;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_02de;
				case 41:
					{
						if (8 <= b)
						{
							num = 23;
							break;
						}
						goto IL_07a8;
					}
					IL_0a42:
					num = 37;
					break;
					IL_02de:
					num = 63;
					break;
					IL_025e:
					num = 28;
					break;
					IL_09aa:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 48 : 10);
						break;
					}
					goto IL_02de;
					IL_03ce:
					num = 45;
					break;
					IL_0853:
					num = 40;
					break;
					IL_02fa:
					num = 26;
					break;
					IL_0291:
					num = 29;
					break;
					IL_09b5:
					num = 19;
					break;
					IL_0650:
					num = 3;
					break;
					IL_0505:
					num = 31;
					break;
					IL_0807:
					num = 30;
					break;
					IL_0592:
					num = 41;
					break;
					IL_07a8:
					num = 24;
					break;
					IL_0470:
					num = 7;
					break;
					IL_0a0d:
					num = 17;
					break;
					IL_0209:
					num = 42;
					break;
					IL_05d3:
					num = 43;
					break;
					IL_0919:
					num = 61;
					break;
					IL_059e:
					num = 9;
					break;
				}
			}
		}
	}
}
