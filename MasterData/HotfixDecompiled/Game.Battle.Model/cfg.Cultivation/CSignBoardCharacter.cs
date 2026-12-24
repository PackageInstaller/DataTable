namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSignBoardCharacter : BeanBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("SignBoardCharacterList")]
		[LubanName("SignBoardCharacterList")]
		private List<SignBoardCharacterInfo> __SignBoardCharacterList;

		public const int __ID__ = -455248701;

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public List<SignBoardCharacterInfo> SignBoardCharacterList
		{
			get
			{
				return __SignBoardCharacterList;
			}
			set
			{
				__SignBoardCharacterList = value;
			}
		}

		public CSignBoardCharacter(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					((CSignBoardCharacter)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSignBoardCharacter)(this)).SignBoardCharacterList = (List<SignBoardCharacterInfo>)(new List<SignBoardCharacterInfo>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					SignBoardCharacterInfo item = SignBoardCharacterInfo.DeserializeSignBoardCharacterInfo((ByteBuf)(_buf));
					((CSignBoardCharacter)(this)).SignBoardCharacterList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1848_default;
			__obf_state_1848_0:
				{
					SignBoardCharacterInfo item = SignBoardCharacterInfo.DeserializeSignBoardCharacterInfo((ByteBuf)(_buf));
					((CSignBoardCharacter)(this)).SignBoardCharacterList.Add(item);
					num2 += 1;
					goto IL_0057;
				}
			__obf_state_1848_default:
				((CSignBoardCharacter)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSignBoardCharacter)(this)).SignBoardCharacterList = (List<SignBoardCharacterInfo>)(new List<SignBoardCharacterInfo>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0057;
			__obf_state_1848_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1848_0;
					}
					return;
				}
			IL_0057:
				goto __obf_state_1848_2;


		}

		public static CSignBoardCharacter DeserializeCSignBoardCharacter(ByteBuf _buf)
		{
			return new CSignBoardCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-547550084), (998275263));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SignBoardCharacterInfo>.Enumerator enumerator = ((CSignBoardCharacter)(this)).SignBoardCharacterList.GetEnumerator();
				try
				{
					SignBoardCharacterInfo signBoardCharacterInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 2:
								break;
							default:
							{
								SignBoardCharacterInfo current = enumerator.Current;
								if (current == null)
								{
									signBoardCharacterInfo = current;
									num = 2;
								}
								else
								{
									signBoardCharacterInfo = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((SignBoardCharacterInfo)(signBoardCharacterInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							break;
						}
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
			switch (0)
			{
			default:
			{
				List<SignBoardCharacterInfo>.Enumerator enumerator = ((CSignBoardCharacter)(this)).SignBoardCharacterList.GetEnumerator();
				try
				{
					SignBoardCharacterInfo signBoardCharacterInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SignBoardCharacterInfo current = enumerator.Current;
								if (current == null)
								{
									signBoardCharacterInfo = current;
									num = 0;
								}
								else
								{
									signBoardCharacterInfo = current;
									num = 1;
								}
								continue;
							}
							case 0:
								break;
							case 1:
								((SignBoardCharacterInfo)(signBoardCharacterInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						}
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ IpId:";
			array[1] = ((CSignBoardCharacter)(this)).IpId.ToString();
			array[2] = ",SignBoardCharacterList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<SignBoardCharacterInfo>)(((CSignBoardCharacter)(this)).SignBoardCharacterList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
