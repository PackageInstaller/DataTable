namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("调查任务完成", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideScriptInquiryTaskCompleteNode : GuideBoolCondNodeBase, IMemoryPackable<GuideScriptInquiryTaskCompleteNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideScriptInquiryTaskCompleteNodeFormatter : MemoryPackFormatter<GuideScriptInquiryTaskCompleteNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptInquiryTaskCompleteNode value)
			{
				GuideScriptInquiryTaskCompleteNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideScriptInquiryTaskCompleteNode value)
			{
				GuideScriptInquiryTaskCompleteNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("目标剧本ID", 0)]
		[fsSerializeAs("TargetScriptId")]
		[MemoryPackOrder(1)]
		public int TargetScriptId;

		[Game.Base.UniScript.CanvasCore.Design.Name("目标任务ID", 0)]
		[fsSerializeAs("TargetTaskId")]
		[MemoryPackOrder(2)]
		public int TargetTaskId;

		static GuideScriptInquiryTaskCompleteNode()
		{
			GuideScriptInquiryTaskCompleteNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptInquiryTaskCompleteNode[]>)(new ArrayFormatter<GuideScriptInquiryTaskCompleteNode>()));
					goto IL_0037;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptInquiryTaskCompleteNode[]>())
					{
						num = 0;
						continue;
					}
					goto IL_0037;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptInquiryTaskCompleteNode>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptInquiryTaskCompleteNode>)(new GuideScriptInquiryTaskCompleteNodeFormatter()));
						break;
					}
					IL_0037:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptInquiryTaskCompleteNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.TargetScriptId, in value.TargetTaskId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideScriptInquiryTaskCompleteNode? value)
		{
			int num = 15;
			byte b = default;
			byte b2 = default;
			int targetScriptId = default;
			int targetTaskId = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0189;
				case 24:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06e8;
				case 35:
					num = ((b > b2) ? 4 : 43);
					break;
				case 27:
					value = null;
					return;
				case 43:
					num = ((value == null) ? 11 : 6);
					break;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0474;
				case 20:
					value._tag = text;
					goto IL_024f;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideScriptInquiryTaskCompleteNode)), ((b2)), ((b)));
					return;
				case 50:
					value._grouptag = grouptag;
					goto IL_0b27;
				case 12:
					value._grouptag = grouptag;
					goto IL_0711;
				case 49:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0639;
				case 22:
					value.TargetScriptId = targetScriptId;
					goto IL_02d6;
				case 46:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_024f;
				case 30:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_05c3;
				case 42:
					value.TargetTaskId = targetTaskId;
					goto IL_0747;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0474;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0474;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0474;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_06e8;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0474;
				case 7:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0284;
				case 57:
					value._name = text2;
					goto IL_0189;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetTaskId)));
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_0474;
				case 11:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					targetScriptId = 0;
					targetTaskId = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ee;
				case 67:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0711;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0474;
				case 48:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0243;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0474;
				case 64:
					value._UID = uID;
					goto IL_04ba;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0474;
				case 17:
					value.nodeIndex = num2;
					return;
				case 3:
					value._UID = uID;
					goto IL_03cf;
				case 47:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_03cf;
				case 37:
					num = ((value != null) ? 0 : 56);
					break;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetScriptId = value.TargetScriptId;
					targetTaskId = value.TargetTaskId;
					num2 = value.nodeIndex;
					goto IL_02ee;
				case 1:
					if (value == null)
					{
						goto IL_0158;
					}
					goto IL_08cb;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0474;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_0474;
				case 53:
					if (8 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0747;
				case 14:
					if (8 <= b)
					{
						num = 58;
						break;
					}
					goto IL_03c3;
				case 63:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0474;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_0474;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0243;
				case 52:
					if (9 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 8:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_078f;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 64;
						break;
					}
					goto IL_04ba;
				case 59:
					value._ID = iD;
					goto IL_0b3f;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetTaskId)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_0474;
				case 62:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b27;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 65;
						break;
					}
					goto IL_0474;
				case 36:
					value._name = text2;
					goto IL_0284;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 27;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 21;
					break;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0474;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 35 : 37);
					break;
				case 16:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0b3f;
				case 58:
					value.TargetTaskId = targetTaskId;
					goto IL_03c3;
				case 60:
					value.nodeIndex = num2;
					return;
				case 33:
					value.TargetScriptId = targetScriptId;
					goto IL_0639;
				case 31:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02d6;
				case 0:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetScriptId = value.TargetScriptId;
					targetTaskId = value.TargetTaskId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetTaskId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08cb;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&targetScriptId)), out *(int*)((UIntPtr)(&targetTaskId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0158;
				case 26:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TargetScriptId = targetScriptId;
					value.TargetTaskId = targetTaskId;
					value.nodeIndex = num2;
					return;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_0474;
				case 9:
					value._tag = text;
					goto IL_078f;
				case 54:
					value = new GuideScriptInquiryTaskCompleteNode();
					num = ((!MemoryPackSerializer.release) ? 47 : 51);
					break;
				case 19:
					value._ID = iD;
					goto IL_05c3;
				case 5:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 10;
							break;
						}
						goto IL_0474;
					}
					IL_024f:
					num = 16;
					break;
					IL_0474:
					num = 1;
					break;
					IL_0284:
					num = 62;
					break;
					IL_0189:
					num = 67;
					break;
					IL_0b3f:
					num = 24;
					break;
					IL_0747:
					num = 63;
					break;
					IL_078f:
					num = 30;
					break;
					IL_05c3:
					num = 48;
					break;
					IL_03c3:
					num = 52;
					break;
					IL_02d6:
					num = 14;
					break;
					IL_08cb:
					num = 26;
					break;
					IL_0158:
					num = 54;
					break;
					IL_06e8:
					num = 49;
					break;
					IL_0639:
					num = 53;
					break;
					IL_03cf:
					num = 2;
					break;
					IL_0711:
					num = 8;
					break;
					IL_04ba:
					num = 7;
					break;
					IL_0b27:
					num = 46;
					break;
					IL_0243:
					num = 31;
					break;
					IL_02ee:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 41);
						break;
					}
					goto IL_0474;
				}
			}
		}
	}
}
