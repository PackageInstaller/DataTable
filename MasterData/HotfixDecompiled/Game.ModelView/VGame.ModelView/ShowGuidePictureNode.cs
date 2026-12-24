namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("展示拍脸引导图", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ShowGuidePictureNode : TriggerNode, IMemoryPackable<ShowGuidePictureNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ShowGuidePictureNodeFormatter : MemoryPackFormatter<ShowGuidePictureNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowGuidePictureNode value)
			{
				ShowGuidePictureNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShowGuidePictureNode value)
			{
				ShowGuidePictureNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("popSystem")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("popSystem", 0)]
		public EGuideType popSystem;

		static ShowGuidePictureNode()
		{
			ShowGuidePictureNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!MemoryPackFormatterProvider.IsRegistered<EGuideType>())
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<ShowGuidePictureNode[]>())
					{
						num = 7;
						continue;
					}
					goto IL_00df;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowGuidePictureNode[]>)(new ArrayFormatter<ShowGuidePictureNode>()));
					goto IL_00df;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideType>)(new UnmanagedFormatter<EGuideType>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowGuidePictureNode>)(new ShowGuidePictureNodeFormatter()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0080;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ShowGuidePictureNode>())
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
						{
							num = 4;
							continue;
						}
						goto IL_0080;
					}
					IL_00df:
					num = 5;
					continue;
					IL_0080:
					num = 6;
					continue;
				}
				num = 1;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowGuidePictureNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.popSystem, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShowGuidePictureNode? value)
		{
			int num = 40;
			EGuideType eGuideType = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideType>(out *(EGuideType*)((UIntPtr)(&eGuideType)));
					if (b != 7)
					{
						num = 28;
						break;
					}
					goto IL_09a1;
				case 34:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0681;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 53);
					break;
				case 45:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 24:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04d9;
				case 13:
					value._grouptag = grouptag;
					goto IL_086f;
				case 60:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_092b;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0a03;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eGuideType = value.popSystem;
					num2 = value.nodeIndex;
					goto IL_024c;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideType>(out *(EGuideType*)((UIntPtr)(&eGuideType)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_09a1;
				case 11:
					value._ID = iD;
					goto IL_0681;
				case 52:
					value._UID = uID;
					goto IL_0578;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					eGuideType = (EGuideType)ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_024c;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_09a1;
				case 47:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0176;
				case 57:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0a0f;
				case 12:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_086f;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_09a1;
				case 10:
					value = null;
					return;
				case 25:
					num = ((value != null) ? 17 : 19);
					break;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0843;
				case 39:
					value.nodeIndex = num2;
					return;
				case 53:
					num = ((b <= b2) ? 56 : 49);
					break;
				case 8:
					value.popSystem = eGuideType;
					goto IL_09ad;
				case 58:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.popSystem = eGuideType;
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 54;
					}
					else
					{
						num = 10;
					}
					break;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_09a1;
				case 37:
					value._tag = text2;
					goto IL_0843;
				case 9:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a03;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_03ca;
				case 41:
					value._UID = uID;
					goto IL_092b;
				case 59:
					if (value != null)
					{
						goto IL_03d6;
					}
					goto IL_09b9;
				case 36:
					value._grouptag = grouptag;
					goto IL_0a37;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_09a1;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_09a1;
				case 18:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_032b;
				case 2:
					value = new ShowGuidePictureNode();
					num = ((!MemoryPackSerializer.release) ? 20 : 60);
					break;
				case 32:
					value.popSystem = eGuideType;
					goto IL_04d9;
				case 43:
					value._ID = iD;
					goto IL_0515;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ShowGuidePictureNode)), ((b2)), ((b)));
					return;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_09a1;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_09a1;
				case 46:
					value.nodeIndex = num2;
					return;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eGuideType = value.popSystem;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideType>(out *(EGuideType*)((UIntPtr)(&eGuideType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03d6;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_09a1;
				case 55:
					if (7 <= b)
					{
						num = 8;
						break;
					}
					goto IL_09ad;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_09a1;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_09a1;
				case 38:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0a37;
				case 21:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_09a1;
				case 15:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03ca;
				case 1:
					value._name = text;
					goto IL_032b;
				case 61:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0515;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_09a1;
				case 56:
					num = ((value == null) ? 14 : 23);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0578;
				case 26:
					value._tag = text2;
					goto IL_0a0f;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideType, int>(out *(EGuideType*)((UIntPtr)(&eGuideType)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09b9;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_09a1;
				case 6:
					value._name = text;
					goto IL_0176;
				case 4:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 31;
							break;
						}
						goto IL_09a1;
					}
					IL_0843:
					num = 61;
					break;
					IL_092b:
					num = 47;
					break;
					IL_086f:
					num = 22;
					break;
					IL_0a0f:
					num = 34;
					break;
					IL_04d9:
					num = 45;
					break;
					IL_0176:
					num = 38;
					break;
					IL_0515:
					num = 15;
					break;
					IL_0578:
					num = 18;
					break;
					IL_032b:
					num = 12;
					break;
					IL_0a37:
					num = 57;
					break;
					IL_03d6:
					num = 58;
					break;
					IL_09b9:
					num = 2;
					break;
					IL_03ca:
					num = 24;
					break;
					IL_024c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 7);
						break;
					}
					goto IL_09a1;
					IL_09a1:
					num = 59;
					break;
					IL_0681:
					num = 9;
					break;
					IL_09ad:
					num = 21;
					break;
					IL_0a03:
					num = 55;
					break;
				}
			}
		}
	}
}
