namespace cfg.MyIdol
{
	[Serializable]
	[Name("主播视频信息", 0)]
	public sealed class StreamVideoInfo : BeanBase
	{
		[fsSerializeAs("VideoPath")]
		[LubanName("VideoPath")]
		private string __VideoPath;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		public const int __ID__ = -2009514433;

		public string VideoPath
		{
			get
			{
				return __VideoPath;
			}
			set
			{
				__VideoPath = value;
			}
		}

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public Text DescriptionTextID_Ref { get; private set; }

		public StreamVideoInfo(ByteBuf _buf)
		{
			((StreamVideoInfo)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
			((StreamVideoInfo)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((StreamVideoInfo)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
			((StreamVideoInfo)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StreamVideoInfo DeserializeStreamVideoInfo(ByteBuf _buf)
		{
			return new StreamVideoInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -2009514433;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((StreamVideoInfo)(this)).DescriptionTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((StreamVideoInfo)(this)).DescriptionTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ VideoPath:";
			array[1] = ((StreamVideoInfo)(this)).VideoPath;
			array[2] = ",DescriptionTextID:";
			array[3] = ((StreamVideoInfo)(this)).DescriptionTextID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((StreamVideoInfo)(this)).DescriptionTextID.ToString();
		}
	}
}
