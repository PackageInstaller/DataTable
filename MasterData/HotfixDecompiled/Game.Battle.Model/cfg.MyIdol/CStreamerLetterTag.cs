namespace cfg.MyIdol
{
	[Serializable]
	[Name("主播应援信标签池设置", 0)]
	public sealed class CStreamerLetterTag : BeanBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("LetterTagIDList")]
		[LubanName("LetterTagIDList")]
		private List<int> __LetterTagIDList;

		public const int __ID__ = -1747706898;

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public List<int> LetterTagIDList
		{
			get
			{
				return __LetterTagIDList;
			}
			set
			{
				__LetterTagIDList = value;
			}
		}

		public List<CStreamerLetterTagID> LetterTagIDList_Ref { get; private set; }

		public CStreamerLetterTag(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1606_default;
			__obf_state_1606_default:
				base..ctor();
				((cfg.MyIdol.CStreamerLetterTag)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1606_1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1606_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1606_1;
				}
			IL_001a:
				goto __obf_state_1606_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1607_default;
			__obf_state_1607_default:
				((cfg.MyIdol.CStreamerLetterTag)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b8;
			__obf_state_1607_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b8;
				}
			__obf_state_1607_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1607_2;
				}
			IL_00b8:
				goto __obf_state_1607_1;


		}

		public static CStreamerLetterTag DeserializeCStreamerLetterTag(ByteBuf _buf)
		{
			return new CStreamerLetterTag(_buf);
		}

		public override int GetTypeId()
		{
			return -1747706898;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				TbStreamerLetterTagID tbStreamerLetterTagID = (TbStreamerLetterTagID)_tables["MyIdol.TbStreamerLetterTagID"];
				((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList_Ref = (List<cfg.MyIdol.CStreamerLetterTagID>)(new List<CStreamerLetterTagID>());
				List<int>.Enumerator enumerator = ((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						int current = enumerator.Current;
						((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList_Ref.Add(((cfg.MyIdol.TbStreamerLetterTagID)(tbStreamerLetterTagID)).GetOrDefault((current)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ IpID:";
			array[1] = ((cfg.MyIdol.CStreamerLetterTag)(this)).IpID.ToString();
			array[2] = ",LetterTagIDList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.MyIdol.CStreamerLetterTag)(this)).LetterTagIDList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
