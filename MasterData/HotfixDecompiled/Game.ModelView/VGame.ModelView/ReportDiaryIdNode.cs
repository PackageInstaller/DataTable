namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("上报日记ID节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(0)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ReportDiaryIdNode : TriggerNode, IMemoryPackable<ReportDiaryIdNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ReportDiaryIdNodeFormatter : MemoryPackFormatter<ReportDiaryIdNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ReportDiaryIdNode value)
			{
				ReportDiaryIdNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ReportDiaryIdNode value)
			{
				ReportDiaryIdNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("DiaryId")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("日记ID", 0)]
		public int DiaryId;

		static ReportDiaryIdNode()
		{
			ReportDiaryIdNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_995_default;
			__obf_state_995_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ReportDiaryIdNode>())
				{
					goto __obf_state_995_0;
				}
				goto IL_009d;
			__obf_state_995_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ReportDiaryIdNode>)(new ReportDiaryIdNodeFormatter()));
				goto IL_009d;
			__obf_state_995_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ReportDiaryIdNode[]>)(new ArrayFormatter<ReportDiaryIdNode>()));
				goto IL_006e;
			__obf_state_995_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_995_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_995_5;
				}
				return;
			__obf_state_995_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ReportDiaryIdNode[]>())
					{
						goto __obf_state_995_4;
					}
					goto IL_006e;
				}
			IL_009d:
				goto __obf_state_995_2;
			IL_006e:
				goto __obf_state_995_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ReportDiaryIdNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.DiaryId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ReportDiaryIdNode? value)
		{
			int num = 23;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int diaryId = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0508;
				case 46:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.DiaryId = diaryId;
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_03d8;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_010b;
				case 31:
					value._ID = iD;
					goto IL_0362;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_010b;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0963;
				case 20:
					value._grouptag = grouptag;
					goto IL_01b9;
				case 49:
					value._UID = uID;
					goto IL_053d;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_010b;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&diaryId)));
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_010b;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&diaryId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0562;
				case 19:
					value.nodeIndex = num2;
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_0201;
				case 12:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0391;
				case 15:
					b2 = (byte)num3;
					num = ((b == b2) ? 13 : 41);
					break;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_010b;
				case 18:
					value._UID = uID;
					goto IL_01c5;
				case 29:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_010b;
				case 22:
					value = new ReportDiaryIdNode();
					num = (MemoryPackSerializer.release ? 3 : 34);
					break;
				case 26:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01b9;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_045d;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_010b;
				case 13:
					num = ((value == null) ? 50 : 28);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_010b;
				case 40:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_045d;
				case 6:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0362;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&diaryId)));
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_010b;
				case 1:
					value._tag = text2;
					goto IL_0586;
				case 57:
					if (6 <= b)
					{
						num = 59;
						break;
					}
					goto IL_040d;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					diaryId = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0386;
				case 11:
					value.DiaryId = diaryId;
					goto IL_0469;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 15;
					}
					else
					{
						num = 25;
					}
					break;
				case 0:
					if (value == null)
					{
						goto IL_0562;
					}
					goto IL_05b6;
				case 35:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0201;
				case 27:
					value.nodeIndex = num2;
					return;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_010b;
				case 34:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_053d;
				case 2:
					value.DiaryId = diaryId;
					goto IL_03d8;
				case 8:
					value._tag = text2;
					goto IL_0963;
				case 54:
					value._ID = iD;
					goto IL_0391;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_010b;
				case 52:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0586;
				case 55:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0469;
				case 53:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06c1;
				case 25:
					value = null;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_010b;
				case 14:
					value._name = text;
					goto IL_06c1;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_010b;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_010b;
				case 59:
					value._inputPortValues = inputPortValues;
					goto IL_040d;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					diaryId = value.DiaryId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&diaryId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_05b6;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ReportDiaryIdNode)), ((b2)), ((b)));
					return;
				case 9:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_010b;
				case 4:
					num = ((value == null) ? 7 : 38);
					break;
				case 41:
					num = ((b <= b2) ? 4 : 10);
					break;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					diaryId = value.DiaryId;
					num2 = value.nodeIndex;
					goto IL_0386;
				case 3:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_01c5;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_010b;
				case 37:
					{
						value._name = text;
						goto IL_0508;
					}
					IL_0963:
					num = 6;
					break;
					IL_01c5:
					num = 53;
					break;
					IL_06c1:
					num = 35;
					break;
					IL_0362:
					num = 57;
					break;
					IL_010b:
					num = 0;
					break;
					IL_05b6:
					num = 46;
					break;
					IL_0391:
					num = 40;
					break;
					IL_0201:
					num = 52;
					break;
					IL_0469:
					num = 29;
					break;
					IL_0386:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 44 : 60);
						break;
					}
					goto IL_010b;
					IL_0562:
					num = 22;
					break;
					IL_0508:
					num = 26;
					break;
					IL_040d:
					num = 39;
					break;
					IL_0586:
					num = 12;
					break;
					IL_03d8:
					num = 9;
					break;
					IL_053d:
					num = 32;
					break;
					IL_01b9:
					num = 45;
					break;
					IL_045d:
					num = 55;
					break;
				}
			}
		}
	}
}
