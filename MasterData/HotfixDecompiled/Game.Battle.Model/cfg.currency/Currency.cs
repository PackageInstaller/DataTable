namespace cfg.currency
{
	[Serializable]
	[Name("资产", 0)]
	public sealed class Currency : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		public const int __ID__ = 527751534;

		public int Id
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

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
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

		public Currency(ByteBuf _buf)
		{
			((Currency)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Currency)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((Currency)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Currency)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((Currency)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((Currency)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Currency DeserializeCurrency(ByteBuf _buf)
		{
			return new Currency(_buf);
		}

		public override int GetTypeId()
		{
			return 527751534;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Currency)(this)).Id.ToString();
			array[2] = ",Icon:";
			array[3] = ((Currency)(this)).Icon;
			array[4] = ",Name:";
			array[5] = ((Currency)(this)).Name;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((Currency)(this)).Name.ToString();
		}
	}
}
