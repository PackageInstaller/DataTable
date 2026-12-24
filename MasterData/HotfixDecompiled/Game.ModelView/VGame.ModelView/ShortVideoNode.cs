namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("短视频列表", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ShortVideoNode : TriggerNode, IMemoryPackable<ShortVideoNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ShortVideoNodeFormatter : MemoryPackFormatter<ShortVideoNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShortVideoNode value)
			{
				ShortVideoNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShortVideoNode value)
			{
				ShortVideoNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("ShortVideoList")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("短视频列表==================", 0)]
		public List<ShortVideoData> ShortVideoList = new List<ShortVideoData>();

		private bool _initFlag;

		public override bool blockOnPrepare => (byte)(1) != 0;

		public void ApplyPreloadedAssets()
		{
			int num = 3;
			int num2 = default;
			ShortVideoData shortVideoData2 = default;
			ShortVideoData shortVideoData4 = default;
			ShortVideoData shortVideoData5 = default;
			object videoClip = default;
			while (true)
			{
				ShortVideoData shortVideoData;
				object obj;
				ShortVideoData shortVideoData3;
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0091;
				case 7:
					shortVideoData = shortVideoData2;
					obj = DialogueUtil.GetPreloadedAsset<VideoClip>((string)(shortVideoData4.Video));
					break;
				case 2:
					shortVideoData4 = ShortVideoList[num2];
					if (shortVideoData4 != null)
					{
						num = 1;
						continue;
					}
					goto IL_009c;
				case 8:
					shortVideoData3 = shortVideoData2;
					if (string.IsNullOrEmpty(shortVideoData4.Video))
					{
						goto IL_0158;
					}
					shortVideoData2 = shortVideoData3;
					num = 7;
					continue;
				case 4:
					num2 += 1;
					goto IL_0091;
				case 9:
					if (num2 < ShortVideoList.Count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (ShortVideoList == null)
					{
						return;
					}
					num = 5;
					continue;
				case 6:
					shortVideoData5.videoClip = (VideoClip)videoClip;
					shortVideoData4.lastVideoClip = shortVideoData4.videoClip;
					shortVideoData4.imageSprite = DialogueUtil.GetPreloadedSprite((string)(shortVideoData4.Image));
					shortVideoData4.lastImageSprite = shortVideoData4.imageSprite;
					goto IL_009c;
				case 1:
					shortVideoData3 = shortVideoData4;
					if (shortVideoData4.videoSource == VideoSource.VideoClip)
					{
						shortVideoData2 = shortVideoData3;
						num = 8;
						continue;
					}
					goto IL_0158;
				case 0:
					{
						shortVideoData = shortVideoData2;
						obj = null;
						break;
					}
					IL_0091:
					num = 9;
					continue;
					IL_009c:
					num = 4;
					continue;
					IL_0158:
					shortVideoData2 = shortVideoData3;
					num = 0;
					continue;
				}
				videoClip = obj;
				shortVideoData5 = shortVideoData;
				num = 6;
			}
		}

		static ShortVideoNode()
		{
			ShortVideoNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1001_default;
			__obf_state_1001_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ShortVideoData>>)(new ListFormatter<ShortVideoData>()));
				return;
			__obf_state_1001_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ShortVideoNode>())
				{
					goto __obf_state_1001_3;
				}
				goto IL_0060;
			__obf_state_1001_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00d8;
			__obf_state_1001_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ShortVideoData>>())
				{
					goto __obf_state_1001_2;
				}
				return;
			__obf_state_1001_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ShortVideoNode[]>())
				{
					goto __obf_state_1001_4;
				}
				goto IL_0087;
			__obf_state_1001_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShortVideoNode>)(new ShortVideoNodeFormatter()));
				goto IL_0060;
			__obf_state_1001_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShortVideoNode[]>)(new ArrayFormatter<ShortVideoNode>()));
				goto IL_0087;
			__obf_state_1001_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1001_7;
					}
					goto IL_00d8;
				}
			IL_0087:
				goto __obf_state_1001_5;
			IL_0060:
				goto __obf_state_1001_1;
			IL_00d8:
				goto __obf_state_1001_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShortVideoNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			ListFormatter.SerializePackable(ref writer, value.ShortVideoList);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShortVideoNode? value)
		{
			int num = 23;
			byte b = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			List<ShortVideoData> shortVideoList = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_019d;
				case 41:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_06aa;
				case 29:
					num = ((value != null) ? 13 : 28);
					break;
				case 51:
					value._ID = iD;
					goto IL_0691;
				case 59:
					value._name = text;
					goto IL_057e;
				case 6:
					value.nodeIndex = num2;
					return;
				case 5:
					value._grouptag = grouptag;
					goto IL_03aa;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_01db;
				case 38:
					value._tag = text2;
					goto IL_0550;
				case 34:
					num = ((b <= b2) ? 47 : 50);
					break;
				case 52:
					value = null;
					return;
				case 8:
					value = new ShortVideoNode();
					num = ((!MemoryPackSerializer.release) ? 41 : 57);
					break;
				case 17:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_01f3;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_01db;
				case 24:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					shortVideoList = value.ShortVideoList;
					num2 = value.nodeIndex;
					goto IL_045c;
				case 46:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_08d0;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_01db;
				case 11:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0309;
				case 32:
					value._UID = uID;
					goto IL_06aa;
				case 25:
					value._name = text;
					goto IL_01f3;
				case 44:
					value._tag = text2;
					goto IL_0191;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					shortVideoList = null;
					num2 = 0;
					goto IL_045c;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_01db;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_01db;
				case 60:
					ListFormatter.DeserializePackable(ref reader, ref *(List<ShortVideoData?>?*)((UIntPtr)(&shortVideoList)));
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_01db;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 16;
					}
					else
					{
						num = 52;
					}
					break;
				case 57:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_093a;
				case 40:
					if (value == null)
					{
						goto IL_039e;
					}
					goto IL_096a;
				case 7:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_057e;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_01db;
				case 27:
					value.ShortVideoList = shortVideoList;
					goto IL_09a6;
				case 16:
					b2 = (byte)num3;
					num = ((b == b2) ? 29 : 34);
					break;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_01db;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					shortVideoList = value.ShortVideoList;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<ShortVideoData?>?*)((UIntPtr)(&shortVideoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_096a;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_01db;
				case 4:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0691;
				case 30:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0544;
				case 18:
					value._ID = iD;
					goto IL_019d;
				case 48:
					value.ShortVideoList = shortVideoList;
					goto IL_08d0;
				case 10:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_03aa;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_01db;
				case 50:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ShortVideoNode)), ((b2)), ((b)));
					return;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_01db;
				case 21:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0191;
				case 43:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0550;
				case 3:
					value._UID = uID;
					goto IL_093a;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0309;
				case 2:
					value._grouptag = grouptag;
					goto IL_010b;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_01db;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_0544;
				case 19:
					value.nodeIndex = num2;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_01db;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_01db;
				case 31:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_09a6;
				case 1:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ShortVideoList = shortVideoList;
					value.nodeIndex = num2;
					return;
				case 12:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 33:
					ListFormatter.DeserializePackable(ref reader, ref *(List<ShortVideoData?>?*)((UIntPtr)(&shortVideoList)));
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_01db;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_01db;
				case 47:
					num = ((value != null) ? 26 : 20);
					break;
				case 56:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_010b;
				case 28:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						shortVideoList = ListFormatter.DeserializePackable<ShortVideoData>(ref reader);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						goto IL_039e;
					}
					IL_01db:
					num = 40;
					break;
					IL_0309:
					num = 31;
					break;
					IL_08d0:
					num = 24;
					break;
					IL_010b:
					num = 21;
					break;
					IL_045c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 9);
						break;
					}
					goto IL_01db;
					IL_03aa:
					num = 43;
					break;
					IL_057e:
					num = 56;
					break;
					IL_0544:
					num = 46;
					break;
					IL_0691:
					num = 11;
					break;
					IL_01f3:
					num = 10;
					break;
					IL_09a6:
					num = 12;
					break;
					IL_096a:
					num = 1;
					break;
					IL_039e:
					num = 8;
					break;
					IL_06aa:
					num = 7;
					break;
					IL_093a:
					num = 17;
					break;
					IL_0550:
					num = 4;
					break;
					IL_019d:
					num = 30;
					break;
					IL_0191:
					num = 45;
					break;
				}
			}
		}
	}
}
