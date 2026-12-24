namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CUpgradeIPCharacter : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private IPCharacterEnum __id;

		[fsSerializeAs("UpgradeIPCharacterAttrList")]
		[LubanName("UpgradeIPCharacterAttrList")]
		private List<UpgradeIPCharacterAttr> __UpgradeIPCharacterAttrList;

		public const int __ID__ = -1539421076;

		public IPCharacterEnum Id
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

		public List<UpgradeIPCharacterAttr> UpgradeIPCharacterAttrList
		{
			get
			{
				return __UpgradeIPCharacterAttrList;
			}
			set
			{
				__UpgradeIPCharacterAttrList = value;
			}
		}

		public CUpgradeIPCharacter(ByteBuf _buf)
		{
			int num = 2;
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
					num = 1;
					continue;
				default:
					base..ctor();
					((cfg.ip_character.CUpgradeIPCharacter)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList = (List<cfg.ip_character.UpgradeIPCharacterAttr>)(new List<UpgradeIPCharacterAttr>(num3));
					num2 = 0;
					break;
				case 1:
				{
					UpgradeIPCharacterAttr item = cfg.ip_character.UpgradeIPCharacterAttr.DeserializeUpgradeIPCharacterAttr((ByteBuf)(_buf));
					((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1761_default;
			__obf_state_1761_default:
				((cfg.ip_character.CUpgradeIPCharacter)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList = (List<cfg.ip_character.UpgradeIPCharacterAttr>)(new List<UpgradeIPCharacterAttr>(num3));
				num2 = 0;
				goto IL_0073;
			__obf_state_1761_1:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1761_2;
			__obf_state_1761_2:
				{
					UpgradeIPCharacterAttr item = cfg.ip_character.UpgradeIPCharacterAttr.DeserializeUpgradeIPCharacterAttr((ByteBuf)(_buf));
					((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList.Add(item);
					num2 += 1;
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_1761_1;


		}

		public static CUpgradeIPCharacter DeserializeCUpgradeIPCharacter(ByteBuf _buf)
		{
			return new CUpgradeIPCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1610232303), (-239421868));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<UpgradeIPCharacterAttr>.Enumerator enumerator = ((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList.GetEnumerator();
				try
				{
					UpgradeIPCharacterAttr upgradeIPCharacterAttr = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								UpgradeIPCharacterAttr current = enumerator.Current;
								if (current == null)
								{
									upgradeIPCharacterAttr = current;
									num = 1;
								}
								else
								{
									upgradeIPCharacterAttr = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.ip_character.UpgradeIPCharacterAttr)(upgradeIPCharacterAttr)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 1:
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
				List<UpgradeIPCharacterAttr>.Enumerator enumerator = ((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList.GetEnumerator();
				try
				{
					UpgradeIPCharacterAttr upgradeIPCharacterAttr = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.ip_character.UpgradeIPCharacterAttr)(upgradeIPCharacterAttr)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							default:
							{
								UpgradeIPCharacterAttr current = enumerator.Current;
								if (current == null)
								{
									upgradeIPCharacterAttr = current;
									num = 1;
								}
								else
								{
									upgradeIPCharacterAttr = current;
									num = 3;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ip_character.CUpgradeIPCharacter)(this)).Id.ToString();
			array[2] = ",UpgradeIPCharacterAttrList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.UpgradeIPCharacterAttr>)(((cfg.ip_character.CUpgradeIPCharacter)(this)).UpgradeIPCharacterAttrList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
