namespace cfg.Phone
{
	[Serializable]
	[Name("表情包", 0)]
	public sealed class Emoji : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Atlas")]
		[LubanName("Atlas")]
		private string __Atlas;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("AnimName")]
		[LubanName("AnimName")]
		private string __AnimName;

		public const int __ID__ = -485550202;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public string Atlas
		{
			get
			{
				return __Atlas;
			}
			set
			{
				__Atlas = value;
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

		public string AnimName
		{
			get
			{
				return __AnimName;
			}
			set
			{
				__AnimName = value;
			}
		}

		public Emoji(ByteBuf _buf)
		{
			((Emoji)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((Emoji)(this)).Atlas = (string)(((ByteBuf)(_buf)).ReadString());
			((Emoji)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((Emoji)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Emoji)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((Emoji)(this)).Atlas = (string)(((ByteBuf)(_buf)).ReadString());
			((Emoji)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((Emoji)(this)).AnimName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Emoji DeserializeEmoji(ByteBuf _buf)
		{
			return new Emoji(_buf);
		}

		public override int GetTypeId()
		{
			return -485550202;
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
			array[0] = "{ ID:";
			array[1] = ((Emoji)(this)).ID.ToString();
			array[2] = ",Atlas:";
			array[3] = ((Emoji)(this)).Atlas;
			array[4] = ",Name:";
			array[5] = ((Emoji)(this)).Name;
			array[6] = ",AnimName:";
			array[7] = ((Emoji)(this)).AnimName;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((Emoji)(this)).Name.ToString();
		}
	}
}
