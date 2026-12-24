namespace cfg.camera
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCameraPosition : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private ECameraTemplateType __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("SpChapterList")]
		[LubanName("SpChapterList")]
		private int[] __SpChapterList;

		public const int __ID__ = 1583488456;

		public ECameraTemplateType Id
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

		public int[] SpChapterList
		{
			get
			{
				return __SpChapterList;
			}
			set
			{
				__SpChapterList = value;
			}
		}

		public CCameraPosition(ByteBuf _buf)
		{
			int num4 = default;
			int num3 = default;
						goto __obf_state_1683_default;
			__obf_state_1683_default:
				base..ctor();
				((CCameraPosition)(this)).Id = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
				((CCameraPosition)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraPosition)(this)).SpChapterList = (new int[num4]);
				num3 = 0;
				goto IL_001a;
			__obf_state_1683_2:
				if (num3 < num4)
				{
					goto __obf_state_1683_1;
				}
				return;
			__obf_state_1683_1:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((CCameraPosition)(this)).SpChapterList[num3] = num2;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1683_2;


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
					((CCameraPosition)(this)).Id = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
					((CCameraPosition)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCameraPosition)(this)).SpChapterList = (new int[num3]);
					num2 = 0;
					break;
				case 1:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CCameraPosition)(this)).SpChapterList[num2] = num4;
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				case 0:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public static CCameraPosition DeserializeCCameraPosition(ByteBuf _buf)
		{
			return new CCameraPosition(_buf);
		}

		public override int GetTypeId()
		{
			return 1583488456;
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CCameraPosition)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CCameraPosition)(this)).Name;
			array[4] = ",SpChapterList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CCameraPosition)(this)).SpChapterList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCameraPosition)(this)).Name.ToString();
		}
	}
}
