namespace cfg.ServerConfig
{
	[Serializable]
	public sealed class ZoneInfo : BeanBase
	{
		[fsSerializeAs("ZoneID")]
		[LubanName("ZoneID")]
		private int __ZoneID;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Status")]
		[LubanName("Status")]
		private int __Status;

		[fsSerializeAs("RecommendType")]
		[LubanName("RecommendType")]
		private int __RecommendType;

		[fsSerializeAs("ShowTips")]
		[LubanName("ShowTips")]
		private int __ShowTips;

		public const int __ID__ = 641641955;

		public int ZoneID
		{
			get
			{
				return __ZoneID;
			}
			set
			{
				__ZoneID = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public int Status
		{
			get
			{
				return __Status;
			}
			set
			{
				__Status = value;
			}
		}

		public int RecommendType
		{
			get
			{
				return __RecommendType;
			}
			set
			{
				__RecommendType = value;
			}
		}

		public int ShowTips
		{
			get
			{
				return __ShowTips;
			}
			set
			{
				__ShowTips = value;
			}
		}

		public ZoneInfo(ByteBuf _buf)
		{
			((ZoneInfo)(this)).ZoneID = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((ZoneInfo)(this)).Status = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).RecommendType = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).ShowTips = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((ZoneInfo)(this)).ZoneID = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((ZoneInfo)(this)).Status = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).RecommendType = (((ByteBuf)(_buf)).ReadInt());
			((ZoneInfo)(this)).ShowTips = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ZoneInfo DeserializeZoneInfo(ByteBuf _buf)
		{
			return new ZoneInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 641641955;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ ZoneID:";
			array[1] = ((ZoneInfo)(this)).ZoneID.ToString();
			array[2] = ",Name:";
			array[3] = ((ZoneInfo)(this)).Name;
			array[4] = ",Status:";
			array[5] = ((ZoneInfo)(this)).Status.ToString();
			array[6] = ",RecommendType:";
			array[7] = ((ZoneInfo)(this)).RecommendType.ToString();
			array[8] = ",ShowTips:";
			array[9] = ((ZoneInfo)(this)).ShowTips.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((ZoneInfo)(this)).Name.ToString();
		}
	}
}
