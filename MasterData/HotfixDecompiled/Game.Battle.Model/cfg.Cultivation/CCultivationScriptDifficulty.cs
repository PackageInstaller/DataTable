namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationScriptDifficulty : BeanBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ScriptDifficultyItemList")]
		[LubanName("ScriptDifficultyItemList")]
		private List<ScriptDifficultyItem> __ScriptDifficultyItemList;

		public const int __ID__ = -877884719;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public List<ScriptDifficultyItem> ScriptDifficultyItemList
		{
			get
			{
				return __ScriptDifficultyItemList;
			}
			set
			{
				__ScriptDifficultyItemList = value;
			}
		}

		public CCultivationScriptDifficulty(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList = (List<cfg.Cultivation.ScriptDifficultyItem>)(new List<ScriptDifficultyItem>(num3));
					num2 = 0;
					break;
				case 0:
				{
					ScriptDifficultyItem item = cfg.Cultivation.ScriptDifficultyItem.DeserializeScriptDifficultyItem((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1846_default;
			__obf_state_1846_1:
				if (num3 < num2)
				{
					goto __obf_state_1846_0;
				}
				return;
			__obf_state_1846_0:
				{
					ScriptDifficultyItem item = cfg.Cultivation.ScriptDifficultyItem.DeserializeScriptDifficultyItem((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1846_default:
				{
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList = (List<cfg.Cultivation.ScriptDifficultyItem>)(new List<ScriptDifficultyItem>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1846_1;


		}

		public static CCultivationScriptDifficulty DeserializeCCultivationScriptDifficulty(ByteBuf _buf)
		{
			return new CCultivationScriptDifficulty(_buf);
		}

		public override int GetTypeId()
		{
			return -877884719;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ScriptDifficultyItem>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList.GetEnumerator();
				try
				{
					ScriptDifficultyItem scriptDifficultyItem = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 0:
								((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								ScriptDifficultyItem current = enumerator.Current;
								if (current == null)
								{
									scriptDifficultyItem = current;
									num = 2;
								}
								else
								{
									scriptDifficultyItem = current;
									num = 0;
								}
								continue;
							}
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
				List<ScriptDifficultyItem>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList.GetEnumerator();
				try
				{
					ScriptDifficultyItem scriptDifficultyItem = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								((cfg.Cultivation.ScriptDifficultyItem)(scriptDifficultyItem)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								ScriptDifficultyItem current = enumerator.Current;
								if (current == null)
								{
									scriptDifficultyItem = current;
									num = 2;
								}
								else
								{
									scriptDifficultyItem = current;
									num = 0;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 2:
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
			string[] array = new string[5];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptID.ToString();
			array[2] = ",ScriptDifficultyItemList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ScriptDifficultyItem>)(((cfg.Cultivation.CCultivationScriptDifficulty)(this)).ScriptDifficultyItemList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
