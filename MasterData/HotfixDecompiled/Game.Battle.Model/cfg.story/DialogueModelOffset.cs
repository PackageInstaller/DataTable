namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class DialogueModelOffset : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("BattleID")]
		[LubanName("BattleID")]
		private int __BattleID;

		[fsSerializeAs("CharacterEnum")]
		[LubanName("CharacterEnum")]
		private cfg.ip_character.IPCharacterEnum __CharacterEnum;

		[fsSerializeAs("CharacterName")]
		[LubanName("CharacterName")]
		private string __CharacterName;

		[fsSerializeAs("OffsetList")]
		[LubanName("OffsetList")]
		private List<ModelOffset> __OffsetList;

		public const int __ID__ = -1910670965;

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

		public int BattleID
		{
			get
			{
				return __BattleID;
			}
			set
			{
				__BattleID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum CharacterEnum
		{
			get
			{
				return __CharacterEnum;
			}
			set
			{
				__CharacterEnum = value;
			}
		}

		public string CharacterName
		{
			get
			{
				return __CharacterName;
			}
			set
			{
				__CharacterName = value;
			}
		}

		public List<ModelOffset> OffsetList
		{
			get
			{
				return __OffsetList;
			}
			set
			{
				__OffsetList = value;
			}
		}

		public DialogueModelOffset(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1774_default;
			__obf_state_1774_default:
				base..ctor();
				((DialogueModelOffset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				((DialogueModelOffset)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
				((DialogueModelOffset)(this)).CharacterEnum = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
				((DialogueModelOffset)(this)).CharacterName = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((DialogueModelOffset)(this)).OffsetList = (List<ModelOffset>)(new List<ModelOffset>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1774_1:
				if (num2 < num3)
				{
					goto __obf_state_1774_0;
				}
				return;
			__obf_state_1774_0:
				{
					ModelOffset item = ModelOffset.DeserializeModelOffset((ByteBuf)(_buf));
					((DialogueModelOffset)(this)).OffsetList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1774_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1775_default;
			__obf_state_1775_0:
				{
					ModelOffset item = ModelOffset.DeserializeModelOffset((ByteBuf)(_buf));
					((DialogueModelOffset)(this)).OffsetList.Add(item);
					num3 += 1;
					goto IL_0057;
				}
			__obf_state_1775_2:
				if (num3 < num2)
				{
					goto __obf_state_1775_0;
				}
				return;
			__obf_state_1775_default:
				{
					((DialogueModelOffset)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((DialogueModelOffset)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
					((DialogueModelOffset)(this)).CharacterEnum = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((DialogueModelOffset)(this)).CharacterName = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((DialogueModelOffset)(this)).OffsetList = (List<ModelOffset>)(new List<ModelOffset>(num2));
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1775_2;


		}

		public static DialogueModelOffset DeserializeDialogueModelOffset(ByteBuf _buf)
		{
			return new DialogueModelOffset(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((530973796), (-1849983505));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ModelOffset>.Enumerator enumerator = ((DialogueModelOffset)(this)).OffsetList.GetEnumerator();
				try
				{
					ModelOffset modelOffset = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								((ModelOffset)(modelOffset)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								ModelOffset current = enumerator.Current;
								if (current == null)
								{
									modelOffset = current;
									num = 0;
								}
								else
								{
									modelOffset = current;
									num = 2;
								}
								continue;
							}
							case 0:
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
				List<ModelOffset>.Enumerator enumerator = ((DialogueModelOffset)(this)).OffsetList.GetEnumerator();
				try
				{
					ModelOffset modelOffset = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								ModelOffset current = enumerator.Current;
								if (current == null)
								{
									modelOffset = current;
									num = 0;
								}
								else
								{
									modelOffset = current;
									num = 2;
								}
								continue;
							}
							case 0:
								break;
							case 2:
								((ModelOffset)(modelOffset)).TranslateText((Func<string, string, string>)(translator));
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

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((DialogueModelOffset)(this)).ID.ToString();
			array[2] = ",BattleID:";
			array[3] = ((DialogueModelOffset)(this)).BattleID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CharacterEnum:";
			array[5] = ((DialogueModelOffset)(this)).CharacterEnum.ToString();
			array[6] = ",CharacterName:";
			array[7] = ((DialogueModelOffset)(this)).CharacterName;
			array[8] = ",OffsetList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<ModelOffset>)(((DialogueModelOffset)(this)).OffsetList));
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((DialogueModelOffset)(this)).CharacterName.ToString();
		}
	}
}
