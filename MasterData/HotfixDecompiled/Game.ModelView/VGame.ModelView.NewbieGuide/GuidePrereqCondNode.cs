namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("前置引导", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuidePrereqCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuidePrereqCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuidePrereqCondNodeFormatter : MemoryPackFormatter<GuidePrereqCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePrereqCondNode value)
			{
				GuidePrereqCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuidePrereqCondNode value)
			{
				GuidePrereqCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("前置引导ID", 0)]
		[fsSerializeAs("PrereqGuideId")]
		[MemoryPackOrder(1)]
		public int PrereqGuideId;

		static GuidePrereqCondNode()
		{
			GuidePrereqCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePrereqCondNode>)(new GuidePrereqCondNodeFormatter()));
					goto IL_0050;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuidePrereqCondNode[]>)(new ArrayFormatter<GuidePrereqCondNode>()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GuidePrereqCondNode>())
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				case 2:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GuidePrereqCondNode[]>())
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0050:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuidePrereqCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.PrereqGuideId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuidePrereqCondNode? value)
		{
			int num = 26;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int prereqGuideId = default;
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
				case 18:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_05af;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					prereqGuideId = value.PrereqGuideId;
					num2 = value.nodeIndex;
					goto IL_0a2b;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_05af;
				case 38:
					value.PrereqGuideId = prereqGuideId;
					goto IL_0a36;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_08bf;
				case 50:
					b2 = (byte)num3;
					num = ((b != b2) ? 16 : 21);
					break;
				case 14:
					value._tag = text2;
					goto IL_025a;
				case 2:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0a36;
				case 6:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0304;
				case 23:
					value._tag = text2;
					goto IL_0712;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&prereqGuideId)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_08bf;
				case 22:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_072b;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_08bf;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_09d1;
				case 54:
					value._grouptag = grouptag;
					goto IL_0353;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0712;
				case 49:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					prereqGuideId = value.PrereqGuideId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&prereqGuideId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0283;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_08bf;
				case 57:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					prereqGuideId = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0a2b;
				case 27:
					value._name = text;
					goto IL_0304;
				case 39:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_02b7;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_08bf;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_08bf;
				case 56:
					value = null;
					return;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_08bf;
				case 12:
					value.PrereqGuideId = prereqGuideId;
					goto IL_02b7;
				case 29:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_08b3;
				case 8:
					value.nodeIndex = num2;
					return;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&prereqGuideId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0551;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_08bf;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_08bf;
				case 30:
					value._ID = iD;
					goto IL_08b3;
				case 51:
					value = new GuidePrereqCondNode();
					num = (MemoryPackSerializer.release ? 48 : 13);
					break;
				case 11:
					value.nodeIndex = num2;
					return;
				case 9:
					value._grouptag = grouptag;
					goto IL_01df;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuidePrereqCondNode)), ((b2)), ((b)));
					return;
				case 55:
					value._name = text;
					goto IL_0347;
				case 61:
					value._UID = uID;
					goto IL_0224;
				case 25:
					value._ID = iD;
					goto IL_0377;
				case 42:
					num = ((value != null) ? 33 : 57);
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_08bf;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_08bf;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_08bf;
				case 44:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01df;
				case 43:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0353;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&prereqGuideId)));
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_08bf;
				case 21:
					num = ((value != null) ? 52 : 60);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_08bf;
				case 31:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0377;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_08bf;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_025a;
				case 1:
					value._UID = uID;
					goto IL_072b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 50;
					}
					else
					{
						num = 56;
					}
					break;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.PrereqGuideId = prereqGuideId;
					value.nodeIndex = num2;
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_08bf;
				case 58:
					if (value != null)
					{
						goto IL_0283;
					}
					goto IL_0551;
				case 20:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_09d1;
				case 16:
					num = ((b > b2) ? 32 : 42);
					break;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_0224;
				case 41:
					{
						if (2 <= b)
						{
							num = 55;
							break;
						}
						goto IL_0347;
					}
					IL_08bf:
					num = 58;
					break;
					IL_0283:
					num = 34;
					break;
					IL_0353:
					num = 4;
					break;
					IL_09d1:
					num = 39;
					break;
					IL_05af:
					num = 2;
					break;
					IL_072b:
					num = 6;
					break;
					IL_0a36:
					num = 49;
					break;
					IL_0712:
					num = 31;
					break;
					IL_0377:
					num = 20;
					break;
					IL_0224:
					num = 41;
					break;
					IL_0347:
					num = 44;
					break;
					IL_01df:
					num = 24;
					break;
					IL_0304:
					num = 43;
					break;
					IL_0551:
					num = 51;
					break;
					IL_08b3:
					num = 18;
					break;
					IL_0a2b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 45);
						break;
					}
					goto IL_08bf;
					IL_025a:
					num = 29;
					break;
					IL_02b7:
					num = 22;
					break;
				}
			}
		}
	}
}
