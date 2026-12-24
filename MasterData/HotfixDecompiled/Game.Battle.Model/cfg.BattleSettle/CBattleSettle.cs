namespace cfg.BattleSettle
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBattleSettle : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("AnimList")]
		[LubanName("AnimList")]
		private List<string> __AnimList;

		[fsSerializeAs("HidePartList")]
		[LubanName("HidePartList")]
		private List<string> __HidePartList;

		[fsSerializeAs("WinCreateYoffset")]
		[LubanName("WinCreateYoffset")]
		private float __WinCreateYoffset;

		[fsSerializeAs("FailCreateYoffset")]
		[LubanName("FailCreateYoffset")]
		private float __FailCreateYoffset;

		public const int __ID__ = 541339035;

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

		public List<string> AnimList
		{
			get
			{
				return __AnimList;
			}
			set
			{
				__AnimList = value;
			}
		}

		public List<string> HidePartList
		{
			get
			{
				return __HidePartList;
			}
			set
			{
				__HidePartList = value;
			}
		}

		public float WinCreateYoffset
		{
			get
			{
				return __WinCreateYoffset;
			}
			set
			{
				__WinCreateYoffset = value;
			}
		}

		public float FailCreateYoffset
		{
			get
			{
				return __FailCreateYoffset;
			}
			set
			{
				__FailCreateYoffset = value;
			}
		}

		public CBattleSettle(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CBattleSettle)(this)).AnimList.Add(item2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ba;
				}
				case 0:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleSettle)(this)).HidePartList = (List<string>)(new List<string>(num4));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d2;
				case 3:
					num = ((num5 < num4) ? 4 : 6);
					break;
				default:
					base..ctor();
					((CBattleSettle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleSettle)(this)).AnimList = (List<string>)(new List<string>(num3));
					num2 = 0;
					goto IL_00ba;
				case 4:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CBattleSettle)(this)).HidePartList.Add(item);
					num5 += 1;
					goto IL_00d2;
				}
				case 5:
					num = ((num2 >= num3) ? 0 : 1);
					break;
				case 6:
					{
						((CBattleSettle)(this)).WinCreateYoffset = (((ByteBuf)(_buf)).ReadFloat());
						((CBattleSettle)(this)).FailCreateYoffset = (((ByteBuf)(_buf)).ReadFloat());
						return;
					}
					IL_00d2:
					num = 3;
					break;
					IL_00ba:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 >= num5) ? 0 : 3);
					break;
				case 2:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleSettle)(this)).HidePartList = (List<string>)(new List<string>(num5));
					num2 = 0;
					goto IL_00a8;
				case 1:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CBattleSettle)(this)).AnimList.Add(item2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007b;
				}
				case 4:
					num = ((num4 < num3) ? 1 : 2);
					break;
				default:
					((CBattleSettle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBattleSettle)(this)).AnimList = (List<string>)(new List<string>(num3));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007b;
				case 3:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CBattleSettle)(this)).HidePartList.Add(item);
					num2 += 1;
					goto IL_00a8;
				}
				case 0:
					{
						((CBattleSettle)(this)).WinCreateYoffset = (((ByteBuf)(_buf)).ReadFloat());
						((CBattleSettle)(this)).FailCreateYoffset = (((ByteBuf)(_buf)).ReadFloat());
						return;
					}
					IL_00a8:
					num = 6;
					break;
					IL_007b:
					num = 4;
					break;
				}
			}
		}

		public static CBattleSettle DeserializeCBattleSettle(ByteBuf _buf)
		{
			return new CBattleSettle(_buf);
		}

		public override int GetTypeId()
		{
			return 541339035;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBattleSettle)(this)).Id.ToString();
			array[2] = ",AnimList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<string>)(((CBattleSettle)(this)).AnimList));
			array[4] = ",HidePartList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<string>)(((CBattleSettle)(this)).HidePartList));
			array[6] = ",WinCreateYoffset:";
			array[7] = ((CBattleSettle)(this)).WinCreateYoffset.ToString();
			array[8] = ",FailCreateYoffset:";
			array[9] = ((CBattleSettle)(this)).FailCreateYoffset.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
