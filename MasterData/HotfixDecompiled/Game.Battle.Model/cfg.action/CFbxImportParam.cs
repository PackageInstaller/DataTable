namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFbxImportParam : BeanBase
	{
		[fsSerializeAs("ScaleNotDel")]
		[LubanName("ScaleNotDel")]
		private List<string> __ScaleNotDel;

		[fsSerializeAs("RotNotDel")]
		[LubanName("RotNotDel")]
		private List<string> __RotNotDel;

		public const int __ID__ = 2132475511;

		public List<string> ScaleNotDel
		{
			get
			{
				return __ScaleNotDel;
			}
			set
			{
				__ScaleNotDel = value;
			}
		}

		public List<string> RotNotDel
		{
			get
			{
				return __RotNotDel;
			}
			set
			{
				__RotNotDel = value;
			}
		}

		public CFbxImportParam(ByteBuf _buf)
		{
			int num = 3;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num4 >= num5) ? 1 : 5);
					break;
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFbxImportParam)(this)).RotNotDel = (List<string>)(new List<string>(num3));
					num2 = 0;
					goto IL_0040;
				default:
					base..ctor();
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFbxImportParam)(this)).ScaleNotDel = (List<string>)(new List<string>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				case 5:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CFbxImportParam)(this)).ScaleNotDel.Add(item2);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_009a;
				}
				case 2:
					if (num2 < num3)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					{
						string item = ((ByteBuf)(_buf)).ReadString();
						((CFbxImportParam)(this)).RotNotDel.Add(item);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0040;
					}
					IL_009a:
					num = 0;
					break;
					IL_0040:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num5 >= num4)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
				{
					string item2 = ((ByteBuf)(_buf)).ReadString();
					((CFbxImportParam)(this)).ScaleNotDel.Add(item2);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d2;
				}
				case 1:
				{
					string item = ((ByteBuf)(_buf)).ReadString();
					((CFbxImportParam)(this)).RotNotDel.Add(item);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 4:
					num = ((num3 >= num2) ? 5 : 0);
					continue;
				case 5:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFbxImportParam)(this)).RotNotDel = (List<string>)(new List<string>(num4));
					num5 = 0;
					break;
				default:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CFbxImportParam)(this)).ScaleNotDel = (List<string>)(new List<string>(num2));
						num3 = 0;
						goto IL_00d2;
					}
					IL_00d2:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public static CFbxImportParam DeserializeCFbxImportParam(ByteBuf _buf)
		{
			return new CFbxImportParam(_buf);
		}

		public override int GetTypeId()
		{
			return 2132475511;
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
			array[0] = "{ ScaleNotDel:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = StringUtil.CollectionToString((IEnumerable<string>)(((CFbxImportParam)(this)).ScaleNotDel));
			array[2] = ",RotNotDel:";
			array[3] = StringUtil.CollectionToString((IEnumerable<string>)(((CFbxImportParam)(this)).RotNotDel));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
