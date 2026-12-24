namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSceneLoading : BeanBase
	{
		[fsSerializeAs("LoadingID")]
		[LubanName("LoadingID")]
		private int __LoadingID;

		[fsSerializeAs("PreGameSceneID")]
		[LubanName("PreGameSceneID")]
		private int __PreGameSceneID;

		[fsSerializeAs("NextGameSceneID")]
		[LubanName("NextGameSceneID")]
		private int __NextGameSceneID;

		[fsSerializeAs("PrevDungeonID")]
		[LubanName("PrevDungeonID")]
		private int __PrevDungeonID;

		[fsSerializeAs("NextDungeonID")]
		[LubanName("NextDungeonID")]
		private int __NextDungeonID;

		[fsSerializeAs("UIPath")]
		[LubanName("UIPath")]
		private string __UIPath;

		public const int __ID__ = -1418623583;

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

		public int PreGameSceneID
		{
			get
			{
				return __PreGameSceneID;
			}
			set
			{
				__PreGameSceneID = value;
			}
		}

		public int NextGameSceneID
		{
			get
			{
				return __NextGameSceneID;
			}
			set
			{
				__NextGameSceneID = value;
			}
		}

		public int PrevDungeonID
		{
			get
			{
				return __PrevDungeonID;
			}
			set
			{
				__PrevDungeonID = value;
			}
		}

		public int NextDungeonID
		{
			get
			{
				return __NextDungeonID;
			}
			set
			{
				__NextDungeonID = value;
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

		public CSceneLoading(ByteBuf _buf)
		{
			((CSceneLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).PreGameSceneID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).NextGameSceneID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).PrevDungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).NextDungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSceneLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).PreGameSceneID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).NextGameSceneID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).PrevDungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).NextDungeonID = (((ByteBuf)(_buf)).ReadInt());
			((CSceneLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CSceneLoading DeserializeCSceneLoading(ByteBuf _buf)
		{
			return new CSceneLoading(_buf);
		}

		public override int GetTypeId()
		{
			return -1418623583;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ LoadingID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CSceneLoading)(this)).LoadingID.ToString();
			array[2] = ",PreGameSceneID:";
			array[3] = ((CSceneLoading)(this)).PreGameSceneID.ToString();
			array[4] = ",NextGameSceneID:";
			array[5] = ((CSceneLoading)(this)).NextGameSceneID.ToString();
			array[6] = ",PrevDungeonID:";
			array[7] = ((CSceneLoading)(this)).PrevDungeonID.ToString();
			array[8] = ",NextDungeonID:";
			array[9] = ((CSceneLoading)(this)).NextDungeonID.ToString();
			array[10] = ",UIPath:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CSceneLoading)(this)).UIPath;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
