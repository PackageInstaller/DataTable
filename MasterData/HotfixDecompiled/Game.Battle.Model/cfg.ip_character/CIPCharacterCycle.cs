namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CIPCharacterCycle : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("ipid")]
		[LubanName("ipid")]
		private List<IPCharacterEnum> __ipid;

		public const int __ID__ = 1868643306;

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

		public List<IPCharacterEnum> Ipid
		{
			get
			{
				return __ipid;
			}
			set
			{
				__ipid = value;
			}
		}

		public CIPCharacterCycle(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1760_default;
			__obf_state_1760_1:
				{
					IPCharacterEnum item = (IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacterCycle)(this)).Ipid.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b0;
				}
			__obf_state_1760_default:
				base..ctor();
				((cfg.ip_character.CIPCharacterCycle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.ip_character.CIPCharacterCycle)(this)).Ipid = (List<cfg.ip_character.IPCharacterEnum>)(new List<IPCharacterEnum>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b0;
			__obf_state_1760_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1760_1;
					}
					return;
				}
			IL_00b0:
				goto __obf_state_1760_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					((cfg.ip_character.CIPCharacterCycle)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CIPCharacterCycle)(this)).Ipid = (List<cfg.ip_character.IPCharacterEnum>)(new List<IPCharacterEnum>(num3));
					num2 = 0;
					break;
				case 2:
				{
					IPCharacterEnum item = (IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CIPCharacterCycle)(this)).Ipid.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public static CIPCharacterCycle DeserializeCIPCharacterCycle(ByteBuf _buf)
		{
			return new CIPCharacterCycle(_buf);
		}

		public override int GetTypeId()
		{
			return 1868643306;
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
			array[0] = "{ Id:";
			array[1] = ((cfg.ip_character.CIPCharacterCycle)(this)).Id.ToString();
			array[2] = ",Ipid:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.ip_character.CIPCharacterCycle)(this)).Ipid));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
