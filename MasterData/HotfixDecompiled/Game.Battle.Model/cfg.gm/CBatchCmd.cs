namespace cfg.gm
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBatchCmd : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("cmds")]
		[LubanName("cmds")]
		private List<string> __cmds;

		[fsSerializeAs("names")]
		[LubanName("names")]
		private List<string> __names;

		public const int __ID__ = -808150533;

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

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public List<string> Cmds
		{
			get
			{
				return __cmds;
			}
			set
			{
				__cmds = value;
			}
		}

		public List<string> Names
		{
			get
			{
				return __names;
			}
			set
			{
				__names = value;
			}
		}

		public CBatchCmd(ByteBuf _buf)
		{
			int num = 2;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CBatchCmd)(this)).Cmds.Add(item);
					num4 += 1;
					goto IL_0098;
				}
				case 0:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CBatchCmd)(this)).Names.Add(item2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0055;
				}
				default:
					base..ctor();
					((CBatchCmd)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBatchCmd)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBatchCmd)(this)).Cmds = (List<string>)(new List<string>(num5));
					num4 = 0;
					goto IL_0098;
				case 3:
					num = ((num4 < num5) ? 4 : 1);
					break;
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBatchCmd)(this)).Names = (List<string>)(new List<string>(num3));
					num2 = 0;
					goto IL_0055;
				case 5:
					{
						if (num2 < num3)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_0055:
					num = 5;
					break;
					IL_0098:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num4 >= num5) ? 0 : 5);
					continue;
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CBatchCmd)(this)).Names.Add(item2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_003b;
				}
				default:
					((CBatchCmd)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CBatchCmd)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBatchCmd)(this)).Cmds = (List<string>)(new List<string>(num5));
					num4 = 0;
					break;
				case 5:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CBatchCmd)(this)).Cmds.Add(item);
					num4 += 1;
					break;
				}
				case 0:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CBatchCmd)(this)).Names = (List<string>)(new List<string>(num2));
						num3 = 0;
						goto IL_003b;
					}
					IL_003b:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public static CBatchCmd DeserializeCBatchCmd(ByteBuf _buf)
		{
			return new CBatchCmd(_buf);
		}

		public override int GetTypeId()
		{
			return -808150533;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CBatchCmd)(this)).Id.ToString();
			array[2] = ",Desc:";
			array[3] = ((CBatchCmd)(this)).Desc;
			array[4] = ",Cmds:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CBatchCmd)(this)).Cmds));
			array[6] = ",Names:";
			array[7] = StringUtil.CollectionToString((IEnumerable<string>)(((CBatchCmd)(this)).Names));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBatchCmd)(this)).Desc.ToString();
		}
	}
}
