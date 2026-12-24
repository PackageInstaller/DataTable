namespace cfg.tag
{
	[Serializable]
	[Name("", 0)]
	public sealed class Tag : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private ETagId __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("logic")]
		[LubanName("logic")]
		private string __logic;

		public const int __ID__ = -1550150874;

		public ETagId Id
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

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Logic
		{
			get
			{
				return __logic;
			}
			set
			{
				__logic = value;
			}
		}

		public Tag(ByteBuf _buf)
		{
			((Tag)(this)).Id = (cfg.tag.ETagId)(((ByteBuf)(_buf)).ReadInt());
			((Tag)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((Tag)(this)).Logic = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Tag)(this)).Id = (cfg.tag.ETagId)(((ByteBuf)(_buf)).ReadInt());
			((Tag)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((Tag)(this)).Logic = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Tag DeserializeTag(ByteBuf _buf)
		{
			return new Tag(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1276008231), (275463167));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Tag)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((Tag)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Logic:";
			array[5] = ((Tag)(this)).Logic;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((Tag)(this)).Name.ToString();
		}
	}
}
