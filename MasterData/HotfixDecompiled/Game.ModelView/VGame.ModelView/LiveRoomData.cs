namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class LiveRoomData : IMemoryPackable<LiveRoomData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LiveRoomDataFormatter : MemoryPackFormatter<LiveRoomData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LiveRoomData value)
			{
				LiveRoomData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LiveRoomData value)
			{
				LiveRoomData.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public const string BlackboardVariable_Sub = "IsSubLiveRoom";

		[fsSerializeAs("Name")]
		[Game.Base.UniScript.CanvasCore.Design.Name("主播名字", 0)]
		[MemoryPackOrder(-4)]
		public string Name;

		[fsSerializeAs("FansNum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("粉丝数", 0)]
		[MemoryPackOrder(-3)]
		public int FansNum;

		[fsSerializeAs("videoSource")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频类型", 0)]
		[MemoryPackOrder(0)]
		public VideoSource videoSource = (VideoSource)(1);

		[fsSerializeAs("videoClip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 0)]
		public VideoClip videoClip;

		public VideoClip lastVideoClip;

		[fsSerializeAs("Video")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频索引", 0)]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 0)]
		public string Video;

		[fsSerializeAs("videoUrl")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频索引", 0)]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("videoSource", 1)]
		public string videoUrl;

		[fsSerializeAs("imageSprite")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像", 0)]
		public Sprite imageSprite;

		public Sprite lastImageSprite;

		[fsSerializeAs("Image")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像索引", 0)]
		[MemoryPackOrder(3)]
		public string Image;

		[fsSerializeAs("ViewCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("播放量", 0)]
		[MemoryPackOrder(4)]
		public int ViewCount;

		[fsSerializeAs("CaptainCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("舰长数", 0)]
		[MemoryPackOrder(5)]
		public int CaptainCount;

		[fsSerializeAs("imageSprite0")]
		[Game.Base.UniScript.CanvasCore.Design.Name("舰长头像0", 0)]
		public Sprite imageSprite0;

		public Sprite lastImageSprite0;

		[fsSerializeAs("Image0")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像索引", 0)]
		[MemoryPackOrder(6)]
		public string Image0;

		[fsSerializeAs("imageSprite1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("舰长头像1", 0)]
		public Sprite imageSprite1;

		public Sprite lastImageSprite1;

		[fsSerializeAs("Image1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像索引", 0)]
		[MemoryPackOrder(7)]
		public string Image1;

		[fsSerializeAs("imageSprite2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("舰长头像2", 0)]
		public Sprite imageSprite2;

		public Sprite lastImageSprite2;

		[fsSerializeAs("Image2")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像索引", 0)]
		[MemoryPackOrder(8)]
		public string Image2;

		[fsSerializeAs("imageSprite3")]
		[Game.Base.UniScript.CanvasCore.Design.Name("舰长头像3", 0)]
		public Sprite imageSprite3;

		public Sprite lastImageSprite3;

		[fsSerializeAs("Image3")]
		[Game.Base.UniScript.CanvasCore.Design.Name("头像索引", 0)]
		[MemoryPackOrder(9)]
		public string Image3;

		[fsSerializeAs("blockerSprite")]
		[Game.Base.UniScript.CanvasCore.Design.Name("blocker", 0)]
		public Sprite blockerSprite;

		public Sprite lastBlockerSprite;

		[fsSerializeAs("ImageBlocker")]
		[Game.Base.UniScript.CanvasCore.Design.Name("Blocker索引", 0)]
		[MemoryPackOrder(10)]
		public string ImageBlocker;

		[fsSerializeAs("Loop")]
		[Game.Base.UniScript.CanvasCore.Design.Name("循环播放", 0)]
		[MemoryPackOrder(11)]
		public bool Loop;

		static LiveRoomData()
		{
			LiveRoomData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_969_default;
			__obf_state_969_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LiveRoomData>)(new LiveRoomDataFormatter()));
				goto IL_00a6;
			__obf_state_969_default:
				if (!MemoryPackFormatterProvider.IsRegistered<LiveRoomData>())
				{
					goto __obf_state_969_4;
				}
				goto IL_00a6;
			__obf_state_969_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LiveRoomData[]>)(new ArrayFormatter<LiveRoomData>()));
				goto IL_00b1;
			__obf_state_969_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VideoSource>)(new UnmanagedFormatter<VideoSource>()));
				return;
			__obf_state_969_1:
				if (!MemoryPackFormatterProvider.IsRegistered<LiveRoomData[]>())
				{
					goto __obf_state_969_3;
				}
				goto IL_00b1;
			__obf_state_969_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<VideoSource>())
					{
						goto __obf_state_969_2;
					}
					return;
				}
			IL_00a6:
				goto __obf_state_969_1;
			IL_00b1:
				goto __obf_state_969_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LiveRoomData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : ExprUtility.Add((1343776737), (-1343776723)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value.FansNum, in value.videoSource);
			writer.WriteString(value.Video);
			writer.WriteString(value.videoUrl);
			writer.WriteString(value.Image);
			writer.WriteUnmanaged(in value.ViewCount, in value.CaptainCount);
			writer.WriteString(value.Image0);
			writer.WriteString(value.Image1);
			writer.WriteString(value.Image2);
			writer.WriteString(value.Image3);
			writer.WriteString(value.ImageBlocker);
			writer.WriteUnmanaged(in value.Loop);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LiveRoomData? value)
		{
			int num = 2;
			int fansNum = default;
			byte b = default;
			VideoSource videoSource = default;
			int viewCount = default;
			int captainCount = default;
			bool loop = default;
			byte b2 = default;
			int num3 = default;
			string name = default;
			string video = default;
			string text = default;
			string image5 = default;
			string image4 = default;
			string image = default;
			string image3 = default;
			string image2 = default;
			string imageBlocker = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 27:
					value.FansNum = fansNum;
					goto IL_0fc2;
				case 93:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0211;
				case 83:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					goto IL_01f5;
				case 64:
					if (5 <= b)
					{
						num = 81;
						break;
					}
					goto IL_05ab;
				case 95:
					if (3 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0b28;
				case 9:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0b34;
				case 31:
					value.Image2 = image3;
					goto IL_0b1c;
				case 89:
					imageBlocker = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 86;
						break;
					}
					goto IL_0f5b;
				case 29:
					name = value.Name;
					fansNum = value.FansNum;
					videoSource = value.videoSource;
					video = value.Video;
					text = value.videoUrl;
					image5 = value.Image;
					viewCount = value.ViewCount;
					captainCount = value.CaptainCount;
					image4 = value.Image0;
					image = value.Image1;
					image3 = value.Image2;
					image2 = value.Image3;
					imageBlocker = value.ImageBlocker;
					loop = value.Loop;
					goto IL_0702;
				case 92:
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 10)
					{
						num = 84;
						break;
					}
					goto IL_0f5b;
				case 67:
					num = ((b > b2) ? 46 : 40);
					break;
				case 21:
					name = null;
					fansNum = ExprUtility.Multiply((-1691519837), (0));
					videoSource = (VideoSource)(0);
					video = null;
					text = null;
					image5 = null;
					viewCount = 0;
					captainCount = 0;
					image4 = null;
					image = null;
					image3 = null;
					image2 = null;
					imageBlocker = null;
					loop = (byte)(0) != 0;
					goto IL_0702;
				case 61:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0d29;
				case 38:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0e22;
				case 28:
					value.videoSource = videoSource;
					goto IL_029b;
				case 13:
					if (7 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0814;
				case 8:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_0f5b;
				case 72:
					value.Loop = loop;
					return;
				case 60:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_070d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 3)
					{
						num = 77;
						break;
					}
					goto IL_0f5b;
				case 91:
					num2 = 14;
					goto IL_11a0;
				case 50:
					value.Loop = loop;
					return;
				case 80:
					value.videoUrl = text;
					goto IL_08dc;
				case 70:
					num = ((value != null) ? 43 : 44);
					break;
				case 14:
					if (13 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0a83;
				case 42:
					value.Image0 = image4;
					goto IL_111e;
				case 36:
					value.ImageBlocker = imageBlocker;
					goto IL_0423;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&captainCount)));
					if (b != 8)
					{
						num = 94;
						break;
					}
					goto IL_0f5b;
				case 7:
					value.Image3 = image2;
					goto IL_0fea;
				case 98:
					value.ViewCount = viewCount;
					goto IL_0814;
				case 15:
					value.ViewCount = viewCount;
					goto IL_070d;
				case 76:
					b2 = (byte)num3;
					num = ((b != b2) ? 67 : 70);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					if (b != 7)
					{
						num = 88;
						break;
					}
					goto IL_0f5b;
				case 57:
					value.CaptainCount = captainCount;
					goto IL_01f5;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&loop)));
					_ = 14;
					goto IL_0f5b;
				case 39:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					goto IL_111e;
				case 69:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_029b;
				case 37:
					imageBlocker = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 56;
						break;
					}
					goto IL_0f5b;
				case 49:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_0f5b;
				case 0:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0bc4;
				case 44:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, VideoSource>(out *(int*)((UIntPtr)(&fansNum)), out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&viewCount)), out *(int*)((UIntPtr)(&captainCount)));
					image4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					imageBlocker = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&loop)));
					goto IL_0ece;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0f5b;
				case 17:
					if (14 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 6:
					value.Image2 = image3;
					goto IL_103a;
				case 1:
					if (value == null)
					{
						goto IL_0ece;
					}
					goto IL_0ff6;
				case 94:
					image4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 78;
						break;
					}
					goto IL_0f5b;
				case 40:
					num = ((value != null) ? 29 : 21);
					break;
				case 10:
					value.ImageBlocker = imageBlocker;
					goto IL_0a83;
				case 11:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0fc2;
				case 43:
					name = value.Name;
					fansNum = value.FansNum;
					videoSource = value.videoSource;
					video = value.Video;
					text = value.videoUrl;
					image5 = value.Image;
					viewCount = value.ViewCount;
					captainCount = value.CaptainCount;
					image4 = value.Image0;
					image = value.Image1;
					image3 = value.Image2;
					image2 = value.Image3;
					imageBlocker = value.ImageBlocker;
					loop = value.Loop;
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&captainCount)));
					image4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					imageBlocker = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&loop)));
					goto IL_0ff6;
				case 32:
					value.Image1 = image;
					goto IL_0ce8;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0f5b;
				case 63:
					image5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0f5b;
				case 55:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 85;
						break;
					}
					goto IL_0f5b;
				case 23:
					value.Image0 = image4;
					goto IL_0211;
				case 16:
					if (10 <= b)
					{
						num = 59;
						break;
					}
					goto IL_088f;
				case 68:
					value.Name = name;
					goto IL_0808;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&loop)));
					if (b != 14)
					{
					}
					goto IL_0f5b;
				case 30:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0b1c;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0ef2;
				case 51:
					value.Video = video;
					goto IL_0ef2;
				case 77:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 47;
						break;
					}
					goto IL_0f5b;
				case 62:
					value.videoSource = videoSource;
					goto IL_0b28;
				case 19:
					value.Image = image5;
					goto IL_0e22;
				case 45:
					value.Video = video;
					goto IL_0bc4;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0f5b;
				case 4:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 72;
						break;
					}
					return;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&captainCount)));
					if (b != 8)
					{
						num = 12;
						break;
					}
					goto IL_0f5b;
				case 48:
					if (5 <= b)
					{
						num = 80;
						break;
					}
					goto IL_08dc;
				case 78:
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 10)
					{
						num = 34;
						break;
					}
					goto IL_0f5b;
				case 35:
					image5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0f5b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 73 : 91);
					}
					else
					{
						num = 96;
					}
					break;
				case 5:
					value.CaptainCount = captainCount;
					goto IL_0b34;
				case 54:
					value.Name = name;
					value.FansNum = fansNum;
					value.videoSource = videoSource;
					value.Video = video;
					value.videoUrl = text;
					value.Image = image5;
					value.ViewCount = viewCount;
					value.CaptainCount = captainCount;
					value.Image0 = image4;
					value.Image1 = image;
					value.Image2 = image3;
					value.Image3 = image2;
					value.ImageBlocker = imageBlocker;
					value.Loop = loop;
					return;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 63;
						break;
					}
					goto IL_0f5b;
				case 99:
					value.Name = name;
					goto IL_0e53;
				case 79:
					if (13 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0423;
				case 41:
					value.FansNum = fansNum;
					goto IL_0d29;
				case 12:
					image4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 9)
					{
						num = 92;
						break;
					}
					goto IL_0f5b;
				case 22:
					value.Image3 = image2;
					goto IL_0aa9;
				case 90:
					value = new LiveRoomData();
					num = ((!MemoryPackSerializer.release) ? 74 : 82);
					break;
				case 71:
					if ((12) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0aa9;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LiveRoomData)), ((b2)), ((b)));
					return;
				case 73:
					num2 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_11a0;
				case 75:
					image2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (12))
					{
						num = 89;
						break;
					}
					goto IL_0f5b;
				case 66:
					value.Image = image5;
					goto IL_0dff;
				case 82:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 99;
						break;
					}
					goto IL_0e53;
				case 18:
					if (10 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0ce8;
				case 96:
					value = null;
					return;
				case 34:
					image3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 75;
						break;
					}
					goto IL_0f5b;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					if (b != 7)
					{
						num = 97;
						break;
					}
					goto IL_0f5b;
				case 53:
					if (11 <= b)
					{
						num = 6;
						break;
					}
					goto IL_103a;
				case 84:
					image3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 33;
						break;
					}
					goto IL_0f5b;
				case 74:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_0808;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					if (b != 2)
					{
						num = 65;
						break;
					}
					goto IL_0f5b;
				case 87:
					if (6 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0dff;
				case 81:
					value.videoUrl = text;
					goto IL_05ab;
				case 52:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0fea;
				case 33:
					image2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (12))
					{
						num = 37;
						break;
					}
					goto IL_0f5b;
				case 59:
					{
						value.Image1 = image;
						goto IL_088f;
					}
					IL_0fea:
					num = 14;
					break;
					IL_0423:
					num = 4;
					break;
					IL_111e:
					num = 16;
					break;
					IL_01f5:
					num = 93;
					break;
					IL_0a83:
					num = 17;
					break;
					IL_0dff:
					num = 13;
					break;
					IL_0f5b:
					num = 1;
					break;
					IL_0aa9:
					num = 79;
					break;
					IL_08dc:
					num = 87;
					break;
					IL_0e53:
					num = 61;
					break;
					IL_11a0:
					num3 = num2;
					num = 76;
					break;
					IL_0b1c:
					num = 52;
					break;
					IL_070d:
					num = 9;
					break;
					IL_0b34:
					num = 39;
					break;
					IL_0814:
					num = 83;
					break;
					IL_0ef2:
					num = 48;
					break;
					IL_0808:
					num = 11;
					break;
					IL_029b:
					num = 3;
					break;
					IL_088f:
					num = 53;
					break;
					IL_0e22:
					num = 60;
					break;
					IL_0ce8:
					num = 30;
					break;
					IL_0fc2:
					num = 95;
					break;
					IL_0d29:
					num = 69;
					break;
					IL_0ff6:
					num = 54;
					break;
					IL_103a:
					num = 71;
					break;
					IL_0b28:
					num = 0;
					break;
					IL_0ece:
					num = 90;
					break;
					IL_0bc4:
					num = 64;
					break;
					IL_0211:
					num = 18;
					break;
					IL_0702:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 55);
						break;
					}
					goto IL_0f5b;
					IL_05ab:
					num = 38;
					break;
				}
			}
		}
	}
}
