namespace cfg.Achievement
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAchievementCategory : BeanBase
	{
		[fsSerializeAs("ShowType")]
		[LubanName("ShowType")]
		private EShowType __ShowType;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("RedDotKey")]
		[LubanName("RedDotKey")]
		private cfg.RedDot.ERedDot __RedDotKey;

		[fsSerializeAs("Order")]
		[LubanName("Order")]
		private int __Order;

		public const int __ID__ = -620877431;

		public EShowType ShowType
		{
			get
			{
				return __ShowType;
			}
			set
			{
				__ShowType = value;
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

		public cfg.RedDot.ERedDot RedDotKey
		{
			get
			{
				return __RedDotKey;
			}
			set
			{
				__RedDotKey = value;
			}
		}

		public int Order
		{
			get
			{
				return __Order;
			}
			set
			{
				__Order = value;
			}
		}

		public CAchievementCategory(ByteBuf _buf)
		{
			((CAchievementCategory)(this)).ShowType = (cfg.Achievement.EShowType)(((ByteBuf)(_buf)).ReadInt());
			((CAchievementCategory)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CAchievementCategory)(this)).RedDotKey = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
			((CAchievementCategory)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAchievementCategory)(this)).ShowType = (cfg.Achievement.EShowType)(((ByteBuf)(_buf)).ReadInt());
			((CAchievementCategory)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CAchievementCategory)(this)).RedDotKey = (cfg.RedDot.ERedDot)(((ByteBuf)(_buf)).ReadInt());
			((CAchievementCategory)(this)).Order = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAchievementCategory DeserializeCAchievementCategory(ByteBuf _buf)
		{
			return new CAchievementCategory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1216580914), (-1837458345));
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
			array[0] = "{ ShowType:";
			array[1] = ((CAchievementCategory)(this)).ShowType.ToString();
			array[2] = ",Name:";
			array[3] = ((CAchievementCategory)(this)).Name;
			array[4] = ",RedDotKey:";
			array[5] = ((CAchievementCategory)(this)).RedDotKey.ToString();
			array[6] = ",Order:";
			array[7] = ((CAchievementCategory)(this)).Order.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAchievementCategory)(this)).Name.ToString();
		}
	}
}
