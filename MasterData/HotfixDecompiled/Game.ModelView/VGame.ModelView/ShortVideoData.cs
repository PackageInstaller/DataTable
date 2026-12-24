namespace VGame.ModelView
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ShortVideoData : IMemoryPackable<ShortVideoData>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ShortVideoDataFormatter : MemoryPackFormatter<ShortVideoData>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShortVideoData value)
			{
				ShortVideoData.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShortVideoData value)
			{
				ShortVideoData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Name")]
		[Game.Base.UniScript.CanvasCore.Design.Name("主播名字", 0)]
		[MemoryPackOrder(-4)]
		public string Name;

		[fsSerializeAs("FansNum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("粉丝数", 0)]
		[MemoryPackOrder(-3)]
		public int FansNum;

		[fsSerializeAs("soundID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("音频ID", 0)]
		[MemoryPackOrder(-1)]
		public int soundID;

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

		[fsSerializeAs("Desc")]
		[Game.Base.UniScript.CanvasCore.Design.Name("描述", 0)]
		[MemoryPackOrder(4)]
		public string Desc;

		[fsSerializeAs("ViewCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("播放量", 0)]
		[MemoryPackOrder(5)]
		public int ViewCount;

		[fsSerializeAs("Tag")]
		[Game.Base.UniScript.CanvasCore.Design.Name("推广标签", 0)]
		[MemoryPackOrder(6)]
		public bool Tag;

		[fsSerializeAs("LikeCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("点赞数", 0)]
		[MemoryPackOrder(7)]
		public int LikeCount;

		[fsSerializeAs("CoinCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("投币数", 0)]
		[MemoryPackOrder(8)]
		public int CoinCount;

		[fsSerializeAs("CollectCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("收藏数", 0)]
		[MemoryPackOrder(9)]
		public int CollectCount;

		[fsSerializeAs("BulletID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("弹幕ID", 0)]
		[MemoryPackOrder(10)]
		public int BulletID;

		static ShortVideoData()
		{
			ShortVideoData.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1000_default;
			__obf_state_1000_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VideoSource>)(new UnmanagedFormatter<VideoSource>()));
				return;
			__obf_state_1000_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ShortVideoData[]>())
				{
					goto __obf_state_1000_1;
				}
				goto IL_00ac;
			__obf_state_1000_5:
				if (!MemoryPackFormatterProvider.IsRegistered<VideoSource>())
				{
					goto __obf_state_1000_3;
				}
				return;
			__obf_state_1000_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ShortVideoData>())
				{
					goto __obf_state_1000_4;
				}
				goto IL_00a1;
			__obf_state_1000_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShortVideoData[]>)(new ArrayFormatter<ShortVideoData>()));
				goto IL_00ac;
			__obf_state_1000_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShortVideoData>)(new ShortVideoDataFormatter()));
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_1000_2;
			IL_00ac:
				goto __obf_state_1000_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShortVideoData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (14) : (14));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.Name);
			writer.WriteUnmanaged(in value.FansNum, in value.soundID, in value.videoSource);
			writer.WriteString(value.Video);
			writer.WriteString(value.videoUrl);
			writer.WriteString(value.Image);
			writer.WriteString(value.Desc);
			writer.WriteUnmanaged(in value.ViewCount, in value.Tag, in value.LikeCount, in value.CoinCount, in value.CollectCount, in value.BulletID);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShortVideoData? value)
		{
			int num = 71;
			byte b = default;
			int num2 = default;
			int fansNum = default;
			VideoSource videoSource = default;
			int viewCount = default;
			bool tag = default;
			int likeCount = default;
			int coinCount = default;
			int collectCount = default;
			int bulletID = default;
			byte b2 = default;
			int num4 = default;
			string name = default;
			string video = default;
			string text = default;
			string image = default;
			string desc = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 64;
						break;
					}
					goto IL_0db2;
				case 65:
					value.soundID = num2;
					goto IL_110c;
				case 90:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, VideoSource>(out *(int*)((UIntPtr)(&fansNum)), out *(int*)((UIntPtr)(&num2)), out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					desc = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, int, int, int>(out *(int*)((UIntPtr)(&viewCount)), out *(bool*)((UIntPtr)(&tag)), out *(int*)((UIntPtr)(&likeCount)), out *(int*)((UIntPtr)(&coinCount)), out *(int*)((UIntPtr)(&collectCount)), out *(int*)((UIntPtr)(&bulletID)));
					goto IL_0ba0;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					if (b != 9)
					{
						num = 26;
						break;
					}
					goto IL_0db2;
				case 68:
					value = null;
					return;
				case 46:
					value.Tag = tag;
					goto IL_0e50;
				case 31:
					value.ViewCount = viewCount;
					goto IL_0486;
				case 6:
					value.Desc = desc;
					goto IL_03b5;
				case 44:
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0db2;
				case 38:
					value.Name = name;
					goto IL_01af;
				case 61:
					value.CollectCount = collectCount;
					goto IL_0387;
				case 36:
					value.FansNum = fansNum;
					goto IL_02c7;
				case 13:
					if (11 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0567;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0db2;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&likeCount)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 70;
						break;
					}
					goto IL_0db2;
				case 84:
					value.LikeCount = likeCount;
					goto IL_0567;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					if (b != 14)
					{
					}
					goto IL_0db2;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					if (b != 2)
					{
						num = 98;
						break;
					}
					goto IL_0db2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tag)));
					if (b != 10)
					{
						num = 82;
						break;
					}
					goto IL_0db2;
				case 39:
					value.CollectCount = collectCount;
					goto IL_04f0;
				case 49:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 97;
						break;
					}
					goto IL_0db2;
				case 47:
					value.Video = video;
					goto IL_07a0;
				case 16:
					b2 = (byte)num4;
					num = ((b == b2) ? 34 : 91);
					break;
				case 69:
					if (5 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0363;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&coinCount)));
					if (b != (12))
					{
						num = 20;
						break;
					}
					goto IL_0db2;
				case 80:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_01bb;
				case 27:
					value.CoinCount = coinCount;
					goto IL_0c80;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0db2;
				case 74:
					value.BulletID = bulletID;
					return;
				case 81:
					name = null;
					fansNum = 0;
					num2 = 0;
					videoSource = (VideoSource)(0);
					video = null;
					text = null;
					image = null;
					desc = null;
					viewCount = 0;
					tag = (byte)(0) != 0;
					likeCount = 0;
					coinCount = ExprUtility.Multiply((-1691519837), (0));
					collectCount = 0;
					bulletID = 0;
					goto IL_1156;
				case 43:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_07a0;
				case 42:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 99;
						break;
					}
					goto IL_0d23;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&collectCount)));
					if (b != 13)
					{
						num = 21;
						break;
					}
					goto IL_0db2;
				case 0:
					if (value != null)
					{
						goto IL_0aec;
					}
					goto IL_0ba0;
				case 91:
					num = ((b > b2) ? 37 : 1);
					break;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&coinCount)));
					if (b != (12))
					{
						num = 25;
						break;
					}
					goto IL_0db2;
				case 89:
					value.Video = video;
					goto IL_0363;
				case 54:
					if (13 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04f0;
				case 76:
					num3 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1161;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 4)
					{
						num = 51;
						break;
					}
					goto IL_0db2;
				case 34:
					num = ((value == null) ? 90 : 32);
					break;
				case 83:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_10bf;
				case 18:
					value.videoSource = videoSource;
					goto IL_058b;
				case 51:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 66;
						break;
					}
					goto IL_0db2;
				case 8:
					value.Name = name;
					goto IL_01bb;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0db2;
				case 28:
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 94;
						break;
					}
					goto IL_0db2;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					if (b != 9)
					{
						num = 30;
						break;
					}
					goto IL_0db2;
				case 19:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02c7;
				case 32:
					name = value.Name;
					fansNum = value.FansNum;
					num2 = value.soundID;
					videoSource = value.videoSource;
					video = value.Video;
					text = value.videoUrl;
					image = value.Image;
					desc = value.Desc;
					viewCount = value.ViewCount;
					tag = value.Tag;
					likeCount = value.LikeCount;
					coinCount = value.CoinCount;
					collectCount = value.CollectCount;
					bulletID = value.BulletID;
					name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&fansNum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					desc = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&viewCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&likeCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&coinCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&collectCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					goto IL_0aec;
				case 3:
					if (14 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<VideoSource>(out *(VideoSource*)((UIntPtr)(&videoSource)));
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0db2;
				case 48:
					value.Image = image;
					goto IL_0681;
				case 7:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_058b;
				case 85:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_07f4;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&likeCount)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 12;
						break;
					}
					goto IL_0db2;
				case 29:
					value.BulletID = bulletID;
					return;
				case 79:
					value.LikeCount = likeCount;
					goto IL_0bac;
				case 60:
					desc = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_0db2;
				case 64:
					image = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 78;
						break;
					}
					goto IL_0db2;
				case 57:
					value.videoUrl = text;
					goto IL_07f4;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&collectCount)));
					if (b != 13)
					{
						num = 63;
						break;
					}
					goto IL_0db2;
				case 35:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					goto IL_03b5;
				case 87:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_01af;
				case 73:
					value.Image = image;
					goto IL_0b94;
				case 99:
					value.CoinCount = coinCount;
					goto IL_0d23;
				case 67:
					if (13 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0387;
				case 86:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07b8;
				case 22:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0899;
				case 1:
					num = ((value == null) ? 81 : 92);
					break;
				case 93:
					if (10 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0e50;
				case 41:
					if (10 <= b)
					{
						num = 58;
						break;
					}
					goto IL_01a3;
				case 58:
					value.Tag = tag;
					goto IL_01a3;
				case 50:
					value.videoSource = videoSource;
					goto IL_10bf;
				case 62:
					if (11 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0bac;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ShortVideoData)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 76 : 5);
					}
					else
					{
						num = 68;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0db2;
				case 88:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0681;
				case 96:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0c2c;
				case 59:
					if (6 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0bdc;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tag)));
					if (b != 10)
					{
						num = 9;
						break;
					}
					goto IL_0db2;
				case 4:
					if (9 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0ccd;
				case 14:
					value = new ShortVideoData();
					num = (MemoryPackSerializer.release ? 87 : 80);
					break;
				case 55:
					video = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0db2;
				case 24:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0486;
				case 5:
					num3 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1161;
				case 78:
					desc = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_0db2;
				case 10:
					if (14 <= b)
					{
						num = 74;
						break;
					}
					return;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&bulletID)));
					_ = 14;
					goto IL_0db2;
				case 72:
					value.videoUrl = text;
					goto IL_0bdc;
				case 77:
					if (3 <= b)
					{
						num = 65;
						break;
					}
					goto IL_110c;
				case 11:
					value.soundID = num2;
					goto IL_07b8;
				case 95:
					value.Name = name;
					value.FansNum = fansNum;
					value.soundID = num2;
					value.videoSource = videoSource;
					value.Video = video;
					value.videoUrl = text;
					value.Image = image;
					value.Desc = desc;
					value.ViewCount = viewCount;
					value.Tag = tag;
					value.LikeCount = likeCount;
					value.CoinCount = coinCount;
					value.CollectCount = collectCount;
					value.BulletID = bulletID;
					return;
				case 92:
					name = value.Name;
					fansNum = value.FansNum;
					num2 = value.soundID;
					videoSource = value.videoSource;
					video = value.Video;
					text = value.videoUrl;
					image = value.Image;
					desc = value.Desc;
					viewCount = value.ViewCount;
					tag = value.Tag;
					likeCount = value.LikeCount;
					coinCount = value.CoinCount;
					collectCount = value.CollectCount;
					bulletID = value.BulletID;
					goto IL_1156;
				case 2:
					if (7 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0b94;
				case 75:
					if ((12) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0c80;
				case 52:
					value.ViewCount = viewCount;
					goto IL_0ccd;
				case 33:
					value.FansNum = fansNum;
					goto IL_0899;
				case 23:
					{
						value.Desc = desc;
						goto IL_0c2c;
					}
					IL_0387:
					num = 3;
					break;
					IL_0d23:
					num = 54;
					break;
					IL_01af:
					num = 22;
					break;
					IL_1156:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 28);
						break;
					}
					goto IL_0db2;
					IL_0ccd:
					num = 41;
					break;
					IL_0bdc:
					num = 88;
					break;
					IL_0c2c:
					num = 24;
					break;
					IL_03b5:
					num = 4;
					break;
					IL_0c80:
					num = 67;
					break;
					IL_01bb:
					num = 19;
					break;
					IL_01a3:
					num = 62;
					break;
					IL_0486:
					num = 93;
					break;
					IL_0363:
					num = 59;
					break;
					IL_0899:
					num = 77;
					break;
					IL_07b8:
					num = 7;
					break;
					IL_0e50:
					num = 13;
					break;
					IL_0b94:
					num = 35;
					break;
					IL_07a0:
					num = 85;
					break;
					IL_0bac:
					num = 75;
					break;
					IL_04f0:
					num = 10;
					break;
					IL_07f4:
					num = 2;
					break;
					IL_0681:
					num = 96;
					break;
					IL_0db2:
					num = 0;
					break;
					IL_0ba0:
					num = 14;
					break;
					IL_058b:
					num = 69;
					break;
					IL_10bf:
					num = 43;
					break;
					IL_110c:
					num = 83;
					break;
					IL_1161:
					num4 = num3;
					num = 16;
					break;
					IL_0567:
					num = 42;
					break;
					IL_02c7:
					num = 86;
					break;
					IL_0aec:
					num = 95;
					break;
				}
			}
		}
	}
}
