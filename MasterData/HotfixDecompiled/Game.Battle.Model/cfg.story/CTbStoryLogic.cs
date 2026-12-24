namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTbStoryLogic : BeanBase
	{
		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("subStoryLogicParamList")]
		[LubanName("subStoryLogicParamList")]
		private List<CStoryLogicParam> __subStoryLogicParamList;

		public const int __ID__ = -1312195807;

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public List<CStoryLogicParam> SubStoryLogicParamList
		{
			get
			{
				return __subStoryLogicParamList;
			}
			set
			{
				__subStoryLogicParamList = value;
			}
		}

		public CTbStoryLogic(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CStoryLogicParam item = cfg.story.CStoryLogicParam.DeserializeCStoryLogicParam((ByteBuf)(_buf));
					((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList.Add(item);
					num3 += 1;
					break;
				}
				default:
					base..ctor();
					((cfg.story.CTbStoryLogic)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.story.CTbStoryLogic)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList = (List<cfg.story.CStoryLogicParam>)(new List<CStoryLogicParam>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1773_default;
			__obf_state_1773_default:
				((cfg.story.CTbStoryLogic)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
				((cfg.story.CTbStoryLogic)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList = (List<cfg.story.CStoryLogicParam>)(new List<CStoryLogicParam>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0095;
			__obf_state_1773_1:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1773_0;
			__obf_state_1773_0:
				{
					CStoryLogicParam item = cfg.story.CStoryLogicParam.DeserializeCStoryLogicParam((ByteBuf)(_buf));
					((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList.Add(item);
					num2 += 1;
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_1773_1;


		}

		public static CTbStoryLogic DeserializeCTbStoryLogic(ByteBuf _buf)
		{
			return new CTbStoryLogic(_buf);
		}

		public override int GetTypeId()
		{
			return -1312195807;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStoryLogicParam>.Enumerator enumerator = ((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList.GetEnumerator();
				try
				{
					CStoryLogicParam cStoryLogicParam = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 0:
								((cfg.story.CStoryLogicParam)(cStoryLogicParam)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CStoryLogicParam current = enumerator.Current;
								if (current == null)
								{
									cStoryLogicParam = current;
									num = 3;
								}
								else
								{
									cStoryLogicParam = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CStoryLogicParam>.Enumerator enumerator = ((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList.GetEnumerator();
				try
				{
					CStoryLogicParam cStoryLogicParam = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CStoryLogicParam current = enumerator.Current;
								if (current == null)
								{
									cStoryLogicParam = current;
									num = 3;
								}
								else
								{
									cStoryLogicParam = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((cfg.story.CStoryLogicParam)(cStoryLogicParam)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[7];
			array[0] = "{ LogicID:";
			array[1] = ((cfg.story.CTbStoryLogic)(this)).LogicID.ToString();
			array[2] = ",Priority:";
			array[3] = ((cfg.story.CTbStoryLogic)(this)).Priority.ToString();
			array[4] = ",SubStoryLogicParamList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.story.CStoryLogicParam>)(((cfg.story.CTbStoryLogic)(this)).SubStoryLogicParamList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
