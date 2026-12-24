namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("直播间", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LiveRoomNode : TriggerNode, IMemoryPackable<LiveRoomNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LiveRoomNodeFormatter : MemoryPackFormatter<LiveRoomNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LiveRoomNode value)
			{
				LiveRoomNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LiveRoomNode value)
			{
				LiveRoomNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		[fsSerializeAs("Data")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("Data", 0)]
		public LiveRoomData Data;

		[fsSerializeAs("WithTinyLuckyMoment")]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.Name("显示幸运时刻倒计时", 0)]
		public bool WithTinyLuckyMoment;

		[fsSerializeAs("TinyLuckyMomentCountdownOffset")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.Name("幸运时刻倒计时显示的偏移量", 0)]
		public int TinyLuckyMomentCountdownOffset;

		private bool _initFlag;

		public override bool blockOnPrepare => (byte)(1) != 0;

		public void ApplyPreloadedAssets()
		{
			int num = 4;
			LiveRoomData liveRoomData3 = default;
			LiveRoomData liveRoomData = default;
			object videoClip = default;
			while (true)
			{
				LiveRoomData liveRoomData4;
				LiveRoomData liveRoomData2;
				object obj;
				switch (num)
				{
				case 1:
					liveRoomData4 = liveRoomData3;
					if (string.IsNullOrEmpty(Data.Video))
					{
						goto IL_0093;
					}
					liveRoomData3 = liveRoomData4;
					num = 2;
					break;
				default:
					if (Data == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					liveRoomData2 = liveRoomData3;
					obj = DialogueUtil.GetPreloadedAsset<VideoClip>((string)(Data.Video));
					goto IL_00ab;
				case 3:
					liveRoomData4 = Data;
					if (Data.videoSource == VideoSource.VideoClip)
					{
						liveRoomData3 = liveRoomData4;
						num = 1;
						break;
					}
					goto IL_0093;
				case 0:
					liveRoomData2 = liveRoomData3;
					obj = null;
					goto IL_00ab;
				case 5:
					{
						liveRoomData.videoClip = (VideoClip)videoClip;
						Data.lastVideoClip = Data.videoClip;
						Data.imageSprite = DialogueUtil.GetPreloadedSprite((string)(Data.Image));
						Data.lastImageSprite = Data.imageSprite;
						Data.imageSprite0 = DialogueUtil.GetPreloadedSprite((string)(Data.Image0));
						Data.lastImageSprite0 = Data.imageSprite0;
						Data.imageSprite1 = DialogueUtil.GetPreloadedSprite((string)(Data.Image1));
						Data.lastImageSprite1 = Data.imageSprite1;
						Data.imageSprite2 = DialogueUtil.GetPreloadedSprite((string)(Data.Image2));
						Data.lastImageSprite2 = Data.imageSprite2;
						Data.imageSprite3 = DialogueUtil.GetPreloadedSprite((string)(Data.Image3));
						Data.lastImageSprite3 = Data.imageSprite3;
						Data.blockerSprite = DialogueUtil.GetPreloadedSprite((string)(Data.ImageBlocker));
						Data.lastBlockerSprite = Data.blockerSprite;
						return;
					}
					IL_00ab:
					videoClip = obj;
					liveRoomData = liveRoomData2;
					num = 5;
					break;
					IL_0093:
					liveRoomData3 = liveRoomData4;
					num = 0;
					break;
				}
			}
		}

		static LiveRoomNode()
		{
			LiveRoomNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LiveRoomNode[]>)(new ArrayFormatter<LiveRoomNode>()));
					goto IL_0090;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LiveRoomNode>)(new LiveRoomNodeFormatter()));
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<LiveRoomNode>())
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<LiveRoomNode[]>())
						{
							num = 3;
							continue;
						}
						goto IL_0090;
					}
					IL_0090:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LiveRoomNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WritePackable(in value.Data);
			writer.WriteUnmanaged(in value.WithTinyLuckyMoment, in value.TinyLuckyMomentCountdownOffset, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LiveRoomNode? value)
		{
			int num = 62;
			byte b = default;
			LiveRoomData data = default;
			int num2 = default;
			int tinyLuckyMomentCountdownOffset = default;
			int iD = default;
			byte b2 = default;
			bool withTinyLuckyMoment = default;
			int num4 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 56:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_06a1;
				case 9:
					value.Data = data;
					goto IL_0c4e;
				case 20:
					value = new LiveRoomNode();
					num = (MemoryPackSerializer.release ? 24 : 13);
					break;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_02fc;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02fc;
				case 75:
					if (10 <= b)
					{
						num = 74;
						break;
					}
					return;
				case 44:
					value._UID = uID;
					goto IL_0b83;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0b83;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_02fc;
				case 43:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					value.nodeIndex = num2;
					return;
				case 30:
					value.TinyLuckyMomentCountdownOffset = tinyLuckyMomentCountdownOffset;
					goto IL_073b;
				case 39:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0584;
				case 31:
					value._ID = iD;
					goto IL_0426;
				case 25:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0a46;
				case 18:
					value._tag = text2;
					goto IL_03c9;
				case 28:
					if (value == null)
					{
						goto IL_0308;
					}
					goto IL_08c3;
				case 45:
					num = ((b > b2) ? 35 : 8);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 10;
					goto IL_02fc;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_02fc;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&withTinyLuckyMoment)));
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_02fc;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&withTinyLuckyMoment)));
					if (b != 8)
					{
						num = 34;
						break;
					}
					goto IL_02fc;
				case 49:
					if (9 <= b)
					{
						num = 30;
						break;
					}
					goto IL_073b;
				case 70:
					value._name = text;
					goto IL_0230;
				case 48:
					value.Data = data;
					goto IL_0167;
				case 2:
					b2 = (byte)num4;
					num = ((b != b2) ? 45 : 53);
					break;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_0270;
				case 74:
					value.nodeIndex = num2;
					return;
				case 26:
					value._tag = text2;
					goto IL_06a1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 71 : 50);
					}
					else
					{
						num = 15;
					}
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_02fc;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_02fc;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_02fc;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0584;
				case 59:
					value._grouptag = grouptag;
					goto IL_014f;
				case 72:
					value.WithTinyLuckyMoment = withTinyLuckyMoment;
					goto IL_08cf;
				case 16:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_03c9;
				case 68:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					goto IL_09bb;
				case 50:
					num3 = 10;
					goto IL_0cf0;
				case 66:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0c4e;
				case 54:
					value._UID = uID;
					goto IL_0747;
				case 71:
					num3 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cf0;
				case 36:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0426;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0747;
				case 55:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0167;
				case 40:
					value.TinyLuckyMomentCountdownOffset = tinyLuckyMomentCountdownOffset;
					goto IL_09bb;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_02fc;
				case 46:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0707;
				case 67:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					data = null;
					withTinyLuckyMoment = (byte)(0) != 0;
					tinyLuckyMomentCountdownOffset = 0;
					num2 = 0;
					goto IL_096b;
				case 32:
					value._name = text;
					goto IL_0707;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					data = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<LiveRoomData>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out *(bool*)((UIntPtr)(&withTinyLuckyMoment)), out *(int*)((UIntPtr)(&tinyLuckyMomentCountdownOffset)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0308;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_02fc;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Data = data;
					value.WithTinyLuckyMoment = withTinyLuckyMoment;
					value.TinyLuckyMomentCountdownOffset = tinyLuckyMomentCountdownOffset;
					value.nodeIndex = num2;
					return;
				case 23:
					if (8 <= b)
					{
						num = 73;
						break;
					}
					goto IL_02c4;
				case 63:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0270;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LiveRoomNode)), ((b2)), ((b)));
					return;
				case 11:
					if (2 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0230;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 65;
						break;
					}
					goto IL_02fc;
				case 15:
					value = null;
					return;
				case 17:
					value._ID = iD;
					goto IL_051d;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tinyLuckyMomentCountdownOffset)));
					if (b != 9)
					{
						num = 47;
						break;
					}
					goto IL_02fc;
				case 10:
					if (3 <= b)
					{
						num = 59;
						break;
					}
					goto IL_014f;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					data = value.Data;
					withTinyLuckyMoment = value.WithTinyLuckyMoment;
					tinyLuckyMomentCountdownOffset = value.TinyLuckyMomentCountdownOffset;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(LiveRoomData?*)((UIntPtr)(&data)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&withTinyLuckyMoment)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tinyLuckyMomentCountdownOffset)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08c3;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_02fc;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_02fc;
				case 19:
					if (8 <= b)
					{
						num = 72;
						break;
					}
					goto IL_08cf;
				case 21:
					value._grouptag = grouptag;
					goto IL_0a46;
				case 61:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					data = value.Data;
					withTinyLuckyMoment = value.WithTinyLuckyMoment;
					tinyLuckyMomentCountdownOffset = value.TinyLuckyMomentCountdownOffset;
					num2 = value.nodeIndex;
					goto IL_096b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tinyLuckyMomentCountdownOffset)));
					if (b != 9)
					{
						num = 27;
						break;
					}
					goto IL_02fc;
				case 8:
					num = ((value != null) ? 61 : 67);
					break;
				case 58:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_051d;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_02fc;
				case 73:
					value.WithTinyLuckyMoment = withTinyLuckyMoment;
					goto IL_02c4;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_02fc;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_02fc;
				case 53:
					{
						num = ((value == null) ? 3 : 52);
						break;
					}
					IL_0167:
					num = 19;
					break;
					IL_0230:
					num = 25;
					break;
					IL_0b83:
					num = 46;
					break;
					IL_06a1:
					num = 58;
					break;
					IL_051d:
					num = 63;
					break;
					IL_08c3:
					num = 29;
					break;
					IL_02c4:
					num = 68;
					break;
					IL_0308:
					num = 20;
					break;
					IL_096b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 64 : 0);
						break;
					}
					goto IL_02fc;
					IL_03c9:
					num = 36;
					break;
					IL_0707:
					num = 10;
					break;
					IL_0a46:
					num = 56;
					break;
					IL_0426:
					num = 39;
					break;
					IL_0747:
					num = 11;
					break;
					IL_0c4e:
					num = 23;
					break;
					IL_0cf0:
					num4 = num3;
					num = 2;
					break;
					IL_0584:
					num = 55;
					break;
					IL_09bb:
					num = 43;
					break;
					IL_08cf:
					num = 49;
					break;
					IL_014f:
					num = 16;
					break;
					IL_073b:
					num = 75;
					break;
					IL_02fc:
					num = 28;
					break;
					IL_0270:
					num = 66;
					break;
				}
			}
		}
	}
}
