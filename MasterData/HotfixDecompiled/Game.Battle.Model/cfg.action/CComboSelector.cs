namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CComboSelector : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ComboSelectorGroup")]
		[LubanName("ComboSelectorGroup")]
		private List<CChapterCombo> __ComboSelectorGroup;

		public const int __ID__ = -1816283454;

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

		public List<CChapterCombo> ComboSelectorGroup
		{
			get
			{
				return __ComboSelectorGroup;
			}
			set
			{
				__ComboSelectorGroup = value;
			}
		}

		public CComboSelector(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1882_default;
			__obf_state_1882_default:
				base..ctor();
				((CComboSelector)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CComboSelector)(this)).ComboSelectorGroup = (List<CChapterCombo>)(new List<CChapterCombo>(num3));
				num2 = 0;
				goto IL_00af;
			__obf_state_1882_1:
				{
					CChapterCombo item = CChapterCombo.DeserializeCChapterCombo((ByteBuf)(_buf));
					((CComboSelector)(this)).ComboSelectorGroup.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00af;
				}
			__obf_state_1882_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1882_1;
				}
			IL_00af:
				goto __obf_state_1882_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CChapterCombo item = CChapterCombo.DeserializeCChapterCombo((ByteBuf)(_buf));
					((CComboSelector)(this)).ComboSelectorGroup.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					((CComboSelector)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CComboSelector)(this)).ComboSelectorGroup = (List<CChapterCombo>)(new List<CChapterCombo>(num2));
					num3 = 0;
					break;
				}
				num = 1;
			}
		}

		public static CComboSelector DeserializeCComboSelector(ByteBuf _buf)
		{
			return new CComboSelector(_buf);
		}

		public override int GetTypeId()
		{
			return -1816283454;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChapterCombo>.Enumerator enumerator = ((CComboSelector)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CChapterCombo cChapterCombo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CChapterCombo current = enumerator.Current;
								if (current == null)
								{
									cChapterCombo = current;
									num = 1;
								}
								else
								{
									cChapterCombo = current;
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
							case 1:
								break;
							case 3:
								((CChapterCombo)(cChapterCombo)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChapterCombo>.Enumerator enumerator = ((CComboSelector)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CChapterCombo cChapterCombo = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								((CChapterCombo)(cChapterCombo)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 1:
								break;
							default:
							{
								CChapterCombo current = enumerator.Current;
								if (current == null)
								{
									cChapterCombo = current;
									num = 1;
								}
								else
								{
									cChapterCombo = current;
									num = 3;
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CComboSelector)(this)).ID.ToString();
			array[2] = ",ComboSelectorGroup:";
			array[3] = StringUtil.CollectionToString((IEnumerable<CChapterCombo>)(((CComboSelector)(this)).ComboSelectorGroup));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
