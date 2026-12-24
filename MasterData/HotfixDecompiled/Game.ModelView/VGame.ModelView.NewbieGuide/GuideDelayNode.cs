namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("延时节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideDelayNode : GuideFlowNodeBase, IMemoryPackable<GuideDelayNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideDelayNodeFormatter : MemoryPackFormatter<GuideDelayNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDelayNode value)
			{
				GuideDelayNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideDelayNode value)
			{
				GuideDelayNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("WaitType")]
		[MemoryPackOrder(1)]
		public EGuideDelayWaitType WaitType;

		[fsSerializeAs("WaitMs")]
		[MemoryPackOrder(2)]
		public int WaitMs = 3000;

		[fsSerializeAs("PanelName")]
		[MemoryPackOrder(3)]
		public string PanelName = "";

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public object PreWaitState;

		static GuideDelayNode()
		{
			GuideDelayNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1218_default;
			__obf_state_1218_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideDelayWaitType>)(new UnmanagedFormatter<EGuideDelayWaitType>()));
				return;
			__obf_state_1218_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDelayNode[]>())
				{
					goto __obf_state_1218_1;
				}
				goto IL_00d6;
			__obf_state_1218_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDelayNode>)(new GuideDelayNodeFormatter()));
				goto IL_008d;
			__obf_state_1218_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1218_6;
				}
				goto IL_005e;
			__obf_state_1218_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuideDelayWaitType>())
				{
					goto __obf_state_1218_4;
				}
				return;
			__obf_state_1218_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDelayNode[]>)(new ArrayFormatter<GuideDelayNode>()));
				goto IL_00d6;
			__obf_state_1218_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDelayNode>())
				{
					goto __obf_state_1218_7;
				}
				goto IL_008d;
			__obf_state_1218_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_005e;
				}
			IL_00d6:
				goto __obf_state_1218_5;
			IL_005e:
				goto __obf_state_1218_3;
			IL_008d:
				goto __obf_state_1218_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDelayNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2121671537), (-2121671549)) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.WaitType, in value.WaitMs);
			writer.WriteString(value.PanelName);
			writer.WriteUnmanaged(in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideDelayNode? value)
		{
			int num = 67;
			byte b = default;
			byte b2 = default;
			bool isCheckpoint = default;
			EGuideDelayWaitType waitType = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int waitMs = default;
			int checkpointStepId = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string panelName = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 73:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06c6;
				case 26:
					if (value != null)
					{
						goto IL_017f;
					}
					goto IL_01a4;
				case 10:
					num = ((b <= b2) ? 27 : 12);
					break;
				case 7:
					if (5 <= b)
					{
						num = 87;
						break;
					}
					goto IL_01b6;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 11)
					{
						num = 35;
						break;
					}
					goto IL_03b6;
				case 65:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_03b6;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_0be9;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 78;
						break;
					}
					goto IL_03b6;
				case 75:
					if (2 <= b)
					{
						num = 64;
						break;
					}
					goto IL_029f;
				case 42:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0c3e;
				case 69:
					num = ((value != null) ? 15 : 31);
					break;
				case 64:
					value._name = text;
					goto IL_029f;
				case 56:
					value = null;
					return;
				case 23:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0834;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 13 : 41);
					}
					else
					{
						num = 56;
					}
					break;
				case 5:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b61;
				case 40:
					value.WaitType = waitType;
					goto IL_06c6;
				case 82:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_03b6;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 11)
					{
						num = 39;
						break;
					}
					goto IL_03b6;
				case 60:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.WaitType = waitType;
					value.WaitMs = waitMs;
					value.PanelName = panelName;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num2;
					return;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0248;
				case 85:
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_03b6;
				case 57:
					value.nodeIndex = num2;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 10)
					{
						num = 8;
						break;
					}
					goto IL_03b6;
				case 77:
					value.WaitMs = waitMs;
					goto IL_0840;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_03b6;
				case 17:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_053e;
				case 34:
					if ((12) <= b)
					{
						num = 57;
						break;
					}
					return;
				case 11:
					value.WaitType = waitType;
					goto IL_09a2;
				case 72:
					value._tag = text2;
					goto IL_0be9;
				case 70:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0712;
				case 30:
					value.PanelName = panelName;
					goto IL_0572;
				case 81:
					value.CheckpointStepId = checkpointStepId;
					goto IL_0a08;
				case 68:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_06ea;
				case 2:
					value.IsCheckpoint = isCheckpoint;
					goto IL_06de;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (12))
					{
					}
					goto IL_03b6;
				case 66:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_035b;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_03b6;
				case 63:
					value.nodeIndex = num2;
					return;
				case 49:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0f2d;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_03b6;
				case 28:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0c4a;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					waitType = value.WaitType;
					waitMs = value.WaitMs;
					panelName = value.PanelName;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					goto IL_0458;
				case 80:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 82;
						break;
					}
					goto IL_03b6;
				case 83:
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_03b6;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideDelayNode)), ((b2)), ((b)));
					return;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 84;
						break;
					}
					goto IL_0e32;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					waitType = value.WaitType;
					waitMs = value.WaitMs;
					panelName = value.PanelName;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideDelayWaitType>(out *(EGuideDelayWaitType*)((UIntPtr)(&waitType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&waitMs)));
					panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_017f;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&waitMs)));
					if (b != 8)
					{
						num = 85;
						break;
					}
					goto IL_03b6;
				case 84:
					value._UID = uID;
					goto IL_0e32;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 21;
						break;
					}
					goto IL_03b6;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_03b6;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_03b6;
				case 38:
					if (9 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0572;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 65;
						break;
					}
					goto IL_03b6;
				case 74:
					if (8 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0840;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_03b6;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideDelayWaitType>(out *(EGuideDelayWaitType*)((UIntPtr)(&waitType)));
					if (b != 7)
					{
						num = 79;
						break;
					}
					goto IL_03b6;
				case 37:
					value.CheckpointStepId = checkpointStepId;
					goto IL_053e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&waitMs)));
					if (b != 8)
					{
						num = 83;
						break;
					}
					goto IL_03b6;
				case 14:
					value.WaitMs = waitMs;
					goto IL_0712;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 86;
						break;
					}
					goto IL_09ba;
				case 59:
					value._tag = text2;
					goto IL_047d;
				case 1:
					if ((12) <= b)
					{
						num = 63;
						break;
					}
					return;
				case 3:
					value._name = text;
					goto IL_0c3e;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_06ea;
				case 27:
					num = ((value != null) ? 18 : 29);
					break;
				case 22:
					value._grouptag = grouptag;
					goto IL_0c4a;
				case 50:
					value._grouptag = grouptag;
					goto IL_0b61;
				case 87:
					value._ID = iD;
					goto IL_01b6;
				case 41:
					num4 = 12;
					goto IL_0f39;
				case 52:
					if (10 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0a08;
				case 46:
					if (11 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0834;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_047d;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					waitType = (EGuideDelayWaitType)(0);
					waitMs = 0;
					panelName = null;
					checkpointStepId = 0;
					isCheckpoint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0458;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_03b6;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideDelayWaitType>(out *(EGuideDelayWaitType*)((UIntPtr)(&waitType)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_03b6;
				case 24:
					value._ID = iD;
					goto IL_0f2d;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_03b6;
				case 13:
					num4 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f39;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 69);
					break;
				case 61:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0248;
				case 71:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_09a2;
				case 0:
					value = new GuideDelayNode();
					num = ((!MemoryPackSerializer.release) ? 19 : 33);
					break;
				case 86:
					value._UID = uID;
					goto IL_09ba;
				case 58:
					value.PanelName = panelName;
					goto IL_035b;
				case 76:
					if (11 <= b)
					{
						num = 2;
						break;
					}
					goto IL_06de;
				case 31:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideDelayWaitType, int>(out *(EGuideDelayWaitType*)((UIntPtr)(&waitType)), out *(int*)((UIntPtr)(&waitMs)));
						panelName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int>(out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num2)));
						goto IL_01a4;
					}
					IL_029f:
					num = 5;
					break;
					IL_053e:
					num = 46;
					break;
					IL_0840:
					num = 38;
					break;
					IL_0f39:
					num3 = num4;
					num = 20;
					break;
					IL_0248:
					num = 71;
					break;
					IL_047d:
					num = 7;
					break;
					IL_06c6:
					num = 74;
					break;
					IL_09ba:
					num = 75;
					break;
					IL_0be9:
					num = 49;
					break;
					IL_0b61:
					num = 48;
					break;
					IL_017f:
					num = 60;
					break;
					IL_03b6:
					num = 26;
					break;
					IL_0e32:
					num = 42;
					break;
					IL_0834:
					num = 34;
					break;
					IL_0458:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 80);
						break;
					}
					goto IL_03b6;
					IL_0c4a:
					num = 45;
					break;
					IL_01a4:
					num = 0;
					break;
					IL_0f2d:
					num = 68;
					break;
					IL_01b6:
					num = 61;
					break;
					IL_035b:
					num = 17;
					break;
					IL_06de:
					num = 1;
					break;
					IL_0c3e:
					num = 28;
					break;
					IL_06ea:
					num = 73;
					break;
					IL_0a08:
					num = 76;
					break;
					IL_0572:
					num = 52;
					break;
					IL_0712:
					num = 66;
					break;
					IL_09a2:
					num = 70;
					break;
				}
			}
		}
	}
}
