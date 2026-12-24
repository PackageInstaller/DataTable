namespace cfg.RedDot
{
	[Serializable]
	[Name("红点", 0)]
	public sealed class CRedDot : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private ERedDot __id;

		[fsSerializeAs("path")]
		[LubanName("path")]
		private string __path;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("Style")]
		[LubanName("Style")]
		private ERedDotStyle __Style;

		public const int __ID__ = 807227461;

		public ERedDot Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Path
		{
			get
			{
				return __path;
			}
			set
			{
				__path = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public ERedDotStyle Style
		{
			get
			{
				return __Style;
			}
			set
			{
				__Style = value;
			}
		}

		public CRedDot(ByteBuf _buf)
		{
			((cfg.RedDot.CRedDot)(this)).Id = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
			((cfg.RedDot.CRedDot)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.RedDot.CRedDot)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((cfg.RedDot.CRedDot)(this)).Style = (cfg.RedDot.ERedDotStyle)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.RedDot.CRedDot)(this)).Id = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
			((cfg.RedDot.CRedDot)(this)).Path = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.RedDot.CRedDot)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((cfg.RedDot.CRedDot)(this)).Style = (cfg.RedDot.ERedDotStyle)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CRedDot DeserializeCRedDot(ByteBuf _buf)
		{
			return new CRedDot(_buf);
		}

		public override int GetTypeId()
		{
			return 807227461;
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
			array[0] = "{ Id:";
			array[1] = ((cfg.RedDot.CRedDot)(this)).Id.ToString();
			array[2] = ",Path:";
			array[3] = ((cfg.RedDot.CRedDot)(this)).Path;
			array[4] = ",Priority:";
			array[5] = ((cfg.RedDot.CRedDot)(this)).Priority.ToString();
			array[6] = ",Style:";
			array[7] = ((cfg.RedDot.CRedDot)(this)).Style.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
