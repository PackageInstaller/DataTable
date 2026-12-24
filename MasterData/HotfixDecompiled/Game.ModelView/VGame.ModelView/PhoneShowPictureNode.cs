namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机展示图片节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PhoneShowPictureNode : TriggerNode, IFinishNode, IMemoryPackable<PhoneShowPictureNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PhoneShowPictureNodeFormatter : MemoryPackFormatter<PhoneShowPictureNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneShowPictureNode value)
			{
				PhoneShowPictureNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PhoneShowPictureNode value)
			{
				PhoneShowPictureNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("PicturePath")]
		[Game.Base.UniScript.CanvasCore.Design.Name("展示图片", 0)]
		[MemoryPackOrder(0)]
		public string picturePath = string.Empty;

		public EventDispatcherComponent eventDispatcherComp;

		public Flow cachedFlow;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static PhoneShowPictureNode()
		{
			PhoneShowPictureNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_989_default;
			__obf_state_989_1:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneShowPictureNode[]>())
				{
					goto __obf_state_989_4;
				}
				goto IL_009b;
			__obf_state_989_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneShowPictureNode>())
				{
					goto __obf_state_989_3;
				}
				goto IL_0053;
			__obf_state_989_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_989_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneShowPictureNode[]>)(new ArrayFormatter<PhoneShowPictureNode>()));
				goto IL_009b;
			__obf_state_989_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneShowPictureNode>)(new PhoneShowPictureNodeFormatter()));
				goto IL_0053;
			__obf_state_989_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_989_2;
					}
					return;
				}
			IL_009b:
				goto __obf_state_989_5;
			IL_0053:
				goto __obf_state_989_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneShowPictureNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteString(value.picturePath);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PhoneShowPictureNode? value)
		{
			int num = 42;
			byte b = default;
			int iD = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text3 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_07db;
				case 41:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0687;
				case 57:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_079b;
				case 2:
					value._grouptag = grouptag;
					goto IL_0621;
				case 56:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0687;
				case 60:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06d3;
				case 4:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a17;
				case 35:
					value._ID = iD;
					goto IL_069f;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a56;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0687;
				case 44:
					value._UID = uID;
					goto IL_0766;
				case 29:
					uID = null;
					text2 = null;
					grouptag = null;
					text3 = null;
					iD = 0;
					inputPortValues = null;
					text = null;
					num2 = 0;
					goto IL_04fa;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 45;
					}
					else
					{
						num = 52;
					}
					break;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0687;
				case 45:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 23);
					break;
				case 51:
					value._ID = iD;
					goto IL_0a17;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0687;
				case 37:
					value._name = text2;
					goto IL_08d0;
				case 21:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_069f;
				case 46:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.picturePath;
					num2 = value.nodeIndex;
					goto IL_04fa;
				case 54:
					value = new PhoneShowPictureNode();
					num = (MemoryPackSerializer.release ? 47 : 19);
					break;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text = value.picturePath;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07e7;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 56;
						break;
					}
					goto IL_0687;
				case 12:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0a23;
				case 39:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07fd;
				case 9:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0621;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 58;
						break;
					}
					goto IL_0687;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_048e;
				case 38:
					value._tag = text3;
					goto IL_0317;
				case 11:
					num = ((value != null) ? 46 : 29);
					break;
				case 8:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0687;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_0687;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_06d3;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0687;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_0687;
				case 48:
					value.nodeIndex = num2;
					return;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0687;
				case 52:
					value = null;
					return;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0766;
				case 0:
					num = ((value == null) ? 15 : 25);
					break;
				case 3:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0317;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_0687;
				case 23:
					num = ((b <= b2) ? 11 : 24);
					break;
				case 14:
					value.nodeIndex = num2;
					return;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0687;
				case 22:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_033e;
				case 53:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_0687;
				case 27:
					value._tag = text3;
					goto IL_048e;
				case 36:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.picturePath = text;
					value.nodeIndex = num2;
					return;
				case 16:
					value.picturePath = text;
					goto IL_07db;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0687;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PhoneShowPictureNode)), ((b2)), ((b)));
					return;
				case 61:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 55:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08d0;
				case 49:
					value._UID = uID;
					goto IL_0a56;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_09ff;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0a23;
				case 33:
					if (value != null)
					{
						goto IL_07e7;
					}
					goto IL_09ff;
				case 40:
					value._name = text2;
					goto IL_07fd;
				case 34:
					value._grouptag = grouptag;
					goto IL_033e;
				case 43:
					{
						value.picturePath = text;
						goto IL_079b;
					}
					IL_09ff:
					num = 54;
					break;
					IL_08d0:
					num = 22;
					break;
					IL_033e:
					num = 10;
					break;
					IL_0a17:
					num = 12;
					break;
					IL_07db:
					num = 8;
					break;
					IL_06d3:
					num = 30;
					break;
					IL_0687:
					num = 33;
					break;
					IL_04fa:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 59);
						break;
					}
					goto IL_0687;
					IL_0621:
					num = 3;
					break;
					IL_0317:
					num = 4;
					break;
					IL_048e:
					num = 21;
					break;
					IL_0766:
					num = 55;
					break;
					IL_07fd:
					num = 9;
					break;
					IL_0a23:
					num = 57;
					break;
					IL_079b:
					num = 61;
					break;
					IL_07e7:
					num = 36;
					break;
					IL_0a56:
					num = 39;
					break;
					IL_069f:
					num = 60;
					break;
				}
			}
		}
	}
}
