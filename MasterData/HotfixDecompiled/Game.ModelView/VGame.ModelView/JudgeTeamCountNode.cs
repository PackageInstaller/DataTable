namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("当前队伍人数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame/Judgement")]
	[Color("A62098", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class JudgeTeamCountNode : TriggerNode, IMemoryPackable<JudgeTeamCountNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class JudgeTeamCountNodeFormatter : MemoryPackFormatter<JudgeTeamCountNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref JudgeTeamCountNode value)
			{
				JudgeTeamCountNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref JudgeTeamCountNode value)
			{
				JudgeTeamCountNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output1;

		[NonSerialized]
		public FlowOutput output2;

		[NonSerialized]
		public FlowOutput output3;

		[NonSerialized]
		public FlowOutput output4;

		static JudgeTeamCountNode()
		{
			JudgeTeamCountNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_967_default;
			__obf_state_967_default:
				if (!MemoryPackFormatterProvider.IsRegistered<JudgeTeamCountNode>())
				{
					goto __obf_state_967_3;
				}
				goto IL_0071;
			__obf_state_967_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_967_4;
				}
				return;
			__obf_state_967_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_967_2:
				if (!MemoryPackFormatterProvider.IsRegistered<JudgeTeamCountNode[]>())
				{
					goto __obf_state_967_1;
				}
				goto IL_0026;
			__obf_state_967_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<JudgeTeamCountNode[]>)(new ArrayFormatter<JudgeTeamCountNode>()));
				goto IL_0026;
			__obf_state_967_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<JudgeTeamCountNode>)(new JudgeTeamCountNodeFormatter()));
					goto IL_0071;
				}
			IL_0026:
				goto __obf_state_967_5;
			IL_0071:
				goto __obf_state_967_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref JudgeTeamCountNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref JudgeTeamCountNode? value)
		{
			int num = 0;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					num = ((value != null) ? 1 : 11);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0140;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 45 : 15);
					break;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_0140;
				case 13:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0482;
				case 39:
					value._grouptag = grouptag;
					goto IL_0626;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_0140;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0140;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0140;
				case 21:
					value._tag = text2;
					goto IL_027f;
				case 46:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0257;
				case 50:
					value = null;
					return;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_03a7;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03a7;
				case 49:
					value._tag = text2;
					goto IL_08d7;
				case 35:
					value._ID = iD;
					goto IL_0482;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0140;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_090b;
				case 41:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_08d7;
				case 18:
					value.nodeIndex = num2;
					return;
				case 55:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08fa;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0140;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0140;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(JudgeTeamCountNode)), ((b2)), ((b)));
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0140;
				case 3:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05cf;
				case 33:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_02e9;
				case 32:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_05db;
				case 51:
					value = new JudgeTeamCountNode();
					num = ((!MemoryPackSerializer.release) ? 32 : 46);
					break;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0119;
				case 43:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0604;
				case 27:
					value._UID = uID;
					goto IL_0257;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_02e9;
				case 53:
					num = ((value == null) ? 10 : 48);
					break;
				case 29:
					value._grouptag = grouptag;
					goto IL_0263;
				case 6:
					value._ID = iD;
					goto IL_05cf;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02b2;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_0140;
				case 37:
					value._name = text;
					goto IL_08fa;
				case 14:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0263;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 2;
					}
					else
					{
						num = 50;
					}
					break;
				case 31:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0626;
				case 12:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0119;
				case 16:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_027f;
				case 15:
					num = ((b <= b2) ? 53 : 8);
					break;
				case 28:
					if (value == null)
					{
						goto IL_02b2;
					}
					goto IL_090b;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_0140;
				case 5:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 34:
					value._name = text;
					goto IL_0604;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0140;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0140;
				case 38:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 44:
					value._UID = uID;
					goto IL_05db;
				case 20:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 7:
					value.nodeIndex = num2;
					return;
				case 17:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 4;
							break;
						}
						goto IL_0140;
					}
					IL_08fa:
					num = 31;
					break;
					IL_0626:
					num = 16;
					break;
					IL_090b:
					num = 38;
					break;
					IL_08d7:
					num = 13;
					break;
					IL_0140:
					num = 28;
					break;
					IL_0482:
					num = 33;
					break;
					IL_03a7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 22);
						break;
					}
					goto IL_0140;
					IL_02b2:
					num = 51;
					break;
					IL_0263:
					num = 41;
					break;
					IL_0257:
					num = 43;
					break;
					IL_0604:
					num = 14;
					break;
					IL_0119:
					num = 5;
					break;
					IL_027f:
					num = 3;
					break;
					IL_05db:
					num = 55;
					break;
					IL_02e9:
					num = 20;
					break;
					IL_05cf:
					num = 12;
					break;
				}
			}
		}
	}
}
