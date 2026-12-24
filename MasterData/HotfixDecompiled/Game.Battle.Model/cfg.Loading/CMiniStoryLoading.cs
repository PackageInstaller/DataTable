namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMiniStoryLoading : BeanBase
	{
		[fsSerializeAs("LoadingID")]
		[LubanName("LoadingID")]
		private int __LoadingID;

		[fsSerializeAs("PreLoadingId")]
		[LubanName("PreLoadingId")]
		private int __PreLoadingId;

		[fsSerializeAs("CurLoadingId")]
		[LubanName("CurLoadingId")]
		private int __CurLoadingId;

		[fsSerializeAs("UIPath")]
		[LubanName("UIPath")]
		private string __UIPath;

		public const int __ID__ = 448203407;

		public int LoadingID
		{
			get
			{
				return __LoadingID;
			}
			set
			{
				__LoadingID = value;
			}
		}

		public int PreLoadingId
		{
			get
			{
				return __PreLoadingId;
			}
			set
			{
				__PreLoadingId = value;
			}
		}

		public int CurLoadingId
		{
			get
			{
				return __CurLoadingId;
			}
			set
			{
				__CurLoadingId = value;
			}
		}

		public string UIPath
		{
			get
			{
				return __UIPath;
			}
			set
			{
				__UIPath = value;
			}
		}

		public CMiniStoryLoading(ByteBuf _buf)
		{
			((CMiniStoryLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).PreLoadingId = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).CurLoadingId = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CMiniStoryLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).PreLoadingId = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).CurLoadingId = (((ByteBuf)(_buf)).ReadInt());
			((CMiniStoryLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CMiniStoryLoading DeserializeCMiniStoryLoading(ByteBuf _buf)
		{
			return new CMiniStoryLoading(_buf);
		}

		public override int GetTypeId()
		{
			return 448203407;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ LoadingID:";
			array[1] = ((CMiniStoryLoading)(this)).LoadingID.ToString();
			array[2] = ",PreLoadingId:";
			array[3] = ((CMiniStoryLoading)(this)).PreLoadingId.ToString();
			array[4] = ",CurLoadingId:";
			array[5] = ((CMiniStoryLoading)(this)).CurLoadingId.ToString();
			array[6] = ",UIPath:";
			array[7] = ((CMiniStoryLoading)(this)).UIPath;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
