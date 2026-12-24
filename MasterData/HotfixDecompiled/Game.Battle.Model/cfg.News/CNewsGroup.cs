namespace cfg.News
{
	[Serializable]
	[Name("", 0)]
	public sealed class CNewsGroup : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("NewsList")]
		[LubanName("NewsList")]
		private List<int> __NewsList;

		public const int __ID__ = 158489668;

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

		public List<int> NewsList
		{
			get
			{
				return __NewsList;
			}
			set
			{
				__NewsList = value;
			}
		}

		public CNewsGroup(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CNewsGroup)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CNewsGroup)(this)).NewsList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CNewsGroup)(this)).NewsList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CNewsGroup)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CNewsGroup)(this)).NewsList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CNewsGroup)(this)).NewsList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public static CNewsGroup DeserializeCNewsGroup(ByteBuf _buf)
		{
			return new CNewsGroup(_buf);
		}

		public override int GetTypeId()
		{
			return 158489668;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CNewsGroup)(this)).ID.ToString();
			array[2] = ",NewsList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CNewsGroup)(this)).NewsList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
