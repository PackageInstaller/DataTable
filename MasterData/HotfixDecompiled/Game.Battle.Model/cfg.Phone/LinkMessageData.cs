namespace cfg.Phone
{
	[Serializable]
	[Name("链接类型", 0)]
	public sealed class LinkMessageData : MessageDataBase
	{
		[fsSerializeAs("LinkImagePath")]
		[LubanName("LinkImagePath")]
		private string __LinkImagePath;

		[fsSerializeAs("TitleId")]
		[LubanName("TitleId")]
		private int __TitleId;

		[fsSerializeAs("ContentId")]
		[LubanName("ContentId")]
		private int __ContentId;

		[fsSerializeAs("ShareSourceID")]
		[LubanName("ShareSourceID")]
		private int __ShareSourceID;

		[fsSerializeAs("ShareSourceImagePath")]
		[LubanName("ShareSourceImagePath")]
		private string __ShareSourceImagePath;

		[fsSerializeAs("LinkPreviewImg")]
		[LubanName("LinkPreviewImg")]
		private string __LinkPreviewImg;

		[fsSerializeAs("LinkLoadTime")]
		[LubanName("LinkLoadTime")]
		private int __LinkLoadTime;

		public const int __ID__ = 1012246327;

		public string LinkImagePath
		{
			get
			{
				return __LinkImagePath;
			}
			set
			{
				__LinkImagePath = value;
			}
		}

		public int TitleId
		{
			get
			{
				return __TitleId;
			}
			set
			{
				__TitleId = value;
			}
		}

		public int ContentId
		{
			get
			{
				return __ContentId;
			}
			set
			{
				__ContentId = value;
			}
		}

		public int ShareSourceID
		{
			get
			{
				return __ShareSourceID;
			}
			set
			{
				__ShareSourceID = value;
			}
		}

		public string ShareSourceImagePath
		{
			get
			{
				return __ShareSourceImagePath;
			}
			set
			{
				__ShareSourceImagePath = value;
			}
		}

		public string LinkPreviewImg
		{
			get
			{
				return __LinkPreviewImg;
			}
			set
			{
				__LinkPreviewImg = value;
			}
		}

		public int LinkLoadTime
		{
			get
			{
				return __LinkLoadTime;
			}
			set
			{
				__LinkLoadTime = value;
			}
		}

		public LinkMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((LinkMessageData)(this)).LinkImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).TitleId = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ContentId = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ShareSourceID = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ShareSourceImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).LinkPreviewImg = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).LinkLoadTime = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((LinkMessageData)(this)).LinkImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).TitleId = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ContentId = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ShareSourceID = (((ByteBuf)(_buf)).ReadInt());
			((LinkMessageData)(this)).ShareSourceImagePath = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).LinkPreviewImg = (string)(((ByteBuf)(_buf)).ReadString());
			((LinkMessageData)(this)).LinkLoadTime = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LinkMessageData DeserializeLinkMessageData(ByteBuf _buf)
		{
			return new LinkMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 1012246327;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((MessageDataBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((MessageDataBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ LinkImagePath:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((LinkMessageData)(this)).LinkImagePath;
			array[2] = ",TitleId:";
			array[3] = ((LinkMessageData)(this)).TitleId.ToString();
			array[4] = ",ContentId:";
			array[5] = ((LinkMessageData)(this)).ContentId.ToString();
			array[6] = ",ShareSourceID:";
			array[7] = ((LinkMessageData)(this)).ShareSourceID.ToString();
			array[8] = ",ShareSourceImagePath:";
			array[9] = ((LinkMessageData)(this)).ShareSourceImagePath;
			array[10] = ",LinkPreviewImg:";
			array[11] = ((LinkMessageData)(this)).LinkPreviewImg;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",LinkLoadTime:";
			array[13] = ((LinkMessageData)(this)).LinkLoadTime.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
