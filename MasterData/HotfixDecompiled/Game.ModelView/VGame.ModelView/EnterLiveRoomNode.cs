namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("进入直播间", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class EnterLiveRoomNode : TriggerNode, IMemoryPackable<EnterLiveRoomNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class EnterLiveRoomNodeFormatter : MemoryPackFormatter<EnterLiveRoomNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnterLiveRoomNode value)
			{
				EnterLiveRoomNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EnterLiveRoomNode value)
			{
				EnterLiveRoomNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<int> volumnIdInput;

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("NameID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("名字文本ID", 0)]
		[MemoryPackOrder(1)]
		[PreViewTextIDField]
		public int NameID;

		[fsSerializeAs("ImgSprite")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景", 0)]
		public Sprite ImgSprite;

		private Sprite _lastImgSprite;

		[fsSerializeAs("ImgBg")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片背景", 0)]
		[MemoryPackOrder(2)]
		public string ImgBg;

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public void ApplyPreloadedAssets()
		{
			ImgSprite = DialogueUtil.GetPreloadedSprite((string)(ImgBg));
			_lastImgSprite = ImgSprite;
		}

		static EnterLiveRoomNode()
		{
			EnterLiveRoomNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_962_default;
			__obf_state_962_default:
				if (!MemoryPackFormatterProvider.IsRegistered<EnterLiveRoomNode>())
				{
					goto __obf_state_962_4;
				}
				goto IL_004d;
			__obf_state_962_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EnterLiveRoomNode>)(new EnterLiveRoomNodeFormatter()));
				goto IL_004d;
			__obf_state_962_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EnterLiveRoomNode[]>())
				{
					goto __obf_state_962_3;
				}
				goto IL_005d;
			__obf_state_962_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EnterLiveRoomNode[]>)(new ArrayFormatter<EnterLiveRoomNode>()));
				goto IL_005d;
			__obf_state_962_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_962_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_962_0;
					}
					return;
				}
			IL_004d:
				goto __obf_state_962_2;
			IL_005d:
				goto __obf_state_962_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnterLiveRoomNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.NameID);
			writer.WriteString(value.ImgBg);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EnterLiveRoomNode? value)
		{
			int num = 28;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int nameID = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string imgBg = default;
			while (true)
			{
				switch (num)
				{
				case 65:
					value = new EnterLiveRoomNode();
					num = ((!MemoryPackSerializer.release) ? 34 : 44);
					break;
				case 0:
					value.nodeIndex = num2;
					return;
				case 51:
					num = ((b > b2) ? 30 : 36);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nameID)));
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_0395;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_025d;
				case 58:
					b2 = (byte)num3;
					num = ((b == b2) ? 59 : 51);
					break;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0395;
				case 10:
					if (4 <= b)
					{
						num = 53;
						break;
					}
					goto IL_02c8;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_0395;
				case 31:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0692;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nameID)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_0395;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0395;
				case 23:
					value._ID = iD;
					goto IL_0245;
				case 32:
					if (8 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03d3;
				case 59:
					num = ((value != null) ? 11 : 13);
					break;
				case 62:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					nameID = ExprUtility.Multiply((-1691519837), (0));
					imgBg = null;
					num2 = 0;
					goto IL_0327;
				case 64:
					value = null;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0395;
				case 47:
					if (9 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 7:
					value.NameID = nameID;
					goto IL_091e;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0395;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0395;
				case 15:
					if (9 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 33:
					value._grouptag = grouptag;
					goto IL_0251;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0395;
				case 44:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_047c;
				case 57:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0650;
				case 36:
					num = ((value == null) ? 62 : 61);
					break;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0395;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(EnterLiveRoomNode)), ((b2)), ((b)));
					return;
				case 4:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_078e;
				case 56:
					value._name = text2;
					goto IL_09f3;
				case 11:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					nameID = value.NameID;
					imgBg = value.ImgBg;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nameID)));
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0b39;
				case 39:
					if (value == null)
					{
						goto IL_0292;
					}
					goto IL_0b39;
				case 6:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0728;
				case 66:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0245;
				case 52:
					value._grouptag = grouptag;
					goto IL_0692;
				case 25:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.NameID = nameID;
					value.ImgBg = imgBg;
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 64;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 58;
					break;
				case 50:
					value._UID = uID;
					goto IL_0143;
				case 45:
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 22;
						break;
					}
					goto IL_0395;
				case 5:
					value._tag = text;
					goto IL_0765;
				case 63:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0395;
				case 34:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0143;
				case 21:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_09f3;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0395;
				case 41:
					value.nodeIndex = num2;
					return;
				case 67:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0870;
				case 1:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_025d;
				case 61:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					nameID = value.NameID;
					imgBg = value.ImgBg;
					num2 = value.nodeIndex;
					goto IL_0327;
				case 29:
					value._name = text2;
					goto IL_078e;
				case 55:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					goto IL_091e;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0395;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0395;
				case 2:
					value._UID = uID;
					goto IL_047c;
				case 9:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0251;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nameID)));
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0292;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0395;
				case 24:
					value.ImgBg = imgBg;
					goto IL_0870;
				case 43:
					value.ImgBg = imgBg;
					goto IL_03d3;
				case 37:
					value.NameID = nameID;
					goto IL_0728;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_0395;
				case 40:
					imgBg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 12;
						break;
					}
					goto IL_0395;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0765;
				case 53:
					value._tag = text;
					goto IL_02c8;
				case 3:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0a2d;
				case 60:
					value._ID = iD;
					goto IL_0a2d;
				case 16:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0650;
					}
					IL_0a2d:
					num = 57;
					break;
					IL_0692:
					num = 10;
					break;
					IL_091e:
					num = 32;
					break;
					IL_0870:
					num = 15;
					break;
					IL_0327:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 63 : 54);
						break;
					}
					goto IL_0395;
					IL_02c8:
					num = 66;
					break;
					IL_0765:
					num = 3;
					break;
					IL_0143:
					num = 21;
					break;
					IL_0395:
					num = 39;
					break;
					IL_03d3:
					num = 47;
					break;
					IL_0728:
					num = 67;
					break;
					IL_0292:
					num = 65;
					break;
					IL_0b39:
					num = 25;
					break;
					IL_09f3:
					num = 31;
					break;
					IL_078e:
					num = 9;
					break;
					IL_0245:
					num = 1;
					break;
					IL_0650:
					num = 6;
					break;
					IL_025d:
					num = 55;
					break;
					IL_047c:
					num = 4;
					break;
					IL_0251:
					num = 46;
					break;
				}
			}
		}
	}
}
